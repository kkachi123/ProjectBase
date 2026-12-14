# 공격 전략과 SO 실행 구조

AttackHandler는 장착 공격을 고르고 State와 연결한다. 공격 SO는 그 전략의 모션·타격·이동·발사를 실행한다. 장착 원본은 설정만 갖고, 실행 상태는 개체별 복제본에 둔다.

이전 구조와 개선 과정은 [공격 SO·Player 콤보 리팩토링](../../Portfolio/ProjectRE/Attack_SO_Refactoring.md)에 있다.

## 규칙

- **원본 SO에는 실행 상태를 남기지 않는다.** 참조·타이머·구독은 `AgentAttackHandler`가 만든 복제본에만 둔다.
- **새 공격은 새 SO 클래스로 추가한다.** Handler·State에 공격 종류별 분기를 늘리지 않는다.
- **공격 선택 정책은 Player와 적이 따로 갖는다.** SO 수명과 타격 배열만 공유한다.
- **타격 수치는 공통 배열에서 편집한다.** Player 시작 비용은 `PlayerAttackSO.UsedStamina`에 따로 둔다.

## 구조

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
            MonsterAttackHandler: { row: 5, column: 2 }
            GroundedMonsterAttackHandler: { row: 6, column: 2 }
            FlyingMonsterAttackHandler: { row: 6, column: 3 }
---
classDiagram
    direction TB
    MonoBehaviour <|-- AgentAttackHandler
    AgentAttackHandler <|-- PlayerAttackHandler
    AgentAttackHandler <|-- EnemyAttackHandler
    EnemyAttackHandler <|-- BossAttackHandler
    EnemyAttackHandler <|-- MonsterAttackHandler
    MonsterAttackHandler <|-- GroundedMonsterAttackHandler
    MonsterAttackHandler <|-- FlyingMonsterAttackHandler
    AgentAttackHandler --> AgentAttackSO : 복제·해제
    PlayerAttackHandler --> PlayerAttackSO : 역할 선택과 실행
    AgentAttackSO <|-- PlayerAttackSO
    AgentAttackSO <|-- EnemyAttackSO
    AgentAttackSO *-- AttackData : 공통 타격 배열
    EnemyAttackHandler --> EnemyAttackSO : 현재 전략 실행
```

| 클래스 | 역할 |
| --- | --- |
| `AgentAttackHandler` | 장착 항목별 실행 복제본을 초기화 때 한 번 만들고 추적한다. 재활성화 때 재사용하고, 개체 제거 때 Controller가 State를 종료한 뒤 해제한다. |
| `PlayerAttackHandler` | 접지 상태로 지상 콤보와 공중 공격 중 하나를 고르고 스태미나를 검사한다. |
| `EnemyAttackHandler<TAttack>` | `RegisterAttackSlot`으로 실행 복제본을 장착한다. 현재 공격과 예약을 따로 보관하고 `EnemyAttackSO`에 갱신·Animation Event·종료를 전달한다. |
| `MonsterAttackHandler<TAttack>` | `RegisterSelectableAttack`으로 장착한 공격을 후보에 넣고, 거리·재사용 시각을 충족한 후보 중 하나를 예약한다. 지상·비행 Handler가 기존 종료 조건에 따라 후보의 쿨타임을 시작한다. |
| `AgentAttackSO` · `AttackHitData` | 타격 배열에 항목마다 피해량·오프셋·크기를 둔다. 지상 콤보는 Animation Event 단계의 항목을, 단일 공격은 첫 항목을 읽는다. |

## 복제본 초기화

각 Handler는 개체의 실행 참조를 context 하나로 묶어 모든 복제본에 넘기고, 전략은 필요한 참조만 꺼내 보관한다.

| 대상 | context | 추가 인자 |
| --- | --- | --- |
| Player | `PlayerAttackContext` | — |
| 지상 몬스터 | `GroundedMonsterAttackContext` | 장착 항목별 Animator 공격 타입 |
| 비행 몬스터 | `FlyingMonsterAttackContext` | 장착 항목별 Animator 공격 타입 |
| 보스 | `BossAttackContext` | — |

## 공격 선택

```mermaid
flowchart LR
    subgraph P["Player"]
        PIn["AttackTransition<br>(InputRequestTransition)"] --> PStart["IAttackStarter<br>시작 허용까지 요청 유지"]
        PStart --> PH["PlayerAttackHandler<br>역할 선택·스태미나 검사"]
        PH --> PState["PlayerAttackState 진입<br>비용 1회 소비"]
    end
    subgraph E["일반 몬스터"]
        ERule["전이 조건<br>대상 거리·쿨타임"] --> EH["MonsterAttackHandler<br>후보 예약"]
        EH --> EState["Attack State 진입<br>예약 공격 실행"]
    end
    subgraph B["보스"]
        BRule["전이 조건<br>접지·구역·Animator"] --> BRun["BossAttackSequenceRunner<br>패턴과 단계 선택"]
        BRun --> BHandler["BossAttackHandler<br>장착 슬롯 예약"]
        BHandler --> BState["Attack State 진입<br>예약 단계 실행"]
    end
