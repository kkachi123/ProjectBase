# FSM 전이·조립 리팩토링

State가 Controller를 통해 모든 기능에 접근하고 직접 전환을 호출하던 초기 FSM을, Factory가 필요한 의존성만 주입하고 전이 규칙이 전환을 결정하는 구조로 바꿨다. 이후 Player·일반 몬스터·보스의 실행 수명을 공용 Controller로 모으고, 부품 조립은 Setup으로 분리했다.

Notion 절: 02 FSM 구성과 전환 책임 · 현재 구조: [Agent FSM 실행과 행동 구조](../../FSM/Architecture/Agent_FSM_Architecture.md)

## 작업 구간과 작성 방식

| 단계 | 기간 | 기준 커밋 | 작성 방식 |
| --- | --- | --- | --- |
| 초기 FSM 제작 | 2026-03 ~ 2026-04 | `9281d1b4a` ~ | 미지정 |
| 1차 구조 전환(전이 규칙·Factory 주입) | 2026-09-20 ~ 2026-10 | `887255a8f` ~ | 미지정 |
| Agent Controller 공용화 | 2026-12-03 ~ 2026-12-05 | 변경 전 `9cfebe21` | 미지정 |
| Setup 조립 통일 | 2026-12-06 | 변경 전 `865da4a4` | 미지정 |
| 코드 규칙 정리(입력 전이·Player 연결) | 2026-12-09 ~ 2026-12-10 | 변경 전 `38e1d007e` | 미지정 |

## 1. 초기 FSM → 전이 규칙과 Factory 주입

### 이전 구조

State 전환마다 객체를 만들지 않도록 필요한 State를 시작할 때 만들어 Dictionary에 두고 재사용했다. 이동·전투 기능은 Handler로 나눴지만 State가 기능에 닿는 경로는 여전히 Controller나 넓은 interface 묶음이었다.

```text
State -> _agent.ChangeState / AgentStateMachine
State -> AgentController 또는 넓은 interface 묶음 -> Input / Movement / Combat / Animator
```

| 구성 | 초기 방식 | 문제 |
| --- | --- | --- |
| 상태 기반 | `AgentStateBase<T>` + `GroundedAgentStateBase` | generic과 지상 전용 기반이 State 구현에 퍼져 구조 이해와 확장이 어려움 |
| 상태 전환 | State 안에서 `_agent.ChangeState(...)` 직접 호출 | 전이 조건과 전환 실행이 섞여 규칙을 재사용·조합하기 어려움 |
| 상태 머신 | `AgentStateMachine<IAgentState>` | Controller·StateMachine·State 사이 전환 책임이 흩어짐 |
| `AgentController` | State 관리와 기능 접근의 중심 | State별 필요 기능이 쌓여 God Object 성격이 커짐 |
| 각 State | Controller나 주입된 interface로 기능 호출 | 생성자만 보고 실제 의존성을 알 수 없음 |
| `IdleState`·`MoveState` | 입력 유무로 나눈 지상 행동 | 연속적인 이동 표현까지 FSM 전환으로 처리 |
| Animator | `IsIdle`·`IsMove` Bool 중심 전이 | FSM 상태와 Animator 표현이 강하게 결합 |

### 개선 구조

```text
ITransitionRule -> State.OnTransition -> AgentController 전환
Controller -> StateFactory -> State(필요한 의존성만 주입)
```

- State 기반을 비제네릭 `AgentStateBase` 하나로 합치고, `AgentStateMachine`을 없애 `AgentController`가 현재 State를 직접 소유한다.
- 전환은 Factory가 조합한 `ITransitionRule`을 순서대로 평가하고 `OnTransition`을 발행하는 방식으로 옮겼다.
- Factory가 State마다 필요한 Handler·Input·Animator capability만 생성자로 넘긴다.
- 지상 정지·이동은 Player `GroundedState` 하나와 Animator Blend Tree로 표현하고, 제어 규칙이 다른 행동만 별도 State로 둔다.

이 전환이 이후 capability interface, `PlayerAnimator` 분리, 몬스터 FSM의 공통 기반이 됐다.

## 2. Controller별 실행 → 공용 Controller와 Setup

### 이전 구조 (`9cfebe21`)

