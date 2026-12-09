# Agent FSM 실행과 행동 구조

Player는 입력에 따라 전이하고, 일반 몬스터와 보스는 감지·거리·전투 상태에 따라 전이한다. 각 Factory가 State와 전이 규칙을 구성하고 `AgentController`가 현재 State를 실행한다.

## 리팩토링 의도

기준 커밋 `9cfebe21`에서는 지상·비행 몬스터가 같은 Player 연결 부품을 사용하면서도 연결·해제, 공격 종료 전달, 감지 갱신과 대기를 각각 구현했다. 데몬 슬라임은 전투 부품을 조립하는 코드와 FSM을 실행하는 코드가 한 Controller에 있었다. 공통 수명 관리를 모으고, 이동 방식과 전투 정책은 필요한 곳에서 바꿀 수 있도록 실행과 구성을 분리했다.

### 리팩토링 전

```mermaid
classDiagram
    direction TB
    AgentController <|-- GroundedAgentController
    GroundedAgentController <|-- PlayerController
    AgentController <|-- GroundedMonsterController
    AgentController <|-- FlyingAgentController
    FlyingAgentController <|-- FlyingMonsterController
    AgentController <|-- DemonSlimeController
    AgentController --> AgentStateBase : 현재 State 실행
    AgentStateBase --> ITransitionRule : 등록 순서로 평가
    DemonSlimeController --> DemonSlimeStateFactory : 상태와 규칙 구성
```

## 구현 내용

```mermaid
classDiagram
    direction TB
    AgentController <|-- PlayerController
    AgentController <|-- MonsterController
    AgentController <|-- BossController
    PlayerController --> PlayerSetup : 입력과 이동 부품 조립
    MonsterController --> MonsterSetup : 몬스터 전투 구성
    MonsterSetup <|-- GroundedMonsterSetup
    MonsterSetup <|-- FlyingMonsterSetup
    AgentController --> AgentStateBase : 실행과 종료
    AgentStateBase --> ITransitionRule : 등록 순서로 평가
    MonsterController --> AgentPlayerConnection : 대상 연결
    BossController --> AgentPlayerConnection : 대상 연결
    BossController --> BossCombatSetup : 전투 구성
    BossCombatSetup <|-- DemonSlimeCombatSetup
    DemonSlimeCombatSetup --> DemonSlimeStateFactory : 상태와 규칙 구성
```

| 책임 | 구현 |
| --- | --- |
| 공통 실행 | `AgentController`가 현재 State를 실행하고 교체하며, 공격 프레임·공격 모션 완료·사망 모션 완료를 전달한다. `AgentStateBase`는 등록 순서대로 전이를 평가하며 진입·종료 때 이벤트형 전이를 구독·해제한다. 전이 목록은 `AddTransition`으로만 추가하고, 전환 알림은 `OnTransition` event로 구독한다. |
| Player | `PlayerSetup`이 입력·이동·공격을 초기화해 `PlayerStateFactory`에 전달한다. Attack·Dash·Jump 전이는 입력 구독과 요청 플래그를 `InputRequestTransition`에서 공유하며, 공격 요청은 시작될 때까지 유지하고 Dash·Jump 요청은 한 번 평가 후 소비한다. 입력 차단에 쓰는 `PlayerInput`은 `TestPlayerManager.RegisterPlayer`가 Player와 함께 등록한다. `PlayerController`는 첫 지상 상태 진입 후 스폰 준비를 공개하고 사망 모션 종료 후 Run 실패를 알린다. |
| 일반 몬스터 | 지상·비행 Setup이 이동 부품과 Factory를 연결한다. 하나의 `MonsterController`가 Player 연결·State 실행과 실행 SO 해제를 담당한다. `MonsterTargetHandler`와 `MonsterWaitState`는 공통 감지와 대기 규칙을 제공한다. |
| 보스 | `BossController`가 `AgentPlayerConnection`으로 일반 몬스터와 같은 Player 연결 우선순위(Scene 배치 Player, 다음 `Managers.Player`)를 사용한다. Prefab의 `BossCombatSetup`에서 상태 목록·시작 상태·실행 의존성을 받는다. `DemonSlimeCombatSetup`이 이동·센서·공격 전략을 연결하고 전투 규칙은 `DemonSlimeStateFactory`가 구성한다. |

`AgentController`는 `OnFrame`을 현재 공격 State의 `OnAttackFrame()`으로 전달한다. 공격 `End`에서는 `OnAttackAnimationEnd()`를 먼저 호출하고 `OnAnimationEnded`를 발행한다. 몬스터와 보스 공격 State는 완료를 Handler에 전달하고, Player는 이벤트 전이에서 접지 여부를 평가한다. 사망 상태의 `End`는 `OnDeathFinished()`를 호출해 기본적으로 오브젝트를 제거한다. Player는 여기서 Run 실패를 알린다.

### 일반 몬스터 행동

Goblin·Skeleton·Flying Eye의 주요 공통 전이다. 각 Factory는 사망 → 피격 → 일반 행동 순서로 평가하도록 등록한다. 대기 종료와 재인식이 겹치면 추적이 우선한다.

