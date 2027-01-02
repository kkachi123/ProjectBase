# 공격 전략과 SO 실행 구조

AttackHandler는 장착 공격을 고르고 State와 연결한다. 공격 SO는 그 전략의 모션·타격·이동·발사를 실행한다. 장착 원본은 설정만 갖고, 실행 상태는 개체별 복제본에 둔다.

이전 구조와 개선 과정은 [공격 SO·Player 콤보 리팩토링](../../Portfolio/ProjectRE/Attack_SO_Refactoring.md)에 있다.

## 규칙

- **원본 SO에는 실행 상태를 남기지 않는다.** 참조·타이머·구독은 `AgentAttackHandler`가 만든 복제본에만 둔다.
- **새 공격은 새 SO 클래스로 추가한다.** Handler·State에 공격 종류별 분기를 늘리지 않는다.
- **공격 선택 정책은 Player와 적이 따로 갖는다.** SO 수명과 타격 배열만 공유한다.
- **타격 수치는 공통 배열에서 편집한다.** Player 시작 비용은 `PlayerAttackSO.UsedStamina`에 따로 둔다.

## 핵심 구조

**Handler:** 복제와 해제는 부모가, 공격 선택은 자식이 맡는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentAttackHandler <|-- PlayerAttackHandler
    AgentAttackHandler <|-- EnemyAttackHandler
```

**공격 SO:** `AgentAttackHandler`가 복제·해제하는 대상이다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    AgentAttackHandler --> AgentAttackSO : 복제·해제
    AgentAttackSO *-- AttackData : 공통 타격 배열
```

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentAttackSO <|-- PlayerAttackSO
    AgentAttackSO <|-- EnemyAttackSO
```

**실행 순서**


```mermaid
flowchart LR
    Init["초기화<br>원본 SO 복제"] --> Select["선택·예약<br>Handler"]
    Select --> Begin["Attack State 진입<br>복제본 실행 시작"]
    Begin --> Run["갱신·OnFrame·End<br>전략 실행"]
    Run --> End["Attack State 종료<br>복제본 정리"]
    End -. "개체 제거" .-> Dispose["복제본 해제"]
```

| 클래스 | 역할 |
| --- | --- |
| `AgentAttackHandler` | 장착 항목별 실행 복제본을 초기화 때 한 번 만들고 추적한다. 재활성화 때 재사용하고, 개체 제거 때 Controller가 State를 종료한 뒤 해제한다. |
| `PlayerAttackHandler` · `EnemyAttackHandler<TAttack>` | Player는 입력·스태미나로 고른다. 적은 장착 슬롯과 실행을 공유하고 일반 몬스터와 보스가 각자 공격을 선택한다. |
| `AgentAttackSO` · `AttackHitData` | 타격 배열에 항목마다 피해량·오프셋·크기를 둔다. Player 지상 콤보와 지상 몬스터의 근접 공격은 Animation Event 번호에 맞는 항목을, 나머지는 첫 항목을 읽는다. 번호는 콤보가 1부터, 몬스터가 0부터 센다. |

각 Handler는 개체의 실행 참조를 context 하나로 묶어 모든 복제본에 넘기고, 전략은 필요한 참조만 꺼내 보관한다.

| 대상 | context | 추가 인자 |
| --- | --- | --- |
| Player | `PlayerAttackContext` | — |
| 지상 몬스터 | `GroundedMonsterAttackContext` | 장착 항목별 Animator 공격 타입 |
| 비행 몬스터 | `FlyingMonsterAttackContext` | 장착 항목별 Animator 공격 타입 |
| 보스 | `BossAttackContext` | — |

[AgentAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/AgentAttackHandler.cs) · [AgentAttackSO](../../../Assets/Scripts/FSM/Agent/Combat/AgentAttackSO.cs)

## Player 공격

```mermaid
flowchart LR
    In["AttackTransition<br>입력 요청"] --> Starter["IAttackStarter<br>시작 허용까지 요청 유지"]
    Starter --> PH["PlayerAttackHandler<br>역할 선택·스태미나 검사"]
    PH --> PState["PlayerAttackState 진입<br>비용 1회 차감"]
    PState --> PSO["PlayerAttackSO<br>타격 단계 실행"]
```

- 접지 상태에 따라 지상 3단 콤보 또는 공중 공격을 선택한다. 지상 콤보는 공격이 끝나도 유지 시간 안에는 다음 타부터 잇는다. 마지막 타는 능력(`ComboFinisher`)을 해금해야 나간다.
- State는 Animation Event의 타격 단계를 전략에 보낸다.

[AttackTransition](../../../Assets/Scripts/FSM/Agent/StateControl/TransitionRules/Attack/AttackTransition.cs) · [PlayerAttackHandler](../../../Assets/Scripts/FSM/Player/Attack/PlayerAttackHandler.cs)

## 일반 몬스터 공격

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    EnemyAttackHandler <|-- MonsterAttackHandler
    MonsterAttackHandler <|-- GroundedMonsterAttackHandler
    MonsterAttackHandler <|-- FlyingMonsterAttackHandler
```

```mermaid
flowchart LR
    Rule["전이 조건<br>대상 거리·재사용 시각"] --> MH["MonsterAttackHandler<br>후보 하나 예약"]
    MH --> MState["Attack State 진입<br>예약 공격 실행"]
    MState --> Cool["종료 조건 충족<br>공유 간격 시작"]
```

