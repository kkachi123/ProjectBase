# Agent Controller 클래스 관계와 공용화 검토

Player·지상 몬스터·비행 몬스터·보스의 Controller를 기준으로 부품 조립, FSM 실행, 전이 판단의 위치를 비교한다. 반복 구현을 줄일 수 있는 곳은 현재 중복과 변경 시 보존할 동작을 함께 기록한다.

다이어그램의 실선 화살표는 사용·조립 관계를, 삼각형 화살표는 상속을 나타낸다. 상태 전이도와 공격 전략의 전체 구조는 다음 문서에서 확인할 수 있다. [Agent FSM 구조](Agent_FSM_Architecture.md) · [공격 전략 구조](Attack_Strategy_Architecture.md)

## 1. 공통 상속과 FSM 실행

```mermaid
classDiagram
    direction TB
    AgentController <|-- PlayerController
    AgentController <|-- MonsterController
    AgentController <|-- BossController
    PlayerController --> PlayerSetup
    MonsterController --> MonsterSetup
    MonsterSetup <|-- GroundedMonsterSetup
    MonsterSetup <|-- FlyingMonsterSetup
    BossController --> BossCombatSetup
    AgentController --> AgentStateBase : 현재 상태 실행
    AgentStateBase --> ITransitionRule : 등록 순서대로 평가
    AgentStateFactory --> AgentStateBase : 생성과 규칙 연결
```

| 클래스 | 역할과 설계 의도 |
| --- | --- |
| `AgentController` | `Health`와 `AgentAnimationEventProxy`를 초기화하고, State 전환 콜백을 연결한다. 매 프레임 현재 State를 실행하며 전환 시 이전 State의 `Exit` 후 새 State의 `Enter`를 호출한다. 물리 갱신과 사망 후 처리는 각 Controller가 정한다. |
| `AgentStateFactory<TData>` | 공통 `HitState`·`DeathState`를 만든 뒤 Agent별 State를 추가하거나 교체한다. 최종 객체에 전이 규칙을 연결하므로 각 Agent가 행동과 우선순위를 정할 수 있다. |
| `AgentStateBase` · `ITransitionRule` | 첫 번째로 성립한 전이를 사용한다. 전이가 성립한 프레임에는 이전 State의 `OnExecute`를 건너뛴다. 이벤트형 Rule은 State 진입과 종료 시 각각 구독하고 해제한다. |
| `Health` · `AgentAnimationEventProxy` | `Health`는 체력과 피해 수락을 관리한다. Proxy는 애니메이션 프레임과 종료 신호를 Controller에 전달한다. |

[AgentController](../../../Assets/Scripts/FSM/Agent/Controller/AgentController.cs) · [AgentStateFactory](../../../Assets/Scripts/FSM/Agent/StateControl/AgentStateFactory.cs) · [AgentStateBase](../../../Assets/Scripts/FSM/Agent/StateControl/AgentStateBase.cs)

## 2. Player

```mermaid
classDiagram
    direction TB
    AgentController <|-- PlayerController
    PlayerController --> PlayerSetup : Awake에서 조립
    PlayerSetup --> PlayerStateFactory : 상태 구성
    PlayerSetup --> PlayerInput : 입력 연결
    PlayerSetup --> GroundedMovementHandler2D : 이동 조립
    PlayerSetup --> PlayerAttackHandler : 공격 장착 초기화
    PlayerStateFactory --> PlayerAttackState : 공격 상태 생성
    PlayerAttackState --> PlayerAttackHandler : 시작과 타격 전달
    PlayerAttackHandler --> Stamina : 비용 확인과 소비
    PlayerAttackHandler --> PlayerAttackSO : 접지 기준 전략 선택
    GroundedMovementHandler2D --> GroundedMotor2D : 이동 실행
```

