# FSM Refactoring Source Log

> FSM 리팩토링의 변경 이력과 검증 기록이다. 현재 구조는 [Agent FSM](../Architecture/Agent_FSM_Architecture.md)·[공격 전략과 SO](../Architecture/Attack_Strategy_Architecture.md)·[Combat Editor](../Architecture/Combat_Editor_Architecture.md)·[투사체 ObjectPool](../Architecture/Projectile_Pooling_Architecture.md) 문서를, 주제별 전후 정리는 [Project RE 포트폴리오 자료](../../Portfolio/ProjectRE/README.md)를 본다. 이 로그를 기준으로 만든 PDF 2개는 [보관 자료](../../Portfolio/ProjectRE/Archive/)에 있다.
>
> 대상 범위: Player 직접 입력 FSM과 지상 일반 Monster 판단·행동 FSM. Monster의 이전 BT·Input 구조는 이력으로 보존하고, 현재는 8개 State와 장착형 일반·배후 공격 SO를 사용한다. 최신 공격 구조는 4.11절, Skeleton 확장과 검증 범위는 4.12절을 기준으로 한다.

## 1. 리팩토링 이전 구조

초기 FSM은 **클래스별 책임을 구분하고, 새 Agent를 추가해도 유지보수 가능한 구조로 확장한다**는 목표로 설계했다. State 전환마다 새 객체를 만드는 방식은 GC와 전환 시점 비용이 늘어날 수 있다고 판단해 채택하지 않았다. 대신 필요한 State를 시작 시점에 생성해 Dictionary에 보관하고, 전환 시 재사용하도록 구성했다.

초기 구현에서는 `AgentController`가 State 생성·보관·전환과 함께 이동, 입력, 전투, Animator 접근에 필요한 기능을 폭넓게 제공했다. 이후 이동·전투 등 기능을 Handler 클래스로 분리했지만, State가 필요한 기능에 도달하는 경로는 여전히 Controller 또는 많은 interface 묶음에 의존하는 형태였다. 즉, 기능 구현은 분리되었어도 State의 실제 의존성이 명확하게 드러나지 않았다.

State 기반도 행동 범주에 따라 계층화되어 있었다. 일반 상태는 `AgentStateBase<T>`를, 지상 상태는 `GroundedAgentStateBase`를 기반으로 구현했다. 상태 전환은 각 State가 `_agent.ChangeState(...)`를 직접 호출했고, `AgentStateMachine<IAgentState>`가 현재 State와 전환을 관리했다.

이 구조는 다음 문제를 만들었고, 이후 리팩토링의 첫 출발점이 되었다.

1. State별 필요 기능과 조정 책임이 `AgentController`에 계속 누적되어 God Object 성격이 커졌다.
2. State 생성자만으로 필요한 Handler·Input·Animator 기능을 파악하기 어려웠다.
3. Handler를 주입하기 위해 interface를 계속 추가하면, State의 책임을 설명하기 위한 interface 수와 조합이 불필요하게 늘어났다.

```text
State -> AgentController -> Input / Movement / Combat / Animator
```

| 구성 요소 | 초기 역할 | 문제점 |
| --- | --- | --- |
| 상태 기반 | `AgentStateBase<T>` + `GroundedAgentStateBase`로 행동 범주별 기반 클래스를 분리 | generic 타입과 지상 전용 기반이 State 구현에 전파되어 구조 이해와 확장이 복잡해짐 |
| 상태 전환 | State 내부에서 `_agent.ChangeState(...)`를 직접 호출 | 전이 조건과 전환 실행이 State에 함께 있어 규칙 재사용·조합이 어려움 |
| 상태 머신 | `AgentStateMachine<IAgentState>`가 현재 State와 전환을 관리 | Controller, StateMachine, State 사이 전환 책임의 경계가 분산됨 |
| State Dictionary | 필요한 State를 미리 생성하고 재사용 | GC 부담을 줄이는 대신 State 구성 책임을 명확히 관리해야 함 |
| `AgentController` | State 관리와 기능 접근의 중심 | State별 필요 기능이 Controller에 누적되어 God Object 성격이 커짐 |
| Handler | 이동·전투 등 세부 기능 분리 | 구현은 분리됐지만 State의 접근 경로가 여전히 Controller/interface 묶음에 의존 |
| 각 State | Controller 또는 주입된 interface를 통해 기능 호출 | 생성자만으로 실제 의존성을 파악하기 어려움 |
| `StateType` | Player와 Monster 상태를 하나의 enum으로 식별 | 캐릭터별 상태가 같은 enum에 계속 누적됨 |
| `IdleState` / `MoveState` | 입력 유무에 따라 분리된 지상 행동 | 연속적인 이동 표현까지 FSM 전환으로 처리 |
| Animator | `IsIdle`, `IsMove` Bool 중심 전이 | FSM 상태와 Animator 표현이 강하게 결합됨 |
| PlayerInput | 다수 입력값을 `ReactiveProperty`로 보관 | 변화 구독이 없는 입력까지 반응형 값으로 관리 |

## 2. 첫 구조 전환: State 기반·전환 책임 단순화와 Factory 주입

첫 번째 리팩토링은 State 계층, 전환 방식, 상태 머신 책임을 동시에 단순화하는 작업이었다.

| 구분 | 리팩토링 전 | 1차 변경 | 적용 상태 |
| --- | --- | --- | --- |
| 상태 기반 | `AgentStateBase<T>` + `GroundedAgentStateBase` | 비제네릭 `AgentStateBase` 하나로 통합 | 적용 |
| 상태 전환 | State 내부에서 `_agent.ChangeState` 직접 호출 | `ITransitionRule`을 순차 평가하고 `OnTransition` 발행 | 부분 적용 |
| 상태 머신 | `AgentStateMachine<IAgentState>` | `AgentController`가 `_currentState`를 직접 보유 | 적용 |

`AgentStateBase` 통합으로 State의 공통 생명주기와 전이 규칙 등록 방식을 한 곳에 모았다. `AgentStateMachine<IAgentState>`를 제거한 뒤에는 `AgentController`가 State Dictionary와 `_currentState`를 직접 관리하여, 현재 State의 소유자와 전환 실행 지점을 명확하게 했다.

전환은 State가 Controller를 직접 호출하는 방식에서 `ITransitionRule`을 평가하고 `OnTransition`을 발행하는 방식으로 옮겼다. Factory는 각 State에 필요한 Rule을 조합하고, Controller가 State의 전환 이벤트를 `ChangeState`에 연결한다. 위 표의 **부분 적용**은 1차 변경 당시의 상태다. 이후 Player에 이어 기본 Monster 네 상태도 이 방식으로 이행했으며, 모든 NPC·AI 계열까지 일괄 이행했다고 해석하지 않는다.

Handler를 분리한 뒤에는 필요한 Handler를 interface로 묶어 주입하는 방식도 사용했다. 그러나 기능이 늘수록 interface가 과도하게 생기고, State별로 실제 필요한 Handler 조합을 명확히 구분하기 어려웠다.

이를 해결하기 위해 Controller는 Factory에 생성 데이터를 전달하고, Factory가 각 State에 필요한 Handler, Input, Animator capability만 생성자로 주입하도록 변경했다.

```text
Before
State -> _agent.ChangeState / AgentStateMachine
State -> AgentController 또는 넓은 interface 묶음 -> 기능 접근

After
ITransitionRule -> State.OnTransition -> AgentController 전환
Controller -> StateFactory -> State(필요한 의존성만 주입)
```

이 전환은 이후 `ITransitionRule`, capability interface, `PlayerAnimator` 분리의 공통 기반이다. State는 구체 Controller 전체나 범용 interface 묶음이 아니라 자신의 책임에 필요한 최소 의존성만 가져야 한다.

## 4. 주제별 리팩토링 이력

### 4.1 State Machine 기반과 의존성 주입

| 변경 | 이전 문제 | 적용 결과 |
| --- | --- | --- |
| State 기반 단순화 | `AgentStateBase<T>`, `GroundedAgentStateBase`, `AgentStateMachine<IAgentState>`의 역할이 분산 | 비제네릭 `AgentStateBase`와 `AgentController._currentState` 직접 관리로 수명 구조 단순화 |
| Factory 의존성 주입 | `AgentController`가 모든 State 기능을 제공해 God Object화 | Factory가 State별 최소 Handler·Input·Animator capability를 생성자로 주입 |
| Factory 생성 순서 공용화 | 개별 Factory마다 공통 State 생성과 전이 연결을 중복할 수 있음 | AgentStateFactory<TData> 상속으로 공통 생성 → 전용 추가·교체 → 최종 객체 전이 연결 순서를 고정 |
| Type 기반 State 식별 | 하나의 `StateType` enum에 Player/Monster 상태가 누적 | `Dictionary<Type, AgentStateBase>`로 Agent별 State 확장 충돌 완화 |
| Event Rule 수명 통합 | Controller와 State에 구독 해제 책임이 분산 | `AgentStateBase.Exit()`가 Event Rule 해제 후 `OnExit()`를 호출 |

### 4.2 입력 요청과 상태 전이

| 변경 | 이전 문제 | 적용 결과 |
| --- | --- | --- |
| `ITransitionRule` 도입 | State가 `_agent.ChangeState(...)`를 직접 호출해 조건·전환 실행이 결합 | Factory가 Rule을 조합하고 State가 `OnTransition(Type)`만 발행 |
| 입력 이벤트화 | 변화 구독이 없는 입력도 UniRx 값으로 보관하고, 공중 입력이 착지 뒤 재사용될 수 있음 | Jump·Attack·Interact·Dash 요청을 Event로 발행하고 활성 State의 Rule만 구독 |
| 전이 우선순위 명시 | 동일 프레임의 입력·물리 전이 결과가 등록 순서에 의존 | Factory의 Rule 등록 순서를 행동 우선순위로 관리 |
| 점프 경계 조건 보강 | 가장자리 및 재입력에서 비정상 재상승 | 점프 요청 소비와 모터 수직 속도 기반 Fall 전이 적용 |
| float 완료 판정 허용 오차 | 착지·Dash 종료에서 정확한 0 조건 때문에 전환이 누락될 수 있음 | LandTransition의 0.01f 수직 속도, Dash의 0.001f 남은 거리처럼 물리량별 허용 오차 사용 |

### 4.3 이동·지상 상태 통합

| 변경 | 이전 문제 | 적용 결과 |
| --- | --- | --- |
| `GroundedState` 통합 | Idle/Move가 입력마다 FSM을 왕복 | 지상 정지·이동은 하나의 State에서 처리하고 Animator Blend Tree로 표현 |
| `IsGrounded` 계약 도입 | 지상 복귀 Animation 전이가 일관되지 않음 | Grounded 진입/종료 책임과 Animator 전이 조건을 명확히 분리 |

### 4.4 Animator 구조와 전이 조건 리팩토링

| 변경 | 이전 문제 | 적용 결과 |
| --- | --- | --- |
| Agent/Player Animator 분리 | 공용 Animator에 Player parameter가 누적 | 공통 Hit·Death와 Player 전용 capability·SO·Dictionary를 분리 |
| 실제 Animator 바인딩 수정 | Root와 Hero child Animator가 이중으로 존재 | `PlayerAnimator`가 실제 Hero child Animator를 제어 |
| Attack Sub-State Machine 진입 | 외부 State가 `Hero_combo1/2/3`을 직접 목적지로 지정 | 외부 State는 `Attack`만 진입하고 Entry가 `IsAttack` + `AttackType`으로 최초 Clip 선택 |
| Jump Sub-State Machine 진입 | Grounded가 Jump/Fall 시작 Clip에 직접 전이 | 외부 State는 `Hero_Jump`만 진입하고 Entry가 `IsJump` / `IsFall`로 시작 Clip 선택 |
| **공통 Exit 전이 집중** | Jump/Fall/Combo 내부 State마다 외부 행동의 전이를 반복 | Jump 내부 State와 Attack의 End State가 공통 Bool 해제 조건으로 Exit하고, 상위 Sub-State Machine이 외부 목적지를 한 번만 라우팅 |
| Combo timing을 Animator로 이관 | End Event·입력 버퍼·Handler가 Combo 순서를 중복 관리 | `ComboTrigger`와 Has Exit Time·Exit Time·Duration이 1→2→3 수락 시점과 전이 타이밍을 관리 |
| 공격·End 모션 분리 | 공격 클립에 종료 포즈·종료 이벤트가 섞이거나 콤보 실패 시 종료 표현이 없음 | 콤보 성공 시 다음 공격, 실패·최종타·공중 공격은 대응 End 클립을 거쳐 종료 |

### 4.5 공격과 Combo 책임 단순화

| 변경 | 이전 문제 | 적용 결과 |
| --- | --- | --- |
| 최초 공격 진입 공용화 | Player State가 진입 가능 여부를 판단하고 직접 상태 전이를 호출 | 공용 `AttackTransition`이 `TryStartAttack()` 성공 시에만 AttackState 진입 |
| Combo Handler·End 흐름 제거 | Combo 전용 Transition/Handler가 다음 공격 실행까지 담당해 구조가 복잡 | AttackType은 최초 진입점만 선택하고, Combo는 PlayerAttackState 입력 → Animator 내부 전이로 진행 |
| Animation End 종료 단일화 | Combo 진행과 State 종료의 End Event 책임이 혼재 | 먼저 공격 Clip의 End Event를 State 종료에만 사용하도록 단순화. 이후 End 클립 분리로 각 종료 모션의 이벤트만 `AttackEndTransition`에 전달 |
| Trigger 정리 | 마지막 타격에서 미소비 ComboTrigger가 다음 공격에 누수될 수 있음 | `PlayerAttackState.Exit()`에서 ComboTrigger 초기화 |

#### 공격 실행과 종료 모션 분리: 후속 개선

Animator가 콤보 순서를 관리하도록 단순화한 구조를 유지하면서, 공격 실행과 콤보를 이어가지 않을 때의 종료 표현을 분리했다. 별도 Combo Handler·버퍼·Recovery FSM State를 다시 추가하지 않고 **AnimationClip과 Animator 전이만으로 종료 모션을 구성**했다.

| 구성 | 변경 전 | 변경 후 |
| --- | --- | --- |
| `Hero_Attack1.anim` | 공격 3프레임 + End 3프레임, 0.5초, 타격·종료 이벤트 혼합 | 공격 3프레임만 유지, 0.25초, 기존 0초 타격 이벤트 유지·종료 이벤트 제거 |
| `Hero_Attack1_end.anim` | 독립 종료 클립 없음 | 신규 생성. 원본 End 시트의 `_0`, `_1`, `_2`, `_4` 4프레임, 약 0.3333초, 0.25초 종료 이벤트 1개 |
| `Hero_Attack2.anim`·`Hero_Attack3.anim` | 공격 시트만 사용하지만 각 클립에 종료 이벤트 존재 | 기존 공격 프레임·길이·타격 이벤트 유지, 종료 이벤트만 제거 |
| 기존 End2·End3 클립 | 에셋은 존재하지만 Hero Animator에서 재생하지 않음 | 파일 변경 없이 재사용. 지상 End 3개·공중 End 1개 State에 연결하고 End3 클립은 지상·공중이 공유 |
| 지상 1·2타의 분기 | ComboTrigger 조건의 다음 공격 전이와 직접 Exit 전이 | 다음 공격 전이를 먼저 평가하고, 미충족 시 무조건 Has Exit Time 전이로 대응 End 진입 |
| 정상 종료·직접 Exit | 공격 실행 State에 `IsAttack == false → Exit` 전이 존재 | 사용자가 지상 1·2·3타·공중 3타의 직접 Exit 4개 제거. 각 End의 `IsAttack == false → Exit` 및 상위 복귀 경로 유지 |
| Combo 분기 시점 | 기존 클립 길이에 맞춘 서로 다른 Exit Time·Duration·Offset | 이번 적용 값: Exit Time 1.0, Duration 0, Offset 0, Interruption None. 콤보와 End의 분기 시점 일치 |

정상 흐름은 `Attack1 → Attack2 → Attack3` 또는 각 공격의 `End → OnAnimationEnd → AttackEndTransition → Grounded/Fall`이다. End 재생 중에도 같은 PlayerAttackState를 유지하며, End에서 콤보를 다시 여는 전이는 없다. 현재는 PlayerAttackState.OnExit가 Handler에 종료를 전달하고 지상 공격 SO의 End가 잔여 Trigger를 정리한다. AttackType은 계속 지상 1·공중 3의 진입점 선택 용도이며, 이 Clip 분리 작업에는 공격 데이터·Stamina 정책 변경을 포함하지 않았다.

초기 에셋 구현에서는 외부 FSM 종료 대응용 직접 Exit를 보존했다. 독립 Animator 평가 이후 사용자가 불필요함을 확인해 제거했으며, 현재 구조는 제거 후의 에셋을 기준으로 기록한다. 사용자의 `Hero_Combo1` 그래프 배치 조정도 함께 보존했다.

공격 동작의 C# 구현은 변경하지 않았다. 별도로 사용자가 `AgentController.ChangeState()`의 `Debug.Log`를 주석 처리한 변경은 이번 커밋에 포함한다. 상태 전환 실행 로직은 그대로다.

당시 적용한 Clip은 12 FPS다. Attack1은 3프레임·0.25초·타격 Event 1개, Attack2는 5프레임·약 0.4167초·타격 Event 1개, Attack3는 12프레임·1초·타격 Event 4개이며 종료 Event는 없다. End1·End2는 각 4프레임·약 0.3333초·0.25초 종료 Event 1개, End3는 6프레임·0.5초·약 0.4167초 종료 Event 1개다. End2·End3 재생에 따라 이동·점프가 다시 가능한 시점은 종료 Event까지 늦어진다.

당시 독립 Animator 평가는 단발·2타·3타·빠른 Trigger·End 중 입력·공중 Grounded/Fall 복귀·Hit의 8개 경로를 확인했다. Edit Mode에서 종료 Event는 수동 호출한 평가이며, 이후 사용자가 직접 Exit를 제거한 현재 에셋의 Play 검증을 대신하지 않는다. 실제 입력·종료 포즈·타격·Stamina 등 남은 확인은 [FSM 진행 현황](../FSM_Progress.md)을 따른다.

### 4.6 Dash State 확장 기반

| 변경 | 이전 문제 | 적용 결과 |
| --- | --- | --- |
| Dash를 별도 State로 분리 | 일반 지상 이동 State에 Dash 규칙이 섞일 위험 | `DashState`가 Dash 실행·Animation·속도·중력 복구 수명을 담당 |
| 공중 Dash 전이 허용 | GroundDetector 조건 때문에 지상에서만 Dash 가능 | Grounded·Jump·Fall에서 `DashTransition`을 구독하고, 종료 시 Grounded/Fall을 판정 |
| 공용 기반 타입 승격 | `PlayerDashState`가 공용 전이의 목적지여서 다른 Agent 확장이 어려움 | Agent 영역의 `DashState`를 `typeof(DashState)` key와 전이 목적지로 사용. Agent별 파생 State로 확장 가능 |
| 이동·완료 판단 분리 | Animation 종료 이벤트와 실제 이동 완료를 혼동할 수 있음 | Handler가 거리·벽 감지와 완료 값 관리, DashEndTransition은 완료 여부와 복귀 목적지만 판정 |
| 실행 주체 통일 | Handler의 Unity 파이프라인과 State 실행 수명이 분리 | DashState.OnExecute에서만 ExecuteDash 호출. 불필요한 지속 실행 flag 제거 |
| 데이터 확장 | Agent 공통 이동 데이터에 Player Dash 수치가 누적될 수 있음 | PlayerMotorData에 Dash 속도·거리·공중 횟수 배치 |
| 착지 이벤트 초기화 | 공중 Dash 사용 횟수가 지상 Dash 진입 때만 초기화 | GroundDetector 상태 변경 이벤트 구독으로 실제 착지 시 초기화, 재초기화·파괴 시 구독 해제 |

### 4.7 기본 Monster 확장과 Goblin 제작

Player를 중심으로 정리한 FSM·Animator·Factory 구조를 기본 네 상태 Monster에 실제 적용했다. 기존 Orc를 신규 구조로 이관하지 않고, 전용 코드와 에셋을 제거한 뒤 Goblin을 처음부터 제작했다. 목적은 AI 의사결정이 아니라 **기본 행동 실행과 종별 에셋 교체의 기준 구현**을 만드는 것이다.

| 클래스·구성 | 이전 구조·문제 | 현재 구조·변경 결과 |
| --- | --- | --- |
| MonsterController | Animator 초기화·공격 시작 판정 누락, Factory 의존성 전달 불완전 | AgentController 기반 초기화, MonsterAnimator.Initialize, 필요한 의존성 주입, 타입 1 단발 공격 판정 |
| AIMonsterInput → MonsterInput | Behavior용 Move·Attack API와 타입 인자가 있었지만 공격 선택에 사용하지 않음 | 외부 SetMovement·RequestAttack으로 교체. 이동 명령 보관과 단발 이벤트 전달만 수행 |
| MonsterStateFactory | 독립 클래스, Attack 등록 주석 처리, 전이 미구성 | AgentStateFactory<MonsterStateFactoryData> 상속, 네 상태 생성·교체·전이 조립과 목적지 key 검증 |
| MonsterStateFactoryData | Factory 파일 내부의 빈 파생 데이터 | 별도 파일로 분리. 부모 Animator와 동일 객체인 MonsterAnimator 접근·주입 속성 추가 |
| MonsterAnimator | 공용 AgentAnimator만으로 Grounded capability를 제공할 수 없음 | Agent 공통 Hit·Death를 상속하고 Monster Grounded·Attack capability와 전용 Dictionary 구현 |
| MonsterAnimationDataSO | 신규 Monster 전용 parameter 계약 없음 | AgentAnimationDataSO 상속. Grounded·Attack·MoveSpeed·AttackType 이름과 역할 주석 추가 |
| MonsterAttackState | 추상 AttackState를 직접 생성할 수 없고 이동 속도가 남을 수 있음 | AttackState 상속, OnEnter에서 공용 공격 진입 후 StopHorizontal 수행 |
| MonsterHitState | 공용 HitState만으로 잔여 수평 속도 정지 보장 불가 | HitState 상속, 피격 진입 후 StopHorizontal 수행 |
| GroundedState·DeathState | 별도 Monster 복제를 만들 위험 | 공용 State 재사용. Attack·Hit 파생 인스턴스도 공용 Type key로 등록 |
| Monster 전이 | 행동·피격·사망 목적지 연결 없음 | Grounded: Death→Hit→Attack, Attack: Death→Hit→AttackEnd, Hit: Death→HitEnd, Death: 전이 없음 |
| 공용 Animator·prefab | 기존 Orc 전용 구성과 결합 | 네 상태 BasicMonster Controller·다섯 Clip slot·BasicMonster 템플릿 제작 |
| Goblin 에셋 | 신규 실행 구조 없음 | 다섯 Sprite 시트·Clip·Override·Stat/Motor 데이터와 Goblin prefab variant 제작 |

추가 State는 새로운 행동 종류가 아니라 공용 Attack·Hit의 실행 정책을 확장한 두 파생 클래스다. 새로운 Transition 클래스나 IMonsterAnimator 인터페이스는 추가하지 않았다.

#### 에셋 교체 기준과 삭제 정리

- 공용 Controller·Clip slot·AnimationData와 완성 prefab은 `Assets/Prefabs/Monster/` 아래 배치한다. Goblin Sprite·Clip·Override·Stat/Motor 지원 에셋은 `Assets/Prefabs/Monster/Goblin/`에 배치한다.
- Monster 스크립트는 `Assets/Scripts/FSM/NPC/AIMonstor/`의 @Hub·Input·SOData·MonsterState 역할별 경로에 둔다. 공용 Agent State·Rule은 기존 Agent 경로를 유지한다.
- 원본 Goblin 아트는 보존하고 작업용 시트만 분할·설정한다. Point·Uncompressed·PPU 100·공통 발 pivot을 적용했다. Clip FPS·Collider·공격 범위는 최종 밸런스가 아니라 검증 초기값이다.
- 기존 OrcAI prefab, Orc 전용 Clip·SO, 이전 Monster_Anim Controller, OrcBrain·Monster Actions 4개·AIMonsterInput과 해당 meta를 삭제했다. AIPlayer·NPC 공용 Action·Unity Behavior 패키지는 유지했다.
- SampleScene의 Orc 인스턴스와 연결 참조를 제거했다. 맵 설정의 monsterPrefab·spikeTrapPrefab에 들어 있던 Orc 참조를 비웠으며 Goblin으로 자동 치환하지 않았다. SampleScene 저장에 따른 Editor 직렬화 갱신도 변경 파일에 포함된다.
- BasicMonster 템플릿에 종별 Stat/Motor 데이터가 없다는 점과, Behavior가 없어 자동 이동·공격하지 않는다는 점을 인수인계에 명시했다.

#### 이번에 적용하지 않은 공격 확장안

현재 `IAgentCombatInput.OnAttackRequested`는 매개변수 없는 Action이고 MonsterController는 공격 타입 1만 준비한다. `RequestAttack(int)`·`Action<int>`·`TryStartAttack(int)` 및 Attack Sub State Machine의 다중 Entry 분기는 논의된 **후속 설계**이며 이 구현·커밋의 완료 항목이 아니다. Player의 최초 공격 타입 선택과 ComboTrigger 구조도 이번 Monster 제작으로 변경하지 않았다.

### 4.8 공용 전이와 구독 수명 안정화

Monster 제작 과정에서 공용 Rule의 기존 수명 문제를 함께 정리했다. Player와 Monster가 같은 Rule을 사용하므로 기존 Player 생성자·전이 순서는 유지하고 회귀 동작을 별도로 확인했다.

| 변경 파일 | 이전 문제 | 적용 결과 |
| --- | --- | --- |
| GetHitTransition | Subscribe 반환값 미보관, Unsubscribe가 flag만 초기화하여 구독 누적 가능 | IDisposable 보관, 중복 Subscribe 방지, 자신의 구독만 Dispose하고 참조·flag 초기화 |
| DeathTransition | 정상 참조를 차단하는 구독 조건과 Pairwise 기반 flag로 이미 사망한 값 누락 가능 | ITransitionRule로 단순화, 현재 IsDead.Value를 직접 판정. 구독·flag 제거 |
| AttackEndTransition | GroundDetector 기준 복귀만 제공해 FallState가 없는 Monster에 부적합 | 기존 Player용 생성자 유지, 명시적인 Type 고정 복귀 생성자 추가. End 구독·해제 재사용 |
| AgentController | 오브젝트 파괴 시 활성 State와 State 전환 연결 정리 없음 | OnDestroy에서 현재 State 참조 해제·Exit 후 finally에서 모든 OnTransition 연결 해제 |

GetHitTransition의 Dispose는 해당 Rule이 만든 구독만 종료한다. Health ReactiveProperty 자체나 UI 등 다른 소비자의 구독을 해제하지 않는다. Disable/Enable 풀링 수명 정책은 추가하지 않았다.

### 4.9 Monster Refactoring3-1: Player 인식과 추적·복귀 기준 개선

기본 BT·FSM·Animator 연결을 유지하면서 Player 참조 확보와 인식 판정을 단순화했다. 특히 현재 시야에 Player가 남아 있는데 초기 위치 기준 제한 때문에 추적이 멈추던 동작을 수정했다.

| 변경 구성 | 변경 전 | 변경 후 |
| --- | --- | --- |
| ScenePlayerManager·InGame | 물리 탐색으로 Player 참조 확보 | 씬 전용 싱글톤의 Inspector Player를 Context가 초기화·재활성화 때 주입. 동적 등록 이벤트·자동 탐색·씬 간 유지 없음 |
| PlayerDetector | OverlapCircleAll·후보 배열·playerMask 사용 | 현재 감지 원점과 몸통 중심의 XY 제곱 거리 판정. 범위 안에서만 장애물 Linecast |
| MonsterTargetBehaviorHandler | 감지 후보로 참조 확보, Context에서 추적 유효성 조합 | BindPlayer로 주입 참조 보관. 생존·활성·거리·시야·높이 판정과 Target·HasValidTarget Blackboard 기록 통합 |
| MonsterAttackBehaviorHandler | 자기 몸통과 대상 높이까지 판정 | 높이 설정·판정을 Target Handler로 이전. 공격 설정·수평 거리 판정만 유지 |
| MonsterChaseReturnBehaviorHandler | 초기 X에서 Player·몬스터가 8을 초과해 멀어지면 추적 중단·복귀 | 초기 거리 제한·자기 Transform 캐시 제거. 현재 시야 상실 후 대기·복귀, HomeX는 목적지로만 유지 |
| MonsterBehaviorContext | 대상 유효성 조합과 개별 참조 null 검사 | 초기화·갱신 순서와 결과 전달. 생명주기 입구·주입 검증·대상 소멸에 필요한 체크만 유지 |
| Goblin 설정 | 공격 Handler에 허용 높이 1 보관 | Target Recognition으로 값 1 이전. 감지 반경 6·상실 대기 1.5초·기존 Graph 연결 유지 |
| 검증 지침·설명 문서 | 임시 Verification 코드로 동작을 강제하는 확인 방식 | 상황·조작·기대 결과를 안내한 뒤 사용자 수동 조작과 읽기 전용 상태 확인. 현재 API와 이전 검증 이력을 구분 |

갱신 중 Overlap 탐색과 Component 검색을 제거한 구조 변경이며, CPU·GC 개선 수치는 측정하지 않았다. 선택 대상이 해제돼도 주입 참조는 유지하므로 같은 Player를 다시 인식할 때 탐색하지 않는다. 몬스터 비활성화·사망 시 참조를 정리하고 재활성화 때 다시 주입한다.

Unity CLI 컴파일 확인 후 사용자가 현재 시야 기준 추적·상실 대기·복귀·대기 중 재인식 흐름의 정상 동작을 확인했다. Managers 부재로 발생하는 기존 UI·Player 사망 완료 오류는 별도 문제로 남겼다. 런타임 Player 교체·Title 등록 흐름·Boss 패턴·AI 휴면은 이번 범위에 포함하지 않았다.

당시 Context 상세 문서는 이후 자체 FSM 전환 과정에서 제거했다. 관련 결정과 검증 이력은 이 절에 보존하며, 현재 구조는 4.10절 이후와 지상 Monster 제작 Guide를 따른다. 당시 PDF는 재생성하지 않았다.

#### 후속 정리: 미사용 Blackboard Target 제거

Action 사용처 확인 결과 추적·공격 요청·배후 접근은 Context.Target.Root를 조회하며, Blackboard Target은 동일 대상 GameObject를 기록할 뿐 읽는 코드·노드가 없었다. 대상 Handler의 Root는 유지하고 wrapper의 Target 이름·참조·속성·Bind 및 Handler의 Blackboard Target 기록만 제거했다.

BasicMonsterBehavior의 작성용·실행용 Blackboard에서도 Unity Editor API로 Target을 제거했다. 기존 노드 ID·배치·필드 연결·우선순위와 다른 변수 GUID는 유지했다. HasValidTarget 기록과 시야·높이·상실 대기·복귀 정책은 변경하지 않았다. Unity 재컴파일 성공을 확인했으며, 정리 이후의 실제 Play 회귀는 별도 수동 확인으로 남긴다.

추가로 Blackboard HomeX와 Target Handler의 공개 BodyCollider는 기록 후 읽지 않는 후보로 확인했다. 일부 Handler의 공개 설정 getter와 Context.Patrol도 외부 사용이 없지만 실제 설정 필드·Graph 연결은 사용 중이다. 이 후보들은 보고만 하고 이번 변경에서는 유지했다.

#### 후속 정리: 행동 설정·공유 상태 조회를 Blackboard로 통일

Handler getter와 Blackboard가 같은 정보를 따로 제공해 설정·상태의 조회 경로가 나뉘어 있었다. Action의 조회를 **Inspector → Handler.Initialize → 개체별 Blackboard → Action**으로 통일하고, Handler는 담당 설정 전달·기록 변경·판정 결과 기록에 집중하도록 정리했다.

| 구성 요소 | 변경 전 | 변경 후 |
| --- | --- | --- |
| MonsterBehaviorBlackboard·Graph | HomeX는 기록만 하고 공격·도착 거리는 Handler에서 조회 | AttackDistance·ArrivalDistance 추가. HomeX와 함께 실제 Action·Subgraph 연결. wrapper는 15개 실행 변수 참조 관리 |
| Attack·Patrol Handler | 설정 getter와 일부 거리 판정 함수 공개 | 직렬화 필드·Initialize 기록 유지, 설정 getter·IsInAttackRange 제거 |
| ChaseReturn Handler | HomeX 저장, _isReturning·NeedsReturn 중복 기록, 상태 속성 → PublishState | HomeX·복귀 상태는 Blackboard에만 보관. BeginReturn·CompleteReturn 직접 기록. UpdateState()는 Blackboard 유효 대상·복귀 값을 읽어 상실 대기만 갱신 |
| Target Handler·Context | HasValidTarget 저장 속성, Context HasValidTarget·IsDead 전달 getter | Target은 Blackboard HasValidTarget 직접 기록. Context는 Blackboard IsDead 조회. 자기 사망 구독·Root 참조와 갱신 순서 유지 |
| 행동 Action | 설정·상태를 Handler와 Blackboard에서 혼합 조회 | BlackboardVariable<T>.Value로 통일. 대상 위치와 교전·복귀 기록 변경만 Context 경유 |
| 상위·Combat·Patrol Graph | 거리·일부 상태가 Action 필드로 연결되지 않음 | 모든 반복 Action과 정적 Subgraph에 신규 필드 전달. 작성용·실행용 Graph를 함께 갱신 |

기존 Inspector 필드·값·Prefab Override, 노드 ID·배치·우선순위·기존 필드 연결·변수 GUID는 유지했다. 배후 접근 계수 0.8과 도착 범위 비교, 현재 시야·높이 정책은 변경하지 않았다. _isEngaged는 대상 상실을 판단할 교전 이력이므로 유지하며, 미사용 공개 BodyCollider는 별도 작업으로 남겼다. 씬·Prefab·FSM·Animator 수정이나 임시 Migration·Verification 파일은 없다.

Unity 컴파일 완료와 Console 현재 오류 0을 확인했다. 저장된 실행 Graph에서 상위·Combat·Patrol 변수와 Action 필드가 같은 변수 객체를 참조하는 것을 읽기 전용으로 확인했다. 최신 실제 순찰·추적·배후 접근·공격·상실 대기·복귀는 사용자 수동 회귀로 남긴다. 이전 시야 기준 변경의 수동 확인을 이번 변경의 검증 결과로 간주하지 않는다.

#### 후속 개선: Blackboard·행동 흐름 단순화

설정·상태를 모든 Action 필드에 연결한 결과 노드 문구가 길어지고, 같은 대상 유효성·복귀 조건을 추적·배후 접근·공격에서 반복 확인했다. Graph가 행동 순서와 공통 중단을 맡고, Handler가 필요한 정보·판정을 제공하며, Action은 입력을 실행하는 구조로 정리했다.

