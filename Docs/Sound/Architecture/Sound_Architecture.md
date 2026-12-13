# 사운드 재생 구조

재생 지점은 언제 어떤 `SoundCue`를 낼지만 정하고, 실제 재생과 음량 적용은 상주하는 `Managers.Sound`(`SoundManager`)가 맡는다. Agent의 소리는 Agent 이벤트를 구독하는 전용 컴포넌트가 내고, FSM State에는 재생 코드가 없다.

## 구성

```mermaid
classDiagram
    direction TB
    Managers --> SoundManager : Sound
    SoundManager ..> SoundCue : 재생
    SoundManager ..> SoundChannel : 채널 음량
    SceneBgm --> SoundManager : PlayBgm
    EndingScreen --> SoundManager : PlayBgm
    PlayerSoundEmitter --> SoundManager : Play
    PlayerSoundEmitter --> PlayerController : StateChanged 구독
    PlayerSoundEmitter --> AgentMeleeHitHandler2D : Performed·HitLanded 구독
    PlayerSoundEmitter --> AnimationFootstepRelay : Stepped 구독
    MonsterSoundEmitter --> SoundManager : Play
    MonsterSoundEmitter --> AgentController : StateChanged·Health 구독
    BossEngageSoundEmitter --> SoundManager : Play
    BossEngageSoundEmitter --> BossEngagement : Engaged 구독
    UIButtonSound --> SoundManager : Play
    PauseController --> SoundManager : Play
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `SoundCue` | `Managers/SoundManager` | 재생 지점 하나의 클립 목록과 음량(0~1) SO. 클립이 여러 개면 재생할 때마다 하나를 무작위로 고른다. 에셋은 `Assets/Prefabs/@Data/Sound/`에 있다. |
| `SoundManager` | `Managers/SoundManager` | Title `Managers/SoundManager`. 효과음 AudioSource 8개 중 쉬는 것을 먼저 쓰고, 모두 재생 중이면 가장 먼저 시작한 소리를 끊고 재생한다. 배경음은 AudioSource 2개로 실제 시간 1초 동안 교차 전환하고, 같은 Cue면 그대로 둔다. Cue 음량에 전체·채널 음량을 곱한다(배경음은 바로, 효과음은 다음 재생부터). AudioMixer는 쓰지 않는다. |
| `SoundChannel` | `Managers/SoundManager` | 음량 채널 `Master`·`Bgm`·`Sfx`. |
| `SceneBgm` | `Managers/SoundManager` | Title·맵 Scene. 시작할 때 지정한 배경음을 재생한다. |
| `EndingScreen` | `Managers/UIManager/InGameUI` | 엔딩을 띄울 때 엔딩 배경음을 재생한다. |
| `PlayerSoundEmitter` | `FSM/Player/Handler` | Player Prefab. 점프·Dash 진입, 낙하 후 착지, 공격 휘두르기·적중, 체력 감소(피격)·사망 효과음을 낸다. 발걸음은 `Stepped`를 받아 지상 상태이고 수평 속도가 `_footstepMinSpeed`(0.5) 이상이며 착지 후 `_landFootstepBlock`(0.15초)이 지났을 때만 낸다. |
| `AnimationFootstepRelay` | `FSM/Agent/Handler` | Animator가 있는 표시 자식(Player `Knight/UnitRoot`). 이동 클립의 `OnFootstep` Animation Event를 `Stepped` 이벤트로 전달한다. Player `MOVE` 클립(0.333초 반복)은 두 발이 닿는 0초·0.167초에 Event가 있다. |
| `MonsterSoundEmitter` | `FSM/Agent/Handler` | 공통 몬스터 Prefab(`BasicMonster`·`BasicFlyingMonster`)과 `DemonSlime`. 공격 State 진입·피격·사망 효과음을 내고, 종류별 Cue는 변형 Prefab에서 지정한다. |
| `BossEngageSoundEmitter` | `FSM/Boss/Controller` | 보스 교전이 시작될 때(`BossEngagement.Engaged`) 등장 효과음을 한 번 낸다. |
| `UIButtonSound` | `Managers/UIManager` | 버튼 선택 이동·결정(Submit·클릭) 효과음. 취소·뒤로 버튼은 결정 Cue를 `UI_Cancel`로 지정한다. |
| `PauseController` | `Managers/UIManager/InGameUI/Pause` | 일시정지 열기(`UI_Pause`)와 `Esc`로 닫기(`UI_Cancel`) 효과음. |
| 맵·함정 오브젝트 | `Map/FixedMap`·`Progression/Pickup`·`Trap` | `MapCheckpoint`(등록)·`MapDoor`(이동)·`OneTimePickup`(획득)·`FallingPlatform`(붕괴)·`SpikeHeadTrap`(충돌)이 각자의 Cue를 재생한다. `SpikeHeadTrap`은 Sprite가 화면에 보일 때만 재생한다. |

## 흐름

- **효과음:** 위치와 상관없이 같은 크기로 들린다. 동시에 8개를 넘으면 가장 오래 재생 중인 소리가 끊긴다.
- **배경음:** 맵을 옮기면 새 Scene의 `SceneBgm`이 교차 전환을 시작한다. 같은 Cue를 쓰는 맵끼리는 곡이 끊기지 않는다. 일시정지(`timeScale` 0) 중에도 전환이 진행된다.
- **발걸음:** 대기·이동 Blend Tree에서는 멈춰 있어도 이동 클립 Event가 올 수 있어 `PlayerSoundEmitter`가 속도로 거른다. 공중·공격·Dash 중에는 이동 클립이 재생되지 않는다.
- **Managers 없는 Scene:** `InGame`이나 시험 Scene처럼 Managers 없이 실행하면 Agent Emitter와 `SceneBgm`은 재생하지 않는다.

## 확장

| 추가 대상 | 작업 |
| --- | --- |
| 새 효과음 | `SoundCue` 에셋을 만들어 재생 지점 컴포넌트의 Cue 필드에 연결하고 `Managers.Sound.Play`로 재생한다. 배경음은 `PlayBgm`을 쓴다. |
| 새 Agent 소리 | 해당 Agent의 이벤트(`AgentController.StateChanged`, `AgentMeleeHitHandler2D.Performed`·`HitLanded`, `Health`)를 구독하는 전용 컴포넌트에 추가한다. |
| 발 동작에 맞춘 소리 | 클립의 발 닿는 프레임에 `OnFootstep` Event를 넣고, Animator 오브젝트에 `AnimationFootstepRelay`를 붙여 재생 컴포넌트가 `Stepped`를 구독한다. |
| 클립 교체 | Cue의 `Clips` 목록만 바꾼다. 새 클립은 Vorbis 0.7로 Import하고, 배경음은 Streaming, 효과음은 Decompress On Load·Mono로 둔다. 44.1kHz보다 높으면 44.1kHz로 낮춘다. |
| 화면 밖에서 작동하는 오브젝트 | 화면에 보일 때만 재생한다(`SpikeHeadTrap` 방식). |
| 계속 나는 소리 | `SoundManager.Play`는 한 번 재생만 한다. 대상 오브젝트가 자기 AudioSource로 반복 재생하는 컴포넌트를 추가한다. |
| 음량 설정 저장 | 저장·불러오기를 맡는 클래스를 따로 두고 `SoundManager.SetVolume`을 호출한다. |