| 클래스 | 역할과 설계 의도 |
| --- | --- |
| `PlayerController` · `PlayerSetup` | Controller는 `Awake`에서 Setup을 호출한다. Setup은 무적 시간·스태미나·이동·입력·공격 부품을 초기화하고 Factory를 호출한다. Controller는 `Start`에서 첫 지상 상태에 진입하고 `IsReady`를 공개한다. 접지 갱신과 사망 후 Run 실패 통지도 맡는다. |
| `PlayerInput` · `PlayerStateFactory` | 입력이 이동값과 공격·점프·Dash 요청을 제공한다. Factory는 이를 접지·수직 속도·모션 종료 조건과 함께 전이에 연결한다. 공격 종료 순간의 접지 여부로 지상 또는 낙하 상태를 고른다. |
| `GroundedMovementHandler2D` · `GroundedMotor2D` · `AgentDashHandler2D` | 공용 지상 이동과 실제 물리 이동을 분담한다. Dash의 이동과 종료 판정은 Dash Handler가 담당한다. |
| `PlayerAttackState` · `PlayerAttackHandler` · `Stamina` | State는 공격을 시작하고 타격 프레임과 종료를 전달한다. Handler는 접지 상태로 지상 콤보와 공중 공격을 선택하고, 공격 진입 시 스태미나를 한 번 소비한다. `Stamina`는 잔량과 회복을 관리한다. |
| `PlayerAttackSO` · `PlayerAnimator` | 공격 전략은 콤보 진행과 타격처럼 공격별 동작을 담당한다. Animator 어댑터는 이동·공격·콤보·Dash 파라미터를 전달한다. |

스폰 완료 판단에는 Run 관리자가 `IsReady`를, HUD 연결에는 `Stamina`를 쓴다. Player의 초기화 구조를 변경할 때는 두 참조가 제공되는 시점도 비교해야 한다. [PlayerController](../../../Assets/Scripts/FSM/Player/Controller/PlayerController.cs) · [PlayerStateFactory](../../../Assets/Scripts/FSM/Player/StateControl/PlayerStateFactory.cs) · [PlayerAttackHandler](../../../Assets/Scripts/FSM/Player/Attack/PlayerAttackHandler.cs)

## 3. 지상 몬스터 · Goblin과 Skeleton

```mermaid
classDiagram
    direction TB
    MonsterController --> MonsterSetup : 초기화와 물리 실행 호출
    MonsterSetup <|-- GroundedMonsterSetup
    MonsterController --> MonsterPlayerConnection : 대상 연결과 해제
    MonsterController --> IMonsterTarget : State 실행 전 감지 갱신
    GroundedMonsterSetup --> GroundedMonsterStateFactory : 상태 구성
    GroundedMonsterSetup --> GroundedMonsterTargetHandler : 높이 조건 주입
    GroundedMonsterSetup --> GroundedMovementHandler2D : 이동 조립
    GroundedMonsterStateFactory --> GroundedMonsterAttackState : 공격 상태 생성
    GroundedMonsterAttackState --> GroundedMonsterAttackHandler : 공격 실행 전달
    GroundedMonsterAttackHandler --> GroundedMonsterAttackSO : 일반 또는 배후 공격
```

| 클래스 | 역할과 설계 의도 |
| --- | --- |
| `MonsterController` · `MonsterPlayerConnection` | 씬 배치 Player를 우선 연결한다. 씬 참조가 없으면 `Managers`의 Player 등록·교체 이벤트를 사용한다. State 실행 전에 감지 결과를 갱신하고, 비활성화 시 연결·State·이동·대상 참조를 정리한다. 공격 모션 종료는 현재 공격 State에 전달한다. |
| `GroundedMonsterSetup` · `GroundedMovementHandler2D` · `GroundDetector` | Setup이 지상 Motor·Animator·타격 부품을 연결하고 최초 X 좌표를 복귀 기준으로 넘긴다. Controller는 순찰 대기로 시작하고, 물리 주기에 Setup을 통해 접지를 갱신한다. |
| `IMonsterTarget` · `MonsterTargetHandler` · `GroundedMonsterTargetHandler` | `IMonsterTarget`은 대상 갱신과 유효성의 공통 계약이다. 공용 Handler는 생존·거리·시야를 확인한다. 지상 Handler는 Collider 하단 높이 차이까지 검사하고, 추적과 공격에 수평 거리 `DeltaX`를 제공한다. |
| `GroundedMonsterStateFactory` · `GroundedMonsterChaseState` · `GroundedMonsterAttackState` | Factory는 순찰·상실 대기·추적·복귀와 피격 우선순위를 연결한다. 추적 State는 장착 공격 하나라도 사거리 안이면 멈추며, 공격 State는 시작·실행·타격 프레임을 Handler에 전달한다. |
| `GroundedMonsterAttackHandler` · `GroundedMonsterAttackSO` | Handler는 유효 대상의 수평 거리로 공격을 고르고 정상 모션 종료에서 장착 공격의 공유 간격을 시작한다. 일반 타격과 배후 접근은 각각의 전략에서 실행한다. |
| `GroundedMonsterAttackEndTransition` | 배후 준비 중 대상을 잃으면 상실 대기로 전환한다. 정상 공격을 마친 뒤 대상이 없으면 복귀하고, 대상이 유효하면 다시 공격을 예약하거나 추적한다. |

