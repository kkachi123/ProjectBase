# 적·NPC 에셋 제작 계획

## 목표

마을과 성의 신규 적, 두 거점에 서는 사제 NPC의 그림을 준비하고 게임에서 움직이는 Prefab으로 만든다. 가진 에셋이 다른 캐릭터와 어울리면 그대로 쓰고, 나머지는 pixelcore로 만든다.

## 대상과 방식

| 순서 | 대상 | 쓰는 곳 | 방식 | 필요한 동작 |
| --- | --- | --- | --- | --- |
| 1 | 사제 NPC | F1 야영지, V1 광장, V2 예배당(같은 인물) | pixelcore | 대기 |
| 2 | 유령 | V3, V5 | pixelcore | 대기(비행 겸용), 관통 돌진, 에너지 발사, 피격, 사망. 에너지 볼의 비행과 명중 |
| 3 | 파란 마법사 | C2, C4 | pixelcore | 대기, 이동, 시전, 피격, 사망. 마법 구슬의 비행과 명중 |
| 4 | 흑기사 | C2, C3 | pixelcore | 대기, 이동, 일반 베기(2연타), 돌진 베기, 피격, 사망 |
| 5 | Mushroom | F2, F3 | 가진 픽셀 에셋 | 대기, 이동, 들이받기, 포자 발사, 피격, 사망. 포자의 비행과 소멸 |

- **사제를 먼저 만드는 이유:** 안내 NPC로 쓰던 `ArmoredWarrior`는 전사 모습이라 사제와 맞지 않았다. 대기 동작 하나면 되므로 가장 빨리 끝난다.
- **Mushroom을 그대로 쓰는 이유:** Goblin, Skeleton과 같은 팩(`@tempAssets/3_Monster/Monsters_Creatures_Fantasy`)이라 크기와 그림체가 같다.
- **BlueWizard를 쓰지 않는 이유:** Mossy Cavern의 그림은 고해상도 그림체라 픽셀 캐릭터와 어울리지 않고, 공격·피격·사망 동작이 없다.
- **주민:** 놓을 맵이 정해져 있지 않아 만들지 않는다.

## 외형

모두 비스듬한 정면이고 원본은 오른쪽을 본다. 시트 크기, 기준점, 재생 시간, 타격 시점은 각 폴더의 `DECISIONS.md`에 있다.

| 대상 | 외형 | 구분할 점 |
| --- | --- | --- |
| 사제 NPC | 낡은 로브와 지팡이. 거점의 따뜻한 빛에 어울리는 밝은 천 | 무기와 투구가 없어 적이 아님을 알 수 있다 |
| 유령 | 발 없이 떠 있는 창백한 수의. 빈 두건 속에서 빛나는 청록색 눈 | 저녁 하늘과 어두운 실내에서 모두 보인다 |
| 파란 마법사 | 챙 넓은 모자와 파란 로브, 그늘진 얼굴에 노란 눈. 한 손에 지팡이, 다른 손에 마력 구슬 | 시전할 때 지팡이 끝이 빛나고 그곳에서 구슬이 나간다 |
| 흑기사 | 가시 돋친 검은 판금과 찢긴 망토, 대검, 위로 피어오르는 붉은 안광. 어깨에 Player의 방패와 같은 별 문장이 희미하게 남아 있다 | Player의 은빛 갑옷·붉은 깃·방패와 실루엣이 다르고 키가 약 1.4배다. 움직임이 느리고 무겁다 |

## 제약

