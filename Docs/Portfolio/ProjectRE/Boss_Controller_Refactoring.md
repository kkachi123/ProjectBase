# 보스 Controller 책임 분리·투사체 풀

데몬 슬라임 Controller가 전투 구역 판정, 접근 이동, 공격 시도 조건, 피격 연출까지 맡던 구조를 구역·이동·공격 선택·연출 컴포넌트로 나눴다. 이후 보스 실행을 공용 `BossController`와 전투 구성(Setup)으로 분리하고, 착지 후 연사하는 어깨 탄환에 씬 단위 ObjectPool을 도입했다.

Notion 절: 새 절 후보 · 현재 구조: [Agent FSM 실행과 행동 구조](../../FSM/Architecture/Agent_FSM_Architecture.md) · [공격 전략과 SO](../../FSM/Architecture/Attack_Strategy_Architecture.md) · [투사체 ObjectPool](../../FSM/Architecture/Projectile_Pooling_Architecture.md)

## 작업 구간과 작성 방식

| 단계 | 기간 | 기준 커밋 | 작성 방식 |
| --- | --- | --- | --- |
| 데몬 슬라임 1차 전투 FSM | 2026-11-30 | — | 미지정 |
| Controller 책임 분리 | 2026-12-02 | 변경 전 `100d8653` | 미지정 |
| 보스 실행과 전투 구성 분리 | 2026-12-04 | 변경 전 `8dd1539d` | 미지정 |
| 보스 공격 장착 공용화 | 2026-12-06 | `f342da1d` | 미지정 |
| 어깨 탄환·씬 단위 풀링 | 2026-12-07 ~ 2026-12-08 | `8b09739d8` ~ `034e6598d` | 미지정 |
| 탄환 책임 분리 | 2026-12-09 ~ 2026-12-10 | 변경 전 `76f5b3826` | 미지정 |

## 1. Controller 집중 → 역할별 컴포넌트

### 이전 구조 (`100d8653`)

`DemonSlimeController`가 구역과 Player 상태를 조회하고, 접근 이동과 공격 시도 조건을 판단했다. 피해를 받으면 Sprite 색을 바꾸고, `Recovery` 중이면 경직을 요청했다. State는 `DemonSlimeStateData.Boss`를 거쳐 Controller의 기능을 불렀다.

**Controller가 직접 다룬 것**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentController <|-- DemonSlimeController
    DemonSlimeController --> PlayerController : 생존과 위치 조회
    DemonSlimeController *-- DemonSlimeAttackHandler : 소유
    DemonSlimeController *-- GroundedMovementHandler2D : 소유
    DemonSlimeController ..> DemonSlimeStateFactory : Start에서 조립
```

**State와 Controller의 순환 참조**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    DemonSlimeApproachState --> DemonSlimeStateData
    DemonSlimeRecoveryState --> DemonSlimeStateData
    DemonSlimeStateData --> DemonSlimeController : Boss 참조
    DemonSlimeController ..> DemonSlimeRecoveryState : 경직 요청
```

**State 종류:** `AgentController`가 현재 State를 실행한다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentController --> AgentStateBase : 현재 State 실행
    AgentStateBase <|-- DemonSlimeIdleState
    AgentStateBase <|-- DemonSlimeApproachState
    AgentStateBase <|-- AttackState
    AgentStateBase <|-- DemonSlimeRecoveryState
    AgentStateBase <|-- HitState
    AgentStateBase <|-- DeathState
```

- **이동이 Controller에 있었다.** `Approach`가 매 프레임 Controller의 `ApproachPlayer()`를 불러 이동하고, 반환값으로 이동 모션을 정했다.
- **공격 예약이 새 후보를 막았다.** Cleave가 추적 거리 안이면 예약하고, 예약이 유효한 동안 Cleave 발동 거리만 검사해 접근 중 JumpAttack이 준비돼도 평가하지 않았다.
- **연출과 경직 요청이 섞였다.** Controller가 체력 변화로 색을 바꾸고 `Update()`에서 복원했으며, `Recovery` 중 비치명 피해에 `RequestStagger()`를 호출했다.
- **점프 목표가 공격 시작 시점에 고정됐다.** 출발점에서 최대 4.5 떨어진 지점으로 제한하고 고정 수평 속도 5.5로 이동했다.

### 개선 구조

**Controller:** `DemonSlimeEncounter`·`DemonSlimeDamageFeedback`·`DemonSlimeAttackHandler`는 각각 독립된 `MonoBehaviour`다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentController <|-- DemonSlimeController
    DemonSlimeController --> DemonSlimeEncounter : 같은 보스 루트에서 조회
    DemonSlimeController --> DemonSlimeDamageFeedback : 연출 초기화와 활성화
    DemonSlimeController --> DemonSlimeAttackHandler : 초기화
    DemonSlimeController ..> DemonSlimeStateFactory : Start에서 조립
```

**State:** Controller 대신 필요한 부품만 받는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    DemonSlimeStateFactory ..> DemonSlimeStateData : 의존성 주입
    DemonSlimeStateData --> DemonSlimeEncounter
    DemonSlimeStateData --> DemonSlimeAttackHandler
    DemonSlimeStateData --> GroundedMovementHandler2D