Goblin과 Skeleton은 `BasicMonster`의 Controller와 Setup을 상속해 같은 Factory를 쓴다. 종별 차이는 Prefab Variant의 SO, 공격 장착과 Animator 설정으로 구성한다. [지상 Setup](../../../Assets/Scripts/FSM/Monster/Grounded/Controller/GroundedMonsterSetup.cs) · [지상 Factory](../../../Assets/Scripts/FSM/Monster/Grounded/StateControl/GroundedMonsterStateFactory.cs) · [공격 종료 전이](../../../Assets/Scripts/FSM/Monster/Grounded/StateControl/TransitionRules/GroundedMonsterAttackEndTransition.cs) · [BasicMonster](../../../Assets/Prefabs/Agent/Monster/Grounded/BasicMonster.prefab)

## 4. 비행 몬스터 · Flying Eye

```mermaid
classDiagram
    direction TB
    MonsterController --> MonsterSetup : 초기화와 물리 실행 호출
    MonsterSetup <|-- FlyingMonsterSetup
    FlyingMonsterSetup --> FlyingMonsterStateFactory : 비행 상태 구성
    FlyingMonsterSetup --> FlyingMonsterTargetHandler : 비행 감지 조립
    FlyingMonsterSetup --> FlyingMovementHandler2D : 이동 조립
    FlyingMonsterSetup --> FlyingMonsterImpactHandler : 전환 직후 넉백 적용
    FlyingMonsterStateFactory --> FlyingMonsterAttackState : 공격 상태 생성
    FlyingMonsterStateFactory --> FlyingRetreatState : 후퇴 상태 생성
    FlyingMonsterAttackState --> FlyingMonsterAttackHandler : 물리 실행과 타격 전달
    FlyingMonsterAttackHandler --> FlyingMonsterAttackSO : XY 방향 전달
    FlyingMovementHandler2D --> FlyingMotor2D : 이동 실행
```

| 클래스 | 역할과 설계 의도 |
| --- | --- |
| `FlyingMonsterSetup` · `FlyingMonsterImpactHandler` | Setup은 최초 XY 좌표를 복귀 기준으로 넘기고 비행 부품을 연결한다. 넉백 요청이 대기 중이면 공격·후퇴의 물리 갱신을 건너뛰고, State 전환 후 넉백을 적용한다. |
| `FlyingMonsterTargetHandler` · `FlyingMovementHandler2D` · `FlyingMotor2D` | 공통 거리·시야 감지와 대상 Collider를 제공하며, 이동과 정지를 XY 기준으로 실행한다. |
| `FlyingMonsterStateFactory` · `FlyingMonsterAttackState` · `FlyingRetreatState` | 원형 영역에서 순찰 목적지를 정하는 State와 추적·상실 대기·복귀·공격 후퇴를 연결한다. 추적은 가장 짧은 장착 사거리를 정지 기준으로 사용하며, 공격 전이는 현재 사거리에서 실행할 수 있는 전략이 있으면 먼저 성립한다. |
| `FlyingMonsterAttackHandler` · `FlyingMonsterAttackSO` | XY 거리로 공격을 고르고, 시작 시 방향과 대상 Collider를 전략에 전달한다. 돌진·사각형 타격·투사체가 각 전략에서 실행된다. 후퇴형 공격은 후퇴 종료에서, 대상 상실로 후퇴를 건너뛰면 상실 대기로 전환할 때 간격을 시작한다. 후퇴 설정이 없는 공격은 모션 종료에서 시작한다. |

