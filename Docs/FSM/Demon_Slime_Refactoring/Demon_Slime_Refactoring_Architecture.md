# 데몬 슬라임 1차 리팩토링 후 구조

`DemonSlimeController`는 컴포넌트를 연결하고 FSM 실행과 이벤트 전달을 맡는다. 전투 구역과 대상 조회는 `DemonSlimeEncounter`, 접근 이동은 `DemonSlimeApproachState`, 공격 선택과 쿨타임은 `DemonSlimeAttackHandler`, 실제 타격과 점프는 공격별 SO가 담당한다. 이 문서는 도약 순간에 플레이어 위치를 고정하는 현재 JumpAttack 구현까지 포함한다.

## Controller와 FSM

```mermaid
classDiagram
    AgentController <|-- DemonSlimeController
    AgentController --> AgentStateBase : 현재 State 실행
    AgentStateBase <|-- DemonSlimeIdleState
    AgentStateBase <|-- DemonSlimeApproachState
    AgentStateBase <|-- AttackState
    AgentStateBase <|-- DemonSlimeRecoveryState
    AgentStateBase <|-- HitState
    AgentStateBase <|-- DeathState
    AgentStateBase --> ITransitionRule : 등록 순서로 평가

    MonoBehaviour <|-- DemonSlimeEncounter
    MonoBehaviour <|-- DemonSlimeDamageFeedback
    MonoBehaviour <|-- DemonSlimeAttackHandler
    DemonSlimeController --> DemonSlimeEncounter : 같은 보스 루트에서 조회
    DemonSlimeController --> DemonSlimeDamageFeedback : Visual의 연출 초기화와 활성화
    DemonSlimeController --> DemonSlimeAttackHandler : 같은 보스 루트에서 초기화
    DemonSlimeController ..> DemonSlimeStateFactory : Start에서 조립
    DemonSlimeStateFactory ..> DemonSlimeStateData : 의존성 주입
    DemonSlimeStateFactory ..> AgentStateBase : State와 전이 구성

    DemonSlimeApproachState --> DemonSlimeStateData
    DemonSlimeRecoveryState --> DemonSlimeStateData
    DemonSlimeStateData --> DemonSlimeEncounter
    DemonSlimeStateData --> DemonSlimeAttackHandler
    DemonSlimeStateData --> GroundedMovementHandler2D
```

- 보스 루트의 `DemonSlimeEncounter`에 구역 크기와 오프셋을 설정한다. 편집 중에는 배치 위치를 기준으로 노란 Gizmo를 표시하고, 최초 `Start()`에서 구역을 고정한다. `InGame`의 구역은 38 × 18이며, `Approach`와 JumpAttack 모두 보스의 몸통 너비를 반영해 이동 목표의 X를 제한한다. Encounter는 연결받은 플레이어의 생존·활성 상태와 구역 진입도 판정한다.
- `DemonSlimeStateFactory`는 공용 Hit·Death State와 데몬 슬라임 전용 State를 생성한다. `DemonSlimeStateData`로 필요한 참조를 받기 때문에 State가 Controller를 통해 플레이어 위치나 이동 기능을 조회할 필요가 없다.
- `AgentStateBase`는 매 프레임 전이 조건을 먼저 평가하고, 전이하지 않을 때 현재 행동을 실행한다. `Approach`에서 공격 준비가 완료되는 프레임에는 이동 대신 `Attack`으로 전이한다.
- `Visual`의 `DemonSlimeDamageFeedback`은 같은 오브젝트의 `SpriteRenderer` 색을 비치명 피해에 반응해 0.12초 동안 바꾼다. Controller가 연출을 비활성화하면 체력 구독을 해제하고 색을 즉시 복원한다. 경직은 `Recovery`의 `GetHitTransition`이 판정한다.

### 상태 전이

`Death` 외의 모든 상태에서 사망 조건을 가장 먼저 평가한다. 표에 나온 전이 조건도 왼쪽부터 우선한다.

| 현재 상태 | 전이 조건과 목적지 |
| --- | --- |
| `Idle` | 살아 있는 플레이어가 전투 구역에 들어오면 `Approach` |
| `Approach` | 플레이어가 구역을 벗어나거나 유효하지 않으면 `Idle` → 발동할 공격이 있으면 `Attack` |
| `Attack` | 플레이어가 유효하지 않으면 `Idle` → 공격이 완료되면 `Recovery` |
| `Recovery` | 체력이 감소하면 `Hit` → 플레이어가 유효하지 않으면 `Idle` → 회복 시간이 끝나면 구역 내 대상이 있을 때 `Approach`, 그 외에는 `Idle` |
| `Hit` | 경직 애니메이션 종료 이벤트가 오면 `Approach` |
| `Death` | 사망 애니메이션 종료 이벤트가 오면 오브젝트 제거 |

## 공격 선택과 실행

