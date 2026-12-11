# 고정 맵 Scene 로드 구조

Run은 상주하는 Play 씬 위에 고정 맵 Scene 하나를 Additive로 로드한다. Player·카메라·UI는 Play 씬에, 지형·입장 위치·문·맵 오브젝트는 맵 Scene에 둔다. 이 문서는 현재 구현된 시작 맵 로드, 문을 통한 맵 이동, Player 배치, 카메라 경계·패럴랙스, 체크포인트 리스폰과 에디터 실행 보조를 설명한다. 도입 전후 비교는 [고정 맵 Additive 구성 결과](../Work/Result/Fixed_Map_Additive_Result.md)에 있다.

## 도입 의도

이전 Run은 `AdventureRunManager`가 `MapManager.GenerateMap()`으로 RoomTemplate 기반 랜덤 맵을 `InGameChunk` 씬 안에 생성했다. 랜덤 생성 완성에 시간이 걸려, 손으로 배치한 맵으로 횡스크롤 탐험을 먼저 진행하도록 Run의 맵 공급 방식을 바꿨다.

- 맵마다 Scene을 나눠 배치·조명·충돌을 독립적으로 편집한다.
- Player·카메라·UI를 Play 씬에 유지해 맵 교체에도 같은 인스턴스를 사용한다.
- 랜덤 맵 코드와 데이터는 수정하지 않고 보존하며, `MapManager`만 `Managers`와 Title 씬에서 분리했다.

변경 전 기준은 `1ac2db38e`다. 변경 이력은 [고정 맵 로그](../Refactoring_Log/Fixed_Map_Refactoring_Log.md)를 참고한다.

## 구현 내용

### Scene 구성

```text
Title (Managers: DontDestroyOnLoad — SceneFlowManager, MapSceneLoader, AdventureRunManager …)
  → Play (EventSystem, UIRoot, Main Camera, Global Light 2D, Player)
      └─ Additive 맵 Scene 1개 (MapRoot, Grid/Ground, EntryPoint, MapDoor, 체크포인트·몬스터·보스 등) — Active Scene
```