지상·비행 몬스터가 같은 Player 연결 부품을 쓰면서도 연결·해제, 공격 종료 전달, 감지 갱신과 대기를 각각 구현했다. 데몬 슬라임은 전투 부품 조립과 FSM 실행이 한 Controller에 있었다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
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

공용화 직후(`865da4a4`)에도 Player와 두 일반 몬스터 Controller는 부품을 직접 연결했다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    PlayerController --> PlayerStateFactory
    MonsterController <|-- GroundedMonsterController
    MonsterController <|-- FlyingMonsterController
    GroundedMonsterController --> GroundedMonsterStateFactory
    FlyingMonsterController --> FlyingMonsterStateFactory
    BossController --> BossCombatSetup
```

### 개선 구조

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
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

| 변경 | 내용 |
| --- | --- |
| 일반 몬스터 실행기 통합 | 하나의 `MonsterController`가 Player 연결·감지 갱신·공격 종료 신호·실행 SO 해제를 맡는다. 지상 접지 갱신과 비행 전환 후 넉백은 각 Setup이 실행 시점을 받는다. |
| 조립을 Setup으로 이동 | Player는 `PlayerSetup`(`Awake`), 일반 몬스터는 이동 방식별 `MonsterSetup`(`Awake` 확보, `Start` 확정), 보스는 `BossCombatSetup`(`Start`)에서 부품과 State를 받는다. |
| 전이 정책 공용화 | 사망·피격 우선순위와 재인식 시 추적 전환을 `MonsterTransitionRules`에서 한 번 정의한다. |
| Player 연결 공용화 | 몬스터만 쓰던 `MonsterPlayerConnection`을 `AgentPlayerConnection`으로 바꿔 보스도 함께 쓴다. `Managers.Player`의 현재 Player를 연결한다. 고정 맵 Run에서 보스가 Player를 인식하지 못하던 문제가 해결됐다. |
| 입력 요청 전이 공용화 | Attack·Dash·Jump 전이가 각각 구현하던 구독·해제·요청 플래그를 `InputRequestTransition`이 맡는다. 파생 클래스는 시작 조건과 요청 유지 여부만 정한다. |
| 캡슐화 | `AgentStateBase`의 public 전이 목록과 전환 콜백을 private 목록·`AddTransition`·`OnTransition` event로 바꿨다. |

## 효과

- **공통 행동의 수정 범위가 줄었다.** Player 연결 수명은 `AgentPlayerConnection`, 대기 타이머는 `MonsterWaitState`, 사망·피격 우선순위는 `MonsterTransitionRules` 한 곳에서 고친다.
- **같은 행동의 새 지상 몬스터를 에셋으로 추가한다.** 기존 Controller와 Factory를 재사용하고, 외형·수치·장착 공격은 Prefab Variant·SO·Animator Override로 정한다.
- **조립 위치가 일정하다.** Player·일반 몬스터·보스의 부품 연결을 각 Setup에서 찾는다.
- **보스 전투 규칙을 실행부와 따로 확장한다.** 체력 페이즈 같은 규칙은 State와 전투 구성에서 추가하고, 공용 Controller의 시작·갱신·종료 처리를 재사용한다.

## 검증

- 임시 Skeleton Variant가 Controller·Factory 수정 없이 순찰 대기 → 추적 → 공격 → 복귀를 실행했다.
- Play 중 연결한 임시 체력 조건 페이즈가 공용 Controller 수정 없이 한 번 진입·종료한 뒤 기존 공격·회복으로 이어졌다.
- Setup 통일 후 Player·Goblin·Skeleton·Flying Eye·데몬 슬라임의 주요 행동과 Prefab 10개·씬 4개의 Missing Script 0건을 확인했다.

## 근거

- [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 1·2절(초기 구조와 1차 전환), 4.1~4.4·4.8절(전이·구독 수명), 4.28·4.31·4.34절(공용 Controller), 4.39절(Setup)
- [Agent FSM 리팩토링 결과](../../FSM/Work/Result/Agent_FSM_Refactoring_Result.md) · [Agent Setup 구조 통일 결과](../../FSM/Work/Result/Agent_Setup_Refactoring_Result.md) · [FSM 코드 규칙 정리 결과](../../FSM/Work/Result/FSM_Code_Rule_Cleanup_Result.md)