보스 루트의 `DemonSlimeAttackHandler`에 공격 원본 SO와 Animator 타입을 장착한다. 같은 컴포넌트의 **Open Agent Combat Editor**로 장착 공격을 편집한다. Scene 뷰의 청록색 선과 라벨은 전용 Gizmo가 그리며, 편집 중에는 원본 SO, Play 중에는 실행 복제본의 발동 거리를 표시한다.

```mermaid
classDiagram
    AttackState <|-- DemonSlimeAttackState
    DemonSlimeAttackState --> DemonSlimeAttackHandler : 시작과 이벤트 전달
    DemonSlimeAttackHandler *-- "0..*" DemonSlimeAttackSO : 보스별 실행 복제본
    DemonSlimeAttackSO <|-- DemonSlimeCleaveSO
    DemonSlimeAttackSO <|-- DemonSlimeJumpAttackSO
    DemonSlimeAttackSO --> DemonSlimeAttackContext : 컴포넌트 참조
    DemonSlimeAttackContext --> DemonSlimeEncounter : 플레이어 X와 구역 경계
    DemonSlimeAttackContext --> GroundedMotor2D : 이동과 점프
    DemonSlimeAttackContext --> AgentMeleeHitHandler2D : 사각형 타격
    DemonSlimeAttackContext --> DemonSlimeAnimator : 모션 표현
```

1. **선택** — `Approach`의 전이 조건이 AttackHandler에 현재 대상 X를 넘긴다. 보스가 접지 중이고 개별 쿨타임과 `MaxDistance`를 만족하는 공격을 후보로 모은다. 후보가 하나면 그 공격을 선택하고, 여러 개면 균등하게 추첨한다.
2. **접근 또는 대기** — 후보가 없지만 쿨타임이 끝난 공격이 있으면 접지 상태에서 플레이어 쪽으로 걷는다. 모든 공격이 쿨타임이면 `Approach`에서 정지한다. 걸어가는 동안에도 발동 조건을 다시 평가하므로 JumpAttack이 준비되는 즉시 공격에 진입할 수 있다.
3. **실행** — `Attack` 진입 시 Handler가 선택한 전략을 시작하고 Animator의 `AttackType`을 설정한다. 애니메이션 이벤트는 `AgentAnimationEventProxy` → Controller → 활성 `DemonSlimeAttackState` → Handler → 공격 SO로 전달된다. 공중 이동과 착지 검사는 Controller의 `FixedUpdate`에서 같은 State와 Handler를 거친다.
4. **회복** — 전략이 완료되면 `Recovery`에 진입해 회복 모션과 타이머를 시작한다. 공격별 쿨타임도 이 시점에 `ReadyAt = 현재 시각 + Cooldown`으로 기록한다. 실행 SO 복제본은 보스별로 생성하고 보스가 파괴될 때 정리한다.

| 공격 | Animator 타입 | 발동 거리 | 쿨타임 | 회복 | 타격 시점·피해 |
| --- | --- | --- | --- | --- | --- |
| Cleave | 1 | 6 | 1.5초 | 0.6초 | `CleaveHit` 이벤트에서 피해 2 |
| JumpAttack | 2 | 12 | 3.5초 | 0.5초 | 실제 착지 접촉에서 피해 3 |

### JumpAttack 착지 목표

`JumpLaunch` 이벤트에서 플레이어 X를 한 번 읽어 구역 안의 착지 목표로 고정한다. 출발 높이로 되돌아오는 예상 체공 시간과 목표 거리를 이용해 수평 속도를 계산한다. 고정 이동 한도와 고정 수평 속도 설정은 제거됐고, `MaxDistance` 12는 발동 조건에 쓰인다.

도약 후 플레이어가 이동하면 원래 목표를 향해 점프한다. 점프 SO에 설정된 `Ground | Wall`로 착지 접촉과 진행 방향 벽을 검사한다. 벽을 만나면 수평 이동을 멈추고 실제 착지한 곳을 기준으로 사각형 타격을 적용한다. 착지 제한 시간 1.2초가 먼저 끝나면 피해 없이 종료한다.

## 소스와 검증 근거

- Controller·State·공격 전략의 현재 구현과 공격 설정. [데몬 슬라임 코드](../../../Assets/Scripts/FSM/Boss/DemonSlime) · [공격 SO](../../../Assets/Prefabs/Agent/Boss/DemonSlime/ScriptableObjects/Attacks)
- 공격 선택, 쿨타임 대기, 경직·사망, 도약 후 회피와 실제 착지 검증 결과. [FSM 리팩토링 로그 4.21~4.22](../Refactoring_Log/FSM_Refactoring_Source_Log.md#421-데몬-슬라임-controller-책임-분리)
- Controller가 이동과 경직 요청을 처리하던 구조. [리팩토링 전 구조](Demon_Slime_Pre_Refactoring_Architecture.md)