Flying Eye는 `BasicFlyingMonster`의 Controller와 Setup을 상속한다. 이동 방식과 피격 처리 순서는 비행 Setup이 정하고, Player 연결과 감지 갱신은 지상 몬스터와 같은 `MonsterController`를 사용한다. [비행 Setup](../../../Assets/Scripts/FSM/Monster/Flying/Controller/FlyingMonsterSetup.cs) · [비행 Factory](../../../Assets/Scripts/FSM/Monster/Flying/StateControl/FlyingMonsterStateFactory.cs) · [공격 종료 전이](../../../Assets/Scripts/FSM/Monster/Flying/StateControl/TransitionRules/FlyingMonsterAttackEndTransition.cs) · [BasicFlyingMonster](../../../Assets/Prefabs/Agent/Monster/Flying/BasicFlyingMonster.prefab)

## 5. 보스 · 데몬 슬라임

```mermaid
classDiagram
    direction TB
    AgentController <|-- BossController
    BossController --> BossCombatSetup : Prefab의 구성 컴포넌트
    BossController --> BossCombatRuntime : 조립 결과로 FSM 실행
    BossController --> AgentDamageFlash : 활성화 수명 연결
    BossCombatSetup <|-- DemonSlimeCombatSetup
    DemonSlimeCombatSetup --> DemonSlimeStateFactory : 전이와 상태 구성
    DemonSlimeCombatSetup --> BossEncounter : 전투 구역 초기화
    DemonSlimeCombatSetup --> GroundedBossAttackContext : 지상 공격 부품 주입
    DemonSlimeStateFactory --> BossAttackState : 공격 실행 상태
    DemonSlimeStateFactory --> BossRecoveryState : 회복 상태
    BossAttackState --> BossAttackHandler : 물리 실행과 Cue 전달
    BossRecoveryState --> BossAttackHandler : 회복 진입 시 쿨타임 시작
    BossAttackHandler --> BossAttackSO : 공격 장착과 실행
```

| 클래스 | 역할과 설계 의도 |
| --- | --- |
| `BossController` · `BossCombatRuntime` | 최초 한 번 조립한 상태 목록, 시작 State, 접지 갱신과 이동·공격 참조로 FSM을 실행한다. 상태에 맞는 애니메이션 종료 신호를 전달하고, 비활성화 시 State·이동·피격 연출을 정리한다. |
| `BossCombatSetup` · `DemonSlimeCombatSetup` · `GroundedBossAttackContext` | Setup 계약을 통해 보스별 부품을 조립한다. 데몬 슬라임 Setup은 지상 Motor·접지·Collider·Animator·공격을 연결하고 Cue `3`·`4`를 경직·사망 종료로 해석한다. 공격 Context는 재사용 지상 전략에 이동·타격 부품과 공중 모션 콜백을 준다. |
| `BossEncounter` · `AgentDamageFlash` | 전투 구역은 최초 위치에 고정한다. `BossEncounter`가 Player의 생존·구역 진입과 접근·도약 목표의 가로 경계를 판정한다. `AgentDamageFlash`는 비치명 피해의 색상 연출을 담당한다. |
| `DemonSlimeStateFactory` · `BossAttackState` · `BossRecoveryState` | 구역 진입 후 접근하고, 접지·수평 사거리·쿨타임을 만족하면 공격한다. 모두 쿨타임이면 `Approach`에서 정지한다. 사망을 우선하고 비치명 경직은 회복 State에만 연결한다. Attack State는 물리 실행과 Cue를 전달하고 Recovery State는 회복 모션과 시간을 적용한다. |
| `BossAttackHandler` · `BossAttackSO` | 장착 SO와 이동 구성의 호환성을 검사한 뒤 실행본을 생성한다. 공격 후보 선택을 공유하되 쿨타임은 슬롯별로 두고 회복 진입에서 시작한다. Cleave의 단발 타격과 Jump의 벽 검사·착지 판정은 각각의 지상 전략에 있다. |

보스의 동작은 `BossController`를 실행기로 재사용하고 Setup·Factory·공격 SO를 연결해 바꾼다. 현재 Player 참조는 Controller 활성화 시 `ScenePlayerManager`에서 가져온다. [BossController](../../../Assets/Scripts/FSM/Boss/Controller/BossController.cs) · [DemonSlimeCombatSetup](../../../Assets/Scripts/FSM/Boss/DemonSlime/Controller/DemonSlimeCombatSetup.cs) · [데몬 슬라임 Factory](../../../Assets/Scripts/FSM/Boss/DemonSlime/StateControl/DemonSlimeStateFactory.cs) · [BossAttackHandler](../../../Assets/Scripts/FSM/Boss/Attack/BossAttackHandler.cs)

