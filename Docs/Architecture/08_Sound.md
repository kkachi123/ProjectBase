# 사운드 재생 구조

[목차](README.md) · 이전: [07 UI](07_UI.md)

재생 지점은 언제 어떤 `SoundCue`를 낼지만 정하고, 재생과 음량 적용은 상주하는 `Managers.Sound`(`SoundManager`)가 맡는다. Cue 클립 점검·교체는 Editor 전용 [점검 창](#점검-창)에서 한다.

## 규칙

- Agent의 소리는 Agent 이벤트를 구독하는 전용 Emitter가 낸다. FSM State에는 재생 코드를 넣지 않는다.
- 효과음은 기본적으로 위치와 상관없이 같은 크기로 들린다. 화면 밖에서도 작동하는 함정은 [거리에 따른 소리](#거리에-따른-소리)를 쓴다.

## 재생 핵심

```mermaid
flowchart LR
    Points["재생 지점<br>Agent Emitter · 직접 재생 지점"] -- "Play / PlayAt / PlayBgm" --> SM[SoundManager]
    SM --> Sfx["효과음 AudioSource ×8"]
    SM --> Bgm["배경음 AudioSource ×2"]
    Cue[("SoundCue<br>클립 목록 · 음량")] -.-> Points
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `SoundCue` | `Managers/SoundManager` | 재생 지점 하나의 클립 목록·음량 SO. 재생할 때마다 클립 하나를 무작위로 고른다. 에셋은 `Assets/Prefabs/@Data/Sound/`. |
| `SoundManager` | `Managers/SoundManager` | Title `Managers/SoundManager`. 효과음 재생(`Play`, 위치가 있는 `PlayAt`), 배경음 교차 전환, 채널 음량 적용. |
| `SoundFalloff` | `Managers/SoundManager` | 화면 중앙에서 떨어진 거리로 크기와 좌우 비율을 계산하는 값. `SoundManager`의 `_falloff`에서 조정한다. |
| `SustainedSoundEmitter` | `Managers/SoundManager` | 켜져 있는 동안 소리 하나를 자기 AudioSource로 이어서 낸다. 반복 여부와 거리 적용 여부를 Inspector에서 정한다. |
| `SoundChannel` | `Managers/SoundManager` | 음량 채널 `Master`·`Bgm`·`Sfx`. |

- **효과음:** 쉬는 AudioSource를 먼저 쓰고, 8개가 모두 재생 중이면 가장 먼저 시작한 소리를 끊는다.
- **배경음:** 실제 시간 1초 동안 교차 전환해 일시정지 중에도 진행된다. 같은 Cue면 전환하지 않아 같은 곡을 쓰는 맵끼리는 끊기지 않는다.
- **음량:** Cue 음량 × 채널 음량 × 전체 음량. 배경음과 이어지는 소리는 바로, 나머지 효과음은 다음 재생부터 적용된다. AudioMixer는 쓰지 않는다.

## 거리에 따른 소리

```mermaid
flowchart TD
    Once["한 번 나는 소리<br>ArrowTrapLauncher · ArrowTrapProjectile · SpikeHeadTrap"] -- "PlayAt(Cue, 위치)" --> SM[SoundManager]
    Long["이어지는 소리<br>SustainedSoundEmitter"] -- "ApplyOutputAt(AudioSource, Cue, 위치)" --> SM
    SM -- "화면 중앙과의 차이" --> Fall[SoundFalloff]
```

- **크기:** 화면 중앙에서 4유닛 안은 그대로, 16유닛부터는 들리지 않는다. 그 사이는 고르게 줄어든다. 화면 좌우 끝(약 9유닛)에서는 절반이 조금 넘는다.
- **좌우:** 가로로 9유닛 떨어지면 그쪽으로 0.5만큼 치우친다.
- **한 번 나는 소리:** 재생을 시작할 때의 위치로 정한다. 들리지 않을 거리면 재생하지 않아 다른 소리를 끊지 않는다.
- **이어지는 소리:** 프레임마다 다시 계산하므로 가까워지면 커진다. 효과음 AudioSource 8개를 쓰지 않아 다른 소리에 끊기지 않는다. 일시정지하면 멈추고 재개하면 이어진다.

| `SustainedSoundEmitter`를 쓰는 곳 | 켜져 있는 때 | 반복 | 거리 적용 |
| --- | --- | --- | --- |
| `Saw` Prefab | 항상 | 예 | 예 |
| `Fire`·`Castle_FlameJet` Prefab | `FireTrap`이 불을 켠 동안 | 아니요(2초) | 예 |
| `SpikeHead` Prefab | `SpikeHeadTrap`이 시작점으로 올라가는 동안 | 예 | 예 |
| `FallenGiant` Prefab의 `SmiteChargeSound` | `FallenGiant_Smite` 클립이 오브젝트를 켠 0.40~2.96초 | 아니요(2.54초) | 아니요 |

거인의 다른 클립은 `SmiteChargeSound`를 켜지 않으므로 그로기나 사망으로 클립이 바뀌면 소리도 멈춘다.

## Agent 소리

```mermaid
flowchart LR
    subgraph P["Player"]
        PC["PlayerController<br>StateChanged"] --> PSE[PlayerSoundEmitter]
        PH["AgentAttackBox2D<br>Performed · HitLanded"] --> PSE
        PHP["Health<br>Damaged · Died"] --> PSE
        FR["AnimationFootstepRelay<br>Stepped"] --> PSE
    end
    subgraph MB["Monster·Boss"]
        AH["EnemyAttackHandler<br>AttackBegan"] --> MSE[MonsterSoundEmitter]
        AC["Health<br>Damaged · Died"] --> MSE
        BE["BossEngagement<br>EntranceStarted"] --> BSE[BossEngageSoundEmitter]
        BI["BossEngagement<br>IsEngaged"] --> BBE[BossBarrierSoundEmitter]
    end
    PSE --> SM[SoundManager]
    MSE --> SM
    BSE --> SM
    BBE --> SM
```

| Emitter | 위치·부착 | 내는 소리 |
| --- | --- | --- |
| `PlayerSoundEmitter` | `FSM/Player/Handler`, Player Prefab | 점프·벽 점프·벽 붙기·Dash 진입(State별 목록), 낙하나 미끄러짐 후 착지와 발걸음([바닥](#바닥-고르기)에 따라 다름), 공격 휘두르기(`Performed`), 적중(`HitLanded`, 여럿이 맞아도 한 번), 피격·사망 |
| `MonsterSoundEmitter` | `FSM/Agent/Handler`, `BasicMonster`·`BasicFlyingMonster`·`Cinder`·`HighPriest`·`FallenKing`·`FallenGiant` | 공격 시작(`IEnemyAttackEvents.AttackBegan`), 피격, 사망. 공격음은 공격 SO의 `_startSound`, 피격·사망 Cue는 변형 Prefab에서 지정한다. |
| `BossEngageSoundEmitter` | `FSM/Boss/Controller`, `HighPriest`·`FallenKing`·`FallenGiant` | 처음 등장을 시작할 때 등장음 1회. 잿불 악마의 등장음은 입을 벌리는 장에 맞춰 클립의 `AnimationSoundRelay`가 낸다 |
| `BossBarrierSoundEmitter` | `Map/FixedMap`, F6·V7·C5의 `BossArena` | 교전이 시작되어 장벽이 닫힐 때마다 `SFX_BossBarrier` 1회 |
| `BossStaggerFeedback` | `FSM/Boss/Controller`, `Cinder`·`HighPriest`·`FallenKing`·`FallenGiant` | 그로기 상태 진입 때 `Boss_Stagger` 1회 |
| `BossPhaseChangeFeedback` | `FSM/Boss/Controller`, `HighPriest` | 페이즈 전환 모션에서 불이 터질 때 `HighPriest_FirePillar` 1회 |

- 공격음은 Attack State 진입 때 `EnemyAttackHandler.BeginAttack`이 시작한 공격의 Cue를 낸다. 공격마다 Cue가 달라 같은 대상도 공격별 소리가 다르다. 보스 연계 공격은 단계마다 State에 다시 들어가므로 단계마다 낸다. `_startSound`가 비어 있으면 내지 않는다. 대사제의 성화 탄환은 시작음을 비우고 발사 순간의 `HighPriest_HolyFire_Launch`만 쓴다. 바닥 성화는 바닥을 찍는 순간 `HighPriest_Slam`을 낸다(`BossPillarRowSO`). 불기둥은 솟을 때마다 `HighPriest_PillarBurst`를 낸다(`FirePillar2D`). 내리꽂기의 큰 불기둥도 같다. 내리꽂기는 시작음 `HighPriest_Teleport`에 더해 바닥에 꽂히는 순간 `HighPriest_Slam`을 낸다(`BossDiveAttackSO`). 후속 공격(불덩이·어깨 탄환)은 투사체가 소리를 낸다.
- 보스 공격은 시작음과 별도로 타격 순간 소리를 낸다. 공용 기반 `GroundedBossBoxAttackSO`의 `_impactSound`를 타격 적용(`ApplyHit`·`TryApplyHitOnce`) 때 재생하며, 적중 여부와 관계없이 난다. 콤보·던지기·포효는 타격 프레임, 도약은 실제 착지 순간이다. 착지 없이 시간 초과로 끝나면 내지 않는다. 거인의 주먹, 쓸기, 번개 내려찍기(`RootedBossStrikeSO`)는 첫 판정이 시작될 때 한 번 낸다.
- 왕이 쓰러지며 가슴에 칼이 박히는 소리(`FallenKing_Impale`)는 `FallenKing_Collapse` 클립의 1.5초 Event를 `AnimationSoundRelay`가 받아 낸다. 거인의 심장이 폭발하는 소리(`FallenGiant_Burst`)와 왕의 검이 돌무더기에 꽂히는 소리(`FallenGiant_SwordFall`)도 `FallenGiant_Death` 클립의 1.05초와 1.94초 Event로 낸다. 잿불 악마의 불이 꺼지고 몸이 무너지는 소리(`Cinder_Collapse`)는 `Cinder_Death`의 0.54초 Event로 낸다. Event로 시작한 효과음은 동작이 끊겨도 끝까지 난다. 동작과 함께 멈춰야 하는 소리는 거인의 번개(`FallenGiant_SmiteCharge`)처럼 [`SustainedSoundEmitter`](#거리에-따른-소리)를 클립이 켜고 끄게 한다. 사망음은 쓰러지기 시작할 때 Emitter가 따로 낸다.
- 투사체(`AgentProjectile2D`)는 `ProjectileDataSO`의 `LaunchSound`를 발사(`Initialize`) 때, `HitSound`를 대상이나 장애물에 부딪힐 때 낸다. `LaunchSound`가 비어 있거나 수명이 다해 사라질 때는 내지 않는다. 보스 불덩이·어깨 탄환(한 발마다)과 FlyingEye 원거리 탄이 같은 경로를 쓰며, FlyingEye 탄은 준비음만 쓰려고 `LaunchSound`를 비워 둔다. 부채꼴 발사는 첫 탄만 발사음을 낸다. 한 점에 모이는 탄은 다섯 발이 동시에 부딪히므로 가운데 탄만 발사음과 적중음을 낸다.
- 맞은 쪽 Emitter가 자기 피격 Cue를 낸다. 적은 휘두르기 소리만 내고, Player는 적중할 때 낮은 타격음(`SFX_HitImpact`)을 더해 대상과 관계없이 때린 느낌을 준다. Player의 휘두르기 소리는 타격 판정과 함께 시작하므로, 클립은 0.05초 안에 가장 커지게 만든다. 피격 목소리는 따로 두지 않는다.
- 피격음은 체력이 줄 때마다 내며 처치·사망 타격도 포함한다. 사망은 `IsDead`가 될 때 내므로 처치 타격에서는 피격음과 사망음이 함께 난다.

## 직접 재생 지점

자기 동작이 일어날 때 Inspector에 지정한 Cue를 바로 재생한다.

| 분류 | 컴포넌트 | 재생 시점 |
| --- | --- | --- |
| 배경음 | `SceneBgm`(`Managers/SoundManager`) | Title·맵 Scene 시작 |
| 진행에 따라 바뀌는 배경음 | `ProgressSceneBgm`(`Progression/Condition`) | 맵 시작과 진행 조건 변경, 연결된 보스의 교전 시작·종료 때 갱신한다. F6은 진입 전 숲 음악, V7은 마을 음악을 재생하고, 교전 중에는 보스별 전투 음악으로 바꾼다. 처치 조건을 만족하면 처치 후 음악이 우선한다. 맵이 내려가면서 끝난 교전에는 반응하지 않는다. |
| 최종 보스전의 배경음 | `BossArenaBgm`(`Map/FixedMap`) | C5의 전투 구역이 잠기는 순간 왕의 곡으로 바꾼다. 입장할 때는 `SceneBgm`이 성 탐색 곡을 재생한다. 처치를 기록하지 않는 보스전이라 처치 조건이 필요한 `ProgressSceneBgm`을 쓰지 않는다. |
|  | `ThroneHallCollapse`(`Map/FixedMap`) | 왕이 사라지고 홀이 폭풍으로 바뀌는 순간 거인의 곡으로 바꾼다. 잠금은 왕에서 거인까지 유지되어 그 사이에 탐색 곡이 나오지 않는다. |
|  | `EndingScreen`(`Managers/UIManager/InGameUI`) | 엔딩 표시 |
| UI | `UIButtonSound`(`Managers/UIManager`) | 버튼 선택 이동·결정. 취소·뒤로 버튼은 결정 Cue가 `UI_Cancel`이다. |
|  | `PauseController`(`Managers/UIManager/InGameUI/Pause`) | 일시정지 열기, `Esc`로 닫기 |
|  | `AdventureMenuController`(`Managers/UIManager/InGameUI/AdventureMenu`) | 모험 화면 열기와 닫기 |
|  | `UIDialogueController`(`Managers/UIManager/InGameUI/Dialogue`) | 다음 대사로 넘어갈 때. 대화를 열고 닫을 때는 내지 않는다 |
| 맵·함정 | `MapCheckpoint`·`MapDoor`(`Map/FixedMap`), `OneTimePickup`(`Progression/Pickup`), `FallingPlatformFeedback`(`Trap`) | 체크포인트 등록, 문 이동, 획득, 발판 붕괴 |
| 거리에 따라 들리는 함정 | `ArrowTrapLauncher`·`ArrowTrapProjectile`(`Projectile/TrapBullet`), `SpikeHeadTrap`(`Trap`) | 화살을 쏠 때와 벽·바닥에 박힐 때, 스파이크 헤드가 바닥을 찍을 때. 화살이 Player를 맞히면 Player의 피격음만 난다 |
| 문의 잠금 | `DoorLock`·`ShortcutDoorLock`(`Map/FixedMap`) | 막혔을 때 `SFX_Locked`, 지름길을 처음 열 때 `SFX_Gate`. 처음 열 때는 `MapDoor`의 문 이동음도 함께 난다 |
| 레버와 연동 장치 | `Lever`(`Map/FixedMap`), `ProgressMoverSoundEmitter`(`Progression/Condition`) | 레버를 당길 때. 문이나 다리가 움직이기 시작할 때(`ProgressMover.MoveStarted`). 맵에 들어와 자리를 맞출 때는 내지 않는다 |
| 벽·길 안내 | `BreakableWallFeedback`·`BossExitGuide`(`Map/FixedMap`), `SealedPickupNotice`·`PickupSealReveal`(`Progression/Pickup`) | 금 간 벽이 맞거나 부서질 때, 보스 처치 뒤 등불이 켜질 때마다, 잠긴 무기 조각에 상호작용할 때와 잠금이 풀릴 때 |

## 발걸음 경로

```mermaid
flowchart LR
    Clip["MOVE 클립<br>OnFootstep(발 번호) Event"] --> Relay["AnimationFootstepRelay<br>Player의 Visual"]
    Relay -- "Stepped(발 번호)" --> PSE["PlayerSoundEmitter<br>지상 · 속도 · 착지 후 시간 확인"]
    PSE -- "바닥의 발걸음 · 착지 Cue" --> SM[SoundManager]
```

- Player `MOVE` 클립(0.64초 반복)은 두 발이 닿는 0초·0.32초에 `OnFootstep` Event가 있고, 정수 인자로 발 번호 0·1을 넘긴다. Animation Event는 Animator가 있는 오브젝트로만 오므로 `AnimationFootstepRelay`가 C# 이벤트로 넘긴다.
- `PlayerSoundEmitter`는 지상 상태이고, 수평 속도가 `_footstepMinSpeed`(0.5) 이상이며, 착지 후 `_landFootstepBlock`(0.15초)이 지났을 때만 낸다. 대기·이동 Blend Tree에서는 멈춰 있어도 이동 클립 Event가 올 수 있어 속도로 거른다.

### 바닥 고르기

발걸음과 착지음은 낼 때마다 `PlayerGroundSurface.Sounds`에 물어 밟은 바닥의 것을 쓴다.

```mermaid
flowchart TD
    Ask["PlayerSoundEmitter<br>발걸음 · 착지"] -- "Sounds" --> Find[PlayerGroundSurface]
    Foot["GroundDetector<br>밟은 Collider · 접촉 위치"] --> Find
    Find --> Zone{"접촉 위치에<br>바닥 구역이 있는가"}
    Zone -- "있음" --> ZS["구역의 GroundSurface"]
    Zone -- "없음" --> PS{"밟은 Collider의 부모에<br>GroundSurface가 있는가"}
    PS -- "있음" --> NS["가장 가까운 GroundSurface<br>발판, 없으면 맵 기본"]
    PS -- "없음" --> DS["Player Prefab의 풀"]
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `GroundSoundSet` | `Managers/SoundManager` | 바닥 한 종류의 발 번호별 발걸음 Cue와 착지 Cue를 담는 SO. 에셋은 `Assets/Prefabs/@Data/GroundSound/`. |
| `GroundSurface` | `Map/FixedMap` | 이 오브젝트와 자식 바닥의 `GroundSoundSet` 지정. 맵 루트, 발판, 바닥 구역에 붙인다. |
| `PlayerGroundSurface` | `FSM/Player/Handler`, Player Prefab | 구역, 밟은 바닥, 맵 기본 순서로 소리 세트를 찾는다. |
| `GroundDetector` | `FSM/Agent/Move/2D/Grounded` | 접지 판정과 함께 마지막으로 밟은 Collider와 접촉 위치를 공개한다. 바닥의 종류는 모른다. |

- **바닥 구역:** 타일 지형은 Collider가 하나로 합쳐져 개울이나 포장길을 구별할 수 없다. 그 자리에 `GroundSurface` 레이어의 Trigger를 둔다. `Ground` 레이어에 두면 접지 판정이 구역을 바닥으로 잡는다.
- **맵별 지정:** [맵 제작 Guide의 바닥 소리](../Map/Fixed_Map/ProjectSkill/Fixed_Map_Scene_Creation_Guide.md#바닥-소리)를 따른다.

## 확장

| 추가 대상 | 작업 |
| --- | --- |
| 새 소리 | `SoundCue`를 만들어 재생 지점의 Cue 필드에 연결하고 `Managers.Sound.Play`(배경음은 `PlayBgm`)로 재생한다. |
| 새 Agent 소리 | 해당 Agent 이벤트를 구독하는 Emitter에 추가한다. |
| 발 동작에 맞춘 소리 | 클립의 발 닿는 프레임에 `OnFootstep` Event(정수 인자는 발 번호)를 넣고, Animator 오브젝트에 `AnimationFootstepRelay`를 붙여 Emitter가 `Stepped`를 구독한다. 발 번호마다 Emitter의 Cue 배열에 Cue를 둔다. |
| 새 바닥 | `GroundSoundSet` 에셋을 만들어 바닥의 `GroundSurface`에 지정한다. 코드는 고치지 않는다. |
| 적 공격음 | 공격 SO의 `_startSound`에 Cue를 지정한다. Emitter·Prefab은 고치지 않는다. 보스 지상 공격의 타격음은 `_impactSound`에 지정한다. |
| 투사체 소리 | 투사체 설정(`ProjectileDataSO`)의 `LaunchSound`·`HitSound`에 Cue를 지정한다. 준비음이 발사까지 이어지면 `LaunchSound`는 비워 둔다. `HitSound`는 반드시 채운다. |
| 계속 나거나 도중에 멈춰야 하는 소리 | 대상에 `SustainedSoundEmitter`를 붙이고 Cue를 연결한다. 컴포넌트나 오브젝트를 켜고 끄면 소리도 시작하고 멈춘다. |
| 거리에 따라 작아지는 소리 | `Play` 대신 `PlayAt`에 위치를 함께 넘긴다. |
| 음량 설정 저장 | 저장을 맡는 클래스를 따로 두고 `SoundManager.SetVolume`을 호출한다. |

## 점검 창

`Window/Custom/Sound Cue Auditor`. 모든 Cue의 현재 클립과 후보를 듣고, 후보를 Cue에 넣고, 확인 여부를 기록한다. Editor 전용(`Assets/Editor/Sound/`)이라 빌드 Scene·Prefab은 참조하지 않는다.

```mermaid
flowchart LR
    W[SoundCueAuditorWindow] --> R[("SoundCueReview<br>설명 · 후보 · 확인 · 메모")]
    W --> P["EditorSoundPreview<br>숨긴 AudioSource"]
    W --> A[SoundCueClipApplier]
    A --> Cue[("SoundCue<br>클립 목록 · 음량")]
    A --> Imp["클립 Import 설정"]
```

| 구성 | 책임 |
| --- | --- |
| `SoundCueAuditorWindow` | 창 화면. Cue 목록과 선택한 Cue의 클립·후보·기록을 그리고 버튼 동작을 나머지 구성에 넘긴다. |
| `SoundCueReview` | `Assets/Editor/Sound/SoundCueReview.asset`. Cue별 재생 시점 설명, 후보 클립, 확인 여부, 메모. |
| `EditorSoundPreview` | 편집 모드 미리 듣기. Cue 음량으로 재생하고, 다른 클립을 누르면 이전 소리를 멈춘다. |
| `SoundCueClipApplier` | Cue 클립 추가·교체·빼기와 음량 변경(Undo 가능), 새로 넣는 클립에 Import 규칙 적용. |

**Import 규칙:** Vorbis 품질 0.7. 배경음(이름이 `BGM_`로 시작하는 Cue)은 Streaming, 나머지는 Decompress On Load·Mono. 44.1kHz보다 높으면 44.1kHz로 낮춘다.

### 사용법

1. `Window/Custom/Sound Cue Auditor`를 연다. 툴바의 "미확인만"으로 아직 확인하지 않은 Cue만 보고, 검색 칸으로 이름을 거른다. 툴바에 전체 중 확인한 Cue 수가 보인다.
2. 왼쪽 목록에서 Cue를 고른다. 위쪽 "재생 시점"에 언제·어디서 나는 소리인지 적혀 있다.
3. **현재 클립**의 ▶로 하나씩 듣거나 "게임처럼 재생"으로 게임과 같은 방식(무작위 클립·Cue 음량)으로 듣는다. 다시 누르거나 툴바 "■ 정지"로 멈춘다.
4. **후보**의 ▶로 듣는다. 다른 후보는 Project 창에서 클립을 아래 상자로 끌어 놓아 등록하고, 필요 없는 후보는 ✕로 지운다.
5. 고른 후보를 "추가"(클립 목록에 더해 무작위 재생에 포함) 또는 "교체"(목록을 그 클립 하나로)한다. 현재 클립의 "빼기"로 목록에서 뺀다. 음량 슬라이더로 크기를 맞춘다.
6. 맞으면 "확인"을 켜고, 남길 내용은 메모에 적는다.

- Cue 변경은 Ctrl+Z로 되돌릴 수 있지만, 클립에 적용된 Import 설정은 되돌아가지 않는다.
- Game 창의 "Mute Audio"가 켜져 있으면 미리 듣기 소리도 나지 않는다.
- 새 Cue는 Project 창의 `ProjectRE/Sound/Sound Cue` 메뉴로 만든다. 창 목록에 바로 나타나고, 처음 고를 때 기록이 생긴다.
