# 데몬 슬라임 1차 리팩토링 전 구조

Controller 책임 분리 직전 커밋 `ef6ecfa4`의 구조다. `DemonSlimeController`가 구역과 플레이어 상태를 조회하고, 접근 이동과 공격 시도 조건을 판단했다. 피해가 들어오면 스프라이트 색을 바꾸고 현재 상태가 `Recovery`일 때 경직을 요청했다. 개별 공격의 실행은 공격별 SO가 맡았다.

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

    DemonSlimeController --> PlayerController : 생존과 위치 조회
    DemonSlimeController *-- DemonSlimeAttackHandler
    DemonSlimeController *-- GroundedMovementHandler2D
    DemonSlimeController ..> DemonSlimeStateFactory : Start에서 조립
    DemonSlimeStateFactory ..> DemonSlimeStateData : 전이 조건에서 참조
    DemonSlimeStateFactory ..> AgentStateBase : State와 전이 구성

    DemonSlimeApproachState --> DemonSlimeStateData
    DemonSlimeRecoveryState --> DemonSlimeStateData
    DemonSlimeStateData --> DemonSlimeController : Boss 참조
    DemonSlimeController ..> DemonSlimeRecoveryState : 경직 요청
```

- Controller는 시작할 때 초기 위치를 기준으로 전투 구역을 만들고, 활성화 시 `ScenePlayerManager`에서 플레이어를 얻었다. 플레이어의 생존·활성 여부와 구역 진입을 Controller에서 판정했다.
- Factory의 전이 조건은 `DemonSlimeStateData.Boss`를 통해 Controller의 대상 조회와 `TryPrepareAttack()`을 사용했다. `Approach`는 매 프레임 같은 참조를 통해 `ApproachPlayer()`를 호출하고, 반환값으로 이동 애니메이션을 설정했다.
- `ApproachPlayer()`는 접지하고 쿨타임이 끝난 공격이 하나라도 있으면 `DemonSlimeAttackContext.ClampX()`로 접근 목표를 제한한 뒤 수평 이동을 적용했다. 모든 공격이 쿨타임이면 정지했다. `Approach`를 나갈 때 이동과 Cleave 예약을 정리했다.
- Controller는 체력 변화 구독으로 피해 색상을 설정하고 `Update()`에서 원래 색으로 복원했다. `Recovery` 중 비치명 피해에는 `RequestStagger()`를 호출했고, Factory가 등록한 전이가 `StaggerRequested`를 읽어 `Hit`으로 넘어갔다.

### 상태 전이

`Death` 외의 모든 상태에서 사망 조건을 먼저 평가했다.

| 현재 상태 | 전이 조건과 목적지 |
| --- | --- |
| `Idle` | 살아 있는 플레이어가 전투 구역에 들어오면 `Approach` |
| `Approach` | 플레이어가 구역을 벗어나거나 유효하지 않으면 `Idle` → Controller의 공격 준비가 성공하면 `Attack` |
| `Attack` | 플레이어가 유효하지 않으면 `Idle` → 공격이 완료되면 `Recovery` |
| `Recovery` | `StaggerRequested`가 설정되면 `Hit` → 플레이어가 유효하지 않으면 `Idle` → 회복 시간이 끝나면 구역 내 대상이 있을 때 `Approach`, 그 외에는 `Idle` |
| `Hit` | 경직 애니메이션 종료 이벤트가 오면 `Approach` |
| `Death` | 사망 애니메이션 종료 이벤트가 오면 오브젝트 제거 |

## 공격 선택과 실행

```mermaid
classDiagram
    AttackState <|-- DemonSlimeAttackState
    DemonSlimeController --> DemonSlimeAttackHandler : 공격 준비 호출
    DemonSlimeController *-- DemonSlimeAttackContext : 구역과 이동 참조
    DemonSlimeAttackState --> DemonSlimeAttackHandler : 시작과 이벤트 전달
    DemonSlimeAttackHandler *-- "0..*" DemonSlimeAttackSO : 보스별 실행 복제본
    DemonSlimeAttackHandler ..> DemonSlimeCleaveSO : 추적 조건 조회
    DemonSlimeAttackSO <|-- DemonSlimeCleaveSO
    DemonSlimeAttackSO <|-- DemonSlimeJumpAttackSO
    DemonSlimeAttackSO --> DemonSlimeAttackContext : 구역 경계 조회
    DemonSlimeAttackContext --> GroundedMotor2D : 이동과 점프
    DemonSlimeAttackContext --> AgentMeleeHitHandler2D : 사각형 타격
    DemonSlimeAttackContext --> DemonSlimeAnimator : 모션 표현
