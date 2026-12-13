# 사운드 매칭표

`SoundCue`별로 연결된 클립을 정리한 표다. 소리를 들어 보고 맞으면 확인 칸을 `[x]`로 바꾼다. 클립 교체는 Cue 에셋(`Assets/Prefabs/@Data/Sound/{Cue}.asset`)의 `Clips` 목록만 바꾸면 되고, 목록에 여러 개를 넣으면 재생할 때마다 하나를 무작위로 고른다. 사운드 경로는 `Assets/@tempAssets/9_Sound/` 기준이다.

새로 고른 클립은 Import 설정(Vorbis 0.7, 효과음 Decompress On Load·Mono, 배경음 Streaming, 44.1kHz 이하)과 Cue 음량을 맞춰야 한다. 재생 구조와 규칙은 [사운드 구조](Architecture/Sound_Architecture.md)를 따른다.

## 연결 현황

### 배경음
-- 다듬기 단계에서 배경음은 던전 컨셉을 고려하여 설정한다. 배경사운드(바람소리), 배경음악등이 구분될수 있음.

| 확인 | Cue | 재생 시점 | 연결 위치 | 음량 | 사운드 경로 | 메모 |
| --- | --- | --- | --- | --- | --- | --- |
| [v] | `BGM_Title` | Title 화면 | Title Scene `SceneBgm` | 0.6 | `Fantasy Music Suite/Ancient Ruins (Calm) Full.wav` (127.76s) |  |
| [v] | `BGM_Forest` | 맵 1·2·3·5 | 각 맵 Scene `SceneBgm` | 0.78 | `Fantasy Music Suite/Exploring Ambient Loop.wav` (72.0s) |  |
| [v] | `BGM_Shrine` | 맵 4 동굴 사당 | Map_04 `SceneBgm` | 0.69 | `Fantasy Music Suite/Cathedral Long Loop.wav` (64.0s) |  |
| [v] | `BGM_Boss` | 맵 6 보스방 | Map_06 `SceneBgm` | 1.0 | `Fantasy Music Suite/Combat Loop.wav` (39.27s) |  |
| [v] | `BGM_Ending` | 엔딩 화면 | Play Scene `EndingScreen` | 0.48 | `Empire Game/Empire Game/Ambience_Loops/Empire_Game_Ambience_Loop_Music_Sad_Loss_Full_Cm_95.wav` (28.0s) |  |

### UI

| 확인 | Cue | 재생 시점 | 연결 위치 | 음량 | 사운드 경로 | 메모 |
| --- | --- | --- | --- | --- | --- | --- |
| [v] | `UI_Move` | 버튼 선택 이동 | Title·Play Scene `UIButtonSound` | 0.75 | `Empire Game/Empire Game/Menu_UI/Empire_Game_Menu_User_Interface_UI_Navigation_1_Click_Snap_Tone.wav` (0.13s) |  |
| [v] | `UI_Confirm` | 버튼 결정 | Title·Play Scene `UIButtonSound` | 1.0 | `Empire Game/Empire Game/Menu_UI/Empire_Game_Menu_User_Interface_UI_Select_1_Stone_Rock_Hit_Click.wav` (0.4s) |  |
| [ ] | `UI_Pause` | 일시정지 열기 | Play Scene `PauseController` | 0.44 | `Empire Game/Empire Game/Menu_UI/Empire_Game_Menu_User_Interface_Open_Paper_Quest_Log_3_UI_Crinkle_Map_1.wav` (1.07s) -> -> Empire_Game_Menu_User_Interface_UI_Wooden_Tab_Navigation_Turn_Page_Click_4 로 변경 |  |
| [v] | `UI_Cancel` | `Esc`로 닫기, 장비 화면 뒤로 버튼, Title 새 게임 확인 창 `Deny` | Play·Title Scene `PauseController`·`UIButtonSound` | 1.0 | `Empire Game/Empire Game/Menu_UI/Empire_Game_Menu_User_Interface_UI_Cancel_1_Stone_Rock_Metal_Hit.wav` (0.35s) |  |

### Player·월드

