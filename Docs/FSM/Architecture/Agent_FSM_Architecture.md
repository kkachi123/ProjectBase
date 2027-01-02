# Agent FSM 실행과 행동 구조

Player는 입력에 따라, 일반 몬스터와 보스는 감지·거리·전투 상태에 따라 전이한다. Setup이 부품을 조립하고, Factory가 State와 전이 규칙을 구성하며, `AgentController`가 현재 State를 실행한다.

이전 구조와 개선 과정은 [FSM 전이·조립 리팩토링](../../Portfolio/ProjectRE/FSM_Transition_Refactoring.md)과 [보스 Controller 책임 분리](../../Portfolio/ProjectRE/Boss_Controller_Refactoring.md)에 있다.

## 규칙

- **조립은 Setup에서 한다.** 설정 변경은 Setup, 전이 변경은 Factory, State 실행 수명 변경은 Controller에서 시작한다.
- **State는 생성자로 받은 부품만 쓴다.** Controller에 직접 닿지 않는다.
- **전환은 전이 규칙이 결정한다.** State 안에서 다른 State로 직접 바꾸지 않는다.
- **같은 행동의 새 몬스터는 에셋으로 추가한다.** Prefab Variant·SO·Animator Override로 외형·수치·장착 공격을 정한다.

## 공통 실행

**Controller와 Setup:** 각 Controller가 자기 Setup에 조립을 맡긴다.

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
    PlayerController --> PlayerSetup : 입력·이동
    MonsterController --> MonsterSetup : 몬스터 전투
    BossController --> BossCombatSetup : 보스 전투
    MonsterSetup <|-- GroundedMonsterSetup
    MonsterSetup <|-- FlyingMonsterSetup
    BossCombatSetup <|-- GroundedBossCombatSetup
    BossCombatSetup <|-- StationaryBossCombatSetup
    BossCombatSetup <|-- RootedBossCombatSetup
```

**State 실행:** Factory가 만든 State를 Controller가 실행한다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    AgentController --> AgentStateBase : 현재 State 실행
    AgentStateFactory --> AgentStateBase : 생성과 규칙 연결
    AgentStateBase --> ITransitionRule : 등록 순서로 평가
```

**대상 연결:** 일반 몬스터와 보스만 Player를 대상으로 연결한다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    MonsterController --> AgentPlayerConnection
    BossController --> AgentPlayerConnection
```

| 클래스 | 역할 |
| --- | --- |
| `AgentController` | `Health`와 `AgentAnimationEventProxy`를 초기화하고 매 프레임 현재 State를 실행한다. 전환 때 이전 State의 `Exit` 후 새 State의 `Enter`를 호출한다. Factory가 등록하지 않은 State로 바꾸면 오류가 난다. 물리 갱신과 사망 후 처리는 각 Controller가 정한다. |
| `Health` | 체력과 피격 무적을 판정한다. `IsInvulnerable`이 켜져 있는 동안에는 모든 피해를 무시한다. 대사제의 등장이 쓴다. 체력이 줄면 `Damaged`, 쓰러지면 이어서 `Died`를 알린다. 피격 전이·효과음·피격 연출과 보스 기록·엔딩·체력 바가 이 이벤트를 쓴다. `IsHitInvulnerable`은 맞은 뒤의 무적이 이어지고 있는지 알린다. |
| `AgentStateFactory<TData>` | 공통 `HitState`·`DeathState`를 만든 뒤 Agent별 State를 추가하거나 교체하고 전이 규칙을 연결한다. |
| `AgentStateBase` · `ITransitionRule` | 등록 순서대로 평가해 처음 성립한 전이를 쓰고, 그 프레임에는 `OnExecute`를 건너뛴다. 이벤트형 규칙은 진입 때 구독하고 종료 때 해제한다. 전이는 `AddTransition`으로만 추가하고, 전환 알림은 `OnTransition` event로 받는다. |
| `AgentPlayerConnection` | 일반 몬스터와 보스가 공유한다. `Managers.Player`의 현재 Player를 연결하고 등록·교체 이벤트를 구독한다. 구독은 Controller가 활성인 동안만 유지한다. |

### Animation Event 전달

```mermaid
flowchart LR
    Proxy["AgentAnimationEventProxy"] --> Ctrl["AgentController"]
    Ctrl -- "OnFrame" --> Frame["공격 State<br>OnAttackFrame()"]
    Ctrl -- "공격 End" --> AEnd["OnAttackAnimationEnd()<br>→ OnAnimationEnded 발행"]
    Ctrl -- "사망 End" --> Death["OnDeathFinished()<br>기본: 오브젝트 제거"]
```

- 몬스터와 보스의 공격 State는 모션 완료를 Handler에 전달한다. Player는 이벤트 전이에서 접지 여부로 지상 또는 낙하 상태를 고른다.
- Player는 `OnDeathFinished()`에서 오브젝트를 제거하지 않고 Run 실패를 알린다.

### 모션 값 전달

State와 공격은 `SetAttack`, `SetMoveSpeed` 같은 함수만 부르고, Agent별 Animator 부품이 실제 Unity Animator에 값을 넣는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentAnimator <|-- PlayerAnimator
    AgentAnimator <|-- GroundedMonsterAnimator
    AgentAnimator <|-- FlyingMonsterAnimator
    AgentAnimator <|-- BossAnimator
```

