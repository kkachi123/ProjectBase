# Agent 리팩토링 후 기대 구조

같은 행동을 하는 캐릭터는 기존 Controller·FSM·Prefab을 재사용한다. 새 종을 추가할 때 외형과 수치는 에셋으로 설정하고, 달라지는 공격·이동·전투 규칙만 해당 클래스에서 확장한다.

## Controller와 이동 구조

```mermaid
classDiagram
    direction TB
    class AgentController {
        <<abstract>>
    }
    class MonsterController {
        <<abstract>>
    }
    AgentController <|-- PlayerController
    AgentController <|-- MonsterController
    AgentController <|-- BossController
    MonsterController <|-- GroundedMonsterController
    MonsterController <|-- FlyingMonsterController
    MonsterController --> MonsterPlayerConnection : Player 연결 수명
    AgentController --> AgentStateBase : 현재 상태 실행
    AgentStateBase --> ITransitionRule : 전이 평가
    AgentStateBase <|-- DeathState
    DeathState --> IAgentMovementStop : 이동 정지
    IAgentMovementStop <|.. GroundedMovementHandler2D
    IAgentMovementStop <|.. FlyingMovementHandler2D
```

| 클래스 | 담당 역할 |
| --- | --- |
| `AgentController` | Agent 실행 수명. 공통 초기화, 현재 State 실행·전환·종료와 Animation Event 전달을 관리한다. |
| `PlayerController` | Player 실행에 필요한 입력·지상 이동·공격과 Player Factory를 연결한다. 접지 갱신과 필수 지상 컴포넌트 연결을 함께 유지한다. |
| `MonsterController` | 일반 몬스터의 공통 실행 수명. `MonsterPlayerConnection` 연결·해제, 대상 갱신 후 FSM 실행, 비활성화 시 State 정리 순서를 관리한다. |
| `GroundedMonsterController`·`FlyingMonsterController` | 각각 지상·비행 실행에 필요한 이동·감지·공격 의존성을 연결하고 해당 Factory의 FSM을 사용한다. |
| `BossController` | 보스 전투의 실행 수명. Prefab에 연결된 전투 구성에서 FSM을 받아 시작·중단·종료를 연결한다. |

Player는 `AgentController`를 직접 상속하고 기존 `GroundedMotor2D`·`GroundedMovementHandler2D`·`GroundDetector`를 사용한다. 보스도 이동 방식에 맞는 기존 Motor와 Movement Handler를 구성 시 전달받는다. 지상 보스는 접지와 X축 이동을, 비행 보스는 XY 이동을 사용하는 State와 전이 조건을 갖는다.

## 책임 분리와 확장 기준

| 역할 | 변경이 발생하는 위치 |
| --- | --- |
| FSM 구성 | Factory가 State를 만들고 전이 순서와 목적지를 연결한다. 지상·비행 몬스터와 보스별 전투 규칙을 여기서 확인할 수 있다. |
| 상태 행동과 전이 판단 | State는 현재 행동의 진입·실행·종료를 담당한다. TransitionRule은 해당 전이의 조건을 평가한다. |
| 전투 구역과 대상 인식 | 보스의 Encounter는 전투 구역·대상 유효성·구역 경계를 관리한다. 일반 몬스터는 공통 거리·시야 검사와 지상 전용 높이 조건을 유지한다. |
| 공격 선택과 실행 | AttackHandler는 장착 목록, 후보 선택, 공격 간격을 관리한다. 실제 타격·돌진·도약·발사는 해당 공격 SO가 수행한다. 공용 기반은 원본 SO의 개체별 실행 복제와 해제 수명만 맡는다. |
| 연출과 편집 | Animator는 모션을 제어하고 DamageFeedback은 피격 색상과 복원을 처리한다. Combat Editor는 `IAttackLoadoutSource`에서 원본 SO를 조회하며 피해량·오프셋·크기를 편집한다. 공용 AttackHandler 타입에 Inspector 버튼을 등록한다. |