| 확인 | Cue | 재생 시점 | 연결 위치 | 음량 | 사운드 경로 | 메모 |
| --- | --- | --- | --- | --- | --- | --- |
| [v] | `SFX_Jump` | 점프 | Player `PlayerSoundEmitter` | 1.0 | `Footsteps Pack Expanded/Loops/Jumps/Jump01.wav` (0.87s)<br>`Footsteps Pack Expanded/Loops/Jumps/Jump03.wav` (0.56s)<br>`Footsteps Pack Expanded/Loops/Jumps/Jump05.wav` (0.59s) |  |
| [v] | `SFX_Land` | 낙하 후 착지 | Player `PlayerSoundEmitter` | 0.48 | `Footsteps Pack Expanded/Loops/Jumps/Jump08.wav` (1.34s)<br>`Footsteps Pack Expanded/Loops/Jumps/Jump10.wav` (1.4s)<br>`Footsteps Pack Expanded/Loops/Jumps/Jump21.wav` (1.22s) |  |
| [v] | `SFX_Footstep` | 지상 이동(달리기 클립의 발 닿는 프레임, 0.167초 간격) | Player `PlayerSoundEmitter` | 1.0 | `Footsteps Pack Expanded/SingleSteps/GrassSteps/GrassSteps01.wav` (0.39s)<br>`Footsteps Pack Expanded/SingleSteps/GrassSteps/GrassSteps04.wav` (0.48s)<br>`Footsteps Pack Expanded/SingleSteps/GrassSteps/GrassSteps07.wav` (0.52s)<br>`Footsteps Pack Expanded/SingleSteps/GrassSteps/GrassSteps08.wav` (0.29s)<br>`Footsteps Pack Expanded/SingleSteps/GrassSteps/GrassSteps10.wav` (0.37s) |  |
| [ ] | `SFX_Dash` | Dash | Player `PlayerSoundEmitter` | 0.68 | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Movement_Woosh_Wind_Fly_Transition_1.wav` (2.31s)<br>`Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Movement_Woosh_Wind_Fly_Transition_2.wav` (1.45s)-> 2로만 |   |
| [v] | `SFX_AttackSwing` | 공격 휘두르기 | Player `PlayerSoundEmitter` | 0.84 | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Sword_Swing_Dry.wav` (1.5s)<br>`Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Sword_Weapon_Swing_Ring.wav` (1.37s)<br>`Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Sword_Weapon_Swing_Ring_2.wav` (1.37s)<br>`Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Sword_Weapon_Swing_Ring_3.wav` (1.37s) |  |
| [ ] | `SFX_AttackHit` | 공격 적중 | Player `PlayerSoundEmitter` | 0.9 | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Bloody_Hit.wav` (1.5s)<br>`Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Weapon_Blood_Hit_1.wav` (1.25s)<br>`Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Weapon_Blunt_Hit.wav` (1.71s) |  |
| [ ] | `SFX_Damaged` | Player 피격 | Player `PlayerSoundEmitter` | 0.74 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Character_Male_Grunt.wav` (0.37s) | **교체 필요** |
| [ ] | `SFX_Death` | Player 사망 | Player `PlayerSoundEmitter` | 0.73 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Character_Scream.wav` (2.0s) | **교체 필요** |
| [ ] | `SFX_Checkpoint` | 체크포인트 등록(체력 회복) | `MapCheckpoint` Prefab | 0.99 | `Ancient Game/Ancient_Game_16bit/Tribal_Game/Ancient_Game_Singing_Bowl_Healer_Tone_1.wav` (5.12s) | **교체 필요** |
| [ ] | `SFX_Pickup` | 보물상자 열기 | `AbilityPickup`·`EquipmentPickup` Prefab | 1.0 | `Empire Game/Empire Game/Chests_Doors/Empire_Game_Chest_Open_Treasure_Loot_Lock_Unlock_1.wav` (2.17s) |  |
| [ ] | `SFX_Door` | 문 이동 | `MapDoor` Prefab | 1.0 | `Empire Game/Empire Game/Chests_Doors/Empire_Game_Door_Wooden_Interior_Open_Quick_Handling_1.wav` (1.37s)<br>`Empire Game/Empire Game/Chests_Doors/Empire_Game_Door_Wooden_Interior_Open_Quick_Handling_2.wav` (1.87s)<br>`Empire Game/Empire Game/Chests_Doors/Empire_Game_Door_Wooden_Interior_Open_Quick_Handling_3.wav` (2.49s) |  |

### 몬스터

| 확인 | Cue | 재생 시점 | 연결 위치 | 음량 | 사운드 경로 | 메모 |
| --- | --- | --- | --- | --- | --- | --- |
| [ ] | `Goblin_Attack` | Goblin 공격 | Goblin `MonsterSoundEmitter` | 1.0 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Orc_Grunt_1.wav` (0.62s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Orc_Grunt_2.wav` (0.48s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Orc_Grunt_3.wav` (0.6s) | **교체 필요** |
| [ ] | `Goblin_Hurt` | Goblin 피격 | Goblin `MonsterSoundEmitter` | 0.85 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Grunt_1.wav` (0.62s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Grunt_2.wav` (0.81s) |  |
| [ ] | `Goblin_Death` | Goblin 사망 | Goblin `MonsterSoundEmitter` | 0.92 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Orc_Death_1.wav` (0.94s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Orc_Death_2.wav` (1.86s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Orc_Death_3.wav` (1.33s) |  |
| [ ] | `Skeleton_Attack` | Skeleton 공격 | Skeleton `MonsterSoundEmitter` | 1.0 | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Dagger_1_Knife_Weapon_Slash_Attack.wav` (0.54s)<br>`Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Dagger_2_Knife_Weapon_Slash_Attack.wav` (0.6s) |  |
| [ ] | `Skeleton_Hurt` | Skeleton 피격 | Skeleton `MonsterSoundEmitter` | 0.95 | `Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Object_Hit_1.wav` (2.0s)<br>`Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Object_Hit_2.wav` (1.62s)<br>`Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Object_Hit_3.wav` (2.5s) |  |
| [ ] | `Skeleton_Death` | Skeleton 사망 | Skeleton `MonsterSoundEmitter` | 0.85 | `Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Object_Hit_4_Break.wav` (2.12s)<br>`Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Object_Hit_5_Break.wav` (2.12s)<br>`Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Object_Hit_6_Break.wav` (2.19s) |  |
| [ ] | `FlyingEye_Attack` | FlyingEye 공격 | FlyingEye `MonsterSoundEmitter` | 0.81 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Voice_Snarl.wav` (1.87s) | **교체 필요** |
| [ ] | `FlyingEye_Hurt` | FlyingEye 피격 | FlyingEye `MonsterSoundEmitter` | 0.83 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Voice_Hit.wav` (1.73s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Voice_Hit_2.wav` (1.19s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Voice_Hit_3.wav` (1.27s) | **교체 필요** |
| [ ] | `FlyingEye_Death` | FlyingEye 사망 | FlyingEye `MonsterSoundEmitter` | 0.59 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Voice_Death_Grunt.wav` (1.0s) | **교체 필요** |

### 보스

| 확인 | Cue | 재생 시점 | 연결 위치 | 음량 | 사운드 경로 | 메모 |
| --- | --- | --- | --- | --- | --- | --- |
| [ ] | `Boss_Attack` | 보스 공격 | DemonSlime `MonsterSoundEmitter` | 0.89 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Voice_Growl.wav` (2.5s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Voice_Growl_2.wav` (1.25s)<br>`Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Voice_Growl_3.wav` (1.28s) |  |
| [ ] | `Boss_Hurt` | 보스 피격 | DemonSlime `MonsterSoundEmitter` | 0.99 | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Gore_Impact_Bubble_Pop.wav` (1.25s)<br>`Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Gore_Impact_Bubble_Pop_2.wav` (1.37s) |  |
| [ ] | `Boss_Death` | 보스 사망 | DemonSlime `MonsterSoundEmitter` | 0.66 | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Muffled_Gore_Explosion.wav` (1.5s) |  |
| [ ] | `Boss_Engage` | 보스 전투 시작 | DemonSlime `BossEngageSoundEmitter` | 0.95 | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Roar_1.wav` (4.0s) |  |

### 함정

| 확인 | Cue | 재생 시점 | 연결 위치 | 음량 | 사운드 경로 | 메모 |
| --- | --- | --- | --- | --- | --- | --- |
| [ ] | `Trap_SpikeHeadImpact` | SpikeHead 내리찍기 | `SpikeHead` Prefab | 0.79 | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Big_Impact.wav` (2.0s)<br>`Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Heavy_Deep_Hit.wav` (3.56s) |  |
| [ ] | `Trap_PlatformCrumble` | 떨어지는 발판 무너짐 | `FallingPlatform` Prefab | 0.72 | `Ancient Game/Ancient_Game_16bit/Crafting/Ancient_Game_Stone_Rubble_Movement_1.wav` (0.8s) | **교체 필요** |

## 교체 후보

교체가 필요한 항목의 후보다. 파일 이름으로 고른 것이라 들어 보고 정한다. 고른 후보는 선택 칸을 `[x]`로 바꾼다.

### `Goblin_Attack` — Goblin 공격

| 선택 | 사운드 경로 | 길이 |
| --- | --- | --- |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Sword_Swing_Dry.wav` | 1.5s |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Throwing_Dagger_Whoosh_Knife_Weapon_2_Deep.wav` | 1.64s |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Throwing_Dagger_Whoosh_Knife_Weapon_3.wav` | 1.61s |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Throwing_Dagger_Whoosh_Knife_Weapon_4.wav` | 1.95s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Breath_and_Growl_2.wav` | 2.34s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Breath_and_Growl_3.wav` | 0.78s |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Shield_Bash_Wood_Metal_Weapon_Impact_Fight_Knight_1.wav` | 0.59s |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Shield_Bash_Wood_Metal_Weapon_Impact_Fight_Knight_2.wav` | 1.35s |

### `SFX_Damaged` — Player 피격

| 선택 | 사운드 경로 | 길이 |
| --- | --- | --- |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Impact.wav` | 2.0s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Object_or_Creature_Hit.wav` | 1.42s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Object_or_Creature_Hit_2.wav` | 1.42s |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Blood_Squirt_1_Wet_Squish_Blood_Gore_Impact.wav` | 0.57s |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Blood_Squirt_2_Wet_Squish_Blood_Gore_Impact.wav` | 0.47s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Character_Scream_2.wav` | 3.0s |

### `SFX_Death` — Player 사망

| 선택 | 사운드 경로 | 길이 |
| --- | --- | --- |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Dead_Body_Drop_1_Cloth_Leather_Impact_Foley_Collapse.wav` | 0.77s |
| [ ] | `Empire Game/Empire Game/Warfare/Empire_Game_Warfare_Dead_Body_Drop_2_Cloth_Leather_Impact_Foley_Collapse.wav` | 0.68s |
| [ ] | `Empire Game/Empire Game/Settlement_Alerts/Empire_Game_Settlement_Alert_Defeat_1_Drum_Hit_Flag.wav` | 1.98s |
| [ ] | `Empire Game/Empire Game/Settlement_Alerts/Empire_Game_Settlement_Alert_Defeat_2_Alert_Drum_Negative_Bum_Bum_Notification_1.wav` | 4.59s |
| [ ] | `Empire Game/Empire Game/Settlement_Alerts/Empire_Game_Settlement_Alert_Defeat_2_Tone_Sword_Fight_Dead_Body_Impact.wav` | 2.64s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Character_Scream_2.wav` | 3.0s |

### `Trap_PlatformCrumble` — 떨어지는 발판

| 선택 | 사운드 경로 | 길이 |
| --- | --- | --- |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gear/Ancient_Game_Gadget_or_Quest_Item_Crumble.wav` | 1.04s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gear/Ancient_Game_Gadget_or_Quest_Item_Crumble_2.wav` | 1.04s |
| [ ] | `Empire Game/Empire Game/Menu_UI/Empire_Game_Menu_User_Interface_UI_Building_Transition_Crumble_Stone_Metal_1_Subtle.wav` | 1.23s |

### `SFX_Checkpoint` — 체크포인트(체력 회복)

| 선택 | 사운드 경로 | 길이 |
| --- | --- | --- |
| [ ] | `Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Heal_Essence_1.wav` | 5.62s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Fantasy_Heal_Essence_2.wav` | 3.75s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Heal_Character_2_Magic_Spell.wav` | 2.87s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Heal_Character_3_Magic_Spell.wav` | 2.87s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Heal_Character_4_Electric_Magic_Spell.wav` | 2.87s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Heal_Character_Magic_Spell.wav` | 2.87s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Heal_1.wav` | 3.0s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Heal_2.wav` | 2.31s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Golden_Sparkle_Achievement_1.wav` | 4.0s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Golden_Sparkle_Achievement_2_Shing.wav` | 4.0s |

### `FlyingEye_Attack` — FlyingEye 공격

| 선택 | 사운드 경로 | 길이 |
| --- | --- | --- |
| [ ] | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Monster_Attack_Breath.wav` | 0.88s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Fantasy/Ancient_Game_Dark_Fantasty_Whoosh.wav` | 4.0s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Dark_Magic_Whoosh.wav` | 2.62s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Dark_Magic_Whoosh_1.wav` | 11.87s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Dark_Magic_Whoosh_Spell.wav` | 2.37s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Dark_Magic_Whoosh_Spell_2.wav` | 3.25s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Magic/Ancient_Game_Dark_Magic_Whoosh_Spell_3.wav` | 3.25s |

### `FlyingEye_Hurt` — FlyingEye 피격

| 선택 | 사운드 경로 | 길이 |
| --- | --- | --- |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Bubble.wav` | 1.62s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Bubble_2.wav` | 1.62s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Bubble_3.wav` | 2.0s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Gore_Impact_Bubble_Pop.wav` | 1.25s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Gore_Impact_Bubble_Pop_2.wav` | 1.37s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Groan_1.wav` | 0.62s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Monster_Voice/Ancient_Game_Creature_Groan_2.wav` | 0.54s |

### `FlyingEye_Death` — FlyingEye 사망

| 선택 | 사운드 경로 | 길이 |
| --- | --- | --- |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_GoreBubble_Pop_3_Juicy.wav` | 1.5s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Blood_Explosion.wav` | 1.62s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Bright_Gore_Explosion.wav` | 2.5s |
| [ ] | `Ancient Game/Ancient_Game_16bit/Gore_and_Warfare/Ancient_Game_Smash_Spider.wav` | 1.87s |

## 연결하지 않은 재생 지점

| 확인 | 대상 | 상태 |
| --- | --- | --- |
| [ ] | 톱날 회전음 | 맞는 클립 없음. 계속 나는 소리라 거리 처리가 필요 |
| [ ] | 지름길 문 열림음 | 맵 다듬기 기간에 문 그래픽과 함께 연결 |
