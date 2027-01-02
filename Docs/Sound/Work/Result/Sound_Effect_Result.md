# 이펙트·사운드 연결 결과

[전체 사운드 재선정](Sound_Reselection_Result.md)에서 고른 소리를 실제 동작에 연결하고, 가볍거나 겹치던 효과음을 바꿨다. 임시였던 이펙트 세 가지도 실제 그림으로 바꿨다.

## 변경 전후

| 대상 | 작업 전 | 작업 후 |
| --- | --- | --- |
| 배경음 | 마을과 성에 곡이 없었다 | 지역마다 곡이 나고, 같은 지역의 맵을 옮길 때는 끊기지 않는다 |
| 맵 장치 | 문·쇠창살·도개교·지름길·대화에 소리가 없고 레버 등은 임시음이었다 | 움직이기 시작할 때 저마다의 소리가 난다. 이미 연 문은 다시 울리지 않는다 |
| 함정 | 소리가 없었다 | 화면 중앙과의 거리에 따라 크기와 좌우가 달라진다. 화염과 톱날은 켜져 있는 동안 이어진다 |
| Player 칼과 타격, 피격 | 가볍고 짧았다 | 음원을 섞어 무게를 더하고, 피격에 히트 스톱·흔들림·파열·깜빡임을 넣었다 |
| 흑기사와 왕 | 다른 대상과 같은 음원이거나 무게가 없었다 | 섞어 만든 소리 8개로 바꿨다 |
| 발걸음과 착지 | 모든 곳에서 풀 밟는 소리가 났다 | 맵 19곳에서 바닥 다섯 가지에 따라 달라진다 |
| 금 간 벽 | 네모난 파편이 떨어졌다 | 벽 그림을 금을 따라 자른 돌덩이가 무너진다 |
| 벽 점프 | 이펙트가 없었다 | 찬 벽을 따라 먼지가 퍼진다 |
| 체력 조각 | 떠오르며 흐려졌다 | 보석이 깨져 Player에게 빨려 들고 몸이 빛난다 |

## 구조

| 추가하거나 바꾼 것 | 까닭 |
| --- | --- |
| `ProgressMoverSoundEmitter` | `ProgressMover`는 움직이기만 하고 소리는 따로 낸다 |
| `SoundFalloff`, `SustainedSoundEmitter` | 거리 계산과 이어지는 소리를 함정 클래스에서 뺐다 |
| `GroundSurface`, `PlayerGroundSurface`, `GroundSoundSet` | 바닥마다 소리 묶음을 두고 `PlayerSoundEmitter`는 받은 소리만 낸다 |
| `PlayerEffectEmitter` | Player의 피격·적중·벽 점프 이펙트를 한곳에서 띄운다. 기존 두 클래스를 합쳤다 |
| `PickupAbsorbEffect` | 조각을 모으는 일만 맡고 얻는 처리는 알지 못한다 |