| 클래스 | 역할 |
| --- | --- |
| `EnemyAttackHandler<TAttack>` | `RegisterAttackSlot`으로 실행 복제본을 장착한다. 현재 공격과 예약을 따로 보관하고 `EnemyAttackSO`에 갱신·Animation Event·종료를 전달한다. 공격을 시작할 때 `IEnemyAttackEvents.AttackBegan`으로 시작한 SO를 알린다. 효과음은 SO의 `StartSound`를 `MonsterSoundEmitter`가 재생한다. |
| [MonsterAttackSO](../../../Assets/Scripts/FSM/Monster/Attack/MonsterAttackSO.cs) | 지상·비행 공격의 자동 선택에 필요한 `MaxAttackDistance`를 제공한다. |
| `MonsterAttackHandler<TAttack>` | `RegisterSelectableAttack`으로 장착한 공격을 후보에 넣고, 거리·재사용 시각을 충족한 후보 중 하나를 예약한다. 개체 안의 후보는 재사용 시각을 공유한다. |

| 대상 | 선택 | 간격 시작 |
| --- | --- | --- |
| Goblin·Skeleton | 수평 거리로 후보를 고른다. 배후 공격은 배후 도착 후 일반 근접 타격을 재사용한다. | 정상 공격 모션 종료 |
| 파란 마법사 | 수평 거리로 고른다. 시전을 시작할 때 정한 방향으로 투사체 한 발을 쏜다. | 정상 공격 모션 종료 |
| 흑기사 | 수평 거리로 고른다. 2연타는 한 클립에서 두 번 타격하고, 돌진 베기는 대상 앞·벽·낭떠러지·최대 거리에서 멈춰 벤다. | 정상 공격 모션 종료 |
| Flying Eye | XY 거리로 후보를 고른다. Attack1은 몸통 돌진, Attack2는 돌진 중 사각형 타격, Attack3은 투사체다. | Attack1·2는 후퇴 종료, Attack3은 모션 종료. 후퇴 예정 공격 완료 시 대상이 없으면 상실 대기 전환 |
| 유령 | XY 거리로 후보를 고른다. 관통 돌진은 맞은 대상을 뚫고 지나가고, 에너지 발사는 투사체다. | 모두 모션 종료. 후퇴하지 않는다 |

[EnemyAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/EnemyAttackHandler.cs) · [MonsterAttackHandler](../../../Assets/Scripts/FSM/Monster/Attack/MonsterAttackHandler.cs)

## 보스 공격

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    EnemyAttackHandler <|-- BossAttackHandler
    BossAttackHandler --> BossAttackSequenceRunner : 패턴 진행
    BossAttackHandler --> BossAttackSequenceSO : 패턴 목록
    BossAttackSequenceSO --> BossAttackSO : 단계 순서
    BossAttackSO --> BossFollowUpAttackSO : 후속 공격
    BossAttackSO <|-- GroundedBossBoxAttackSO
    BossAttackSO <|-- BossVolleySO
    BossAttackSO <|-- BossWarpAttackSO
    BossAttackSO <|-- BossPillarRowSO
    BossWarpAttackSO <|-- BossTeleportSO
    BossWarpAttackSO <|-- BossDiveAttackSO
```

**지상 보스의 공격**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    GroundedBossBoxAttackSO <|-- GroundedBossStrikeSO
    GroundedBossBoxAttackSO <|-- GroundedBossRushAttackSO
    GroundedBossBoxAttackSO <|-- GroundedBossProjectileAttackSO
    GroundedBossBoxAttackSO <|-- GroundedBossLeapAttackSO
    GroundedBossLeapAttackSO <|-- GroundedBossJumpAttackSO
    GroundedBossLeapAttackSO <|-- GroundedBossBounceAttackSO
```

```mermaid
flowchart LR
    Pick["패턴 선택<br>페이즈·수평 거리·직전 첫 공격"] --> Prep["단계 예약<br>장착 슬롯"]
    Prep --> Exec["Attack State<br>단계 실행"]
    Exec --> Result["단계 결과"]
    Result -- "남은 단계" --> Prep
    Result -- "마지막·착지 시간 초과" --> Finish["패턴 종료<br>공통 회복"]
```

| 클래스 | 역할 |
| --- | --- |
| `BossAttackHandler` | `BossAttackSO`를 Animator 타입과 함께 장착 슬롯으로 만든다. 패턴 단계를 슬롯에 연결하고, 전이 평가 전에 취소를 판단한다. |
| `BossAttackSequenceSO` | 장착 원본의 단계 순서와 시작 거리(`BossAttackRange`)와 허용 페이즈(`BossPhase`, 기본 All)를 저장한다. 반복 단계는 같은 슬롯의 복제본을 쓴다. |
| `BossAttackSequenceRunner` | 개체별로 직전에 시작한 패턴의 첫 공격 원본, 현재 단계와 공통 회복 종료 시각을 관리한다. |
| `BossAttackSO` | 실행 결과를 실행 중·정상 완료·착지 시간 초과로 구분한다. |

| 잿불 악마 패턴 | 단계 | 시작 거리 |
| --- | --- | --- |
| A | 스트레이트 → 반대 손 스트레이트 → 내려찍기 | 4.8 이하 |
| B | 도약 → 스트레이트 → 포효 | 9 이하 |
| C | 던지기 2회 | 4.8 초과 |
| D | 연속 도약 | 모든 거리 |