| 요소 | 이전 | 개선 |
| --- | --- | --- |
| Target Handler | 선택 Root·BodyCollider 중복 기록, Action마다 수평 거리 계산 | 미사용 BodyCollider·SetTarget 제거. Player _cachedCollider·자기 _bodyCollider 유지, Root·DeltaX 제공 |
| Blackboard | 상위 17·Combat 10·Patrol 8개 변수, 입력·행동 설정·요청 시각 연결 | 상위 8·Combat 2·Patrol 4개. Context·상태·기본 Wait/WaitRange 설정만 유지 |
| Context·Handler 조회 | Action마다 여러 Blackboard 필드 연결 | Context의 Input·Attack·ChaseReturn·Patrol·Target 직접 접근. 개별 설정 전달 getter 없음 |
| 상실·복귀 | NeedsReturn·NeedsLostTargetWait, BeginReturn, 전용 WaitForTarget Action | LostTarget 하나와 _isEngaged 이력. Stop → 기본 Wait → Return Sequence, 전용 Action 삭제 |
| 공통 중단 | Action마다 대상 유효·복귀 검사. 복귀 중 재인식은 복귀 유지 | 교전·상실 Guard Both, 사망 최우선. 대기·복귀·순찰 중 재인식 시 즉시 교전 재개 |
| 교전 순서 | Random 두 경로에 RequestAttack 중복, 공격 후 Wait | Chase → Random(배후 접근/실패 시 Chase 또는 Stop) → 공통 RequestAttack 하나 |
| 공격 요청 | 공격 거리 재검사, Blackboard 다음 요청 시각 | 거리는 Chase만 확인. RequestAttack은 방향·간격 확인 후 입력 1회. Attack Handler의 비공개 시각 유지 |
| 노드 표시 | 입력·거리·시간·bool을 나열한 긴 문구 | [Context] 추적·배후 접근·공격 요청·복귀·순찰·정지 |

공격 결정 이후 Player가 공격 거리 밖으로 이동해도 대상이 유효하면 공격을 시도한다. 대상 자체가 유효하지 않으면 Graph Guard가 교전을 중단한다. 요청 완료는 입력 발행 완료이며 실제 공격 시작·실행·종료는 기존 FSM 책임이다. 공격 경로 변경·재인식·Subgraph 재진입으로 요청 가능 시각을 초기화하지 않는다.

HomeX는 최초 Start에서 Handler에 한 번 기록한다. Graph 상태값을 Handler bool 필드로 다시 복제하지 않으며 _isEngaged만 최초 미감지와 교전 이후 상실을 구분한다. 모든 이동 Action의 종료 입력 초기화는 유지하고 기반 Action·새 인터페이스는 추가하지 않았다.

Return Action의 OnUpdate는 이동·도착 판정만 수행하도록 정리했다. OnEnd에서 이동 입력을 초기화하고, CurrentStatus가 Success일 때만 CompleteReturn을 호출한다. 재인식·사망으로 중단된 복귀를 완료로 기록하지 않는다. 공격 요청 시각 기록은 실제 입력 발행과 함께 유지한다.

Unity Editor API로 작성용·실행용 Graph 세 개를 갱신·빌드·저장했다. 남은 변수 GUID와 유지된 Action 노드 ID를 보존했고, LostTarget은 기존 NeedsLostTargetWait GUID를 사용한다. 불필요한 노드·필드는 제거하고 새 Sequence·Stop·Wait 연결을 추가했다. 씬·Prefab·FSM·Animator와 기존 Inspector 필드·값·Override는 변경하지 않았다. 임시 Migration·Verification 스크립트는 작성하지 않았다.

Unity 컴파일 완료와 Console 현재 오류 0을 확인했다. 실행 Graph의 우선순위·Both Observer·상실 Sequence·공통 요청 노드 하나, 상하위 Context 및 대기 변수의 동일 객체 연결을 읽기 전용으로 확인했다. Goblin의 실제 설정값은 변경 전후 일치하며 상실 대기 1.5초·요청 간격 1초를 보존했다. 최신 Play 회귀는 아직 수행하지 않았으며 이전 단계의 수동 결과와 구분한다. 조작 방법은 MonsterBehaviorContext_Reference.md 16절에 기록했다.

#### 후속 정리: 공격 선택·Action 종료 책임 확정

교전은 **Chase → Random(배후 접근 / 정지) → 공통 RequestAttack**으로 확정했다. 배후 이동 아래 Try In Order와 실패 시 대체 Chase는 사용자가 제거했다. 배후 도착 시 공격 요청으로 진행하고, 시간 초과 시 해당 Sequence가 실패하여 그 회차에는 공격을 요청하지 않는다. 이후 상위 반복에서 Chase부터 재선택한다.

RequestAttack은 공격 거리 재검사를 하지 않는다. 대상의 반대 방향을 바라볼 때만 기존 이동 입력으로 방향을 정렬하고, 요청 간격이 지난 뒤 시각 기록·입력 1회 발행을 수행한다. Motor가 방향·수평 속도를 함께 적용하므로 짧은 정렬 이동이 발생할 수 있으며 현재 방식을 유지한다. FacingDeadZone 0.01은 공격 거리나 부동소수점 도착 오차가 아니다.

Return은 OnUpdate에서 이동·도착을 판정하고, OnEnd에서 모든 종료의 이동 입력을 정리한다. CurrentStatus == Success일 때만 CompleteReturn을 호출하므로 재인식·사망으로 중단된 복귀를 완료로 기록하지 않는다. 요청 시각 기록은 실제 발행 직전 OnUpdate에 유지한다. Chase 교전 기록·배후 방향/제한 시각·순찰 목적지는 OnStart, 이동 입력 해제는 OnEnd에 유지한다.

작성 Graph와 BasicMonsterBehavior 내부 실행 Combat 모듈 모두 Random 하위가 배후 접근·Stop 두 개임을 읽기 전용으로 확인했다. 요청 노드 1개, Context 공유 연결, 상위 8·Combat 2·Patrol 4개 변수, 기존 Goblin Inspector 값 유지도 확인했다. 이번 문서 갱신에서 코드·Graph·Scene·Prefab은 변경하지 않았으며 최신 Play 회귀 결과를 새로 주장하지 않는다.

당시 Behavior 클래스 다이어그램은 **2D Grounded Monster 기준**으로 Context의 개체별 Handler·wrapper 소유, Scene Player 주입, 거리·시야·높이 판정, Action의 Handler 조회·입력 요청, Unity 기본 Condition·Wait 연결을 정리했다. 이후 자체 FSM으로 전환하여 해당 BT 다이어그램과 미사용 Behavior 제작 가이드는 삭제했다. 당시 설계·변경 과정은 본 절에 보존하고, 현재 제작에는 [지상 Monster 제작 가이드](../ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md)를 사용한다.

### 4.10 지상 Monster 판단 정책 분리: BT·입력에서 자체 FSM으로 전환

Player와 AI가 같은 입력 경로를 사용하던 구조에서 판단 정책을 분리했다. 기존 BT가 맡던 순찰·대기·추적·복귀를 Monster State·Transition으로 옮기고, 일반·배후 공격을 장착 전략으로 구성했다. State 수 축소가 아니라 판단과 실제 실행 수명을 한곳에서 확인하는 것이 목적이다.

| 주제 | 이전 | 변경 후 |
|---|---|---|
| 공통 경계 | AgentController가 Input·근접 타격 검색 | Player·Monster에 필요한 의존성만 배치 |
| Monster 상속 | GroundedAgentController 기반 | AgentController 직접 상속, 지상 실행 도구 주입 |
| 판단 흐름 | BT → Action → MonsterInput → 네 상태 FSM | 8개 State·전용 Rule로 대기·순찰 → 인식 → 추적·공격 → 다음 행동 |
| 공격 | 첫 StatData + 고정 모션값 | MonsterAttackHandler의 역할·SO·모션 매핑과 개체별 전략 |
| 배후 접근 | 별도 BT Action 이후 공격 요청 | AttackState 내 RearMelee 전략이 준비·실제 공격 관리 |
| 간격 | 요청 발행부터 계산 | 실제 정상 공격 종료부터 계산. 실패·중단은 갱신하지 않음 |
| 설정 | Context Inspector·StatData 공격 목록 | Behavior SO·전략별 Attack SO. Combat Editor도 공격 SO 편집 |
| 구형 자료 | Context·Input·Graph가 실행 경로 | 코드·Graph·Prefab Component 제거. 비교 자료의 핵심 이력은 본 로그에 통합 |

#### 분리 전 기준선과 전환 결과

분리 전 비교 기준은 커밋 `4ceef01be032a6732008bba7db951dcb5ccb7f99`의 소스·저장 Graph·Prefab이다. 당시 문서 제작은 읽기 전용 분석이었으며 Play 회귀·성능 측정을 수행하지 않았다.

| 비교 항목 | 분리 전 | 분리 후 |
|---|---|---|
| Agent 공통 의존성 | 모든 Agent에 이동·공격 Input과 근접 타격 검색 요구 | 공통 실행·Health·Event만 유지, 필요한 Controller에 의존성 배치 |
| 지상 Monster | Grounded·Attack·Hit·Death 4개 실행 State | PatrolWait·Patrol·Chase·LostTargetWait·Return·Attack·Hit·Death 8개 판단·실행 State |
| 행동 판단 | Context·Handler 4개·커스텀 Action 6개·Graph 3개를 거쳐 Input 발행 | 대상 갱신 후 State와 순차 TransitionRule이 판단·실행 |
| 공격 결과 | BT의 요청 발행 완료와 실제 공격 완료가 분리 | 전략 준비·실제 모션 종료 결과를 FSM이 직접 확인 |
| Player | 직접 입력, 7개 State와 전용 공격 정책 | 직접 입력·State 수 유지. 공격 SO 전환은 후속 4.11절 |

State 수 증가는 기존 BT의 순찰·대기·복귀 책임을 FSM으로 옮긴 결과다. 클래스 수나 코드량 감소 자체를 목표로 삼지 않았으며, 성능·GC 개선 수치는 측정하지 않았다. 초기 Controller 중심 구조와 첫 Factory 주입 전환은 1~2절의 별도 초기 이력이다.

현재 주요 흐름은 `PatrolWait → Patrol`, 대상 인식 시 `Chase → Attack`, Chase 중 상실 시 `LostTargetWait → Return`이다. 대기·복귀 중 재인식은 Chase로 복귀한다. Attack·Hit 종료 후 유효 대상과 거리·간격을 다시 판단하여 Attack·Chase·Return을 선택하며, 배후 준비 중 대상 상실은 LostTargetWait로 전달한다. Death가 최우선이고 Hit가 그다음이다.

Controller가 대상·Motor·이동·공격 Handler를 구성하고 Factory가 각 State와 Rule에 필요한 참조를 주입한다. Attack·Hit·Death는 기반 Type 키를 유지하고 독립 행동 State는 구체 Type 키를 사용한다. 이러한 상속은 코드 재사용이며 HFSM은 아니다.

최초 Start에서 HomeX를 기록하고, Update에서 대상 갱신 후 Rule 평가·행동 실행을 수행한다. Disable은 현재 State·이동·대상을 정리하고 Enable은 대상 재주입 후 행동을 재개한다. HomeX·공격 간격·실행 SO는 재생성하지 않으며 파괴 시 State Exit 후 SO 복제본을 제거한다.

Goblin의 순찰 반경 2·대기 1~2초·상실 대기 1.5초·도착 0.15·허용 높이 1·공격 거리 1.8·간격 1초·배후 제한 1.5초와 피해·범위를 이전했다. 일반·배후 SO는 독립이며 두 모션값은 1이다. Detector는 추가된 중복을 정리하고 기존 반경 6·offset (0,1,0)·장애물 마스크 192를 보존했다. Clip·AnimatorOverride·Collider·기존 Prefab GUID와 Scene Override는 유지했다.

코드 삭제 전 Prefab의 Context·GraphAgent·Input을 해제했고 Unity Editor API로 SO·Prefab을 저장했다. GroundedState는 같은 GUID로 Player 폴더로 이동했다. 기존 Unity Behavior 패키지·Player 입력은 제거하지 않았다. 당시 일반 C# 공격 전략은 후속 4.11절에서 실행 SO로 전환했다.

검증: 런타임·Editor 소스 별도 컴파일 및 Unity 재컴파일 성공. Basic/Goblin·InGame 필수 참조와 구형 Component 제거·Detector 1개를 확인했다. 열린 InGame은 작업 전후 clean이며 자동 저장·재로드·Play 조작·임시 Migration/Verification 스크립트는 없었다. Console의 Editor 복구 Assert·Pipeline 미지원 status 명령 오류는 컴파일 실패와 구분한다. 실제 동작·Player 회귀는 수동 확인 대기다.

Before/After 비교 MD와 SO 전환 이전 다이어그램은 정리하고 필요한 비교·설정·검증 기록은 본 로그에 통합했다. 현재 재사용 지침은 [지상 Monster 제작 가이드](../ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md), 최신 공격 구조는 4.11절을 기준으로 한다.

### 4.11 공격 정의 응집: C# 전략·데이터 SO에서 실행 SO로 전환

공격 종류마다 일반 C# 전략과 별도 데이터 SO를 연결하고 Handler의 생성 분기를 수정하던 구조를 정리했다. Player·Monster를 하나의 범용 공격 프레임워크로 합치지 않고 각 영역의 SO 계약으로 분리했다.

| 주제 | 이전 | 변경 후 |
|---|---|---|
| Player 공격 | IPlayerAttackStrategy + 단계별 PlayerAttackDataSO | PlayerAttackSO 파생 클래스가 수치 배열·로직 보유. 지상 콤보 3단계 SO 하나와 공중 SO 하나 |
| Monster 공격 | 역할 enum Dictionary + IMonsterAttackStrategy + MonsterAttackDataSO | MonsterAttackSO 목록. 역할 enum·종류별 new 분기 제거 |
| 배후 공격 재사용 | 별도 근접 실행 객체를 내부에 보관 | MonsterRearMeleeAttackSO가 MonsterMeleeAttackSO 상속. 실제 타격·모션·종료 재사용 |
| 실행 상태 | 개체별 일반 C# 전략 객체 | 초기화 시 장착 원본을 한 번 복제·DI. 참조·Status·타이머·구독은 복제본에만 보관 |
| 모션 선택 | Handler의 AnimatorAttackType | 그대로 유지. SO에는 모션 진입값을 중복 저장하지 않음 |
| 종료 수명 | State Exit에서 실행 정리 | 기존 End 유지 + Controller 파괴 시 State Exit 후 Dispose로 복제본 제거 |
| 편집 | 단계별 데이터 에셋 편집 | Combat Editor가 원본 SO의 단계별 데이터를 편집. Undo·Handle·Preview 유지. Play 중 원본 변경은 다음 초기화부터 반영 |

Player 지상 1·2·3타의 피해·범위·비용과 공중 데이터를 각 새 SO에 복사했다. Goblin 일반·배후의 피해 2·거리 1.8·정상 종료 간격 1초와 배후 제한 1.5초를 보존했다. Player 모션값 1·3, Goblin 두 모션값 1과 Variant 장착 Override를 유지했다. 새 전략 에셋은 새 GUID이며 기존 Prefab·Clip·Animator는 GUID·전이를 유지한다.

구형 데이터 SO 6개와 일반 C# 전략·인터페이스·데이터 클래스 8개는 참조 이전 확인 후 meta와 함께 제거했다. Player 역할별 선택·시작 시 비용 판정과 진입당 소비, 지상 Event 유효 단계·공중 다단 타격, Monster 현재/다음 선택 분리·종료 후 간격·FSM 결과 분기는 변경하지 않았다.

설정 이전은 Editor API로 수행했다. 당시 InGame은 저장·재로드하지 않았고 임시 Migration·Verification 스크립트와 강제 조작은 작성하지 않았다. 당시 컴파일·Prefab/Scene Missing Script·수치와 Override 보존·구형 참조 제거를 확인했다. 실제 Play와 Combat Editor GUI·SO 복제본 수명은 별도 확인 대상으로 남겼다. 최신 검증 범위는 아래 표와 [FSM 진행 현황](../FSM_Progress.md)을 따른다. 기존 PDF는 재생성하지 않았다.

### 4.12 Skeleton 지상 Monster 확장

기존 지상 Monster의 행동 FSM과 공격 SO 구조를 Skeleton에 적용했다. `BasicMonster`를 직접 상속한 Variant에 종별 Stat·Motor·Behavior·일반/배후 공격 SO를 연결했으며, Controller·State·Transition은 재사용한다. SO 초기값은 Goblin에서 복사하되 별도 에셋으로 보관한다.

- Skeleton Sprite 시트 복사본을 모션별로 150×150 프레임, PPU 20, 공통 발 Pivot `(75, 49)`로 분할했다. Idle·Move·Hit·Death는 각 4장, Attack1·Attack2는 각 8장이다. 원본 시트의 기존 분할 설정은 유지했다.
- 종별 Animation Clip 6개와 Animator Override를 만들었다. 두 공격 Clip은 7번째 프레임에 `OnAnimationOnFrame(0)`, 마지막 프레임 중간에 `OnAnimationEnd`를 사용한다. Hit·Death에도 종료 Event를 배치했다.
- 공용 Animator에 두 번째 공격 슬롯과 `AttackType` 1·2 진입 전이를 추가했다. Grounded·Hit에서 공격 타입을 선택하고 공격 종료 후 Grounded로 복귀한다. Goblin의 두 공격은 기존처럼 타입 1을 사용한다.
- Collider·감지 범위·타격 범위는 Goblin 설정을 초기값으로 사용했다. 이후 Skeleton의 일반·배후 공격 범위를 AgentCombatEditor로 조정하고 검증했다. 사용자 확인: 2026-11-20. Collider·감지 범위와 밸런스는 추가 확인 대상이다.
- 공용 MonsterAnimationData를 Animator가 있는 `Monster/Animations`로 이동하고, BasicMonster의 기본 Behavior Data를 제거했다. Behavior Data는 각 Variant에서 할당하며 Goblin·Skeleton의 기존 전용 설정을 유지한다.

Unity에서 Variant 상속·필수 참조·Animator Override·Event 수신 함수와 Missing Script 0을 확인했고 컴파일 실패는 없었다. 사용자 조작 중 Skeleton의 대상 인식·추적, Player 타격에 따른 체력 감소를 관찰했으며, 일반 공격과 배후 공격 재생은 사용자가 정상으로 확인했다. 사망·상실 후 복귀·Goblin 회귀와 공격 SO 실행 상태 독립성은 충분히 검증하지 못했다. InGame 직접 실행 중 기존 Managers 연결과 관련된 InGameUI 초기화·Player 사망 처리 오류가 발생했다.

### 4.13 Flying Eye 모션 에셋 준비와 Monster 폴더 분류

- `Monster/Grounded/`에 지상 공용 Prefab·Animator와 Goblin·Skeleton을, `Monster/Flying/FlyingEye/`에 Flying Eye 에셋을 배치했다. 기존 지상 에셋은 GUID를 유지하며 이동했다.
- 원본 Sprite 시트를 복사해 기존 분할과 Pivot을 보존하고, Flight·Hit·Death·Attack 1~3 및 투사체 비행·소멸 Clip을 12 FPS로 제작했다. Flight와 투사체 비행만 반복한다.
- 공중 행동과 Animator 설계가 확정되지 않아 Animator와 Animation Event는 연결하지 않았다. Clip 시각 확인과 실제 공중 동작 검증은 남아 있다.
- Monster 스크립트는 `Assets/Scripts/FSM/Monster/` 아래 지상 `Grounded/`, 공중 `Flying/`으로 분류했다. 이전 `NPC/AIMonstor/` 스크립트는 지상 폴더로 옮겼다. 사용하지 않는 기존 Behavior Action 2개와 해당 폴더는 제거했다.

### 4.14 Demon Slime 모션 에셋 준비

- 보스 에셋은 `Assets/Prefabs/Boss/DemonSlime/`, 전용 스크립트 폴더는 `Assets/Scripts/FSM/Boss/DemonSlime/`에 구성했다.
- 원본 시트의 288×160 셀을 개별 PNG와 대조하고, 작업용 복사본에 60개 프레임과 공통 바닥 피벗을 설정했다. 원본 Aseprite 속도인 10 FPS로 Idle·Move·Cleave·Hit·Death Clip을 제작했다.
- Unity에서 전체 프레임 참조·순서, 원본 해상도, 피벗, Clip 길이·반복 설정과 Console 오류 0건을 확인했다. 전투 동작과 Clip Event는 FSM 설계 후 연결한다.
- 일반 피격에는 피해와 피격 표현을 적용하며 패턴을 유지한다. 경직 조건을 충족할 때만 패턴을 중단하며, 치명 피해는 사망으로 전환한다. 구체적인 경직 조건은 전투 설계에서 결정한다.
- 보스 원본을 `Assets/@tempAssets/@Boss/demon_slime.aseprite`로 교체했다. 기존 Clip 5개를 가져온 프레임과 타이밍으로 갱신하고 BigAttack·JumpAttack·Howling Clip을 추가했다. 8개 Clip이 같은 Aseprite의 Sprite를 참조하며, Clip은 Unity에서 편집할 수 있다.
- Unity 미리보기에서 Idle → Move → Cleave → BigAttack → JumpAttack → Howling → Hit → Death 순으로 재생한 뒤 사망 마지막 프레임에 머무는 것을 확인했다. 참조가 없어진 이전 원본 폴더와 작업용 PNG 시트를 제거했다.

### 4.15 보스 구현 전 FSM 미사용 코드 정리

| 영역 | 정리 내용과 근거 |
| --- | --- |
| 기존 클래스 | `StateMachine<T>`·`IState`, `Calculators`, `FieldOfView2D`, `JumpFloorDetector`는 외부 코드 참조와 에셋 의존성이 없어 4개 스크립트와 메타를 제거했다. |
| 상태·전이 | 공개 조회용 `MonsterController.CurrentStateType`·`GroundedAgentController.IsGrounded`, 미호출 `AttackEndTransition`·`GetHitEndTransition` 생성자, 기반과 같은 `DeathState.OnExit()`를 제거했다. |
| 이동·공격 | 지상 이동 Handler의 넉백 전달과 미호출 전체 정지 계약, 비행 이동의 기본 속도 오버로드와 읽히지 않는 Factory Motor·공격 Context 마스크 필드를 제거했다. 지상 넉백은 ImpactHandler가, 비행 장애물 판정은 기존 필터가 처리한다. |
| Player 입력·데이터 | 읽히지 않는 `IsJumpHeld`와 취소 구독, 구독처에서 사용하지 않는 상호작용 인터페이스, 미사용 `maxComboCount`와 Stats 에셋 4개의 해당 값을 제거했다. 콤보 진행은 Animator 전이로 관리한다. |

- 최초 FSM 스크립트 116개를 대상으로 런타임·에디터 C# 심볼, Unity 직렬화와 Animation Event를 대조했다. Combat Editor가 사용하는 공개 공격 설정 조회와 `attackDatas`는 유지했다.
- Unity 컴파일 오류 0건, Player·Monster·Boss Prefab 9개의 Missing Script 0건을 확인했다. InGame Play에서 Player 점프·낙하·착지와 지상·공중 단발 공격 후 복귀, Flying Eye의 공격 후 추적 및 이동을 확인했다. InGame 직접 실행에서 기존 `InGameUI.Awake()` 오류가 재현됐다. 몬스터 전체 패턴과 Player 콤보 회귀는 기존 검증 항목에 남긴다.
- 2026-11-30 Title의 Start 버튼으로 InGameChunk를 열어 맵 생성, Player Variant 등록 및 HUD 초기화, 가상 키 입력으로 이동·점프·지상 단발 공격·대시를 확인했다. Player를 출구에 옮겨 실제 Goal 발동, 클리어 대화, 맵·Player 정리, Title 복귀와 재시작을 확인했다. 검증 구간 Console 오류 0건.

### 4.16 데몬 슬라임 1차 전투 FSM

- `DemonSlimeController`와 전용 Factory로 대기·접근·공격·회복·경직·사망을 연결했다. 최초 위치 기준의 고정 구역에서 `ScenePlayerManager`의 Player 좌표를 읽는다. 거리와 접지로 공격을 선택하며, 두 공격 SO의 실행 복제본은 인스턴스에서 관리한다.
- Cleave는 공격 시작 시 고정한 방향으로 첫 베기 프레임에 한 번 타격한다. JumpAttack은 준비 Event에서 점프한 뒤 구역 경계·벽을 고려해 이동하며 실제 착지 접촉에서 한 번 타격한다. 공격 후 회복 상태에서만 체력 감소를 경직으로 처리한다. 사망 전이가 우선하며 일반 피해는 색상 변화로 표시한다.
- 전투용 Prefab·Animator·SO를 추가하고 InGame의 미리보기 배치를 전투 Prefab으로 교체했다. 순차 재생용 Prefab과 원본 모션은 보존했다.
- 2026-11-30 Unity CLI `eval`과 가상 키보드로 구역 진입·이탈, 거리별 접근과 두 공격의 선택을 검증했다. Cleave는 좌우에서 각각 피해 2, JumpAttack은 착지에서만 피해 3을 한 번 적용했다. 회피, 점프 목표 고정, 벽 정지, 착지 제한 시간과 대상 비활성화 때의 정리를 확인했다.
- 실제 Player 단발 공격으로 준비 중 패턴 유지와 두 패턴의 회복 중 경직을 확인했다. 경직 중 추가 피격은 경직을 연장하지 않았다. 공중 치명 피해와 비활성화에서 추가 타격이 없었고, Death 모션 종료 후 인스턴스와 SO 복제본이 제거됐다. 컴파일 오류와 전투 Prefab의 Missing Script는 0건이었다. InGame 직접 실행의 기존 `InGameUI.Awake()` 오류 1건이 재현됐다.
- 전투 Prefab의 Visual을 미리보기와 같은 1배로 복원했다. 몸통 Collider·접지 폭·두 공격의 타격 범위를 원래 외형에 맞췄다.
- 전투 Animator의 Cleave·JumpAttack 세부 모션을 `Attack` 서브 상태 머신에 모았다. 미리보기와 전투가 Hit·Death 원본 Clip을 공유하도록 이벤트를 옮기고 중복 Clip 2개를 제거했다. 1배 크기의 InGame Play에서 JumpAttack 착지·Idle 복귀, Cleave 회복 중 경직, 공중 사망과 보스 제거를 다시 확인했다. 미리보기의 Hit·Death 순차 재생도 확인했다.

### 4.17 공격 Stats의 구형 경로와 미사용 Inspector 참조 정리

- `AgentStatData.attackDatas`, Combat Editor의 Stats 조회·저장 분기 및 그 분기에서만 쓰던 `AgentController.StatData`를 제거했다. Stats SO 5개에서 빈 배열을 지웠다. `AttackData` 구조체와 Player·지상 Monster의 전략 SO 편집 경로는 유지한다.
- Player와 기본 지상 Monster에서 `Awake`가 항상 자체 컴포넌트로 덮어쓰던 Inspector 참조 6개를 제거했다. Player Animator·타격·충격 참조는 초기화 지역 변수로 정리했다. 컴포넌트와 런타임 초기화는 보존했다.
- 런타임·Editor C# 심볼과 Prefab·SO·Animation Event를 대조했다. Unity 컴파일 오류 0건, Prefab 9개의 Missing Script 0건, Combat Editor의 Player 전략 4개와 Goblin·Skeleton 전략 각 2개 조회 및 메모리 복제본 저장을 확인했다.
- InGame Play에서 가상 키보드로 Player 이동·점프·공중 공격·착지·5유닛 대시 후 복귀를 확인했다. Goblin·Skeleton의 실제 Prefab을 Play에서 배치해 Player 지상 공격의 피해와 Monster 피격·반격을 확인했다. Player는 두 몬스터에게 각각 피해 2와 넉백을 받고 지상 상태로 돌아왔다. Flying Eye 투사체와 데몬 슬라임 Cleave의 피해 2도 확인했다. 기존 `InGameUI.Awake()` 오류 1건을 제외한 추가 오류는 없었다.

### 4.18 Combat Editor 사각형 타격 편집 확장

- Flying Eye의 장착 공격 원본을 `IAttackLoadoutSource`로 제공하고, Attack2만 `IAttackDataSource`를 구현한다. Combat Editor는 사각형 타격의 피해량·오프셋·크기를 편집한다. Attack1과 Attack3은 각각 기존 SO Inspector에서 설정한다.
- `BoxOffsetMode`에 따라 기존 캐릭터는 오프셋 X만 반전하고 Flying Eye Attack2는 공격 방향으로 오프셋을 회전한다. `AttackBoxGeometry2D`의 계산을 런타임 판정과 `BoxAttackRangeEditor`가 공유한다. 편집 모드의 미리보기는 현재 좌우 시선을 기준으로 한다.
- `IAttackLoadoutSource`를 구현한 Agent의 Controller Inspector에 **Open Agent Combat Editor** 버튼을 배치한다. Flying Eye Inspector에서 버튼을 눌러 Attack2가 표시되는 것을 확인했다.
- 2026-12-01 Unity 컴파일과 다섯 Prefab의 공격 목록을 확인했다. Flying Eye의 좌우 중심 핸들·크기 조절과 테스트 SO에서의 저장·불러오기·Undo/Redo, 애니메이션 미리보기 복원을 확인했다.
- InGame Play에서 Attack2의 좌·우·대각선 판정이 지정 Event에서 동작했고, Player Collider 두 개가 겹쳐도 피해는 한 번 적용됐다. 데몬 슬라임 Cleave 좌우 타격·Jump 착지 피해와 가상 입력을 사용한 Player 지상 3타 콤보를 확인했다. InGame 직접 실행 시 기존 `InGameUI.Awake` 오류가 재현됐다.

### 4.19 Agent 프리팹 폴더 정리

- `Assets/Prefabs/Agent/` 아래에 `Player/`, `Monster/`, `Boss/`를 모았다. 각 폴더의 하위 구조를 보존하고 제작 가이드와 Goblin 프리팹을 불러오는 EditMode 테스트 경로를 갱신했다.
- Unity Editor에서 이동한 에셋과 `.meta` 파일 305개의 내용, 프리팹 10개와 `InGame`·`InGameChunk` 씬의 의존 GUID가 기존과 일치했다. 기존 `InGame` 씬 작업본을 보존했고 Unity 컴파일과 대상 EditMode 테스트를 통과했다.

### 4.20 데몬 슬라임 공격 선택과 쿨타임 대기

- 공격별 쿨타임을 Cleave 1.5초, JumpAttack 3.5초로 설정했다. 각 보스의 AttackHandler가 회복 진입부터 시간을 기록한다. 모든 공격이 쿨타임이면 `Approach`에서 거리에 관계없이 정지한다. 접지 후 거리와 쿨타임을 충족한 후보는 하나면 즉시 실행하고, 여러 개면 균등하게 추첨한다.
- 즉시 발동할 공격이 없으면 준비된 Cleave를 수평 거리 6 이내에서 예약하고 최대 2초 동안 추적한다. 보스 선택 시 기존 전투 구역과 함께 공격 SO의 수동 발동 거리 Cleave 2.5, JumpAttack 6을 표시한다.
- 2026-12-02 Unity 컴파일 오류 0건, 보스 Prefab Missing Script 0건을 확인했다. InGame Play에서 가상 입력으로 이동한 뒤 근거리 두 공격 선택, 중거리 JumpAttack 단독 발동, Cleave 추적 후 거리 2.47에서 발동 및 피해 2를 확인했다. 두 공격이 쿨타임이면 거리 8에서도 수평 속도가 0이었고, 첫 쿨타임 만료 직후 접근을 재개했다.
- 추적 시간 초과·전투 구역 이탈 시 예약 해제, 회복 중 경직, 공격 중 사망 시 쿨타임 미적용, 보스 두 개체의 독립 쿨타임을 확인했다. Scene 뷰에서 두 거리 표시를 확인하고 메모리 복제 SO로 거리 조정이 Gizmo 조회에 반영되는 것을 확인했다. InGame 직접 실행에서는 Managers가 없어 `InGameUI.Awake()`와 `PlayerController.OnDeathFinished()`의 오류가 발생했다.

### 4.21 데몬 슬라임 Controller 책임 분리

- `DemonSlimeEncounter`가 Player 생존·위치와 최초 전투 구역을 관리한다. `Approach`와 JumpAttack은 몸통 폭을 반영한 X 경계를 공유한다. `Approach`는 이동을, AttackHandler는 접지·거리·쿨타임에 따른 후보 추첨을 맡는다. Cleave 예약과 추적 관련 SO 필드 두 개를 제거했다.
- `DemonSlimeDamageFeedback`이 비치명 피해의 색상 변화·복원을 맡는다. `Recovery`에서만 체력 감소를 경직 전이로 사용하고 사망을 먼저 평가한다. Controller가 활성 공격에 Animation Event를 전달하며 각 전략이 자기 이벤트를 처리한다.
- 2026-12-02 Unity 컴파일 오류 0건, 보스 Prefab Missing Script 0건, InGame 구역 38 × 18과 장착 공격 두 개를 확인했다. CLI `eval`과 가상 키보드를 사용한 Play에서 수평 거리 8의 즉시 Jump, 거리 5.97에서 Cleave 발동과 피해 2, 접근 중 거리 7.13에서 Jump로 전환을 확인했다. 두 후보가 준비되면 두 공격이 모두 선택됐다. 전 공격 쿨타임 중 거리 14에서도 정지했고 첫 쿨타임이 끝나면 접근을 재개했다.
- 구역 이탈 시 정지, Jump의 약 4.5 이동 한도·몸통 경계 제한·착지 피해 3, 회복 진입 시 공격별 쿨타임 시작을 확인했다. 비활성화 후 피해 구독 해제, 재활성화 후 색상 변화·복원, 회복 중 경직과 치명 피해 시 사망 우선·오브젝트 제거도 확인했다.
- Gizmo가 조회하는 발동 거리는 Cleave 6과 JumpAttack 12를 반환했다. Scene 뷰 캡처에서는 거리 라벨의 표시를 확인하지 못했다. Console에서는 InGame 직접 실행의 기존 `InGameUI.Awake()`와 `PlayerController.OnDeathFinished()` 오류만 발생했다.

### 4.22 데몬 슬라임 점프 공격 착지 목표

- `JumpLaunch` 이벤트에 Player X를 한 번 읽어 전투 구역과 몸통 폭을 반영한 위치로 고정한다. 목표 거리와 예상 체공 시간으로 수평 속도를 정하고 Rigidbody2D의 실제 위치를 기준으로 목표에서 정지한다. 고정 수평 속도와 최대 이동 거리 설정을 제거했다. `MaxDistance` 12는 공격 발동에 사용한다.
- 2026-12-02 Unity 컴파일과 InGame Play를 검증했다. 거리 8·11.8과 왼쪽 목표에서 소수 둘째 자리까지 목표 X와 착지 X가 일치했다. 준비 중 바뀐 Player X를 도약에 반영했고, 도약 후 가상 입력으로 이동한 Player는 회피했다. 착지 피해 3, 전투 구역 경계, 벽 앞 정지도 확인했다. Console에는 직접 실행 시 발생하던 `InGameUI.Awake()` 오류 1건이 기록됐다.

### 4.23 지상·비행 몬스터 Player 연결 공통화

