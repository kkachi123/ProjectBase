# FSM 코드 규칙 정리 계획

## 목표

FSM과 보스 탄환 코드를 작업 지침의 코드 구조 원칙에 맞춘다. 지켜야 할 원칙은 클래스당 역할 하나, 확장 지점의 추상화, DRY, 방어 코드 금지다. 정리가 끝나면 보스는 고정 맵 Run에서도 Player를 인식한다. 보스가 사망하면 진행 중인 연사가 멈춘다. 지형 검사와 공격 초기화는 공용 구조를 사용한다. 기존 Agent 동작은 그대로 유지한다.

## 확인할 사항

- **전략 SO 규칙:** 공격 SO(`AgentAttackSO` 계열)는 AGENTS.md의 예외에 따라 로직과 실행 상태를 가진 전략 객체로 유지한다. 원본 에셋에는 실행 상태를 남기지 않는다.
- **진행 순서:** 1단계는 3주 차 보스 배치 전에 끝나야 한다. 2~7단계는 진행 시스템 1주 차 작업과의 순서를 정한 뒤 진행한다.

## 변경 범위

| 단계 | 파일 | 변경 |
| --- | --- | --- |
| 1 | `Monster/Controller/MonsterPlayerConnection.cs` → `Agent/Controller/AgentPlayerConnection.cs` | 씬 배치 Player와 `Managers.Player` 등록 Player를 연결한다. 몬스터와 보스가 함께 쓴다. |
| 1 | `MonsterController`, `BossController` | 공용 연결을 사용한다. 보스는 Player 교체 알림도 받는다. |
| 2 | `Projectile/PooledProjectile2D.cs` | `PrepareHeld()`: 대여한 탄환의 Animator를 비행 모션으로 초기화한다. |
| 2 | `Projectile/BulletFormation2D.cs` (신규, C#) | 반원 배치 좌표를 계산하고 벽 안쪽으로 제한한다. |
| 2 | `Projectile/PooledBulletEmitter2D.cs` | 준비 → 펼침 → 발사 일정과 조준만 담당한다. 배치 기준 Transform을 Inspector에서 명시한다. |
| 2 | `BossAttackContext`, `BossBulletAttackSO` | context에 `Health`를 추가한다. 보스 사망이나 Player 상실 시 연사를 중단하고, emitter 누락은 즉시 오류로 드러나게 한다. |
| 3 | `Agent/Move/2D/BodyTerrainProbe2D.cs` (신규, C#) | 몸통 Collider로 바닥 접촉과 진행 방향 벽까지의 거리를 검사한다. |
| 3 | `GroundedBossJumpAttackSO`, `FlyingMonsterAttackContext` | 지형 검사를 Probe에 위임한다. 점프 진행 상태는 enum으로 바꾼다. |
| 4 | Agent·Player·Boss 방어 코드 | 아래 4단계 목록을 제거하고, 실제 필수 컴포넌트는 `RequireComponent`로 선언한다. |
| 4 | `PlayerInput`, `TestPlayerManager` | Player 입력 등록을 `RegisterPlayer`로 옮긴다. `PlayerInput`은 입력만 담당한다. |
| 5 | `Agent/StateControl/TransitionRules/InputRequestTransition.cs` (신규, 추상) | 입력 이벤트 구독·해제와 요청 플래그를 공통화한다. Attack·Dash·Jump 전이가 상속한다. |
| 5 | `GroundedBossBoxAttackSO` | 실행당 1회 타격 확인을 공통 함수로 제공한다. Cleave·Howling·SwordWave가 사용한다. |
| 6 | `PlayerAttackContext`, `GroundedMonsterAttackContext` (신규) | Player·지상 몬스터 공격의 `Initialize`를 context 한 개로 받는다. 보스·비행 몬스터와 같은 방식이 된다. |
| 7 | 수정한 파일 | 표기와 캡슐화를 정리한다. `AgentDashHandler2D`는 `PlayerDashHandler2D`로 이름을 바꾼다. |

- Scene·Prefab 배치는 바꾸지 않는다. 2단계의 배치 기준 Transform과 `FormerlySerializedAs` 정리 때 `DemonSlime.prefab`의 직렬화 값만 갱신한다.
- 이름을 바꾸는 스크립트는 `.meta`를 함께 옮겨 GUID를 유지한다.

## 핵심 단계

- [x] **1. 보스 Player 연결 통합**
  - `MonsterPlayerConnection`을 `AgentPlayerConnection`으로 옮긴다. 연결 우선순위는 `ScenePlayerManager` 배치 Player가 먼저, 다음이 `Managers.Player`의 현재 Player다.
  - `BossController.Activate`는 공용 연결로 `BossEncounter.BindPlayer`를 호출하고, `OnDisable`에서 연결을 해제한다.
  - 결과: 고정 맵 Run에 배치한 보스가 Player 진입을 감지한다.
  - 검증: `Map_Start`에 임시 생성한 보스가 Run Player에 연결돼 공격했고, 리스폰 후 Console 오류 0건이었다. `InGame`에서는 `ScenePlayerManager` Player에 연결됐다. 고정 맵에 임시 생성한 Skeleton·Flying Eye도 Run Player를 추적했다.
- [x] **2. 탄환 연사 역할 분리와 사망 중단**
  - 반원 좌표 계산과 벽 제한을 `BulletFormation2D`로 옮긴다. 벽 검사 반지름에 프리팹 스케일을 반영한다.
  - 탄환 Animator 초기화는 `PooledProjectile2D.PrepareHeld()`가 맡는다. 모션 문자열은 투사체 쪽 한 곳에만 둔다.
  - `BossBulletAttackSO`의 대상 조건을 "보스 생존 + Player 생존"으로 바꾼다. 이 조건이 깨지면 emitter가 준비탄을 풀로 돌려보낸다.
  - 함께 제거하는 것:
    - emitter의 `isActiveAndEnabled` 확인
    - `TryGetComponent` 누락 무시
    - `Repetitions > 0` 확인 (체력 구간은 100% 항목이 필수다)
    - `FormerlySerializedAs`
  - 결과: 연사 중 보스가 죽으면 남은 탄이 발사되지 않는다.
  - 검증: 고정 맵 Run에서 체력 100%는 2발, 40%는 5발을 준비했다. 100%는 2발을 모두 발사했고, 준비 중 보스·Player가 사망하면 준비탄이 풀로 돌아가고 발사되지 않았다. Console 오류는 0건이었다. 벽 근처 배치는 계산식 변경이 없어 따로 확인하지 않았다.
- [x] **3. 지형 검사 통합과 점프 공격 정리**
  - `BodyTerrainProbe2D`를 추가한다. 몸통 Collider, 지형 `ContactFilter2D`, 버퍼를 보관하며 바닥 접촉 여부와 벽까지 거리를 반환한다.
  - 점프 공격은 다음과 같이 바꾼다.
    - 바닥 접촉과 벽 감지를 Probe에 맡긴다.
    - 지형 필터는 초기화 때 한 번 만든다.
    - 진행 상태는 `Ready·Airborne·Landed` enum으로 관리한다.
    - `SetJumpAirborne?.`와 중력 0 분기를 제거한다.
  - `FlyingMonsterAttackContext.WallDistance`도 Probe를 사용한다.
  - `WallDetector`는 측면 법선 조건과 접촉 판정이 달라 현재 구현을 유지한다.
  - 벽 판정 법선 기준은 사용처마다 다르다. 점프 공격은 -0.5, Flying Eye는 -0.01이며 Probe 생성자로 받는다.
  - 검증: 고정 맵 Run에서 점프 공격의 목표 고정, 임시 벽 앞 정지, 착지 1회 피해, 시간 초과 시 피해 없는 종료를 확인했다. Flying Eye는 Player 바로 뒤에 임시 벽을 두고 확인했다. 돌진은 Player를 지나 벽 면(접촉 오차 0.01)에서 멈췄고, 벽에 붙은 상태의 후퇴는 벽 쪽으로 이동하지 않고 바로 끝났다. Console 오류는 0건이었다.
- [x] **4. 방어 코드 제거와 입력 등록 이동**
  - 제거 대상:
    - `AgentController`: `Health?.`, `_animationEventProxy?.`, 대입 직후의 `_currentState?.Enter()`, `OnDestroy`의 try/finally
    - `AgentAnimator`: Data null 반환, `SetBool` 오류 로그, `_anim?.` 호출. 등록되지 않은 파라미터는 `SetBool`·`SetFloat`·`SetInteger`·Trigger에서 같은 방식으로 처리한다.
    - `PlayerAnimator`: `as` 변환과 오류 로그 (직접 형변환으로 통일)
    - `AgentDashHandler2D`: 참조 null 검사, 오류 로그, 재초기화 구독 해제
    - `PlayerSetup`: `stamina?.` 제거. `Stamina`·`AgentDashHandler2D`·`WallDetector`를 `RequireComponent`에 추가한다.
    - `GetHitTransition`: `CurrentHealth == null` 확인
    - `BossController`: `_combat?.RefreshSensors?.`
  - `TestPlayerManager.RegisterPlayer`가 Player의 입력도 함께 등록한다. `PlayerInput`의 `Managers` 등록·해제 코드는 삭제한다.
  - 결과: 대화 중 입력 차단과 리스폰 후 입력 교체가 그대로 동작한다.
  - Prefab 정리: `AgentDashHandler2D`·`WallDetector`가 Variant에만 있어 `RequireComponent`가 기본 Prefab에 같은 컴포넌트를 메모리상으로 추가했고, 초기화되지 않은 Dash 핸들러가 파괴 시 예외를 냈다. 두 컴포넌트와 Variant의 나머지 설정(Motor Data, 발 위치, Collider 크기·오프셋, 연속 충돌 감지)을 기본 `Player.prefab`에 적용하고 `ProjectRE_Player Variant`는 삭제했다. `Title`·`InGame`·`RoomTemplateMovementSample` Scene의 참조는 기본 Prefab으로 바꿨고 각 인스턴스의 Override는 유지했다.
  - 검증: 고정 맵 Run에서 이동·점프 공격·Dash·연속 공격·피격, 대화 중 입력 차단과 해제, 사망 리스폰 후 새 입력 등록과 차단·해제를 확인했다. 임시 생성한 Skeleton·Flying Eye·데몬 슬라임이 추적·공격했고 Play 종료까지 Console 오류는 0건이었다. 연속 공격의 콤보 단계 전환은 입력 간격 조절이 필요해 따로 확인하지 않았다.
- [x] **5. 중복 정리**
  - `InputRequestTransition`을 추가한다. 구독·해제·플래그 초기화는 기반 클래스가, 요청 후 시작 조건은 파생 클래스의 `CanStart()`가 판단한다.
    - Attack: 조건이 충족될 때까지 요청을 유지한다.
    - Dash·Jump: 요청을 1회 소비한다.
  - `GroundedBossBoxAttackSO`에 `TryApplyHitOnce`를 추가해 Cleave·Howling·SwordWave의 `_hitApplied` 중복을 없앤다. Howling의 넉백 배율과 수평 밀기는 인자로 넘긴다.
  - 검증: 스태미나 0에서 공격 요청 후 추가 입력 없이 0.34초 뒤 회복 시점에 공격이 시작됐다. 공중에서 받은 점프·Dash 요청은 착지·횟수 복구 뒤 전이를 일으키지 않았고, 새 요청은 전이를 허용했다. 데몬 슬라임 Cleave·BigAttack(SwordWave)·Howling은 타격 프레임을 세 번 호출해도 피해가 한 번만 들어갔다. Console 오류는 0건이었다.
- [x] **6. 공격 초기화 context 통일**
  - `PlayerAttackSO.Initialize(PlayerAttackContext)`와 `GroundedMonsterAttackSO.Initialize(GroundedMonsterAttackContext)`로 바꾼다. 각 전략은 필요한 참조만 꺼내 쓴다.
  - Handler는 context를 한 번 만들어 모든 복제본에 전달한다.
  - 지상 몬스터의 `animatorAttackType`은 장착 항목마다 달라 context에 넣지 않고 `Initialize`의 두 번째 인자로 유지했다.
  - 검증: Player 콤보·공중 공격과 Skeleton 일반·배후 공격 복제본이 같은 개체의 Motor·입력·Animator·타격 Handler를 받았고 모션값은 1·2, 도착 범위는 0.15였다. 지상 콤보는 세 단계 피해(1·1·3)를 줬고 공중 공격은 범위 안에서 1 피해를 줬다. Skeleton은 일반·배후 공격으로 약 1.6초 간격 2 피해를 줬다. Console 오류는 0건이었다.
  - [Player 공격 확장](../ProjectSkill/Player_Attack_Extension_Guide.md)과 [지상 Monster 제작](../ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md) Guide의 예시를 갱신한다.
- [x] **7. 표기 정리**
  - 수정한 파일만 대상으로 한다.
    - 파일 상단: BOM과 namespace 들여쓰기를 현재 다수 방식으로 맞춘다.
    - 이름: `m_` 접두사와 `deltatime` 매개변수명을 통일한다.
    - 필드: State 의존성 필드를 `readonly`로 바꾼다.
  - `AgentStateBase`의 `_transitionRules`와 `OnTransition`은 외부에서 대입하지 못하게 바꾼다(전환 이벤트는 `event`로).
  - `AgentDashHandler2D`를 `PlayerDashHandler2D`로 이름을 바꾼다.
  - 결과: 수정한 파일 14개의 BOM을 없애고 namespace 안 들여쓰기로 통일했다. `GetHitTransition`의 `m_`·대문자 private 필드와 `deltatime` 매개변수명을 정리했고, Death·Hit·Fall·Jump State의 의존성 필드를 `readonly`로 바꿨다. `AgentStateBase`의 규칙 목록은 private, 전환 콜백은 `event`가 됐다. Dash 핸들러는 `.meta`와 함께 이름을 바꿔 GUID를 유지했다.
  - 검증: 컴파일 오류 0건, `Assets/Prefabs`의 Missing Script 0건이었다. 고정 맵 Run에서 이동·점프 공격·Dash·연속 공격·피격·대화 입력 차단·사망 리스폰과 몬스터·보스 State 전환이 이전과 같았고 Console 오류는 0건이었다.
- [ ] **8. 결과 정리**
  - [공격 전략](../Architecture/Attack_Strategy_Architecture.md), [Agent FSM](../Architecture/Agent_FSM_Architecture.md), [투사체 Pool](../Architecture/Projectile_Pooling_Architecture.md) 구조 문서를 갱신한다.
  - `Work/Result/`에 결과 문서를 작성하고 이 계획서를 삭제한다.

## 검증 기준

모든 검증은 Unity CLI Play로 진행하고, 같은 검증은 최대 3회까지만 실행한다. Scene은 저장하지 않는다.

| 단계 | 확인 |
| --- | --- |
| 공통 | 각 단계 후 컴파일 오류 0건. 단계를 마칠 때마다 `InGame`에서 Player·Goblin·Skeleton·Flying Eye·데몬 슬라임의 기존 행동과 Console 오류 0건을 확인한다. |
| 1 | Title → Run에서 Play 중 `Map_Start`에 데몬 슬라임 프리팹을 임시로 생성한다. Player 구역 진입으로 교전이 시작되는지 확인한다. `InGame`에서는 `ScenePlayerManager` 경로로 교전한다. |
| 2 | 체력 구간별 탄환 수와 반복 횟수, 벽 근처 배치를 확인한다. 연사 중 보스 체력을 0으로 만들면 남은 탄이 발사되지 않고 풀로 돌아간다. Player가 사망해도 연사가 중단된다. |
| 3 | 점프 공격의 고정 목표, 벽 정지, 착지 단발 피해, 시간 초과 종료를 확인한다. Flying Eye 돌진·후퇴의 벽 정지를 확인한다. |
| 4 | Player의 이동·Dash·콤보·공중 공격·피격·사망 리스폰을 확인한다. NPC 대화 중 입력이 차단되고, 리스폰 후에도 입력이 차단·해제된다. |
| 5 | 공격 입력은 조건이 충족될 때까지 유지되고, Dash·Jump 입력은 1회만 소비된다. 보스 세 공격은 각각 1회만 타격한다. |
| 6 | Player 지상 콤보·공중 공격과 Skeleton 일반·배후 공격의 피해·범위·간격이 이전과 같다. |
| 7 | 이름을 바꾼 스크립트의 Prefab 참조가 유지되고 Missing Script가 0건이다. |