공통 회복 후 Handler가 수평 거리 구간과 `CurrentPhase`(초기 First)를 전달한다. Runner는 새 패턴을 고를 때만 두 조건을 함께 검사한다. 원거리에는 상한이 없다. 직전과 첫 공격이 다른 후보가 있으면 그 후보들 중에서, 없으면 해당 구간의 전체 후보 중에서 균등하게 선택한다. 첫 단계 실행 시 원본을 기억한다. 거리·페이즈 변화는 후속 단계를 끊지 않는다.

| 대사제 패턴 | 단계 | 페이즈 |
| --- | --- | --- |
| 성화 탄환 | 3발 한 번 | 1 |
| 성화 탄환 → 바닥 성화 | 5발 한 번 → 불기둥 | 2 |
| 바닥 성화 | 불기둥 | 1 |
| 순간이동 내리꽂기 | 사라짐 → 겨눔 → 하강 → 꽂힘 → 번지는 불 | 1, 2 |
| 특수 패턴(짧게) | 텔레포트(오른쪽) → 모이는 탄 → 텔레포트(바닥) | 1 |
| 특수 패턴 | 텔레포트(오른쪽) → 모이는 탄 → 텔레포트(왼쪽) → 모이는 탄 → 텔레포트(바닥) | 2 |

`CurrentPhase`는 그로기 뒤 `BossPhaseChangeState`가 2페이즈로 바꾼다. 모든 패턴에 거리 제한이 없다. 첫 공격이 서로 달라 같은 패턴이 연달아 나오지 않는다.

| 왕 패턴 | 단계 | 시작 거리 |
| --- | --- | --- |
| A | 횡베기 → 내려찍기 | 4.5 이하 |
| B | 내려찍기 → 횡베기 | 4.5 이하 |
| C | 도약 내려찍기 → 횡베기 | 4.5 초과, 9 이하 |
| D | 돌진 찌르기 2회 | 4.5 초과 |
| E | 검기 내려찍기 → 돌진 찌르기 | 9 초과 |

검기 내려찍기는 내려찍기와 AttackType 1을 함께 쓰고, 공격 에셋만 `GroundedBossProjectileAttackSO`로 다르다.

| 거인 패턴 | 단계 | 시작 거리 |
| --- | --- | --- |
| A | 가까운 주먹 → 먼 주먹 | 4.5 이하, 7.5 초과 |
| B | 먼 주먹 → 가까운 주먹 | 4.5 초과 |
| 쓸기 | 바닥 쓸기 → 가까운 주먹 | 7.5 이하 |
| 번개 | 번개 내려찍기 | 모든 거리 |
| 방전 | 심장 방전 | 모든 거리 |

거인의 거리는 홀 가운데에서 잰다. 단계마다 그때 Player가 있는 쪽의 손으로 친다. 번개 내려찍기(5.95초)와 심장 방전(3.96초)은 길어, 패턴 목록에 나머지 셋을 두 번씩 넣어 덜 나오게 한다. 7.5보다 멀면 A와 B가 모두 나온다. 어느 거리에서나 번개와 방전이 각각 약 20% 나온다.

### 초기화와 종료

| 상황 | 처리 |
| --- | --- |
| 초기화 | `BossCombatSetup`이 이동·타격·체력 참조를 넘긴다. Handler는 장착 목록과 패턴을 그대로 등록한다. 빈 항목·중복 SO·장착하지 않은 단계는 거르지 않으므로 실행할 때 오류로 드러난다. |
| 설정 오류 | 해당 거리 구간에 후보가 없으면 Idle에서 대기한다. 패턴을 편집할 때 Gizmo로 구간별 후보를 확인한다. |
| 마지막 단계 완료·착지 시간 초과 | 그 시점부터 공통 회복을 시작한다. |
| 그로기 | 하던 단계를 그 자리에서 `End()`로 정리하고 `CancelSequence()`로 남은 연계를 비운다. 이미 쏜 탄환과 충격파는 그대로 날아가고, 준비한 어깨 탄환은 계속 발사한다. 정상 종료 시 `StartRecovery(now)`로 공통 회복 시각을 다시 계산하며 직전 첫 공격은 유지한다. |
| 점프 중 Y 범위 이탈 | 교전과 진행 중인 연계를 유지한다. |
| 대상 상실·교체, 사망·비활성화 | 교전 종료 시 진행과 예약을 취소한다. `BossController`는 전이 평가 전에 `UpdateSequence`에 교전 여부를 전달하고 대상 교체·비활성화 시 즉시 취소한다. |

### 전략 실행