```

1. **선택** — Controller가 접지와 쿨타임을 확인한 뒤 Handler에 플레이어 X를 전달했다. Handler는 각 공격의 발동 거리를 확인하고, 즉시 발동할 후보가 여러 개면 균등하게 추첨했다.
2. **접근과 Cleave 예약** — 즉시 발동할 후보가 없고 Cleave가 추적 거리 안에 있으면 Handler가 Cleave를 예약했다. 예약이 유효한 동안에는 Cleave 발동 거리만 검사했기 때문에, 접근 중 JumpAttack이 준비돼도 예약이 풀리거나 종료될 때까지 새 후보를 평가하지 않았다.
3. **실행** — Handler가 공격 선택 순간의 플레이어 X와 방향을 저장하고, `Attack` 진입 시 실행 SO에 넘겼다. Controller는 `CleaveHit`과 `JumpLaunch`를 공격 이벤트로 분기해 활성 State에 전달했다.
4. **회복** — 공격이 완료되면 `Recovery`를 시작했다. Handler는 회복 진입 시각에 해당 공격의 쿨타임을 더해 다음 사용 가능 시각을 기록했다.

| 공격 | Animator 타입 | 발동 거리 | 쿨타임 | 회복 | 타격 시점·피해 |
| --- | --- | --- | --- | --- | --- |
| Cleave | 1 | 6 | 1.5초 | 0.6초 | `CleaveHit` 이벤트에서 피해 2 |
| JumpAttack | 2 | 12 | 3.5초 | 0.5초 | 실제 착지 접촉에서 피해 3 |

기준 커밋에서 Cleave의 발동 거리와 추적 거리는 모두 `6`이어서 두 거리 사이에 예약할 구간이 없었다. 리팩토링 직전에 추적 거리만 `10`으로 조정했을 때는 `6 < 수평 거리 ≤ 10`에서 최대 2초 동안 예약할 수 있었다.

### JumpAttack 착지 목표

`Attack` 진입 시 전달받은 플레이어 X를 보스 출발점에서 최대 4.5만큼 떨어진 지점으로 제한하고, 다시 전투 구역 안으로 보정했다. `JumpLaunch` 이벤트에서 점프를 시작한 뒤 수평 속도 최대 5.5로 그 목표를 향했다. 예를 들어 거리 8에서 공격을 시작하면 목표는 출발점에서 4.5 앞이었다.

벽에 닿으면 수평 이동을 멈췄다. 실제로 바닥에 닿은 위치에서 사각형 타격을 한 번 실행했고, 착지 제한 시간 1.2초를 넘기면 피해 없이 종료했다.

## 소스와 검증 근거

- 기준 소스는 `git show ef6ecfa4:Assets/Scripts/FSM/Boss/DemonSlime/Controller/DemonSlimeController.cs`로 조회할 수 있다.
- 공격 선택과 쿨타임 대기를 도입했을 당시의 검증 결과. [FSM 리팩토링 로그 4.20](../Refactoring_Log/FSM_Refactoring_Source_Log.md#420-데몬-슬라임-공격-선택과-쿨타임-대기)
- 책임 분리와 도약 시점 목표 고정을 반영한 현재 구현. [리팩토링 후 구조](Demon_Slime_Refactoring_Architecture.md)
