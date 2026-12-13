# 공격 전략과 SO 실행 구조

AttackHandler는 장착 공격을 선택하고 State와 연결한다. 공격 SO는 해당 전략의 모션·타격·이동·발사를 실행한다. 장착 원본은 설정을 보유하고, 실행 상태는 개체별 복제본에 저장한다.

## 리팩토링 의도

기준 커밋 `9cfebe21`에서는 Player·지상 몬스터·비행 몬스터·데몬 슬라임의 Handler 네 곳에서 각각 SO를 복제하고 해제했다. 지상·비행 몬스터는 후보 선정과 예약도 따로 구현했다. 동일한 수명 관리와 예약을 모으고, 공격 거리와 간격 시작 시점처럼 달라지는 정책은 각 Handler와 State에 두기로 했다.

### 리팩토링 전

```mermaid
classDiagram
    direction TB
    MonoBehaviour <|-- PlayerAttackHandler
    MonoBehaviour <|-- GroundedMonsterAttackHandler
    MonoBehaviour <|-- FlyingMonsterAttackHandler
    MonoBehaviour <|-- DemonSlimeAttackHandler
    PlayerAttackHandler --> PlayerAttackSO : 복제와 해제
    GroundedMonsterAttackHandler --> GroundedMonsterAttackSO : 복제와 해제
    FlyingMonsterAttackHandler --> FlyingMonsterAttackSO : 복제와 해제
    DemonSlimeAttackHandler --> DemonSlimeAttackSO : 복제와 해제
```

## 구현 내용

```mermaid
---
config:
    layout: grid
    class:
        hideEmptyMembersBox: true
    grid:
        columnGap: 76
        rowGap: 56
        placements:
            MonoBehaviour: { row: 1, column: 2 }
            AgentAttackHandler: { row: 2, column: 2 }
            AgentAttackSO: { row: 2, column: 4 }
            AttackData: { row: 2, column: 5 }
            PlayerAttackHandler: { row: 3, column: 3 }
            PlayerAttackSO: { row: 3, column: 4 }
            EnemyAttackHandler: { row: 4, column: 2 }
            EnemyAttackSO: { row: 4, column: 5 }
            BossAttackHandler: { row: 5, column: 1 }
            GroundedMonsterAttackHandler: { row: 5, column: 2 }
            FlyingMonsterAttackHandler: { row: 5, column: 3 }
---
classDiagram
    direction TB
    MonoBehaviour <|-- AgentAttackHandler
    AgentAttackHandler <|-- PlayerAttackHandler
    AgentAttackHandler <|-- EnemyAttackHandler
    EnemyAttackHandler <|-- BossAttackHandler
    EnemyAttackHandler <|-- GroundedMonsterAttackHandler
    EnemyAttackHandler <|-- FlyingMonsterAttackHandler
    AgentAttackHandler --> AgentAttackSO : 복제·해제
    PlayerAttackHandler --> PlayerAttackSO : 역할 선택과 실행
    AgentAttackSO <|-- PlayerAttackSO
    AgentAttackSO <|-- EnemyAttackSO
    AgentAttackSO *-- AttackData : 공통 타격 배열
    EnemyAttackHandler --> EnemyAttackSO : 현재 전략 실행
```