```mermaid
stateDiagram-v2
    state "순찰 대기" as PatrolWait
    state "순찰" as Patrol
    state "추적" as Chase
    state "공격" as Attack
    state "대상 상실 대기" as LostWait
    state "복귀" as ReturnHome

    [*] --> PatrolWait
    PatrolWait --> Patrol : 대기 만료
    Patrol --> PatrolWait : 목적지 도착
    PatrolWait --> Chase : 대상 감지
    Patrol --> Chase : 대상 감지
    Chase --> Attack : 유효한 공격 예약
    Chase --> LostWait : 대상 상실
    Attack --> Chase : 종료 후 추적 선택
    Attack --> LostWait : 대상 상실 대기 선택
    LostWait --> ReturnHome : 대기 만료
    LostWait --> Chase : 재인식
    ReturnHome --> Chase : 재인식
    ReturnHome --> Patrol : 복귀 지점 도착
```

| 대상 | 감지와 추적 | 공격 후 전이 |
| --- | --- | --- |
| Goblin·Skeleton | 높이 제한을 적용하고, 장착 공격 중 하나의 수평 사거리에 들어올 때까지 추적한다. | 일반 근접 또는 배후 접근 후 근접 공격을 한다. 종료 시 대상과 공격 조건에 따라 재공격·추적·복귀한다. 배후 접근 중 대상을 잃으면 상실 대기로 간다. |
| Flying Eye | XY 거리로 공격 후보를 고르고 추적 중에는 장착 공격의 최단 사거리까지 접근한다. | 대상이 유효하면 Attack1·2는 후퇴 후 추적하고 Attack3은 추적으로 돌아간다. 공격 완료 시 대상을 잃었으면 상실 대기로 간다. |

### 데몬 슬라임 행동

`BossEncounter`가 살아 있는 Player의 전투 구역 진입을 확인하면 교전을 시작한다. 접지 상태에서 사거리와 쿨타임이 맞으면 공격한다. 준비된 공격이 사거리 밖이면 접근하고, 모든 공격이 쿨타임이면 `Approach`에서 정지한 채 재평가한다.

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Approach : Player가 전투 구역에 진입
    Approach --> Idle : 구역 이탈 또는 대상 무효
    Approach --> Attack : 접지·거리·쿨타임 충족
    Attack --> Approach : 공격 완료·Player가 구역 안
    Attack --> Idle : 대상 무효
    Attack --> Idle : 공격 완료·Player가 구역 밖
    Hit --> Approach : 경직 모션 종료
```

모든 생존 State에서 사망 전이를 먼저 평가한다. 비치명 피해에는 `AgentDamageFlash`의 색상 연출을 적용한다. 현재 전투에서 Hit 진입은 별도 경직 조건이 정의될 때 연결한다. Hit·Death 클립의 `OnAnimationEnd()`는 `AgentController`의 공용 경로로 전달하며, 사망 모션 완료 시 보스를 제거한다.

공격 클립의 `OnFrame`은 타격·검기 발사·도약을 실행하고, `End`는 활성 공격 전략에 모션 완료를 전달한다. Howling은 단발 타격 후에도 전조를 유지하다 Attack State 종료 시 정리한다. Jump는 물리 착지에서 피해를 적용하고, 착지 모션 완료로 Attack State를 나갈 때 Handler가 후속 탄환을 시작한다.

## 개선 효과와 검증 근거

### 개선 효과

- **공통 행동의 수정 범위가 줄었다.** Player 연결 수명은 몬스터와 보스가 함께 쓰는 `AgentPlayerConnection`, 대기 타이머는 공용 `MonsterWaitState`에서 수정한다. 지상·비행 전용 전이와 이동 규칙은 각 Factory와 State에서 조정할 수 있다.
- **공용화 후에도 같은 행동의 새 지상 몬스터는 에셋으로 추가할 수 있다.** 기존 Controller와 Factory를 재사용하고, 종별 외형·수치·장착 공격은 Prefab Variant와 SO, Animator Override에서 설정한다.
- **조립 위치와 공통 전이 규칙이 일정하다.** Player·일반 몬스터·보스의 부품 연결은 Setup에서 찾을 수 있다. 일반 몬스터가 공유하는 사망·피격 우선순위와 대상 재인식 등록은 `MonsterTransitionRules`에서 관리한다. [Controller 비교](Agent_Controller_Comparison.md)
- **보스 전투 규칙을 실행부와 독립적으로 확장할 수 있다.** 체력에 따른 페이즈 같은 규칙을 추가하는 작업은 State와 전투 구성에 집중되고, 공용 Controller의 시작·갱신·종료 처리를 재사용한다.

### 검증 근거

- 임시 Skeleton Variant가 기존 Controller·Factory로 순찰 대기 → 추적 → 공격 → 복귀를 실행했다. 지상 높이 제한, 비행 후퇴, 피격 우선순위도 Play에서 확인했다. [몬스터 회귀 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#431-일반-몬스터-대상대기공격-종료-공용화) · [Variant 확장 검증](../Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증)
- 공용 Controller를 수정하지 않고 Play 중 연결한 임시 체력 조건 페이즈가 한 번 진입·종료한 뒤 기존 공격·회복으로 이어졌다. 데몬 슬라임의 회복 중 경직과 Hit 종료 직전 치명타 후 정상 사망도 확인했다. [보스 회귀 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#432-보스-실행과-전투-구성-분리) · [페이즈 확장 검증](../Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증)

[AgentController](../../../Assets/Scripts/FSM/Agent/Controller/AgentController.cs) · [State 확장 가이드](../ProjectSkill/FSM_State_Extension_Guide.md) · [공격 전략과 SO](Attack_Strategy_Architecture.md)
