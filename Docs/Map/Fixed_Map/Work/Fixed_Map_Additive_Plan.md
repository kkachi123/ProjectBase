# 고정 맵 Additive 구성 계획

## 목표

손으로 배치한 고정 맵을 맵별 Scene으로 만들고, Play 씬(`Play.unity`) 위에 Additive로 로드해 횡스크롤 탐험을 진행한다. Player·카메라·UI는 Play 씬에 유지하고, 문으로 맵을 오가며 Goal에 도달하면 Run을 종료한다.

## 구조와 결정 사항

```text
Title (Managers: DontDestroyOnLoad)
  → Play (Player, 카메라, UI — Run 동안 유지)
      └─ Additive 맵 Scene 1개 (MapRoot, 지형, EntryPoint, Door, CameraBounds, Goal)
```

- Run 동안 Play 씬은 Unload하지 않으며, 동시에 로드된 맵 Scene은 하나다. 맵 Scene에는 맵 데이터만 두고 Player와 상주 시스템은 두지 않는다.
- Player는 Play 씬에 소속시킨다. `PlayerSpawnManager`는 `_playerParent`가 비어 있으면 Active Scene에 생성하므로, Play 씬이 Active인 동안 생성하거나 생성 직후 Play 씬으로 옮긴다.
- 맵 로드 후 Active Scene은 맵 Scene으로 둔다. 맵에서 생성된 오브젝트는 맵과 함께 정리되며, Run 동안 유지할 생성물(투사체·이펙트 풀)은 Play 씬의 부모 아래에 둔다.
- 맵 교체 순서: 페이드 → `GameManager.Pause`로 정지 → 이전 맵 Unload → 새 맵 Additive 로드 → 대상 EntryPoint로 Player 배치·속도 초기화 → 카메라 경계 설정과 즉시 이동 → 재개 → 페이드 해제. 대상 Scene 이름이 잘못되면 현재 맵을 유지하고, 맵 교체 후 입장 위치가 없으면 Run을 끝낸다.
- Global Light는 Play 씬에 두고 맵 Scene에는 넣지 않는다.
- 런타임 참조는 Inspector 할당으로 연결하고, Scene 간 참조는 상주 객체에 등록하는 방식으로 전달한다. `Find`·`GetComponentsInChildren` 같은 탐색은 쓰지 않는다. 맵 오브젝트는 Player를 `Managers.Instance.Player.CurrentPlayer`로 참조하며, 상주 객체의 이벤트를 구독하면 `OnDisable`에서 해제한다.
- Title 복귀는 기존처럼 Single 로드로 처리하므로 맵 Scene도 함께 정리된다. 로더는 현재 맵 기록만 초기화한다.
- 랜덤 맵 생성 코드와 데이터(`MapManager`, `RoomMapFactory`, `MapGenerator`와 하위 클래스, RoomTemplate 카탈로그·프리팹, `RoomMapGeneratorWindow`, EditMode 테스트)는 수정하지 않고 보존한다. `MapManager` 클래스는 남기되 `Managers` 필드와 Title 씬 컴포넌트에서는 분리했다. 랜덤 맵은 이후 로드 시 기존 생성 흐름을 호출하는 맵 Scene으로 연결한다.

## 변경 범위