### 보스 공용 클래스와 이름

데몬 슬라임 Prefab은 공용 `BossController`와 아래의 공용 클래스를 사용한다. 클래스와 파일 이름은 해당 역할에서 데몬 슬라임에 대한 의존성을 제거한 시점에 함께 변경한다.

| 현재 타입 | 목표 타입 | 공용화할 책임과 조건 |
| --- | --- | --- |
| `DemonSlimeEncounter` | `BossEncounter` | 최초 위치에 고정한 사각 전투 구역과 주입된 Player의 생존·구역 진입을 판정한다. 구역 크기와 오프셋은 Prefab별 설정으로 두고, 이동 State는 필요한 축의 경계를 사용한다. |
| `DemonSlimeDamageFeedback` | `AgentDamageFlash` | `Health`와 `SpriteRenderer`로 피격 색상 적용·복원을 처리한다. 보스와 일반 Agent의 Visual에서 같은 컴포넌트를 사용할 수 있다. |
| `DemonSlimeAttackHandler` | `BossAttackHandler` | 보스의 장착 공격 선택과 공격별 재사용 가능 시각을 관리한다. 접지·거리 기준은 공격 사용 조건에서 전달받고, Animation Event의 의미는 각 공격이 해석한다. 데몬 슬라임은 회복 진입 시 쿨타임이 시작되는 기존 규칙을 사용한다. |
| `DemonSlimeAttackSO` | 공용 `BossAttackSO`와 종별 전략 | `BossAttackHandler`가 사용할 발동 조건과 실행·완료·종료 계약을 공용 기반에 둔다. 수평 정지, 점프 착지, 타격 형태는 각 전략이 맡는다. |
| `DemonSlimeAttackState`·`DemonSlimeRecoveryState` | `BossAttackState`·`BossRecoveryState` | 공격 상태는 시작·물리 갱신·Event·종료를 Handler에 전달한다. 회복 상태는 전달받은 회복 시간과 모션을 처리한다. 경직 허용 여부와 회복 후 전이는 Factory가 연결한다. |
| `DemonSlimeTransition<TState>`·`FlyingMonsterTransition` | `ConditionTransition` | 목적 State와 조건 평가를 공용으로 구현한다. 조건과 평가 순서는 각 Factory에 둔다. |

`DemonSlimeStateFactory`는 회복 중 경직 허용, 대상 상실 시 전이, 경직 후 복귀를 연결하는 데몬 슬라임의 전투 구성으로 둔다. `DemonSlimeApproachState`는 접지·공격 준비 조건을 적용해 X축으로 접근한다. 같은 접근 규칙을 쓰는 두 번째 지상 보스가 있으면 이 State를 `GroundedBossApproachState`로 공유한다. `DemonSlimeAnimator`와 Animation Cue, Cleave·JumpAttack SO에는 데몬 슬라임의 모션과 패턴 규칙을 둔다. [분리 전 구조](../Demon_Slime_Refactoring/Demon_Slime_Pre_Refactoring_Architecture.md) · [현재 책임 분리](../Demon_Slime_Refactoring/Demon_Slime_Refactoring_Architecture.md)

### SOLID·OCP·DRY 적용 기준

| 원칙 | 코드 리뷰에서 확인할 기준 |
| --- | --- |
| 단일 책임 SRP | 각 클래스는 하나의 변경 이유를 갖는다. 공격 조건·전투 구역·피격 연출 중 하나를 바꿀 때 해당 책임의 클래스에서 수정이 끝난다. |
| 개방 폐쇄 OCP | 새 종·공격·전투 규칙은 Prefab 연결, 전략 SO, State·Factory에서 확장한다. 기존 공용 Controller의 종별 분기 추가 없이 작동한다. |
| 리스코프 치환 LSP | 하위 Controller는 공용 FSM의 시작·중단·종료 순서를 지킨다. 지상 접지 조건과 비행 이동 규칙은 각각의 실행 구성에서 처리한다. |
| 인터페이스 분리 ISP | State와 도구에는 필요한 계약만 전달한다. 사망 State는 `IAgentMovementStop`, 편집기는 `IAttackLoadoutSource`와 `IAttackDataSource`를 사용한다. |
| 의존성 역전 DIP | 공용 Controller는 제공받은 전투 구성과 State의 계약에 의존한다. 구체적인 보스 Factory·공격 SO·이동 부품 선택은 해당 Prefab 구성에서 해결한다. |
| 중복 제거 DRY | 상태 종료·이벤트 구독 해제·공격 SO 복제와 해제처럼 동작과 변경 이유가 같은 로직을 한곳에서 관리한다. 타이밍과 의미가 다른 접지·넉백·회복 조건은 각 실행 정책에 둔다. |