```

Player는 입력·스태미나로, 적은 대상 거리·쿨타임으로 고른다. 한 Handler에서 처리하면 두 기준의 분기가 생기므로 선택·실행 정책을 따로 두었다. 그래서 Player의 역할·비용과 AI 후보 규칙을 서로 영향 없이 고칠 수 있다.

| 대상 | 선택과 실행 | 비용·간격 기준 |
| --- | --- | --- |
| Player | 접지 상태에 따라 지상 3단 콤보 또는 공중 공격을 선택하고 Stamina를 확인한다. State는 Animation Event의 타격 단계를 전략에 보낸다. | 공격 State 진입 시 Stamina 한 번 차감 |
| Goblin·Skeleton | 수평 거리로 후보를 고른다. 배후 공격은 배후 도착 후 일반 근접 타격을 재사용한다. | 정상 공격 모션 종료 시 사용한 공격의 간격 적용 |
| Flying Eye | XY 거리로 후보를 고른다. Attack1은 몸통 돌진, Attack2는 돌진 중 사각형 타격, Attack3은 투사체다. | Attack1·2는 후퇴 State 종료, Attack3은 모션 종료 시 간격 적용. 후퇴 예정 공격 완료 시 대상이 없으면 상실 대기 전환에서 적용 |
| 데몬 슬라임 | 진입 시 첫 공격의 수평 거리로 패턴 후보를 고른다. 다음 단계는 선택된 순서대로 실행한다. | 마지막 단계 완료 또는 패턴 종료 시 패턴별 쿨타임과 공통 재개 간격 적용 |

일반 몬스터는 개체 안의 장착 공격이 재사용 시각을 공유한다. 보스는 개체별 Runner가 패턴마다 독립된 재사용 시각을 보관한다.

[AttackTransition](../../../Assets/Scripts/FSM/Agent/StateControl/TransitionRules/Attack/AttackTransition.cs) · [PlayerAttackHandler](../../../Assets/Scripts/FSM/Player/Attack/PlayerAttackHandler.cs) · [EnemyAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/EnemyAttackHandler.cs) · [MonsterAttackHandler](../../../Assets/Scripts/FSM/Monster/Attack/MonsterAttackHandler.cs)

## 보스 공격

| 항목 | 내용 |
| --- | --- |
| 장착 | 보스 루트의 `BossAttackHandler`에 `BossAttackSO`와 Animator 타입을 설정한다. 각 `BossAttackSequenceSO`의 단계는 원본 SO로 장착 슬롯을 참조하고, 반복 단계는 그 슬롯의 실행 복제본을 사용한다. |
| 초기화 | `BossCombatSetup`이 이동·타격·체력 참조를 넘긴다. Handler는 복제 전에 중복 SO와 이동 구성 호환성을 검사하고, 모든 단계가 유효한 슬롯에 연결된 패턴을 등록한다. Editor Play에서는 `WarnInvalidSetup`이 제외된 패턴의 이름과 사유를 초기화당 한 경고로 출력한다. |
| 취소 판단 | `BossAttackHandler.UpdateSequence`가 보스 체력과 교전 구역을 읽고 사망·대상 상실 시 취소, 구역 이탈 시 후속 단계 중단을 처리한다. `BossController`가 이 메서드를 FSM 전이 평가 전에 호출한다. |
| 단계 결과 | `BossAttackSO`가 실행 중·정상 완료·착지 시간 초과를 구분한다. Runner는 마지막 모션 종료, 착지 시간 초과 또는 구역 이탈로 패턴이 끝나는 시점에 두 간격을 시작한다. 대상 상실·교체와 사망·비활성화는 진행만 취소한다. |
| 지상 전략 공유 | Cleave·JumpAttack은 방향 정렬·정지·타격 표시를 공유한다. JumpAttack은 보스가 준 콜백으로 공중 모션을 바꾸고, 바닥 접촉과 벽 감지는 `BodyTerrainProbe2D`에 맡긴다. Flying Eye 돌진·후퇴의 벽 거리 검사도 같은 Probe를 쓴다. |
| 후속 공격 | 각 `BossAttackSO`에 `BossFollowUpAttackSO`를 장착할 수 있다. 주 전략이 타격 판정 직후 `ExecuteFollowUp()`을 부른다. 데몬 슬라임은 내려찍기 직후 검기를, 실제 착지 타격 직후 어깨 탄환 준비를 시작한다. 탄환 전략은 체력 구간을 고르고 `PooledBulletEmitter2D`에 발사를 요청한다. [투사체 ObjectPool](Projectile_Pooling_Architecture.md) |
| Animation Event | 네 공격은 `OnFrame`으로 타격·검기 발사·도약을 실행하고 `End`에서 현재 전략을 완료한다. Cleave·Howling·SwordWave는 `GroundedBossBoxAttackSO.TryApplyHitOnce`로 실행당 한 번만 타격하고, Howling은 넉백 배율과 수평 밀기를 인자로 넘긴다. Howling은 Attack State를 나갈 때 전조를 정리하고, Jump의 완료 이벤트는 착지 클립에 둔다. |

[BossAttackHandler](../../../Assets/Scripts/FSM/Boss/Attack/BossAttackHandler.cs) · [BossAttackSequenceSO](../../../Assets/Scripts/FSM/Boss/Attack/BossAttackSequenceSO.cs) · [BossAttackSequenceRunner](../../../Assets/Scripts/FSM/Boss/Attack/BossAttackSequenceRunner.cs)

## 확장

| 추가할 것 | 할 일 |
| --- | --- |
| Player 공격 | `PlayerAttackSO` 파생을 만들고 `PlayerAttackHandler`에 장착한다. [Player 공격 확장](../ProjectSkill/Player_Attack_Extension_Guide.md) |
| 일반 몬스터 공격 | 이동 방식에 맞는 `EnemyAttackSO` 파생(지상·비행)을 만들어 장착한다. 기존 State·Handler는 고치지 않는다. |
| 보스 공격·후속 공격 | `BossAttackSO` 또는 `BossFollowUpAttackSO` 파생을 만들어 슬롯에 장착한다. |
| 보스 공격 패턴 | `BossAttackSequenceSO`에 장착된 공격 원본의 순서와 재사용 간격을 설정하고 보스의 패턴 목록에 추가한다. |
| 사각형 타격 편집 | 공통 타격 배열과 `IAttackBoxSource`를 쓰면 [Combat Editor](Combat_Editor_Architecture.md)에 나온다. |

[AgentAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/AgentAttackHandler.cs) · [AgentAttackSO](../../../Assets/Scripts/FSM/Agent/Combat/AgentAttackSO.cs)