- `Assets/Scenes/Build/Play.unity`: `EventSystem`·`UIRoot`·`Main Camera`로 구성한 Play 씬이며 Build Settings에 등록돼 있다. Title 씬 `SceneFlowManager._gameScene`을 `Play`로 바꿔 진입한다. `InGameChunk`는 랜덤 맵용 씬으로 유지한다.
- `MapRoot` (추가): 맵 Scene 루트. Inspector의 `_entryPoints`에 할당한 `MapEntryPoint`에서 id로 입장 위치를 찾고, `_cameraBounds`로 카메라 이동 영역을 제공한다. `Awake`에서 `MapSceneLoader`에 자신을 등록한다.
- `MapEntryPoint` (추가): 맵 입장 위치와 id. 지면 위에 두고 `MapRoot._entryPoints`에 할당한다.
- `MapSceneLoader` (추가, Title 씬 `Managers` 오브젝트에 부착): 이전 맵 Unload 후 새 맵을 Additive로 로드하고, 로드 중 등록된 `MapRoot`의 Scene을 Active Scene으로 지정한다. Build Settings에 없거나 `MapRoot`가 등록되지 않으면 `Error`에 사유를 남긴다.
- `MapDoor` (추가, `IInteractable`): `_targetScene`, `_targetEntryId`, `_isLocked`. 상호작용 시 `AdventureRunManager.TravelTo`로 맵을 교체한다.
- `AdventureRunManager`: `StartRun`에서 `Map.GenerateMap()` 대신 시작 맵(`_startMapScene`, `_startEntryId`) 로드를 기다린 뒤 EntryPoint 위치에 Player를 생성한다. 실패 처리는 기존 `FailStartRun`을 따른다.
- `MapCheckpoint` (추가): 같은 오브젝트의 `MapEntryPoint`를 리스폰 위치로 기록한다. 리스폰은 체크포인트 맵을 다시 로드하고 Player를 새로 생성하며, 맵 상태는 초기화하고 인벤토리는 유지한다.
- `CameraFollow2D`, `CameraManager`: 맵별 카메라 경계 설정(`SetBounds`)과 경계 안 제한을 추가한다. 순간 이동은 `ResetCameraPosition`이 경계를 적용해 처리한다.
- `MapParallaxLayer` (추가): 맵 배경 레이어를 카메라 위치에 비례해 배치한다. 카메라는 `Managers.Instance.Camera.CurrentCamera`로 참조한다.
- 맵 Scene: 구성 규칙은 [고정 맵 Scene 제작 가이드](../ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)를 따른다. 단계에서 추가되는 맵 구성 요소(Door, 카메라 경계, 배경, 체크포인트)는 구현 시 가이드에 반영한다.

## 핵심 단계

- [x] **Play 씬:** `InGameChunk` 구성을 복사한 `Play.unity`를 만들고 Build Settings에 등록했다.
- [x] **최소 경로:** `MapRoot`·`MapEntryPoint`·`MapSceneLoader`와 시작 맵 `Map_Start`(지면, `Start` 입장 위치, Goal)를 만들고 `StartRun` 교체와 `_gameScene` 전환을 적용했다. Play에서 Title → `Map_Start` 입장 → 가상 입력으로 Goal 도달 → 클리어 메시지 → Title 복귀, 재시작, 없는 맵 이름의 실패 복귀를 확인했다. Title → 시작 맵 → Goal → Title이 동작한다.
- [x] **맵 이동:** `MapDoor`·`TravelTo`와 교체 순서를 구현하고 `Map_Start`↔`Map_Second` 왕복, 잠긴 문, 잘못된 대상의 실패 처리를 확인했다.
- [x] **카메라:** `MapRoot._cameraBounds` 경계 제한, 맵 진입 시 경계 안 즉시 이동, `MapParallaxLayer` 원경·중경을 연결했다.
- [x] **체크포인트·리스폰:** `MapCheckpoint` 기록과 체크포인트 맵 재로드·새 Player 생성 리스폰을 구현하고 맵 간 복귀를 확인했다.
- [ ] **에디터 실행 보조:** 맵 Scene만 연 상태에서 Play하면 Play 씬과 함께 실행되도록 한다.

## 검증 기준

- Title에서 시작하면 시작 맵의 EntryPoint에 Player가 서고 조작할 수 있으며 Console 오류가 없다.
- 문 상호작용 시 페이드 중 맵이 교체되고, Player가 대상 EntryPoint에 낙하 없이 서며 카메라가 미끄러지지 않는다. 로드된 맵 Scene은 항상 하나다.
- 맵을 여러 번 왕복해도 Player·카메라·UI가 같은 인스턴스로 유지되고 Missing Reference 오류가 없다.
- 카메라가 맵 경계 밖을 비추지 않는다.
- Goal 도달 시 Title로 돌아가고, 다시 시작해도 정상 동작한다.
- 잘못된 Scene 이름이나 없는 EntryPoint로 시작하면 오류를 남기고 Title로 돌아간다.
- 랜덤 맵 EditMode 테스트가 기존과 같이 통과한다.