- `MonsterPlayerConnection`이 씬 배치 Player의 우선 연결과 `PlayerManager` 등록 이벤트의 구독·해제를 맡는다. 각 Controller는 자신의 TargetHandler에 Player를 전달하고 기존 감지 갱신과 FSM 실행 순서를 유지한다.
- 2026-12-02 Unity 컴파일 오류 0건. `InGame`에서 Goblin·Flying Eye의 감지, 대상 상실 후 복귀, 재인식을 확인했다. Flying Eye는 Attack1 후 후퇴했고, 공용 타격 함수로 피해 1을 전달하자 Hit 전이와 수평 넉백이 적용됐다. 직접 실행에서는 기존 `InGameUI.Awake()`와 `PlayerController.OnDeathFinished()` 오류가 발생했다.
- Title에서 `InGameChunk`를 시작해 생성된 Player를 Skeleton·Flying Eye에 연결했다. Player 해제·교체가 두 몬스터에 즉시 반영됐다. 비활성화·제거 시 구독은 개체별 0개였고, 재활성화하면 최신 Player를 연결하며 개체별 1개를 유지했다.

### 4.24 데몬 슬라임 전투 구역 컴포넌트

- 보스 루트의 `DemonSlimeEncounter`로 전투 구역 크기·오프셋·미리보기를 옮겼다. 구역은 최초 `Start()`에 고정하며, 공격 거리 Gizmo는 Controller에서 그린다.
- 2026-12-02 Prefab 기본값 `12 × 6`, 오프셋 `(0, 2)`와 `InGame` Override `38 × 18`, 오프셋 `(0, 5)`를 이전했다. Unity 컴파일 오류와 두 오브젝트의 Missing Script는 0건이었다.
- `InGame` Play에서 구역 밖 대기, 구역 진입 후 공격, 보스 이동 중 구역 위치 고정, 몸통 폭을 반영한 좌우 이동 한계를 확인했다. Unity의 구역 Gizmo 등록은 확인했으며 Scene 뷰 캡처에서는 노란 경계선을 식별하지 못했다.

### 4.25 데몬 슬라임 피격 연출·점프 지형 설정 분리

- `Visual`의 `DemonSlimeDamageFeedback` 컴포넌트가 체력 구독과 색상 복원을 맡는다. Controller는 초기화와 활성화만 연결한다. 점프 SO에 `Ground | Wall`을 저장하고, 공격별 실행 복제본이 착지 접촉과 벽 검사 필터를 구성한다.
- 2026-12-02 Unity 컴파일 오류와 Prefab·씬 인스턴스의 Missing Script는 0건이었다. 기존 전투 구역 Override를 확인했다. 비치명 피해의 0.12초 색상 변화와 비활성화 시 즉시 복원을 확인했다. 반복 활성화에서 체력 구독은 개체당 1개, 비활성화하면 0개였다.
- `InGame` Play에서 JumpAttack 착지 피해 3과 Cleave 피해 2가 각각 한 번 적용됐다. `Wall` 레이어의 장애물 앞에서 수평 속도가 0이 된 뒤 착지·회복했다. 회복 중 경직과 종료 후 접근, 사망 모션 종료 후 제거를 확인했다. Console에는 직접 실행의 기존 `InGameUI.Awake()` 오류가 발생했다.

### 4.26 Agent 공격 Handler 컴포넌트 분리

- 네 종류의 AttackHandler를 Agent 루트에 배치하고 `IAttackLoadoutSource`를 직접 구현했다. Combat Editor는 루트에서 목록을 조회하고 Controller는 초기화·주입과 State 종료 후 복제본 정리를 맡는다. 데몬 슬라임 발동 거리 표시는 Editor의 전용 Gizmo로 이동했다.
- 2026-12-02 Unity Editor API로 Prefab·Variant의 장착 순서, SO, Animator 타입, 역할, 후퇴 설정, 비행 베이스의 레이어·표시 참조를 이전하고 이전 전후를 대조했다. Combat Editor의 항목 수는 Player 4개, Goblin·Skeleton 각 2개, Flying Eye 1개, 데몬 슬라임 2개였다. 컴파일 오류와 검사한 Prefab의 Missing Script는 0건이었다.
- Scene 뷰에서 데몬 슬라임 발동 거리선과 별도의 전투 구역선을 확인했다. Play에서 Cleave·점프 착지·회복과 공격 중 제거 후 SO 복제본 정리를 확인했다. 가상 키보드로 Player 3단 콤보·공중 공격에 진입했다. Goblin·Skeleton의 일반·배후 공격과 Flying Eye의 돌진 후 후퇴, 피격 중단 후 참조 정리를 확인했다. `InGame` 직접 실행에서 기존 `InGameUI.Awake()` 오류가 재현됐다.

- 2026-12-03 Combat Editor 버튼을 각 AttackHandler Inspector로 옮겼다. Unity에서 다섯 Prefab의 전용 Inspector 등록, Controller의 기본 Inspector 복귀, 편집 항목 수 유지와 컴파일 오류 0건을 확인했다.

### 4.27 지상 몬스터 타입명 통일

- 지상 전용 Controller·Animator·Handler·State·Transition·SO 타입과 스크립트 23개의 접두사를 `GroundedMonster`로 통일했다. 기존 `.meta` GUID를 유지하고 에셋의 타입 표기와 Combat Editor·맵 테스트의 참조를 갱신했다.
- Unity 컴파일 오류 0건, BasicMonster·Goblin·Skeleton의 Missing Script 0건을 확인했다. 공용 AnimationData와 두 Variant의 기존 행동·공격 SO가 연결됐고, `ObjectiveCandidatesFollowSpawnedContentAndSeed` EditMode 테스트가 통과했다.

### 4.28 Agent Controller 상속과 FSM 실행 수명

- `PlayerController`는 `AgentController`를 직접 상속하고 지상 이동 부품을 연결한다. `GroundedMonsterController`와 `FlyingMonsterController`는 `MonsterController`에서 Player 재연결·대상 갱신·State 종료 순서를 공유한다. 각 Factory의 전이 우선순위, 지상 추적 높이, 비행 넉백 적용 시점을 보존했다.
- `AgentController.ExitCurrentState()`를 몬스터·데몬 슬라임 비활성화와 파괴에 재사용한다. `PlayerDetector`가 반경 통과 후 시야를 검사한다. 지상 대상·비행·보스 조건식 전이에 `ConditionTransition`을 연결했다.
- 2026-12-03 Unity 컴파일 오류 0건. Prefab 7개의 Controller GUID·Motor/Behavior/Stat SO·Animation Event가 전후 일치했고, Flying Eye의 Motor Override를 확인했다. Prefab과 InGame 씬의 Missing Script는 0건이었다.
- `Title → InGameChunk`에서 Player 등록, 가상 키보드 이동·점프·착지·Dash·지상 3단 콤보·공중 공격과 피격 후 복귀를 확인했다. Goblin·Skeleton·Flying Eye의 순찰·추적·공격 진입·대상 상실 대기·복귀를 확인했다. 공격 중 비활성화하면 이동과 공격 Bool이 초기화되고 Player 등록 이벤트 구독이 0개가 됐다. 재활성화하면 최신 Player와 구독 1개로 복귀하고, 실행 SO는 재사용한 뒤 파괴 시 해제됐다.
- `InGame`에서 Flying Eye의 벽 뒤 감지 차단, 벽 제거 후 재인식, 반경 이탈을 확인했다. 지상 몬스터는 높이 초과 대상을 감지하되 추적하지 않았고, Flying Eye는 후퇴 중 피격 후 넉백이 적용되고 다시 추적했다. 데몬 슬라임은 Jump 도약·착지, Cleave, 회복 중 경직과 복귀, 공격 중 비활성화 정리, 사망 모션 후 제거를 확인했다. 검증 구간 Console 오류는 0건이었다.
- 후속으로 개별 전이 등록을 출발 State의 지역 변수로 통일했다. 한 Factory에서만 쓰이는 Player·지상 몬스터의 고정 목적지 전이 8개를 `ConditionTransition`으로 바꾸고 전용 규칙 파일 5개를 제거했다. 변경 전후 조건·목적지·등록 순서와 재컴파일된 어셈블리를 대조했다.
- Player Dash 종료를 `GroundedState`·`FallState`로 향하는 두 `ConditionTransition`으로 분리했다. 피격·완료·접지의 8개 조합에서 목적지를 대조했고 Unity 재컴파일 오류 0건을 확인했다.
- 공격·피격 종료 전이 4개를 `AnimationEndTransition`으로 통합했다. 종료 이벤트를 한 번 소비한 뒤 Factory가 연결한 목적지를 결정한다. Unity 컴파일 오류 0건을 확인했다.
- Play에서 Player 지상 콤보 종료 후 Grounded, 공중 공격 종료 후 Fall, 피격 종료 후 Grounded를 확인했다. Goblin은 피격 종료 시 복귀·추적·재공격, Flying Eye는 복귀·추적으로 전이했다. 2026-12-04 `InGame` 직접 실행에서 데몬 슬라임이 회복 중 피격된 뒤 경직 모션을 끝내고 Approach로 복귀했다. 검증 구간 Console에는 기존 직접 실행 문제인 `InGameUI.Awake()`의 Managers 참조 오류 1건이 기록됐다.

### 4.29 공격 SO 수명과 Combat Editor 진입점

- 네 AttackHandler의 `Instantiate`·`Destroy`를 `AgentAttackHandler`로 모았다. 공용 기반이 장착 항목마다 복제본을 한 번 생성해 보관하며, Controller가 현재 State를 종료한 뒤 제거한다. 파생 Handler가 장착 원본과 공격 선택·비용·간격을 관리한다.
- Handler별 Inspector 클래스 네 개를 상속 대상 공용 Inspector 하나로 교체했다. Combat Editor는 기존 인터페이스에서 장착 원본을 조회해 피해량·오프셋·크기를 편집한다.
- 2026-12-04 Unity 컴파일 오류 0건. Agent Prefab 8개와 `InGame` 배치 5개의 장착 SO GUID·순서·Animator 타입·후퇴 플래그·Override가 전후 일치했다. 공용 Inspector가 다섯 대상에 연결됐으며 Combat Editor에서 Player 4개, Goblin·Skeleton 각 2개, Flying Eye 1개, 데몬 슬라임 2개의 원본 항목과 Missing Script 0건을 확인했다.
- `InGame` Play에서 Player 지상 1→2→3타의 비용 0.3이 한 번만 차감되고 공중 공격은 모션 타입 3으로 종료됐다. 피격·사망·공격 중 직접 제거에서 공격 모션값과 콤보 입력 구독이 정리됐다. Goblin·Skeleton의 배후 공격 정상 종료 간격 1초, Flying Eye Attack1·2의 후퇴 종료 기준 1.5초와 Attack3의 공격 종료 기준 1.5초를 확인했다. 데몬 슬라임은 점프 3.5초와 Cleave 1.5초를 각 회복 진입부터 적용했고 회복 중 경직을 확인했다.
- 같은 장착 원본을 쓰는 Goblin·Flying Eye 두 개체에서 복제본이 독립적이었다. 비활성화·재활성화 시 복제본을 재사용했다. 피격·사망 전이에서 현재 공격을 정리했고, 개체를 제거하면 해당 복제본만 해제됐다. `InGame` 직접 실행에서는 기존 Managers 참조 문제로 `InGameUI.Awake()`와 `PlayerController.OnDeathFinished()` 오류가 재현됐다.

### 4.30 지상·비행 몬스터 공격 선택 공용화

- `MonsterAttackHandler<TAttack>`에 실행 전략 등록, 거리별 균등 후보 선택, 공격 예약과 현재 실행의 분리, 다음 공격 가능 시각 계산을 모았다. 파생 Handler는 거리 계산·실행과 간격 시작 시점을 담당한다. Player와 데몬 슬라임은 기존 선택 흐름을 사용한다.
- 2026-12-04 Unity 컴파일 오류 0건. Agent Prefab 8개와 InGame 배치 5개의 장착 SO·Animator 타입·후퇴 플래그·Override가 전후 일치했다. 공용 Inspector에서 Goblin·Skeleton 각 2개, Flying Eye 1개의 원본 편집 항목을 확인했다.
- `InGame` Play에서 가상 키로 Player 이동을 확인했다. 지상 공격은 거리 경계에서 유효한 후보만 예약했고 경계 밖·대상 상실·간격 대기 중에는 선택을 막았다. Goblin·Skeleton의 일반·배후 공격은 정상 종료 후 각각 1초 간격을 적용했다. Goblin 배후 접근 시간 초과 후 Attack → Attack 전이에서 이전 공격을 종료하고 예약된 일반 공격을 실행했다.
- Flying Eye는 Attack3 이후 간격 대기 중 최단 사거리인 1.8까지 접근했다. Attack1·2는 후퇴 종료, Attack3은 모션 종료부터 1.5초를 적용했다. Attack1 완료 때 대상을 놓치면 상실 대기 진입부터 간격을 적용했다.
- 지상·비행 몬스터의 공격 중 피격·사망에서 실행 전략이 정리됐다. 같은 SO를 쓰는 두 개체에서 복제본이 독립적이었고, 재활성화 시 재사용했으며 개체 제거 시 해당 복제본만 해제됐다. Console에서는 InGame 직접 실행 시 기존 `InGameUI.Awake()`의 Managers 참조 오류만 재현됐다.

### 4.31 일반 몬스터 대상·대기·공격 종료 공용화

- `MonsterTargetHandler`가 Player 참조와 생존·활성·거리·시야 감지를 공유한다. 지상의 높이·수평 거리와 비행의 공격용 Collider는 각 Handler가 제공한다. `MonsterWaitState`는 이동 정지와 타이머를 맡고, Factory는 기존 State 키와 지상 Animator 콜백을 연결한다.
- `MonsterController`가 공격 종료 신호를 현재 공격 State에 전달한다. 공격별 전이와 간격은 각 Handler·TransitionRule에 둔다. 각 State의 사망·피격 규칙은 기존 Factory가 등록한다.
- 2026-12-04 Unity 컴파일 오류 0건. Goblin·Skeleton·Flying Eye의 Prefab, Detector와 공격·피격·사망 Clip의 종료 이벤트를 확인했다. Missing Script 0건.
- `InGame`에서 씬 Player 연결, 사망·비활성화·거리·벽에 따른 감지 해제와 지상 높이 초과 시 감지 유지·추적 제외를 확인했다. 세 몬스터의 순찰 대기 범위와 상실 대기 1.5초, 만료 후 복귀, 재활성화 시 대상 연결을 확인했다. 대기 만료와 재인식이 겹치면 Chase로 전환했고, 피격·사망이 재인식보다 우선했다. 지상 대기 포즈와 피격 시 해제, Hit 종료와 Death 후 제거도 확인했다.
- Goblin은 실행 복제본의 간격을 0으로 두고 정상 모션 종료 시 Attack → Attack 예약 소비를 확인했다. Skeleton은 정상 종료부터 1초를 적용했다. Flying Eye의 1.5초 간격은 Attack1·2의 후퇴 종료, Attack3의 모션 종료, 후퇴 예정 공격의 대상 상실 대기 진입에서 각각 시작됐다.
- `Title → InGameChunk`에서 가상 키 이동과 입력 해제, Goblin·Flying Eye의 Player 등록·해제·교체와 재활성화 연결을 확인했다. Console 오류는 `InGame` 직접 실행의 기존 Managers 참조 문제인 `InGameUI.Awake()`와 `PlayerController.OnDeathFinished()` 2건이었다.

### 4.32 보스 실행과 전투 구성 분리

- `BossController`가 Prefab의 전투 구성에서 FSM과 실행 의존성을 받는다. `DemonSlimeCombatSetup`이 지상 이동·접지·Animator·공격 전략과 Factory를 연결한다. 전투 구역은 `BossEncounter`, 비치명 피해의 색상 연출은 `AgentDamageFlash`가 맡는다.
- `BossAttackHandler`가 공격 추첨과 공격별 쿨타임을 관리한다. 데몬 슬라임의 SO 타입과 장착 경로는 유지하고, 공격·회복 State는 공용화했다.
- 2026-12-04 Unity 컴파일 오류 0건. Prefab·InGame 배치의 Missing Script는 0건이다. 이동 SO를 구성 컴포넌트에 이전하면서 스크립트 GUID, Stat·Proxy·Animator 참조, 장착 SO 순서·타입, 씬 Override를 보존했다. Combat Editor에는 Cleave·Jump 2개가 표시되고 거리 Gizmo 조회값은 6·12였다.
- `InGame`에서 전투 구역 38 × 18과 Y 오프셋 5, 사거리 밖 접근, 모든 공격 쿨타임 중 정지와 재개를 확인했다. Cleave 피해 2 및 Jump 착지 피해 3이 각각 한 번 적용됐다. Jump는 벽 앞에서 수평 이동을 멈췄고 구역 끝의 목표는 몸통 폭을 반영해 제한했다. 회복 진입 쿨타임은 각각 1.5초·3.5초였다.
- 회복 중 경직, 약 0.12초 색상 복원, 공격 중 비활성화 시 State·범위 표시·체력 구독 정리, 재활성화 시 복제본 재사용과 파괴 시 해제를 확인했다. 무구분 종료 신호에서는 Hit 약 0.472초에 치명타를 받으면 사망 모션 전에 제거됐다. 구분 Cue를 복원하고 State를 검사한 뒤 0.416·0.456·0.472초의 치명타에서 모두 Death 약 2.18초 후 제거됐고, 정상 Hit 종료 신호는 한 번 전달됐다.
- `Title → InGameChunk`의 임시 보스 배치에서 가상 키 입력으로 구역에 들어가 접근·공격하는 흐름과 입력 해제를 확인했다. Console 오류는 `InGame` 직접 실행에서 재현된 기존 `InGameUI.Awake()`·`PlayerController.OnDeathFinished()`의 Managers 참조 문제였다.

### 4.33 FSM 폴더 정리와 통합 검증

- Unity Editor API로 FSM 스크립트 62개를 이동해 `Controller`·`StateControl`·`Attack`과 감지·Handler·SO 경로를 정리했다. C# 스크립트·메타 127개의 내용과 GUID, Agent Prefab 10개와 InGame·InGameChunk 씬의 파일과 의존 에셋 326개가 이동 전후 일치했다.
- 2026-12-04 Unity 컴파일 오류와 검사 대상 Prefab·씬의 Missing Script는 0건이었다. Preview Scene 검사 후 원래 씬의 편집 상태를 보존했다. 공용 Inspector가 연결됐고 Combat Editor의 Player 4, Goblin·Skeleton 각 2, Flying Eye 1, 데몬 슬라임 2개 항목을 확인했다.
- `Title → InGameChunk`에서 Player Variant 등록과 가상 키 이동·점프·착지·벽 Dash를 검증했다. 지상 1→2→3타 및 종료 모션, 모션 타입 3 공중 공격, 피격 후 복귀와 사망 시 조작·공격 상태 및 구독 정리, Run 실패 처리를 확인했다.
- `InGame`에서 Goblin·Skeleton과 Flying Eye의 순찰·시야 감지·추적·상실 대기·복귀·재인식·피격·사망을 검증했다. 지상 일반·배후 공격과 Goblin 재진입, Flying Eye 세 공격의 간격과 넉백을 확인했다. Flying Eye 투사체는 소유자의 Death 진입 후에도 이동했고 대상 충돌 시 피해 2, 벽 충돌 시 피해 0으로 소멸했다. 복제본 독립·재활성화 재사용·개체 파괴 후 해제도 확인했다.
- 데몬 슬라임은 38 × 18 구역과 Y 오프셋 5, 전 공격 쿨타임 중 정지·재개, Cleave 피해 2와 Jump 착지 피해 3, 구역·벽 경계, 두 공격의 회복 진입 쿨타임 및 경직을 재검증했다. Hit 모션 약 0.472초에 치명타를 받으면 Death 모션 약 2.18초 후 제거됐다. Console 오류 3건은 `InGame` 직접 실행에서 알려진 `InGameUI.Awake()` 2건과 `PlayerController.OnDeathFinished()` 1건이었다.

### 4.34 Agent FSM 목표 구조 대조와 확장 검증

- 2026-12-05 Controller 상속·의존성, State 종료와 공격 복제본 수명, 보스 전투 구성·팩토리, Combat Editor 연결을 실제 코드·Prefab과 대조했다. Unity 컴파일과 Prefab 10개·씬 2개의 Missing Script를 확인했다. 오류와 누락은 0건이었다. Combat Editor 목록은 Player 4, Goblin·Skeleton 각 2, Flying Eye 1, 데몬 슬라임 2개였다.
- 임시 Skeleton Variant에서 가상 키 이동·입력 해제와 대기 → 추적 → 공격 → 복귀, Variant SO의 피해 4를 확인했다. 메모리에서 장착한 새 지상 공격 전략은 실제 Cue에서 피해 3을 한 번 적용했다. 각 실행 복제본은 개체 제거 후 해제됐다.
- 데몬 슬라임의 Factory가 만든 상태 목록과 접근 전이 규칙에 체력 조건 페이즈를 Play 중 추가했다. 한 번 진입·종료한 뒤 기존 공격과 회복으로 이어졌고, 별도 장착한 임시 Cleave SO가 피해 1을 적용했다. 사망 모션 종료 후 보스와 복제본이 제거됐다.
- 검증용 에셋·가상 입력을 정리했다. `InGame` 직접 실행의 기존 Managers 참조 오류가 재현됐다. 전후 구조와 확장 검증 결과를 보존하고, 다음 작업인 데몬 슬라임 전투 확장 계획에 전략 Cue와 회복 동작 연결 지점을 반영했다. [리팩토링 결과](../Work/Result/Agent_FSM_Refactoring_Result.md)

### 4.35 일반 몬스터·보스 공격 Handler 공용화

- `EnemyAttackHandler<TAttack>`가 장착 전략 등록, 사거리·쿨타임 후보 선택, 예약·실행·종료를 맡는다. `EnemyAttackSO`에 갱신과 Animation Event 전달을 모았다. 지상·비행은 개체별로 쿨타임을 공유하고, 보스는 회복에 진입할 때 완료한 장착 공격의 쿨타임을 적용한다. [공격 전략 구조](../Architecture/Attack_Strategy_Architecture.md)
- 2026-12-05 Unity 컴파일 오류는 0건이었다. Agent Prefab 10개와 `InGame`의 Missing Script는 0건이다. 장착 순서·Animator 타입·후퇴 Override를 확인했다. Combat Editor 항목은 Player 4, Goblin·Skeleton 각 2, Flying Eye 1, 데몬 슬라임 2개였다. 보스 거리 Gizmo는 원본 6·12를 읽었고, Play 중 Cleave 복제본을 7로 설정하자 원본 6을 유지하며 7을 표시했다.
- `InGame`에서 가상 키 이동·해제와 Player 지상·공중 공격을 확인했다. Goblin·Skeleton의 일반·배후 공격은 각각 피해 2와 모션 종료 기준 1초 간격을 적용했다. Goblin은 배후 실패에서 이전 공격을 정리한 뒤 예약한 일반 공격으로 바로 진입했고, 배후 준비 중 대상을 잃으면 상실 대기로 전환했다.
- Flying Eye의 돌진·사각형 타격·투사체 피해는 각각 2·3·2였다. Attack1·2는 후퇴 종료, Attack3은 모션 종료, 후퇴형 공격의 대상 상실은 상실 대기 전환부터 1.5초 간격을 적용했다. 피격·비활성화 시 실행을 정리하고 재활성화 때 복제본을 재사용했다. 사망 후 해당 개체의 복제본만 해제됐다.
- 데몬 슬라임은 Cleave 피해 2와 Jump 착지 피해 3을 각각 한 번 적용했다. 두 공격의 회복 시간은 0.6·0.5초, 회복 진입 기준 쿨타임은 1.5·3.5초였다. 사거리 경계, 한 후보 선택, 두 후보 1,000회 추첨에서 각 500회, 전 공격 쿨타임 중 정지와 재개, 회복 중 경직·사망, 비활성화·재활성화 시 복제본 수명을 확인했다.
- 가상 키와 Play 검증용 오브젝트를 정리했다. Console에는 `InGame` 직접 실행의 기존 Managers 참조 오류인 `InGameUI.Awake()`와 `PlayerController.OnDeathFinished()`가 각각 1건 기록됐다.

### 4.36 공격 타격 배열과 Player 비용 분리

- `AgentAttackSO`에 공통 `AttackData`를 두고 피해량·오프셋·크기를 `AttackHitData` 배열로 저장한다. Combat Editor는 같은 배열 경로로 항목을 읽으며, `IAttackBoxSource`에서 사각형 편집 지원과 오프셋 기준을 확인한다.
- Unity Editor API로 공격 SO 11개와 타격 항목 13개를 이전했다. 이전 값·순서·GUID와 Prefab·씬의 장착 참조를 대조했다. Player 전용 비용은 지상 0.3, 공중 1이다. Combat Editor에서 기존 항목 수와 피해량을 확인했고, 메모리 복제본의 콤보 2타 편집을 저장해 선택 항목만 바뀌는 것을 확인했다.
- 2026-12-05 `InGame`에서 가상 키로 Player 지상 콤보의 1·2타 피해 1·2와 3타의 피해 1씩 네 번을 확인했다. 공중 공격과 각각의 진입당 비용, 비용 부족 시 진입 차단을 확인했다. Goblin 일반, Skeleton 배후, Flying Eye 세 공격, 데몬 슬라임 Cleave·Jump의 피해도 유지됐다. Unity 컴파일 오류는 0건이며 Play Console에는 기존 `InGameUI.Awake()` 참조 오류 1건이 기록됐다.

### 4.37 Player 능력치 분리·피격 무적·공용 이동 정리

- `AgentStatData`에는 최대 체력을 둔다. Player 기본 Prefab과 Variant에 새 `PlayerStatData`를 연결하고 기존 체력 10·스태미나 10·초당 회복률 1과 무적 0.5초를 확인했다. 몬스터·보스 SO 4개의 GUID·체력과 Prefab 참조를 보존했다.
- 2026-12-06 `InGame`에서 같은 프레임의 두 타격과 체력 알림 중 재호출을 검증했다. 2 피해와 첫 넉백만 적용됐다. 무적 중 함정 접촉·투사체 충돌과 일시정지, 무적 만료 직후 재피격과 0초 설정의 연속 피해, 치명타의 `DeathState` 전이를 확인했다.
- 이동 스크립트 10개의 GUID와 Agent Prefab 10개의 스크립트 참조가 이동 전후 일치했다. 가상 입력으로 Player 이동·5유닛 대시를 확인했고 Goblin·Skeleton 순찰과 Flying Eye XY 비행을 확인했다. 데몬 슬라임 JumpAttack은 도약 후 실제 착지에서 피해 3, Cleave는 피해 2를 적용했다. 공격 중 피해와 회복 중 경직을 확인했다.
- 이동 전후 Unity 컴파일 오류와 Prefab Missing Script는 0건이다. `InGame` 직접 실행에서는 기존 Managers 연결 오류인 `InGameUI.Awake()`와 `PlayerController.OnDeathFinished()`가 재현됐다.

### 4.38 보스 공격 장착과 지상 전략 공용화

- 공용 `BossAttackHandler`가 `BossAttackSO`와 Animator 타입을 장착한다. 지상 Cleave·JumpAttack은 개체별 이동·타격 설정으로 실행되며, Jump만 공중 모션 콜백을 사용한다.
- 데몬 슬라임 Prefab의 장착 컴포넌트와 두 공격의 스크립트·SO GUID, Animator 연결, 타격 배열, `InGame` 구역 38 × 18 및 Y 오프셋 5를 대조했다. 거리 Gizmo 등록과 조회값 6·12, Combat Editor의 사각형 타격 2개를 확인했다. Scene 뷰 캡처에서는 청록색 거리선과 라벨을 확인하지 못했다. 컴파일 오류와 데몬 슬라임 Prefab·씬 인스턴스의 Missing Script는 0건이다.
- 2026-12-06 `InGame`에서 가상 이동 입력으로 Jump 착지 피해 3, Cleave 피해 2, 회복 진입 쿨타임 3.5·1.5초와 회복 중 경직을 확인했다. 치명타 뒤 늦은 경직 Cue를 전달해도 사망 모션 종료에 맞춰 제거됐다.
- Play 중 별도 지상 Motor·Animator·타격 Handler에 같은 SO 두 개를 장착했다. 빈 슬롯과 호환되지 않는 이동 구성을 제외하고, 복제본·쿨타임과 Play Gizmo 슬롯이 개체별로 독립적임을 확인했다. 도약 시 고정한 X로 착지, 벽 앞 수평 정지, 착지 타임아웃의 피해 차단, 중단 시 공중 모션·표시·속도 정리를 확인했다. Console에는 `InGame` 직접 실행의 기존 `InGameUI.Awake()` 참조 오류가 세션마다 1건씩 기록됐다.

### 4.39 Agent Setup 구조 통일과 일반 몬스터 실행 공용화

- `PlayerSetup`과 지상·비행 `MonsterSetup`이 부품과 Factory를 연결한다. 두 일반 몬스터는 같은 `MonsterController`에서 Player 연결·상태 실행·공격 종료와 실행 SO 해제를 처리한다. 사망·피격 우선순위와 대상 재인식 등록은 `MonsterTransitionRules`에 모았다.
- 2026-12-06 `Title → InGameChunk`에서 Player 초기 상태·HUD·이동·점프·벽 Dash·지상 콤보·공중 공격·피격 무적·Run 실패를 검증했다. `InGame`에서 지상 일반·배후 공격, 비행 세 공격과 후퇴·피격 넉백, 데몬 슬라임 Cleave·Jump 착지·회복 및 사망을 확인했다.
- Prefab 10개·씬 4개의 Missing Script와 컴파일 오류는 0건이다. Player 지연 등록·교체·해제와 몬스터 재연결, 실행 SO 재사용·파괴, 기존 Override와 EditMode 테스트 1건을 확인했다. `InGame` 직접 실행의 기존 UI 참조 오류는 재현됐다. [작업 전후와 검증 결과](../Work/Result/Agent_Setup_Refactoring_Result.md)

### 4.40 데몬 슬라임 BigAttack·Howling 추가

- `GroundedBossBoxAttackSO`에서 사각형 타격 호출과 전략 완료를 분리했다. BigAttack은 내려찍기 피해 3과 빈 Sprite 검기 피해 2를 적용하며, Howling은 활성 구간에 틱당 피해 1을 적용한다. Animator 타입 3·4와 공격·회복 Clip은 기존 `BossAttackHandler`와 회복 State를 사용한다.
- 2026-12-06 `InGame` Play에서 가상 이동 입력과 실제 Animation Event를 사용했다. 검기가 좌우로 발사되고 대상·벽·수명 조건에서 소멸했다. 검기가 무적 구간에서 내려찍기 피해나 넉백을 중복 적용하지 않았으며, 보스가 비활성화된 뒤에도 발사된 검기는 수명을 마쳤다. Howling은 첫 타격을 모션 약 0.32초에 적용하고 약 0.57초 간격으로 재타격했다. 범위 이탈·비활성화·사망 뒤에는 피해가 이어지지 않았다.
- Cleave 피해 2, Jump 착지 피해 3, 두 신규 모션의 회복·쿨타임, 회복 중 경직과 사망 제거를 확인했다. Combat Editor 사각형은 4개이며 거리 Gizmo가 조회하는 값은 6·12·9·4다. 보스·검기 Prefab과 InGame 보스 인스턴스의 Missing Script 및 컴파일 오류는 0건이다. `InGame` 직접 실행의 기존 `InGameUI.Awake()`·`PlayerController.OnDeathFinished()` 참조 오류가 재현됐다.
- 검기 Prefab에 데몬 슬라임 색으로 맞춘 `Wind Blade`를 연결했다. `InGame`의 실제 BigAttack Cue에서 비행 프레임 전환과 좌우 반전, 대상 충돌 후 소멸을 확인했다. 검기 피해 2와 내려찍기·검기 중첩 방지도 확인했다.
- 검기 높이를 보스 대기 모션의 약 1.5배로 키우고, 발사점을 조정해 바닥 위에서 `2.9 × 7.8` 사각형으로 전진하게 했다. `InGame`에서 Player를 정면 점프 정점 높이와 배후에 각각 배치해 피해 2와 피해 없음을 확인했다. 좌우 발사, 벽 충돌과 소멸, Flying Eye 원형 투사체의 벽 충돌도 확인했다. 가상 점프 입력은 실행되지 않아 점프 동작 자체는 미검증이다.

### 4.41 데몬 슬라임 Howling 전조와 넉백

- Howling 준비 프레임을 0.6초 늘렸다. 첫 타격 Cue는 0.91초이며, 준비 중에는 동일한 타격 사각형을 Game 뷰에 표시한다. 활성 구간 0.6초, 틱당 피해 1, 검사 간격 0.55초, 회복 0.4초, 회복 진입 기준 쿨타임 5초를 적용한다.
- Howling SO에 기본 넉백의 2.5배를 설정했다. 피해를 수락한 경우에만 보스 좌우 바깥쪽으로 밀어내며, Cleave는 기존 피해 2와 기본 넉백을 적용한다.
- 2026-12-07 `InGame` Play에서 실제 Animation Event와 가상 입력으로 근접 Dash와 범위 가장자리 걷기 회피를 확인했다. 계속 범위 안에 둔 Player는 약 0.56초 간격으로 피해 1을 두 번 받았다. 첫 타격에 범위 밖으로 밀려난 경우와 무적인 경우는 추가 피해·넉백이 없었다.
- 준비 중 사망·비활성화 시 전조가 숨겨지고 활성 중 비활성화 시 반복 타격이 끝났다. 회복 진입·쿨타임, Prefab 참조와 컴파일을 확인했다. `InGame` 직접 실행에서 기존 `InGameUI.Awake()`·`PlayerController.OnDeathFinished()` 참조 오류가 재현됐다.

### 4.42 데몬 슬라임 타격 전조 진행 표시

- Howling과 BigAttack 내려찍기는 실제 타격 사각형의 외곽선을 표시한다. 공격 Clip의 진행 곡선에 따라 반투명 빨간 면이 중앙에서 확장되며, 타격 Event 또는 공격 종료 시 두 표시를 함께 숨긴다. 범위는 장착 SO의 오프셋과 크기를 읽는다.
- 2026-12-07 `InGame` Play에서 두 공격의 채움 증가, 타격 사각형 일치, BigAttack 좌측 반전, Cue 직전 체력 유지와 Cue 이후 피해 1·3을 확인했다. 준비 중 비활성화 시 표시가 정리됐고 컴파일과 Prefab 참조를 확인했다.

### 4.43 데몬 슬라임 BigAttack 검기 경로 전조

- 내려찍기 사각형을 채우는 동안 검기 이동 구간을 옅은 주황색 띠로 표시한다. 검기 발사 위치·방향과 공용 충돌 상자 계산을 사용해 시작점과 높이를 맞추고, 지형 충돌이나 수명 기준 최대 이동 거리에서 띠를 끝낸다.
- `InGame` Play에서 좌우 검기가 내려찍기 밖의 Player에게 피해 2를 주고, 가상 입력으로 배후에 대시하면 두 판정을 피하는 것을 확인했다. 장애물 없는 구간에서 이동 거리 12와 전조의 시작·끝·높이가 실제 검기 판정과 일치했고, 벽 앞에선 띠 끝과 검기 정지점이 일치했다.
- 발사 위치가 막힌 경우는 내려찍기만 표시했다. 보스 위치 이동에 두 범위가 따라갔으며, 타격 Cue·사망·비활성화에서 두 표시가 정리됐다. 화살표를 제거한 뒤 검기 띠와 내려찍기 채움, 타격 Cue, Howling 표시, 비활성화 정리를 다시 확인했다. 컴파일과 Prefab 연결을 확인했으며, `InGame` 직접 실행 시 기존 `InGameUI.Awake()` 오류가 재현됐다.