## 6. 실행 구조 비교

| 비교 항목 | Player | 지상 몬스터 | 비행 몬스터 | 보스 |
| --- | --- | --- | --- | --- |
| 부품 조립 | `Awake`에서 `PlayerSetup.Build` | `Awake`의 `Prepare`와 `Start`의 `Build` | `Awake`의 `Prepare`와 `Start`의 `Build` | `Start`에서 `BossCombatSetup.Build` |
| 전투 진입 기준 | 입력·접지·스태미나 | 거리·시야·허용 높이 | 거리·시야 | 살아 있는 Player의 전투 구역 진입 |
| 공격 선택과 간격 | 접지 기준 전략 선택, 진입 시 비용 소비 | 수평 거리, 정상 공격 종료 기준 공유 간격 | XY 거리, 공격 또는 후퇴 종료 기준 공유 간격 | 접지와 수평 거리, 회복 진입 기준 슬롯별 쿨타임 |
| 물리 갱신과 종료 | 접지 갱신, 사망 모션 후 Run 실패 | 접지 갱신, 사망 모션 후 개체 제거 | 공격·후퇴 물리 갱신, 전환 후 넉백, 사망 모션 후 개체 제거 | 센서 갱신 후 공격 물리 실행, 회복 중 경직, 사망 모션 후 개체 제거 |

공격 SO 복제·해제는 `AgentAttackHandler`에서 이미 공유한다. 일반 몬스터와 보스는 `EnemyAttackHandler<TAttack>`로 등록·사거리 및 쿨타임 후보 검사·예약·실행 전달도 공유한다. 지상·비행 몬스터는 여기에 Player 연결, 대상 감지의 기반 검사, 대기 타이머를 함께 사용한다. [AgentAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/AgentAttackHandler.cs) · [EnemyAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/EnemyAttackHandler.cs) · [MonsterWaitState](../../../Assets/Scripts/FSM/Monster/StateControl/States/MonsterWaitState.cs)

## 7. 공용화한 책임과 후속 검토

| 항목 | 책임과 적용 조건 | 영향 범위 |
| --- | --- | --- |
| **일반 몬스터 전이 등록** | `MonsterTransitionRules`에 `사망 → 피격`과 `순찰·대기·복귀 중 재인식 → 추적` 등록을 모은다. 각 Factory가 해당 State의 타입을 전달한다. | State별로 독립된 이벤트 Rule을 등록한다. 지상·비행별 Hit 종료와 공격 종료 전이는 각 Factory에서 정한다. |
| **일반 몬스터 실행 수명** | `MonsterController`가 하나의 실행 흐름에서 Player 연결·FSM 전환·공격 종료 신호·실행 SO 파괴를 처리한다. 지상·비행 Setup은 각 이동 방식에 필요한 실행 시점을 받는다. | 지상 접지 갱신과 비행 State 전환 후 넉백 적용 순서를 Setup별로 확인한다. 재활성화는 같은 공격 실행본을 사용한다. |
| **보스의 Player 참조 획득** | Run에서 생성·교체되는 Player를 보스도 받아야 할 때 `MonsterPlayerConnection`의 씬 우선·Manager 이벤트 대체 경로 재사용을 검토한다. 공용화 경계는 Player 획득과 구독 수명이다. | `BossEncounter`의 생존·구역 판정 정책을 적용한다. Run에서 Player 지연 등록, 교체, 해제와 씬 배치 Player 연결을 각각 확인한다. |
| **Agent 간 물리 실행** | Player의 접지 갱신, 비행 몬스터의 공격·후퇴와 보스의 센서·공격 갱신은 실행 조건이 다르다. 같은 호출과 상태가 추가로 반복되는 경우 공통 계약을 검토할 수 있다. | 고정 주기 갱신 순서와 피격·사망 중단 조건을 대조한다. |

설정 변경은 Setup, 전이 변경은 Factory, 상태 실행 수명 변경은 Controller에서 시작한다. [몬스터 전이 등록](../../../Assets/Scripts/FSM/Monster/StateControl/MonsterTransitionRules.cs) · [FSM 검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md)