| 클래스 | 전달하는 값 |
| --- | --- |
| `AgentAnimator` | 모든 Agent의 피격과 사망 |
| `PlayerAnimator` | 이동, 점프, 낙하, 대시, 벽 붙기, 공격과 콤보 |
| `GroundedMonsterAnimator` | 이동, 공격, 공격 단계 |
| `FlyingMonsterAnimator` | 공격, 공격 단계 |
| `BossAnimator` | 등장, 공격, 공격 단계. 파생 클래스는 [보스](#보스)에 있다. |

- 파라미터 이름은 각 `AnimationDataSO`에 있다. `Initialize()`에서 이름을 해시로 바꿔 클래스의 `int` 필드에 담고, 각 함수는 그 필드로 값을 넣는다.
- 새 파라미터는 데이터 SO의 이름, 해시 필드, 함수를 하나씩 더해 추가한다.
- Animator에 없는 이름을 쓰면 값이 들어가지 않고 Console에 경고가 나온다.

[AgentController](../../../Assets/Scripts/FSM/Agent/Controller/AgentController.cs) · [AgentAnimator](../../../Assets/Scripts/FSM/Agent/Controller/AgentAnimator.cs) · [AgentStateFactory](../../../Assets/Scripts/FSM/Agent/StateControl/AgentStateFactory.cs) · [AgentStateBase](../../../Assets/Scripts/FSM/Agent/StateControl/AgentStateBase.cs)

## Player

**조립**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    PlayerController --> PlayerSetup : Awake에서 조립
    PlayerSetup --> PlayerInput : 입력 연결
    PlayerSetup --> GroundedMovementHandler2D : 이동 조립
    PlayerSetup --> PlayerAttackHandler : 공격 장착 초기화
    PlayerSetup --> PlayerStateFactory : 상태 구성
    GroundedMovementHandler2D --> GroundedMotor2D : 이동 실행
```

**공격 실행**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    PlayerStateFactory --> PlayerAttackState : 상태 생성
    PlayerAttackState --> PlayerAttackHandler : 시작·타격 전달
    PlayerAttackHandler --> Stamina : 비용 확인·소비
```

| 클래스 | 역할 |
| --- | --- |
| `PlayerController` · `PlayerSetup` | Setup이 `Awake`에서 무적 시간·스태미나·이동·입력·공격을 초기화하고 Factory를 호출한다. Controller는 `Start`에서 첫 지상 상태에 들어가 스폰 준비를 알리고, 접지 갱신과 사망 후 Run 실패 통지를 맡는다. |
| `PlayerInput` · `PlayerStateFactory` | 입력이 이동값과 공격·점프·Dash 요청을 제공하고, Factory가 이를 접지·수직 속도·모션 종료 조건과 함께 전이에 연결한다. |
| `InputRequestTransition` | Attack·Dash·Jump 전이의 입력 구독과 요청 플래그를 공유한다. 공격 요청은 시작될 때까지 유지하고, Dash·Jump 요청은 한 번 평가 후 소비한다. |
| `GroundedMovementHandler2D` · `GroundedMotor2D` · `PlayerDashHandler2D` | 지상 이동 판단, 실제 물리 이동, Dash 이동·종료 판정을 나눠 맡는다. |
| `WallSlideHandler2D` · `WallJumpHandler2D` · `WallJumpGrace` | 벽 붙기 판단과 미끄러짐, 벽 점프 실행, 벽에서 떨어진 직후의 벽 점프 허용을 나눠 맡는다. 붙는 순간의 `SlideStarted`를 `PlayerSetup`이 벽 점프 방향과 공중 Dash 횟수 회복에 연결하고, 떨어지는 순간의 `SlideEnded`는 `WallJumpGrace`가 받는다. 탈 수 있는 벽은 `PlayerMotorData`의 `climbableLayers`로 정하며, `Ground` 레이어만 타고 `Wall` 레이어는 막기만 한다. |
| `PlayerAttackState` · `PlayerAttackHandler` · `Stamina` | State는 공격 시작·타격 프레임·종료를 전달한다. Handler는 접지 상태로 지상 콤보와 공중 공격을 고르고 진입 때 스태미나를 한 번 소비한다. |

입력 차단에 쓰는 `PlayerInput`은 `PlayerManager.RegisterPlayer`가 Player와 함께 등록한다. Run의 Player 생성은 첫 State 진입 한 프레임 뒤에 Player를 등록하므로, 초기화 순서를 바꿀 때는 HUD가 쓰는 `Stamina`의 제공 시점과 첫 State 진입 시점을 함께 확인한다.

[PlayerController](../../../Assets/Scripts/FSM/Player/Controller/PlayerController.cs) · [PlayerStateFactory](../../../Assets/Scripts/FSM/Player/StateControl/PlayerStateFactory.cs) · [PlayerAttackHandler](../../../Assets/Scripts/FSM/Player/Attack/PlayerAttackHandler.cs)

### 이펙트

`PlayerEffectEmitter`가 Player의 이펙트를 모두 띄운다. 각 동작은 일어난 순간만 알리고 이펙트를 알지 못한다. 이펙트는 Particle System Prefab이며 재생이 끝나면 스스로 사라진다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    PlayerEffectEmitter --> Health : 피해 알림
    PlayerEffectEmitter --> AgentAttackBox2D : 적중 위치
    PlayerEffectEmitter --> PlayerController : State 진입
    PlayerEffectEmitter --> PlayerMotorData : 탈 수 있는 벽
```

| 때 | Prefab | 자리와 방향 |
| --- | --- | --- |
| `Health.Damaged` | `PlayerDamagedBurst` | 몸통 가운데 |
| `AgentAttackBox2D.TargetHit` | `PlayerHitImpact` | 맞은 대상마다 맞은 자리. 때린 방향으로 돌린다 |
| `WallJumpState` 진입 | `PlayerWallJumpDust` | 발 옆에서 찾은 벽. 오른쪽 벽이면 좌우를 뒤집는다 |

- 벽 점프는 벽에서 떨어진 직후에도 되므로, 먼지는 Player의 자리가 아니라 등 뒤로 찾은 벽에 띄운다. 발 옆에 벽이 없으면 띄우지 않는다.

### 피격 연출

Player가 맞으면 게임이 잠깐 멈추고 화면이 흔들리며 몸에서 파열이 터진다. 이어서 무적이 끝날 때까지 몸이 깜빡인다. 네 클래스가 `Health.Damaged`를 각자 구독하므로 서로를 알지 못한다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    PlayerHitFeedback --> Health : 피해 알림
    PlayerEffectEmitter --> Health : 피해 알림
    AgentDamageFlash --> Health : 피해 알림
    PlayerInvulnerabilityBlink --> Health : 피해 알림, 무적 여부
```

| 클래스 | 역할 |
| --- | --- |
| `PlayerHitFeedback` | 맞으면 히트 스톱(0.12초)과 화면 흔들림을 건다. 적을 맞혔을 때의 히트 스톱과 흔들림도 맡는다. 수치는 `HitFeedbackSettings`에 있다. |
| `PlayerEffectEmitter` | 몸통 Collider의 가운데에 `PlayerDamagedBurst`를 띄운다. 적중과 벽 점프의 이펙트도 맡는다. [이펙트](#이펙트) |
| `AgentDamageFlash` | 몸을 0.12초 동안 붉게 바꾼다. 몬스터와 보스도 함께 쓴다. |
| `PlayerInvulnerabilityBlink` | `Health.IsHitInvulnerable`인 동안 0.08초마다 몸을 흐리게 했다가 되돌린다. `AgentDamageFlash`가 색을 되돌린 뒤에 불투명도를 정하도록 `LateUpdate`에서 바꾼다. |

- 쓰러지는 피해에서도 히트 스톱, 흔들림, 파열이 나온 뒤 사망 모션이 이어진다. 붉은색과 깜빡임은 나오지 않는다.
- 효과와 깜빡임은 게임 시간으로 움직인다. 히트 스톱 동안에는 파열의 첫 장면이 멈춰 보이고, 무적이 끝나는 때와 깜빡임이 끝나는 때가 같다.
- 대사제의 바닥 불처럼 무적이 끝날 때마다 다시 맞는 공격에도 똑같이 적용한다.

## 일반 몬스터

하나의 `MonsterController`가 Player 연결·감지 갱신·State 실행·공격 종료 신호·실행 SO 해제를 맡는다. 이동 방식의 차이는 지상·비행 Setup이 정한다. Setup은 `Awake`에서 `Prepare`로 부품을 확보하고 `Start`에서 `Build`로 Factory를 호출한다.

**공통:** Setup의 상속은 [공통 실행](#공통-실행) 그림에 있다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    MonsterController --> IMonsterTarget : State 실행 전 감지 갱신
    MonsterController --> MonsterSetup : 초기화와 물리 실행 호출
```

**지상 Setup:** `GroundedMonsterMovementHandler2D`는 Player와 같은 `GroundedMovementHandler2D`를 상속한다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    GroundedMonsterSetup --> GroundedMonsterStateFactory : 상태 구성
    GroundedMonsterSetup --> GroundedMonsterTargetHandler : 높이 조건
    GroundedMonsterSetup --> GroundedMonsterMovementHandler2D : 이동 조립
    GroundedMonsterMovementHandler2D --> LedgeDetector : 앞 바닥 확인
    GroundedMonsterMovementHandler2D --> WallDetector : 앞 벽 확인
```

**비행 Setup**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    FlyingMonsterSetup --> FlyingMonsterStateFactory : 상태 구성
    FlyingMonsterSetup --> FlyingMonsterTargetHandler : 거리·시야
    FlyingMonsterSetup --> FlyingMovementHandler2D : 이동 조립
    FlyingMonsterSetup --> FlyingMonsterImpactHandler : 전환 후 넉백
```

| 항목 | 지상 (Goblin·Skeleton) | 비행 (Flying Eye) |
| --- | --- | --- |
| Prefab 기반 | `BasicMonster` | `BasicFlyingMonster` |
| 감지 | `GroundedMonsterTargetHandler`가 거리·시야에 Collider 하단 높이 차이를 더해 검사하고 수평 거리 `DeltaX`를 제공한다. | `FlyingMonsterTargetHandler`가 거리·시야와 대상 Collider를 제공한다. |
| 복귀 기준 | 최초 X 좌표 | 최초 XY 좌표. 순찰 목적지는 원형 영역에서 고른다. |
| 추적 정지 | 장착 공격 하나라도 수평 사거리 안이면 멈춘다. | 장착 공격 중 최단 사거리까지 접근한다. |
| 이동 제한 | `GroundedMonsterMovementHandler2D`가 앞에 디딜 바닥이 없거나 벽이 있으면 방향만 돌리고 멈춘다. 순찰·추적·복귀·배후 접근·돌진이 모두 이 이동을 쓴다. | 없음 |
| 물리 갱신 | 물리 주기에 Setup을 통해 접지를 갱신한다. | 넉백 요청이 있으면 공격·후퇴 갱신을 건너뛰고 State 전환 후 넉백을 적용한다. |
| 공격 종료 | `GroundedMonsterAttackEndTransition`: 배후 준비 중 대상을 잃으면 상실 대기, 정상 종료 후 대상이 없으면 복귀, 유효하면 재공격 또는 추적 | `FlyingMonsterAttackEndTransition`: 후퇴형 공격은 후퇴 후 추적, 그 밖은 추적, 대상을 잃었으면 상실 대기 |

`IMonsterTarget`은 대상 갱신과 유효성의 공통 계약이고, 공용 `MonsterTargetHandler`가 생존·거리·시야와 [도착 후 감지 유예](../../Map/Fixed_Map/Architecture/Fixed_Map_Scene_Loading_Architecture.md)를 확인한다. 사망·피격 우선순위와 순찰·대기·복귀 중 재인식 → 추적 등록은 `MonsterTransitionRules`에서 한 번 정의하고, 대기 타이머는 `MonsterWaitState`가 공유한다. 지상 순찰과 복귀는 `GroundedMonsterWalkState`를 상속해 목적지만 정하고, 걷기와 도착 판정은 부모가 맡는다. 길이 끊기면 그 자리를 도착으로 본다. 추적은 끊긴 자리에서 대상을 바라보며 기다리고, 배후 접근은 실패로 끝나 다음 행동을 다시 고른다. Hit 종료와 공격 종료 전이는 각 Factory가 정한다. 지상 Factory는 두 종료 뒤의 다음 State를 `ResolveNextCombatState` 하나로 고른다.

### 행동 전이

각 Factory는 사망 → 피격 → 일반 행동 순서로 평가하도록 등록한다. 아래 그림은 일반 행동만 나타낸다. 지상 행동 SO의 `KeepsAttackingWhenHit`를 켜면 공격 State에만 피격 전이를 등록하지 않는다. 흑기사가 쓰며, 사망 전이는 그대로 둔다.

**대상 인식과 복귀:** 지상과 비행이 같다. 첫 State는 순찰 대기다. 묶음 안의 어느 State에서든 대상을 인식하면 추적하고, 대기 종료와 겹쳐도 추적이 우선한다.

```mermaid
stateDiagram-v2
    direction LR
    state "추적" as Chase
    state "대상 없음" as NoTarget {
        direction LR
        state "대상 상실 대기" as LostWait
        state "복귀" as ReturnHome
        state "순찰" as Patrol
        state "순찰 대기" as PatrolWait
        LostWait --> ReturnHome : 대기 만료
        ReturnHome --> Patrol : 복귀 지점 도착
        Patrol --> PatrolWait : 목적지 도착
        PatrolWait --> Patrol : 대기 만료
    }
    Chase --> LostWait : 대상 상실
    NoTarget --> Chase : 대상 인식
```

**지상 공격:** 공격이 끝났을 때 다음 공격을 바로 예약할 수 있으면 추적을 거치지 않고 이어서 공격한다. 피격이 끝난 뒤에도 같은 기준으로 공격·추적·복귀를 고른다.

```mermaid
stateDiagram-v2
    direction LR
    state "추적" as Chase
    state "공격" as Attack
    state "복귀" as ReturnHome
    state "대상 상실 대기" as LostWait
    Chase --> Attack : 공격 예약
    Attack --> Chase : 종료, 대상 있음
    Attack --> ReturnHome : 종료, 대상 없음
    Attack --> LostWait : 배후 접근 중 상실
```

**비행 공격:** 후퇴 여부는 장착 공격마다 정한다. 피격이 끝나면 대상이 있을 때 추적, 없을 때 복귀로 간다.

```mermaid
stateDiagram-v2
    direction LR
    state "추적" as Chase
    state "공격" as Attack
    state "후퇴" as Retreat
    state "대상 상실 대기" as LostWait
    Chase --> Attack : 공격 예약
    Attack --> Chase : 종료
    Attack --> Retreat : 후퇴형 공격 종료
    Retreat --> Chase : 후퇴 완료
    Attack --> LostWait : 종료, 대상 없음
    Retreat --> LostWait : 대상 상실
```

[MonsterController](../../../Assets/Scripts/FSM/Monster/Controller/MonsterController.cs) · [몬스터 전이 등록](../../../Assets/Scripts/FSM/Monster/StateControl/MonsterTransitionRules.cs) · [지상 Setup](../../../Assets/Scripts/FSM/Monster/Grounded/Controller/GroundedMonsterSetup.cs) · [비행 Setup](../../../Assets/Scripts/FSM/Monster/Flying/Controller/FlyingMonsterSetup.cs)

## 보스

**조립과 실행**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossController --> BossCombatSetup : Prefab의 구성 컴포넌트
    BossController --> BossCombatRuntime : 조립 결과로 FSM 실행
    BossController --> BossEngagement : 교전 갱신
    BossController --> BossAttackHandler : 전이 평가 전 패턴 갱신
```

**지상 보스 조립**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    GroundedBossCombatSetup --> BossEncounter : 몸통 Collider 연결
    GroundedBossCombatSetup --> GroundedBossAttackContext : 지상 공격 부품 주입
    GroundedBossCombatSetup --> BossStateData : 공격과 그로기 조건 주입
```

**걷지 않는 보스 조립**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    StationaryBossCombatSetup --> BossEncounter : 몸통 Collider 연결
    StationaryBossCombatSetup --> BossAttackContext : 공통 공격 부품과 돌아서기 주입
    StationaryBossCombatSetup --> BossStateData : 공격·그로기 조건 주입
    StationaryBossCombatSetup --> BossWarpMotor2D : 이동 정지 연결
```

**고정된 보스 조립**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    RootedBossCombatSetup --> BossAttackContext : 공통 공격 부품 주입
    RootedBossCombatSetup --> BossStateData : 공격·그로기 조건 주입
```

**부위별 피격**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossHitPart ..|> IDamageable
    BossHitPart --> Health : 본체에 피해 전달
```

**모션 값 전달**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentAnimator <|-- BossAnimator
    BossAnimator <|-- GroundedBossAnimator
    BossAnimator <|-- TwoHandedBossAnimator
    AgentAnimationDataSO <|-- BossAnimationDataSO
    BossAnimationDataSO <|-- GroundedBossAnimationDataSO
    BossAnimationDataSO <|-- TwoHandedBossAnimationDataSO
```

**등장**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossEntranceMotion --> BossAnimator : 등장 모션 시작
    BossEntranceMotion --> Health : 등장 동안 무적
    BossEntranceMotion --> BossEngagement : 등장 시작 구독
    BossEntranceTurn --> BossEngagement : 등장 시작 구독
    BossEntranceTurn --> BossEncounter : Player 위치
    BossEntranceTurn --> BossWarpMotor2D : 돌아서기
```

**첫 만남의 카메라 연출**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossEngagement --> BossEntranceShot : 처음 만난 보스면 재생 요청
    BossEntranceShot --> WorldState : 만난 기록 확인과 추가
    BossEntranceShot --> CameraFocusShot : 조작 정지와 카메라 이동
```

`BossEngagement`는 시점 네 개를 나눠 알린다. `BossEntranceShot`이 없거나 이미 만난 보스면 앞의 세 개가 동시에 일어난다.

| 시점 | 신호 | 받는 쪽 | 대사제의 첫 만남 | 잿불 악마의 첫 만남 |
| --- | --- | --- | --- | --- |
| 구역 잠금 | `IsEngaged` | 장벽과 닫히는 소리, 카메라 경계, 전투 배경음 | 0초. 조작을 멈추고 카메라가 보스에게 간다 | 0초. 같다 |
| 등장 시작 | `IsEntering`, 처음 한 번 `EntranceStarted` | 등장 모션, 등장음 | 0.9초. 카메라가 도착한 때 | 0.9초. 웅크리기 시작한 때 |
| 이름 공개 | 처음 한 번 `Revealed` | 체력 바, 이름 자막 | 3.5초. 변신이 끝난 때 | 1.5초. 울부짖기 시작한 때 |
| 전투 준비 | `IsReady` | FSM의 공격과 걷기 | 6초. 조작이 풀리고 0.5초 뒤 | 4.9초. 조작이 풀리고 0.5초 뒤 |

**패턴 사이의 걷기**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossStateFactory --> BossApproachState : 부품이 있을 때만 등록
    BossApproachState --> BossApproach : 속도와 거리 값
    BossApproachState --> BossEncounter : Player 위치
    BossApproachState --> GroundedMotor2D : 이동
    BossApproachState --> GroundedBossAnimator : 걷기 모션
```

**공중에서 그로기와 사망**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossFloorDescent --> BossController : 그로기와 사망 확인
    BossFloorDescent --> BossWarpMotor2D : 바닥까지 하강
```

**페이즈 전환**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossPhaseClips --> BossController : 상태 변경 구독
    BossPhaseClips --> AnimatorOverrideController : 2페이즈 클립 적용
```

**그로기 연출**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossStaggerFeedback --> BossController : 상태 변경 구독
    BossStaggerFeedback --> HitFeedbackSettings : 충격 강도
```

**페이즈 전환 연출**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossPhaseChangeFeedback --> HitFeedbackSettings : 흔들림 강도
    BossPhaseChangeFeedback --> BossController : 상태 변경 구독
    BossPhaseShot --> BossController : 상태 변경 구독
    BossPhaseShot --> BossEngagement : 교전 중인지 확인
    BossPhaseShot --> CameraFocusShot : 조작 정지와 카메라 이동
```

**State 구성과 공격**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossStateFactory --> BossStateData : 진입 조건 평가
    BossStateFactory --> BossEngagement : 준비 완료 확인
    BossStateFactory --> BossStaggerState : 체력 기반 그로기
    BossStateFactory --> BossPhaseChangeState : 그로기 뒤 페이즈 전환
    BossStateFactory --> BossAttackState : 공격 실행 상태
    BossAttackState --> BossAttackHandler : 물리 실행·Cue 전달
    BossAttackHandler --> BossAttackSO : 공격 장착·실행
```

**구독과 연출**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossArenaBarriers --> BossArenaLock : 잠금 구독
    BossArenaCamera --> BossArenaLock : 잠금 구독
    BossArenaBgm --> BossArenaLock : 잠금 구독
    BossArenaLock --> BossEngagement : 교전 상태 구독
    AgentDamageFlash --> Health : 피해 알림 구독
```

| 클래스 | 역할 |
| --- | --- |
| `BossController` · `BossCombatRuntime` | 교전 갱신 → 패턴 취소 판단 → FSM 전이 순서로 실행한다. 대상 교체·비활성화 때 교전과 예약을 정리한다. |
| `BossEngagement` | 교전 상태를 관리하고 구역 잠금, 등장 시작, 이름 공개, 전투 준비의 시점을 알린다. 시간은 게임 시간 기준이다. |
| `GroundedBossCombatSetup` · `GroundedBossAttackContext` | 지상 Motor·접지·Collider·Animator·공격을 연결하고 그로기 설정을 Factory에 전달한다. 공격 Context는 재사용 지상 전략에 이동·타격 부품과 공중 모션 콜백을 준다. |
| `BossEncounter` · `AgentDamageFlash` | Scene의 `BossArena.Bounds`가 전투 구역을, `EngageInset`이 교전 시작 경계를 안으로 당기는 거리를 제공한다. `BossEncounter`가 Player의 생존·구역 진입과 도약 목표의 가로 경계를 판정한다. `AgentDamageFlash`는 비치명 피해의 색상 연출을 맡는다. |
| `BossAttackHandler` | 패턴 단계의 예약·실행과 전이 전 취소 판단을 맡는다. [보스 공격](Attack_Strategy_Architecture.md#보스-공격) |
| `BossStateFactory` · `BossStateData` | 사망 → 그로기 → 일반 행동 순으로 전이를 평가한다. 보스별 Setup이 공격 시작 조건과 바닥에 있는지를 따로 넘긴다. 페이즈가 있는 보스만 전환 State를 등록한다. |
| `StationaryBossCombatSetup` · `BossWarpMotor2D` | 걷지 않는 보스의 부품을 연결한다. 접지를 확인하지 않고 Animator가 `Idle`이면 공격을 시작할 수 있다. Motor는 몸을 멈추고, Player 쪽을 보게 하고, 정한 자리로 바로 옮기고, 바닥까지 내린다. 바닥 높이는 맵에 놓인 자리다. 사라진 동안에는 몸통 판정을 끈다. |
| `RootedBossCombatSetup` | 한자리에 고정되어 돌아서지 않는 보스(거인)의 부품을 연결한다. Motor와 몸통 Collider가 없고, 손의 타격은 `AgentAttackBox2D`로 판정한다. 공격은 Animator가 `Idle`일 때만 시작한다. |
| `BossHitPart` | 몸의 한 부위가 받은 피해를 본체 `Health`에 넘긴다. 부위의 위치와 맞을 수 있는 때는 클립이 Collider로 정한다. |
| `AnimationShakeRelay` | 클립의 `Shake` Event가 고른 번호의 화면 흔들림을 재생한다. 거인의 손 짚기와 벼락, 폭발, 번개 내려찍기, 심장 방전, 잿불 악마의 등장에 쓴다. |
| `BossAnimator` · `BossAnimationDataSO` | 모든 보스가 쓰는 등장(`IsEntered`), 공격, 공격 안의 단계(`AttackStep`) 모션 값과 `Idle` 복귀 확인을 맡는다. 걷지 않는 보스는 이 클래스를 그대로 붙인다. 파라미터 이름은 데이터 SO에서 읽는다. |
| `GroundedBossAnimator` | 지상 보스의 걷기·도약·착지 모션 값을 더한다. |
| `TwoHandedBossAnimator` · `TwoHandedBossAnimationDataSO` | 두 손을 나눠 쓰는 보스(거인)가 오른손으로 치는지(`IsRightHand`)를 더한다. |
| `BossApproach` | 걷는 속도, 걷기 시작하는 거리, 멈추는 거리를 담는다. 이 부품이 있는 보스만 걷는다. |
| `BossApproachState` | 시작할 수 있는 패턴이 없는 동안 Player 쪽으로 걷는다. |
| `BossEntranceShot` | 처음 만난 보스인지 월드 상태 기록으로 확인하고, `CameraFocusShot`으로 비추며 등장시킨다. 등장 시작, 이름 공개, 전투 준비의 시점을 돌려준다. 카메라로 비출 보스의 Prefab에만 붙인다. |
| `BossEntranceMotion` | 등장이 시작되면 등장 모션을 켜고 `Idle`에 이를 때까지 무적을 유지한다. 등장 전 모습이 있는 보스에만 붙인다. |
| `BossEntranceTurn` | 등장 모션이 몸을 가린 동안 Player 쪽으로 돌아선다. 등장 모션에 돌아서는 그림이 없는 대사제에만 붙인다. |
| `BossPhaseClips` | 전환이 시작되면 Animator의 클립 묶음을 2페이즈로 바꾼다. 이 컴포넌트가 붙은 보스만 페이즈가 바뀐다. |
| `BossStaggerFeedback` | 그로기 진입의 충격과 머리 위 표시를 맡는다. 네 보스가 함께 쓴다. |
| `BossPhaseChangeFeedback` | 전환 모션에서 힘이 터지는 순간의 소리와 화면 흔들림을 맡는다. |
| `BossPhaseShot` | 페이즈가 바뀌는 동안 `CameraFocusShot`으로 보스를 비춘다. 카메라로 비출 보스의 Prefab에만 붙인다. |
| `BossFloorDescent` | 공중에서 그로기에 들어가거나 쓰러진 보스를 바닥까지 내린다. 공중에 뜨는 보스에만 붙인다. |

### 지상 보스 행동

살아 있는 Player의 위치가 전투 구역 안에 있고 몸통의 좌우 끝이 모두 교전 시작 경계 안에 들어오면 교전을 시작한다. 경계는 기본으로 구역 양 끝이며 `EngageInset`만큼 안으로 당긴다. [장벽과 카메라](../../Map/Fixed_Map/Architecture/Fixed_Map_Scene_Loading_Architecture.md)가 전환되는 동안 보스는 `Idle`에서 `Preparation Time`만큼 대기한다. Player의 조작은 유지한다.

그로기는 공격 중이거나 공중에 있어도 조건을 충족하는 즉시 시작한다. 그 밖에는 공격 단계가 끝나면 `Idle`에서 접지와 Animator 재진입을 기다린다. 남은 연계는 기존 순서대로 실행한다. 패턴을 마치면 회복 후(잿불 악마 1.2초, 왕 1.3초) 수평 거리로 다시 선택한다. 잿불 악마는 회복하는 동안 걸어서, 그 뒤에는 JumpAttack으로 접근하고, 원거리에서는 불덩이를 던지거나 BounceAttack으로 횡단한다. 준비 도약과 반복 착지는 한 공격 단계다. 사망·비활성화 시 `GroundedMotor2D`가 수평 이동을 멈춘다.

```mermaid
stateDiagram-v2
    direction LR
    state "생존" as Alive {
        direction LR
        [*] --> Idle
        Idle --> Attack : 공격 예약
        Attack --> Idle : 단계 종료
        Idle --> Stagger : 그로기 조건
        Attack --> Stagger : 그로기 조건
        Stagger --> Idle : 그로기 종료
    }
    Alive --> Death : 사망
```

`BossApproach`가 붙은 보스는 `Idle`에서 걷기로도 나간다. 잿불 악마와 왕이 쓴다.

```mermaid
stateDiagram-v2
    direction LR
    Idle --> Approach : 시작할 패턴이 없고 Player가 멀다
    Approach --> Idle : 도착했거나 시작할 패턴이 있다
    Approach --> Stagger : 그로기 조건
```

걷는 동안에는 공격을 시작하지 않는다. 회복이 끝나 시작할 패턴이 생기면 `Idle`로 돌아온 다음 공격한다. 회복이 끝났어도 그 거리에서 쓸 패턴이 없으면 계속 걷는다. 연계가 남아 있으면 걷지 않는다. 걷기 시작하는 거리는 근거리 상한을 넘기지 않아야 하며, 더 길면 공격도 걷기도 하지 않는 구간이 생긴다.

| 보스 | 속도 | 걷기 시작 | 멈춤 | 공통 회복 |
| --- | --- | --- | --- | --- |
| 잿불 악마 | 2.5 | 4.8 초과 | 3.8 | 1.2초 |
| 왕 | 3.1 | 4.5 초과 | 3.5 | 1.3초 |

| 전이 | 조건 |
| --- | --- |
| 공격 예약 | 교전 준비가 끝나고 공격 시작 조건을 충족해 다음 단계를 예약했다. |
| 단계 종료 | 공격 단계를 완료했거나 패턴이 취소됐다. |
| 그로기 조건 | 교전 준비가 끝났고, 체력이 설정 비율 이하이며, 아직 그로기에 들어간 적이 없다. 하던 공격과 높이는 보지 않는다. |
| 그로기 종료 | 바닥에서 지정 시간이 지났거나 교전이 끝났다. |

- 모든 생존 State에서 사망 전이를 먼저 평가한다. `BossStaggerState`는 `HitState` 키로 등록한다. 준비가 끝난 교전에서 현재 체력이 설정 비율 이하이면 새 공격보다 그로기를 우선한다. 진입 시 하던 공격과 남은 연계를 끊고 이동을 멈춘다. 공중이면 떨어지는 동안 종료 시각을 미뤄, 바닥에 닿은 때부터 지정 시간을 채운다. 같은 개체는 재활성화해도 두 번 발동하지 않는다.
- `BossStaggerFeedback`은 `BossController.StateChanged`의 `HitState` 진입에 충격음·히트 스톱·흔들림·몸통 입자를 맞춘다. 머리 위 입자는 그로기 동안 게임 시간으로 움직이며 상태 종료와 비활성화에 모두 지운다. `HitFeedbackSettings`에서 강도를 조절한다. `HitStopService`는 같은 배속의 요청이 겹치면 실제 시간 기준 더 늦은 종료 시각을 유지한다.
- 사망 모션이 끝나면 `BossController.OnDeathFinished()`가 `DeathFinished`를 알린 뒤 보스를 제거한다.
- `BossCombatSetup`에서 Health Threshold Percent(0~100, 기본 50)와 Stagger Duration(초, 기본 1)을 설정한다. Hit 클립 종료 후에도 설정 시간이 남으면 마지막 자세를 유지한다. 추가 피해는 종료 시각을 바꾸지 않는다.
- 정상 종료 시 공통 회복을 다시 시작한다. 이때 State는 바로 `Idle`이 되고, Animator는 일어나는 모션(`Recover`, 0.46초)을 거쳐 `Idle`로 돌아간다. Animator가 `Idle`에 복귀하고 전이가 끝나야 다음 공격을 예약한다.
- 패턴 선택·단계 결과·Animation Event 처리는 [보스 공격](Attack_Strategy_Architecture.md#보스-공격)에 있다.

### 보스의 등장

대사제는 의식 모습으로 기다리다가 교전이 시작되면 정령으로 변하고, 왕은 왕좌에 앉아 있다가 일어나 돌아선다. 잿불 악마는 서 있다가 몸을 웅크린 뒤 울부짖는다. State는 등장 내내 `Idle`이고 모습은 Animator만 바꾼다. Animator가 `Idle`에 이르러야 공격을 예약하므로 등장 중에는 공격하지 않는다.

```mermaid
stateDiagram-v2
    direction LR
    state "Ritual<br>무적" as Ritual
    state "Change<br>무적" as Change
    [*] --> Ritual
    Ritual --> Change : 교전 시작, IsEntered
    Change --> Idle : 모션 종료
    Idle --> Death : 사망
```

잿불 악마는 `Wait` → `Entrance` → `Idle`로 순서가 같다. `Entrance` 클립은 포효 공격의 몸동작에서 불길과 공격 Event를 뺀 것이다. 울음소리와 화면 흔들림은 입을 벌리는 장의 Event가 내고, 재도전 때도 나온다. 등장 모션에 돌아서는 그림이 없으므로, 입구가 있는 왼쪽을 보도록 Prefab의 처음 방향을 정했다.

왕도 같은 순서이며 Animator의 상태 이름만 다르다. 사망은 무너짐과 쓰러짐 두 모션을 차례로 잇는다.

```mermaid
stateDiagram-v2
    direction LR
    state "Throne<br>무적" as Throne
    state "Rise<br>무적" as Rise
    state "Turn<br>무적" as Turn
    [*] --> Throne
    Throne --> Rise : 교전 시작, IsEntered
    Rise --> Turn : 모션 종료
    Turn --> Idle : 모션 종료
    Idle --> Kneel : 사망
    Kneel --> Collapse : 모션 종료
```

### 왕의 그로기

왕은 체력 50% 이하에서 한 번, 바닥에서 2.96초 동안 무릎을 꿇는다. `BossStaggerState`와 `BossStaggerFeedback`은 잿불 악마와 같고 모습만 Animator가 잇는다. 무너지는 모션은 사망과 함께 쓴다.

```mermaid
stateDiagram-v2
    direction LR
    state "Kneel<br>무너짐" as Kneel
    state "GroggyHold<br>버티기 반복" as Hold
    state "GroggyUp<br>일어남" as Up
    state "Idle, 걷기, 공격" as Idle
    Idle --> Kneel : 그로기 시작, IsHit
    Kneel --> Hold : 모션 종료
    Hold --> Up : 그로기 종료
    Up --> Idle : 모션 종료
```

- 무너지는 도중에 처치하면 그 모션을 마치고 쓰러지고, 버티는 중에 처치하면 바로 쓰러진다. 이미 꿇은 왕이 다시 서지 않는다.
- 일어나는 0.67초 동안 State는 `Idle`이거나 접근이다. Animator가 `Idle`에 돌아와야 공격을 예약하고 걷기 시작한다.

### 거인의 그로기

거인은 체력 50% 이하에서 한 번, 2.81초 동안 무너진다. 코드는 왕과 같고, 모습과 맞을 수 있는 곳은 클립이 정한다.

```mermaid
stateDiagram-v2
    direction LR
    state "GroggyDown<br>무너짐" as Down
    state "GroggyHold<br>버티기 반복" as Hold
    state "GroggyUp<br>일어남" as Up
    state "Idle, 공격" as Idle
    Idle --> Down : 그로기 시작, IsHit
    Down --> Hold : 모션 종료
    Hold --> Up : 그로기 종료
    Up --> Idle : 모션 종료
```

- 무너지기 시작하면 두 손은 맞지 않고, 팔꿈치가 바닥에 닿는 순간부터 내려온 머리(`HeadHit`)만 맞는다. 고개를 들기 전에 머리의 판정을 끄고, `Idle`로 돌아오면 다시 손만 맞는다. 머리도 손과 같은 `BossHitPart`를 쓴다.
- 무너지는 모션은 서 있을 때의 사망과 함께 쓴다. 무너지는 도중에 처치하면 그 모션을 마치고, 버티거나 고개를 들기 전에 처치하면 바로 `Death`로 넘어간다.
- 일어나는 0.74초 동안 State는 `Idle`이다. Animator가 `Idle`에 돌아와야 다음 공격을 예약한다.

### 걷지 않는 보스의 그로기와 페이즈 전환

대사제는 체력 50% 이하에서 한 번 그로기에 들어간다. 공중이면 `BossFloorDescent`가 그로기 모습으로 바닥까지 내린다. 그로기는 바닥에서 3.2초이고, 끝나면 `BossPhaseChangeState`로 이어진다. 그 뒤에는 `Idle`로 돌아가 2페이즈 패턴만 쓴다.

```mermaid
stateDiagram-v2
    direction LR
    state "Stagger<br>BossStaggerState" as Stagger
    state "PhaseChange<br>공격 중지, 무적" as PhaseChange
    state "Idle, 공격" as Idle
    Idle --> Stagger : 그로기 조건
    Stagger --> PhaseChange : 바닥에서 3.2초 경과 또는 교전 종료
    PhaseChange --> Idle : Animator가 Idle로 복귀
```

- Animator는 그로기 동안 `Stagger`(1초)에 이어 `Groggy`를 반복한다. 그로기가 끝나면 `Recover` → `Rage` → `Idle`로 이어지고, 이 3.5초가 전환 State의 길이다. `Rage`는 불을 모으는 장과 타오르는 장을 되풀이해 늘렸다.
- 전환을 시작할 때 `BossAttackHandler.CurrentPhase`를 2페이즈로 바꾸고, `BossPhaseClips`가 클립 묶음을 바꾼다. 일어남과 전환 모션은 묶음에 넣지 않아 1페이즈 모습에서 불이 커진다.
- `BossPhaseChangeFeedback`은 전환을 시작하고 1.9초 뒤, `Rage`에서 불이 터지는 장에 맞춰 소리와 흔들림을 낸다.
- `BossPhaseShot`은 전환이 시작되면 조작을 멈추고 보스를 비춘다. 카메라가 가는 0.5초, 비추는 2.4초, 돌아오는 0.6초의 합을 전환 길이에 맞췄으므로, 클립 길이를 바꾸면 함께 고친다. 등장과 달리 싸울 때마다 나온다. 그로기 도중 Player가 죽어도 전환 State로 넘어가므로, 교전 중일 때만 비춘다.
- 페이즈 전환은 그로기 뒤에만 일어나므로 페이즈용 체력 기준을 따로 두지 않는다.

[BossController](../../../Assets/Scripts/FSM/Boss/Controller/BossController.cs) · [BossEncounter](../../../Assets/Scripts/FSM/Boss/Controller/BossEncounter.cs) · [BossEngagement](../../../Assets/Scripts/FSM/Boss/Controller/BossEngagement.cs) · [GroundedBossCombatSetup](../../../Assets/Scripts/FSM/Boss/Grounded/Controller/GroundedBossCombatSetup.cs) · [StationaryBossCombatSetup](../../../Assets/Scripts/FSM/Boss/Stationary/Controller/StationaryBossCombatSetup.cs) · [RootedBossCombatSetup](../../../Assets/Scripts/FSM/Boss/Rooted/Controller/RootedBossCombatSetup.cs) · [BossHitPart](../../../Assets/Scripts/FSM/Boss/Controller/BossHitPart.cs) · [AnimationShakeRelay](../../../Assets/Scripts/FSM/Agent/Handler/AnimationShakeRelay.cs) · [BossApproach](../../../Assets/Scripts/FSM/Boss/Grounded/Controller/BossApproach.cs) · [걷기](../../../Assets/Scripts/FSM/Boss/Grounded/StateControl/BossApproachState.cs) · [BossEntranceMotion](../../../Assets/Scripts/FSM/Boss/Controller/BossEntranceMotion.cs) · [BossEntranceShot](../../../Assets/Scripts/FSM/Boss/Controller/BossEntranceShot.cs) · [BossEntranceTurn](../../../Assets/Scripts/FSM/Boss/Stationary/Controller/BossEntranceTurn.cs) · [BossFloorDescent](../../../Assets/Scripts/FSM/Boss/Stationary/Controller/BossFloorDescent.cs) · [BossAnimator](../../../Assets/Scripts/FSM/Boss/Controller/BossAnimator.cs) · [TwoHandedBossAnimator](../../../Assets/Scripts/FSM/Boss/Rooted/Controller/TwoHandedBossAnimator.cs) · [BossPhaseClips](../../../Assets/Scripts/FSM/Boss/Controller/BossPhaseClips.cs) · [BossPhaseChangeFeedback](../../../Assets/Scripts/FSM/Boss/Controller/BossPhaseChangeFeedback.cs) · [BossPhaseShot](../../../Assets/Scripts/FSM/Boss/Controller/BossPhaseShot.cs) · [BossStaggerFeedback](../../../Assets/Scripts/FSM/Boss/Controller/BossStaggerFeedback.cs) · [그로기](../../../Assets/Scripts/FSM/Boss/StateControl/States/BossStaggerState.cs) · [페이즈 전환](../../../Assets/Scripts/FSM/Boss/StateControl/States/BossPhaseChangeState.cs) · [보스 Factory](../../../Assets/Scripts/FSM/Boss/StateControl/BossStateFactory.cs)

## 실행 기준 비교

| 항목 | Player | 지상 몬스터 | 비행 몬스터 | 보스 |
| --- | --- | --- | --- | --- |
| 부품 조립 | `Awake`의 `PlayerSetup.Build` | `Awake`의 `Prepare`, `Start`의 `Build` | `Awake`의 `Prepare`, `Start`의 `Build` | `Start`의 `BossCombatSetup.Build` |
| 전투 진입 | 입력·접지·스태미나 | 거리·시야·허용 높이 | 거리·시야 | 살아 있는 Player의 전투 구역 진입 |
| 사망 후 | Run 실패 | 개체 제거 | 개체 제거 | 개체 제거 |

공격 선택과 SO 수명은 [공격 전략과 SO](Attack_Strategy_Architecture.md)에 있다.

## 확장

| 추가할 것 | 할 일 |
| --- | --- |
| 같은 행동의 지상·비행 몬스터 | 기반 Prefab의 Variant를 만들고 SO·장착 공격·Animator Override를 바꾼다. [지상 Monster 제작](../ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md) |
| 새 State·전이 | State를 만들고 해당 Factory에 등록한다. 몬스터 공통 우선순위는 `MonsterTransitionRules`를 쓴다. [State 확장](../ProjectSkill/FSM_State_Extension_Guide.md) |
| 새 이동 방식의 Agent | `MonsterSetup` 또는 `BossCombatSetup` 파생과 Factory를 만들고 공용 Controller를 재사용한다. [Agent 제작](../ProjectSkill/FSM_Agent_Creation_Guide.md) |
| 첫 만남을 카메라로 비출 보스 | Prefab에 `CameraFocusShot`과 `BossEntranceShot`을 가진 자식을 두고 `BossEngagement`에 연결한다. 비추는 시간은 등장 모션 길이에 맞춘다. 코드는 고치지 않는다. |
| 페이즈 전환을 카메라로 비출 보스 | Prefab에 `CameraFocusShot`을 가진 자식을 두고 루트의 `BossPhaseShot`에 연결한다. 시간의 합은 전환 모션 길이에 맞춘다. 코드는 고치지 않는다. |
| 보스 페이즈 같은 전투 규칙 | 보스 Factory와 State에 추가한다. `BossController`는 고치지 않는다. |