### 4.44 데몬 슬라임 타격 전조 DOTween 전환

- 외곽선과 채움에 기존 LineRenderer를 사용한다. DOTween이 채움 진행률을 선형으로 갱신하고, 보스 위치가 바뀌면 현재 진행률로 범위를 다시 그린다. BigAttack과 Howling SO의 전조 시간은 각 타격 Cue에 맞춰 0.91초로 설정했다. 타격이나 중단 시 트윈을 종료한다.
- 2026-12-07 `InGame` Play에서 BigAttack 0.915초, Howling 0.911초에 표시가 정리됐다. 보스 이동 후 진행률 유지, 검기 띠 14.9 × 7.8, 검기 피해 2와 Howling 첫 타격 피해 1, 비활성화 시 트윈 제거를 확인했다. 컴파일은 통과했고 `InGame` 직접 실행의 기존 UI·Player 종료 참조 오류가 관찰됐다.

### 4.45 Flying Eye 범위 표시 제거와 보스 전조 단순화

- Flying Eye의 돌진 경로·타격 사각형·투사체 조준선을 제거했다. 보스 전조는 준비 시작 때 범위를 한 번 계산하고, DOTween이 전달하는 값으로 채움을 그린다.
- 2026-12-07 `InGame` Play에서 표시 없이 Flying Eye 피해 2·3·2와 투사체 발사, Attack1·2 후퇴를 확인했다. BigAttack과 Howling은 약 0.91초의 타격 Cue와 중단 때 표시가 정리됐다. Unity 컴파일과 Flying Eye Variant의 장착 공격·Missing Script를 확인했다.

### 4.46 투사체 판정 크기를 프리팹 Collider로 통일

- ProjectileDataSO의 Radius와 두 에셋의 저장값을 제거했다. 원형 탄환은 CircleCollider2D의 월드 반지름과 오프셋으로 이동 경로를 검사한다. Flying Eye 탄환 프리팹의 반지름은 0.08이다.
- 2026-12-07 `InGame` Play에서 Flying Eye 탄환과 검기가 각각 피해 2를 적용했다. 오프셋을 적용하고 월드 반지름을 0.24로 키운 탄환을 검증해 벽 정지 위치와 소멸을 확인했다. 컴파일은 통과했다.

### 4.47 투사체 트리거 충돌로 단순화

- 탄환과 검기에 키네마틱 Rigidbody2D를 연결했다. 첫 유효 접촉이 장애물이면 소멸하고, 피해 대상이면 피해를 전달한 뒤 소멸한다. 검기의 경로 전조 계산은 보스 공격 전략이 담당한다.
- 2026-12-07 `InGame` Play에서 실제 발사된 탄환과 검기의 피해 2를 확인했다. 테스트용 정적 벽에 탄환과 좌우 검기를 막았을 때 뒤의 Player는 피해를 받지 않았고, 벽 충돌과 수명 만료 뒤 소멸 모션 및 제거를 확인했다.

### 4.48 데몬 슬라임 착지 후 어깨 탄환

- 실제 착지 알림으로 체력 구간을 확정하고, 회복 중 반원 준비탄을 순차 발사한다. 초기 설정은 50% 초과 5발 × 1회, 50% 이하 5발 × 2회다. 어깨 탄환은 씬 풀에서 대여하고, 회복 중단 때 준비탄을 회수한다. 발사된 탄환은 자체 소멸 Clip 종료까지 유지된다.
- 2026-12-07 `InGame` Play에서 착지 피해 3, 5발·10발, 5개 체력 구간의 경계와 목록 순서, 발사 사이 재조준을 확인했다. 회복 중 체력 회복과 착지 시간 초과, 벽 앞 배치와 경직·사망·비활성화에 따른 중단을 검증했다.
- Fireball 재대여, Player 피해 1, 벽 차단·수명 만료를 확인했다. Cleave·BigAttack·Howling과 Flying Eye 탄환·좌우 검기를 회귀 검증했다. 컴파일은 통과했으며 `InGame` 직접 실행에서 기존 `InGameUI.Awake` 참조 오류가 재현됐다.

### 4.49 어깨 탄환과 공용 투사체의 종료 책임 분리

- `AgentProjectile2D`는 발사 후 이동·타격·소멸과 기본 파괴를 처리한다. Fireball의 `PooledProjectile2D`가 풀 반환을 맡고, 어깨 탄환 컴포넌트가 발사 전 표시를 담당한다.
- `InGame` Play에서 5발·10발, 경직 중 준비탄 회수, Fireball 재대여·벽 충돌·Player 피해 1, 검기·Flying Eye 탄환의 소멸 후 파괴를 확인했다. Unity 컴파일과 Fireball Prefab 연결을 확인했다.

### 4.50 보스 점프와 후속 탄환 전략 분리

- 점프 공격의 실제 착지 타격에 `BossBulletAttackSO`를 연결했다. 후속 SO에서 탄환과 체력 구간별 발사 수를 정하고, `PooledBulletEmitter2D`가 기존 씬 풀로 배치와 연사를 실행한다. 회복 State는 모션과 지속 시간을 처리한다.
- 2026-12-08 `InGame`에서 체력 100% 5발과 50% 10발, 기본 회복 0.5초 종료 후 발사, 경직 중과 경직 종료 후 연사, 탄환 5개 재대여를 확인했다. 착지 시간 초과와 후속 슬롯이 빈 점프에서는 탄환을 준비하지 않았다.
- 발사기 비활성화와 대상 비활성화에서 미발사탄을 회수하고 먼저 발사한 탄은 계속 비행했다. Unity 컴파일과 데몬 슬라임 Prefab의 기존 스크립트 GUID, 어깨 참조와 발사 수치 이전을 확인했다. [후속 공격과 풀링 구조](../Architecture/Projectile_Pooling_Architecture.md)

### 4.51 데몬 슬라임 공격 클립 통합과 회복 상태 제거

- Cleave·BigAttack·Howling 회복 프레임을 공격 클립에 통합했다. 타격·발사 시점은 유지했고 클립 끝에 완료 Cue를 배치했다. JumpRecovery는 실제 착지 시 재생하는 Jump Landing으로 전환했다.
- 회복 State를 제거하고 공격 완료에서 슬롯별 쿨타임을 시작한다. 비치명 피해의 체력 감소와 색상 연출을 사용하며, 경직 조건은 별도 정의 대상으로 남겼다.
- 2026-12-08 `InGame`에서 세 통합 클립의 타격·종료와 쿨타임, 검기 생성, 점프의 실착지·빈 슬롯·시간 초과를 확인했다. 실착지에는 현재 설정으로 탄환 2발을 발사했고, 빈 슬롯 착지는 모션과 타격만 실행됐다. 착지 모션 중 준비된 BigAttack과 치명타에 의한 사망이 각각 즉시 시작됐다.

### 4.52 점프 착지 모션과 공격 완료 연결

- Animator의 `Attack` 안에서 `Jump Air → Jump Landing`으로 전환한다. 실제 착지에서 타격과 후속 발사를 한 번 시작하고, 착지 클립 0.49초의 Cue 11에서 공격을 완료하도록 변경했다.
- `InGame`에서 실제 착지와 후속 슬롯이 빈 착지 모두 모션 뒤 접근으로 전환하고 점프 쿨타임 3.5초가 시작되는 것을 확인했다. 착지 시간 초과에서는 착지 모션·타격·탄환을 건너뛰었다.

### 4.53 Cleave 연결부 중복 프레임 정리

- 공격과 회복 클립의 연결부에서 겹친 `Frame_27` 구간 0.1초를 제거했다. 타격 Cue는 0.91초를 유지하고, 완료 Cue를 1.49초로 앞당겼다.
- `InGame`에서 피해 2가 한 번 적용되고, 공격 시작 약 1.50초 뒤 접근 상태로 전환하며 쿨타임 1.5초가 시작되는 것을 확인했다.

### 4.54 점프 착지 후속 탄환 직접 호출

- 점프 공격이 실제 착지에서 `BossBulletAttackSO`를 직접 호출한다. 탄환 전략은 보스 루트의 체력과 발사기를 조회하고 발사 설정을 전달한다. Setup과 공격 Context의 착지 중계를 제거했다.
- 2026-12-08 `InGame`에서 체력 100%에 2발, 50%에 5발을 확인했다. 5발 중 마지막 2발은 착지 모션이 끝나 접근 상태로 전환한 뒤 발사됐다. 정상 착지 피해는 3이며 완료 시 쿨타임 3.5초가 시작됐다.
- 후속 슬롯 또는 발사기가 없을 때는 착지 타격과 종료가 정상 실행됐다. 착지 제한 시간 초과 때는 모션·피해·연사가 발생하지 않았다. Unity 컴파일과 Prefab 연결을 확인했고 Missing Script는 0건이었다.

### 4.55 데몬 슬라임 단발 포효와 공격 종료 이벤트 통일

- Howling은 지정 프레임에서 기존 피해와 넉백을 한 번 적용한다. 전조를 타격 뒤에도 유지하고 공격 State 종료에서 정리한다. 네 공격은 `OnFrame`에서 실행하고 `End`를 현재 전략에 전달해 완료한다.
- Big Attack 1.19초와 Howling 1.79초의 연결부 키는 직전과 같은 스프라이트를 지정해 제거했다. 각 연결부의 다음 포즈가 다름을 픽셀로 대조했고, 두 클립의 길이와 마지막 포즈 유지 시간을 보존했다. Cleave·Jump·Idle·Move·Hit·Death의 끝 키도 확인했다.
- 2026-12-08 `InGame`에서 Howling 피해 1과 넉백이 한 번 적용되고, 타격 뒤 진입하면 피해가 없으며, 전조가 공격 완료 때 정리되는 것을 확인했다. Cleave 피해 2, Big Attack 피해 3과 검기, Jump 실착지 피해 3·탄환 2발·착지 제한 시간 초과를 확인했다. 각 공격의 기존 쿨타임은 완료 후 적용됐고, Cleave 종료 직전 치명타에서 약 2.19초 사망 모션 뒤 제거됐다. Unity 컴파일과 Prefab Missing Script 0건도 확인했다.

### 4.56 보스 피격·사망 종료 이벤트 공용화

- 데몬 슬라임 Hit 0.48초·Death 2.18초의 정수 Cue를 `OnAnimationEnd()`로 교체했다. 공격 완료는 활성 전략으로, 피격·사망 완료는 공용 `AgentController`로 전달한다. 보스 전용 Cue 해석과 중계 함수를 제거했다.
- 2026-12-08 `InGame`에서 대기 중과 Cleave 1.4775초에 치명타를 각각 적용했다. 두 경우 모두 Death 애니메이션을 재생하고 약 2.19~2.20초 뒤 제거됐다. 네 공격의 정상 완료와 쿨타임 1.5·3.5·4.5·5초도 확인했다.
- Unity 컴파일, Hit·Death의 이벤트 시점과 기존 클립 GUID, 데몬 슬라임 Prefab의 Missing Script 0건을 확인했다.

### 4.57 Agent 애니메이션 이벤트 전달 공용화

- `AgentController`가 공격 프레임·공격 모션 완료·사망 모션 완료를 공통으로 전달한다. 지상·비행·보스의 공격 State는 `OnAttackAnimationEnd()`에서 기존 Handler를 호출하며, Player는 `OnAnimationEnded` 전이를 사용한다. Controller 두 곳의 중복 분기와 `IMonsterAttackAnimationEnd`를 제거했다.
- 2026-12-08 `InGame`에서 Player 콤보 1·2·3타 후 지상 복귀, 공중 4회 타격 후 낙하·착지, 피격 복귀를 확인했다. `Title → InGameChunk`에서는 Player 사망 모션 뒤 Run이 `Failed`가 됐다.
- Goblin 일반 공격과 Skeleton 배후 공격의 타격·정상 종료·1초 간격, 런타임 간격을 0으로 둔 Goblin의 재공격 예약·재진입, Flying Eye Attack2 종료 후 후퇴·1.5초 간격, Goblin 사망 모션 후 제거를 확인했다.
- 데몬 슬라임 네 공격의 타격·완료·기존 쿨타임, Jump 실착지 피해 3과 후속 탄환 2발을 확인했다. Cleave 1.4748초 치명타에 공격이 중단되고 약 2.19초 사망 모션 뒤 제거됐다.
- Unity 컴파일을 통과했다. `InGame` 직접 실행에서는 기존 `InGameUI.Awake()`와 `PlayerController.OnDeathFinished()`의 Managers 참조 오류가 재현됐다.

### 4.58 보스 후속 공격 슬롯 공용화

- 점프의 전용 탄환 슬롯을 `BossAttackSO`의 공통 슬롯으로 옮겼다. 주 공격이 모션 종료 신호로 완료되면 Handler가 종료 시 후속 전략을 한 번 호출한다. 점프는 실제 착지의 피해 판정과 착지 모션 완료 후 탄환 시작을 구분한다.
- `InGame` Play에서 착지 시 피해 3과 약 0.50초 뒤 탄환 준비를 확인했다. 체력 50% 초과에서 2발, 정확히 50%에서 5발이 발사됐으며, Cleave에 같은 전략을 임시 장착했을 때도 모션 완료 후 2발이 발사됐다.
- 빈 슬롯, 시간 초과, 완료 신호와 같은 프레임의 사망·비활성화, 중복 종료 신호를 확인했다. 시간 초과는 피해와 발사 없이 쿨타임을 시작했다. Unity 컴파일과 에셋 GUID 보존을 확인했다. `InGame` 직접 실행의 기존 Managers 참조 오류는 재현됐다.

### 4.59 지상 보스 공격 완료 처리 정리

- 타격 옵션의 사용처가 사라진 `Finish()`를 제거했다. Cleave와 점프 착지 모션 종료는 `TryComplete()`를 호출하고, 점프 착지 시간 초과는 해당 물리 스텝에서 수평 이동을 멈춘 뒤 완료 처리한다.
- Unity 컴파일과 `InGame` Play를 확인했다. Cleave와 Jump는 타격 후 정상 종료했고, 착지 시간 초과는 피해와 후속 탄환 없이 접근 상태로 전환하고 쿨타임을 시작했다.

### 4.60 보스 공격 패턴화

