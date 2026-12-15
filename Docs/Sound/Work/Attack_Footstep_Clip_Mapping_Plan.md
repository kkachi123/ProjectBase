# 공격·발걸음 클립 지정 계획

## 목표

몬스터·보스 공격음은 대상마다 Cue 하나에서 무작위로 고르고, 발걸음은 두 클립 중 무작위로 고른다. 공격마다 정한 소리가 나고, 발걸음은 왼발·오른발에 정한 클립이 번갈아 나게 한다.

## 변경 범위

| 클래스 | 변경 | 역할 |
| --- | --- | --- |
| `EnemyAttackSO` | `_startSound` 필드 추가 | 공격 전략이 자기 시작음 Cue를 가진다 |
| `IEnemyAttackEvents` (신규) | `event Action<EnemyAttackSO> AttackBegan` | 적 공격 시작을 알리는 계약 |
| `EnemyAttackHandler<T>` | `IEnemyAttackEvents` 구현, `BeginAttack()`에서 발행 | Attack State 진입마다 시작한 공격을 알린다 |
| `MonsterSoundEmitter` | `_attack`과 State 구독 삭제, `AttackBegan`의 `StartSound` 재생 | 몬스터·보스의 공격·피격·사망 소리 연결 |
| `AnimationFootstepRelay` | `OnFootstep(int foot)`, `event Action<int> Stepped` | 발 번호를 전달한다 |
| `PlayerSoundEmitter` | `_footstep` → `_footsteps`(발 번호 순서의 Cue 배열) | 발마다 정한 Cue를 재생한다 |

| Cue | 처리 | 클립 | 연결 |
| --- | --- | --- | --- |
| `Boss_Attack` → `Boss_Attack_Cleave` | 이름 변경 | Growl | `DemonSlimeCleave` |
| `Boss_Attack_Jump` | 신규 | Growl_2 | `DemonSlimeJumpAttack` |
| `Boss_Attack_Big` | 신규 | Growl_3 | `DemonSlimeBigAttack` |
| `Boss_Attack_Howling` | 신규 | Charge | `DemonSlimeHowling` |
| `FlyingEye_Attack` → `FlyingEye_Attack_Dash` | 이름 변경 | Breath | `FlyingEyeAttack1` |
| `FlyingEye_Attack_Melee` | 신규 | Snarl | `FlyingEyeAttack2` |
| `FlyingEye_Attack_Ranged` | 신규 | Squirt | `FlyingEyeAttack3` |
| `Skeleton_Attack` → `Skeleton_Attack_Front` | 이름 변경 | Dagger_1 | `SkeletonMeleeAttack` |
| `Skeleton_Attack_Rear` | 신규 | Dagger_2 | `SkeletonRearMeleeAttack` |
| `Goblin_Attack` | 유지 | Sword_Attack_1 | `GoblinMeleeAttack`·`GoblinRearMeleeAttack` |
| `SFX_Footstep` → `SFX_Footstep_1` | 이름 변경 | GrassSteps01 | Player `_footsteps[0]` |
| `SFX_Footstep_2` | 신규 | GrassSteps04 | Player `_footsteps[1]` |

- 이름을 바꾸는 Cue는 GUID를 유지한다. 신규 Cue의 음량은 나누기 전 Cue와 같다. Cue는 34개에서 41개가 된다.
- Goblin·Skeleton·FlyingEye 변형과 `DemonSlime` Prefab의 `_attack` 지정을 지운다. `MOVE.anim` 두 번째 발걸음 Event(0.167초)의 정수 인자를 1로 둔다.
- `SoundCueReview`에 신규 Cue 항목을 만들고 이름이 바뀐 Cue의 설명을 고친다.
- 공격음은 지금처럼 Attack State 진입 때 난다. 보스 연계 공격은 단계마다 난다. 후속 공격(검기·어깨 탄환)에는 붙이지 않는다.
- 이 작업 뒤 [피격 소리 분리](Hurt_Sound_Split_Plan.md)를 진행한다.

## 핵심 단계

- [x] 1. 코드: 위 6개 클래스를 바꾼다. 결과: 컴파일 오류 0건.
- [x] 2. 에셋: Cue를 나누고 공격 SO 9개·Player·MOVE 클립·점검 데이터를 연결하고 Prefab의 `_attack` 지정을 지운다. 결과: 적 공격 SO 11개(Goblin 2개 포함) 모두 Cue가 있고, Cue·점검 항목이 41개, Agent Prefab 7개 Missing 0건이다.
- [x] 3. Play 확인: Title에서 새 게임으로 시작해 맵 1에서 달리기, 맵 5·6에서 실제 교전으로 공격 9종의 시작음과 발걸음 순서를 확인한다. 결과: 공격음이 표와 같고 보스 연계 단계마다 났다. 발걸음은 0번 GrassSteps01, 1번 GrassSteps04가 번갈아 났다.
- [x] 4. 문서: 사운드 구조·진행 현황, 지상 몬스터 제작 Guide, 공격 전략 구조를 고친다.

## 검증 기준

- 각 공격이 시작될 때 재생 중인 AudioSource의 클립이 표의 클립과 같다. 보스 연계 공격은 단계마다 해당 클립이 난다.
- 달리는 동안 발걸음 클립이 GrassSteps01과 GrassSteps04를 번갈아 낸다. 착지 직후 0.15초에는 나지 않는다.
- Agent Prefab 7개에 Missing 참조와 빈 Cue가 없다. 점검 창의 기존 매칭 클립은 바뀌지 않는다.
