# 이펙트·사운드 연결 계획

[전체 사운드 재선정](Result/Sound_Reselection_Result.md)에서 고른 Cue를 실제 동작에 연결한다. 지역 배경음과 기믹·함정·대화의 재생 지점을 채우고, 밟은 바닥에 따라 발걸음과 착지음을 바꾼다. 남은 이펙트 세 가지도 이 계획에서 마친다.

## 구현 순서

신규 적과 보스의 소리는 연결을 마쳤다. 나머지는 단계마다 확정받고 커밋한다.

| 단계 | 만들 것 | 수정할 곳 | 상태 |
| --- | --- | --- | --- |
| 1. 보스 소리 | 잿불 악마가 무너지는 소리, 거인이 번개를 쥔 동안의 소리 | 두 보스의 클립 Event | 완료 |
| 2. 지역 배경음 | 마을 `BGM_Village`, 성 `BGM_Castle`을 `SceneBgm`으로 재생 | V1~V6, C1~C4 Scene | 완료 |
| 3. 장치 소리 | 아래 표의 레버부터 획득물까지와 대화, V7 등불. 장치가 움직이기 시작할 때 소리를 내는 `ProgressMoverSoundEmitter` | Prefab 6개, F4·C1·C3·V2·V5·V7·`Play`·`InGameChunk` Scene | 완료 |
| 4. 함정 소리 | 화살, 화염, 스파이크 헤드, 톱날 회전. 거리에 따라 작아지는 소리(`SoundFalloff`)와 이어지는 소리(`SustainedSoundEmitter`). 그로기 때 거인의 번개 소리 멈춤 | 함정 Prefab 6개, 거인 Prefab과 클립 | 완료 |
| 5. 효과음 교체 | 가볍거나 다른 대상과 겹치는 소리를 섞어 만든 소리로 바꾼다. 아래 [효과음 교체](#효과음-교체)의 순서를 따른다 | Cue, `PlayerSoundEmitter`, Player Prefab | 완료 |
| 6. Player 피격 연출 | 맞는 순간 멈춤, 화면 흔들림 강화, 타격 이펙트, 무적 시간 깜빡임 | `PlayerHitFeedback`, `PlayerDamagedEffect`, `PlayerInvulnerabilityBlink`, Player Prefab, `HitFeedbackSettings` | 완료 |
| 7. 바닥별 발걸음 | 밟은 바닥에 따라 발걸음과 착지음을 바꾼다. [바닥별 발걸음 구성](#바닥별-발걸음-구성) | Player Prefab, 맵 Scene | 완료 |
| 8. 남은 이펙트 | 벽 부서짐, 벽 점프 먼지, 체력 조각 획득. [남은 이펙트 구성](#남은-이펙트-구성) | 아래 표 | 진행 중 |

클래스 이름과 배치는 각 단계를 시작할 때 정한다.

## 기믹·함정·대화 연결

| 대상 | 연결할 Cue | 연결 위치와 재생 조건 |
| --- | --- | --- |
| 레버 | `SFX_Lever` | 연결함. F4·C3 Scene의 `Lever._pullSound` |
| 목책 문·쇠창살·도개교 | `SFX_Gate` · `SFX_Portcullis` · `SFX_Drawbridge` | 연결함. 레버로 F4 목책 문과 C3 성문이 열리거나 C3 도개교가 내려올 때만 재생. 움직이는 시간에 맞춰 가진 음원을 섞었다 |
| 지름길 문 | `SFX_Gate` | 연결함. `ShortcutDoorLock`이 처음 개방을 기록할 때 문 이동음(`MapDoor._travelSound`)과 함께 재생한다. 이후에는 문 이동음만 난다 |
| 잠긴 문·잠긴 무기 조각 | `SFX_Locked` | 연결함. `DoorLock.TryPass`가 통과를 거부할 때와 `SealedPickupNotice`가 알릴 때 재생 |
| 금 간 벽 | `SFX_WallCrack` · `SFX_WallBreak` | 연결함. `BreakableWall` Prefab의 `BreakableWallFeedback` |
| 벽 붙기 | `SFX_WallSlide` | 연결함. Player Prefab의 `PlayerSoundEmitter._wallSlide`. 벽 점프는 `SFX_Jump` |
| 획득물 | `SFX_HealthShard` · `SFX_AbilityPickup` | 연결함. 체력 조각과 능력 획득물의 `_pickupSound`. 무기 조각은 `SFX_Pickup` |
| V7 등불 | `SFX_ExitLantern` | 연결함. 대사제 처치 뒤 `BossExitGuide`가 등불을 켤 때마다 재생 |
| 보스전 | `SFX_BossBarrier` · `Boss_Stagger` | `BossArenaBarriers`가 구역을 닫을 때와 [그로기 진입](../../FSM/Work/Result/Boss_Battle_Presentation_Result.md) 때 각각 한 번 재생. 보스 네 명의 그로기음과 F6·V7·C5의 장벽 소리를 연결했다 |
| 화살 | `Trap_ArrowLaunch` · `Trap_ArrowHit` | 연결함. `ArrowTrapLauncher`가 쏠 때와 `ArrowTrapProjectile`이 벽·바닥에 박힐 때. Player가 맞으면 피격음만 낸다 |
| 화염 | `Trap_FireJet` | 연결함. `FireTrap`이 불을 켠 2초 동안 이어진다 |
| 스파이크 헤드 | `Trap_SpikeHeadSlam` · `Trap_SpikeHeadReturn` | 연결함. `SpikeHeadTrap`이 바닥을 찍을 때와 체인에 감겨 올라가는 동안 |
| 톱날 | `Trap_SawSpin` | 연결함. 도는 동안 반복하며 가까울수록 커진다 |
| 대화 | `UI_Dialogue` | 연결함. `UIDialogueController`가 다음 대사로 넘어갈 때 재생 |

## 신규 적과 보스

신규 적 4종의 `Hurt`·`Death`는 각 Prefab의 `MonsterSoundEmitter`에 연결한다. 공격 소리는 [연결한 사운드 표](../../Character/Work/Result/Enemy_And_NPC_Asset_Result.md#연결한-사운드)를 따른다. 보스의 소리는 동작과 타격 시점에 맞춰 [기존 재생 구조](../Architecture/Sound_Architecture.md#agent-소리)로 연결했다.

| 대상 | 연결한 Cue |
| --- | --- |
| 잿불 악마 사망 | `Boss_Death`, `Cinder_Collapse`(불이 꺼지고 몸이 무너질 때) |
| 대사제 등장·피격·사망 | `HighPriest_Engage`, `HighPriest_Hurt`, `HighPriest_Death` |
| 대사제 패턴 | `HighPriest_HolyFire_Launch`, `HighPriest_HolyFire_Hit`, `HighPriest_PillarBurst`, `HighPriest_Teleport`, `HighPriest_Slam` |
| 대사제 페이즈 전환 | `HighPriest_FirePillar` |
| 왕 등장·피격·쓰러짐 | `FallenKing_Engage`, `FallenKing_Hurt`, `FallenKing_Death`, `FallenKing_Impale`(가슴에 칼이 박힐 때) |
| 왕 패턴·왕좌 홀 붕괴 | `FallenKing_Slash`, `FallenKing_Charge`, `FallenKing_Leap`, `FallenKing_Slam`, `FallenKing_PhaseChange` |
| 거인 등장·피격·사망 | `FallenGiant_Engage`, `FallenGiant_Hurt`, `FallenGiant_Death`, `FallenGiant_Burst`(심장 폭발), `FallenGiant_SwordFall`(검이 꽂힐 때) |
| 거인 패턴 | `FallenGiant_Slam`, `FallenGiant_Sweep`, `FallenGiant_SmiteCharge`(번개를 쥔 동안), `FallenGiant_Smite`, `FallenGiant_OrbLaunch`, `FallenGiant_OrbHit`(구체와 바닥 전류) |

왕의 검기는 기존 `Boss_SwordWave_Launch`와 `Boss_SwordWave_Hit`를 재사용한다. 거인의 공격음, 왕의 `FallenKing_Impale`, 잿불 악마의 `Cinder_Collapse`는 가진 음원을 섞어 만들고 각 보스 폴더의 `Sound/`에 둔다. 맵 장치의 소리는 `Assets/Prefabs/Map/FixedMap/Sound/`에 둔다.

## 효과음 교체

섞어 만든 소리는 쓰는 Prefab 폴더의 `Sound/`에 둔다. 한 묶음씩 들어 보고 정한 뒤 넣는다.

| 묶음 | Cue | 바꾸는 까닭 | 상태 |
| --- | --- | --- | --- |
| 1 | `SFX_AttackSwing` | 낮은 음이 없어 가볍고, 타격보다 늦게 커진다 | 완료 |
| 1 | `SFX_HitImpact`(추가) | 적의 피격음만으로는 때린 느낌이 약하다 | 완료 |
| 1 | `SFX_Damaged` | 짧고 가볍다 | 완료 |
| 1 | `BlackKnight_Death` | 갑옷이 재로 부서지는 그림에 소리가 없다 | 완료 |
| 1 | `FallenKing_Slash` | `Goblin_Attack`과 같은 음원이다 | 완료 |
| 2 | `BlackKnight_Slash`, `BlackKnight_Slam`, `FallenKing_Hurt` | 무게가 없다 | 완료 |
| 2 | `FallenKing_Charge` | 퀘스트 수락용 음원이다 | 완료 |

## 바닥별 발걸음 구성

바닥을 고르는 방법과 클래스는 [사운드 구조](../Architecture/Sound_Architecture.md#바닥-고르기)를 따른다.

| 바닥 | 발걸음 2개 · 착지 1개 | 배정 위치 |
| --- | --- | --- |
| 풀 | `SFX_Footstep_1·2`, `SFX_Land` | 숲과 V1·V3·V6의 풀밭, 미지정 바닥 |
| 흙 | `SFX_Footstep_Dirt_1·2`, `SFX_Land_Dirt` | F6의 불탄 전투장 |
| 돌 | `SFX_Footstep_Stone_1·2`, `SFX_Land_Stone` | F5 사당, V1·V3·V6의 포장길, V2 예배당, V4 지하, V5 종탑, V6 석조 무덤 위, V7 납골당, 성 전체 |
| 나무 | `SFX_Footstep_Wood_1·2`, `SFX_Land_Wood` | F2 통나무, F3 큰 나무와 발판, F4 망루, FT 전체, V1 통로, V3 지붕, V4 마루, V5 발판, C3 도개교 |
| 얕은 물 | `SFX_Footstep_Water_1·2`, `SFX_Land_Water` | F1 개울, F5 물웅덩이, C3 도개교 아래 물길 |

발걸음 클립은 한 걸음씩 자르고 바닥끼리 들리는 크기를 맞춰 `Assets/Prefabs/Agent/Player/Sound/Footstep/`에 둔다.

## 남은 이펙트 구성

그림은 기존 벽과 보석의 픽셀로 만들고 `PixelfxWork/ProjectBase/`에 만드는 도구와 함께 둔다. 하나씩 확정받고 커밋한다.

| 이펙트 | 구성 | 수정할 곳 | 상태 |
| --- | --- | --- | --- |
| 벽 부서짐 | `BreakableWallFeedback`이 부서질 때 벽마다 정한 무너지는 그림을 벽 바닥에 맞춰 띄운다. 맞을 때의 작은 파편도 그 벽에서 잘라낸 그림을 쓴다 | `BreakableWall` Prefab, F2·V4 Scene | 완료 |
| 벽 점프 먼지 | 새 클래스 `PlayerEffectEmitter`가 Player의 피격·적중·벽 점프 이펙트를 모두 띄운다. `PlayerDamagedEffect`와 `PlayerHitImpact`를 합친다. 먼지는 발 옆에서 찾은 실제 벽에 띄우고, 벽이 없으면 띄우지 않는다 | Player Prefab | 미시작 |
| 체력 조각 획득 | `OneTimePickup`이 획득한 순간을 알리고, 새 클래스 `PickupAbsorbEffect`가 조각을 Player에게 모은다. 여는 애니메이션은 체력 조각용을 따로 만든다 | 체력 조각 Prefab | 미시작 |

## 검증 기준

- 모든 바닥에서 발걸음·착지음이 맞고, 점프 없이 바닥을 바꾸면 다음 걸음부터 바뀐다. 맵 이동 후 이전 바닥 소리가 남지 않는다.
- 레버와 연동 장치가 각 동작에 맞춰 울린다. 이미 열린 문이나 내려간 다리는 재입장·저장 복원 때 다시 울리지 않는다.
- 연결한 Cue에 확정된 클립이 있고, 공격 시작·타격·투사체 발사·충돌·피격·사망이 의도한 순간에 재생된다.
- 이펙트가 정한 순간과 자리에 나오고 끝나면 사라진다. 이미 부순 벽이 있는 맵에 다시 들어가면 나오지 않는다.
- 점프·공격·콤보·벽 붙기 동작이 유지되고 Console에 오류가 없다.