- 2026-12-14. Inspector에서 기존 공격을 조합하고 조합별 간격을 조정할 수 있도록 패턴 SO와 개체별 Runner를 연결했다. 슬롯·Animator 타입·공격 SO 복제 수명은 기존 경로에 두고, Runner가 패턴 선택·진행과 재사용 시각을 맡는다. [공격 전략 구조](../Architecture/Attack_Strategy_Architecture.md#보스-공격)
- Unity에서 패턴 6개, Animator 태그 6개, 사각형 타격 항목 4개와 Missing Script 0개를 확인했다. 보스방 Play에서 단독 공격, 두 연계, 동일 SO 재진입, 실제 착지 탄환과 검기, 착지 시간 초과, 구역 이탈·재진입, 비활성화·재활성화, 모션 완료 직후 보스 사망을 확인했다. 연계 B의 쿨타임이 남은 상태에서도 단독 BigAttack이 시작됐다.
- 런타임 대상 교체는 임시 Player 준비 단계에서 중단됐다. 초기화를 마친 Player를 사용하는 재검증은 4.61절과 결과 문서에 기록했다. [공격 패턴화 결과](../Work/Result/Boss_Attack_Sequence_Result.md#검증)

### 4.61 보스 취소 판단과 몬스터 공격 선택 분리

- 보스 패턴의 취소 판단을 `BossAttackHandler.UpdateSequence`로 옮겼다. Handler가 초기화 시 받은 체력·구역 참조를 조회하고, Controller는 전이 평가 전에 호출한다. 취소는 Attack 종료 전에 처리돼, 진행 중인 단계가 Runner의 완료 경로로 들어오는 방어 분기를 제거했다.
- 두 몬스터가 공유하는 자동 후보 선택과 쿨타임을 `MonsterAttackHandler`에 뒀다. 보스는 공통 슬롯 등록과 직접 예약을 사용한다. 중복 장착은 복제 전에 제외하고, Editor Play 초기화에 한해 중복 원본과 제외 패턴을 한 경고에 모은다. [공격 전략 구조](../Architecture/Attack_Strategy_Architecture.md)
- 2026-12-14. 본 변경의 Unity 컴파일과 데몬 슬라임 Prefab의 참조·Missing Script를 확인했다. 보스방 Play 한 세션에서 Cleave·연계 B, 모션 중·단계 사이 이탈, Player·보스 사망, 보스 비활성화·재활성화, 실행 중 Player 교체를 확인했다. 잘못된 패턴 구성은 경고 한 번과 후보 제외로 확인했다. Goblin과 Flying Eye는 사거리 안의 후보로 공격하고 재사용 시각 이후 다음 공격을 시작했다.
- 마무리에서 `MonsterAttackHandler`를 GUID를 유지해 `Monster/Attack/`으로 옮겼다. 제외 사유는 Editor 전용 메서드에 모았다. `HasSequence`는 Player 교체로 취소한 뒤 Idle 전이 전까지 들어올 수 있는 물리 실행과 Animation Event를 막는다. 업데이트된 연계와 경고, Prefab 세 종의 확인 결과는 결과 문서에 남겼다. [공격 패턴화 결과](../Work/Result/Boss_Attack_Sequence_Result.md#검증)
- 미검증 항목 없음.

### 4.62 보스 패턴 등록 경고 단순화

- 패턴 등록 중에만 단계의 장착 슬롯을 검사한다. 개별 제외 사유를 모으는 `WarnInvalidSetup`을 제거하고, 등록된 패턴이 0개일 때만 Editor Play 초기화에서 한 번 경고한다. [공격 전략 구조](../Architecture/Attack_Strategy_Architecture.md#보스-공격)
- 2026-12-15. Unity 컴파일이 통과했다. 보스방 Play에서 중복 장착으로 제외되는 패턴과 정상 패턴을 함께 지정했을 때 후보 1개·경고 0회, 제외되는 패턴만 지정했을 때 후보 0개·경고 1회를 확인했다. 시험 설정은 Play 중에만 적용했다.

### 4.63 데몬 슬라임 거리별 패턴 선택

- 원거리에서 개별 쿨타임으로 공격이 끊기는 문제를 줄이기 위해 Sequence로 시작 거리를 옮기고 공통 회복만 남겼다. 첫 공격이 다른 후보를 우선한다. 일반 몬스터의 거리 계약은 MonsterAttackSO로 분리했다.
- Prefab에 A·B·C를 연결하고 단독 Sequence 4개를 삭제했다. 컴파일과 세 Prefab의 참조, Gizmo 입력값과 거리 경계별 후보를 확인했다.
- 보스방 Play에서 C 도중 구역 이탈 후 재진입해 A의 Cleave 3회와 약 0.8초 후 B 시작을 확인했다. Goblin은 공격 후 약 1초, Flying Eye는 후퇴 후 약 1.5초에 다시 공격했다. Play 종료 후 Scene과 저장 파일 변경은 없었다.
- 중거리 교대·원거리 반복의 실제 Play와 Gizmo 화면 표시는 검증 필요. Play 진입 무렵 Unity Inspector의 SerializedObjectNotCreatableException 4건이 기록됐다. 원인은 확인하지 못했다.

### 4.64 데몬 슬라임 교전 준비와 전투 구역 고정

- Player 몸통이 수평 경계를 완전히 통과하면 `BossEngagement`가 교전을 알린다. 보스방에서 장벽이 닫히고 카메라가 중앙으로 이동하는 동안 보스는 Idle에 머문다. 구역 이탈에 따른 연계 종료를 제거했다.
- Unity 컴파일과 보스 Prefab·두 Scene의 교전 참조를 확인했다. 보스방에서 몸통 일부만 진입하면 대기했고, 완전 진입 시 장벽과 카메라가 전환됐다. 준비 중 Player 점프·공격과 교전 후 1.007초에 첫 공격 진입을 확인했다.
- 보스방에서 걷기·점프·피격 시 양 끝 통과가 없었다. 카메라 투영 범위는 16:9에서 X 11.11~28.89, 16:10에서 X 12~28로 양쪽 장벽을 포함했다. 피격 흔들림과 기준 위치 복귀를 관찰했다.
- Player 사망, 보스 비활성화, `Health.TakeDamage`로 치명타 적용 후 Death 진입에서 장벽 해제와 Player 추적 복구를 확인했다. 재시작 시 장벽은 열려 있었다. 검증 후 Play를 종료했고 Scene과 저장 파일 변경은 없었다.
- InGame은 검증 당시 폭 12와 장벽·카메라를 연결했으나 현재 Scene은 폭 38이며 두 연결이 없다. 당시 Managers 없이 교전, Dash 후 지상 복귀, Player 사망 시 해제를 확인했다. 기존 HUD의 Missing Script와 `UINotificationController`·`InGameUI`·`PlayerController.OnDeathFinished`의 참조 오류가 발생했다. Scene 전환 무렵 Unity Inspector에서도 `SerializedObjectNotCreatableException`이 기록됐다.
- 검증 필요 항목은 전투 중 Player 교체, 처치 기록이 있는 맵 복귀, 정상 공격만으로 처치하는 전체 전투, 실제 화면 비율별 연출과 등장음 청취다.

### 4.65 적 공격 시작음을 공격 SO로 이동

- 보스·FlyingEye·Skeleton이 공격마다 다른 소리를 내도록 `MonsterSoundEmitter`의 대상별 공격 Cue를 지우고 `EnemyAttackSO._startSound`로 옮겼다. 상태 타입 검사 대신 `EnemyAttackHandler.BeginAttack`이 `IEnemyAttackEvents.AttackBegan`으로 시작한 복제본을 알린다. 새 공격은 SO에 Cue만 지정하면 되고 Emitter·Prefab은 바뀌지 않는다.
- Unity 컴파일과 적 공격 SO 11개의 Cue, Agent Prefab 7개의 Missing 0건을 확인했다. Play의 실제 교전에서 Goblin·Skeleton·FlyingEye 공격 7종과 DemonSlime 4종이 각자의 클립을 냈고, 보스 연계 공격은 단계마다 냈다. Play 종료 후 Scene 변경은 없었고 저장 파일은 백업으로 되돌렸다.

### 4.66 보스 타격음과 투사체 발사·적중음

- 시작음만으로는 타격 순간이 비어 보스 지상 공격 공용 기반 `GroundedBossBoxAttackSO`에 `_impactSound`를 두고 타격 적용 때 재생했다. 점프 공격의 착지음 필드는 이 공용 칸으로 합쳤다. 후속 공격은 투사체가 소리를 내도록 `ProjectileDataSO`에 발사음·적중음을 두고 `AgentProjectile2D`가 발사·충돌 때 재생한다. 수명 만료 소멸은 소리를 내지 않는다.
- Unity 컴파일과 공격 SO 4개·투사체 설정 3개의 Cue 연결을 확인했다. 보스방 Play 교전에서 Cleave·Howling·BigAttack 타격 프레임과 JumpAttack 착지의 타격음, 검기 발사·적중음, 어깨 탄환 2발(체력 100% 구간)의 발사·적중음을 확인했다. 맵 5에서 FlyingEye 원거리 탄의 발사·적중음을 확인했다. Play 종료 후 Scene 변경은 없었고 저장 파일은 백업으로 되돌렸다.

### 4.67 보스방 전투 구역과 카메라 수평 추적

- Scene의 `BossArena`로 진입과 이동 경계(X 6~30)를 옮겼다. 장벽 외곽 X 5.5~30.5, 중심 Y 2.5로 Player 추적 범위를 제한한다. 테스트용 InGame Scene을 삭제했다.
- 컴파일과 보스 Prefab·보스방 교전 참조를 확인했다. 직접 Play에서 몸통 X 5.18~6.18일 때 Idle과 열린 장벽을 확인했다. 재검증 시 Player 입력 액션의 장치를 가상 키보드로 지정해 방향 전환을 확인했다.
- 2026-12-16 보스방 Play에서 일부 진입 후 되돌아갔다. 6.88초에 완전히 진입하고 준비 중 점프했다. 7.88초에 Approach, 8.57초에 Attack으로 전환됐다.
- 걷기·점프·Dash·피격 중 몸통은 X 6.005~29.995 안에 머물렀다. 카메라 중심 X는 16:9에서 14.39~21.61, 16:10에서 13.50~22.50이었다. Player와 보스 도약 시 Y 2.50, 피격 흔들림 후 기준 위치 복귀를 확인했다.
- Player 리스폰 후 두 장벽이 열리고 맵 경계 X −12~38과 Player 추적이 복구됐다. 가상 장치를 제거하고 Play 종료 후 Title로 복귀했다. 보스방 Scene 해시와 저장 파일이 Play 전후 일치했다. 새 오류는 없었고 Unity AI Toolkit 계정 API 대기 경고 1건이 기록됐다.

### 4.68 데몬 슬라임 검기 경고와 두 구간 발사

- 내려찍기와 포효의 직접 타격 표시, 전용 설정과 트윈을 제거했다. 기존 검기 표시기 한 개로 두 경로를 표시하고 준비한 위치에서 동시에 발사한다. 발사음은 첫 검기에서만 요청한다.
- Unity 컴파일에 성공했고 보스·검기 Prefab에서 누락된 스크립트나 끊긴 참조가 없었다. 보스방 Play에서 보스를 X 27.5에 두고 실행 중인 패턴과 난수만 임시 조정했다. 세 번 연속 경고와 발사 높이 Y 0.67·2.52·4.62가 일치했다. 경로는 왼쪽 장벽 X 6까지 이어졌고 네 번째 준비 중 비활성화하자 두 표시가 꺼졌다.
- 첫 시도는 하단과 중단 통과 후 상단 점프 입력이 누락됐다. 두 번째는 피격으로 구역 밖에 있던 Player가 진입하지 않아 Idle에서 종료했다. 세 번째는 발 높이 3.18과 0.01에서 상단과 하단을 피해 없이 통과했다. 취소 시험으로 입력 예약을 끝낸 뒤 남은 검기에 맞아 체력이 8에서 6으로 줄었다.
- 검증 필요 항목은 세 구간 연속 무피격, 직접 타격 피해와 넉백, 화면 밖 경고 가시성, 픽셀 품질과 실제 발사음·탄환 사운드다. 새 Console 오류는 없었다. 가상 키보드를 제거하고 Play 종료 후 Title로 복귀했다. 보스방 Scene 해시와 저장 파일은 변경되지 않았다.

### 4.69 데몬 슬라임 거리 구간별 선택과 걷기 접근 제거

- Sequence의 최대 시작 거리를 복수 선택 가능한 구간으로 교체했다. Handler의 거리 분류와 에셋을 대조해 0·6에서 A·B, 6.01·9에서 B·C, 9.01·12.1·24에서 C를 확인했다. Editor에서는 유효 패턴이 없는 구간을 초기화 때 한 번 경고한다.
- 걷기 제거 전 보스방에서 가상 키보드로 진입했다. 패턴이나 난수를 바꾸지 않고 거리 13.20에서 C를 시작해 두 번 발사한 뒤 0.8초 후 C를 반복했다. 연계 중 거리를 좁히자 두 번째 검기를 발사한 뒤 거리 8.70에서 B로 전환했다. 검기 X 최솟값은 6.10이었다.
- `Approach`와 걷기 설정, Animator의 `Move`와 `IsMoving`을 제거했다. 보스가 X 20에 머무른 채 3.07초 진입 후 4.08초에 공격을 시작했다. 7.36초에 Idle로 돌아가 8.16초에 다시 C를 시작했다. 중단 점프와 하단 지상 회피에서 체력 10을 유지했다.
- 네 번째 준비 중 비활성화와 별도 교전에서 양측의 `Health.TakeDamage`를 통한 사망을 확인했다. 세 경우 모두 두 경고, 패턴과 장벽이 해제됐다. Player 사망 시 보스는 Idle, 보스 사망 시 Death로 전환했다.
- Unity 컴파일과 보스방 Scene·보스 및 검기 Prefab·Sequence 참조 검사에서 오류가 없었다. 두 Play 모두 가상 장치 제거와 종료 후 원래 보스방으로 돌아왔다. Scene 해시와 저장 파일은 각각 동일했고 새 Console 오류가 없었다.
- 검증 필요 항목은 근거리 실제 선택과 중거리 유지 시 교대, 양 끝에서 양방향 검기 도달, Gizmo 화면 표시, 누락 구간 경고와 일반 몬스터 공격 회귀다. 4.68의 세 구간 연속 무피격과 시청각·직접 타격 검증도 남았다.

### 4.70 검기 간격과 공중 Dash 회피

- 거리 누락 경고와 Runner의 구간 누적을 제거했다. Handler의 Editor 전용 코드는 Gizmo에 경계와 패턴을 제공하는 부분만 유지한다.
- 검기 판정 높이를 0.8에서 1.4로 늘렸다. 상단 또는 하단이 안전할 때 두 검기의 판정을 붙이고 중단이 안전할 때 2.75를 비운다. Player와 Dash는 변경하지 않았다.
- 보스방 Play에서 테스트 Run의 Dash를 해금하고 난수로 안전 구간 순서만 지정했다. 가상 키보드로 상단은 점프 정점에서 발 높이 3.19, 하단은 지상 0.01, 중단은 공중 Dash 1.93에서 통과했다. 중단 통과 시 수평 속도 12, 중력 배율 0이었다. 세 번 연속 회피 후 체력은 시작과 같은 10이었다.
- 컴파일과 Play에서 새 오류가 없었다. 가상 장치를 제거하고 Play 종료 후 원래 보스방으로 돌아왔다. Scene 해시와 저장 파일은 변경되지 않았다. 표시 품질·사운드·직접 타격은 검증 필요.

### 4.71 보스방 양방향 검기와 중거리 선택 검증

- 2026-12-17 가상 키보드로 교전하고 Play에서만 위치를 조정했다. 보스 X 28.38과 7.62에서 반대편 Player가 각각 검기에 맞았다. 경고 끝은 X 6.005와 29.995였다. 1920×1080 캡처에서 보스가 화면 밖에 있어도 두 경고와 비행 중 검기가 보였고 인접 경고 사이에 약 4~5픽셀의 틈이 있었다. 표시 간격은 0.04, 중단 안전 간격은 2.75였다.
- 첫 중거리 시험은 Player 사망으로 끝났다. 재시도에서는 피격 후 체력을 복구하고 공통 회복 중 거리를 7.5로 맞췄다. 패턴을 강제하지 않고 B → C → B를 확인했다. 내려찍기와 포효는 각각 피해 3과 1, 피격 직후 수평 속도 2.22와 6.71을 기록했다.
- 검기와 어깨 탄환 발사 설정에 연결된 Fire Spell Cast 3과 1이 각각 재생 중인 AudioSource에서 확인됐다. 실제 음량과 겹침은 청취하지 않았다.
- Play 종료 전 Console 오류 0건, 경고 1건이었다. 가상 키보드를 제거하고 Play 종료 후 Title로 복귀했다. 보스방 Scene 해시와 저장 파일이 검증 전후 일치했다.

### 4.72 데몬 슬라임 횡단 도약

- 원거리 검기 반복을 줄이기 위해 모든 거리에서 D를 허용했다. 기존 JumpAttack과 BounceAttack은 `GroundedBossLeapAttackSO`의 물리 이동과 지형 판정을 공유하고 서로 다른 원본으로 선택한다. 중간 착지는 Jump Landing에서 Jump Air로 돌아가며 마지막 착지에서만 공격을 완료한다.
- 2026-12-17 Unity 컴파일과 보스방·Prefab·도약 에셋의 스크립트 및 참조 검사를 통과했다. 첫 Play에서 벽 앞에 최대 0.4유닛이 남아 재도약 첫 물리 스텝부터 이동하고 벽까지 남은 거리만큼 마지막 스텝을 진행하도록 수정했다.
- 보스방 가상 입력으로 진입하고 Play 중 위치·체력을 조정했다. 재검증에서 준비 착지 X 28.39 후 21.47 → 14.53 → 7.62로 이동했다. 첫 착지 피해 2, 탄환 6발, 마지막 모션 종료 후 0.8초 회복을 확인했다. 기존 JumpAttack은 X 7.62에서 11.62로 접근해 피해 3과 탄환 2발을 적용했다.
- 발사기 진행 수로 첫 Play 체력 50%에서 3회 15발을 확인했다. 재검증 때 실행 복제본을 4회로 바꾸고 체력 50%에서 X 7.61 → 28.38, 착지 간격 약 0.9초와 20발을 확인했다. 첫 타격 후 재도약 중 비활성화하자 1.2초 뒤에도 타격은 1회, 수평 속도는 0이고 공중 모션과 교전이 해제됐다.
- 가상 장치를 제거하고 Play를 종료했다. 재검증 중 새 Console 오류가 없었고 두 세션 모두 Scene 변경 없이 저장 파일이 백업과 일치했다. Title로 복귀했다.
- 검증 필요 항목은 2회 설정의 실제 궤적, 시작 벽에서 준비 도약 생략, 착지 시간 초과 및 횡단 중 사망·대상 교체다.

### 4.73 데몬 슬라임 체력 기반 그로기

- 체력 기준에 도달한 뒤 현재 공격 단계를 마치고 한 번 반격 기회를 준다. 공용 HitState의 모션 제어와 Runner의 회복 계산을 재사용한다. Hit 클립의 0.48초 종료 이벤트와 별개로 게임 시간 기준으로 종료하며 예정된 탄환은 계속 발사한다.
- 2026-12-17 Unity 컴파일과 보스방·Prefab·Animator 참조 검사를 통과했다. 가상 키보드로 진입하고 Play에서 체력과 위치를 조절했다. 체력 16에서 C에 이어 D가 시작됐고 준비 도약 중 15에 도달했다. 최종 착지 12.187초, 그로기 진입 12.687초, 종료 13.687초, 다음 공격 14.493초를 기록했다.
- 그로기 중 가상 공격으로 체력이 14로 줄었고 종료 시각은 유지됐다. 진입 때 3발이던 마지막 연사는 5발을 마쳤다. 0.70초 경과 시 Stagger 모션의 정규화 시간 1.395, 양쪽 장벽 활성과 카메라 경계 X 5.5~30.5를 확인했다.
- Play 복제본에서 30%·0.3초로 설정했다. 체력 10에서 첫 BigAttack을 시작하고 9에서 현재 모션을 마친 뒤 두 번째 공격을 취소했다. 그로기 0.305초와 회복 0.800초 후 D를 시작했다. 별도 복제본은 그로기 중 치명적 피해에 IsHit를 해제하고 Death로 전환했다.
- 새 Console 오류는 없었다. 가상 키보드 제거와 Play 종료 후 Scene 변경이 없었고 저장 파일은 백업과 일치했다. Title로 복귀했다.
- 검증 필요 항목은 그로기 중 일시정지·교전 중단·재활성화와 착지 시간 초과 후 진입이다.

### 4.74 데몬 슬라임 전투 통합 검증

- 2026-12-18 Unity CLI에서 컴파일 실패가 없었고 보스방과 데몬 슬라임 폴더의 Prefab·SO·Animator·클립 검사에서 누락 스크립트나 끊긴 참조가 없었다. Gizmo가 읽는 거리 6·9와 A~D의 마스크 1·3·6·7을 대조했다. 일반 몬스터의 거리·쿨타임은 4.63, 화면 비율별 경계와 장벽은 4.67, 검기 회피와 경고 표시는 4.70~4.71 결과를 사용했다.
- 예외 시험에서만 위치·체력·난수와 실행 복제본 설정을 조정했다. 왼쪽 벽 X 7.605에서 횡단 2회로 첫 단계가 1이었고 X 18, 28.395에 착지했다. 도약 도중 Player를 구역 밖 복제본으로 교체하자 교전이 해제되고 수평 속도가 0이 됐다. 공중에서 치명적인 피해를 주자 Death로 전환하고 엔딩이 열렸다.
- 착지 제한을 0.17초로 줄인 실행에서 공중 대기 후 그로기 진입 순간 바닥 접촉이 참이었다. 2회·3회 설정에서 Rigidbody2D의 Y는 각각 0.011과 0.015, 수직 속도는 거의 0이었다. 그로기 중 1.3초간 일시정지했을 때 게임 시간은 55.60초로 유지됐다. 비활성화 시 IsHit와 교전이 해제됐고 재활성화 후 체력 15에서 재발동하지 않았다. 별도 시험에서 Player 교체와 사망 각각 그로기가 해제됐다.
- Player 사망 후 보스방에서 보스 체력 30, Player 체력 10, 교전 전 상태로 복귀했다. 재도전에서는 가상 방향키와 A 입력으로만 보스를 처치했다. B의 포효 도중 28.80초에 체력 15, 28.98초에 그로기, 29.98초에 Idle, 30.78초에 D, 32.84초에 Death로 전환했다. Player 체력은 6이었다.
- Run 완료와 엔딩 표시, 체력 바 해제를 확인했다. 보스방 직접 실행은 저장을 끄므로 실제 처치 후 월드 데이터를 임시 JSON에 쓰고 월드를 초기화한 뒤 해당 저장소로 GameStartService.Continue()를 호출했다. Map_06_BossRoom/DemonSlime 기록과 보스방 체크포인트가 복원됐고 보스·양쪽 장벽·체력 바는 비활성, 카메라 경계는 X -12~38이었다. 메모리 기록으로 복귀한 시험에서도 중앙 X 18까지 이동해 교전이 없었다.
- 별도 C 연계에서 위치를 조정하고 공격 입력을 넣었다. 52.41초 첫 공격과 54.02초 두 번째 공격 사이 53.93초에 첫 피해를 줬다. 반격 가능성은 확인했으나 이 시도에서 Player는 사망했다. 자연스러운 접근·회피 후 반격 여유는 밸런스 검토 대상으로 둔다.
- 세 세션 모두 Play 종료 후 Scene 변경이 없었고 저장 파일은 원본 백업과 일치했다. 가상 키보드를 제거하고 Title로 복귀했다. 종료 시 Console 오류 0건, 경고 1건이었다. 검기 픽셀 품질과 Gizmo 실제 표시, 발사음의 체감 음량과 겹침은 검증이 필요하다.

- 전투 동작 검증을 마치고 [결과](../Work/Result/Demon_Slime_Recovery_Stagger_Result.md)를 정리했다. 거리 Gizmo·검기 픽셀 품질·발사음·실전 반격 여유는 [보스전 연출](../Work/Result/Boss_Battle_Presentation_Result.md#검증)으로 이관했다.

### 4.75 지상 보스 스크립트 공용 이름 정리

- 데몬 슬라임을 잿불 악마로 교체하면 데몬 슬라임 에셋은 삭제하고 스크립트는 다음 보스들이 이어서 쓴다. 특정 보스와 무기 이름을 교체 전에 정리해 기존 전투를 비교 기준으로 삼았다.
- `Boss/DemonSlime/` 스크립트 폴더를 `Boss/Grounded/`로 옮기고 Animator·CombatSetup·StateFactory·StaggerState에 `GroundedBoss`를, 대기 State에 `BossIdleState`를 붙였다. 공격은 `GroundedBossStrikeSO`, `GroundedBossProjectileAttackSO`, `BossLaneProjectileFollowUpSO`로 바꿨다. `.meta`를 유지해 Prefab과 SO 연결을 보존했다.
- `GroundedBossStrikeSO`에 넉백 배율과 수평 밀기를 추가해 포효도 처리할 수 있게 했다. 기본값은 기존 동작과 같다. `GroundedBossHowlingSO`는 데몬 슬라임이 쓰고 있어 에셋을 삭제할 때 함께 지운다.
- 투사체 공격의 부모 클래스는 만들지 않았다. 근접 타격 유무만 다르고 타격 목록으로 구분되기 때문이다.
- 2026-12-23 Unity 컴파일 오류가 없었고 데몬 슬라임 SO 17개와 Prefab에서 누락된 스크립트가 없었다. 보스방에서 정리 전후 전투를 각각 게임 시간 약 155초씩 기록했다. 공격 5종의 타격·착지·종료 시점, 검기 높이와 경고 띠, 체력 50% 그로기 1초, 사망 처리가 일치했고 새 Console 오류는 없었다.
- Player 위치를 옮기고 체력을 채우며 자동으로 기록했다. 실제 입력으로 싸운 확인은 하지 않았다.

### 4.76 잿불 악마 연결과 데몬 슬라임 삭제

- 새 보스는 공용 지상 보스 스크립트를 그대로 쓰고, 근거리 3콤보·포효·일어남은 데이터와 Animator로 만들었다. 코드는 그림만으로 표현할 수 없는 두 곳만 바꿨다.
- `SplitProjectile2D`를 추가하고 `AgentProjectile2D`의 `Initialize`와 `Advance`를 재정의할 수 있게 했다. 벌어지는 동안 판정을 끄고 직진 시작점에서 켜 경고 띠와 피해 구간을 맞췄다.
- `GroundedBossLeapAttackSO.IsTravelLeap`을 추가해 연속 도약 전 벽으로 가는 도약만 이동 착지로 구분했다. 값은 `BossAttackContext`를 거쳐 Animator의 `IsTravelLanding`으로 전달한다.
- `Boss/DemonSlime/` 에셋과 `GroundedBossHowlingSO`를 삭제했다. 삭제 전 GUID로 검색해 다른 Scene·Prefab·데이터의 참조가 없음을 확인했다.
- 2026-12-23 삭제 후 컴파일 오류와 누락된 참조가 없었고, 보스방에서 교전부터 처치·엔딩까지 다시 확인했다. 자세한 근거는 [연결 결과](../../Character/Work/Result/Cinder_Unity_Connection_Result.md)에 있다.

### 4.77 Player 벽 붙기와 벽 점프

- `WallSlideHandler2D`·`WallJumpHandler2D`·`WallSlideState`·`WallJumpState`를 추가하고, `JumpState`의 뛰는 방식과 `JumpTransition`의 시작 조건·다음 State를 밖에서 정할 수 있게 했다.
- `PlayerSoundEmitter`의 진입 효과음을 State별 목록으로 바꿨다. 착지음은 이전 State가 Fall이나 WallSlide일 때 낸다.
- 첫 Play에서 V5의 한쪽 방향 발판 옆면에 붙는 문제가 있어 `WallDetector.IsTouchingWall`에서 통과하는 접촉을 뺐다. 기존 전방 검사의 판정은 그대로다.
- 처음에는 떨어질 때만 벽에 붙게 했으나, 반대쪽 벽에 닿고도 정점까지 기다려 늦게 느껴져 닿는 즉시 붙게 바꿨다.
- 기사 교체 때 최상위에 모인 `Knight_Anim`의 State를 `Airborne`·`WallSlide`·`Attack` 그룹으로 다시 나눴다. Play에서 콤보 3타, 1·2타 복귀, 공중 공격 뒤 착지·낙하, 피격·사망의 클립 전환을 확인했다.
- Editor에서 맵을 직접 실행하면 `EditorStartAbilities`가 모든 능력을 켠다. 검증 범위는 [벽 점프 결과](../Work/Result/Player_Wall_Jump_Result.md)에 있다.

### 4.78 불필요한 코드 정리와 피해·사망 이벤트

- [코드 규칙 점검](../../QA/Code_Rule_Audit.md)의 FSM·전투 항목을 정리했다. 작성 실수를 숨기는 검사, 결과가 같은 재검사, 파괴 직전에 참조를 비우는 코드를 지웠다. 새 클래스는 없다.
- `Health`에 `Damaged`·`Died` 이벤트를 두고, 체력 감소를 각자 계산하던 다섯 곳과 사망을 구독하던 곳이 함께 쓰게 했다. 쓰러지는 피해에서 피격음과 사망음이 함께 나는 동작은 그대로다.
- `AgentDamageFlash`는 체력을 Inspector로 받는다. `Player`·`BasicMonster`·`BasicFlyingMonster`·`Cinder` Prefab에 연결했다.
- 검증 중 Cinder의 깜빡임이 사라진 것을 찾았다. Prefab에서는 꺼져 있고 `BossController`가 실행 때마다 켜고 있었다. 켜는 코드를 지웠으므로 Prefab에서 켜 두었다.
- 2026-12-23 Play에서 실제 키로 Player의 이동·점프·공중 공격·콤보 3타·지상과 공중 Dash·벽 붙기·벽 점프를 확인했다. 피격·무적·깜빡임·사망·리스폰, Goblin·Flying Eye의 공격·피격·사망, Cinder의 공격 7종·그로기·처치, C5 엔딩, F6 처치 기록과 재입장도 확인했다. 새 Console 오류는 없었다.
- 효과음과 화면 흔들림은 이벤트 연결만 확인했고 직접 듣거나 보지는 않았다. Skeleton은 현재 맵에 없어 실행하지 않았다.

### 4.79 누르는 길이로 조절하는 점프

- 한 번 튕기던 점프를 `PlayerJumpRise2D`가 실행하는 상승으로 바꿨다. 일반 점프와 벽 점프가 함께 쓴다. 공중 공격으로 State가 바뀌어도 높이가 줄지 않도록 State와 따로 실행한다.
- 점프 입력은 `JumpRequestBuffer`가 기억하고, 발판을 벗어난 직후의 점프는 `LedgeJumpGrace`가 판단한다. 점프로 떠난 경우에는 허용하지 않아 두 번 뛰지 않는다.
- `FallSpeedLimiter2D`로 낙하 속도를 제한했다. Player 중력 배율은 2.6, 달리기 속도는 6.5, Move 동작 속도는 1.3배다.
- 쓰지 않게 된 `jumpForce`·`airMoveSpeed`·`wallJumpForce`와 관련 함수를 지웠다. 보스 도약이 쓰는 `GroundedMotor2D.Jump`는 그대로다.
- 상승 속도를 8.1로 두면 물리 계산에서 중력이 먼저 빠져 높이가 2.88유닛이었다. 8.75로 올려 3.23유닛으로 맞췄다.
- 2026-12-23 Play에서 가상 키보드 입력으로 확인했다. 높이는 짧게 0.66, 길게 3.23유닛이고 체공 시간은 약 1.1초다. 착지 전 입력, 발판 끝 점프, 상승 중 공격·Dash·피격·천장, 낙하 최고 속도, 입력 차단을 확인했다. F4의 폭 9유닛 틈은 가장 유리하게 뛰어도 닿지 않았고 Dash로는 건넜다. F1·F3·C1의 벽 점프 통로를 끝까지 올랐다. 새 Console 오류는 없었다.
- 2026-12-24 전체 맵을 가상 키보드 입력으로 확인했다. 함정과 몬스터를 끄고 숲·마을·성의 틈과 턱을 건넜고, 시작 위치가 맞지 않아 실패한 곳은 위치를 바꿔 통과했다. Dash 틈 7곳은 점프만으로 닿지 않고 Dash로 건넜다.
- C2·C3·C4·V3·V5의 벽 점프 통로를 끝까지 올랐고 C4 꼭대기의 벽 점프 뒤 Dash도 닿았다. 같은 벽에 다시 붙은 뒤 누른 점프는 실행되지 않았다.
- 가시 복귀(F2·F3·V6), 옆·아래 맵 이동, 최고 속도 낙하 중 카메라 추적을 확인했다.
- 잿불 악마의 포효와 도약 착지는 점프로 피했다. 불덩이 던지기는 처음부터 끝까지 지켜본 15번을 안전한 높이 세 종류에서 모두 피했다. 근거리 3연속 공격은 걸어서 벗어났다. 착지 뒤 흩어지는 불씨는 제자리에 서 있으면 맞는다. 좌우로 피하는 것은 시험하지 않았다.

### 4.80 지상 콤보 이어치기

1타를 보고 누르면 2타 대신 1타가 다시 나갔다. 다음 타 입력을 공격 동작 중에만 받아, 1타가 맞은 뒤 남는 시간이 약 0.1초였기 때문이다. 공격이 끝난 뒤에도 0.35초 동안 다음 타부터 시작하게 했다.

- `PlayerGroundComboAttackSO`가 마지막으로 때린 타와 끝난 시각을 기억하고 시작할 타를 정한다. 유지 시간은 공격 에셋의 `Combo Keep Time`에서 바꾼다.
- `IComboAnimation.SetComboStep`과 Animator의 `ComboStep`으로 시작할 타를 고른다. State, 전이 규칙, 입력 코드는 바꾸지 않았다.
- 타격 전에 끊긴 공격은 때린 것으로 세지 않는다.

**2026-12-24 확인:** Play에서 가상 키로 두 번째 입력 시점을 바꿔 가며 쟀다. 1타를 누르고 0.28·0.40·0.55초에 누르면 2타, 0.70초에는 1타가 나갔다. 간격을 두고 누른 1→2→3타와 3타 뒤 1타, 사이 이동, 공중 공격 뒤 1타, 피격 뒤 1타, 연타를 확인했다. 1타를 누르고 약 0.22~0.26초(60프레임)의 입력은 버려진다. 이 구간은 이전에도 있었다.

### 4.81 지상 콤보 3타 잠금

- 능력 `ComboFinisher`(3단 베기)를 추가했다. `PlayerGroundComboAttackSO`가 공격을 시작할 때 해금 여부를 조회해 이어칠 수 있는 타와 Animator의 `IsFinisherUnlocked`를 정한다.
- 능력 조회는 `PlayerAttackContext`로 전략에 전달한다. `PlayerSetup`은 State와 공격에 같은 조회 대상을 넘긴다.
- 3타 피해를 2에서 6으로 올렸다. 3타까지 한 바퀴는 약 0.95초, 2타 반복은 약 0.49초여서 피해 2로는 3타를 쓰는 쪽이 초당 피해가 낮았다. 무기 조각 2개 기준 초당 피해는 2타 반복 14.4, 3타 15.8이다(연타 간격 0.12초로 잰 시간으로 계산).
- 2026-12-24 Play에서 가상 키로 확인했다. 해금 전에는 연타와 간격을 둔 입력 모두 1→2타를 반복했고, 같은 Play에서 해금하자 바로 3타까지 나갔다. 해금 전 공중 공격은 그대로다. 고블린의 체력이 10→9→7→1로 줄어 타별 피해가 맞았다.

### 4.82 유령과 비행 돌진 공용화

- 유령의 관통 돌진을 위해 `FlyingContinuousRushAttackSO`의 돌진을 추상 클래스 `FlyingRushAttackSO`로 옮겼다. 대상 앞에서 멈추는 돌진과 뚫고 지나가는 `FlyingPierceRushAttackSO`가 같은 이동·벽 검사·종료 처리를 쓴다. 필드 이름을 유지해 `FlyingEyeAttack1.asset`은 고치지 않았다.
- 처음에는 바닥에 닿으면 멈추게 했으나, 유령이 Player보다 0.4유닛만 높아도 Player를 1.1유닛 지나 멈췄다. 관통 돌진만 남은 거리를 수평으로 이어 가게 바꿔 3.2유닛 뒤까지 지나간다. 벽에서는 멈춘다.
- 대상이 Player 하나이므로 피해는 돌진마다 한 번으로 정했다.
- 2026-12-25 F1 Play에서 FlyingEye의 돌진 네 경우(명중, 최대 거리 두 방향, 바닥)를 변경 전후로 비교해 이동 거리와 피해가 같음을 확인했다. 유령은 두 공격, 돌진 중 피격과 사망, 벽, 두 마리 동시, 대상 상실과 복귀, 가상 키로 휘두른 Player의 칼을 확인했다.
- 약 50도 아래로 쏘면 에너지 볼이 손끝에서 1유닛쯤 떨어져 나온다. 손 그림이 수평 하나뿐이어서 그대로 두었다.
- 소리의 느낌과 실제 맵에서의 난이도는 확인하지 않았다.

### 4.83 파란 마법사와 지상 공격 모션 공용화

- 지상 적의 투사체 공격을 위해 `GroundedMonsterMeleeAttackSO`의 방향 정렬·정지·모션 처리를 추상 클래스 `GroundedMonsterMotionAttackSO`로 옮겼다. 근접 공격과 새 `GroundedMonsterProjectileAttackSO`가 함께 쓴다. 필드 이름을 유지해 Goblin과 Skeleton의 공격 에셋은 고치지 않았다.
- 처음 계획은 Handler와 Context로 피해 대상 레이어와 벽 레이어를 넘기는 것이었다. 피해 대상은 이미 넘기는 `AgentMeleeHitHandler2D`에, 벽은 `ProjectileDataSO`에 있어 두 클래스를 고치지 않고 `TargetLayer` 읽기만 열었다.
- 지팡이 끝이 몸에서 1.53유닛 앞에 있어 조준은 몸이 아니라 생성 위치를 기준으로 한다. Player가 그 안쪽에 있으면 바라보는 쪽으로 수평 발사한다.
- 추적을 허용하는 높이 차이를 3으로 넓혔다. 기본값 1이면 Player가 점프만 해도 놓친다.
- 2026-12-25 F1 Play에서 Goblin과 Skeleton의 일반·후방 공격과 공격 중 피격을 변경 전후로 비교해 상태 순서와 피해가 같음을 확인했다. Skeleton의 타격이 한 번 0.67초로 늦었으나 다시 잰 6번은 0.50~0.51초였다.
- 파란 마법사는 평지·위쪽·근접 명중, 조준 고정, 벽 명중, 벽 너머 미감지, 시전 중 피격과 사망, 추적과 복귀, 두 마리 동시, 가상 키로 휘두른 Player의 칼을 확인했다.
- 지상 몬스터에는 넉백 부품이 없어 칼에 맞아도 밀려나지 않는다. 이전부터 그런 동작이라 그대로 두었다.
- 소리의 느낌과 실제 맵에서의 난이도는 확인하지 않았다.

### 4.84 지상 순찰·복귀 걷기와 다음 State 규칙 공용화

- 낭떠러지 회피를 넣기 전에 순찰과 복귀 State에 똑같이 있던 이동·도착·종료 코드를 추상 클래스 `GroundedMonsterWalkState`로 옮겼다. 두 State는 진입할 때 쓸 목적지만 넘긴다.
- 두 State를 클래스 하나로 합치지 않았다. State를 타입으로 등록하고, 도착 뒤에 순찰은 대기, 복귀는 순찰로 가기 때문이다. `MonsterWaitState`와 같은 방식이다.
- 공격 뒤와 피격 뒤에 따로 있던 다음 State 규칙을 Factory의 `ResolveNextCombatState`로 합쳤다. `GroundedMonsterAttackEndTransition`은 공격이 끝났는지와 배후 접근 중 상실만 판단하고 나머지는 이 함수에서 받는다.
- 2026-12-28 F1 Play에서 Goblin, Skeleton, 파란 마법사를 변경 전후로 한 번씩 기록했다. 가상 키로 Player만 움직이고 공격은 적이 고르게 했다. 전환 종류(16·15·9가지), 걷는 속도, 타격 시점, 상실 대기 시간이 같았다. 순찰은 처음 위치에서 2유닛 안, 복귀는 0.15유닛 안에서 끝났다.
- 피격 모션이 끝나는 순간 대상을 놓친 경우는 만들지 못했다. 파란 마법사의 피격, 적의 사망, 같은 종류 두 마리는 확인하지 않았다.

### 4.85 지상 몬스터 낭떠러지 회피

- 추격하던 Goblin이 F2 구덩이로 떨어지던 문제를 고쳤다. `LedgeDetector`가 몸통 앞쪽 끝에서 0.2유닛 앞을 검사하고, 바닥이 0.5유닛 넘게 낮으면 낭떠러지로 본다. 지상 몬스터는 뛰지 못해 1유닛 턱도 내려가면 돌아올 수 없으므로 턱에서도 멈추게 했다.
- State마다 검사를 넣지 않고 이동 부품 하나에 모았다. `GroundedMovementHandler2D.HandleMove`가 움직였는지를 돌려주게 하고, 이를 상속한 `GroundedMonsterMovementHandler2D`가 끝에서 멈춘다. Player는 부모를 그대로 쓴다.
- 배후 접근이 막히면 시간 초과와 같은 실패로 끝낸다. 간격이 시작되지 않아 곧바로 공격을 다시 고르며, 배후 공격이 또 뽑히면 몇 프레임 반복한 뒤 일반 공격으로 넘어간다.
- 2026-12-28 F1 평지에서 Goblin, Skeleton, 파란 마법사의 속도·타격 시점·상실 대기·복귀 위치가 이전과 같았다. F2의 구덩이와 1유닛 턱, F4의 높은 발판에서 끝에 멈추고, 떨림 없이 서 있다가, 놓치면 처음 자리로 돌아갔다. 떨어진 적은 없었다.
- 순찰 중에 끝을 만나는 경우, 파란 마법사와 구덩이, Player의 벽 점프는 확인하지 않았다. Player의 걷기·점프·착지는 가상 키로 문제가 없었으나 변경 전과 수치로 비교하지 않았다.

### 4.86 보스 공용 구조 정리

- 공중 공격과 그로기의 조건을 따로 지정할 수 있도록 Setup이 공용 Factory에 두 조건을 넘긴다. 잿불 악마의 접지·Animator 조건은 유지했다. 공격·도약 파라미터 4개는 기존 애니메이션 데이터의 GUID를 유지해 전용 SO로 옮겼다.
- 후속 전략은 주 공격 실행본마다 복제한다. F6에서 도약·횡단의 탄환과 던지기의 후속 복제본을 확인했다. 원본 공격 SO는 Play 뒤 바뀌지 않았다.
- 임시 Sequence 복제본으로 1페이즈 A 시작 → 2페이즈로 변경해도 A의 두 번째 공격 유지 → 연계 취소 후 C 선택을 확인했다. 기존 A~D는 모든 페이즈를 허용한다.
- F6 가상 키 입력으로 A~D의 공격 7종 시작과 순서를 확인했다. 체력을 15로 조절한 교전에서 16.81초 그로기, 17.81초 대기, 18.61초 공격 재개를 기록했다. 개별 공격의 피해 경계는 다시 측정하지 않았다.
- 처치 기록 직후 사망 모션이 재생되고 이후 보스가 제거됐다. 같은 Run에서 F6 재입장 시 보스가 없고 C5에 재입장하면 체력 30으로 대기했다. 두 번 모두 Play를 종료하고 저장 파일이 백업과 같음을 확인했다. 실제 저장 파일을 통한 이어하기는 이번 검증 범위에 포함하지 않았다.

### 4.87 F6 잿불 악마 등장 연출

- 전투 진입을 분명히 알리기 위해 맵 입장 때 숲 음악을 유지하고 장벽 폐쇄에 전투 음악과 하단 이름을 맞췄다. Player 조작과 추적 대상은 유지하고 카메라 경계만 잠시 좁혔다. C5에는 등장 구도와 자막을 켜지 않았다.
- F6 16:9에서 CLI eval로 Move 액션에 가상 키보드를 연결했다. X 14.4에서는 장벽이 열려 있었고 X 14.5에서 장벽 두 개, 전투 음악, 체력 바와 자막을 확인했다. 준비 중 X 16.7까지 이동했다.
- 카메라 중심은 교전 직후 X 14.0에서 0.43초에 21.5, 0.86초에 22.4로 이동했다. Player 추적과 전투 경계 복구를 확인했다. 자막 불투명도는 0.71초에 72%, 0.86초에 36%였고 1.14초 표본에서 자막이 꺼지고 공격 상태였다.
- 컴파일과 두 Scene의 Missing Script 검사, Console 오류 0건을 확인했다. 입력 해제·장치 제거·Play 종료 후 Scene 변경분과 저장 파일이 검증 전과 같았다.
- 검증 필요 — 16:10 구도, 실제 화면에서 첫 공격 준비 모션과 자막 가독성, 등장음 음량, 준비 중 점프·공격, 등장 도중 교전 중단.

### 4.88 흑기사와 지상 돌진 공격

- 벽 확인은 돌진 공격이 아니라 `GroundedMonsterMovementHandler2D`에 넣었다. 돌진과 걷기가 같은 검사를 쓰고, 공격 Handler와 Context는 고치지 않았다. `HandleMove`는 속도를 받는 `Move`에 맡긴다.
- 돌진 State는 공용 지상 Animator에 추가했다. Override Controller는 클립만 바꿀 수 있어 흑기사만 따로 두면 Animator 전체를 복사해야 한다. Player가 코앞이면 돌진이 시작하자마자 끝나므로 준비에서 마무리로 바로 가는 전환도 두었다.
- 근접 공격은 Event 번호로 타격 항목을 고르게 바꿨다. 기존 적의 Event는 모두 0이라 에셋을 고치지 않았다.
- 첫 타격까지 0.61초여서 피격으로 끊기면 거의 베지 못한다. 행동 SO의 설정으로 공격 State에서만 피격 전이를 뺐다.
- 2026-12-28 F1 Play에서 Goblin, Skeleton, 파란 마법사의 속도·타격 시점·상실 대기·복귀 위치가 이전과 같았다. Goblin은 추적과 순찰 중 1유닛 벽 앞에서 멈췄다.
- 흑기사는 두 타격의 피해(0.61초 2, 1.14초 3), 돌진의 네 가지 정지 상황, 공격 중 피격, 사망, 두 마리 동시, 대상 상실과 복귀, 소리 시점을 확인했다.
- 맞은 Player가 약 2.9유닛까지 밀려나고 흑기사는 6유닛에서 멈추므로, Player가 다시 붙지 않으면 돌진만 나온다. 맵에서 싸워 본 뒤 조절한다.
- 처음에는 `PlayerDetector`의 장애물 레이어가 비어 벽 너머의 Player에게 돌진했다. 다른 적과 같은 Ground·Wall로 지정하고, 2026-12-29 F1의 2유닛 턱에서 가려진 Player를 알아보지 못하는 것과 1유닛 턱 위·평지의 Player에게는 이전처럼 돌진하는 것을 확인했다.
- 소리의 느낌과 난이도는 확인하지 않았다.

### 4.89 공격 시작 거리 편집과 Prefab 미리보기

- Combat Editor가 피해량과 사각형 범위만 다뤄, 시작 거리를 고치려면 SO를 따로 열어야 했다. 타격 목록을 뺀 나머지 값을 `AttackSettingsFields`가 모두 그리게 했다. 공격 종류별 분기가 없어 새 필드도 저절로 나온다.
- 사각형 타격이 없는 공격도 목록에 넣었다. 유령의 두 공격, Flying Eye의 Attack1·3, 잿불 악마의 던지기가 추가됐다.
- 시작 거리를 타격 범위에서 계산하지 않고 따로 둔다. 돌진과 투사체는 타격 범위와 시작 거리가 관계없다.
- `MonsterAttackRangeGizmo`가 일반 몬스터의 시작 거리를 표시한다. 게임 코드와 공격 수치는 바꾸지 않았다.
- 2026-12-29 Player, 일반 몬스터 6종, 잿불 악마의 24개 항목과 저장·Undo를 확인하고, 흑기사와 유령의 Scene 표시를 그림으로 확인했다. 다른 몬스터의 표시는 보지 않았다.
- Prefab을 열어도 창의 대상이 Project의 파일이면 미리보기가 화면에 나오지 않았다. `PrefabStageTarget`으로 Prefab을 열 때 열린 캐릭터로, 닫을 때 파일로 대상을 바꾼다. 흑기사로 열기·미리보기·닫기와 다른 Prefab을 오가는 경우를 확인했다. `Open Prefab` 버튼의 클릭은 확인하지 않았다.

### 4.90 Combat Editor 역할 분리와 장착 목록 공용화

- 지상·비행·보스 Handler가 같은 장착 목록 코드를 따로 가졌다. `EnemyAttackHandler`로 올리고 자식은 `AttackSources`만 제공한다. Player는 역할 이름으로 표시하고 `AgentAttackHandler`는 복제·해제만 맡으므로 더 위로 올리지 않았다. 장착 배열도 비행에만 후퇴 여부가 있고 Prefab 저장값을 건드리게 되어 그대로 뒀다.
- `IAttackBoxSource`를 `GroundedMonsterAttackSO`에서 `GroundedMonsterMeleeAttackSO`로 옮겼다. 파란 마법사의 투사체 공격에 효과 없는 오프셋과 크기가 나오던 문제가 없어졌다.
- `AgentCombatEditor`에서 입력값 보관·저장은 `AttackDraft`, 자세 미리보기는 `AgentAnimationPreview`로 나눴다.
- 다른 작업을 Undo하면 저장 전 입력이 사라지던 문제와, 창을 연 채 컴파일하면 공격 목록이 비던 문제를 재현하고 고쳤다. 컴파일 뒤에도 저장 전 입력은 유지하지 않는다.
- 2026-12-29 24개 항목(파란 마법사의 사각형 표시만 달라짐), 저장·Undo, Prefab 열기·미리보기·닫기를 확인했다. F1에서 Goblin·Skeleton·파란 마법사의 타격 시점과 상태 전환이 고치기 전과 같았다. Skeleton의 배후 공격은 이번 기록에서 나오지 않았고, 비행 몬스터와 보스는 Play로 보지 않았다.

### 4.91 잿불 악마 타격·그로기 연출

- 내려찍기와 공격 착지만 파편을 내도록 공용 타격 처리에 선택적 Prefab과 위치를 연결했다. F6에서 준비 착지·스트레이트·포효·불덩이에 파편이 없었고 횡단 착지 3회와 일반 착지에 각각 12개가 생성됐다. 착지 후 파편 소멸을 확인했다.
- F6의 거리 기준은 4.8과 9이며 근거리 A·B·D, 중거리 B·C·D, 원거리 C·D를 확인했다. 가상 입력으로 접근한 세 차례의 Play에서 내려찍기는 선택되지 않았다.
- 마지막 횡단 착지에 체력을 15로 낮춘 뒤 0.50초 후에 그로기에 들어갔다. 몸통 16개와 머리 위 4개 입자, 배속 0.05를 확인했다. 게임 시간 1초 뒤 표시가 끝났고 0.8초 뒤 공격을 재개했다. 일반 적중과 같은 배속의 0.06초 요청이 겹쳐도 정지 종료 시각은 유지됐다.
- 컴파일, Prefab 참조, Console 오류 0건, Play 종료 후 저장 파일 일치를 확인했다. 검증 필요 항목은 [FSM 진행 현황](../FSM_Progress.md)에 둔다.
- C5에서도 그로기 효과가 재생되고 보스 제거 후 엔딩 화면이 표시됐다. C5에는 F6 전용 처치 효과가 없다.

### 4.92 잿불 악마 처치 연출 임시 검증

- 일반 적중의 히트 스톱과 겹치지 않도록 사망 상태 진입에 감속을 연결했다. 사망 모션 종료 이벤트에서 보스를 제거하기 직전 마지막 그림의 위치와 방향을 넘긴다.
- F6 Play 중 임시로 연결하고 그로기 중 사망을 시험했다. 감속은 실제 시간 0.30초 뒤 풀렸고 돌무더기는 2.01초부터 흐려져 2.51초에 사라졌다. 숲 음악 복귀, 장벽 해제, 체력 바 숨김을 확인했다.
- 치명타 직후 감속 중 일시정지와 재개를 시험했다. 배속은 정지 중 0, 재개 후 1이었다. 같은 Run에서 이동 API로 V1을 거쳐 F6에 돌아오니 보스가 없었다. 원래 Scene으로 복귀했고 저장 파일은 일치했다.

### 4.93 F6 처치 연결과 통합 검증

- F6에 처치 효과와 잔해를 연결했다. Play에서 실행 목록을 A로 제한해 왼쪽을 향한 내려찍기 때 X -1.8, Y +0.08에 파편 12개가 생겼다 사라지는 것을 확인했다. 처치 전에 원래 네 패턴을 복구했다.
- 사망 모션에서 1.56초에 파편이 보였다. 보스 제거 후 마지막 그림이 2.01초부터 흐려져 2.50초에 사라졌다. V1을 거쳐 F6에 돌아오니 보스와 잔해가 보이지 않았다.
- 16:10에서 준비 중 점프·공격 요청이 각각 한 번 들어왔다. 첫 공격 직전 보스 몸통 오른쪽 끝이 화면 너비의 약 1%만큼 경계를 넘었다. Player 사망 후 체력 10, 보스 체력 30, 교전 전 상태로 복귀했다.
- 횡단 도약 중 체력 15에 도달한 뒤 그로기 때 남은 어깨 탄환이 5발까지 발사됐다. 일시정지 중 게임 시간은 멈췄고 비활성화 후 입자 수는 0이었다. 화면 밖에서는 충격음 재생과 흔들림 강도 0.4, 종료 후 카메라 추적 위치 복귀를 확인했다.
- 인접한 불덩이 경고 띠 사이 간격은 0.04였다. 회피 후 반격 시험 세 번 중 마지막에 연속 던지기가 나왔지만 Player 체력이 10에서 8로 줄고 보스 체력은 30이었다. 회피 성공 후 반격 여유는 검증 필요다.
- Console 오류 0건, 가상 장치 제거, Play 종료, 저장 파일 일치와 F6 저장 이후 추가 Scene 변경이 없음을 확인했다. 원래 열린 V1으로 복귀했다.

### 4.94 F6 교전부터 이어하기까지 통합 검증

- 가상 키로 입장해 불덩이 공격 중 체력을 15로 낮췄다. 공격 단계 완료 후 그로기 1초와 회복 0.8초를 거쳐 횡단 도약이 시작됐다. 이때 치명타를 적용하자 처치 기록과 체크포인트가 저장되고 잔해가 2.5초 뒤 사라졌다.
- 고정 맵 바로 Play는 실제 저장을 끈다. 임시 JSON에 `Boss/Cinder`와 `Forest_F6/FromV1`을 저장한 뒤 월드 상태를 초기화하고 `GameStartService.Continue()`를 호출했다. F6에 복귀했을 때 보스·잔해·장벽이 보이지 않았다.
- 16:9 캡처에서 하단 이름은 읽을 수 있었고 교전 0.35초에는 보스가 화면 밖이었다. 첫 불덩이 공격 때 두 캐릭터가 화면에 들어왔다. 거리 Gizmo에 전달하는 경계와 후보는 설정과 일치했다.
- Console 오류 0건, 가상 입력 제거, Play 종료, 저장 파일 일치와 추가 Scene 변경이 없음을 확인했다. 원래 열린 V1으로 돌아왔다. 남은 검증은 [진행 현황](../FSM_Progress.md)에 적었다.

### 4.95 F6 등장 구도 수정

- 0.45초 등장 구도는 평소 전투 구도와 거의 같아 보스를 강조하지 못했다. 16:9에서는 화면 오른쪽 끝이 30.7로 전투 구도의 31.3보다 좁았고, 16:10에서는 구도가 풀린 뒤 오른쪽 끝이 29.5라 보스 몸통(29.6)이 넘쳤다. 더 오른쪽을 비추면 Player가 잘리므로 보스를 X 28에서 26.5로 옮기고 `BossArenaCamera`의 등장 구도를 뺐다.
- F6에 가상 키로 입장했다. 대기 그림의 오른쪽 끝은 29.38이고 첫 공격 직전 화면의 오른쪽 끝은 16:9에서 31.27, 16:10에서 29.51이었다. 16:10에서는 준비 1초 동안 오른쪽으로 달려도 보스가 화면에 남았다. 16:10 첫 던지기에서 뒤로 젖힌 손은 화면 끝에 닿는다.
- 16:10에서 Player 사망 뒤 재도전과 보스 처치 뒤 카메라 경계가 맵 전체로 돌아왔다. 저장 파일은 일치했고 Scene 변경은 보스 위치와 등장 구도 값뿐이다.

### 4.96 교전 중 종료 때 배경음 오류 수정

- 교전 중 Play를 끄면 보스가 비활성화되며 교전 종료를 알리고, `ProgressSceneBgm`이 이미 제거된 `SoundManager`에 숲 음악을 요청해 `MissingReferenceException`이 났다. 제거 순서에 따라 나지 않을 때도 있다. 맵이 내려가는 중(`scene.isLoaded`가 false)이면 교전 종료에 반응하지 않게 했다.
- F6에서 교전 시작 때 전투 음악, Player 사망과 보스 처치 때 숲 음악, 교전 중 Title 복귀 때 Title 음악으로 바뀌었다. 교전 중 Play 종료 3회에서 이 오류가 없었다.
- **미해결:** F6에서 Play를 끌 때 가끔 `BossDefeatRecord.OnDestroy()`에서 `NullReferenceException`이 난다(4회). 보스를 처치하지 않은 실행에서도 났으므로 처치 여부와 무관하다. 처치 뒤 V1 이동에서는 나지 않았다. 참조가 비는 원인은 확인하지 못했다.

### 4.97 그로기 충격 연출 강화

- 그로기 진입이 일반 적중보다 충분히 크게 느껴지지 않아 섬광을 키우고 충격 고리·불똥·돌 파편을 더했다. 세 효과를 `ImpactBurst`의 자식으로 두어 `GroundedBossStaggerFeedback`은 고치지 않았다. 그로기가 처치보다 세지지 않도록 처치 흔들림도 올렸다. 현재 값은 [연출 결과](../Work/Result/Boss_Battle_Presentation_Result.md#연출-값)에 있다.
- F6에서 체력 기준을 넘겨 재생했다. 고리는 보스를 감싸는 크기에서 사라졌고 그로기는 게임 시간 1초를 유지했다. 히트 스톱이 길어져 실제 시간은 1.12초에서 1.19초가 됐다.
- 효과가 나오는 중에 처치하자 새 입자까지 모두 지워지고 감속이 풀린 뒤 배속이 1로 돌아왔다. 저장 파일은 일치했다.

### 4.98 Player 적중 효과 추가

- 일반 공격이 맞은 곳을 눈으로 확인하기 어려워 적중 효과를 넣었다. 휘두르는 모션에 붙이면 헛쳐도 나오고 `HitLanded`는 위치를 알리지 않아, `AgentMeleeHitHandler2D`에 대상마다 맞은 위치를 알리는 `TargetHit`을 추가했다. 위치는 그 타격에 쓰러져도 남도록 피해를 주기 전에 구한다.
- `PlayerHitImpact`는 위치마다 `PlayerHitImpact.prefab`을 만들고, 효과는 재생을 마치면 스스로 사라진다. 효과는 픽셀 도형이며 전용 그림을 교체 후보로 둔다.
- F6에서 지상 1~3타와 공중 공격을 좌우로 맞혀 타격마다 하나씩 나오고 방향이 뒤집히는 것을 확인했다. 헛치면 나오지 않았다. F2에서 고블린 둘을 함께 맞히자 각각 나왔고, 그 타격에 쓰러진 고블린에게도 제 위치에 나왔다.
- 고블린과 잿불 악마의 근접 공격은 전과 같이 피해를 주고 효과를 만들지 않았다. 저장 파일은 일치했다. 부서지는 벽을 칠 때의 모습은 확인하지 않았다.

### 4.99 Player 적중 흔들림과 장벽 소리

- 일반 공격이 맞을 때의 충격을 키우려고 `PlayerHitFeedback`이 히트 스톱과 함께 화면을 흔들게 했다. 콤보 내내 이어지는 효과라 보스 착지보다 약하고 짧게 잡았고, 값은 `HitFeedbackSettings`의 `PlayerHitShake`에 둔다.
- F6에서 3타까지 맞히자 매번 흔들리고 약 0.1초 뒤 멈췄다. 그로기 직후에 적중 처리를 실행해도 더 센 그로기 흔들림이 유지됐다.
- 장벽이 닫힐 때 `SFX_BossBarrier`를 내는 `BossBarrierSoundEmitter`를 F6·C5의 `BossArena`에 붙였다. `Engaged`는 보스마다 처음 한 번만 오므로, 장벽과 같은 `IsEngaged`를 구독한다.
- F6 첫 입장과 Player 사망 뒤 재도전, C5 입장에서 장벽이 닫힌 순간 실제 `AudioSource`가 한 번씩 재생됐다. 등장음과 동시에 시작한다. 두 소리의 음량 균형은 듣고 확인해야 한다.

### 4.100 등장 자막 중단과 거리 표시 확인

- 자막이 완전히 보이는 0.31초에 Player와 보스를 각각 쓰러뜨렸다. 두 경우 모두 교전이 끝나고 0.02초 안에 자막이 사라졌다. 중단하지 않으면 1초에 맞춰 사라졌다. 코드는 고치지 않았다.
- F6에서 보스를 선택하자 Scene 뷰에 근거리 4.8과 중거리 9의 선, 거리별 시작 패턴 이름이 표시됐다. 선 길이는 격자와 일치했다.

### 4.101 F6 직접 플레이 확인

- 사용자가 F6을 플레이해 등장음·장벽 소리·불덩이 발사음의 균형, Player 적중 흔들림의 부담, 불덩이의 떨림, 회피 뒤 반격 여유에 이상이 없음을 확인했다.
- 반격 여유가 충분해 연속 던지기의 공격 간격은 바꾸지 않는다. 수치는 2차 8단계의 밸런스 조정에서 다시 본다.

### 4.102 대사제 등장과 사망

- 걷지 않는 보스를 `StationaryBossCombatSetup`으로 조립했다. 지상 보스와 겹치는 공격 모션 값은 `BossAnimator`와 `BossAnimationDataSO`로 올렸고, `GroundedBossAnimationDataSO`의 필드 이름이 같아 잿불 악마의 에셋은 바뀌지 않았다.
- 등장은 State를 늘리지 않고 Animator의 `Ritual` → `Change` → `Idle`로 처리했다. `Idle`에 이르러야 공격을 예약하는 기존 조건이 등장 중 공격을 막는다. `Health.IsInvulnerable`을 추가해 이 동안 피해도 막는다.
- V7의 구역은 폭이 32.8이라 입구에서 교전하면 대사제가 화면 밖에 있다. `BossArena.EngageInset` 9.4로 X 30부터 시작하게 했다. 쓰지 않던 `State_BarsClosed`의 창살은 `BossArena`의 장벽으로 옮겼다.
- **Play(V7):** 몸의 앞쪽 끝이 X 29.94일 때 교전과 장벽이 시작됐다. 변신은 2.56초였고 1초에 준 피해는 무시, 2.9초에 준 피해는 적용됐다. 사망 2.32초 뒤 보스가 사라지고 장벽이 열렸다. 처치 뒤 부활하면 체크포인트 `Crypt`에서 시작하고 보스가 없다. 변신 중 Player가 쓰러지면 장벽이 열리고, 다시 들어가면 의식 모습에서 체력 30으로 시작한다.
- **화면:** 16:9에서는 변신 그림 전체가 보인다. 16:10에서는 Player가 교전 시작 위치에 멈춰 있으면 왼쪽 끝 약 0.6유닛이 잘린다(카메라 위치와 그림 크기로 계산).
- **회귀(F6):** 잿불 악마의 공격 네 종류와 연계, 그로기 1초와 일어남, 사망의 순서와 시간이 이전과 같다.
- 등장·피격·사망·장벽 소리는 연결만 했고 직접 듣지 않았다. F6의 Play를 멈출 때 `BossDefeatRecord.OnDestroy()`의 기존 오류가 다시 났다. V7에서는 나지 않았다.

### 4.103 대사제 성화 탄환

- 부채꼴 발사를 `BossRadialVolleySO`(진행), `RadialShotPattern`(각도), `RadialProjectileLauncher2D`(풀에서 발사)로 나눴다. 4단계의 특수 패턴과 거인이 수치만 바꿔 쓴다. 3발은 1페이즈, 5발은 2페이즈 순서 SO에 넣었다.
- 관은 지면 레이어의 한쪽 통과 발판이라 탄환이 부딪힌다. `PassesOneWayPlatforms`를 추가해 지나가게 했다. 명중 그림은 `KeepsImpactUpright`로 돌리지 않는다. 둘 다 기본이 꺼짐이다.
- 시작음이 빈 공격에서 `SoundManager`의 null 오류로 공격이 시작되지 않았다. 발사음만 쓰는 공격이 생겼으므로 `MonsterSoundEmitter`가 빈 시작음을 건너뛰게 했다.
- 탄환 Prefab의 판정 원이 그림 가운데로 자동 배치되어 불덩이보다 0.63유닛 뒤에 있었다. 불덩이 중심으로 옮겼다.
- **Play(V7):** 시전 0.90초에 지팡이 끝에서 3발과 5발이 정한 각도와 초속 8로 나갔다. 양쪽 방향, 관 통과, 벽·바닥·Player 명중, 피해 2를 확인했다. 실행본의 반복을 3번으로 바꿔 0.2초 간격 발사를 확인했고, 첫 발사 뒤 처치하면 남은 발사가 취소되고 쏜 탄만 날아갔다.
- **회피(가상 키, 대사제 X 23):** X 31에서 시전을 보고 뒤로 걸으면 3발과 5발을 모두 피한다. X 25.5에 바짝 서거나 멀리(3발 X 36.5, 5발 X 38) 서 있어도 맞지 않는다. X 31에 서 있거나 앞으로 걷기, Dash로 파고들면 맞는다. 점프는 처음 각도에서만 시험했고 맞았다.
- **회귀(F6):** 어깨 탄환의 비행, 명중, 그림의 회전이 이전과 같다. 던지는 불덩이는 이번 시험에서 나오지 않아 확인하지 못했다.
- 발사음과 명중음은 직접 듣지 않았다. V7에서도 처치 뒤 Play를 멈출 때 `BossDefeatRecord.OnDestroy()` 오류가 났다.

### 4.104 대사제 텔레포트와 특수 패턴

- `BossTeleportSO`를 추가하고 자리 이동·판정 끄기·하강은 `BossWarpMotor2D`에 뒀다. 발사는 `BossRadialVolleySO` 에셋만 새로 만들었다(가운데 40도, 간격 22.5도, 5발, 0.72초 간격 5회, 짝수 번째 15도).
- 한 공격 안에서 모션을 넘기는 `AttackStep`을 `StationaryBossAnimator`에 추가했다. 사라짐 → 나타남, 시전 반복 → 마무리에 쓴다. 그래서 `BossRadialVolleySO`가 종료 신호를 넘기며 반복하던 처리는 지웠다.
- 사라진 동안에는 무적 대신 몸통 판정을 끈다. 등장 연출이 쓰는 `IsInvulnerable`과 겹치지 않고, 보이지 않는 몸에 공격이 닿지 않는다.
- 공중 사망의 하강은 `BossDeathDescent`로 나눴다. 초속 5로 내려 사망 모션의 불이 꺼지는 0.67초 안에 바닥에 닿는다.
- **Play(V7):** 텔레포트 한 번에 약 1.58초, 발사는 0.72초 간격 5회다. 1페이즈는 오른쪽 한 번, 2페이즈는 오른쪽과 왼쪽을 쏘고 바닥으로 돌아왔다. 1페이즈의 성화 탄환과 번갈아 나왔다. 2페이즈는 `CurrentPhase`를 직접 바꿔 시험했다.
- **회피(가상 키):** 화면 안에서 약 3유닛만 걸어 1·2페이즈를 모두 피했다. 방 가운데에 서 있으면 1페이즈에 5번 맞는다. 대사제 바로 아래에 있으면 맞지 않는다.
- **벽 근처:** 처음에는 자리를 구역 안으로 당겨, 벽에 붙은 Player 바로 위에 대사제가 겹쳐 나타나고 탄이 모두 빗나갔다. 정한 쪽이 막히면 반대쪽에 나타나게 바꿨다. X 38에서는 32에, X 8에서는 14에 나타났고, 서 있으면 1페이즈 4번, 2페이즈 7번 맞는다. 벽 앞에서는 탄 사이로 빠지지 못하지만, 나타나는 동안 대사제 아래로 걸어 들어가면 1페이즈에서 맞지 않았다. 2페이즈의 벽 앞 회피는 시험하지 않았다.
- **중단:** 사라진 동안 Player가 죽으면 대사제가 그 자리에 다시 보였고, 재도전하면 의식 모습으로 시작했다. 시전 중 Player가 죽은 뒤의 재도전도 같다. 시전 중 처치하면 남은 발사가 취소되고 0.7초 안에 바닥에 닿았다.
- 텔레포트 소리는 연결만 하고 직접 듣지 않았다.

### 4.105 대사제 바닥 성화

- `BossPillarRowSO`(자리와 박자), `FirePillarPool`(재사용과 한꺼번에 끄기), `FirePillar2D`(기둥 하나의 모션과 피해)를 추가했다. 1페이즈는 단독으로, 2페이즈는 성화 탄환 5발에 이어서 나온다.
- 찍는 모션이 끝나도 마지막 기둥이 꺼질 때까지 공격을 유지한다(약 5초). 처치, 교전 종료의 정리를 공격의 종료 한곳에서 할 수 있고, 다음 공격과 기둥이 겹치지 않는다. 기다리는 동안 대사제를 때릴 수 있다.
- 불씨를 그림의 2배인 0.96초로 늘렸다. 빈 자리까지 최대 약 4유닛이라 0.48초로는 걸어서 닿지 못한다.
- 효과음이 3.25초라 기둥마다 내면 겹치므로 찍는 순간 한 번만 낸다.
- 맵이 내려갈 때 기둥이 보스보다 먼저 제거되면, 공격을 정리하면서 없어진 기둥을 끄려다 `MissingReferenceException`이 났다. 풀이 제거된 기둥을 건너뛰게 했다. 기둥 10개가 타는 중에 Play를 멈춰 다시 나지 않는 것을 확인했다.
- **Play(V7):** 불씨를 보고 0.3초 뒤에 가까운 빈 자리로 걸으면 X 20·26·29·33·37에서 모두 피했다. 움직인 거리는 최대 3.2유닛이다. X 20·26·29·33에 서 있으면 한 번씩 맞았다. 우연히 빈 자리에 서 있으면 맞지 않는다.
- **중단(V7):** 도중에 처치하거나 Player가 죽으면 판정은 바로 꺼지고 불씨는 즉시, 솟은 기둥은 0.5초 안에 사라졌다. 재도전하면 의식 모습으로 시작했다.
- 2페이즈의 연결은 순서와 시간만 확인했고 회피는 시험하지 않았다. 벽에 매달려 피하기도 시험하지 않았다. 효과음은 직접 듣지 않았다.

### 4.106 대사제 순간이동 내리꽂기

- `BossDiveAttackSO`를 추가했다. 사라졌다가 나타나기까지는 텔레포트와 같으므로 `BossTeleportSO`에 있던 순서를 부모 `BossWarpAttackSO`로 옮기고 둘이 상속한다. 기존 텔레포트 에셋의 값은 그대로다.
- 텔레포트와 내리꽂기를 두 단계로 잇지 않고 한 공격으로 만들었다. 단계 사이에는 Animator가 `Idle`을 거쳐 겨누던 자세가 한 번 풀린다.
- 큰 불기둥은 새 클래스 없이 `FirePillar2D`에 예고 없는 클립을 넣은 Prefab으로 만들었다.
- `BossWarpMotor2D.Descend`가 바닥에 닿았는지를 돌려준다. 사망 하강은 이 값을 쓰지 않는다.
- 나타나는 높이를 4로 두면 머리 위 불이 화면 위로 잘려 3.4로 낮췄다.
- **Play(V7):** 나타난 뒤 0.94초에 꽂힌다. 0.6초 안에 걷기 시작하면 피하고, 0.75초에는 맞는다. 벽 양 끝(X 7.1·38.9)에서도 걸어서 피했고, 서 있으면 모든 자리에서 한 번 맞았다. 벽 끝의 결과는 높이 4에서 확인했다.
- **중단(V7):** 하강 중 처치하면 바닥까지 내려와 쓰러진다. 꽂힌 순간 처치하면 판정이 바로 꺼지고 불기둥은 0.45초 안에 사라진다. 사라진 동안 Player가 죽으면 다시 나타나고, 하강 중에 죽으면 그 높이에 떠서 멈춘다. 재도전하면 의식 모습으로 시작했다.
- **패턴 순서(V7):** 1페이즈 36초, 2페이즈 38초 동안 정한 페이즈의 패턴만 나왔고 같은 패턴이 이어지지 않았다. 텔레포트는 이전과 같은 자리에 나타났다.
- 효과음은 직접 듣지 않았다.

### 4.107 대사제 그로기와 2페이즈

- `BossStaggerState` 뒤에 `BossPhaseChangeState`를 잇고, `BossPhaseClips`가 붙은 보스만 이 State를 등록한다. 잿불 악마의 전이는 그대로다.
- 계획의 `BossPhaseTracker`는 만들지 않았다. 전환은 그로기 뒤에 한 번만 일어나고 왕의 2페이즈는 다른 보스(거인)라, 체력을 따로 재면 같은 기준을 두 곳에 두게 된다.
- 그로기 연출을 대사제도 쓰므로 `GroundedBossStaggerFeedback`을 `BossStaggerFeedback`으로 바꿔 공용 폴더로 옮겼다. 그로기 체력과 시간도 `BossCombatSetup`으로 올렸다. 잿불 악마의 값은 50%, 1초 그대로다.
- 2페이즈는 `AnimatorOverrideController`로 클립 11개만 바꾼다. 재생 중에 바꿔도 모션 위치와 파라미터가 유지됐다. 그로기는 한 번뿐이라 2페이즈용 그로기·버티기·일어남 시트는 가져오지 않았다.
- `BossWarpMotor2D.IsOnFloor`는 0.01유닛까지 바닥으로 본다. 물리로 내려온 높이에 계산 오차가 남을 수 있다.
- **Play(V7):** 체력 14에서 공격을 마친 뒤 그로기에 한 번 들어갔다. 그로기 중 피해는 들어가고 전환 중 피해는 막혔다. 그로기 3.2초, 전환 2.1초 뒤 2페이즈 그림과 패턴만 나왔다. 내리꽂기 뒤에도 그로기에 들어갔고, 공중 패턴 도중에는 바닥에 돌아온 뒤 들어갔다(피해 뒤 최대 8.1초).
- **중단(V7):** 그로기 중에 처치하면 바로 사망 모션으로 넘어간다. Player가 죽으면 일어나 전환까지 재생하고, 재도전하면 의식 모습과 체력 30으로 시작했다.
- **Play(F6):** 잿불 악마는 그로기 1초, 일어남, 0.8초 회복 뒤 공격으로 이전과 같다.
- 2페이즈 패턴의 회피와 그로기 충격음은 확인하지 않았다.

### 4.108 대사제 처치 뒤 연결

- 유품은 의식의 불과 따로 움직인다. `Crypt_Ritual` 클립이 유품을 바로 켜면 대사제가 쓰러지는 동안 제단 앞에 먼저 보이므로, 클립에서 유품을 빼고 `BossRemains`가 사망 모션이 끝날 때 켠다. 그림은 사망 모션의 마지막 장이다.
- 다시 들어왔을 때 불이 꺼지는 모션이 반복되지 않게, `ProgressAnimatorState`는 맵 시작 때 이미 만족한 조건이면 모션의 끝으로 맞춘다.
- V1의 대사는 벽 점프와 대사제 처치의 네 가지 조합을 구분해야 한다. 능력 하나만 보는 `AbilityDialogueSelector`로는 대사제를 먼저 처치했을 때 소식이 없다는 말이 남아 `ProgressDialogueSelector`를 추가했다.
- 페이즈 전환의 폭발음은 전용 소리가 없어 `HighPriest_FirePillar`를 쓴다. 등장음과 겹치지 않는다.
- 처치 뒤 Play를 멈추면 `BossDefeatRecord.OnDestroy()`에서 나던 오류는, 에디터가 종료하면서 사라진 보스 참조를 비워 생겼다. 맵을 옮길 때는 나지 않았다. 보스와 기록이 같은 맵에서 함께 사라지므로 구독 해제를 지웠다.
- 첫 저장에서 V2와 V1의 보스 프로필과 V1의 대사 참조가 비어 있었다. 한 스크립트에서 Scene을 바꿔 여는 사이 에셋이 내려간 것이라, Scene마다 에셋을 다시 읽어 채우고 세 Scene의 새 연결에 빈 참조가 없는 것을 확인했다.
- **Play(V7):** 불이 터지는 장(전환 뒤 1.28초)에 소리와 흔들림이 시작됐다. 공중에서 처치하면 유품이 떨어진 자리에 남고, 불이 꺼지고 마을 음악으로 돌아왔다. V6에 다녀오면 첫 프레임부터 불이 꺼져 있고 유품이 제단 앞에 있다.
- **Play(V2·V1):** 두 조건을 양쪽 순서로 채워 보았다. 하나만 채우면 뒷문과 제단이 닫혀 있고, 둘 다 채우면 열리며 뒷문으로 C1에 갔다. 사제의 위치와 세 사람의 대사도 조합마다 맞았다.
- **2페이즈 회피(가상 키):** 성화 탄환 5발에서 불기둥으로 이어지는 연계를 걸어서 피했다. 방 끝(X 37)까지 물러나면 빈 자리가 5유닛 떨어질 수 있다. 앞서 지나간 빈 자리를 보고 바로 움직이면 네 번 모두 피했고, 옆 자리의 불씨까지 기다리면 두 번 맞았다.
- 직접 조작한 난이도와 전투 시간, 소리의 균형은 확인하지 않았다.

### 4.109 보스 공용 모션 정리

- 등장(`IsEntered`)과 공격 단계(`AttackStep`)를 `BossAnimator`와 `BossAnimationDataSO`로 옮겼다. 걷는 왕도 등장과 여러 단계의 돌진을 쓰므로, 걷지 않는 보스 전용으로 두면 같은 코드를 복사하게 된다. 남는 내용이 없는 `StationaryBossAnimator`와 `StationaryBossAnimationDataSO`는 지웠다.
- `BossEntranceMotion`을 공용 폴더(`Boss/Controller`)로 옮겼다.
- **Play(V7):** 의식 → 변신 → 특수 패턴 → 그로기 → 전환 → 2페이즈 → 공중 사망까지 모션과 단계 값이 이전과 같다. 변신과 전환 동안에만 무적이다. 내리꽂기는 겨눔 1, 꽂힘 2로 넘어간다.
- **Play(F6):** 잿불 악마의 던지기, 도약, 베기, 포효, 그로기 1초, 공중 사망이 이전과 같다.

### 4.110 타락한 왕 등장과 쓰러짐

- `FallenKing.prefab`은 잿불 악마와 같은 지상 보스 부품에 `BossEntranceMotion`을 더해 만들었다. 새 클래스는 없다. 몸통 판정은 2.2×5유닛으로, 왕관과 망토는 뺐다.
- 시트가 모두 오른쪽을 보므로 C5에서는 좌우를 뒤집어 놓는다. 기대어 둔 검도 화면 오른쪽에 온다.
- 사망 전이는 `Any State`가 아니라 대기에서 연결한다. 두 모션을 차례로 재생하는데 `Any State`로 이으면 쓰러지는 중에 처음으로 되돌아간다.
- 맵은 Play 중 디스크에서 다시 읽히므로, C5를 저장하기 전에 복사본 Scene으로 시험하고 지웠다. 저장한 뒤 원본에서도 등장부터 엔딩까지 같은 결과를 확인했다.
- **Play(C5 복사본):** 왕좌와 일어나는 동안 피해를 받지 않고, 교전 2.1초 뒤 대기로 넘어가며 무적이 풀린다. 처치하면 무너짐과 쓰러짐 뒤 사라지고 엔딩이 한 번 나온다. Player가 죽으면 체력 30으로 왕좌에 앉아 있고 쇠창살이 열려 있으며, 다시 들어가면 등장부터 시작한다. 오류는 없다.
- 처치하면 카메라가 Player를 다시 따라가므로 멀리서 처치하면 쓰러지는 모습이 화면 밖에 남는다. 거인 전환에서 카메라를 유지하면서 함께 해결한다.

### 4.111 타락한 왕 걷기와 두 베기

- 패턴 사이의 걷기를 `BossApproach`(값)와 `BossApproachState`(실행)로 추가했다. 부품이 있는 보스만 상태를 등록하므로 잿불 악마와 대사제의 상태 목록은 그대로다.
- 걷는 조건은 "쉬는 시간"이 아니라 "지금 시작할 패턴이 없음"이다. 쉬는 시간이 끝나도 그 거리에서 쓸 패턴이 없으면 멈춰 서지 않고 계속 다가온다.
- 시작 거리(4.5)와 멈추는 거리(3.5)를 나눴다. 하나만 쓰면 경계에서 0.05초씩 걷다 멈추며 움찔거렸다.
- 횡베기는 그림 안에서 100픽셀 앞으로 나아간다. 타격 순간에 몸을 3.125유닛 옮기고 시트의 기준점을 같은 만큼 옮겼다. 끝에 한 번에 옮기면 베는 동안 피격 판정이 그림보다 최대 2.7유닛 뒤에 남는다.
- **Play(C5):** 횡베기 동안 그림의 자리가 0.001유닛 안에서 유지된다. 내려찍기는 4.8유닛까지, 횡베기는 6.9유닛까지 맞고 각각 4.9, 7.3유닛에서 빗나간다. 오른쪽 벽 앞에서는 구역 안(X 38.7)에 선다. 두 연계가 이어지고 연계 중간에는 걷지 않는다. 걷는 중과 베는 중에 처치하면 그 자리에서 쓰러진다.
- 구역 끝에 붙은 채 벽 쪽으로 베면 나아갈 자리가 없어 그림이 제자리로 당겨진다.
- **공용 코드:** 잿불 악마의 던지기, 도약, 주먹, 포효, 그로기와 대사제의 내리꽂기, 그로기, 2페이즈 전환이 전과 같다. 포효는 베기 코드에 전진을 넣기 전에 확인했다.

### 4.112 타락한 왕 돌진 찌르기

- 달리는 시간이 거리마다 달라 `GroundedBossRushAttackSO`를 새로 만들었다. 물리로 움직이고, 멈춤은 구역 끝에서 거꾸로 잰 자리에서 시작한다. 벽과의 충돌에 기대지 않는다.
- 멈춰 선 자리는 구역 끝에서 2.2유닛 안쪽이다. 끝까지 가면 찌른 칼이 벽을 약 2유닛 넘는다.
- 전진(`StepForward`)과 `Encounter` 참조를 `GroundedBossBoxAttackSO`로 올렸다. 베기와 돌진이 함께 쓰고 도약의 착지가 이어서 쓴다.
- `AgentMeleeHitHandler2D.PerformAttack`이 적중 여부를 돌려준다. 기존 호출부의 동작은 바뀌지 않는다.
- 달리는 판정을 높이 2.2, 등 뒤 0.6까지 두었더니 점프 두 번이 모두 맞았다. 잰 점프(최고 3.2유닛, 체공 1.1초)로 계산해 높이 1.6, 몸 앞쪽으로 줄였다.
- **Play(C5):** 가만히 서 있으면 돌진 한 번에 한 번만 맞는다. 점프로 두 번 모두 넘었다. 왼쪽 끝에서 Player가 벽 쪽에 있으면 반대쪽으로 달린다. 양 끝에서 X 15.5와 36.8에 서며, 일어설 때 그림이 튀지 않는다. 달리는 중에 처치하면 바로 멈춘다. 횡베기의 그림 자리도 전과 같다.
- **공용 코드:** 잿불 악마의 던지기, 도약, 연속 도약, 주먹, 그로기가 전과 같다.

### 4.113 타락한 왕 도약 내려찍기와 충격파

- 도약은 `GroundedBossJumpAttackSO`를 그대로 쓴다. 착지 모션이 앞으로 나아가므로 `GroundedBossLeapAttackSO`에 `Landing Advance`를 더하고 착지 모션의 `OnFrame`에서 옮긴다.
- 벽에 붙은 Player에게 착지하면 나아갈 자리가 없어 그림이 0.76유닛 튀었다. 그만큼 자리를 남기고 착지하게 해 0.02유닛으로 줄였다.
- 그림의 체공 0.39초로 9유닛을 뛰면 초속 23유닛이라 0.55초로 늘렸다. 높이를 유지하려고 왕의 중력을 6배로 두고 공중 모션의 장별 시간을 같은 비율로 늘렸다.
- 충격파는 `BossShockwaveFollowUpSO`(놓을 자리)와 `GroundShockwave2D`(번짐과 피해)로 나눴다. 거인의 내려찍기도 이어서 쓴다. 판정의 이동은 클립이 맡아 그림과 어긋나지 않는다.
- **Play(C5):** 서 있으면 착지에 한 번 맞는다(피해 3). 착지 자리에서 4.4유닛 떨어져 서 있으면 충격파에 맞고(피해 2), 점프하면 맞지 않는다. Dash로 비킨 뒤 점프하면 둘 다 피한다. 다 솟은 충격파 위에 내려서도 맞지 않는다. 몸 윗면은 천장보다 약 1.7유닛 낮다. 양쪽 벽 앞에 착지해도 끼지 않는다.
- **중단:** 공중에서 처치하거나 Player가 죽으면 수평 이동을 멈추고 바로 내려앉는다. 착지 순간 처치하면 충격파는 끝까지 번진 뒤 사라진다.
- **공용 코드:** 잿불 악마의 한 번 도약은 Player 자리에 착지해 한 번 맞히고, 연속 도약, 던지기, 그로기, 주먹, 포효가 나온다.

### 4.114 타락한 왕 검기

- 코드는 바꾸지 않았다. 잿불 악마의 두 줄 발사와 경로 표시에 왕의 검기 탄, 명중, 소리를 연결했다.
- 바닥 여유를 잿불 악마와 같은 0.05로 두었더니 C5에서 바닥 줄이 나오자마자 사라졌다. C5의 바닥(`BoxCollider2D`)은 0.065유닛 위의 탄도 닿은 것으로 처리한다. F6의 바닥(`CompositeCollider2D`)에서는 같은 값의 불덩이가 끝까지 난다. 검기만 0.1로 올렸다.
- **Play(C5):** 위쪽 두 줄은 서 있으면 지나간다. 아래쪽 두 줄은 서 있으면 맞고 점프로 넘는다. 가운데가 빌 때는 서 있으면 맞고, 뛰어올라 공중 Dash로 사이를 통과한다. 벽에 닿으면 명중 그림을 내고 사라지며, 이어서 돌진한다.
- **중단:** 겨누는 도중 왕을 처치하거나 Player가 죽으면 경로 표시가 바로 사라지고 검기가 나가지 않는다.

### 4.115 타락한 왕 그로기와 소리, 충격 연출

- 그로기는 잿불 악마의 `BossStaggerState`와 `BossStaggerFeedback`을 그대로 쓰고 클립과 Animator 전이만 더했다. 무너지는 모션을 사망과 함께 쓰므로 `Kneel` → `Collapse` 전이에 `IsDeath` 조건을 넣었다.
- `GroundedBossBoxAttackSO`의 입자 생성을 `SpawnParticles()`로 나누었다. 돌진이 타격과 상관없는 때에 먼지를 띄워야 하기 때문이다. 방향은 공격 방향 대신 보스가 보는 쪽을 쓴다. 돌진은 달리는 방향이 공격 방향과 다를 수 있다.
- 착지 충격과 먼지는 입자 하나가 시트를 재생하는 Prefab 3개로 만들었다.
- **Play(C5):** 체력을 절반 아래로 내리면 하던 공격 단계를 마친 뒤 한 번만 무릎을 꿇고, 일어나 다시 공격한다. 무너지는 도중과 버티는 중에 처치하면 다시 서지 않고 쓰러져 엔딩으로 이어진다. 그로기 중에 Player가 죽고 다시 도전하면 왕이 체력 30으로 왕좌에 앉아 있다. 배경음, 등장, 도약, 착지, 베기, 돌진, 피격, 그로기, 사망 소리의 재생을 확인했다.
- **회귀(F6):** 잿불 악마의 지면 파편이 앞 1.8유닛과 발밑에 전과 같이 생기고 그로기도 같다.
- **미검증:** 난이도, 전투 시간, 소리의 느낌은 직접 플레이로 확인해야 한다.

### 4.116 전투 구역 잠금

- 장벽과 카메라가 보스 한 명의 `BossEngagement`를 구독해, 왕에서 거인으로 이어질 때 구역이 풀리는 문제가 있었다. 여러 보스의 교전을 하나로 모으는 `BossArenaLock`을 두고 F6·V7·C5의 장벽과 카메라를 여기에 연결했다. 등장음과 전투 배경음은 보스마다 다르므로 그대로 `BossEngagement`를 구독한다.
- 왕의 충격파 Animator(`FallenKing_Shockwave.controller`)가 내용 없이 저장되어 있던 것을 고쳤다. 편집기 메모리에만 상태가 있어 Play에서는 드러나지 않았고, 프로젝트를 새로 받으면 충격파가 번지지 않는 상태였다.
- **Play(F6·V7·C5):** 교전, Player 사망, 재도전, 처치에서 장벽의 위치와 개폐, 카메라 경계를 바꾸기 전과 후에 기록해 비교했고 모두 같다.
- **Play(C5, 보스 둘):** 시험용으로 왕을 하나 더 이어 두면 첫 왕이 쓰러져 사라지고 다음 왕이 켜질 때까지 장벽과 카메라가 풀리지 않고, 두 번째가 쓰러지면 풀린다. Player가 왼쪽 장벽에 붙어 있어도 다음 보스가 교전을 시작한다.

### 4.117 거인 등장과 홀 붕괴

- 거인은 걷지도 돌아서지도 않아 Motor와 몸통 Collider가 없다. `RootedBossCombatSetup`을 따로 두고, 맞는 곳은 손마다 `BossHitPart`를 붙여 본체 체력에 넘긴다.
- 홀이 무너지는 그림이 없어 `ThroneHallCollapse`가 흰빛 뒤에서 배경을 바꾼다. 왕의 마지막 모습이 사라지는 순간을 가리도록 빛은 서서히 밝아지지 않고 바로 덮는다.
- 엔딩 화면은 버튼을 누를 때까지 머물러 돌무더기도 계속 남아야 한다. 시간이 지나면 지우는 `CinderRemains` 대신 `BossRemains`를 쓰고, 처치를 기록하지 않는 보스는 조건을 비워 둘 수 있게 했다.
- 서 있을 때 쓰러지면 그로기의 무너짐 클립을 먼저 재생하고 사망 클립으로 잇는다. 거인의 그로기는 모션을 연결하기 전까지 시작 체력을 0%로 두어 막았다.
- **Play(C5):** 왕 처치부터 엔딩까지 장벽과 카메라가 풀리지 않고 이어진다. 거인은 왼쪽 끝, 가운데, 오른쪽 끝의 Player 모두와 교전을 시작하고, 일어서는 동안 피해를 받지 않는다. 엔딩은 거인이 사라진 뒤 나온다.
- **Play(C5, 피격):** 두 손은 한 번 휘두를 때 체력이 한 번만 줄고, 두 손 사이의 몸과 손 위, 바깥쪽은 맞지 않는다.
- **Play(C5, 재도전):** 거인과 싸우다 죽으면 홀이 원래 모습이고 왕이 체력 30으로 왕좌에 앉아 있다.
- **Play(V7):** 대사제의 유품이 쓰러진 자리에 전과 같이 남는다.

### 4.118 거인 주먹과 쓸기

- 주먹과 쓸기는 범위와 시점만 다르다. `RootedBossStrikeSO` 하나가 클립이 부르는 번호의 범위를 판정하게 해, 번개 내려찍기도 에셋과 클립만 더해 만들 수 있게 했다.
- 거인은 돌아서지 않아 좌우 반전으로 다른 손을 만들 수 없다. 손마다 클립을 따로 두고 `IsRightHand`로 고른다.
- 전류는 구역 끝까지 달려야 해서 왕의 충격파 대신 `AgentProjectile2D`로 만들었다. 처치한 뒤에도 전류가 달리지 않도록 `BeginDeath()`를 공개했다.
- 손의 피격 Collider는 클립이 옮긴다. 주먹을 치켜든 동안은 끄고, 바닥을 치고 머무는 동안은 주먹 자리로 옮긴다. 공격이 끊기면 `Idle`이 기본 자리로 되돌린다.
- 쓸기는 맞은 Player를 손이 움직이는 쪽으로 민다. 공용 넉백은 보스 가운데에서 바깥으로만 밀어 손의 움직임과 거꾸로 보이므로, `AgentMeleeHitHandler2D.PerformAttack`이 미는 방향을 받을 수 있게 했다.
- 피해(주먹, 쓸기, 전류 모두 2)와 패턴 간격(1.3초)은 왕과 같은 값으로 시작한다. 타격음은 기존 소리를 임시로 넣었고 6단계에서 고른다.
- **Play(C5, 판정):** 두 손의 주먹과 쓸기를 안쪽 끝, 바깥쪽 끝, 높이의 경계 안팎에서 재어 32가지 모두 그림대로 맞거나 빗나갔다. 한 공격은 한 번만 맞힌다. 전류는 구역 양 끝에서 꺼지고, 1.3유닛 뜨면 지나간다.
- **Play(C5, 넉백):** 쓸기는 가운데에서 2유닛과 7유닛 떨어진 Player를 양손 모두 반대쪽 벽까지 0.5초 안에 날려 보내고 한 번만 맞힌다. 주먹의 넉백은 전과 같이 바깥으로 약 1유닛이다.
- **Play(C5, 피격):** 치켜든 주먹은 맞지 않고 바닥을 친 주먹은 맞는다.
- **Play(C5, 연계):** 거리 여섯 곳에서 200번씩 골라 계획한 순서만 나왔다.
- **Play(C5, 중단):** 주먹을 치켜든 때, 전류가 달리는 때, 쓸기 도중에 거인을 처치하면 사망 모션으로 이어지고 전류와 판정이 남지 않는다. 전류가 달리는 때와 쓸기 도중에 Player가 죽으면 추가 타격 없이 왕부터 다시 시작한다.
- **미검증:** 직접 조작할 때의 난이도, 화면 흔들림과 소리의 느낌.

### 4.119 거인 번개 내려찍기

- 주먹과 쓸기의 `RootedBossStrikeSO`를 그대로 쓰고, 판정하는 동안 계속 맞히는 `Hits Repeatedly`만 더했다. 맞는 간격은 Player의 무적 시간에 맡겨 따로 재지 않는다.
- 맞으면 벗어나지 못하는 공격으로 정했다(사용자). 넉백이 있으면 벽 쪽으로 밀려 빠져나갈 틈이 생기므로 0으로 두었다. 한 번의 피해는 1이다.
- 0.5초마다 한 번씩만 맞아 띄엄띄엄해 보였다. 피해를 잘게 나누려면 Player의 무적(`Health.TakeDamage`)을 건너뛰는 길이 필요하다. 지속 피해를 쓰는 공격이 이것뿐이라 피해 구조는 그대로 두고(사용자), 타격 사이를 감전 이펙트와 약 2초짜리 전기 소리로 채웠다.
- 기둥은 높고 좁으며 전류는 낮고 넓어 한 범위로 판정할 수 없다. 한 번에 한 범위만 판정하는 구조를 유지하고, 기둥이 보이는 동안 클립이 두 범위를 장마다 번갈아 부른다.
- **Play(C5, 피해):** 가운데에서 4유닛, 구역 왼쪽 끝, 제자리 점프 중에 모두 약 0.5초 간격으로 네 번 맞아 체력이 10에서 6이 된다. 맞은 뒤 점프와 대시를 되풀이해도 벗어나지 못한다.
- **Play(C5, 회피):** 벽에서 2유닛쯤 떨어져 2.65~2.88초에 벽으로 뛰고 벽 점프를 한 번 하면 맞지 않는다(오른쪽 네 가지, 왼쪽 한 가지). 2.5초에 뛰면 끝나기 직전에 한 번 맞는다.
- **Play(C5, 중단):** 번개를 쥔 동안과 전류가 흐르는 동안 거인을 처치하면 사망 모션으로 이어지고 판정이 남지 않는다. 번개에 맞아 Player가 죽으면 번개 그림과 판정이 바로 사라진다.
- **Play(C5, 감전):** 감전이 첫 타격부터 마지막 타격 0.5초 뒤까지 이어지고, 공중에서 맞고 떨어지는 Player도 따라간다. 도중에 거인을 처치하면 바로 지워진다.
- **Play(C5, 피격):** 번개를 쥐고 치켜든 손은 맞지 않고, 바닥을 찍은 주먹은 가운데에서 맞는다.
- **Play(C5, 선택):** 거리마다 500번씩 고르면 번개 내려찍기가 7.5 이하에서는 약 26%, 그보다 멀면 50% 나온다.
- **미검증:** 직접 조작할 때의 난이도, 화면 흔들림과 소리의 느낌.

### 4.120 거인 심장 방전

- 부채꼴 발사가 대사제의 `BossWarpMotor2D`를 직접 불러 거인이 쓸 수 없었다. 돌아서는 동작을 `BossAttackContext.Face`로 받게 하고, 돌아서지 않는 거인은 비워 둔다.
- 쏘는 자리는 공격 방향으로 뒤집던 것을 보스의 Transform 기준으로 바꿨다. 거인은 왼쪽을 노려도 심장이 그대로 있어야 한다. 대사제는 공격을 시작할 때 몸을 뒤집으므로 결과가 같다.
- 심장의 높이를 3.2로 두었더니 구체가 심장 빛의 왼쪽 위에서 퍼졌다. 그림에서 재어 (0.5, 2.8)로 고쳤다.
- 구체는 방향마다 그림이 따로 있고 돌리지 않는다. 그림을 고르는 일은 `ProjectileDirectionSprite`에 맡기고 `AgentProjectile2D`는 고치지 않았다.
- 7.5보다 멀면 번개 내려찍기가 절반 나왔다. 주먹 A를 원거리에도 넣어, 어느 거리에서나 번개와 방전이 각각 약 20%씩 나온다(거리마다 2,000번).
- **Play(C5):** 24개가 정한 각도와 그림으로 나간다. 심장 아래와 가운데에서 4~5유닛까지는 두 번, 7유닛에서는 한 번 맞는다(두 번째 발사 15도).
- **회귀(V7):** 대사제의 성화와 공중 발사가 양쪽 방향에서 설정한 자리와 각도로 나간다.
- 두 번째 발사는 15도로 시작했으나 양쪽 구석에 서 있기만 해도 맞지 않았고, 점프로 구체 사이를 지나는 시험도 두 번 다 한 번 맞았다. 20도로 바꿨다(사용자).
- 거인을 처치한 뒤 날아가던 구체에 체력 2를 잃었다. `RadialProjectileLauncher2D`가 쏜 보스의 체력을 받아, 보스가 쓰러지면 날아가던 탄을 끄게 했다. 대사제에도 같이 적용된다(사용자).
- **Play(C5, 수정 뒤):** 양쪽 구석과 7유닛에서 한 번씩 맞고, 옆으로 비킨 뒤 점프하면 맞지 않는다. 구체 21개가 떠 있을 때 거인을 처치하면 모두 꺼지고 Player는 맞지 않는다.
- **Play(V7, 수정 뒤):** 성화가 떠 있을 때 대사제를 처치하면 모두 꺼지고 Player는 맞지 않는다. 처치 전의 발사 자리와 각도는 이전과 같다.
- **미검증:** 직접 조작할 때의 난이도, 화면 흔들림의 느낌. 발사음과 명중음은 임시로 왕의 검기와 같다.

### 4.121 거인 그로기와 공격 소리

- 그로기는 왕과 같은 `BossStaggerState`와 `BossStaggerFeedback`을 쓰고, 코드는 고치지 않았다. 버티기와 일어남 클립, Animator 전이, 머리의 `BossHitPart`(`HeadHit`)만 더했다.
- 무너지는 모션을 사망과 함께 쓰므로 `GroggyDown` → `Death`는 `IsDeath`, `GroggyDown` → `GroggyHold`는 사망이 아닐 때로 나눴다.
- 주먹, 쓸기, 방전 소리는 가진 음원을 섞어 만들었다. 주먹의 바닥 전류가 꺼지는 소리도 왕의 검기 명중음에서 전기음으로 바꿨다. `FallenGiant_Smite`의 압축 품질이 1로 들어가 있어 다른 효과음과 같은 0.7로 고쳤다.
- **Play(C5):** 무너짐 0.73초, 버티기 2.08초, 일어남 0.74초 뒤 다음 공격을 시작한다. 그로기에서는 머리만 맞고, Player가 실제로 벤 콤보가 1, 2, 6씩 들어간다. 무너지는 중, 버티는 중, 일어나는 중에 처치하면 다시 서지 않고 쓰러진다. 그로기 중에 Player가 죽어도 거인은 일어나 대기로 돌아간다.
- **Play(C5, 이어서):** 왕 처치 → 거인 등장 → 공격 → 그로기 → 처치 → 엔딩 화면까지 오류 없이 이어진다. 소리는 주먹과 쓸기의 첫 판정, 구체의 발사와 소멸에 맞춰 난다.
- 콤보 한 번이 9라서 버티는 동안 계속 베면 1.7초 만에 체력 14가 모두 줄어든다. 그로기에서 바로 끝날 수 있어 보스의 체력을 올렸다(4.122).
- Play를 멈출 때 `BossEndingTrigger`와 `ThroneHallCollapse`에서 `NullReferenceException`이 난다. 에디터가 Play를 끝내며 이미 파괴된 보스의 참조를 비우기 때문이다. 게임 중에는 참조가 남아 있어 나지 않으므로 코드는 고치지 않았다.
- **미검증:** 직접 조작할 때의 난이도, 소리의 느낌.

### 4.122 보스 체력 상향

네 보스의 체력이 모두 30이라 콤보 두세 번에 끝났다. 전투가 길어지도록 크게 올렸다(사용자). 콤보 한 번(약 1초)의 피해는 9이고 무기 조각마다 3씩 는다. 싸우는 시간의 30% 동안 벨 수 있다고 어림했다.

| 보스 | 체력 | 그때까지의 무기 조각 | 예상 전투 시간 | 조각이 없을 때 |
| --- | --- | --- | --- | --- |
| 잿불 악마 | 120 | 1개 | 약 35초 | 약 45초 |
| 대사제 | 160 | 2개 | 약 35초 | 약 1분 |
| 왕 | 160 | 3개 | 약 30초 | 약 1분 |
| 거인 | 200 | 3개 | 약 35초 | 약 1분 15초 |

- 그로기, 2페이즈, 잿불 악마의 어깨 탄환은 체력 비율로 정해지므로 설정을 고치지 않았다.
- **Play(F6, V7, C5):** 네 보스 모두 절반보다 1 많을 때는 그로기에 들어가지 않고 절반이 되면 들어간다. 대사제는 이어서 2페이즈로 바뀌고, 왕 다음에 거인이 나온다.
- **미검증:** 직접 조작할 때의 전투 시간과 난이도.

### 4.123 잿불 악마 걷기

- 왕의 `BossApproach`를 붙이고 이동 클립과 Animator의 `Move`, `IsMoving`만 더했다. 코드는 고치지 않았다. 만들어 두었던 이동 시트(8장, 1.2초, 초속 2.5유닛)를 썼다.
- 공통 회복을 0.8초에서 1.2초로 늘렸다(사용자). 걷기 모션이 한 번 온전히 나오고, 가까이 있는 Player는 콤보 한 번을 넣을 틈이 생긴다.
- **Play(F6):** 먼 거리에서 1.19초 동안 2.9유닛을 걸어온다. 여덟 장이 한 번씩 나오고 평균 속도는 초속 2.4유닛이다. 5.8유닛에서 걷기 시작하면 3.8유닛에서 떨지 않고 멈춘다. 3유닛에 있으면 걷지 않는다. 연계 도중에는 걷지 않고, 양 끝에서도 구역 안(X 15.6~36.4)에 머문다.
- **Play(F6, 중단):** 걷는 중에 체력이 절반이 되면 바로 그로기에 들어가고, 처치하면 그 자리에서 쓰러진다. Player가 죽으면 멈춰 대기한다.
- 공격 여섯 종류가 모두 나왔고 오류가 없었다.
- **미검증:** 직접 조작할 때의 난이도.

### 4.124 보스 통합 검증

- Title의 새 게임부터 엔딩까지 마을 두 갈래를 양쪽 순서로 자동 진행했다. 저장 위치는 임시 파일로 바꿨다. 맵 안에서는 출구나 문 앞으로 옮기고, 보스는 교전 준비가 끝난 뒤 큰 피해로 쓰러뜨렸다.
- **진행 조건:** 한 갈래만 마치면 V2 뒷문이 안내 대사와 함께 막히고 검이 나타나지 않는다. 둘을 모두 마치면 어느 순서든 문이 열리고, 검과 사제가 나타난다. V1의 대사도 순서에 맞게 바뀐다.
- **엔딩:** 왕 → 거인 → 엔딩이 이어지고 거인이 사라진 뒤 1.5초에 엔딩이 나온다. Title로 돌아간다. 왕과 거인의 처치는 저장하지 않는다.
- **이어하기:** 단계별 저장 8개를 새로 켠 실행에서 불러왔다. 처치한 보스는 없고, 유품, 능력, 시작 위치가 저장한 때와 같다.
- **재도전:** 대사제, 왕, 거인과 싸우다 죽으면 마지막 체크포인트에서 체력을 모두 채워 시작하고, 보스도 체력을 모두 채운 채 다시 교전한다. 거인에게 죽으면 왕부터 시작한다.
- 오류는 없었다.
- **미검증:** 맵을 걸어서 지나는 통과, 실제 공격으로 이기는 전투, 난이도와 소리.

### 4.125 잿불 악마 도약 소리와 포효 높이

- 직접 플레이에서 끝으로 옮기는 도약에 소리가 없고 포효를 점프로 피하기 어렵다는 의견이 나왔다. 코드는 고치지 않았다.
- 도약음 `Boss_Leap`(왕의 도약과 같은 음원, 음량 0.8)을 공중 클립에, 이동 착지음 `Boss_TravelLand`(공격 착지와 같은 음원, 음량 0.45)를 `Cinder_JumpTouchdown`에 넣고 `Visual`에 `AnimationSoundRelay`를 붙였다. 공중 클립을 함께 쓰는 연속 도약과 도약 공격에도 도약음이 난다.
- 포효의 판정 높이를 2.1에서 1.2로 낮췄다. 맞는 순간의 불길은 대부분 0.9, 높은 곳이 1.3 안팎이다. 폭은 불길이 앞뒤 4까지 퍼지므로 그대로 뒀다.
- **Play(F6, 소리):** 뛸 때마다 도약음이 한 번, 이동 착지에 착지음이 한 번 난다. 공격 착지의 충격음은 그대로다.
- **Play(F6, 회피):** 서 있거나 짧게 누른 점프는 맞고, 0.2초 이상 누른 점프는 때를 맞추면 피한다. 판정 위에 머무는 시간은 끝까지 누른 점프가 0.40초에서 0.59초로 늘었고, 0.2초 누른 점프는 0초에서 0.21초가 됐다.

### 4.126 잿불 악마 불덩이를 두 개로 바로 던지기

- 직접 플레이에서 불덩이가 갈라지는 자리(앞 6.5)까지 비어 있어 피하기 너무 쉽다는 의견이 나왔다. 갈라지는 자리를 5로 당겨 봤지만 예고를 보고 보스 쪽으로 걸으면 5~8유닛 어디서든 피해져 난이도가 거의 같았다.
- 던지는 순간 두 개가 각자 경로로 날아가게 바꿨다. `Cinder_Fireball`의 `SplitProjectile2D`를 `AgentProjectile2D`로 바꾸고, 직진 시작점을 앞 3.8로 당겼다. 판정 높이가 1.4이면 4.6유닛과 5.4유닛에서 위로 넘을 수 없어 1.2로 낮췄다.
- 쓰는 곳이 없어진 `SplitProjectile2D`, `Cinder_FireballSplit.png`, 보스 Prefab과 던지기 클립의 `ThrowSplit`을 지웠다. 재정의하는 클래스가 없어진 `AgentProjectile2D`의 `Initialize`는 일반 메서드로 되돌리고 `Advance`는 `FixedUpdate`에 합쳤다.
- **Play(F6, 판정):** 불덩이가 지나는 높이에 서 있으면 3~9유닛에서 맞고 2.4유닛에서는 맞지 않는다. 아래가 비면 3~7유닛에서 맞지 않는다.
- **Play(F6, 회피):** 위가 빌 때는 4.6, 5.4, 7유닛, 가운데가 빌 때는 4.6, 7유닛에서 Dash 없이 점프 9번 모두 피했다. 위가 빌 때 뛰는 시점의 여유는 0.08초쯤이다. 예고가 뜬 지 0.4초 뒤에 보스 쪽으로 걸으면 5유닛에서만 피하고 6~8유닛에서는 맞는다.

### 4.127 대사제 모이는 탄과 불기둥 소리

- 직접 플레이에서 텔레포트 뒤의 부채꼴 발사는 보스 밑으로 들어가면 모두 빗나가고, 불기둥은 지팡이를 찍을 때만 소리가 난다는 의견이 나왔다.
- 특수 패턴의 탄을 `BossConvergingVolleySO`로 바꿨다. 5발이 한꺼번에 벌어졌다가 쏘는 순간의 Player 위치에 1초 뒤 모인다. 1.1초 간격으로 네 번 쏜다. 하나씩 차례로 쏘는 방식도 만들어 봤지만, 한꺼번에 퍼지는 쪽으로 정하고 지웠다.
- 반복, 간격, 시전 마무리를 `BossRadialVolleySO`에서 부모 `BossVolleySO`로 옮겼다. `AgentProjectile2D`는 `ProjectileCurve`를 받으면 그 길을 따른다. 쓰는 곳이 없어진 `HighPriestAirVolley` 에셋을 지웠다.
- 다섯 발이 같은 순간에 부딪혀 적중음이 최대 다섯 번 겹쳤다. 가운데 탄만 소리를 내게 했다.
- `BossPillarRowSO`는 찍는 순간 `HighPriest_Slam`을, `FirePillar2D`는 솟는 순간 새 Cue `HighPriest_PillarBurst`를 낸다.
- **Play(V7, 탄):** 가만히 서 있으면 방 가운데와 양쪽 벽 앞에서 네 번 모두 맞는다. 보스 밑에서도 네 번 맞는다. 방향을 바꾸며 걸으면 한 번도 맞지 않는다. 2페이즈의 양쪽 발사는 여덟 번 맞는다. 쏘는 도중 보스를 쓰러뜨리면 날아가던 탄도 꺼진다.
- **Play(V7, 소리):** 바닥 성화의 기둥 12개와 내리꽂기의 기둥 1개가 각각 한 번씩 소리를 냈고, 도중에 끊긴 소리는 없다.
- **Play(회귀):** 성화 탄환 3발, 거인의 심장 방전(12발씩 두 번, 두 번째는 20도 회전), 바닥 전류, 잿불 악마의 어깨 탄환이 이전과 같은 방향과 속도로 날아간다. 콘솔 오류는 없다.

### 4.128 대사제 첫 만남의 카메라 연출

- 직접 플레이에서 전투가 너무 빨리 시작돼 대사제를 볼 틈이 없다는 의견이 나왔다. 장벽, 등장음, 이름, 체력 바, 변신이 동시에 시작되고 이름은 1초 만에 사라졌다.
- 처음 만났을 때만 조작을 멈추고 카메라로 비춘다. `BossEntranceShot`이 기록(`BossMet/Id`)을 확인해 `CameraFocusShot`을 재생한다.
- `BossEngagement`의 `Engaged`를 `EntranceStarted`(등장음)와 `Revealed`(체력 바, 자막)로 나누고, 등장 모션은 `IsEntering`을 구독하게 했다. `CameraFocusShot`은 돌아온 때를 알린다. 이름 자막의 시간은 보스마다 정한다.
- **Play(V7, 첫 만남):** 잠금 0초, 변신과 등장음 0.94초, 이름과 체력 바 3.56초, 조작 풀림 5.48초, 첫 공격 6.02초다. 방향키를 누르고 있어도 그동안 움직이지 않는다. 변신하는 동안 무적이다.
- **Play(V7, 재도전):** 죽고 다시 도전하면 연출 없이 시작해 3초에 첫 공격을 한다.
- **Play(V7, 중단):** 연출 2초에 보스를 끄면 조작과 카메라가 바로 돌아오고, 다시 켜면 빠른 시작으로 교전한다.
- **Play(회귀):** 잿불 악마 1초, 왕 2.5초, 거인 3.75초의 첫 공격과 등장음, 체력 바가 이전과 같다. 콘솔 오류는 없다.

### 4.129 대사제 성화 탄환 조준과 등장 방향

- 직접 플레이에서 성화 탄환이 거의 맞지 않고 붙어 있으면 아예 맞지 않는다는 의견이 나왔다. 정한 각도로 쏘아 세 발 중 아래쪽 한 발만 Player 높이를 지났다.
- `BossRadialVolleySO`에 `Aims At Player`를 더해 쏘는 순간의 Player를 가운데로 삼는다. 가운데 방향을 바꾸는 계산은 `RadialShotPattern.AimedAt`이 맡는다. Player 쪽으로 돌아서는 코드는 모이는 탄과 함께 쓰도록 `BossVolleySO.FacePlayer`로 옮겼다. 5발의 간격은 14.5도에서 17도로 넓혔다.
- 변신한 정령이 Player를 등지고 나타나 `BossEntranceTurn`을 추가했다. 불길이 몸을 가린 1.02초에 돌아선다. UniRx의 `Delay`는 실제 시각으로 재어 시점이 밀렸으므로 게임 시간을 쓰는 `Timer`로 바꿨다.
- **Play(V7, 명중):** 3발은 1~13유닛의 여섯 자리, 5발은 1, 5, 13유닛에 가만히 서 있으면 양쪽 모두 맞는다.
- **Play(V7, 회피, 가상 키):** 3발은 1~14유닛의 일곱 자리에서 걷기나 점프로, 5발은 1.5~14유닛의 여섯 자리에서 걷기, 점프, Dash로 피했다. 5발은 몸이 겹칠 만큼 붙으면 앞으로 Dash해도 맞는다.
- **Play(V7, 등장):** 첫 만남에서 정령이 왼쪽의 Player를 보고 나타난다. 재도전과 연출의 시점은 이전과 같다.
- **Play(회귀, C5):** 거인의 심장 방전은 12발씩 두 번, 이전과 같은 방향으로 나간다. 콘솔 오류는 없다.

### 4.130 대사제 페이즈 전환 연출

- 직접 플레이에서 페이즈가 너무 빨리 바뀌어 모습을 볼 틈이 없고, 바뀌는 동안 때릴 수 있어 보인다는 의견이 나왔다.
- 전환을 2.12초에서 3.5초로 늘렸다. 새 그림 없이 `HighPriest_Rage`의 불을 모으는 장과 타오르는 장을 되풀이했다.
- `BossPhaseShot`을 추가해 전환 동안 조작을 멈추고 `CameraFocusShot`으로 대사제를 비춘다. 비추기만 하는 연출도 쓰도록 `CameraFocusShot.Play`의 `onArrived`를 생략할 수 있게 했다.
- `BossPhaseChangeFeedback`의 터지는 시점은 실제 시각으로 재던 `Delay` 대신 게임 시간을 쓰는 `Timer`로 잰다.
- **Play(V7, 전환):** 그로기 3.2초 뒤 조작이 바로 멈추고, 1.9초에 그림과 소리가 함께 터지며, 3.5초에 피해를 받기 시작하고 3.6초에 조작이 풀린다. 그동안 피해는 0이고, 방향 키를 눌러도 움직이지 않으며, 일시정지가 열리지 않는다. 첫 공격은 4.3초이고 2페이즈 패턴이 이어진다.
- **Play(V7, 중단):** 그로기 도중 Player가 죽으면 카메라 연출이 나오지 않는다. 연출 도중 보스가 꺼지면 조작과 카메라가 돌아온다.
- **Play(V7, 등장):** 첫 만남과 재도전의 시점은 이전과 같다. 게임 코드에서 난 콘솔 오류는 없다.

### 4.131 잿불 악마 첫 만남 연출

- 직접 플레이에서 전투 진입이 너무 빠르다는 의견이 나왔다. 대사제에 쓴 `BossEntranceShot`, `CameraFocusShot`, `BossEntranceMotion`을 잿불 악마 Prefab에 붙였다. 코드는 바꾸지 않았다.
- `Cinder_Entrance` 클립(2.7초)을 만들고 Animator에 `Wait`와 `Entrance`를 추가했다. 포효의 몸동작을 쓰되, 피해가 없는데 공격으로 보이지 않도록 불길은 뺐다.
- 등장음은 `BossEngageSoundEmitter`를 떼고, 입을 벌리는 0.6초 장의 Event로 옮겼다. 같은 장에서 `AnimationShakeRelay`로 화면을 흔든다.
- 처음에는 오른쪽을 보고 있어 Player를 등지고 울부짖었다. Prefab의 처음 방향을 왼쪽으로 바꿨다.
- **Play(F6, 첫 만남):** 0.9초에 웅크리고, 1.6초에 그림, 소리, 이름과 체력 바가 함께 나온다. 4.4초에 조작이 풀리고 4.9초에 첫 공격을 한다. 연출 중에는 이동하지 않고 보스는 피해를 받지 않는다.
- **Play(F6, 재도전):** 카메라 없이 바로 시작하고 첫 공격은 2.7초다. 이전에는 1초였다.
- **Play(F6, 중단과 회귀):** 연출 도중 보스가 꺼지면 조작과 카메라가 돌아온다. 공격 일곱 종류, 걷기, 그로기, 처치와 처치 기록은 이전과 같다. 콘솔 오류는 없다.

### 4.132 왕과 거인의 배경음

- 사용자가 고른 곡으로 왕(`BGM_FallenKing`)은 Adventures of a Knight, 거인(`BGM_FallenGiant`, 신규)은 A Theme for Shanties를 쓴다. 음량은 두 곡의 평균 크기를 재어 0.8과 1로 맞췄다.
- `ThroneHallCollapse`가 홀이 바뀌는 순간 거인전 곡을 재생한다. 이전에는 왕의 곡이 거인전 끝까지 이어졌다.
- 잿불 악마만 쓰는 `BGM_Boss`의 이름을 `BGM_Cinder`로 바꿨다. 참조와 음량은 그대로다.
- 맵에 들어오자마자 왕의 곡이 나와 `BossArenaBgm`을 추가했다. 입장할 때는 성 탐색 곡(`BGM_Castle`)이 나오고, 전투 구역이 잠기는 순간 왕의 곡으로 바뀐다. 교전 상태를 구독하면 왕이 쓰러지는 약 3.4초 동안 탐색 곡으로 돌아가므로, 거인까지 유지되는 `BossArenaLock`을 구독한다.
- **Play(C5):** 입장, 왕전, 거인전, 엔딩의 곡이 순서대로 나온다. 왕이 사라지는 순간부터 1초 동안 거인의 곡으로 바뀌고, 거인이 켜질 때 전환이 끝난다. 거인전에서 죽으면 입장 곡부터 다시 시작한다.

### 4.133 왕의 근거리 패턴 확대

- 직접 플레이에서 붙어 싸우면 베기만 나온다는 의견이 나왔다. 근거리(4.5유닛 이하)에 허용된 패턴이 베기 둘뿐이었다. 돌진과 도약 순서의 거리에 근거리를 더했다. 코드는 바꾸지 않았다.
- **선택 비율:** 거리마다 4,000번 골라 근거리는 네 패턴이 25%씩 나오고, 같은 패턴이 이어지지 않았다. C5에서 계속 붙어 있는 동안 17번 가운데 돌진 8, 도약 4, 베기 5번이 나왔다.
- **돌진(거리 1~4유닛):** 서 있으면 달리기 시작하는 0.86초에 맞는다. 점프는 겨눔 시작 후 0.4~0.65초(1유닛), 0.55~0.65초(2.5유닛), 0.65초(4유닛)에 뛰어 피했다. 1, 2.5유닛에서는 겨누는 동안 왕의 뒤로 걷거나 Dash해도 피했다. 벽에 몰리면 반대쪽으로 달려가 맞지 않는다.
- **도약:** 서 있으면 착지에 맞는다(1, 4유닛). 도약 직전에 Dash로 비키고 충격파를 점프로 넘으면 피한다(1, 2.5유닛).

### 4.134 왕의 가슴에 칼이 박히는 소리

- 쓰러지는 장면에서 칼이 몸을 뚫는 순간에 소리가 없었다. 가진 음원의 찌르는 소리, 금속음, 낮은 북을 섞어 `FallenKing_Impale`(1.9초)을 만들고 `FallenKing_Collapse` 클립의 1.5초 Event에 연결했다. 코드는 바꾸지 않았다.
- **Play(C5):** 서 있을 때 처치하면 2.41초, 그로기 중에 처치하면 1.51초에 칼이 박히는 그림과 같은 프레임에서 난다. 사망음은 그 전에 잦아들고, 홀이 무너지는 소리는 약 0.9초 뒤에 난다.

### 4.135 보스의 즉시 그로기

- 체력이 기준 이하가 돼도 하던 공격을 마치고 바닥에 있어야 그로기에 들어갔다. 거인의 번개 내려찍기처럼 긴 공격은 끝까지 이어졌다. 공격 완료와 접지 조건을 빼서, 공격 중이거나 공중에 있어도 다음 프레임에 들어가게 했다.
- **그로기 시간:** Setup이 넘기던 `CanStagger`를 `IsOnFloor`로 바꾸고, `BossStaggerState`가 바닥에 닿은 때부터 시간을 잰다. 떨어지는 시간 때문에 반격할 시간이 줄지 않는다.
- **대사제:** `BossDeathDescent`를 `BossFloorDescent`로 바꿔 그로기 때도 바닥까지 내린다. 체력 대신 `BossController.StateChanged`를 구독한다.
- **Animator:** 왕, 거인, 대사제의 공격 상태에 `IsHit` 직접 전이를 넣어 대기 자세를 거치지 않게 했다. 왕은 걷기에서도 그로기 전이를 먼저 본다.
- **Play:** 잿불 악마 6, 대사제 4, 왕 5, 거인 4가지 상황에서 모두 한 프레임 만에 들어갔다. 공중에서 시작해도 바닥에서 1초, 3.2초, 2.96초를 채우고 다음 패턴이나 페이즈 전환으로 이어졌다. 번개 내려찍기를 끊으면 번개 그림과 피해가 남지 않고 머리만 맞는다. 대사제가 공중에서 쓰러지면 전처럼 바닥까지 내려온다.

### 4.136 거인이 쓰러질 때의 폭발과 검 소리

- 거인의 심장이 폭발하는 순간과 왕의 검이 돌무더기에 꽂히는 순간에 화면만 흔들리고 소리가 없었다. 가진 음원을 섞어 `FallenGiant_Burst`(1.9초)와 `FallenGiant_SwordFall`(1.6초)을 만들고 `FallenGiant_Death` 클립의 1.05초와 1.94초 Event에 연결했다. 거인 Prefab에 `AnimationSoundRelay`를 붙였다. 코드는 바꾸지 않았다.
- **Play(C5):** 폭발과 검 소리는 그로기 중에 처치하면 1.07초와 1.96초, 서 있을 때 처치하면 1.81초와 2.69초에 해당 그림과 같은 프레임에서 난다. 검이 꽂힐 때 폭발음은 이미 잦아들어 있다.

### 4.137 코드 파일 형식 통일

- 표기 통일의 첫 단계다. `namespace`가 없던 13개 파일에 넣고(대화 3개는 `ProjectRE`, 에디터 도구 10개는 `ProjectRE.EditorTools`), 들여쓰기가 빠진 51개 파일을 맞췄다. 빠진 `private` 8곳, `PlayerController`의 `#region`, 줄 끝 주석 3개도 고쳤다. 동작은 바꾸지 않았다.
- **확인:** 들여쓰기만 바꾼 파일은 공백을 뺀 차이가 없다. 컴파일 오류가 없고, Prefab 157개와 빌드 Scene 23개에 이번 변경으로 빠진 스크립트가 없다. 대화 에셋 16개와 NPC의 연결이 유지되고, V1에서 사제의 대사가 나온다.
- 보존 중인 `InGameChunk.unity`의 `HUD`에는 예전에 지운 스크립트 하나가 비어 있다. 범위 밖이라 두었다.

### 4.138 비공개 필드 이름 통일

- 함정 8개, 감지 부품 4개, `DeathTransition`의 비공개 필드 92개를 `_이름`으로 바꿨다. 이 중 50개는 저장되는 필드라 Prefab 22개와 `Castle_C2`, `Castle_C3`, `Forest_F4`에 적힌 이름 102곳도 함께 바꿨다. `FormerlySerializedAs`는 남기지 않았다.
- `AttackState`, `FlyingMonsterAttackSO`, `GroundedMonsterMotionAttackSO`의 `protected` 필드 7개를 속성으로 바꿨다. 관통 돌진이 방향을 다시 정하므로 `Direction`만 파생 클래스가 바꿀 수 있고, 나머지는 읽기만 한다.
- **확인:** 모든 Prefab과 빌드 Scene에 있는 해당 부품 187개의 값 648줄이 바꾸기 전과 같다. C2·C3·F4를 플레이해 화살, 톱날, 불꽃, 무너지는 발판이 설정값대로 움직이고 몬스터가 순찰, 감지, 추격, 공격을 한다. 고정 맵에 없는 가시 머리, 철퇴, 불 함정은 플레이 중에 만들어 확인했다.

### 4.139 Animator 값 전달 방식 통일

- `AgentAnimator`, `PlayerAnimator`, `GroundedMonsterAnimator`, `FlyingMonsterAnimator`가 enum과 Dictionary로 찾던 파라미터 해시를 보스처럼 `int` 필드로 바꿨다. enum 10개와 공통 등록·설정 함수 6개를 없앴고, 밖에서 부르는 함수는 그대로다.
- 파라미터 이름이 비었거나 틀리면 예외 대신 Unity의 경고가 나온다. 지금 데이터 에셋에는 빈 이름이 없다.
- **확인:** Agent Prefab 14종에서 모든 함수를 불러(202회) 바뀐 Animator 값이 이전과 같다. Player의 이동, 점프, 콤보, 공중 공격, 대시, 벽 붙기, 피격, 사망 모션의 순서가 이전과 같고, 일반 몬스터 7종의 모션과 값도 이전에 나온 것이 모두 나온다.

### 4.140 몬스터 탄환 발사 코드 통합

- `FlyingProjectileAttackSO`와 `GroundedMonsterProjectileAttackSO`에 똑같이 있던 각도 계산, 생성, 초기화를 새 정적 클래스 `ProjectileLauncher2D`로 옮겼다. 두 SO는 위치와 방향만 정한다. 보스의 검기와 전류는 탄환을 돌리지 않고 뒤집으므로 합치지 않았다.
- **확인:** 플라잉아이, 유령, 푸른 마법사, 버섯이 여러 방향으로 쏜 28발의 위치, 회전, 방향, 피해, 수명이 이전과 같고, 실제로 맞은 피해도 같다.
- **표기 통일 전체 확인:** 4.137~4.140을 마친 상태에서 새 게임부터 엔딩까지 자동으로 진행했다. 맵 19개, 능력 3개, 보스 4체, 잠긴 문을 지나 엔딩 화면까지 오류가 없다. 보스는 직접 싸우지 않고 피해를 한 번에 주어 쓰러뜨렸다.

### 4.141 벽 타기 조작 개선

- 직접 플레이에서 같은 벽에 다시 붙어도 뛰지 못해 불편했다. `WallJumpHandler2D`의 같은 벽 제한을 지웠다.
- 벽에서 떨어진 뒤 0.12초 안의 점프를 벽 점프로 받는다. 판단은 새 클래스 `WallJumpGrace`가 맡고, `WallSlideHandler2D`가 떨어지는 순간을 `SlideEnded`로 알린다.
- 탈 수 있는 벽을 `PlayerMotorData.climbableLayers`로 정했다. `WallDetector.IsTouchingWall`은 확인할 레이어를 받는다. 몬스터의 벽 판단은 그대로다.
- 맵 변경은 [고정 맵 로그](../../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#44-타지-못하는-벽-구분)에 있다.
- **확인:** 가상 키로 C2·C4·C5·V5의 벽 하나를 계속 올랐다. 떨어진 뒤 0.03초와 0.06초에 누른 점프는 벽 점프가 됐고 0.2초 뒤에는 되지 않았다.

### 4.142 대사제 내리꽂기의 번지는 불

- 찍은 자리에서 양옆 끝까지 낮은 불길이 번진다. 차례로 놓는 일은 새 클래스 `FirePillarSpread`가 맡고 `BossDiveAttackSO`가 시작, 진행, 중단을 알린다. 후속 공격 SO는 공격이 도중에 끝날 때 불을 끌 방법이 없어 쓰지 않았다.
- 불길은 `FirePillar2D`를 그대로 쓰는 `HighPriest_FloorFire` Prefab이다. 간격 2유닛, 0.1초마다 번지고 피해는 한 번에 1이다.
- Animator에 `Dive Wait`를 더해 꽂히는 모션 뒤 불이 꺼질 때까지 대기 그림을 쓴다.
- 거인의 번개 내려찍기와 같은 규칙으로 맞은 Player를 묶고 계속 맞힌다(사용자). 가만히 선 Player는 물리가 쉬어 `OnTriggerStay2D`가 오지 않으므로 물리 스텝마다 직접 찾는다.
- 닿은 대상에게 피해를 주는 일을 `DamageZone2D`로 뺐다. `FirePillar2D`가 모션과 피해를 함께 맡고 `GroundShockwave2D`에도 같은 코드가 있어 둘이 함께 쓰게 했다. 기존 불기둥 두 개와 왕의 충격파는 들어올 때 한 번 맞고 넉백도 이전과 같다.
- 거인의 `RootedBossStrikeSO`는 `AgentMeleeHitHandler2D`를 그대로 쓴다. 판정 범위가 공격 에셋에 있고 클립이 장마다 범위를 바꾸며, 불은 자리마다 켜지고 꺼지는 때가 달라 몸에 붙은 판정 하나로 나타낼 수 없다. 피해와 넉백 적용, 맞는 간격은 `AgentAttackHitUtility2D`와 `Health`를 함께 쓴다.
- 맞은 Player의 몸이 불에 휩싸인다(사용자). `DamageZoneHitEffect`가 맞은 대상에 0.6초짜리 불을 붙이고, 0.5초 뒤의 다음 타격과 겹쳐 이어 보인다. 거인의 감전은 거인이 쓰러지면 바로 지워야 해서 공격 SO가 직접 들고 있지만, 이 불은 짧게 꺼지게 두면 되므로 대상의 자식으로 붙인다.
- **확인:** 바닥에 서 있으면 0.5초마다 세 번 맞았다. 맞은 횟수만큼 불이 붙고 몸을 따라간 뒤 사라졌다. 맞은 뒤 달리거나 점프, Dash로 벗어나려 해도 서너 번 맞았다. 불씨가 보인 뒤 4유닛을 달려 관에 오르면 맞지 않았고, 관 위에 있다가 불기둥을 피한 뒤 돌아와도 맞지 않았다. 불이 타는 중 그로기가 되면 판정이 바로 꺼졌다.

### 4.143 공격 판정 클래스 이름 정리

때리는 쪽과 맞는 쪽이 모두 `Hit`을 써서 구분하기 어려웠다(사용자). 때리는 쪽 이름을 판정하는 방법이 드러나게 바꿨다. 동작은 그대로다.

| 이전 | 이후 | 역할 |
| --- | --- | --- |
| `AgentMeleeHitHandler2D` | `AgentAttackBox2D` | 몸을 기준으로 잡은 사각형 안을 때린다. 거인의 번개도 써서 `Melee`를 뺐다 |
| `AgentAttackHitUtility2D` | `DamageUtility2D` | 대상 하나에 피해와 넉백을 전달한다 |

- 맵에 놓인 영역의 판정은 4.142절의 `DamageZone2D`가 맡는다. 맞는 쪽(`HitState`, `BossHitPart`)과 적중 연출(`PlayerHitFeedback`, `PlayerHitImpact`)의 이름은 유지했다.
- `.meta`를 함께 옮겨 Prefab 연결을 유지했다. 이 절보다 앞선 기록에는 이전 이름이 남아 있다.
- **확인:** 모든 Prefab에 누락된 스크립트가 없다. Play에서 Player의 콤보와 공중 공격, C3의 지상·원거리·공중 몬스터, 왕과 거인의 공격이 모두 맞았다. 왕의 충격파와 대사제의 불도 맞는 횟수가 이전과 같다.

### 4.144 잿불 악마의 붕괴음과 거인의 번개 소리

- 잿불 악마가 무너질 때와 거인이 번개를 쥐고 버티는 2.5초 동안 소리가 없었다(사용자). `Cinder_Collapse`와 `FallenGiant_SmiteCharge`를 만들어 각 클립의 0.54초와 0.40초 Event에 연결했다. 코드는 바꾸지 않았다.
- 붕괴음은 가진 음원을 섞어 불이 꺼지는 소리 뒤에 돌이 무너지게 했다. 거인의 소리는 계산으로 만든 낮은 음과 튀는 소리에 전기 음원을 얹어, 내려찍기에 가까울수록 높고 커진다.
- **확인:** Play에서 거인의 소리가 0.40초에 시작해 2.96초의 내려찍기 소리로 이어졌고, 잿불 악마의 소리는 사망 클립 0.54초에 시작했다.
- **남은 점:** 번개를 쥔 도중에 거인이 그로기가 되면 이미 시작한 소리가 최대 2.5초까지 이어진다. 1.2초에 그로기로 만들자 1.55초 더 들렸다. 4.145절에서 고쳤다.

### 4.145 거인의 번개 소리가 그로기 때 멈추게

- 번개 소리를 클립 Event에서 `SmiteChargeSound` 오브젝트로 옮겼다. `FallenGiant_Smite` 클립이 0.40초에 켜고 2.96초에 끄며, 오브젝트의 `SustainedSoundEmitter`가 켜져 있는 동안 소리를 낸다. 다른 클립으로 넘어가면 Animator가 기본값(꺼짐)으로 되돌려 소리도 멈춘다. 보스 코드는 바꾸지 않았다.
- **확인:** Play에서 소리가 0.40초에 시작해 내려찍기 직전에 끝났다. 1.20초에 그로기로 만들자 1.21초에 상태가 바뀌는 프레임에서 멈췄다.

### 4.146 Player의 적중음과 묵직한 칼 소리

- Player의 칼 소리는 낮은 음이 거의 없어 가벼웠고(사용자), 타격 판정과 함께 시작하지만 0.08~0.22초 뒤에야 가장 커졌다. 낮은 바람 소리를 중심으로 다시 섞어 0.04초에 가장 커지게 했다.
- `PlayerSoundEmitter`가 `AgentAttackBox2D.HitLanded`를 구독해 적중할 때 `SFX_HitImpact`를 한 번 낸다. 맞은 쪽의 피격음은 그대로 함께 난다.
- Player 피격, 흑기사 사망, 왕의 대검 소리도 섞어 만든 것으로 바꿨다. 왕의 대검은 고블린 공격과 같은 음원을 쓰고 있었다.
- **확인:** Play에서 허공을 벨 때는 칼 소리만, 흑기사를 벨 때는 칼·피격·타격음이 같은 프레임에 났다. 흑기사의 사망음은 사망 클립과 같은 프레임에 시작했다. 왕의 대검 소리는 횡베기 0.58초, 내려치기 0.71초의 타격 순간에 났다.

### 4.147 Player 피격 연출

- 적을 때릴 때보다 맞을 때의 화면 흔들림이 더 약했고, 맞은 뒤 0.5초 무적인 것도 보이지 않았다. 맞을 때 0.12초 히트 스톱을 더하고 흔들림을 0.15·0.2초에서 0.35·0.25초로 키웠다.
- `PlayerDamagedEffect`가 몸 가운데에 붉은 파열을 띄우고, `PlayerInvulnerabilityBlink`가 무적 동안 몸을 깜빡인다. `Health`에는 무적 여부를 읽는 `IsHitInvulnerable`만 더했고 피해와 무적 판정은 그대로다.
- **확인:** Play에서 0.12초 멈춘 뒤 파열이 이어졌고, 깜빡임은 무적과 함께 끝났다. 멈춘 동안 일시정지하거나 적중과 피격이 겹쳐도 배속이 1로 돌아왔다. 가시 복귀와 리스폰 뒤에 흐린 몸이나 효과가 남지 않았다. 쓰러지는 피해에서는 멈춤, 흔들림, 파열만 나온 뒤 사망 모션이 이어졌다. 피해를 계속 주면 2.6초 동안 다섯 번 맞았고 게임이 약 20% 느려졌다.

### 4.148 밟은 바닥 공개

- 발걸음을 바닥마다 다르게 내려면 밟은 바닥을 알아야 한다. `GroundDetector`가 마지막으로 밟은 `GroundCollider`와 `GroundPoint`를 공개한다. 접지 판정과 `OnGroundedChanged`는 그대로다.
- 바닥의 소리는 새 클래스 `PlayerGroundSurface`가 찾고 `PlayerSoundEmitter`는 받은 소리를 낸다. `PlayerSoundEmitter`의 `_footsteps`와 `_land`는 `GroundSoundSet` 에셋으로 옮겼다.
- **확인:** [고정 맵 로그 50절](../../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#50-바닥별-발걸음).

### 4.149 Player 이펙트를 한 클래스로

- 벽을 차는 순간 먼지가 없어 튕겨 나가는 힘이 약했다. 먼지를 띄우는 클래스를 따로 두면 비슷한 클래스가 셋이 되므로, `PlayerDamagedEffect`와 `PlayerHitImpact`를 지우고 `PlayerEffectEmitter` 하나로 모았다(사용자). 소리를 모두 맡는 `PlayerSoundEmitter`와 같은 방식이다.
- 벽 부서짐의 이펙트는 합치지 않았다. 같은 부분이 `Instantiate` 한 줄뿐이고, 합치면 한 클래스가 벽과 Player를 모두 알아야 한다.
- 벽 점프는 벽에서 떨어진 뒤 0.12초까지 된다. 먼지가 허공에 뜨지 않도록 발 높이에서 벽을 찾아 그 자리에 띄운다. 벽 점프 코드는 바꾸지 않았다.
- **확인:** Play에서 F3·C4의 양쪽 벽, V7의 왼쪽 벽, F3의 벽에서 떨어진 직후에 벽 점프를 했다. 먼지가 모두 벽면에 붙어 나왔고 오른쪽 벽에서 뒤집혔으며 끝나면 사라졌다. F2에서 고블린을 양쪽에서 때리고 피해를 받았을 때의 이펙트는 전과 같은 자리와 방향이었다.

### 4.150 스태미나 삭제와 체력 바, 보스 등장 연출

- 8초 동안 쉬지 않고 공격해도 스태미나는 10 중 9.7까지만 줄었고 Dash는 쓰지 않았다. 게임이 빠른 전투로 바뀌어 `Stamina`와 공격 비용, 막대 클래스 세 개를 지웠다(사용자). `PlayerAttackHandler`는 접지와 전략의 사용 제한만 확인한다.
- 체력 바는 최대 체력이 10이든 18이든 길이가 같아 강해진 티가 나지 않았다. 디자인은 그대로 두고 `HealthBarLength`가 길이만 늘린다(사용자). 리스폰 직후에는 조각 보너스가 늦게 붙어 막대가 줄었다 늘 수 있어 늘리기만 한다.
- `HealthViewModel`은 비율 계산 한 줄뿐이라 지우고 `HealthView`가 `Health`를 직접 받는다.
- 보스 등장 자막은 체력 바와 같은 이름을 두 번 보여 줬다. `BossIntroCaption`을 지우고, 이름과 체력 바가 나타나는 것을 등장 연출로 쓴다(사용자). 이름은 자막 크기로 나타났다가 줄어든다. 잿불 악마와 대사제에게만 있던 연출을 네 보스가 함께 쓴다.
- **확인:** Play에서 지상 콤보와 공중 공격 한 번 제한이 유지됐다. 피해, 회복, 조각 획득, 리스폰에서 막대의 채움과 길이가 맞았다. 네 보스의 연출이 나왔고, 연출 중에 피해를 준 잿불 악마의 막대는 남은 체력 75%까지 찼다. 보스가 쓰러지거나 맵을 떠나면 사라졌다. 저장 파일에서 이어하기는 실행하지 않았다.

### 4.151 쓸 수 있는 상호작용 대상 알림

- 상호작용 키를 몰라 막히는 일이 있어, 대상 위에 키와 할 일을 띄웠다. 표시와 실제 입력의 조건이 어긋나지 않도록 `PlayerInteractionHandler`의 조건을 `CanInteract` 하나로 모으고 `AvailableTarget`으로 알린다.
- `IInteractable`에 `ActionName`을 더했다. 문, NPC, 레버, 획득물이 자기 동작 이름을 정하므로 표시 쪽에 종류별 분기가 없다.
- **확인:** Play에서 사제, 문, 레버, 막힌 조각, 능력 획득물의 이름이 맞았다. 공중, 대화, 맵 이동, 사망 중에는 숨었고, F2와 V4의 숨은 방은 벽 밖에서 표시가 새지 않았다.

## 5. 검증 상태

아래 완료 기록은 당시 검증 이력이다. Controller 상속 변경 후 Player·몬스터·보스 회귀는 4.28절에 기록한다. 공격별 피해량·범위와 전체 경계 조건의 검증 상태는 FSM 진행 현황을 참고한다.


| 항목 | 상태 | 근거 / 남은 확인 |
| --- | --- | --- |
| Player·Monster 공격 SO 전략 | 구현·설정 이전·최종 컴파일 확인 완료 / Play 대기 | 새 SO 4개·실행 클래스 6개. 수치 전부 일치·역할/모션값·Variant Override 유지·잔여 구형 참조 없음. 네 Prefab과 InGame Missing Script 0, InGame clean. 실제 회귀·실행 상태 독립·파괴 후 제거는 사용자 조작으로 확인 |
| 지상 Monster 자체 FSM·전략 분리 | 코드·Prefab·SO·컴파일 확인 완료 / Play 대기 | 8개 State·전용 전이·일반/배후 전략, 기존 수치·GUID·참조 유지. 실제 수동 조작은 아래 최신 회귀 항목 기준 |
| C# 컴파일 | Monster 제작 단계 완료 | 공용 Rule·Monster 코드 추가 후 Unity 컴파일 오류 없음. 아래 Player prefab 초기화 문제는 별도 런타임 설정 문제 |
| Hero Animator parameter 계약 | 완료 | `PlayerAnimationDataSO`와 Animator parameter 이름을 기준으로 등록 |
| Prefab Animator 바인딩 | 완료 | `Player`, `ProjectRE_Player Variant` 모두 Hero child Animator 연결 |
| Grounded Blend Tree 구성 | 완료 | `MoveSpeed`로 Idle/Move 표현 |
| 점프 요청 이벤트 전환 | 코드 완료, 수동 검증 필요 | GroundedState의 JumpTransition 구독 중에만 요청을 수신하도록 변경. 공중 Jump 입력 뒤 착지 재점프 여부 확인 필요 |
| Attack Sub State Machine 진입 분기 | 완료 | 외부 직접 Combo 전이 제거, `Attack` Entry의 `AttackType` 분기 구성 완료 |
| 공격 홀드 상태/Animator 동기화 | 이전 구조 수동 확인, End 분리 후 재확인 필요 | 기존 Grounded/Fall 공격 진입·홀드 반복 검증 이력은 유지. 이번 End 모션 추가 후 실제 입력·이벤트 동기화는 별도 수동 확인 |
| Combo Attack 코드 구조 | 완료 | Combo Handler·입력 버퍼·End Event 기반 다음 타격 시작을 제거. 최초 Attack은 AttackTransition, Combo 연결은 Animator 내부 전이로 분리 |
| Combo 1→2→3 진행 | 이전 구조 수동 확인, End 분리 후 재확인 필요 | 기존 건너뜀 해결 이력 유지. 이번 분리 구성의 독립 Animator 빠른 Trigger 평가 통과. 실제 조작감·분기 직전/직후 입력은 수동 확인 |
| Combo 종료 뒤 입력 초기화 | 구조 유지, 새 End 흐름 수동 확인 필요 | 별도 버퍼 없음, 기존 OnExit의 Trigger 초기화 유지. 독립 평가의 End 중 추가 Trigger 시나리오는 통과했지만 실제 입력 누수 확인과 구분 |
| AttackEndTransition·End 클립 분리 | 에셋 구현·정적 검증 완료, Play 모드 확인 필요 | 공격 클립 End 이벤트 0개, 대응 End마다 종료 이벤트 1개. 기존 공용 Rule로 Grounded/Fall 복귀하며 실제 게임 이벤트 발생은 아직 확인하지 않음 |
| Plan7 독립 Animator 평가 | 직접 Exit 제거 전 8개 시나리오 통과 | 단발·2타·3타·빠른 연타·End 중 입력·공중 Grounded/Fall 복귀·Hit 중단. Edit 모드에서 End 신호를 수동 호출한 평가이며 실제 Player 테스트가 아님 |
| 기존 Attack → Exit 4개 제거 | 사용자 확인·현재 에셋 검사 완료 | 사용자가 제거해도 문제없다고 확인. End → Exit와 상위 복귀·Any State Hit/Death는 유지. 제거 후 자동 평가를 다시 실행한 결과로 기록하지 않음 |
| Hero_Jump Sub State Machine 진입 분기 | 코드/구성 완료, 수동 검증 필요 | Jump/Fall Bool 상호 배제 및 Entry 분기 구성 완료. 점프와 낙하 시작 흐름을 Play Mode에서 확인 필요 |
| Animator 공통 Exit 전이 | 수동 검증 완료 | 공중 내부 State의 `IsJump == false AND IsFall == false → Exit`와 상위 `Hero_Jump → Grounded / Attack / Dash` 라우팅 동작 확인 |
| DashState 공용화·실행 로직 | 코드 구현 완료, 기존 상태 전이 수동 확인 | Handler의 거리·벽 기반 완료, State 실행 호출, 착지 이벤트 횟수 초기화 구현. 최신 Player 연속 Dash·착지 수동 검증은 별도 확인 |
| 착지·피격 종료 복귀 | Player 전체 수동 흐름 미완료 | 공용 Rule 회귀 검사와 전체 게임 조작 검증을 구분. Grounded·IsGrounded의 전체 수동 흐름 재확인 필요 |
| Monster 네 상태·전이 등록 | 제작 단계 검증 완료 | 정확히 네 Type key와 파생 Attack·Hit 인스턴스, 모든 전이 목적지 등록 확인 |
| Goblin 이동·단발 공격 | 제작 단계 Play Mode 검증 완료 | 좌·우 이동·정지·방향 전환·y 입력 제외, 공격 진입 시 수평 정지, 실제 Clip OnFrame에서 대상 체력 10→8 및 End 후 Grounded 복귀 확인 |
| 공격 요청 누수·피격 반복 | 제작 단계 검증 완료 | 공격 중 추가 요청이 다음 공격으로 예약되지 않음. 12회 반복 공격·피격에서 이전 flag 잔류 없음 |
| Monster 피격·사망 | 제작 단계 Play Mode 검증 완료 | Grounded/Attack→Hit→Grounded, Grounded/Attack/Hit의 치명타→Death 직접 전환, 실제 Death End 후 제거 확인 |
| Action·UniRx 구독 수명 | 제작 단계 검증 완료 | GetHit 중복 구독·Dispose·재진입, 이미 true인 사망 값, 파괴된 객체의 입력·State 전환 연결 해제 확인 |
| Goblin prefab·Override | 제작 단계 연결 검증 완료 | Missing Script 없음, 실제 Animator 1개, 다섯 Override slot·Clip Animation Event 연결 확인 |
| Monster Refactoring3-1 컴파일 | 완료 | 변경된 Player 연결·Target·Attack·ChaseReturn·Context 코드의 Unity 재컴파일 성공. Console 현재 컴파일 오류 없음 |
| 현재 시야 기준 추적·상실 대기·복귀 | 사용자 수동 검증 완료 | 초기 위치 거리 제한 제거 후 시야 안에서 추적, 시야 이탈 후 1.5초 대기·복귀, 대기 중 재인식 시 추적 재개 정상 동작 확인 |
| Monster 행동 설정·공유 상태 Blackboard 통일 | 코드·Graph·컴파일 확인 완료, 수동 회귀 필요 | 기존 변수·노드·필드 연결 보존, 신규 거리·상태 필드와 모든 반복 Action 연결, 실행 상하위 동일 변수 객체 확인. 최신 순찰·공격·대기·복귀는 미관찰 |
| Monster Blackboard·행동 흐름 단순화 | 코드·Graph·컴파일 확인 완료, 수동 회귀 필요 | 모든 Action Context 단일 연결, LostTarget·Both Guard·기본 대기/복귀, 요청 노드 1개·Handler 간격 관리 확인. 대기·복귀 재인식과 거리 밖 공격 시도 등 최신 Play는 미관찰 |
| 공용 Rule의 Player 회귀 | 조건부 검증 완료 | 테스트 객체에만 누락된 DashHandler 보완 후 지상/공중 AttackEnd·Hit 복귀·기존 Hit 우선 사망 순서 확인. 원본 Player prefab의 정상 초기화까지 보장하지 않음 |
| 기존 Orc 잔여 참조 | 제작 단계 검사 완료 | 삭제 대상 C# 이름·Orc prefab GUID 잔여 참조 없음. 원본 아트·관련 없는 Agent 에셋 보존 |
| Goblin 시각·밸런스 | 수동 검증 필요 | 발 위치·크기·Clip FPS·공격 프레임·Collider·공격 범위·체력·피해 조정 필요 |

초기 Monster 제작 단계의 실행 검증은 원래 InGame 씬을 보존한 임시 Play Mode 씬에서 외부 명령과 실제 Animator Clip 이벤트로 수행했다. 제작 후 원래 씬을 복원했다. 해당 과거 결과는 수동 화면 검증과 구분한다. 이번 Monster Refactoring3-1의 시야 기준 추적·복귀는 별도로 사용자 수동 확인을 받았으며, 로그 갱신만으로 테스트를 재실행한 것은 아니다.

Plan7의 독립 Animator 평가는 Preview Scene에서 저장된 Controller를 재생했다. Edit 모드에서는 Animation Event가 자동 발행되지 않아 클립 이벤트 시점에 기존 Proxy의 OnAnimationEnd를 수동 호출하고 AttackEndTransition을 평가한 뒤 FSM 종료 파라미터를 모의 적용했다. 결과는 경로·종료 규칙 연결 확인으로 한정한다. 임시 `Codex_ComboPlan7Verification` 파일·오브젝트는 제거했고 생산 코드·에셋에 포함하지 않았다. 사용자의 직접 Exit 삭제 후 이번 로그 최신화에서는 저장된 에셋만 정적으로 점검했다.

Player 회귀 검사에서는 저장된 `ProjectRE_Player Variant.prefab`에 AgentDashHandler2D가 없어 PlayerController.Awake의 초기화 오류가 발생했다. 당시 InGame 인스턴스에는 해당 컴포넌트가 있었으며, 원본 prefab은 수정하지 않고 테스트 객체에만 보완했다. 기존 설정 문제는 Monster 구현과 분리해 보류한다. Play Mode 진입 중 Pipeline 요청 한 번은 메인 스레드 시간 제한으로 실행되지 않았고, 진입 완료 후 재실행한 Monster 검증은 성공했다.

### 최신 지상 Monster·Player 회귀 확인 대기

ScenePlayerManager가 실제 Player를 참조하는 InGame에서 사용자가 Play·조작한다. 상태·Animator·공격 결과·Console을 읽어 확인하며 자동 입력·타격·위치 변경으로 대체하지 않는다. 아래 항목은 실제 통과 기록이 아니다.

| 사용자 조작·상황 | 기대 결과 |
|---|---|
| 시야 밖에서 시작 | PatrolWait → Patrol 반복. 최초 미감지에 상실 대기·복귀 없음 |
| 같은 높이에서 시야 진입 | Chase. HomeX에서 멀어져도 시야 유효 시 추적 유지 |
| 공격 거리 진입·반복 관찰 | 일반 공격 또는 배후 접근 후 실제 공격. 준비 중 타격 없음 |
| 정상 공격 종료 | 기존 간격 1초 유지. 거리 밖이면 Chase |
| 배후 준비 중 시야 이탈 | 정지·상실 대기 1.5초 후 Return |
| 대기·복귀 중 재인식 | 즉시 Chase 재개 |
| 실제 공격 모션 중 시야 이탈 | 현재 공격 완료 후 상황 재판정 |
| 공격·추적 중 피격·사망 | Hit/Death 우선, 잔여 이동·Trigger·Preview 없음. Hit 종료 후 다음 행동·Animator 일치, Death End 후 제거 |
| Monster 비활성화·재활성화 | 대상 재연결, HomeX·간격·SO 복제본 유지 |
| Player 이동·Jump·Dash·지상/공중 공격 | 기존 조작·콤보·Event·단계별 범위·Stamina 유지 |
| 같은 SO를 사용하는 두 Monster와 개체 제거 | 참조·Status·타이머 독립, 제거된 개체의 실행 SO만 정리 |

### Flying Eye 비행 FSM

- 비행 Motor·이동 Handler를 재사용하고 최초 위치 주변 원형 순찰, XY 추적·상실 대기·복귀와 피격·사망 전이를 구성했다. Player 연결은 지상 Monster와 같은 ScenePlayerManager 우선·Player Manager 등록 흐름을 사용한다.
- Attack Sub State Machine에 Attack1 돌진·Attack2 단발 타격·Attack3 투사체를 연결하고, 공격 거리·간격과 동작을 비행 전용 공격 SO로 분리했다. 후보 공격은 거리 조건에 따라 선택하고, 각 개체가 실행 SO를 복제한다.
- 피격 시 이전 State 이동을 정리한 뒤 대기 중인 넉백을 적용하고, 사망 시 이동을 정지한다. 비행 Motor의 좌우 전환은 기존 Scale 크기를 유지한다.
- Flying 공용 Prefab·Animator와 Flying Eye Variant·Override·SO를 연결했다. Unity 컴파일과 Prefab 참조·Clip Event 구성을 확인했다. Play에서 순찰 대기·XY 추적·Attack1 모션 반복을 관찰했고, 피격 넉백과 사망 모션 후 제거는 사용자 확인을 받았다. 별도 Play에서 `eval`로 Player 위치를 이동하여 상실 대기 → 복귀와 복귀 중 재인식 → 추적을 확인했다. 공격 간격·중단과 전체 회귀는 확인이 필요하다.
- 공격 1차 Play에서 세 공격 선택과 각 피해량 적용을 관찰하고, 두 Flying Eye의 SO 복제본이 서로 다른 것을 확인했다. 이후 단발 피해 중복 방지·비활성 대상의 충돌 복구 조건을 수정했으며 해당 최종 변경은 재컴파일·Play 확인이 남았다. 벽·공격 중단·투사체 독립 수명·기존 Agent 회귀도 미검증이다.

**2026-11-28 추가 검증:** 최종 변경의 Unity 컴파일을 확인하고 InGame Play에서 다음을 관찰했다.

- 세 공격의 선택과 피해를 확인했다. 공격 종료 후 약 1.5초 간격을 유지하며 원거리 공격 후 근접 거리로 접근했다.
- Attack1은 첫 타격 시 피해 2를 한 번 적용했고, 임시 벽 접촉과 대상 이탈 시 최대 거리 3에서 각각 마무리로 전환했다. Attack2는 벽에서 멈춘 후 타격 Event를 소비하고 모션을 완료했다.
- 투사체는 Player에게 피해 2를 한 번 적용하거나 벽에 닿은 뒤 판정을 끄고 소멸했다. 발사 직후 소유자에게 치명 피해를 적용한 경우 본체 제거 후에도 이동하고 수명 만료 후 소멸했다.
- Player의 실제 공격으로 공격 중 Hit 전환과 복귀를 확인했다. 돌진 중 사망과 비활성화 시 속도·표시·대상 충돌 무시가 정리됐다.
- Attack2 표시의 중심 오차 0, 크기 약 0.8 × 0.8과 대각선 45도 방향을 확인했다. Attack1의 경로 표시는 길이 3, 폭 0.6이었다. 두 개체의 SO 복제본은 서로 독립적이었고 하나를 제거했을 때 해당 복제본만 제거됐다.
- Player의 실제 입력으로 Goblin·Skeleton 체력 감소를, 두 Monster의 공격으로 Player 체력 감소를 확인했다. 전체 행동·넉백 회귀와 다양한 공격 중단 시점은 남았다.
- InGame 직접 실행 시 기존 `InGameUI.Awake` Managers 연결 오류가 재발했다. Flying 공격 관련 새 Console 오류는 확인되지 않았다. 검증용 임시 벽·가상 입력과 Play 상태는 정리했다.

**Flying Eye 공격 후 후퇴:** 장착 공격의 후퇴 여부로 Attack1·2 종료 후 Retreat에 진입한다. 후퇴는 최초 대상 반대 방향을 유지하고 몸통 Collider로 벽을 검사하며, 이동 거리·최대 시간·대상 상실·피격·사망 시 종료한다. 공격 간격은 후퇴 종료 시 시작하고 Attack3은 공격 종료 시 시작한다. 추적·후퇴 속도와 후퇴 거리·최대 시간은 비행 행동 SO에서 설정한다.

- Unity 컴파일 후 InGame Play에서 Attack1·2 후 약 2 거리의 후퇴와 후퇴 종료 후 약 1.5초 간격, Attack3의 후퇴 없는 기존 간격을 확인했다.
- 임시 벽 앞 종료, 물리 이동 제한 시 1초 시간 종료, 대상 상실 시 대기와 간격 적용을 확인했다. 후퇴 중 피해 적용 시 Hit → Chase, 치명 피해 시 Death, 비활성화·재활성화 시 이동 정지와 간격 적용을 확인했다.
- 최종 물리 정지 보완 후 재컴파일과 후퇴·Chase 복귀를 다시 확인했다. 공격 피해·투사체 발생도 관찰했으며, Player·지상 Monster의 전체 회귀는 별도로 남아 있다. InGame 직접 실행의 기존 `InGameUI.Awake` Managers 오류는 유지된다.
- 후퇴 속도를 6→12, 이동 거리를 2→4로 조정했다. Play에서 약 0.31초 동안 3.71 이동한 뒤 Player 감지 반경 5를 벗어나 대상 상실 대기로 전환된 사례를 확인했다. 더 긴 후퇴와 감지 범위의 상호작용은 조정이 필요할 수 있다.
- Flying Eye의 단일 감지 반경을 5→9로 조정했다. Play에서 거리 7의 최초 감지와 약 3.81 후퇴한 뒤 대상 인식·Chase 복귀를 확인했다.

## 6. 보류 및 예정 사항

### 보류

- Goblin 시각·공격 타이밍·밸런스 수동 검증과 필요한 수치 조정
- 추가 공격 동작 확장. Goblin은 일반·배후 전략에 같은 모션을 사용하고 Skeleton은 공용 Animator의 타입 1·2 모션을 사용함
- 자체 FSM의 최신 순찰·추적·상실 대기·복귀·일반/배후 공격과 Player 회귀 수동 검증
- 비행·낙하·공중 공격·콤보 등 다른 행동 프로필과 다른 Monster 계열의 이행
- Player prefab의 기존 AgentDashHandler2D 누락과 전체 수동 회귀 확인
- Player 공격·End 클립 분리 후 실제 종료 이벤트·콤보 분기·잔여 Trigger·피격 중단·공중 복귀 및 종료 포즈 수동 확인. End 추가에 따른 이동·점프 재개 타이밍 조정
- Health·위치 재설정을 포함한 완전한 풀링·리스폰 정책. 현재 Disable/Enable의 State·대상·이동 정리만 구현

### 다음 권장 순서

1. 5절의 사용자 조작 순서로 새 Monster FSM·전략과 Player 회귀를 확인한다.
2. Goblin 시각·타격·Collider·간격을 수동 검증한 뒤 필요한 SO 값을 조정한다.
3. 같은 지상 일반 Monster는 Controller·State 복제 없이 종별 SO·Override·Variant·장착 전략으로 제작한다.
4. Flying·Boss·새 실제 공격·Runtime Player 교체는 별도 요구·계획으로 진행한다.