## 새 캐릭터 제작 시 기대 결과

| 달라지는 요소 | 추가하거나 변경할 항목 |
| --- | --- |
| 외형·수치·모션만 다른 지상 또는 비행 몬스터 | 기존 Prefab의 Variant, 데이터 SO, Animator Override |
| 기본 행동이 같고 점프 공격이 추가된 몬스터 | 점프 공격 SO와 Animation 연결 |
| 전투 흐름이 같고 새 공격이 필요한 보스 | 보스 Prefab의 공격 장착 설정, 공격 SO와 모션 |
| 비행 이동이 필요한 보스 | 기존 비행 이동 부품, 접근 State와 발동 조건. 같은 `BossController` 사용 |
| 체력에 따른 페이즈가 필요한 보스 | 페이즈 State·Transition과 Factory 연결. 같은 `BossController` 사용 |

## 적용 순서

1. Player의 지상 실행 연결을 옮기고, 일반 Monster Controller의 공통 수명과 지상·비행 Factory 경계를 정리한다.
2. 데몬 슬라임을 공용 `BossController`와 주입받는 전투 구성으로 연결한다. 전투 구역·공격 실행 수명·회복·피격 연출에서 공용화 대상으로 정한 클래스의 의존성과 이름을 정리한다.
3. 공통 State 종료, 거리·시야 검사, 조건식 전이와 공격 SO 수명 구현을 재사용한다. 기존 `GroundedMotor2D`·`FlyingMotor2D`·공용 타격 계산을 유지한다.
4. `Agent`의 공용 코드, `GroundedAgent`·`FlyingAgent`의 이동 코드, `Player`·`Monster`·`Boss`의 행동 코드를 역할별로 배치한다. `Controller/`·`StateControl/`·`Attack/` 등 같은 역할의 하위 폴더명을 통일하고 제작 가이드를 갱신한다.

## 완료 확인

- 기존 스크립트의 GUID를 보존하고 컴포넌트를 교체하는 Prefab·Variant는 참조를 이전한다. 직렬화 값, 공격 장착 순서와 Override를 대조하고 Unity 컴파일 오류와 Missing Script가 0건인지 확인한다.
- Player의 점프·착지·Dash·공격, 지상·비행 몬스터의 추적·공격·복귀, 데몬 슬라임의 구역 진입·점프 착지·회복 중 경직을 기존 동작과 비교한다. 비행 몬스터의 후퇴와 피격 후 넉백 적용 순서를 확인한다.
- 피격·사망·비활성화에서 State가 한 번 종료되고, 입력·이벤트 구독과 이동이 정리되는지 확인한다. 오브젝트 제거 시 해당 개체의 공격 SO 복제본이 해제되는지 확인한다.
- 기존 흐름의 새 종은 Variant만으로 구성하고, 새 공격이나 페이즈는 해당 확장 지점에 연결한다. 공용 Controller의 변경 없이 두 경우가 성립하는지 확인한다.

[FSM 진행 현황](../FSM_Progress.md) · [Agent 제작 가이드](../ProjectSkill/FSM_Agent_Creation_Guide.md) · [리팩토링 로그](../Refactoring_Log/FSM_Refactoring_Source_Log.md)