- **지상 전략 공유:** Strike·JumpAttack은 방향 정렬·정지·타격 표시를 공유한다. JumpAttack은 보스가 준 콜백으로 공중 모션을 바꾸고, 바닥 접촉과 벽 감지는 `BodyTerrainProbe2D`에 맡긴다. 비행 몬스터 돌진·후퇴의 벽 거리 검사도 같은 Probe를 쓴다.
- **적중 알림:** `AgentMeleeHitHandler2D`는 피해를 준 대상마다 `TargetHit`으로 맞은 위치를, 한 번이라도 맞으면 `HitLanded`를 알린다. 맞은 위치는 타격 범위와 대상 몸통이 겹친 부분의 가운데다. Player는 `PlayerHitImpact`가 위치마다 적중 효과를 만들고 `PlayerHitFeedback`이 히트 스톱과 화면 흔들림을 건다.
- **지상 몬스터 모션 공유:** `GroundedMonsterMotionAttackSO`가 방향 정렬, 정지, 공격 모션의 시작과 종료를 맡는다. `GroundedMonsterMeleeAttackSO`는 근접 타격과 범위 표시를, `GroundedMonsterProjectileAttackSO`는 생성 위치와 발사 방향을 정한다. 투사체의 피해 대상은 `AgentMeleeHitHandler2D.TargetLayer`를, 벽은 `ProjectileDataSO.ObstacleMask`를 쓴다.
- **몬스터 투사체 발사:** `GroundedMonsterProjectileAttackSO`와 `FlyingProjectileAttackSO`는 위치와 방향만 정하고, 만들어 쏘는 일은 `ProjectileLauncher2D`가 맡는다. 관계는 [투사체 구조](Projectile_Pooling_Architecture.md#클래스-관계)에 있다.
- **지상 타격 번호:** `GroundedMonsterMeleeAttackSO`는 Event 번호를 `Hits`의 순서로 쓴다. 한 클립에 여러 타격을 둘 수 있다.
- **지상 돌진:** `GroundedMonsterRushAttackSO`가 근접 공격을 상속한다. 시작할 때 방향을 고정하고, 준비 클립의 1번 Event에서 달리기 시작해 멈추면 상위의 타격으로 끝낸다. 벽과 낭떠러지는 `GroundedMonsterMovementHandler2D.Move`가 판단한다. 공용 지상 Animator의 `AttackPhase`(준비 0, 돌진 1, 마무리 2)로 Attack2, Attack2_Rush, Attack2_End를 넘긴다.
- **동작 도중의 소리:** 공격 시작음 말고 타격이나 돌진 순간에 내는 소리는 클립의 `PlaySound` Event에 `SoundCue`를 지정하고 `AnimationSoundRelay`가 재생한다. 왕과 잿불 악마의 도약음은 공중 클립의 첫 프레임에 있어 뛸 때마다 난다. 잿불 악마가 피해 없이 자리만 옮기는 착지음은 `Cinder_JumpTouchdown`에 있다.
- **비행 돌진 공유:** `FlyingRushAttackSO`가 준비 Event 뒤의 돌진, 벽과 최대 거리 종료, 한 번의 피해를 맡는다. 자식은 맞으면 멈추는지(`StopsOnHit`)와 막혔을 때 이어 가는지(`TryContinueWhenBlocked`)만 정한다. `FlyingContinuousRushAttackSO`는 대상 앞에서 멈추고, `FlyingPierceRushAttackSO`는 대상을 뚫고 바닥을 따라 이어 간다.
- **도약** `GroundedBossLeapAttackSO`가 이륙·수평 이동·바닥 접촉·시간 초과를 관리한다. `GroundedBossJumpAttackSO`는 이륙 시점의 Player X를 목표로 한다. 벽 앞에서는 `Landing Advance`만큼 나아갈 자리를 남기고 착지한다. `GroundedBossBounceAttackSO`는 무작위로 고른 시작 벽까지 피해 없이 이동한 뒤 반대편까지 같은 간격으로 도약한다. 시작 벽에 있으면 준비 도약을 생략한다.
- **Animation Event** 두 도약은 AttackType 2를 공유한다. 준비 모션의 `OnFrame`에서 이륙하고 중간 착지 후 `IsJumpAirborne`으로 Jump Air에 재진입한다. 마지막 착지 모션의 종료 이벤트만 단계를 완료한다.
- **착지 구분** `GroundedBossLeapAttackSO`는 착지할 때 `IsTravelLeap`을 Animator의 `IsTravelLanding`으로 알린다. 기본은 공격 착지(`Jump Landing`)이고, `GroundedBossBounceAttackSO`가 시작 벽으로 가는 준비 도약만 이동 착지(`Jump Touchdown`)로 지정한다. 이동 착지에는 타격, 후속 탄환, 화면 흔들림이 없다. 두 도약의 타격 범위는 용암에 맞춘 앞 3.9, 뒤 3.4, 높이 2.1이며 점프로 피할 수 있다.
- **포효** 잿불 악마의 포효는 `GroundedBossStrikeSO` 데이터로 만든다. 불길은 `Visual`의 자식 `HowlFireBack`(보스 뒤)과 `HowlFireFront`(보스 앞)를 포효 클립이 0.91초부터 재생한다. 타격은 불길이 앞뒤 3.3까지 퍼진 0.99초에 한 번이며 범위는 앞뒤 4, 높이 2.1이다. 점프로 피할 수 있고 남은 불길에는 피해가 없다.
- **그림 안의 전진** 왕의 횡베기, 찌르기, 도약 착지는 끝나면 내디딘 자리에 선다. 공격마다 정한 거리(`Advance Distance`, 도약은 `Landing Advance`)를 클립의 `OnFrame` 이벤트에서 `GroundedBossBoxAttackSO.StepForward`가 몸에 더하고, 시트의 기준점도 그 장부터 같은 거리만큼 옮겨 두어 그림은 제자리에 보인다. 횡베기의 타격 범위는 내딛기 전 위치를 기준으로 한다. 옮길 자리는 전투 구역 안으로 제한하므로 벽 바로 앞에서는 덜 나아간다. 값이 0인 공격은 제자리에서 끝난다.
- **돌진 찌르기** `GroundedBossRushAttackSO`가 겨눔(0) → 달리기(1) → 찌르기(2)를 `AttackStep`으로 넘긴다. 멈춰 설 자리를 구역 끝에서 `End Margin`만큼 안쪽으로 정하고, 일어설 때의 전진과 미끄러지는 거리를 거꾸로 재어 찌르기를 시작할 자리를 구한다. 보는 쪽에 달릴 거리가 `Min Run Distance`보다 짧으면 반대쪽으로 달린다. 달리는 동안과 미끄러지는 동안 물리 스텝마다 판정하고, 한 번 맞히면 그 돌진에서는 다시 판정하지 않는다. 판정 높이는 1.6이라 점프로 넘을 수 있다. 박차고 나갈 때와 멈춰 설 때 발밑에 먼지(`Kick Dust`)를 띄우고, 달리는 동안에는 `Trail Spacing`마다 지나온 자리에 먼지(`Trail Dust`)를 남긴다.
- **충격파** `BossShockwaveFollowUpSO`가 착지 타격 직후 꽂힌 칼끝의 양옆에 `GroundShockwave2D`를 하나씩 놓는다. 충격파는 0.43초 동안 약 5.4유닛을 번진다. 판정은 앞부분 1.3유닛, 높이 1.1유닛이며 클립이 그림의 끝을 따라 옮긴다. 다 솟으면 판정을 끄므로 남은 그림에는 피해가 없다. 놓인 뒤에는 보스와 상관없이 끝까지 번지고 2초 뒤 스스로 사라진다.
- **손 타격** `RootedBossStrikeSO`는 거인의 주먹, 쓸기, 번개 내려찍기가 함께 쓴다. 클립의 `OnFrame` 번호가 지금 판정할 `Hits`의 순서이고 -1이면 판정을 끝낸다. 판정하는 동안 물리 스텝마다 확인하고, 한 번 맞히면 그 공격에서는 다시 맞히지 않는다. `Hits Repeatedly`를 켠 공격은 판정하는 동안 계속 맞힌다. 주먹은 범위가 하나다. 쓸기는 손을 따라 범위를 네 번 옮겨 바깥 7.5유닛부터 반대쪽 1유닛까지 훑고, 맞은 Player를 손이 움직이는 쪽의 벽까지 날려 보낸다. 방향은 `Push Direction`, 세기는 `Knockback Multiplier`(기본 넉백의 16배)로 정한다. 거인은 돌아서지 않으므로 범위와 이펙트 자리만 치는 손 쪽으로 뒤집는다.
- **번개 내려찍기**도 `RootedBossStrikeSO`의 에셋이다. 2.96초에 가운데를 찍고 0.43초 동안 기둥(폭 12, 높이 10)과 바닥 전체(폭 28, 높이 1)를 장마다 번갈아 판정한 뒤, 4.89초까지 바닥만 판정한다. `Hits Repeatedly`를 켜고 넉백을 0으로 두어 맞은 Player를 그 자리에 묶는다. 맞는 간격은 Player의 무적 시간(0.5초)이 정하므로 처음부터 맞으면 네 번 맞는다. 맞을 때마다 `Hit Particles`에 넣은 0.5초짜리 감전(`FallenGiant_Shock`)이 Player를 따라다녀, 다음 타격까지 끊기지 않고 이어 보인다. 공격이 끊기면 감전도 지운다. 번개 그림은 클립이 `Bolts` 렌더러로 재생하므로 `Impact Particles`를 비운다.
- **바닥 전류** `BossFloorCurrentFollowUpSO`가 주먹이 닿는 순간 양옆으로 `AgentProjectile2D`를 하나씩 보낸다. 초당 8유닛으로 달려 전투 구역의 끝이나 Player에게 닿으면 꺼진다. 판정은 바닥에서 1.25유닛까지라 점프로 넘는다. 보스가 쓰러지면 달리던 전류도 그 자리에서 꺼진다.
- **단발 타격** `GroundedBossStrikeSO`·`GroundedBossProjectileAttackSO`는 `GroundedBossBoxAttackSO.TryApplyHitOnce`로 실행당 한 번만 타격한다. Strike는 설정한 넉백 배율과 수평 밀기를 넘긴다. 투사체 공격은 타격 목록을 비우면 근접 피해 없이 발사만 한다. 직접 타격은 경고 없이 타격 프레임에 처리하며 착지 타격을 포함해 SO의 `_impactSound`를 재생한다.
- **투사체 경고** `BossAttackSO`는 장착한 모든 후속 전략을 주 공격 실행본마다 복제하고 주 공격과 함께 해제한다. `BossLaneProjectileFollowUpSO`는 하단·중단·상단 중 한 곳을 비우고 두 발사 위치를 저장한다. `BoxCast`로 장애물까지 계산한 두 경로를 `AttackRangeIndicator2D` 한 개로 표시한다. 발사와 취소 때 두 경고를 함께 지운다.
- **불덩이 발사** 던지는 순간 불덩이 두 개가 손 앞(앞 3.8)에서 각자 정해진 높이로 바로 날아간다. 탄은 왕의 검기와 같은 `AgentProjectile2D`다. 불덩이의 판정 높이는 1.2다. 하단을 비울 때는 보스 원점 기준 높이 2.1부터, 상단을 비울 때는 0.05부터 두 불덩이를 붙인다. 중단을 비울 때는 0.05~1.25와 4.2~5.4에 발사한다. 상단을 비울 때 넘을 높이는 2.45로, 끝까지 누른 점프(정점 2.93)로 Dash 없이 넘는다. 보스에서 약 2.6유닛 안쪽에는 불덩이가 지나지 않는다. 발사음은 한 쌍당 한 번 재생한다. 각 불덩이는 속도 10으로 최대 2.4초간 직진하며 보스의 공격 종료와 독립적으로 충돌을 처리한다.
- **검기** 왕의 검기는 잿불 악마와 같은 `BossLaneProjectileFollowUpSO`와 경로 표시를 쓴다. 두 줄은 칼날이 닿는 끝(앞 4.7)에서 나온다. C5의 바닥은 0.065유닛 위까지 접촉으로 처리되어 `Ground Clearance`를 0.1로 둔다.
- **여러 발 쏘기** `BossVolleySO`가 부채꼴 발사와 모이는 탄의 공통 진행을 맡는다. 공격을 시작할 때 `BossAttackContext.Face`로 Player 쪽을 본다. 돌아서지 않는 거인은 이 동작을 비워 둔다. 쏘는 자리는 보스의 몸을 따라 뒤집힌다. 발사 프레임에 첫 발사를 한 뒤 정한 간격으로 되풀이한다. 마지막 발사에서 `AttackStep`을 1로 바꿔, 반복하던 시전 모션을 마무리 모션으로 넘긴다. 모션 종료 신호에서 끝난다. 공격이 도중에 끝나면 남은 발사는 나가지 않고 이미 쏜 탄만 날아간다. 보스가 쓰러지면 날아가던 탄도 꺼진다.
- **부채꼴 발사** `BossRadialVolleySO`는 대사제의 성화 탄환과 거인의 심장 방전이 함께 쓴다. `Aims At Player`를 켜면 쏘는 순간 Player 쪽으로 돌아서서 가운데 탄이 Player를 향하고, 끄면 정한 각도로 쏜다. 성화 탄환은 켠다. 쏘는 자리가 보스 앞 3.2유닛이라, 붙어 있는 Player에게는 보스 쪽으로 되돌아 쏜다. 탄 사이는 3발과 5발 모두 17도다. 5발을 이보다 좁히면 붙어 있거나 멀리 있을 때 피할 방법이 없다. 심장 방전은 끄고, 심장(오른쪽 0.5, 높이 2.8)에서 30도 간격으로 12개를 쏘고, 0.605초 뒤 20도 돌려 한 번 더 쏜다. 15도면 구역 양쪽 구석이 비어 서 있기만 해도 피해진다. 두 손은 들고 있는 동안 맞지 않는다.
- **모이는 탄** `BossConvergingVolleySO`는 대사제가 공중으로 텔레포트한 뒤 쓴다. 쏠 때마다 Player 쪽으로 돌아서서 그 순간의 위치를 기억하고, 5발을 한꺼번에 벌렸다가 1초 뒤 그 자리에 모은다. 1.1초 간격으로 네 번 쏜다. 다섯 발이 한 점에 모이고 Player는 맞은 뒤 0.5초 동안 무적이라, 한 번에 한 발만 맞는다. 가만히 서 있거나 보스 밑에 있으면 네 번 모두 맞고, 방향을 바꾸며 계속 걸으면 모두 피한다. `Spread`를 5 이상으로 넓히면 걸어서 피하지 못하는 때가 생긴다.
- **순간이동 공통** `BossWarpAttackSO`는 사라지는 모션이 끝나면 몸통 판정을 끈다. 정한 시간 뒤 Player의 현재 위치에서 정한 만큼 떨어진 자리로 옮기고, 판정을 켜며 `AttackStep`을 1로 바꿔 나타나는 모션을 시작한다. 정한 쪽이 전투 구역 경계에 막히면 반대쪽에 나타난다. 사라진 동안 공격이 취소되면 그 자리에 다시 나타난다. 텔레포트 `BossTeleportSO`는 나타나는 모션이 끝나면 바로 마친다.
- **내리꽂기** `BossDiveAttackSO`는 Player 위에 나타나 겨눈다. 겨누는 동안에는 자리를 바꾸지 않는다. 겨눔이 끝나면 바닥까지 내려가고, 닿는 순간 `AttackStep`을 2로 바꿔 꽂히는 모션을 시작하며 지팡이가 찍은 자리에 큰 불기둥을 세운다. 동시에 `FirePillarSpread`가 찍은 자리부터 양쪽 끝까지 불씨를 차례로 놓고, 불씨는 1초 뒤 관보다 낮은 불길로 타오른다. 불길은 벽에 매달리거나 관 위에 서서 피한다. 피해는 불기둥과 불길만 준다. 둘 다 바닥 성화와 같은 `FirePillar2D`이다. 불길은 `DamageZone2D`에 거인의 번개 내려찍기처럼 `Hits Repeatedly`를 켜고 넉백을 0으로 두어, 맞은 Player를 묶고 무적 시간(0.5초)마다 다시 맞힌다. 맞을 때마다 `DamageZoneHitEffect`가 0.6초짜리 불(`HighPriest_Engulf`)을 Player의 몸에 붙여 다음 타격까지 끊기지 않는다. 꽂히는 모션이 끝나면 대기 그림으로 기다리다가 마지막 불길이 꺼질 때 공격을 마친다. 그로기처럼 도중에 끝나면 불도 함께 꺼진다.
- **바닥 성화** `BossPillarRowSO`는 바닥을 찍는 신호에서 시작해, 보스 뒤쪽 벽부터 Player 쪽 벽까지 같은 간격의 자리를 차례로 지나며 `FirePillarPool`에 불기둥을 요청한다. 정한 수마다 한 자리를 비우며, 비우는 자리는 공격할 때마다 무작위로 정한다. 찍는 모션이 끝나면 대기 그림으로 기다리다가 마지막 기둥이 꺼질 때 공격을 마친다. 공격이 도중에 끝나면 불씨는 지우고 솟은 기둥은 꺼지는 모션으로 넘긴다.
- **지면 파편과 먼지** `GroundedBossBoxAttackSO.SpawnParticles()`가 보스가 보는 쪽으로 정한 만큼 떨어진 자리에 파티클을 한 번 생성한다. `PlayImpact()`는 이를 써서 타격음과 함께 지면 파편을, 돌진은 먼지를 띄운다. `CinderSlam`은 공격 방향으로 1.8유닛 앞, `CinderJumpAttack`과 `CinderBounceAttack`은 발밑에 `CinderGroundDebris`를 생성한다. 준비 착지와 시간 초과에는 타격이 없다. 왕의 착지 충격(`FallenKing_Impact`)은 꽂힌 칼끝에 생긴다. 왕의 착지 충격과 먼지는 입자 하나가 시트를 장별 시간대로 재생하는 Prefab이라 따로 클래스가 없다. 모두 재생을 마치면 스스로 제거된다.
- **후속 공격:** 주 전략이 타격 판정 직후 `ExecuteFollowUp()`으로 `BossFollowUpAttackSO`를 실행한다. 잿불 악마는 던지는 순간 불덩이를, 실제 착지 타격 직후 어깨 탄환을 시작한다. 탄환 전략은 체력 구간을 고르고 `PooledBulletEmitter2D`에 발사를 요청한다. [투사체 ObjectPool](Projectile_Pooling_Architecture.md)

[BossAttackHandler](../../../Assets/Scripts/FSM/Boss/Attack/BossAttackHandler.cs) · [BossAttackSequenceSO](../../../Assets/Scripts/FSM/Boss/Attack/BossAttackSequenceSO.cs) · [BossAttackSequenceRunner](../../../Assets/Scripts/FSM/Boss/Attack/BossAttackSequenceRunner.cs)

**여러 발 쏘기의 구성:** 공통 부모가 언제 몇 번 쏠지를, 자식이 어디로 쏠지를 정한다. 탄을 꺼내 쏘는 일은 발사기가 맡는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    BossVolleySO --> BossAnimator : 마무리 모션 전환
    BossVolleySO <|-- BossRadialVolleySO
    BossVolleySO <|-- BossConvergingVolleySO
    BossRadialVolleySO --> RadialShotPattern : 각도와 탄 수
    BossRadialVolleySO --> RadialProjectileLauncher2D : 부채꼴로 발사 요청
    BossConvergingVolleySO --> RadialProjectileLauncher2D : 한 발씩 발사 요청
    BossConvergingVolleySO --> ProjectileCurve : 탄마다 길 지정
```

[BossVolleySO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/BossVolleySO.cs) · [BossRadialVolleySO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/BossRadialVolleySO.cs) · [BossConvergingVolleySO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/BossConvergingVolleySO.cs) · [ProjectileCurve](../../../Assets/Scripts/Projectile/ProjectileCurve.cs) · [RadialShotPattern](../../../Assets/Scripts/Projectile/RadialShotPattern.cs) · [RadialProjectileLauncher2D](../../../Assets/Scripts/Projectile/RadialProjectileLauncher2D.cs)

**순간이동 공격의 구성:** 공통 부모가 사라져서 나타나기까지를, 자식이 그 뒤를 맡는다. 몸을 옮기는 일은 Motor가 한다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossTeleportSO --|> BossWarpAttackSO
    BossDiveAttackSO --|> BossWarpAttackSO
    BossWarpAttackSO --> BossEncounter : Player 위치와 구역 경계
    BossWarpAttackSO --> BossWarpMotor2D : 판정 끄기, 자리 이동
    BossWarpAttackSO --> BossAnimator : 모션 단계 전환
```

`BossDiveAttackSO`는 여기에 더해 Motor에 하강을 요청하고 불을 놓는다. 불길이 번지는 순서와 시간은 `FirePillarSpread`가 맡는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossDiveAttackSO --> FirePillarPool : 큰 불기둥 세우기, 끄기
    BossDiveAttackSO --> FirePillarSpread : 번짐 시작, 진행, 중단
    FirePillarSpread --> FirePillarPool : 낮은 불 놓기, 모두 끄기
    FirePillarSpread --> BossEncounter : 구역 양 끝
```

[BossWarpAttackSO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/BossWarpAttackSO.cs) · [BossTeleportSO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/BossTeleportSO.cs) · [BossDiveAttackSO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/BossDiveAttackSO.cs) · [FirePillarSpread](../../../Assets/Scripts/Projectile/FirePillarSpread.cs) · [BossWarpMotor2D](../../../Assets/Scripts/FSM/Boss/Stationary/Controller/BossWarpMotor2D.cs) · [BossAnimator](../../../Assets/Scripts/FSM/Boss/Controller/BossAnimator.cs)

**바닥 성화의 구성:** SO가 언제 어디에 세울지를, 풀이 재사용과 한꺼번에 끄기를, 기둥이 자신의 모션을, 판정 영역이 피해를 맡는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossPillarRowSO --> BossEncounter : 구역 양 끝
    BossPillarRowSO --> BossWarpMotor2D : 방향 전환, 바닥 높이
    BossPillarRowSO --> FirePillarPool : 세우기, 모두 끄기
    FirePillarPool --> FirePillar2D : 재사용
    FirePillar2D --> DamageZone2D : 솟아 있는 동안 열기
```

[BossPillarRowSO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/BossPillarRowSO.cs) · [FirePillarPool](../../../Assets/Scripts/Projectile/FirePillarPool.cs) · [FirePillar2D](../../../Assets/Scripts/Projectile/FirePillar2D.cs) · [DamageZone2D](../../../Assets/Scripts/Projectile/DamageZone2D.cs)

**도약과 충격파의 구성:** 도약은 언제 착지했는지를, 후속 공격은 어디에 놓을지를, 충격파는 번짐을, 판정 영역은 피해를 맡는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    GroundedBossJumpAttackSO --> BossShockwaveFollowUpSO : 착지할 때 실행
    BossShockwaveFollowUpSO --> GroundShockwave2D : 양옆에 하나씩 생성
    GroundShockwave2D --> DamageZone2D : 번지는 동안 열기
    DamageZone2D --> AgentAttackHitUtility2D : 피해 적용
```

[GroundedBossJumpAttackSO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/GroundedBossJumpAttackSO.cs) · [BossShockwaveFollowUpSO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/FollowUp/BossShockwaveFollowUpSO.cs) · [GroundShockwave2D](../../../Assets/Scripts/Projectile/GroundShockwave2D.cs) · [DamageZone2D](../../../Assets/Scripts/Projectile/DamageZone2D.cs)

**손 타격과 전류의 구성:** 클립이 언제 어디를 칠지를, 공격이 어느 손으로 치고 맞았는지를, 후속 공격이 전류를 어디서 보낼지를 맡는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    RootedBossStrikeSO --> TwoHandedBossAnimator : 치는 손 선택
    RootedBossStrikeSO --> AgentMeleeHitHandler2D : 구간마다 범위 판정
    RootedBossStrikeSO --> BossFloorCurrentFollowUpSO : 주먹이 닿을 때 실행
    RootedBossStrikeSO --> BossEncounter : 적중 이펙트가 따라갈 Player 위치
    BossFloorCurrentFollowUpSO --> AgentProjectile2D : 양옆에 하나씩 생성
```

[RootedBossStrikeSO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/RootedBossStrikeSO.cs) · [BossFloorCurrentFollowUpSO](../../../Assets/Scripts/FSM/Boss/Attack/AttackStrategy/FollowUp/BossFloorCurrentFollowUpSO.cs) · [TwoHandedBossAnimator](../../../Assets/Scripts/FSM/Boss/Rooted/Controller/TwoHandedBossAnimator.cs) · [AgentMeleeHitHandler2D](../../../Assets/Scripts/FSM/Agent/Handler/AgentMeleeHitHandler2D.cs) · [AgentProjectile2D](../../../Assets/Scripts/Projectile/AgentProjectile2D.cs)

## 확장

| 추가할 것 | 할 일 |
| --- | --- |
| Player 공격 | `PlayerAttackSO` 파생을 만들고 `PlayerAttackHandler`에 장착한다. [Player 공격 확장](../ProjectSkill/Player_Attack_Extension_Guide.md) |
| 일반 몬스터 공격 | 이동 방식에 맞는 `EnemyAttackSO` 파생(지상·비행)을 만들어 장착한다. 기존 State·Handler는 고치지 않는다. |
| 보스 공격·후속 공격 | `BossAttackSO` 또는 `BossFollowUpAttackSO` 파생을 만들어 슬롯에 장착한다. |
| 다른 부채꼴 발사 | `BossRadialVolleySO` 에셋을 만들어 쏘는 자리, 각도, 탄 수, 반복, Player를 겨눌지를 정한다. 돌아서는 보스는 구성 클래스가 `BossAttackContext`에 돌아서는 동작을 넘긴다. |
| 다른 모이는 탄 | `BossConvergingVolleySO` 에셋을 만들어 탄 수, 벌어지는 폭, 모이는 시간, 반복을 정한다. |
| 여러 발을 다른 모양으로 쏘기 | `BossVolleySO` 파생을 만들어 한 번에 쏘는 `FireVolley`만 쓴다. 반복과 시전 마무리는 부모가 맡는다. |
| 다른 자리로 텔레포트 | `BossTeleportSO` 에셋을 만들어 Player에서 떨어진 거리와 높이를 정한다. 코드는 고치지 않는다. |
| 거인의 다른 손 타격 | `RootedBossStrikeSO` 에셋에 범위 목록을 정하고, 클립의 `OnFrame`에서 범위 번호와 -1을 부른다. 계속 맞힐지, 넉백, 적중 이펙트도 에셋에서 정한다. 코드는 고치지 않는다. |
| 사라졌다가 나타나 하는 다른 공격 | `BossWarpAttackSO` 파생을 만들어 나타난 뒤의 동작만 쓴다. |
| 보스 공격 패턴 | `BossAttackSequenceSO`에 장착된 공격 원본의 순서와 시작 구간·허용 페이즈를 설정하고 보스의 패턴 목록에 추가한다. Handler에서 근거리·중거리 상한을 정하고 선택한 보스의 Gizmo에서 구간별 후보를 확인한다. |
| 공격 편집 | 장착한 공격은 [Combat Editor](Combat_Editor_Architecture.md)에 나온다. 공통 타격 배열과 `IAttackBoxSource`를 쓰면 사각형 범위도 편집한다. |