| 대상 | 위치 | 역할 |
| --- | --- | --- |
| `SceneFlowManager` | Title `Managers` | Title↔Play 전환과 페이드·로딩. Play 로드 후 `StartRun`을 기다리고, `Playing`이 아니면 Title로 돌아간다. |
| `AdventureRunManager` | Title `Managers` | Run 상태와 시작·종료 분기 조정. 시작 맵(`_startMapScene`)과 입장 id(`_startEntryId`)를 가지며, `Start`에서 아래 절차 객체를 조립하고 코루틴으로 실행한다. 공개 API(`StartRun`, `TravelTo`, `EndRun`, `FailRun`)는 호출부가 그대로 사용한다. |
| `MapEntryService` | Run 절차(C#) | 맵 Scene 교체, 입장 위치 확인, 카메라 경계 설정. 입장 위치를 `EntryPosition`으로 남긴다. |
| `RunPlayerSpawner` | Run 절차(C#) | Player 생성, Play 씬 이동, 한 프레임 뒤 등록·카메라 연결. |
| `MapTravelFlow` | Run 절차(C#) | 문 이동 절차. |
| `RespawnFlow` | Run 절차(C#) | 사망 복귀 절차. 체크포인트 맵 재로드와 Player 재생성. |
| `ScreenTransition` | Run 절차(C#) | 페이드·일시정지 시작(`Cover`)과 재개·페이드 해제(`Reveal`) 공용 처리. |
| `MapSceneLoader` | Title `Managers` | 맵 Scene 하나의 Unload·Additive 로드와 Active Scene 지정. |
| `MapRoot` | 맵 Scene 루트 | `Awake`에서 로더에 자신을 등록한다. Inspector의 `_entryPoints`에서 id로 입장 위치를 반환한다. |
| `MapEntryPoint` | 맵 Scene | 입장 id와 위치. |
| `CameraFollow2D`·`CameraManager` | Play 씬 카메라·Title `Managers` | 대상 추적과 순간 이동. 현재 맵의 경계(`SetBounds`) 안으로 카메라 위치를 제한한다. |
| `MapParallaxLayer` | 맵 Scene 배경 | 카메라 위치에 비례해 배경 레이어를 배치한다. |
| `FixedMapPlayModeStarter` | Editor 스크립트 | 맵 Scene을 연 상태의 Play를 Title 시작 + 열린 맵 Run 시작으로 바꾼다. |
| `MapCheckpoint` | 맵 Scene | Player가 닿으면 체력을 회복하고 같은 오브젝트의 `MapEntryPoint` id를 `WorldState.SetCheckpoint`로 기록한다. |
| `CheckpointAnimatorIndicator` | 맵 Scene | 월드 상태의 현재 체크포인트인지를 표시 Animator의 `IsCurrent`로 넘긴다(현재면 파란 물, 아니면 빨간 물). |
| `MapDoor` | 맵 Scene | `IInteractable`. 상호작용 시 `_targetScene`·`_targetEntryId`로 `TravelTo`를 호출한다. `_lock`(`DoorLock`)이 있으면 `TryPass()`가 허용할 때만 이동한다. |
| `DoorLock`·`ShortcutDoorLock` | 맵 Scene | 문 통과 조건 계약과 지름길 구현. 지름길은 여는 쪽에서 처음 통과할 때 개방을 기록하고, 잠긴 쪽은 개방 전 안내 대사를 재생한 뒤 막는다. |
| `BossEndingTrigger` | 맵 Scene(보스방) | 보스가 죽고 사망 연출이 끝나 사라지면 지연 시간 뒤 `EndRun`을 호출한다. |
| `PlayerSpawnManager` | Run 하위 | Player 생성·등록·제거. 생성된 Player는 Play 씬으로 옮긴다. |

### 클래스 관계

```mermaid
classDiagram
    direction TB
    class SceneFlowManager {
        +StartGame()
        +GoToTitle()
    }
    class AdventureRunManager {
        -string _startMapScene
        -string _startEntryId
        +bool IsTraveling
        +StartRun() IEnumerator
        +TravelTo(sceneName, entryId) bool
        -ClearRunObjects()
    }
    class MapDoor {
        -string _targetScene
        -string _targetEntryId
        -DoorLock _lock
        +Interact()
    }
    class MapSceneLoader {
        +MapRoot CurrentMap
        +Register(map)
        +Unregister(map)
        +Load(sceneName) IEnumerator
        +Clear()
    }
    class MapRoot {
        -MapEntryPoint[] _entryPoints
        +GetEntryPosition(id) Vector3
    }
    class MapEntryPoint {
        +string Id
    }
    class PlayerSpawnManager {
        +Spawn(position) PlayerController
        +MoveCurrentPlayer(position)
        +RegisterCurrentPlayer()
        +ClearCurrentPlayer()
    }
    class MapEntryService {
        +Vector3 EntryPosition
        +Enter(sceneName, entryId) IEnumerator
    }
    class RunPlayerSpawner {
        +Spawn(position, playScene) IEnumerator
    }
    class MapTravelFlow {
        +Travel(sceneName, entryId) IEnumerator
    }
    class RespawnFlow {
        +Respawn(sceneName, entryId, playScene) IEnumerator
    }
    class ScreenTransition {
        +Cover(pauseFirst) IEnumerator
        +Reveal()
    }
    SceneFlowManager --> AdventureRunManager : StartRun 대기
    AdventureRunManager --> MapEntryService : 시작 맵
    AdventureRunManager --> RunPlayerSpawner : 시작 Player
    AdventureRunManager --> MapTravelFlow : TravelTo
    AdventureRunManager --> RespawnFlow : FailRun
    MapTravelFlow --> ScreenTransition
    MapTravelFlow --> MapEntryService
    RespawnFlow --> ScreenTransition
    RespawnFlow --> MapEntryService
    RespawnFlow --> RunPlayerSpawner
    MapEntryService --> MapSceneLoader : Load
    RunPlayerSpawner --> PlayerSpawnManager : Spawn
    MapRoot ..> MapSceneLoader : Awake 등록 / OnDestroy 해제
    MapSceneLoader --> MapRoot : CurrentMap
    MapRoot o-- MapEntryPoint
    MapDoor --> AdventureRunManager : TravelTo
```

Scene 간 참조는 직렬화할 수 없으므로 맵 Scene의 `MapRoot`가 상주 로더에 자신을 등록한다. 런타임 탐색(`Find`, `GetComponentsInChildren`)은 사용하지 않는다.

### Run 시작 순서

1. `SceneFlowManager`가 Play를 Single로 로드하고 `StartRun`을 기다린다.
2. `StartRun`이 Play 씬이 Active인 동안 Global Light를 준비하고 Play 씬을 기록한다.
3. 시작 위치를 정한다. 월드 상태에 체크포인트가 있으면(이어하기) 그 맵·입장 id, 없으면 `_startMapScene`·`_startEntryId`다. 리스폰도 같은 규칙을 쓴다. `MapEntryService.Enter`가 `MapSceneLoader.Load`로 그 맵을 로드하고 `MapRoot.GetEntryPosition`으로 입장 위치를 얻은 뒤 `MapRoot.CameraBounds`를 카메라 경계로 지정한다.
4. 로더는 이전 맵을 Unload한 뒤 새 맵을 Additive로 로드하고, 로드 중 등록된 `MapRoot`의 Scene을 Active Scene으로 지정해 `CurrentMap`에 둔다.
5. `RunPlayerSpawner.Spawn`이 입장 위치에 Player를 생성하고, 부모가 없으면 Play 씬으로 옮긴다. 한 프레임 뒤(첫 State 진입 후) Player 등록·카메라 연결을 한다.
6. 대화 UI 연결, `GameManager.Reset` 후 `Playing`으로 바꾼다.

### 맵 이동 순서

`MapDoor.Interact` → `AdventureRunManager.TravelTo(scene, entryId)`. `Playing`이 아니거나 이미 이동 중이면 무시하고, 아니면 `IsTraveling`을 켜고 `MapTravelFlow.Travel`을 실행한다.

1. `ScreenTransition.Cover(pauseFirst: true)`가 `GameManager.Pause`(timeScale 0)로 Player·몬스터·물리를 멈춘 뒤 화면을 페이드한다.
2. `MapEntryService.Enter`로 맵을 교체하고 입장 위치를 얻는다.
3. `PlayerSpawnManager.MoveCurrentPlayer`가 생성 시 받아 둔 Player의 `Rigidbody2D` 위치와 Transform을 옮기고 속도를 0으로 만든다. FSM 코드는 사용하지 않는다.
4. `CameraManager.ResetCameraPosition`으로 카메라를 입장 위치에 즉시 맞춘다.
5. `ScreenTransition.Reveal`로 재개·페이드 해제 후 `AdventureRunManager`가 `IsTraveling`을 해제한다.

Run 절차에는 실패 복구 경로를 두지 않는다. 맵 제작 중 생길 수 있는 오류는 원인이 드러나게 남긴다: Build Settings에 없는 Scene은 Unity 로드 오류, 문·체크포인트의 입장 id 오타는 `MapRoot.GetEntryPosition`의 오류 로그(위치는 `MapRoot` 위치로 대체)로 확인한다.

Run 종료는 보스방의 `BossEndingTrigger`가 `EndRun`을 호출해 시작하며, `EndingScreen`의 Title로 버튼을 누르면 Title로 돌아간다. 일시정지 화면의 Title로는 `ClearRun` 뒤 Title로 이동하며 따로 저장하지 않는다. Run 종료 시 `ClearRunObjects`가 대화 등록 해제, Player 제거, 로더 기록 초기화를 한다. Title 복귀는 Single 로드이므로 맵 Scene도 함께 내려가고, 로더는 기록만 비운다.

### 체크포인트와 리스폰

- `MapCheckpoint` Trigger에 현재 Player의 Rigidbody가 닿으면 `Health.RestoreFull()`로 체력을 채우고 `Managers.World.SetCheckpoint(맵 Scene 이름, 입장 id)`를 호출한다. 닿을 때마다 회복하며, 같은 체크포인트는 다시 저장하지 않는다. 체크포인트는 월드 상태에 있어 변경 시 저장 파일에 기록된다. 체크포인트 오브젝트의 `MapEntryPoint`는 `MapRoot._entryPoints`에도 할당돼 있어야 한다.
- Player 사망 애니메이션이 끝나면 `PlayerController.OnDeathFinished`가 기존대로 `FailRun`을 호출한다. `_respawnOnDeath`가 켜져 있으면 `RespawnFlow`, 꺼져 있으면 게임 오버 → Title 흐름을 탄다.
- `RespawnFlow.Respawn`: `ScreenTransition.Cover(pauseFirst: false)`로 페이드 후 정지 → 이전 Player 제거 후 한 프레임 대기 → `MapEntryService.Enter(체크포인트)`로 맵 재로드(월드 상태에 체크포인트가 없으면 Run 시작 맵·입장 id) → `RunPlayerSpawner.Spawn`으로 새 Player 생성·등록·카메라 연결 → `Reveal`. `AdventureRunManager`가 실행 동안 `IsTraveling`을 켠다.
- 같은 맵이어도 다시 로드하므로 몬스터·문·맵 아이템은 초기 상태가 된다. 인벤토리·장비는 상주 `TestPlayerManager`에 있어 유지된다. HUD와 몬스터는 `OnPlayerChanged`로 새 Player에 다시 연결된다.
- Player 입력은 `TestPlayerManager.RegisterPlayer`가 Player와 함께 등록하고 `UnregisterPlayer`가 함께 해제한다. 이전 Player는 제거 전에 등록을 해제하므로 새 Player의 입력 등록과 겹치지 않는다.

### 카메라 경계와 패럴랙스

- `MapRoot._cameraBounds`(월드 Rect)가 카메라 화면이 벗어나지 않을 영역이다. 지형 Tilemap의 바깥 테두리에 맞춘다.
- `CameraFollow2D`는 Orthographic 크기와 화면 비율로 화면 절반 크기를 구해 목표 위치를 경계 안으로 제한한다. 경계가 화면보다 좁은 축은 경계 중앙에 고정한다. 추적(`LateUpdate`)과 순간 이동(`SnapTo`) 모두 같은 제한을 쓴다.
- 경계는 `MapEntryService.Enter`가 맵 로드 직후 지정하므로 시작과 문 이동 모두 첫 위치부터 경계가 적용된다.
- `MapParallaxLayer`는 배치 위치를 기준으로 `위치 = 기준 + (카메라 − 기준) × factor`를 매 프레임 계산한다. 이동량을 누적하지 않아 맵 진입 때 카메라가 순간 이동해도 배경이 같은 결과 위치에 놓인다. `[DefaultExecutionOrder(100)]`로 카메라 추적 이후에 실행한다.

### 에디터 실행 보조

- `FixedMapPlayModeStarter`는 Play 진입(`ExitingEditMode`) 때 Active Scene 루트에 `MapRoot`가 있고 Build Settings에 등록돼 있으면 `EditorSceneManager.playModeStartScene`을 Title로 지정한다. 맵 이름과 입장 id는 도메인 리로드를 넘도록 `SessionState`에 둔다.
- Play 진입 후 `Managers.Instance`가 준비되고 `SceneFlow`가 Title 상태가 되면 `AdventureRunManager.SetStartMap(맵, 입장 id)` 후 `SceneFlow.StartGame()`을 호출한다. 이후 흐름은 Title 버튼으로 시작한 Run과 같다.
- 입장 id는 선택한 `MapEntryPoint`, 없으면 `MapRoot._entryPoints`의 첫 유효 항목이다. 맵 Scene은 Play 중 디스크에서 다시 로드되므로, 저장하지 않은 변경이 있으면 저장 여부를 묻고 취소하면 Play를 취소한다.
- Play가 끝나면(`EnteredEditMode`) 시작 Scene 지정과 대기 값을 지운다. `SetStartMap`은 실행 중인 컴포넌트 값만 바꾸므로 Play 종료 후 Title의 `_startMapScene` 설정은 그대로다. 같은 Play 안에서 Title로 돌아가 다시 시작하면 지정한 맵에서 시작한다.

### 맵 Scene 소속 규칙

- 맵 로드 후 Active Scene은 맵 Scene이므로, Run 중 부모 없이 생성된 오브젝트는 맵 Scene에 속해 맵과 함께 정리된다.
- Player는 Play 씬에 속해 맵 교체 시 유지된다.
- Global Light는 `StartRun`이 맵 로드 전에 `Managers.Lighting`으로 준비하므로 Play 씬에 속하고 맵 교체에도 유지된다. 맵 Scene에는 Global Light를 넣지 않는다.

맵 Scene 제작 규칙은 [고정 맵 Scene 제작 가이드](../ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)를 따른다.

## 개선 효과와 검증 근거

### 개선 효과

- Run이 랜덤 생성 클래스 대신 Scene 이름과 입장 id만으로 시작 맵을 정한다. 맵 추가는 Scene 제작과 Build Settings 등록으로 끝난다.
- 맵 Scene과 Play 씬의 소속이 분리돼 맵을 교체해도 Player·카메라·UI·조명을 다시 만들지 않는다.
- 시작·문 이동·리스폰이 같은 `MapEntryService`를 사용해 맵 로드·입장 위치·카메라 경계 처리가 한 곳에 있다.
- Run 절차가 역할별 클래스(`MapEntryService`, `RunPlayerSpawner`, `MapTravelFlow`, `RespawnFlow`, `ScreenTransition`)로 나뉘어 `AdventureRunManager`는 Run 상태와 분기만 조정한다. 이동·리스폰의 화면 가림 처리는 `ScreenTransition` 하나를 공유한다.
- 맵마다 카메라 경계를 Inspector 값으로 정해 맵 밖 빈 공간이 보이지 않는다.
- 맵 Scene을 연 채로 Play해도 정상 Run과 같은 초기화로 그 맵에 진입한다.
- 사망이 Run 종료 대신 체크포인트 복귀로 이어지며, Player 생성 경로(`RunPlayerSpawner`)를 시작과 리스폰이 공유한다.

### 검증 근거

- Title → Play + `Map_Start` Additive 진입: Active Scene은 `Map_Start`, Player는 Play 씬 `(0, 0.86)`에 섰다.
- 가상 입력으로 Goal까지 이동 → `Completed` → 클리어 메시지 확인 → Title 복귀 후 맵·Player·로더 기록이 비워졌다. 재시작도 정상 동작했다.
- `MapManager` 분리 후 시작 흐름을 다시 확인했고 새 Console 오류는 없었다.
- 문 상호작용으로 `Map_Start`↔`Map_Second`를 10회 이상 왕복했다. 로드된 맵은 항상 하나였고 Player·카메라·UI·Global Light의 인스턴스가 같았다. Player는 입장 위치 지면(y 0.86)에 섰고 카메라는 이동 직후 입장 위치를 비췄다.
- 잠긴 문은 이동하지 않았다. `Map_Second`의 Goal 도달 후 Title 복귀와 재시작을 확인했다.
- Run 절차 분리 후 시작, 문 왕복 4회, 사망 리스폰, 클리어 후 Title 복귀를 다시 확인했고 Console 오류는 없었다.

- 화면 비율 16:9(화면 절반 폭 8.89)에서 경계 x −12~33, y −3~9인 맵의 카메라가 x −3.11~24.11, y 2~4로 제한됐다. 문 이동 직후 카메라는 입장 위치의 경계 안 좌표(−3.11, 2)였고 배경 레이어는 계산 위치와 같았다.
- 체크포인트 없이 사망하면 시작 위치, `Map_Second` 체크포인트 기록 후 `Map_Start`에서 사망하면 `Map_Second` 체크포인트(1, 0.86)에 새 Player가 체력 10으로 생성됐다. 로드된 맵은 하나였고 입력·HUD·카메라가 새 Player에 연결됐다.
- `Map_Second`를 연 상태의 Play에서 선택한 `Checkpoint_Mid`(1, 0.86)와 선택이 없을 때 `FromStart`(−8, 0.86)로 진입했고 Managers·HUD·조명·입력이 초기화됐다.

세부 기록은 [고정 맵 로그](../Refactoring_Log/Fixed_Map_Refactoring_Log.md)를 참고한다.