- **SO 수명** — 초기화 때 `AgentAttackHandler`가 장착 항목별 실행 복제본을 한 번 만들고 추적한다. 재활성화 시 복제본을 재사용하고, 개체 제거 시 Controller가 State를 종료한 뒤 Handler가 복제본을 해제한다.
- **복제본 초기화** — 각 Handler는 개체의 실행 참조를 context 하나로 묶어 모든 복제본에 전달하고, 전략은 필요한 참조만 꺼내 보관한다. Player는 `PlayerAttackContext`, 지상 몬스터는 `GroundedMonsterAttackContext`, 비행 몬스터는 `FlyingMonsterAttackContext`, 보스는 `BossAttackContext`를 쓴다. 지상·비행 몬스터의 Animator 공격 타입은 장착 항목마다 달라 `Initialize`의 두 번째 인자로 받는다.
- **공격 선택과 실행** — `EnemyAttackHandler<TAttack>`가 사거리와 재사용 시각을 충족한 후보를 균등하게 선택한다. 예약과 현재 공격을 별도로 보관하고 `EnemyAttackSO` 계약으로 갱신·Animation Event·종료를 전달한다.
- **타격 수치와 시작 비용** — `AgentAttackSO`의 `AttackData`에 순서대로 `AttackHitData`를 보관한다. 한 항목에 피해량·오프셋·크기가 들어간다. 지상 콤보는 Animation Event 단계에 해당하는 항목을 읽고, 기존 단일 공격은 첫 항목을 읽는다. Player의 공격 시작 비용은 `PlayerAttackSO.UsedStamina`로 설정한다.
- **공격 간격** — 일반 몬스터는 개체 내 장착 공격의 재사용 시각을 공유한다. 보스는 슬롯별로 시각을 관리하며, `BossAttackHandler`가 완료된 공격을 종료할 때 쿨타임을 시작한다.
- **보스 공격 장착** — 보스 루트의 `BossAttackHandler`에 `BossAttackSO`와 Animator 타입을 설정한다. `BossCombatSetup`이 `BossAttackContext`로 실행 복제본에 이동·타격·체력 참조를 전달한다. 지상 Cleave·JumpAttack은 방향 정렬·정지·타격 표시를 공유하고, JumpAttack은 보스가 제공한 콜백으로 공중 모션을 전환하고, 바닥 접촉과 벽 감지는 `BodyTerrainProbe2D`에 맡긴다. Flying Eye 돌진·후퇴의 벽 거리 검사도 같은 Probe를 쓴다.
- **보스 후속 공격** — 각 `BossAttackSO`에 `BossFollowUpAttackSO`를 장착할 수 있다. 주 공격 전략은 타격 판정 직후 `BossAttackSO.ExecuteFollowUp()`으로 장착된 후속 전략을 실행한다. 데몬 슬라임은 내려찍기 직후 검기를 발사하고 실제 착지 타격 직후 어깨 탄환 준비를 시작한다. 탄환 전략은 체력 구간을 선택하고 `PooledBulletEmitter2D`에 발사를 요청한다. [투사체 ObjectPool](Projectile_Pooling_Architecture.md)
- **보스 공격 이벤트** — 네 공격은 `OnFrame`으로 타격·검기 발사·도약을 실행하고, `End`에서 현재 전략을 완료한다. Cleave·Howling·SwordWave는 `GroundedBossBoxAttackSO.TryApplyHitOnce`로 실행당 한 번만 타격하며, Howling은 넉백 배율과 수평 밀기를 인자로 넘긴다. Howling은 Attack State를 나갈 때 전조를 정리한다. Jump의 완료 이벤트는 착지 클립에 둔다.

| 항목 | 변경 전 (`d1ff759e`) | 현재 구현 |
| --- | --- | --- |
| 공격 실행 | `MonsterAttackHandler<TAttack>`와 `BossAttackHandler`가 후보 선택·예약을 각각 구현했다. 갱신과 Animation Event도 각 Handler가 전략에 전달했다. | `EnemyAttackHandler<TAttack>`에 선택·예약·실행 전달·종료를 모았다. 공격 시작에 필요한 방향, 공격 간격은 각 Handler가 처리한다. |
| 타격 데이터 | Player는 SO에서 단계별 배열을, 지상·비행 몬스터와 데몬 슬라임은 각 SO의 단일 값을 읽었다. `usedStamina`는 공통 타격 값에 포함됐다. | `AgentAttackSO`가 공통 타격 배열을 저장한다. 실행 전략은 필요한 항목 하나를 읽고, `PlayerAttackSO.UsedStamina`는 공격 진입 비용을 따로 보관한다. |

### Player와 몬스터를 분리한 이유

Player의 `AttackTransition`은 `InputRequestTransition`을 상속해 공격 요청을 받고, `IAttackStarter`가 시작을 허용할 때까지 요청을 유지한다. `PlayerAttackHandler`는 접지 상태로 공격 역할 하나를 고르고 스태미나를 검사한다. State 진입 시 비용을 한 번 소비하고, 지상 콤보는 Animation Event에 지정된 단계로 타격한다. [입력 전이](../../../Assets/Scripts/FSM/Agent/StateControl/TransitionRules/Attack/AttackTransition.cs) · [Player Handler](../../../Assets/Scripts/FSM/Player/Attack/PlayerAttackHandler.cs)

일반 몬스터와 보스는 전이 조건에서 대상의 거리와 쿨타임을 평가한다. `EnemyAttackHandler<TAttack>`는 조건을 충족한 후보 중 하나를 예약하고 State 진입 시 실행한다. 보스는 정상 완료 후 다음 행동을 고른다. 두 흐름을 한 Handler에서 처리하면 입력·스태미나와 대상·쿨타임으로 내부 분기가 필요하다. 각자의 선택·실행 정책을 두고 `AgentAttackHandler`의 SO 수명과 `AgentAttackSO`의 타격 배열을 공유하면, Player의 역할·비용과 AI 후보 규칙을 독립적으로 수정할 수 있다. [적 Handler](../../../Assets/Scripts/FSM/Agent/Combat/EnemyAttackHandler.cs) · [보스 공격 종료](../../../Assets/Scripts/FSM/Boss/Attack/BossAttackHandler.cs)

### 캐릭터별 공격 정책