현재 구조는 [사운드 구조](../../Architecture/Sound_Architecture.md), [Player 이펙트](../../../FSM/Architecture/Agent_FSM_Architecture.md#이펙트), [진행 시스템](../../../Progression/Architecture/Progression_Architecture.md#1회성-기록과-체크포인트)에 있다.

## 연결한 소리

### 기믹·함정·대화 연결

| 대상 | Cue | 연결 위치와 재생 조건 |
| --- | --- | --- |
| 레버 | `SFX_Lever` | F4·C3 Scene의 `Lever._pullSound` |
| 목책 문·쇠창살·도개교 | `SFX_Gate` · `SFX_Portcullis` · `SFX_Drawbridge` | 레버로 F4 목책 문과 C3 성문이 열리거나 C3 도개교가 내려올 때만 재생. 움직이는 시간에 맞춰 가진 음원을 섞었다 |
| 지름길 문 | `SFX_Gate` | `ShortcutDoorLock`이 처음 개방을 기록할 때 문 이동음(`MapDoor._travelSound`)과 함께 재생한다. 이후에는 문 이동음만 난다 |
| 잠긴 문·잠긴 무기 조각 | `SFX_Locked` | `DoorLock.TryPass`가 통과를 거부할 때와 `SealedPickupNotice`가 알릴 때 재생 |
| 금 간 벽 | `SFX_WallCrack` · `SFX_WallBreak` | `BreakableWall` Prefab의 `BreakableWallFeedback` |
| 벽 붙기 | `SFX_WallSlide` | Player Prefab의 `PlayerSoundEmitter._wallSlide`. 벽 점프는 `SFX_Jump` |
| 획득물 | `SFX_HealthShard` · `SFX_AbilityPickup` | 체력 조각과 능력 획득물의 `_pickupSound`. 무기 조각은 `SFX_Pickup` |
| V7 등불 | `SFX_ExitLantern` | 대사제 처치 뒤 `BossExitGuide`가 등불을 켤 때마다 재생 |
| 보스전 | `SFX_BossBarrier` · `Boss_Stagger` | `BossArenaBarriers`가 구역을 닫을 때와 [그로기 진입](../../../FSM/Work/Result/Boss_Battle_Presentation_Result.md) 때 각각 한 번 재생. 보스 네 명의 그로기음과 F6·V7·C5의 장벽 소리를 연결했다 |
| 화살 | `Trap_ArrowLaunch` · `Trap_ArrowHit` | `ArrowTrapLauncher`가 쏠 때와 `ArrowTrapProjectile`이 벽·바닥에 박힐 때. Player가 맞으면 피격음만 낸다 |
| 화염 | `Trap_FireJet` | `FireTrap`이 불을 켠 2초 동안 이어진다 |
| 스파이크 헤드 | `Trap_SpikeHeadSlam` · `Trap_SpikeHeadReturn` | `SpikeHeadTrap`이 바닥을 찍을 때와 체인에 감겨 올라가는 동안 |
| 톱날 | `Trap_SawSpin` | 도는 동안 반복하며 가까울수록 커진다 |
| 대화 | `UI_Dialogue` | `UIDialogueController`가 다음 대사로 넘어갈 때 재생 |

### 신규 적과 보스

신규 적 4종의 `Hurt`·`Death`는 각 Prefab의 `MonsterSoundEmitter`에 연결했다. 공격 소리는 [연결한 사운드 표](../../../Character/Work/Result/Enemy_And_NPC_Asset_Result.md#연결한-사운드)를 따른다. 보스의 소리는 동작과 타격 시점에 맞춰 [기존 재생 구조](../../Architecture/Sound_Architecture.md#agent-소리)로 연결했다.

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

### 바닥별 발걸음 구성

바닥을 고르는 방법과 클래스는 [사운드 구조](../../Architecture/Sound_Architecture.md#바닥-고르기)를 따른다.

| 바닥 | 발걸음 2개 · 착지 1개 | 배정 위치 |
| --- | --- | --- |
| 풀 | `SFX_Footstep_1·2`, `SFX_Land` | 숲과 V1·V3·V6의 풀밭, 미지정 바닥 |
| 흙 | `SFX_Footstep_Dirt_1·2`, `SFX_Land_Dirt` | F6의 불탄 전투장 |
| 돌 | `SFX_Footstep_Stone_1·2`, `SFX_Land_Stone` | F5 사당, V1·V3·V6의 포장길, V2 예배당, V4 지하, V5 종탑, V6 석조 무덤 위, V7 납골당, 성 전체 |
| 나무 | `SFX_Footstep_Wood_1·2`, `SFX_Land_Wood` | F2 통나무, F3 큰 나무와 발판, F4 망루, FT 전체, V1 통로, V3 지붕, V4 마루, V5 발판, C3 도개교 |
| 얕은 물 | `SFX_Footstep_Water_1·2`, `SFX_Land_Water` | F1 개울, F5 물웅덩이, C3 도개교 아래 물길 |

발걸음 클립은 한 걸음씩 자르고 바닥끼리 들리는 크기를 맞춰 `Assets/Prefabs/Agent/Player/Sound/Footstep/`에 둔다.

## 이펙트 그림

벽 파편과 보석 조각은 기존 그림의 픽셀로 만들어 원본과 색이 같다. 만드는 도구는 `PixelfxWork/ProjectBase/`의 `wall-break`, `wall-jump-dust`, `health-shard`에 있다.

## 검증

- 단계마다 Play에서 확인하고 사용자가 확정했다. 세부 기록은 [고정 맵 로그](../../../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md) 47~52절과 [FSM 로그](../../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.146~4.149절에 있다.
- Cue 139개가 모두 Prefab·Scene·에셋 중 하나에 연결돼 있다.
- **남은 확인:** C3 도개교의 발걸음은 지정만 확인하고 밟아 보지 않았다. 체력 조각은 F2와 V3에서만 얻어 봤다. 게임 전체의 음량 균형은 처음부터 끝까지 플레이하며 듣는다.