- **크기:** 직접 만드는 그림은 1유닛에 32픽셀이다. Player의 키는 깃을 포함해 약 65픽셀이다. 가진 픽셀 몬스터는 1유닛에 20픽셀을 유지한다.
- **색:** 금빛은 쓰지 않는다. 쓰는 곳은 [공용 신호](../../GameDesign/World_Design.md#공용-신호)에서 정한다.
- **동작 틀:** 지상 적은 `BasicMonster`, 유령은 `BasicFlyingMonster`의 Animator에 맞춘다. 대기·이동·공격·피격·사망 클립을 바꿔 끼운다.
- **제작 규칙:** 원본은 `E:\Unity\Project\PixelcoreWork\ProjectBase\Character\{이름}`에 두고 [공통 제작 규칙](../../../../PixelcoreWork/README.md)을 따른다.
- **게임 폴더:** 적은 `Assets/Prefabs/Agent/Monster/`, 사제는 `Assets/Prefabs/Agent/NPC/Priest/`에 둔다.
- **출처 표기:** 마법 구슬의 그림법은 Sprite Fusion의 energy orb(MIT, Copyright (c) 2026 Hugo Duprez)에서 왔다. 유령의 에너지 볼은 pixelfx의 `fire/fireball`(MIT, Copyright (c) 2026 Patch, Hugo Duprez)을 다시 칠한 것이다. 둘 다 [외부 저작물 출처 표기](../../Third_Party_Notices.md)에 적었다.

## Unity 적용

기존 적의 Prefab 틀과 State 흐름을 그대로 쓰고, 없는 공격만 새 공격 SO로 추가한다. 만드는 절차는 [지상 Monster 제작 Guide](../../FSM/ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md)를 따른다. 그림은 32 PPU, Point 필터, 무압축으로 가져오고 기준점은 `DECISIONS.md`를 따른다.

### 유령

`BasicFlyingMonster`의 Variant인 [Ghost.prefab](../../../Assets/Prefabs/Agent/Monster/Flying/Ghost/Ghost.prefab)과 에너지 볼 Prefab을 만들었다. 수치와 판정 크기는 Prefab과 `ScriptableObjects/`에 있다.

| 클래스 | 구분 | 역할 |
| --- | --- | --- |
| `FlyingRushAttackSO` | 추가(추상) | 준비 뒤 벽이나 최대 거리까지 돌진하며 처음 닿은 대상에게 한 번 피해를 준다 |
| `FlyingPierceRushAttackSO` | 추가 | 맞은 대상을 뚫고 지나간다. 바닥에 닿으면 남은 거리를 수평으로 이어 간다 |
| `FlyingContinuousRushAttackSO` | 수정 | 처음 맞은 대상 앞에서 멈춘다. 공통 돌진은 위 추상 클래스가 맡는다 |
| `FlyingProjectileAttackSO` | 재사용 | 에너지 볼 한 발을 쏜다 |

### 파란 마법사

`BasicMonster`의 Variant인 [BlueWizard.prefab](../../../Assets/Prefabs/Agent/Monster/Grounded/BlueWizard/BlueWizard.prefab)과 마법 구슬 Prefab을 만들었다. 수치와 판정 크기는 Prefab과 `ScriptableObjects/`에 있다.

| 클래스 | 구분 | 역할 |
| --- | --- | --- |
| `GroundedMonsterMotionAttackSO` | 추가(추상) | 제자리에서 대상을 향해 돌고 공격 모션을 켜고 끈다 |
| `GroundedMonsterProjectileAttackSO` | 추가 | 시전을 시작할 때 방향을 정하고 지팡이 끝에서 구슬 한 발을 쏜다 |
| `GroundedMonsterMeleeAttackSO` | 수정 | 근접 타격과 범위 표시만 한다. 공통 모션은 위 추상 클래스가 맡는다 |
| `AgentMeleeHitHandler2D` | 수정 | 가진 피해 대상 레이어를 투사체 공격도 읽게 한다 |

### 흑기사

`BasicMonster`의 Variant인 [BlackKnight.prefab](../../../Assets/Prefabs/Agent/Monster/Grounded/BlackKnight/BlackKnight.prefab)을 만들었다. 수치와 판정 크기는 Prefab과 `ScriptableObjects/`에 있다.

| 클래스 | 구분 | 역할 |
| --- | --- | --- |
| `GroundedMonsterRushAttackSO` | 추가 | 준비 → 돌진 → 도착 베기를 실행한다. Player 앞, 벽, 낭떠러지 끝, 최대 거리 중 먼저 닿는 곳에서 멈춘다 |
| `AnimationSoundRelay` | 추가 | 클립 Event에 지정한 소리를 그 프레임에 재생한다. Animator가 있는 오브젝트에 붙인다 |
| `GroundedMovementHandler2D`, `GroundedMonsterMovementHandler2D` | 수정 | 정해 준 속도로도 움직이게 하고, 낭떠러지에 더해 벽 앞에서도 멈춘다. 돌진과 모든 지상 적의 걷기에 함께 적용된다 |
| `GroundedMonsterSetup`, `BasicMonster.prefab` | 수정 | 기존 `WallDetector`를 이동 부품에 연결한다 |
| `GroundedMonsterMeleeAttackSO` | 수정 | 타격 Event 번호에 해당하는 타격 항목을 써서 2연타를 낸다. 기존 적의 Event는 모두 0번이라 동작이 같다 |
| `GroundedMonsterAnimator`, `GroundedMonsterAnimationDataSO`, `BasicMonster_Anim` | 수정 | 돌진 구간을 나누는 `AttackPhase`와 State 2개(돌진, 마무리)를 추가한다. 준비는 기존 Attack2 자리를 쓴다 |
| `GroundedMonsterBehaviorDataSO`, `GroundedMonsterStateFactory`, `MonsterTransitionRules` | 수정 | 공격 중에는 피격으로 끊기지 않는 설정을 추가한다 |

- **돌진 State는 공용 지상 Animator에 둔다.** 교체본은 클립만 바꿀 수 있어, 흑기사만 따로 두면 Animator 전체를 복사해야 한다. 비행 적의 공용 Animator와 같은 방식이다. 돌진 공격 SO를 장착한 적만 이 State에 들어가므로 Goblin, Skeleton, 파란 마법사의 동작은 바뀌지 않는다.
- **벽 확인은 이동 부품에 둔다.** 순찰 목적지가 벽 너머에 잡혀도 벽을 계속 밀지 않는다.

### Mushroom

`BasicMonster`의 Variant인 [Mushroom.prefab](../../../Assets/Prefabs/Agent/Monster/Grounded/Mushroom/Mushroom.prefab)과 포자 Prefab을 만들었다. 수치와 판정 크기는 Prefab과 `ScriptableObjects/`에 있다. 새 코드 없이 아래 공격 SO를 재사용한다.

| 공격 | 클래스 | 동작 |
| --- | --- | --- |
| 들이받기 | `GroundedMonsterMeleeAttackSO` | 0.5초에 앞을 한 번 친다. 원본 시트는 `Attack2`다 |
| 포자 발사 | `GroundedMonsterProjectileAttackSO` | 0.58초에 머리 위에서 포자 한 발을 쏜다. 원본 시트는 `Attack3`다 |

### 전투 규칙과 처음 수치

- **흑기사는 공격 중에 맞아도 멈추지 않는다.** 첫 타격까지 0.61초라 끊기면 Player의 연속 공격에 한 번도 베지 못한다. 붉은 깜박임과 피격 소리는 그대로 나온다.
- **흑기사는 멀면 돌진하고, 가까우면 두 공격 중 하나를 무작위로 고른다.**
- **흑기사의 2연타는 두 번 모두 피해를 준다.** 두 타격의 간격은 0.53초, Player의 피격 무적은 0.5초다. 판정은 앞쪽만 잡는다. 두 타격은 칼을 내리지 않고 이어지는 한 클립으로 재생한다.
- **흑기사의 돌진은 도착 베기만 피해를 준다.** 달려드는 몸은 피해를 주지 않는다. 유령의 관통 돌진은 지나가며 몸으로 피해를 준다.
- **마법 구슬의 방향은 시전을 시작할 때의 Player 위치로 고정한다.** 유령의 에너지 볼과 같은 규칙이다. Player가 지팡이 끝보다 안쪽에 있으면 바라보는 쪽으로 수평 발사한다. Mushroom의 포자도 같은 규칙을 쓴다.
- **Mushroom은 멀면 포자를 쏘고, 가까우면 두 공격 중 하나를 무작위로 고른다.** 공격 중에 맞으면 끊긴다.

| 적 | 체력 | 피해 | 이동 속도(유닛/초) |
| --- | --- | --- | --- |
| 유령 | 8 | 관통 돌진 2, 에너지 볼 2 | 순찰 2, 추적 3.5, 돌진 10 |
| 파란 마법사 | 8 | 마법 구슬 3 | 1.9(걸음 그림 기준) |
| 흑기사 | 20 | 횡베기 2, 내려찍기 3, 돌진 베기 3 | 1.7(걸음 그림 기준) |
| Mushroom | 8 | 들이받기 2, 포자 1 | 3 |

흑기사의 처음 수치는 다음과 같다. 거리의 단위는 유닛이다.

| 항목 | 값 |
| --- | --- |
| 감지 거리 / 따라가는 높이 차이 | 8 / 3 |
| 2연타 | 시작 거리 2.2. 횡베기는 앞으로 2.6, 내려찍기는 앞으로 3.2까지 닿는다 |
| 돌진 베기 | 시작 거리 6, 속도 11, 최대 거리 7. Player의 2.2 앞에서 멈추고 앞으로 3.5까지 벤다 |
| 공격 간격 | 1.5초 |

Mushroom의 처음 수치는 다음과 같다.

| 항목 | 값 |
| --- | --- |
| 감지 거리 / 따라가는 높이 차이 | 7 / 3 |
| 들이받기 | 시작 거리 1.8. 앞으로 2.1까지 닿는다 |
| 포자 발사 | 시작 거리 5, 포자 속도 5, 수명 3초 |
| 공격 간격 | 1.5초 |

밸런스는 마일스톤 8단계에서 맞춘다.

## 필요한 사운드

시각은 동작을 시작한 때부터 잰다. 모든 항목의 소리를 골랐으므로 표의 항목을 바로 연결한다.

| 적 | 소리가 나는 순간 | 소리 항목 | 할 일 |
| --- | --- | --- | --- |
| 유령 | 관통 돌진 시작. 몸을 웅크리고 0.42초 뒤 튀어 나간다 | `Ghost_Attack` | — |
| 유령 | 에너지를 모으기 시작 | `Ghost_Cast` | — |
| 유령 | 에너지 볼 발사(0.45초) | `Ghost_Projectile_Launch` | — |
| 유령 | 에너지 볼이 Player나 벽에 명중 | `Ghost_Projectile_Hit` | — |
| 유령 | 피격, 사망 | `Ghost_Hurt`, `Ghost_Death` | — |
| 파란 마법사 | 지팡이에 마력을 모으기 시작 | `BlueMage_Cast` | — |
| 파란 마법사 | 마법 구슬 발사(0.46초) | `BlueMage_Projectile_Launch` | — |
| 파란 마법사 | 마법 구슬이 Player나 벽에 명중 | `BlueMage_Projectile_Hit` | — |
| 파란 마법사 | 피격, 사망 | `BlueMage_Hurt`, `BlueMage_Death` | — |
| 흑기사 | 일반 베기 시작. 칼을 당겨 힘을 모은다 | `BlackKnight_Attack` | — |
| 흑기사 | 횡베기 타격(0.61초) | `BlackKnight_Slash` | 클립 Event |
| 흑기사 | 양손 내려찍기 타격(1.14초) | `BlackKnight_Slam` | 클립 Event |
| 흑기사 | 돌진 베기 시작. 칼을 끌며 웅크린다 | `BlackKnight_Attack` 함께 사용 | — |
| 흑기사 | 돌진. 달려드는 순간(0.61초) | `BlackKnight_Rush` | 클립 Event |
| 흑기사 | 돌진 도착 베기. 멈추는 순간 | `BlackKnight_Slash` 함께 사용 | 클립 Event |
| 흑기사 | 피격 | `BlackKnight_Hurt` | — |
| 흑기사 | 사망. 0.33초에 대검이 바닥에 떨어진다 | `BlackKnight_Death` | 칼이 떨어지는 때와 맞는지 확인 |
| Mushroom | 들이받기와 포자 발사 시작 | `Mushroom_Attack` 함께 사용 | — |
| Mushroom | 포자가 Player나 벽에 명중 | `FlyingEye_Projectile_Hit` 함께 사용 | — |
| Mushroom | 피격, 사망 | `Mushroom_Hurt`, `Mushroom_Death` | — |

- **재생 위치:** 공격 시작은 공격 SO의 `_startSound`, 발사와 명중은 투사체 데이터의 `LaunchSound`·`HitSound`, 피격과 사망은 Prefab의 `MonsterSoundEmitter`에 연결한다.
- **클립 Event:** 일반 적의 공격 코드는 시작음만 낸다. 흑기사가 동작 도중에 내는 네 소리는 클립의 해당 프레임에 Event를 넣고 `AnimationSoundRelay`가 재생한다. 돌진 구간은 반복 재생되므로 돌진음 Event는 준비 클립의 마지막에 한 번만 둔다.
- 걷는 소리는 만들지 않는다. 지금 일반 적은 모두 발걸음 소리를 내지 않는다.
- 고른 소리는 점검 창에서 보고, 연결 기준은 [사운드 계획](../../Sound/Work/Sound_Effect_Plan.md#신규-적과-보스)을 따른다.

## 핵심 단계

단계마다 확인받고 커밋한 뒤 다음 단계를 시작한다.

- [x] **1. 사제 NPC:** 두건을 내린 백발 사제로 확정했다. 처음의 옆모습은 Player와 같은 비스듬한 정면으로 바꿨다. `GuideNPC` Prefab의 그림과 Animator를 바꿨고, F1에서 반복·발 위치·크기·대화를 확인했다. V1·V2 배치는 마일스톤 3단계에서 한다.
- [x] **2. 적 시안:** 유령, 파란 마법사, 흑기사의 외형을 하나씩 확정했다.
- [x] **3. 적 동작:** 세 적의 동작과 투사체 그림을 모두 확정했다.
- [x] **4. 유령 적용:** 관통 돌진 코드, 그림과 클립, Prefab을 만들었다. F1에서 두 공격, 벽과 바닥, 피격, 사망, 대상 상실, 복귀, 소리 재생을 확인했다. FlyingEye의 돌진은 거리와 피해가 이전과 같다. 소리의 느낌과 난이도는 맵에 놓은 뒤 판단한다.
- [x] **5. 파란 마법사 적용:** 발사 코드, 그림과 클립, Prefab을 만들었다. F1에서 구슬의 명중과 조준 고정, 벽, 시전 중 피격과 사망, 추적과 복귀, 두 마리 동시, 소리 재생을 확인했다. Goblin과 Skeleton의 일반·후방 공격은 순서와 피해가 이전과 같다. 소리의 느낌과 난이도는 맵에 놓은 뒤 판단한다.
- [x] **6. 흑기사 적용:** 2연타, 돌진 베기, 공격 중 버티기, 클립 소리 코드와 그림, 클립, Prefab을 만들었다. F1에서 두 타격의 피해, 돌진이 Player·벽·낭떠러지·최대 거리에서 멈추는 것, 공격 중 피격, 사망, 두 마리 동시, 대상 상실과 복귀, 벽 너머를 보지 못하는 것, 소리 시점을 확인했다. Goblin, Skeleton, 파란 마법사는 이전과 같고, Goblin은 벽 앞에서 멈춘다. 소리의 느낌과 난이도는 맵에 놓은 뒤 판단한다.
- [x] **7. Mushroom 적용:** 쓰는 시트 7장만 `Monster/Grounded/Mushroom/Sprites/`로 복사하고 클립, 공격 데이터, Prefab을 만들었다. F1에서 두 공격의 피해와 시점, 피격, 사망, 두 마리 동시, 대상 상실과 복귀, 벽 너머를 보지 못하는 것, 소리 재생을 확인했다. 포자가 벽에 맞는 모습, 소리의 느낌, 난이도는 맵에 놓은 뒤 확인한다.

맵 배치는 일곱 단계를 마친 뒤 마일스톤 3단계에서 한다. 지상 적은 0.5유닛 넘게 낮은 곳으로 내려가지 않으므로 턱 아래의 Player를 쫓아가지 않는다. 유령은 바닥에서 2.7유닛 이상 띄워 놓는다. 더 낮으면 순찰 목적지가 바닥 속에 잡혀 바닥을 계속 밀 수 있다. 흑기사는 돌진 거리 6에서 멈춰 더 다가가지 않으므로, 2연타는 Player가 2.2유닛 안에 있을 때만 나온다. 돌진이 닿지 않는 높은 발판이나 구덩이 건너편이 6유닛 안에 있으면 제자리에서 돌진 베기를 반복한다. 파란 마법사와 Player가 약 0.7유닛 안으로 겹치면 구슬이 Player 뒤에서 생겨 맞지 않는다.

## 검증 기준

- 게임 화면에서 네 캐릭터가 Player와 같은 픽셀 크기로 보이고, 배경에 묻히지 않는다.
- F1에서 사제의 대기 동작이 끊기지 않고 반복되며 대화가 이전처럼 열린다.
- 적마다 필요한 동작이 모두 있고, 동작이 바뀔 때 발 위치가 튀지 않는다. 유령은 몸 중심이 튀지 않는다.
- 공격 동작만 보고도 언제 맞는지 알 수 있고, 피해가 들어가는 순간이 그림과 맞는다.
- 새 적이 순찰, 인식, 추적, 공격, 피격, 대상 상실, 복귀, 사망을 정상으로 거친다. F1에서 Play 중에만 임시로 놓고 확인하며 Scene은 고치지 않는다.
- 공통 코드를 고친 뒤에도 FlyingEye, Goblin, Skeleton의 공격이 이전과 같다.
- 흑기사의 돌진이 Player 앞, 벽, 낭떠러지 끝, 최대 거리에서 각각 멈추고 도착 베기로 이어진다. 공격 중에 맞아도 공격이 끝까지 나온다.
- 지상 적이 벽 앞에서 걷는 동작을 멈추고, 순찰 중이면 잠시 쉰 뒤 목적지를 다시 고른다.
- 표의 모든 순간에 소리가 나고 Console 오류가 없다. 임시로 연결한 소리는 목록으로 남긴다.