| 대상 | 선택과 실행 | 비용·간격 기준 |
| --- | --- | --- |
| Player | 접지 상태에 따라 지상 3단 콤보 또는 공중 공격을 선택하고 Stamina를 확인한다. State는 Animation Event의 타격 단계를 전략에 보낸다. | 공격 State 진입 시 Stamina 한 번 차감 |
| Goblin·Skeleton | 수평 거리로 후보를 고른다. 배후 공격은 배후 도착 후 일반 근접 타격을 재사용한다. | 정상 공격 모션 종료 시 사용한 공격의 간격 적용 |
| Flying Eye | XY 거리로 후보를 고른다. Attack1은 몸통 돌진, Attack2는 돌진 중 사각형 타격, Attack3은 투사체다. | Attack1·2는 후퇴 State 종료, Attack3은 모션 종료 시 간격 적용. 후퇴 예정 공격 완료 시 대상이 없으면 상실 대기 전환에서 적용 |
| 데몬 슬라임 | Factory에서 접지·수평 거리를 전달하고 Handler가 공격별 쿨타임을 확인한다. Cleave는 Animation Cue, Jump는 실제 착지에서 타격한다. | 통합 클립의 완료 Cue 또는 점프 실행 완료 후 슬롯별 쿨타임 적용 |

## 개선 효과와 검증 근거

### 개선 효과

- **SO 수명 관리의 변경 지점이 네 곳에서 한 곳으로 줄었다.** `AgentAttackHandler`에서 복제본을 추적하고 해제하므로 새 Handler도 같은 생성·해제 규칙을 재사용한다. 실행 상태는 각 개체의 복제본에 보관한다.
- **후보 선택·예약 규칙의 수정 지점이 두 곳에서 한 곳으로 줄었다.** 지상·비행 몬스터와 보스는 공용 Handler로 사거리 경계, 추첨, 현재 전략 실행을 처리한다. 새 공격은 기존 State·Handler를 재사용하며, 타격·이동·이벤트 처리는 전략 SO에서 구현한다.
- **타격과 시작 비용을 독립적으로 편집할 수 있다.** 공통 배열에서 콤보의 지정 항목만 변경해도 Player의 시작 비용과 다른 타격 값을 유지한다. 실행 시에는 이미 선택된 SO 복제본의 배열에서 필요한 항목 하나를 직접 읽는다. [공통 타격 데이터](../../../Assets/Scripts/FSM/Agent/Combat/AgentAttackSO.cs) · [콤보 타격 조회](../../../Assets/Scripts/FSM/Player/Attack/AttackStrategy/PlayerGroundComboAttackSO.cs)
- **지상 보스가 기존 공격 SO를 장착해 재사용할 수 있다.** Cleave·JumpAttack의 이동·타격 규칙을 수정하는 위치가 전략 SO에 모이고, 각 보스에서 자기 Motor·Animator·타격 설정을 연결할 수 있다. [보스 전략 재사용 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#438-보스-공격-장착과-지상-전략-공용화)

### 검증 근거

- 동일 원본을 장착한 개체의 복제본이 서로 달랐다. 비활성화·재활성화 때 복제본을 재사용했고 개체를 제거하면 해당 복제본만 해제됐다. Player의 콤보 진입 비용과 각 몬스터의 공격 간격도 유지됐다. [SO 수명 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#429-공격-so-수명과-combat-editor-진입점)
- Goblin의 `Attack → Attack` 전이에서 이전 공격을 종료한 뒤 예약된 공격을 실행했다. 별도 지상 공격 SO를 임시 장착했을 때 기존 State와 Handler가 Animation Event의 타격을 전달했다. [공격 예약 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#430-지상비행-몬스터-공격-선택-공용화) · [새 공격 검증](../Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증)
- 공용 Handler 전환 후 지상의 재공격 예약, Flying Eye의 후퇴·상실 대기 간격, 보스의 회복 진입 쿨타임과 다른 공격의 선택을 확인했다. Combat Editor의 항목과 장착 SO도 대조했다. [일반 몬스터·보스 회귀 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#435-일반-몬스터보스-공격-handler-공용화)
- SO 11개·타격 항목 13개의 값과 GUID를 보존했다. Player 지상 콤보의 단계별 피해와 공중 타격을 확인했고 스태미나는 지상 0.3, 공중 1을 Attack State 진입 때 한 번 사용했다. 잔량이 부족하면 진입을 막았고 기존 적 공격의 피해도 유지됐다. [타격 배열·스태미나 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#436-공격-타격-배열과-player-비용-분리)

[AgentAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/AgentAttackHandler.cs) · [EnemyAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/EnemyAttackHandler.cs) · [Player 공격 확장 가이드](../ProjectSkill/Player_Attack_Extension_Guide.md) · [Combat Editor](Combat_Editor_Architecture.md) · [투사체 ObjectPool](Projectile_Pooling_Architecture.md)