```

| 책임 | 담당 |
| --- | --- |
| 전투 구역·Player 생존과 구역 진입 | `DemonSlimeEncounter` |
| 접근 이동 | `DemonSlimeApproachState` |
| 접지·거리·쿨타임에 따른 후보 추첨 | `DemonSlimeAttackHandler`. 예약을 없애고 매 프레임 다시 평가해 JumpAttack이 준비되는 즉시 공격한다. |
| 비치명 피해 색상 연출 | `DemonSlimeDamageFeedback` |
| 경직 판정 | `Recovery`의 체력 감소 전이 |
| 점프 목표 | `JumpLaunch` 순간 Player X를 고정하고, 예상 체공 시간으로 수평 속도를 계산 |

이후 이름이 바뀌었다: `DemonSlimeController` → `BossController`, `DemonSlimeEncounter` → `BossEncounter`, `DemonSlimeAttackHandler` → `BossAttackHandler`, `DemonSlimeAttackState` → `BossAttackState`, `DemonSlimeDamageFeedback` → `AgentDamageFlash`.

## 2. 보스 실행 공용화

데몬 슬라임 전용 Controller를 공용 `BossController`로 바꾸고, Prefab의 `BossCombatSetup`(데몬 슬라임은 `DemonSlimeCombatSetup`)이 이동·접지·Animator·공격 전략과 Factory를 연결한다. 공격·회복 State도 공용화했다. 지상 보스 공격(Cleave·JumpAttack)은 `BossAttackHandler`에 장착하는 SO가 되어 다른 지상 보스도 재사용할 수 있다. 공용 Controller 구조는 [FSM 전이·조립 리팩토링](FSM_Transition_Refactoring.md#2-controller별-실행--공용-controller와-setup)에 있다.

## 3. 어깨 탄환과 씬 단위 ObjectPool

검기와 Flying Eye 탄환은 발사 때 `Instantiate()`, 소멸 모션 뒤 `Destroy()`한다. 어깨 Fireball은 한 번 착지한 뒤 여러 발을 준비해 순차 발사하므로, 소멸한 인스턴스를 다음 발사에서 다시 쓰도록 `(Scene, Prefab)` 단위 풀을 도입했다.

| 항목 | 분리 전 | 현재 |
| --- | --- | --- |
| 투사체 | `AgentProjectile2D`가 발사 전 표시와 풀 반환까지 처리 | `AgentProjectile2D`는 발사 후 이동·충돌·피해·소멸만, 풀 반환과 준비탄 초기화는 파생 `PooledProjectile2D` |
| 발사기 | `PooledBulletEmitter2D`가 일정·반원 배치·벽 제한·탄환 Animator 초기화를 함께 처리 | 발사기는 일정과 조준만, 배치 좌표는 `BulletFormation2D`, 준비탄 초기화는 `PooledProjectile2D.PrepareHeld()` |
| 보스 사망 | 연사 도중 사망해도 남은 탄이 발사됨 | 보스나 Player가 죽으면 미발사 준비탄을 풀로 돌려보냄 |
| 공격 연결 | 점프 공격 안에서 탄환 발사 | 주 공격 SO의 후속 슬롯(`BossFollowUpAttackSO`)에 탄환 전략을 장착 |

## 효과

- **보스 행동을 수정할 위치가 역할별로 분리됐다.** 구역 크기는 Encounter, 이동은 Approach, 공격 후보는 Handler, 연출은 피해 연출 컴포넌트에서 고친다.
- **보스를 고정 맵에 배치할 수 있다.** 일반 몬스터와 같은 Player 연결 규칙을 써서 보스방에 별도 연결 코드가 필요 없었다.
- **탄환 인스턴스를 재사용한다.** 한 차례 발사한 5발을 회수한 뒤 다음 JumpAttack에서 같은 5개를 다시 빌렸다. 다음 행동 판단 중에도 연사가 이어진다.
- **보스 사망 뒤 공격이 남지 않는다.** 탄환 배치 수식은 `BulletFormation2D` 한 곳에서 고친다.

## 검증

- 책임 분리 후 수평 거리 8의 즉시 Jump, 거리 5.97의 Cleave 피해 2, 접근 중 JumpAttack 전환, 구역 이탈 시 정지, 회복 중 경직과 치명타 시 사망 우선을 확인했다.
- 공용화 후 전투 구역 38 × 18, 쿨타임 중 정지와 재개, Cleave 피해 2·Jump 착지 피해 3이 각각 한 번 적용되는 것을 확인했다.
- 탄환 책임 분리 후 체력 100%에서 2발, 40%에서 5발을 준비했고, 준비 중 보스나 Player가 죽으면 준비탄이 발사되지 않고 풀로 돌아갔다.

## 근거

- [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.16·4.20~4.22절(1차 전투와 책임 분리), 4.32·4.38절(공용화), 4.48~4.50절(어깨 탄환)
- [데몬 슬라임 보스전 확장 결과](../../FSM/Work/Result/Demon_Slime_Combat_Expansion_Result.md) · [FSM 코드 규칙 정리 결과](../../FSM/Work/Result/FSM_Code_Rule_Cleanup_Result.md)
- 분리 전 소스: `git show 100d8653:Assets/Scripts/FSM/Boss/DemonSlime/Controller/DemonSlimeController.cs`
