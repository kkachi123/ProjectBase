# 고정 맵 Scene 로드 구조

Run은 상주하는 Play 씬 위에 고정 맵 Scene 하나를 Additive로 로드한다. Player·카메라·UI는 Play 씬에, 지형·입장 위치·Goal은 맵 Scene에 둔다. 이 문서는 현재 구현된 시작 맵 로드와 Player 배치를 설명한다. 맵 이동·카메라 경계 등 계획 중인 기능은 [고정 맵 Additive 구성 계획](../Work/Fixed_Map_Additive_Plan.md)을 따른다.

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
  → Play (EventSystem, UIRoot, Main Camera, Player)
      └─ Additive 맵 Scene 1개 (MapRoot, Grid/Ground, EntryPoint, Goal) — Active Scene
```

| 대상 | 위치 | 역할 |
| --- | --- | --- |
| `SceneFlowManager` | Title `Managers` | Title↔Play 전환과 페이드·로딩. Play 로드 후 `StartRun`을 기다리고, `Playing`이 아니면 Title로 돌아간다. |
| `AdventureRunManager` | Title `Managers` | Run 수명. 시작 맵(`_startMapScene`)과 입장 id(`_startEntryId`)로 맵 로드 → Player 생성 → UI·카메라·조명 연결을 조율한다. |
| `MapSceneLoader` | Title `Managers` | 맵 Scene 하나의 Unload·Additive 로드와 Active Scene 지정. 실패 사유를 `Error`에 남긴다. |
| `MapRoot` | 맵 Scene 루트 | `Awake`에서 로더에 자신을 등록한다. Inspector의 `_entryPoints`에서 id로 입장 위치를 반환한다. |
| `MapEntryPoint` | 맵 Scene | 입장 id와 위치. |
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
        +StartRun() IEnumerator
        -ClearRunObjects()
    }
    class MapSceneLoader {
        +MapRoot CurrentMap
        +string Error
        +Register(map)
        +Unregister(map)
        +Load(sceneName) IEnumerator
        +Clear()
    }
    class MapRoot {
        -MapEntryPoint[] _entryPoints
        +TryGetEntry(id, out position) bool
    }
    class MapEntryPoint {
        +string Id
    }
    class PlayerSpawnManager {
        +Spawn(position) PlayerController
        +RegisterCurrentPlayer()
        +ClearCurrentPlayer()
    }
    SceneFlowManager --> AdventureRunManager : StartRun 대기
    AdventureRunManager --> MapSceneLoader : Load
    AdventureRunManager --> PlayerSpawnManager : Spawn
    MapRoot ..> MapSceneLoader : Awake 등록 / OnDestroy 해제
    MapSceneLoader --> MapRoot : CurrentMap
    MapRoot o-- MapEntryPoint
```

Scene 간 참조는 직렬화할 수 없으므로 맵 Scene의 `MapRoot`가 상주 로더에 자신을 등록한다. 런타임 탐색(`Find`, `GetComponentsInChildren`)은 사용하지 않는다.

### Run 시작 순서

1. `SceneFlowManager`가 Play를 Single로 로드하고 `StartRun`을 기다린다.
2. `StartRun`이 Play 씬을 기록한 뒤 `MapSceneLoader.Load(_startMapScene)`를 호출한다.
3. 로더가 이전 맵을 Unload하고 Build Settings 등록을 확인한 뒤 맵을 Additive로 로드한다. 로드 중 등록된 `MapRoot`의 Scene 이름이 일치하면 Active Scene으로 지정하고 `CurrentMap`에 둔다. 아니면 `Error`를 남기고 Scene을 Unload한다.
4. `MapRoot.TryGetEntry(_startEntryId)` 위치에 Player를 생성하고, 부모가 없으면 기록한 Play 씬으로 옮긴다.
5. 한 프레임 뒤 `IsReady`를 확인하고 Player 등록, 대화 UI·카메라·조명 연결, `GameManager.Reset` 후 `Playing`으로 바꾼다.

실패하면 `FailStartRun`이 사유를 기록하고 `ClearRunObjects`(대화 등록 해제, Player 제거, 로더 기록 초기화)를 호출한다. `SceneFlowManager`는 `Playing`이 아니면 Title로 돌아간다. Title 복귀는 Single 로드이므로 맵 Scene도 함께 내려가고, 로더는 기록만 비운다.

### 맵 Scene 소속 규칙

- 맵 로드 후 Active Scene은 맵 Scene이므로, Run 중 부모 없이 생성된 오브젝트는 맵 Scene에 속해 맵과 함께 정리된다.
- Player는 Play 씬에 속해 맵 교체 시 유지된다.
- 현재 `LightingManager`는 Global Light가 없으면 Active Scene에 생성하므로 Global Light는 맵 Scene에 속한다.

맵 Scene 제작 규칙은 [고정 맵 Scene 제작 가이드](../ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)를 따른다.

## 개선 효과와 검증 근거

### 개선 효과

- Run이 랜덤 생성 클래스 대신 Scene 이름과 입장 id만으로 시작 맵을 정한다. 맵 추가는 Scene 제작과 Build Settings 등록으로 끝난다.
- 맵 Scene과 Play 씬의 소속이 분리돼 맵 교체 기능을 Player·UI 재생성 없이 추가할 수 있다.
- 로드 실패(Build Settings 누락, `MapRoot` 누락, 입장 id 누락)가 사유와 함께 기존 실패 경로로 처리된다.

### 검증 근거

- Title → Play + `Map_Start` Additive 진입: Active Scene은 `Map_Start`, Player는 Play 씬 `(0, 0.86)`에 섰다.
- 가상 입력으로 Goal까지 이동 → `Completed` → 클리어 메시지 확인 → Title 복귀 후 맵·Player·로더 기록이 비워졌다. 재시작도 정상 동작했다.
- 없는 맵 이름으로 시작하면 Build Settings 누락 오류를 남기고 Title로 돌아갔다.
- `MapManager` 분리 후 시작 흐름을 다시 확인했고 새 Console 오류는 없었다.

세부 기록은 [고정 맵 로그](../Refactoring_Log/Fixed_Map_Refactoring_Log.md#1-play-씬과-최소-경로)를 참고한다. 랜덤 맵 EditMode 테스트는 이번 변경 후 실행하지 않았다.
