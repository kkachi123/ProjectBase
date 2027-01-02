# 고정 맵 작업 로그

고정 맵 Additive 구성의 작업별 판단 근거와 검증 이력을 기록한다. 현재 상태는 [고정 맵 진행 현황](../Fixed_Map_Progress.md), 현재 구조는 [고정 맵 Scene 로드 구조](../Architecture/Fixed_Map_Scene_Loading_Architecture.md)를 기준으로 한다.

## 1. Play 씬과 최소 경로

기준 커밋 `1ac2db38e`. 2026-12-08.

### 결정

- 랜덤 맵 생성 완성 전에 탐험 진행을 확보하려고 손으로 배치한 맵을 맵별 Scene으로 만들고 Play 씬 위에 Additive로 로드한다.
- 기존 `InGameChunk`는 랜덤 맵용으로 남기고 구성을 복사한 `Play.unity`를 새로 만들었다.
- 책임 분리: `SceneFlowManager`는 앱 상태(Title·Play) 전환, `MapSceneLoader`는 맵 Scene 로드 방식, `AdventureRunManager`는 Run의 맵 진입과 Player 배치를 맡는다. Run 실패 처리와 Player 수명이 `AdventureRunManager`에 있으므로 맵 진입 조율도 Run에 둔다.
- Scene 간 참조는 직렬화할 수 없어 `MapRoot`가 `Awake`에서 상주 로더에 등록한다. 초기 구현의 `FindObjectsByType`·`GetComponentsInChildren` 탐색은 Inspector 할당과 등록 방식으로 바꿨다.
- 맵 로드 후 Active Scene을 맵 Scene으로 둬 맵에서 생성된 오브젝트가 맵과 함께 정리되게 했다. Player는 생성 후 Play 씬으로 옮긴다.

### 변경

- 추가: `MapRoot`, `MapEntryPoint`(`Assets/Scripts/Map/FixedMap/`), `MapSceneLoader`(`Assets/Scripts/Managers/MapSceneLoader/`), `Play.unity`, `Maps/Map_Start.unity`.
- `Managers`: `_mapScene` 추가.
- `AdventureRunManager`: `_startMapScene`·`_startEntryId`로 시작 맵 로드 후 입장 위치에 Player를 생성한다. 실패 시 `ClearRunObjects`가 로더 기록까지 비운다.
- Title 씬: `MapSceneLoader` 부착·할당, `SceneFlowManager._gameScene`을 `Play`로, 시작 맵을 `Map_Start`로 설정했다. 저장 시 Title 버튼 3개의 RectTransform 앵커·위치 값이 다시 계산돼 기록됐다.
- Build Settings: `Play`, `Maps/Map_Start` 등록.

### 문제와 해결

- `GridTileGround` RuleTile로 칠한 지면에서 Player가 낙하했다. RuleTile의 기본 충돌 형식이 Sprite라 Composite 경로가 0개였다. Grid 충돌 타일 `SampleSolid`로 교체해 경로 1개를 확인했다.

### 검증

- Title → Play + `Map_Start` Additive 로드. Active Scene `Map_Start`, Player는 Play 씬 `(0, 0.86)`에 섰다.
- 가상 키보드로 오른쪽 이동해 Goal(x≈24.4) 도달 → Run `Completed` → Enter로 클리어 메시지 진행 → Title 복귀. 맵 Scene·Player·로더 기록이 비워졌고 재시작도 정상이었다.
- `_startMapScene`을 `Map_Missing`으로 바꾼 시작에서 `Map scene 'Map_Missing' is not in Build Settings.` 오류 후 Title로 돌아갔다. 설정은 복구했다.
- 시험 중 `SceneFlowManager.GoToTitle()`을 직접 호출하면 Run이 `Playing`으로 남아 다음 `StartRun`이 건너뛰어졌다. 실제 Title 복귀는 Run 종료 경로에서만 호출되므로 현재 동작에는 영향이 없다. Run 밖의 Title 복귀 기능은 `ClearRun`을 먼저 호출해야 한다.
- 게임 Console의 새 오류는 없었다. 가상 입력 장치를 제거했다. 랜덤 맵 EditMode 테스트는 실행하지 않았다.

## 2. MapManager 분리

2026-12-08.

### 결정

- 고정 맵 구성에 코드를 집중하려고 Run에서 쓰지 않는 `MapManager` 연결을 제거했다. 랜덤 맵을 재개할 때 다시 연결할 수 있도록 클래스와 랜덤 맵 코드·데이터는 보존한다.

### 변경

- `Managers`: `_map` 필드와 `Map` 속성 제거.
- `AdventureRunManager`: `CurrentMapInfo`와 맵 정리 인자 제거.
- Title 씬: `Managers` 하위 `MapManager` 오브젝트 삭제. 재연결 시 값은 `_planningSettings` = `Assets/Prefabs/@Data/Map/MapPlanningSettings.asset`, `_goalPrefab` = `Assets/Prefabs/Map/Goals/GoalTrigger/EndLight-EndTrigger.prefab`이었다.

### 검증

- 컴파일 후 Title → `Map_Start` 진입을 다시 확인했고 새 Console 오류는 없었다.

## 3. 맵 이동

기준 커밋 `982f9f10d`. 2026-12-08.

### 결정

- Global Light는 Play 씬 공통으로 둔다. 맵마다 조명을 두면 맵 교체 때 Global Light가 사라지거나 중복되므로, `StartRun`이 맵 로드 전(Play 씬이 Active)에 조명을 준비한다.
- 이동 중 정지는 `GameManager.Pause`(timeScale 0)를 사용한다. Player 입력·물리와 몬스터가 함께 멈추고, 기존 `TryInteract`의 `Playing` 검사로 이동 중 재상호작용도 막힌다.
- 시작과 문 이동이 같은 맵 진입 처리(`EnterMap`)를 쓴다. `TravelTo`는 `Playing`이고 이동 중이 아닐 때만 실행한다.
- 로더는 Build Settings 확인을 현재 맵 Unload 전에 한다. 잘못된 Scene 이름은 현재 맵에서 계속 진행하고, 맵 교체 후 `MapRoot`·입장 위치가 없으면 Run을 끝낸다.
- 순간 이동은 위치와 함께 속도를 초기화해야 한다. 공중·대시 중 문을 사용하면 도착 후 이전 속도가 남기 때문이다. 이 기능 하나로 FSM 조립 코드와 Controller API를 넓히지 않도록, Player를 생성·배치하는 `PlayerSpawnManager`가 생성 시 `Rigidbody2D`를 한 번 받아 직접 처리한다. FSM 코드는 수정하지 않았다.
- 맵과 문·Goal은 기본 2D 오브젝트로 만든다. 처음 문 외형에 사용한 `CastIronArch_0 Variant`와 기존 Goal 프리팹 대신 기본 Square 스프라이트 프리팹을 만들었다.

### 변경

- 추가: `MapDoor`, `Assets/Prefabs/Map/FixedMap/MapDoor.prefab`(Interact 레이어 Trigger 1.5×2.5), `MapGoal.prefab`(`GoalTrigger` Touch, Trigger 1×2), `Maps/Map_Second.unity`.
- `AdventureRunManager`: `TravelTo`, `IsTraveling`, `EnterMap`, `_travelFadeTime`(0.3초). 조명 준비를 맵 로드 전으로 옮겼고 `ClearRunObjects`가 진행 중인 이동을 중단한다.
- `MapSceneLoader`: Build Settings 확인을 Unload 앞으로 옮겼다.
- `PlayerSpawnManager`: 생성 시 `Rigidbody2D`를 받아 두고 `MoveCurrentPlayer`가 Rigidbody 위치·Transform 이동과 속도 0을 함께 처리한다.
- `Map_Start`: Goal 제거, 오른쪽 문(x 29.5)과 `FromSecond` 입장 위치(x 27) 추가. `Map_Second`: 왼쪽 문(x −10), `FromStart` 입장 위치(x −8), 발판 3개, Goal(x 25).
- Build Settings: `Maps/Map_Second` 등록.

### 검증

- Title → `Map_Start`에서 가상 키보드로 오른쪽 이동 후 `E`로 `Map_Second`에 진입했다. Global Light는 Play 씬에 생성됐다.
- 이후 문 `Interact()`를 직접 호출해 10회 이상 왕복했다. 매번 로드된 맵은 하나, Active Scene은 대상 맵이었고 Player·카메라·InGameUI·Global Light의 EntityId가 같았다. Player는 입장 위치 지면(y 0.86), 카메라는 입장 위치에 있었고 timeScale 1, `GameManager.Playing`, 체력 10이었다.
- 잠긴 문은 이동하지 않았다. `Map_Missing`은 오류 후 현재 맵에서 계속 진행했다. 없는 입장 id `Nope`은 오류 후 Run `Failed` → Title로 돌아갔고, 재시작이 정상이었다.
- `Map_Second`의 `MapGoal`에 닿아 Run `Completed` → 클리어 대화 종료 → Title 복귀를 확인했다.
- 게임 Console의 새 오류는 의도한 실패 검증 2건뿐이었다. 검증 중 Unity 창 포커스가 없어 가상 키보드 입력이 게임에 전달되지 않았고, 입력 설정을 메모리에서만 바꿨다가 복원했다. 가상 키보드를 제거했다.
- 순간 이동 방식 변경 후 왕복 3회를 다시 확인했다. 이동 직전 속도를 (6, −12)로 준 경우에도 도착 후 속도가 0이었고, Goal 도달 후 Title 복귀와 새 Console 오류 없음을 확인했다.
- 문 외형·Goal 교체 후 화면 표시는 확인하지 않았다. 랜덤 맵 EditMode 테스트는 실행하지 않았다.

## 4. 카메라 경계와 패럴랙스

기준 커밋 `5ed1eb28b`. 2026-12-09.

### 결정

- 경계는 맵 Scene이 가진 값이므로 `MapRoot`의 Inspector 값(`_cameraBounds`)으로 두고, 맵 진입 공용 처리(`EnterMap`)에서 카메라에 전달한다. 시작과 문 이동이 같은 경로로 경계를 받는다.
- 경계 제한은 추적과 순간 이동이 같은 결과를 내도록 `CameraFollow2D` 한 곳에서 처리한다. 경계가 화면보다 좁으면 중앙에 고정한다.
- 기존 `ParallaxLayer`는 사용처가 없고 `Camera.main`·이동량 누적 방식이라, 맵 진입 순간 이동 시 배경이 밀린다. 고정 맵용 `MapParallaxLayer`를 새로 만들어 카메라 위치로부터 매 프레임 위치를 계산하고, 카메라는 `Managers.Instance.Camera.CurrentCamera`로 참조한다. 기존 클래스는 수정하지 않았다.
- 배경은 기본 2D 오브젝트 규칙에 따라 기본 Square 기둥으로 구성했다.

### 변경

- `CameraFollow2D`: `SetBounds`, `ClearBounds`, `SnapTo` 추가, 추적 위치 경계 제한. `RequireComponent(Camera)`.
- `CameraManager`: `SetBounds` 추가, `ResetCameraPosition`이 `SnapTo`로 경계를 적용.
- `MapRoot`: `_cameraBounds`, `CameraBounds`, 경계 Gizmo.
- `AdventureRunManager.EnterMap`: 입장 위치 확인 후 카메라 경계 지정.
- 추가: `MapParallaxLayer`.
- `Map_Start`·`Map_Second`: 경계를 지형 범위(x −12~33, y −3~9)로 설정하고 `Background/Far`(factor 0.7, `BG_Far`)·`Background/Mid`(factor 0.4, `BG_Mid`) 레이어 배치.

### 검증

- 컴파일 오류 없음. Title → `Map_Start` 시작 시 카메라는 (0, 2)로 경계 아래쪽에 맞춰졌다(화면 비율 1.778, 화면 절반 폭 8.89).
- Player를 x −10, 31로 옮기면 카메라가 x −3.11, 24.11에서 멈췄다. 물리를 멈춘 Player를 y 8에 두면 카메라 y가 4에서 멈췄다.
- `Map_Start` 오른쪽 문 → `Map_Second` 이동 직후 카메라는 (−3.11, 2), 원경·중경 레이어 x는 0.97·5.06으로 계산값과 같았다.
- 게임 화면 캡처 두 장에서 왼쪽 벽 바깥이 보이지 않고 원경·중경이 서로 다른 위치로 이동한 것을 확인했다. 지형은 `SampleSolid` 타일 색상인 흰색으로 표시된다.
- 새 Console 오류는 없었고 경고는 관련 없는 Account API 경고 1건이었다. 실제 키 입력으로 이동하며 화면 떨림을 보는 확인은 하지 않았다.

## 5. 체크포인트와 리스폰

기준 커밋 `918485a4a`. 2026-12-09.

### 결정

- 리스폰은 체크포인트 맵을 다시 로드하고 Player를 새로 생성한다. 맵 상태를 따로 저장하지 않고도 몬스터·문·아이템을 초기화할 수 있고, 사망 상태의 Player FSM·Health를 되돌리는 처리가 필요 없다. HUD와 몬스터는 기존 `OnPlayerChanged` 구독으로 새 Player에 연결된다.
- 인벤토리·장비는 상주 `TestPlayerManager`에 있어 유지된다. 맵 아이템을 다시 얻을 수 있는 문제는 아이템·문 배치 시 맵 오브젝트 상태 저장과 함께 정한다.
- Run 시작 위치를 첫 체크포인트로 둔다. 체크포인트는 같은 오브젝트의 `MapEntryPoint`를 사용해 리스폰도 기존 `EnterMap`·`TryGetEntry` 경로를 탄다.
- FSM 코드는 수정하지 않는다. 사망 완료 시 호출되는 기존 `FailRun`에서 `_respawnOnDeath`에 따라 리스폰과 기존 게임 오버를 나눈다.
- 체크포인트 접촉 판정은 부모 탐색 없이 `Collider2D.attachedRigidbody`와 현재 Player를 비교한다.

### 변경

- 추가: `MapCheckpoint`, `Assets/Prefabs/Map/FixedMap/MapCheckpoint.prefab`(Trigger 1×2, `MapEntryPoint`, 회색 → 활성 시 하늘색 기본 사각형).
- `AdventureRunManager`: `CheckpointScene`·`CheckpointEntryId`, `SetCheckpoint`, `RespawnRoutine`, `_respawnOnDeath`(기본 켜짐), 시작·리스폰 공용 `SpawnPlayer`. `FailRun`이 리스폰으로 분기한다.
- `TestPlayerManager.Unregister`: 등록된 입력과 같을 때만 해제한다. 새 Player 등록 뒤 이전 Player가 제거되며 새 입력이 지워지는 문제를 막는다.
- `MapCheckpoint.Start`: 현재 체크포인트면 맵 재로드 후에도 활성 색으로 표시한다.
- `Map_Second`: `Checkpoint_Mid`(x 1, y 1)를 배치하고 `_entryPoints`에 추가했다.

### 검증

- 체크포인트 없이 `Map_Start`에서 사망 → 새 Player가 시작 위치(0, 0.86)에 체력 10으로 생성됐고 입력·카메라가 새 Player를 가리켰다.
- `Map_Second` 체크포인트 접촉 → 기록과 색 변경 → `Map_Start`로 이동 후 사망 → `Map_Second`가 다시 로드되고 체크포인트(1, 0.86)에 새 Player가 생성됐다. 로드된 맵은 하나였고 HUD 체력 표시가 새 Player Health에 연결됐다. 재로드 후 체크포인트는 활성 색이었다.
- 리스폰 후 Goal 도달 → Title 복귀, 재시작 시 체크포인트가 `Map_Start/Start`로 초기화됐다.
- `_respawnOnDeath`를 Play 중 메모리에서 끄고 사망 → 기존 게임 오버(`Failed`, timeScale 0) → 대화 종료 후 Title 복귀를 확인하고 값을 되돌렸다.
- 사망은 `Health.TakeDamage(999)`로 발생시켰다. 몬스터·함정 피격에 의한 사망과 아이템 재획득은 고정 맵에 해당 배치가 없어 확인하지 않았다. 새 Console 오류는 없었다.

## 6. 에디터 실행 보조

기준 커밋 `efe4e0d28`. 2026-12-09.

### 결정

- 맵 Scene만으로는 `Managers`·Play 씬이 없으므로, 맵 Scene에 임시 부트스트랩을 넣지 않고 Editor 스크립트가 Play 시작 Scene을 Title로 바꾼 뒤 정상 시작 흐름(`StartGame`)을 호출한다. 맵 확인이 실제 Run과 같은 초기화를 거친다.
- 열린 맵의 판단은 Active Scene 루트의 `MapRoot` 유무로 한다. Build Settings에 없거나 입장 위치가 없으면 경고 후 열린 Scene을 그대로 Play한다.
- 시작 맵 변경은 런타임 `AdventureRunManager.SetStartMap`으로 한다. Play 중 값이라 Title 씬 설정은 바뀌지 않는다.
- 맵은 디스크에서 로드되므로 저장하지 않은 맵 Scene은 저장 여부를 묻고, 취소하면 Play를 취소한다.

### 변경

- 추가: `Assets/Scripts/Editor/FixedMap/FixedMapPlayModeStarter.cs`, 메뉴 `Tools > Fixed Map > Play From Open Map`(EditorPrefs, 기본 켜짐).
- `AdventureRunManager`: `SetStartMap(sceneName, entryId)`.

### 검증

- `Map_Second`를 열고 `Checkpoint_Mid`를 선택한 뒤 Play → Title → Play 씬 + `Map_Second`, Player (1, 0.86) 체력 10, 입력·HUD·조명 연결, 카메라 (1, 2), 체크포인트 기록 `Map_Second/Checkpoint_Mid`.
- 선택 없이 Play → `FromStart`(−8, 0.86)에서 시작. 진입 후 `Map_Start`로 문 이동 정상.
- Play 종료 후 `playModeStartScene`이 해제되고 열린 Scene은 `Map_Second`로 유지됐다. 기능을 끄면 `Map_Second`만 로드되고 `Managers`가 없었다(기존 동작). Title을 열고 Play하면 자동 시작 없이 Title 상태였다.
- 새 Console 오류는 없었다. 저장하지 않은 맵 Scene의 저장 확인 창은 대화 상자가 CLI 검증을 막으므로 확인하지 않았다.
- 랜덤 맵은 프로젝트 범위 밖이므로 랜덤 맵 EditMode 테스트 98건(`Assets/Tests/EditMode/MapGeneration`)과 테스트에 내부 접근을 열던 `Assets/Scripts/Map/RoomTemplates/AssemblyInfo.cs`를 삭제했다. 삭제 후 컴파일 오류는 없었다.

## 7. Build Settings에 없는 확인용 맵 Play

기준 커밋 `d009d9455`. 2026-12-18.

### 결정

- 디자인 확인용 맵을 빌드에 넣지 않고 걸어 다녀 볼 수 있게, 에디터에서만 Scene 로드를 바꾼다. `MapSceneLoader`에는 에디터 분기를 넣지 않는다.
- Build Settings에 없을 때 경고 후 열린 Scene을 그대로 Play하던 이전 결정을 대체한다.

### 변경

- 추가: `Assets/Scripts/Editor/FixedMap/UnlistedMapSceneLoader.cs`. 열린 맵 Scene 하나만 경로로 로드한다.
- `FixedMapPlayModeStarter`: Build Settings 검사를 없애고, Scene 이름 대신 경로를 기억해 미등록 맵이면 위 로더를 켠다. Play가 끝나면 해제한다.

### 검증

- `Village_V1_DesignTest`(미등록)를 열고 Play → `FromCave`에서 시작, 방향키로 오른쪽 벽까지 갔다가 되돌아오는 이동과 카메라 범위, 패럴랙스 레이어 이동 확인.
- `Map_01_Hub`(등록)를 열고 Play → 이전과 같이 `Start`에서 시작. 두 경우 모두 Console 오류 없음.
- 미등록 맵에서 사망·체크포인트 부활과 문 이동은 확인하지 않았다.

## 8. 맵 가장자리 이동

기준 커밋 `348b26062`. 2026-12-22.

### 결정

- 이동 절차(`TravelTo`·`MapTravelFlow`)는 그대로 쓰고 시작 조건만 추가한다. 목적지와 이동 요청이 문과 같으므로 추상 클래스 `MapExit`으로 모으고, `MapDoor`와 `MapEdgeExit`은 나가는 조건만 맡는다.
- `MapDoor`의 목적지 필드는 이름을 바꾸지 않고 부모로 옮겨 배치된 문의 직렬화 값을 유지한다. `Interact` 호출부가 `Managers`를 전제로 하므로 `run == null` 검사는 뺐다.
- 가장자리에는 잠금을 두지 않는다. 조건이 있는 길은 진행 조건 장벽이 막는다.
- 쓰러진 Player가 아래쪽 가장자리로 떨어지는 경우는 실제로 생기므로 이동하지 않고 리스폰을 기다린다.
- 맵을 다시 로드하므로 몬스터와 함정은 처음 상태가 된다. 문 이동과 같은 규칙이다.

### 변경

- 추가: `MapExit`, `MapEdgeExit`, `Assets/Prefabs/Map/FixedMap/MapEdgeExit.prefab`.
- `UnlistedMapSceneLoader`: 열린 맵 하나 대신 같은 폴더의 맵을 모두 로드한다.
- `FixedMapPlayModeStarter`: 미등록 판정을 `SceneUtility.GetBuildIndexByScenePath`에서 `EditorBuildSettings`로 바꿨다. Play 중에는 Unity가 열린 Scene을 빌드 목록에 임시로 넣어, 이전 판정으로는 로더가 켜지지 않았다. 열린 맵 자신은 로드돼 드러나지 않던 문제다.
- `Forest_F1`·`Forest_F2`: 맞닿은 벽을 바깥으로 옮기고 `EdgeExit`을 두었다. `Castle_C2`: `TEMP_WayToC1`을 지웠다. `Castle_C1`: 벽 점프를 만들 때까지 쓸 `TEMP_ClimbSteps_UntilWallJump`를 두었다.

### 검증

- F1↔F2를 걷기·점프·Dash로 양방향 통과했다. Player가 화면을 벗어난 위치(화면 비율 1.03, −0.03)에서 이동이 시작되고 약 0.4초 뒤 입장 위치에 섰다. 키를 떼면 그 자리에 머물고, 누르고 있으면 이어서 걸었다. 도착 후 되돌아가지 않았고 로드된 맵은 항상 하나였다.
- C2에서 떨어져 C1에 도착하고, C1에서 발판으로 올라 C2 바닥에 섰다. C2 구멍 위에서 사망하면 C1로 가지 않고 리스폰했다.
- `Map_01_Hub`↔`Map_02_Forest` 문 왕복과 잠긴 지름길 문의 안내 대사를 확인했다. Unity 창이 비활성이라 가상 `E` 입력이 전달되지 않아 문의 `Interact()`를 직접 호출했다.
- 게임 Console 오류는 없었다. 몬스터가 가장자리까지 쫓아오는 경우와 벽 점프로 오르는 경우는 확인하지 않았다.

## 9. 도착 위치의 바닥 맞춤

기준 커밋 `348b26062`. 2026-12-22.

### 결정

- 입장 위치는 바닥에서 1칸 위이고 Player는 0.86칸 높이에 서므로, 화면이 밝아지는 동안 0.14칸을 떨어졌다.
- 입장 위치를 수치로 맞추지 않고 몸통 Collider를 아래로 `Cast`해 닿는 위치에 세운다. Player 에셋이 바뀌어도 맵을 고치지 않는다.
- 착지할 때까지 페이드를 유지하는 방식은 쓰지 않는다. 화면이 가려진 채 게임이 진행돼 적에게 맞을 수 있고, 입력을 따로 막아야 하며, 이동할 때마다 대기 시간이 늘어난다.
- 바닥이 1.5유닛보다 멀면 떨어지며 도착하는 입장 위치로 보고 그대로 둔다(C1의 `FromC2`).

### 변경

- 추가: `GroundPlacement`. `LayerNames.Ground`를 더했다.
- `PlayerSpawnManager`: 생성과 이동이 모두 `GroundPlacement`를 거친다. 시작·이동·리스폰에 함께 적용된다.
- `MapTravelFlow`: 카메라를 입장 위치 대신 Player가 선 위치에 맞춘다.

### 검증

- F1↔F2 가장자리, `Map_01_Hub`→`Map_02_Forest` 문, 두 맵에서의 리스폰을 프레임마다 기록했다. 도착한 첫 프레임부터 `GroundedState`였고 높이 변화는 0.01유닛이었다.
- 점프 중에 넘어오면 첫 0.015초만 `FallState`였다가 바로 `GroundedState`가 됐다. 이때 화면은 거의 검은 상태(Alpha 0.97)였다.
- C1의 `FromC2`는 임시 발판을 끄면 높이 12에 그대로 놓이고 바닥으로 떨어졌다. 임시 발판이 있는 동안은 발판 위에 선다.
- 게임 Console 오류는 없었다. 게임 시작은 바닥에 선 위치만 확인하고 프레임 기록은 하지 않았다.

## 10. 게임 맵 전환과 연결

기준 커밋 `3e1c63511`. 2026-12-23.

### 결정

- 확인용 Scene 19개를 복사하지 않고 옮겨 GUID를 유지한다. 이름에서 `_DesignTest`를 뗀다.
- 문 그림은 맵에 이미 있으므로 `MapDoor`에서 그림만 뺀 Variant `MapDoorway`를 쓴다. 새 스크립트는 만들지 않는다.
- 성으로 가는 V2 뒷문은 진행 조건 장벽을 만들 때까지 열어 두고 열린 문 그림을 임시로 보인다.
- 지름길 3곳(F4 → F1, V1 → F1, C3 → C1)은 레버와 함께 연결한다.

### 변경

- `Assets/Scenes/Build/Maps`에 `Forest_F1`~`F6`·`FT`, `Village_V1`~`V7`, `Castle_C1`~`C5`를 등록했다. `Map_01`~`06`과 시작 맵은 그대로다.
- 가장자리 25개(`EdgeExit_To_*`, 기존 4개 포함)와 문 15개(`Doorway_To_*`)를 배치하고, 이동하는 끝의 바닥을 화면 밖으로 이었다. V2 뒷문은 문이고 C1 쪽은 가장자리다.
- 입장 위치 id를 `From{출발 맵}`으로 맞추고 V1·V3에 4개를 더했다. F4의 시험용 Dash 상자를 지웠다.
- V1 묘지 통로는 바닥보다 8칸 높고 사다리를 타는 기능이 없어 오를 수 없었다. 사다리 그림을 지우고 기둥에 발판 3개(`Platforms/WalkwayStep_*`, 2칸 간격)를 붙였다. 통로 바닥도 아래에서 뛰어오를 수 있는 한쪽 방향 발판으로 바꿨다.

### 검증

- 이동 대상 40개가 모두 등록된 맵과 있는 입장 위치를 가리키고, 돌아오는 길이 있다.
- 숲과 마을의 모든 연결, V2↔C1, C2↔C3를 Play에서 양방향으로 이동했다. F1↔FT의 올라가는 쪽은 통로 위에 놓고 확인했다.
- V3 빈집 문 2개가 그림에서 2칸 어긋나 옮겼다. 옮긴 뒤 두 집을 오갔다.
- 타일을 지운 뒤에도 길이 막혀 있었다. 저장된 충돌 모양이 남은 것이어서 `TilemapCollider2D`를 껐다 켜고 다시 계산했다.
- C1↔C2는 이름을 바꾼 뒤 다시 이동해 보지 않았다(대상 이름과 입장 위치만 확인). C3↔C4↔C5는 Play로 확인하지 못했다. 시험 중 Game 화면의 포커스가 풀려 키 입력이 들어가지 않았다. 이후 사용자가 직접 확인했다.
- V1은 바닥에서 발판 3개를 밟고 통로까지 올라 V6로 갔다가 돌아왔다.
- `Map_01_Hub`에서 바로 시작하는 것을 확인했다. Title에서 새 게임을 시작하는 확인은 저장 파일을 덮어쓰므로 하지 않았다.

## 11. 숲 배치

기준 커밋 `c3ef66a0e`. 2026-12-23. F1·F2·F3·FT를 먼저, F4·F5·F6을 이어서 배치했다.

### 결정

- 배치 위치는 맵별 배치도를 따르고 새 스크립트는 만들지 않는다.
- Mushroom은 3단계에서 만들므로 그 자리에 Goblin을 임시로 둔다(`TEMP_Goblin_*_UntilMushroom`).
- 체크포인트 그림을 룬석으로 바꾸면서 분수 Animator와 `CheckpointAnimatorIndicator`를 Prefab에서 뺐다. 현재 체크포인트 표시는 룬석 움직임 작업에서 만든다.
- 안내 NPC는 스토리에 맞춰 사제로 부른다. 외형은 기존 임시 그림이다. 대사의 조작 설명은 화면 키 안내가 생길 때까지 남긴다.
- F6은 보스 처치 뒤 진행 연결 작업 전까지 기존 보스방처럼 처치하면 엔딩으로 끝난다.

### 변경

- F1: `Checkpoint_Camp`, `GuideNPC`. F2: Goblin 3(임시 1). F3: `Checkpoint_Shelter`(기존 `EntryPoint_Shelter` 대체), 임시 Goblin 2, FlyingEye 1. FT: FlyingEye 2.
- 체력 조각: F2 숨은 방, F3 나무 꼭대기, FT 낮은 가지 끝. 보상 그림 `HouseInReward`를 상자로 바꿨다. F2 상자는 부서지는 벽을 만들 때까지 막힌 벽에 가려져 있다.
- F4: Goblin 4, 톱날 1, 화살 발사기 2, 첫 망루 꼭대기에 무기 조각. 그림만 있던 톱날·발사기·화살을 함정 Prefab으로 바꿨다.
- 숲 그림 함정 Prefab `Forest_CampSaw`, `Forest_CampArrowLauncher`, `Forest_CampArrow`를 기존 함정의 Variant로 만들었다. 동작 Script는 그대로다.
- F5: 룬석 그림과 `EntryPoint_Checkpoint`를 `Checkpoint_Shrine`으로 바꿨다. Dash는 전부터 놓여 있었다.
- F6: 그림이던 보스를 `Cinder`로 바꾸고 `BossArena`(X 14~38)를 구성했다. 불타는 뿌리 그림은 장벽 충돌의 자식으로 옮겨 교전 중에만 보인다.
- 배경음은 F1~F4·FT `BGM_Forest`, F5 `BGM_Shrine`, F6 `BGM_Boss`다.
- 새 맵 19개에서 디자인 확인용 `PreviewCamera`를 지웠다.

### 검증

- 몬스터가 순찰 중 발판에서 떨어지지 않았다. 입장 위치에 가만히 있으면 공격받지 않았다(F2 왼쪽, F3 위·오른쪽 아래, FT 양쪽).
- Goblin을 지면보다 0.5유닛 높게 두어 입장할 때 떨어졌다. 지면에 닿는 높이로 옮긴 뒤 첫 프레임부터 높이 변화가 0.01유닛이었다(F2 양쪽, F3 위 입장).
- 추격하는 Goblin은 통나무 발판까지 따라온다. 추격에는 낭떠러지를 피하는 처리가 없다. 구덩이에는 바닥이 있어 맵 밖으로 나가지는 않는다. 회피는 3단계에서 만든다.
- F1·F3 룬석에서 등록·회복, F3 쉼터에서 리스폰, F3·FT 조각 획득과 재입장 시 사라짐, F1 대화와 배경음을 확인했다. 오류는 없었다.
- 획득과 대화는 상호작용 입력을 스크립트로 보내 확인했다. F3 꼭대기와 FT는 벽 점프 전이라 Player를 옮겨 놓고 확인했다.
- F4 왼쪽 입장 위치에서 화살에 맞았다. 문 앞 발사기의 화살 수명을 4초에서 2.35초로 줄인 뒤 맞지 않았다. F5에서 나오는 위치도 안전했다.
- F4 `FromF1` 입장 위치에서는 Goblin 두 마리에게 바로 공격받는다. 아직 이 위치로 이어진 맵이 없어 지름길 작업에서 조정한다.
- F4 화살·톱날 피해, 무기 조각 획득과 재입장 시 사라짐, F5 문 이동·룬석 등록·회복·Dash 획득·리스폰을 확인했다.
- F6에서 25초 동안 Player를 양 끝으로 옮기며 관찰했고 보스 몸통은 X 14.02~37.99로 전투 구역 안에 머물렀다. 교전 시 장벽·카메라 고정, 전투 중 사망 뒤 보스 체력·장벽 초기화, 처치 뒤 장벽 해제·기록·엔딩 화면을 확인했다. 오류는 없었다.
- 처치와 사망은 스크립트로 피해를 주어 확인했다. F1부터 F6까지 직접 조작해 통과하는 확인과 전투 난이도는 미검증이다.

## 12. 시작 맵 교체와 기존 맵 삭제

기준 커밋 `c32fccca8`. 2026-12-23.

### 변경

- 시작 맵을 `Map_01_Hub`/`Start`에서 `Forest_F1`/`GameStart`로 바꿨다(Title의 `AdventureRunManager`와 코드 기본값).
- `Map_01_Hub`~`Map_06_BossRoom`을 삭제하고 Build Settings에서 뺐다(27개 → 21개).
- 체크포인트와 기록이 맵 이름을 쓰므로 `WorldStateData.CurrentVersion`을 5로 올렸다. 이전 저장은 이어할 수 없다.

### 검증

- 버전 3 저장이 있을 때 이어하기가 보이지 않고, 새 게임은 F1에서 시작했다.
- F1 → F2 → F3 → F4 → F5 → F4 → F6을 실제 출구와 문으로 이동했다. Player를 출구 자리로 옮겨 확인했으므로 직접 조작해 통과하는 것은 미검증이다.
- F5에서 체크포인트와 Dash가 저장됐고, Play를 다시 시작해 이어하면 F5 룬석에서 Dash를 가진 채 시작했다.
- F6 보스를 처치하면 엔딩이 나오고 Title로 돌아왔다. 오류는 없었다.

## 13. 가시 복귀 중 입력 차단

기준 커밋 `a18e12d14`. 2026-12-23.

### 원인

복귀 지점에 옮긴 뒤 화면이 밝아지기 시작할 때 조작도 함께 풀렸다. 이동키를 누르고 있으면 화면이 가려진 0.3초 동안 약 1.5유닛을 걸어 다시 가시에 빠졌다. F4에서 1.6초마다 체력이 1씩 줄었다.

### 변경

- `HazardReturnFlow`가 시작할 때 입력을 막고, 화면이 다 밝아진 뒤 0.2초가 지나면 푼다. 추가 시간은 `AdventureRunManager._hazardInputLockTime`이다.
- `ScreenTransition.RevealAndWait`를 추가했다. 맵 이동과 리스폰은 그대로 `Reveal`을 쓴다.

### 검증

- F4에서 이동키 값을 누른 상태로 유지해도 복귀 뒤 0.5초 동안 제자리에 섰고, 그 뒤 이동이 이어졌다.
- 막힌 동안에는 일시정지가 열리지 않고, 풀린 뒤에는 열 수 있었다. 막힌 동안 죽어도 리스폰하고 입력이 막힌 채 남지 않았다.
- 맵 이동은 도착 직후부터 움직였다. 오류는 없었다.
- 키 입력 대신 이동 입력값을 넣어 확인했다. 점프·Dash는 같은 차단 값을 쓰는 것만 코드로 확인했고 실제 키로는 미검증이다.

## 14. 보스 처치 뒤 진행 연결

기준 커밋 `04ad1dc1e`. 2026-12-23.

### 결정

- 처치 기록 키를 `맵 이름/Id`에서 `Boss/프로필 Id`로 바꿨다. 다른 맵의 성문이나 대사도 같은 기록을 확인해야 하기 때문이다. 이전 저장을 막으려고 데이터 버전을 6으로 올렸다.
- 조건 판단(`ProgressCondition`)과 반응(`ProgressReaction`)을 나눴다. 성문과 콤보 전수 제단은 조건이나 반응 구현만 추가한다.
- C5 임시 보스는 `Cinder` Prefab에 `FallenKingProfile`을 연결해 숲 보스와 기록·이름을 따로 쓴다.

### 변경

- F6: `BossEndingTrigger`를 떼고, 처치하면 `State_Won`(동굴 등불)을 켜고 배경음을 `BGM_Forest`로 바꾼다.
- C5: 룬석 그림을 `Checkpoint_Throne`으로 바꾸고 `TEMP_Cinder_UntilFallenKing`, 전투 구역(X 12.1~40), 닫히는 쇠창살, `BGM_Boss`, 엔딩을 두었다.
- 엔딩 문구를 타락한 왕과 성에 맞게 바꿨다.

### 검증

- F6에서 처치한 뒤 Run이 이어지고 장벽·카메라가 풀리며 등불과 배경음이 바뀌었다. 처치 뒤 사망, V1 왕복, 이어하기에서 보스가 다시 나타나지 않고 `FromV1`에서 시작했다.
- C5에서 전투 중 사망하면 룬석에서 되살아나고 보스 체력과 쇠창살이 초기화됐다. 20초 동안 보스 몸통은 전투 구역 안에 머물렀다. 처치하면 `Boss/FallenKing`이 기록되고 엔딩이 나왔다.
- 첫 C5 확인에서 `FallenKingProfile` 연결이 비어 기록과 체력 바가 빠졌다. 다시 연결한 뒤 오류 없이 통과했다.
- F6 → V1 → V2 → C1 → C2 → C3 → C4 → C5를 실제 출구로 이동했다. Player를 출구로 옮기고 처치는 스크립트로 했으므로, 직접 조작해 새 게임부터 엔딩까지 가는 것은 미검증이다.

## 15. 벽 점프 맵 적용

기준 커밋 `ccdb34389`. 2026-12-23.

### 변경

- V5: 통로 바닥의 `Village_SmallBell`에 `AbilityPickup`(`WallJumpPickup`)과 상호작용 Collider를 붙이고 `TEMP_ShaftStep`을 지웠다. 열리는 동작은 기존 `Village_Relic` Animator를 쓴다.
- C1~C4: `TEMP_ClimbSteps_UntilWallJump`를 지웠다.
- C2·C3·C4·V6: 시험용 Dash 상자를 지웠다. Dash는 F5의 깃털에서만 얻는다.

### 검증

- 입력을 코드로 넣어 F3, FT, V3, V5, C1~C4의 벽 점프 통로를 끝까지 올랐다. F1은 기능 단계에서 FT로 넘어가는 것까지 확인했다. 지형은 고치지 않았다.
- V5에서 얻기 전에는 벽에 붙지 않았다. 얻으면 알림이 나오고 종이 사라지며, 다시 들어가도 나오지 않았다. 통로를 빠져나온 뒤 바닥으로 내려왔고, 아래 문으로 V3에 갔다. 세 구간은 나눠서 확인했다.
- C4의 위쪽 두 틈은 정점을 지나 Dash하면 건넜다. 첫 시도에서 상승 중에 일찍 Dash하자 높이를 잃고 떨어졌다.
- C5 양쪽 벽에 붙고, 같은 벽에서 이어 뛰지 못했다. V5와 C2의 높은 턱은 점프한 뒤 늦게 키를 눌러 올랐다.
- 맵 19개에서 끝 벽의 높이와 근처 바닥을 비교하고, 높이 차가 작은 곳은 이어진 빈 공간과 Play로 확인했다. 벽 점프로 맵을 벗어나는 곳은 찾지 못했다.
- V6의 납골당 지붕 끝 벽(`Stop_CryptGable`)은 벽 점프로 넘을 수 있다. 화면 안이고, 걸어서도 가는 V7 문 옆에 내려서므로 그대로 두었다.
- 게임 Console 오류는 없었다. 실제 키로 오르는 난이도는 미검증이다.

## 16. 최종 보스 처치 기록 제거

기준 커밋 `2a66adcda`. 2026-12-23.

### 결정

- 처치는 바로 저장되고 엔딩은 약 3초 뒤에 나왔다. 그 사이 맵을 나가면 보스가 사라져 엔딩을 다시 볼 수 없었다.
- 출구만 막으면 Title로 가거나 함께 쓰러지는 경우가 남는다. 엔딩을 봤는지 따로 저장하면 기록과 분기가 는다. 그래서 최종 보스는 처치를 기록하지 않고 다시 싸우게 했다.

### 변경

- C5: `BossDefeatRecord`를 뗐다. 체크포인트는 보스 앞 `Checkpoint_Throne`이 등록한다. 코드는 바꾸지 않았다.

### 검증

- 처치 직후 C4로 나갔다 오거나 함께 쓰러지면 보스가 체력 30으로 다시 나타났다. 엔딩은 잘못 뜨지 않았다.
- 그대로 기다리면 엔딩이 나왔다. Title로 간 뒤 다시 시작하자 `Throne`에서 보스와 함께 시작했다. 저장을 끈 실행이라 저장 파일을 읽는 이어하기는 확인하지 않았다.
- F6은 처치가 기록되고, 다시 들어가도 보스가 나타나지 않았다.

## 17. Managers·카메라·UI 코드 정리

기준 커밋 `438eff9cb`. 2026-12-23. [코드 규칙 점검](../../../QA/Code_Rule_Audit.md)의 Managers·UI 항목을 정리했다.

### 변경

- **카메라:** `PlayCamera`를 추가해 Play Scene 카메라가 스스로 등록하게 했다. `CameraManager`의 탐색·생성·컴포넌트 추가 코드를 지웠다. Title 등 다른 Scene도 같은 Prefab을 쓰므로, 컴포넌트는 Prefab이 아니라 Play Scene의 카메라에만 붙였다.
- **조명:** 매번 실행 중에 만들던 Global Light 2D를 같은 값으로 Play Scene에 배치하고 `LightingManager`를 지웠다.
- **게임 오버 경로:** 항상 리스폰하므로 실행되지 않던 `NotifyDialogue`, `GameOver.asset`, `_respawnOnDeath`, `Failed`·`GameOver` 상태를 지웠다.
- **엔딩과 리스폰 겹침:** 리스폰이나 이동이 먼저 시작됐으면 `EndRun`을 무시한다. 최종 보스는 처치를 기록하지 않으므로 다시 싸우면 된다.
- **그 밖:** `AdventureRunManager`의 이동·가시 복귀·리스폰 코루틴을 하나로 합쳤다. `InGameUI.SetHUDActive`에서 게임 정지를 떼어 대화창이 직접 요청한다. `TestPlayerManager`는 `PlayerManager`로 바꿨다. 불필요한 검사와 호출되지 않는 멤버도 지웠다.

### 검증

- 정리 전후 V1·F1·F4·C2·V5 화면의 평균 색 차이는 0.5 이하(0~255 기준)였다. 실행 중 전역 조명의 값과 적용 레이어도 같았다. F4는 입장 직후 Goblin에게 맞아 위치가 달라져 평균 색만 비교했다.
- Play에서 새 게임, 맵 이동, 가시 복귀, 사망·리스폰, 일시정지와 강화 화면, 일시정지에서 Title로, 대화, 엔딩 뒤 Title과 재시작, 보스 구역 카메라, 피격 흔들림, 체력 바를 확인했다.
- 보스 처치 1.6초 뒤 쓰러지면 리스폰이 먼저 시작되고 엔딩은 뜨지 않았다. 2초 뒤 쓰러지면 엔딩이 먼저 뜨고 리스폰하지 않았다.
- 대화 중에 게임을 끄면 대화창이 먼저 파괴돼 오류가 났다. `DialogueSequencePlayer.Cancel`의 대화창 검사는 남겼고, 다시 확인하니 오류가 없었다.
- 저장을 끈 실행이라 저장 파일을 읽는 이어하기는 확인하지 않았다. 빌드한 게임도 확인하지 않았다.

## 18. F4 레버와 목책 문

첫 망루의 레버를 당기면 목책 문이 0.9초 동안 위로 올라간다. 레버는 당긴 사실만 기록하고, 문은 `LeverPulledCondition`에 반응한다. 배치 방법은 [맵 Scene 제작 Guide](../ProjectSkill/Fixed_Map_Scene_Creation_Guide.md#레버와-연동-대상)에 있다.

- **코드:** `Lever`, `LeverPulledCondition`, `ProgressMover`를 추가하고 `MapRecordKey`에 `Lever/Id` 키를 더했다.
- **문:** 그림과 밧줄은 함께 움직이고, 닫힌 문의 충돌은 따로 두어 당기는 순간 사라진다.
- **Goblin:** 마당의 두 마리 중 한 마리는 문 앞(X 15)으로 옮기고 한 마리는 뺐다. 마당 오른쪽은 톱날 레일과 겹치고, 망루 발판은 순찰 범위보다 좁다.

### 검증

- 2026-12-24 Play에서 가상 키 입력으로 확인했다. 당기기 전에는 양쪽에서 모두 막히고, 아래 발판에서는 레버가 당겨지지 않았다. 당긴 뒤에는 통과했다.
- 재입장, 사망 뒤, `JsonFileSaveStorage`로 임시 파일에 쓰고 다시 읽은 뒤에도 열려 있었다. 다시 들어올 때는 움직임 없이 열린 자세였다.
- F1 쪽으로 들어와 8초 동안 가만히 있어도 공격받지 않았다(문을 열기 전과 연 뒤 각각).
- 문이 움직이는 도중 다른 기록이 더해져도 움직임이 끊기지 않았다. 새 Console 오류는 없었다.
- 실제 세이브 파일로 이어하기와 빌드한 게임은 확인하지 않았다.

## 19. C3 도개교

회랑의 레버를 당기면 서 있던 도개교가 0.7초 동안 내려와 C4 쪽으로 이어진다.

- **다리:** 서 있는 그림은 당기는 순간 내려오는 그림으로 바뀌고, 오른쪽 끝을 축으로 회전한다. 충돌은 당기는 순간 바뀐다.
- **쇠사슬:** 벽 모서리 위 토막은 고정하고, 아래 토막은 다리 끝에 달아 함께 움직인다. 모서리를 넘는 부분은 `SpriteMask`로 가린다.
- **코드:** 다리의 자식을 움직일 수 있게 `ProgressMover`가 부모 기준 위치와 회전을 쓰도록 바꿨다. 새 스크립트는 없다.

### 검증

- 2026-12-24 Play에서 가상 키 입력으로 확인했다. 당기기 전에는 왼쪽, 물길, C4 쪽 어디서도 지나갈 수 없고 당긴 뒤에는 양쪽으로 건넜다.
- 다리가 서 있을 때 물길에 떨어지면 왼쪽으로 뛰어 올라온다.
- C4에서 재입장, 사망 뒤, `JsonFileSaveStorage`로 임시 파일에 쓰고 다시 읽은 뒤에도 내려와 있었다.
- `ProgressMover`를 바꾼 뒤 F4 목책 문이 전과 같은 위치와 시간으로 열렸다. Console 오류는 없었다.
- 실제 세이브 파일로 이어하기와 빌드한 게임은 확인하지 않았다.

## 20. 지름길 3곳

F4 → F1, V1 → F1, C3 → C1을 연결했다. 연 뒤에는 양쪽으로 다닌다.

- **F4·V1 → F1:** F4와 V1 쪽 문에서 처음 연다. F1 쪽 문은 그 전까지 "반대편에서 잠겨 있다"고 안내한다. F4와 F1의 고블린 문은 말뚝이 사라지고 바위 굴이 드러난다. F4와 V1 쪽 문 그림은 [§39](#39-놓치기-쉬운-지름길-표시)에서 처음부터 열린 모습으로 바꿨다.
- **V1 목책 문:** 목책을 문이 달린 그림으로 바꾸고, 떠 있던 절벽 아래에 바위를 채웠다. 문이 열리면 아래로 내려가는 갱도가 보인다. 처음 시안은 숲길이 바로 보여 갑자기 다른 곳으로 옮겨 가는 느낌이 들어 바꿨다.
- **C3 → C1:** C3 왼쪽 레버를 당기면 두 맵의 창살이 벽 뒤로 올라간 상태가 된다. C1 쪽은 그 전까지 잠겨 있다고 안내한다.
- **코드:** 안내 대사를 `DoorLock`으로 옮겨 잠금 종류가 함께 쓰고, `ConditionDoorLock`과 `ShortcutOpenCondition`을 추가했다. `ShortcutDoorSpriteIndicator`는 `ProgressStateObjects`가 대신해 지웠다. `ShortcutDoor` Prefab은 `MapDoorway`에서 만든다.

### 검증

- 2026-12-24 Play에서 가상 키 입력으로 확인했다. 세 곳 모두 잠긴 쪽은 이동하지 않고 안내가 뜨며, 여는 쪽에서 열리고 양쪽으로 이동했다.
- C3에서 레버를 당기기 전에는 성문으로 나갈 수 없었다.
- 재입장, 사망 뒤, `JsonFileSaveStorage`로 임시 파일에 쓰고 다시 읽은 뒤에도 열린 기록이 남아 있었다.
- F1에서 F4로 들어와 8초 동안 가만히 있어도 공격받지 않았다. 잠금이 없는 V1 → V2 문도 그대로 이동했다. Console 오류는 없었다.
- 실제 세이브 파일로 이어하기와 빌드한 게임은 확인하지 않았다.

## 21. 부서지는 벽

F2 언덕 아래와 V4 오른쪽 집 지하실의 금 간 벽을 공격으로 부술 수 있게 했다.

- **벽:** `BreakableWall`이 맞은 횟수를 세고 3번째에 부서졌다고 기록한다. 피격 범위는 Player 공격만 찾는 Enemy 레이어에 두고, 길을 막는 충돌은 Ground 레이어에 두어 Player 코드는 고치지 않았다.
- **연동:** `WallBrokenCondition`과 `ProgressStateObjects`가 벽과 가림막(`State_Closed`)을 끈다.
- **연출:** `BreakableWallFeedback`이 파편, 소리, 화면 흔들림을 낸다. 파편은 벽 밑면에서 튕겨 멈춘다.
- **체력 조각:** V4 숨은 방에 그려 둔 붉은 보석에 맥동하는 오라와 떠오르는 빛 조각을 더해 `HealthShardPickup` Prefab으로 만들었다. F2·F3·FT의 보물상자도 이 Prefab으로 바꿨다. 기록 Id는 그대로다.
- **F2 숨은 방:** 보물상자가 방 그림보다 뒤에 그려져 보이지 않던 문제를 함께 고쳤다.

### 검증

- 2026-12-24 Play에서 가상 키 입력으로 확인했다. 두 곳 모두 부수기 전에는 벽에 막히고, 공격 3번에 부서져 안으로 들어가 체력 조각을 얻었다.
- 벽 앞에서 고블린에게 3번 맞는 동안 벽은 반응하지 않았다.
- 두 맵 모두 재입장과 사망 뒤에도 부순 벽이 그대로였고, 얻은 조각은 다시 나타나지 않았다. V4에서는 `JsonFileSaveStorage`로 임시 파일에 쓰고 다시 읽은 뒤에도 같았다. Console 오류는 없었다.
- 체력 조각 네 곳 모두 얻으면 최대 체력이 1씩 늘고 사라졌다. 벽을 부수기 전에는 오라가 새어 보이지 않는다.
- 소리의 느낌, 실제 세이브 파일로 이어하기, 빌드한 게임은 확인하지 않았다.

## 22. V2 뒷문

벽 점프를 얻어야 예배당 뒷문이 열려 성으로 갈 수 있게 했다.

- **조건:** `AbilityUnlockedCondition`을 추가하고 `Progress_WallJumpUnlocked`에 두었다. 문의 잠금(`ConditionDoorLock`)과 그림 전환(`ProgressStateObjects`)이 같은 조건을 쓴다.
- **그림:** 얻기 전에는 빗장 걸린 문과 꺼진 촛불(`State_FirstVisit`), 얻은 뒤에는 열린 문과 켜진 촛불(`State_After`)이다. `TEMP_ChapelDoorOpen_UntilWallJump`는 지웠다.
- **제단의 금빛 검:** 콤보 획득물을 만들 때까지 `State_After` 안에서 꺼 둔다.
- **안내:** 잠긴 문을 열려고 하면 동쪽 거리 끝의 종탑을 먼저 살펴보라고 알린다(`ChapelBackDoorLocked`).

### 검증

- 2026-12-24 Play에서 가상 키 입력으로 확인했다. 벽 점프가 없으면 안내가 나오고 이동하지 않으며, 닫은 뒤 다시 열어도 같다.
- V5에서 종을 얻고 V2에 들어가면 문이 열리고 촛불이 켜져 있었다. V2 → C1으로 이동하고, C1 쪽 입장 위치로 V2에 돌아왔다.
- 사망 뒤와 `JsonFileSaveStorage`로 임시 파일에 쓰고 다시 읽은 뒤에도 열려 있었다. 안내 대사를 연결한 뒤 Console 오류는 없었다.
- 실제 세이브 파일로 이어하기와 빌드한 게임은 확인하지 않았다.

## 23. V1 갈림길 표시

V1 오른쪽에서 종탑(V3)과 묘지(V6)로 갈라지는 길을 알아보기 어려워 표시를 더했다. 코드와 충돌은 바꾸지 않았다.

- **이정표:** 초가집 앞에 묘비와 종 그림이 있는 두 방향 표지판(`Village_SignFork`)을 세웠다.
- **푸른 등불:** 통로 기둥에 `Village_LanternBlue` 4개를 달았다. 마을의 노란 등불과 구분되고 V6의 묘지 등불로 이어진다.
- **발판:** `Village_WalkwayStep`의 밟는 윗면을 밝게 칠했다.
- **입구 표지판:** 동굴을 가리키던 화살표를 마을 쪽으로 뒤집었다.

### 검증

- 2026-12-24 Play에서 F6 쪽 입구부터 갈림길까지 걸어갔다. 갈림길 화면에 이정표, 등불, 발판이 함께 보인다.
- 바닥 길로 V3, 나무 통로로 V6에 이동했다. 발판은 두 번째까지 가상 키 입력으로 올랐고, 세 번째 발판과 통로로 오르는 것은 이번에 확인하지 않았다. Console 오류는 없었다.

## 24. V2 금빛 검

예배당 제단의 금빛 검을 얻으면 지상 콤보의 3타가 열리게 했다. 코드는 바꾸지 않았다.

- **Prefab:** `Village_GoldenSword`에서 만든 Variant `GoldenSwordPickup`에 `AbilityPickup`과 상호작용 Collider를 붙였다. 사라지는 동작은 기존 `Village_Relic`의 `Open`을 쓴다.
- **배치:** `State_After` 안에 두어 벽 점프를 얻으면 켜진 촛불, 열린 뒷문과 함께 나타난다. 얻은 검은 스스로 꺼지므로 `ProgressStateObjects` 목록에 직접 넣지 않는다. 넣으면 월드 상태가 바뀔 때 다시 켜진다.
- **보스 조건:** 납골당 보스를 만들 때 `Progress_WallJumpUnlocked`의 조건을 바꾸면 촛불, 검, 뒷문에 함께 적용된다.

### 검증

- 2026-12-24 Play에서 가상 키 입력으로 확인했다. 벽 점프가 없으면 검이 보이지 않고, 얻으면 나타났다.
- 검을 얻기 전에는 2타까지, 얻은 뒤에는 3타까지 나갔다. 얻을 때 검이 사라지고 "능력 획득: 3단 베기" 알림이 나왔다.
- 재입장과 사망 뒤에도 검은 다시 나타나지 않고 3타가 유지됐다. `JsonFileSaveStorage`로 임시 파일에 쓰고 다시 읽은 능력 기록도 같았다. Console 오류는 없었다.
- 획득 효과음의 느낌, 실제 세이브 파일로 이어하기, 빌드한 게임은 확인하지 않았다.

## 25. 능력 획득물 오라

능력 획득물 세 개(F5 금빛 깃털, V5 작은 종, V2 금빛 검)에 체력 조각과 같은 방식의 오라를 넣었다. 코드는 바꾸지 않았다.

- **Prefab:** 금빛 오라 그림 `Ability_Aura.png`와 반짝임 입자를 `AbilityAura` 하나로 만들어 세 획득물이 함께 쓴다.
- **이름:** 각 Prefab 안에서는 `Glow`로 둔다. 기존 애니메이션이 `Glow`의 밝기와 크기를 움직이므로 숨쉬는 빛과 획득할 때 사라지는 동작이 그대로 적용된다.
- **남은 그림:** `Forest_WindFeatherGlow.png`는 쓰는 곳이 없다.

### 검증

- 2026-12-24 Play에서 세 맵의 화면을 확인했다. 가상 키 입력으로 세 획득물을 얻으면 오라까지 함께 꺼지고 획득 기록이 남았다. Console 오류는 없었다.

## 26. V5 벽 점프 벽화

V5 통로 뒷벽에 두 벽을 번갈아 차고 오르는 기사의 부조를 넣었다. F5의 Dash 벽화와 같은 방식이다.

- **그림:** 벽화를 통로 그림 `Village_TowerShaft.png` 안에 그렸다. 크기와 기준점이 같아 Scene은 바꾸지 않았다.
- **위치:** 종 바로 위다. 통로로 내려가기 전부터 보이고, 종을 얻은 뒤 나갈 방법을 알려 준다.

### 검증

- 2026-12-24 Play에서 통로 위, 통로 바닥, 종을 얻은 뒤의 화면을 확인했다. Console 오류는 없었다.

## 27. 체크포인트 룬석

룬석이 현재 체크포인트일 때만 켜지게 했다. 코드는 바꾸지 않고 기존 `CheckpointAnimatorIndicator`를 `MapCheckpoint` Prefab에 연결했다. 놓인 룬석(F1, F3, F5, C5)에 함께 적용된다.

- **그림:** 문양이 어둡게 새겨진 돌 `Checkpoint_RuneStone`과 그 위에 겹치는 빛 `Checkpoint_RuneLight`(14프레임)로 나눴다. 빛은 맵 조명의 영향을 받지 않는다.
- **상태:** `Off`, `Ignite`(약 0.7초), `On`(1.8초 반복). 다른 룬석을 쓰면 이전 룬석은 꺼진다.
- **시작 상태:** Animator는 `Start`에서 `IsCurrent` 값에 따라 `On`이나 `Off`로 간다. `Off`를 기본 상태로 두면 맵에 다시 들어오거나 되살아날 때마다 켜지는 동작이 나온다.
- **삭제:** 쓰는 곳이 없던 `Checkpoint_Fountain`, `Checkpoint_Active`, `Checkpoint_Inactive`를 지웠다.
- **남은 그림:** V1, C1, C4에 있던 룬석 그림 `Village_CheckpointRune`은 [체크포인트를 놓으면서](#36-마을성-체크포인트) 바꿨다.

### 검증

- 2026-12-24 Play에서 네 룬석이 닿으면 켜지고, F1과 F3을 오가면 현재 체크포인트만 켜져 있었다.
- 재입장과 사망 뒤에는 켜지는 동작 없이 켜진 모습으로 시작했다. 사망 뒤 체력은 최대였다. Console 오류는 없었다.
- 실제 세이브 파일로 이어하기는 확인하지 않았다.

## 28. 떨어지는 발판

F2와 FT의 통나무, V5의 널빤지가 떨어지기 전에 떨리고 부스러기를 흘리게 했다. 붉은 경고색은 없앴다.

- **역할:** `FallingPlatform`은 밟힘, 낙하, 복구만 맡고 각 순간을 이벤트로 알린다. `FallingPlatformFeedback`이 이벤트를 받아 떨림, 부스러기, 소리, 다시 나타나는 모습을 낸다.
- **예고:** 0.5초 동안 좌우로 세 번 왕복한다. 두 번은 1픽셀, 마지막은 2픽셀이다. 떨리는 것은 자식 `Visual`뿐이라 밟는 면과 Player는 움직이지 않는다.
- **낙하:** 점점 빨라진다(가속 15, 최고 초당 12유닛). 거리 4유닛과 복구 대기 3초는 전과 같다. 복구할 때는 0.4초 동안 서서히 나타난다.
- **Prefab:** `Forest_FallingLog`와 `Village_FallingBoard`를 `FallingPlatform`의 Variant로 만들고, 세 Scene의 발판 7개를 같은 자리에서 바꿨다. 랜덤 맵 방 `NorthWest_Tiered`의 발판도 같은 움직임을 쓴다.
- **횟수를 바꿀 때:** `FallingPlatform`의 `Warning Duration`과 `FallingPlatformFeedback`의 `Shake Interval`을 함께 맞춘다. 한 번 왕복하는 시간은 `Shake Interval`의 두 배다.

### 검증

- 2026-12-24 Play에서 떨림은 세 번이었고, 밟은 지 약 0.5초 뒤 떨어졌다. 떨리는 동안 Player는 밀리지 않았다.
- 가상 키 입력으로 밟은 지 0.4초쯤 뛰었을 때 F2와 FT의 통나무 두 개를 이어서 건넜고, V5의 널빤지 세 개에서도 다음 발판으로 건너갔다.
- 발판은 시작 위치로 돌아왔다. 랜덤 맵용 기본 Prefab은 F2에 잠시 띄워 떨림과 낙하까지 확인했다. Console 오류는 없었다.
- 랜덤 맵 방 안에서의 동작은 확인하지 않았다.

## 29. Managers 검사 삭제

`Managers`가 없을 때를 위한 검사 29곳(파일 25개)과 짝을 맞추던 두 번째 검사를 지웠다. 맵을 바로 Play해도 Title부터 실행되므로 `Managers`는 항상 있다.

- **구독 해제:** `ProgressReaction`, `CheckpointAnimatorIndicator`, `PlayerUpgradeApplier`, `AgentPlayerConnection`은 참조를 필드에 담아 두지 않고 `Managers.Instance`에서 바로 구독하고 해제한다. 시작 전에 꺼진 채 맵을 떠나도 해제할 때 빈 참조가 생기지 않는다.
- **Player 연결:** 몬스터와 보스는 `Managers.Player`만 쓴다.
- **삭제:** `ScenePlayerManager`, `AllAbilitiesUnlocked`, 쓰는 곳이 없던 `ParallaxLayer`. 시험 Scene `RoomTemplateMovementSample`에서 `ScenePlayerManager` 오브젝트도 지웠다.
- **남긴 검사:** 대화창과 보스 체력 바는 맵보다 먼저 파괴될 수 있어 `DialogueSequencePlayer.Cancel`과 `BossHealthBarSource.HideBar`의 검사는 그대로 둔다.
- **제약:** `SPUM_Player_Test`, `RoomTemplateMovementSample`, `SampleScene`은 단독으로 Play하면 오류가 난다.

### 검증

- 2026-12-24 Play에서 F6 보스 처치와 재입장, F1 룬석과 사망 뒤 부활, NPC 대화, F5 획득물, C5 엔딩, Title 복귀가 정상이었다.
- Title, 맵, 보스 교전, 대화, 일시정지 중에 각각 Play를 껐고 Console 오류는 없었다.
- 보스 처치, 대화 열기, 획득은 코드로 일으켰다. 실제 세이브 파일로 새 게임과 이어하기, 빌드한 게임은 확인하지 않았다.

## 30. 숲 Mushroom 배치

2026-12-30. F2와 F3의 임시 Goblin 3마리를 Mushroom으로 바꿨다. 새 Script와 Prefab 변경은 없다.

| 맵 | 오브젝트 | 위치 | 이유 |
| --- | --- | --- | --- |
| F2 | `Mushroom_A` | (35, 4) | 임시 자리(X 30.5)는 구덩이 복귀 지점(X 27.5)과 가까웠다. 순찰 중에도 포자를 쏘는 거리(5) 밖에 둔다 |
| F3 | `Mushroom_A` | (11, 16) | 임시 자리(X 10)는 F2 쪽 입장 위치에서 감지될 수 있어 1유닛 옮겼다 |
| F3 | `Mushroom_B` | (22.5, 3) | 임시 자리 그대로다. 두 가시덤불의 가운데라 양쪽 복귀 지점에서 가장 멀다 |

### 검증

- 2026-12-30 Play에서 F2와 F3의 입장 위치, F2 구덩이 복귀 지점, F3 쉼터 체크포인트에 4~10초 서 있어도 공격받지 않았다.
- 셋 모두 배치한 높이에서 떨어지지 않았고, 순찰하는 동안 발판을 벗어나지 않았다. F3의 가지와 나무 속 바닥도 끊김 없이 지나갔다.
- F3 아래 복귀 지점 두 곳(X 18.9, 26.5)은 포자의 사거리 안이다. 가만히 서 있으면 1.3초와 2.5초 뒤에 맞고, 밀려나 가시에 닿을 수 있다.
- F2에서 한 번 싸우면 Mushroom이 구덩이 쪽으로 다가온다. 그 상태로 구덩이에 떨어지면 복귀 지점에서 포자를 맞는다.
- Console에 새 오류는 없었다. Player는 옮겨 놓고 확인했으며, 직접 조작한 난이도는 확인하지 않았다.

## 31. 마을 적 배치

2026-12-30. V3, V5, V6에 `Monsters`를 만들고 적을 놓았다. 새 Script와 Prefab 변경은 없다.

| 맵 | 오브젝트 | 위치 | 이유 |
| --- | --- | --- | --- |
| V3 | `Skeleton_A` | (15, 2.05) | V1 쪽 입장 위치의 감지 거리 밖. 넓은 거리의 첫 전투 |
| V3 | `Skeleton_B` | (31, 2.05) | 지붕으로 오르는 골목 앞. 빈집 문(X 42.2)의 감지 거리 밖이고 첫 Skeleton과 겹치지 않는다 |
| V5 | `Ghost_A` | (13.8, 8.2) | 돌 디딤대 위. 몸 반지름 0.7과 순찰 반경 2가 위 발판과 오른쪽 벽 사이에 들어가는 자리다 |
| V5 | `Ghost_B` | (10.1, 14.5) | 2층 긴 발판 위. 떨어지는 널빤지를 오르는 구간의 난이도를 높인다 |
| V6 | `Ghost_A` | (13.5, 5) | 천사상 옆. V1 쪽 입장 위치의 감지 거리 밖이다 |
| V6 | `Ghost_B` | (25, 9.8) | 묘당 지붕 위. 보상으로 가는 지붕 길을 지킨다. 땅 위의 Player는 지붕에 시야가 막혀 감지하지 않는다 |
| V6 | `Skeleton_A` | (38.8, 2.05) | 납골당 앞. 납골당 문(X 47)의 감지 거리 밖이다 |

### 유령을 V3에 두지 않은 이유

- 처음에는 맵 목록에 따라 V3에 유령을 놓았다. 노을이 남은 거리의 보라색·주황색에 푸른 유령이 따로 떠 보여 Skeleton으로 바꿨다.
- 묘지의 달밤은 유령의 색과 이어지고, 기획서도 유령을 묘지에서 벌어진 의식의 결과로 설명한다. 맵 목록의 V3와 V6를 이 배치에 맞췄다.
- V5는 어두운 실내라 어울리고, 종탑과 묘지 가운데 어느 길을 먼저 가도 유령을 한 번씩 만난다.
- V3 오른쪽은 문 세 개가 가까워 입장 직후 감지되므로 비워 두었다. V5의 두 자리는 여유가 거의 없어 옮길 때 지형과의 거리를 다시 계산한다.

### 검증

- 2026-12-30 Play에서 V3의 V1 쪽 입장 위치와 왼쪽 빈집 문 앞, V5의 문 앞과 꼭대기, V6의 V1 쪽 입장 위치와 납골당 문 앞에 4~8초 서 있어도 공격받지 않았다.
- V3의 두 Skeleton 사이(X 23)에 서 있어도 둘 다 감지하지 않아 한 마리씩 싸울 수 있다.
- 유령은 V5에서 순찰, 추격, 돌진, 에너지 볼을 썼고 Player를 놓치면 제자리로 돌아갔다. 왼쪽 발판 두 곳(높이 9, 15.4)까지 따라오며, 거기서 맞으면 벽 쪽으로 밀려 떨어지지 않았다.
- V6의 왼쪽 가시 복귀 지점(X 27.4)은 안전했다. 오른쪽(X 33.6)은 `Skeleton_A`가 가까이 순찰할 때 감지되어 3.7초 뒤에 맞았다.
- V6의 묘당 지붕에서 유령에게 맞으면 왼쪽으로 밀려 석관 위로 떨어진다.
- Console에 새 오류는 없었다. Player는 옮겨 놓고 확인했으며, V5의 널빤지 위에서 맞는 경우와 직접 조작한 난이도는 확인하지 않았다.

## 32. 성 신규 적 배치

2026-12-30. C2, C3, C4에 `Monsters`를 만들고 흑기사 3마리와 파란 마법사 4마리를 놓았다. 새 Script와 Prefab 변경은 없다.

| 맵 | 오브젝트 | 위치 | 이유 |
| --- | --- | --- | --- |
| C2 | `BlackKnight_A` | (16.6, 3) | 아래 성벽길의 첫 흑기사. C1에서 올라온 자리(X 6.4)의 감지 거리 밖이다 |
| C2 | `BlueWizard_A` | (29, 23.41) | C3 문 앞의 단. 위 성벽길로 다가오는 Player를 내려다본다 |
| C3 | `BlackKnight_A` | (19, 3) | 홀 가운데. C2와 C1 쪽 입장 위치에서 모두 멀다 |
| C3 | `BlackKnight_B` | (65, 3) | 도개교 너머의 길목. C4로 가려면 지나야 한다 |
| C3 | `BlueWizard_A` | (68.5, 12) | 오른쪽 위 옆방(서재)의 보상 앞. Dash로 건너온 Player를 막는 선택 경로의 전투다 |
| C4 | `BlueWizard_B` | (3.5, 11) | 둘째 층 왼쪽. 스파이크 헤드 둘을 지나는 Player를 공격하고, 층에 올라선 자리(X 13.4)는 공격 거리 밖이다 |
| C4 | `BlueWizard_A` | (12.5, 20) | 서재 오른쪽. 왼쪽 끝으로 올라온 Player가 공격 거리(6) 밖에서 시작한다 |

### 검증

- 2026-12-30 Play에서 C2의 C1 쪽, C3의 C2·C1 쪽, C4의 양쪽 입장 위치에 4~6초 서 있어도 공격받지 않았다.
- **되돌아올 때:** C3에서 C2로 오면 이동이 끝나고 0.68초, C4에서 C3으로 오면 0.92초 뒤에 피해 3을 받았다. 두 곳 모두 문과 적이 있는 자리가 좁아 위치를 옮겨도 감지 거리 안이다. 33절의 감지 유예로 해결했다.
- **C2 돌무더기:** 흑기사는 위로 올라가지 못하고 X 18.14에 멈춘다. Player가 앞쪽(X 21)에 있으면 돌진 베기에 맞고, 뒤쪽(X 22.6)에 있으면 맞지 않는다.
- **C3 도개교:** 올라가 있을 때와 내려온 뒤 다리 위(X 57)에 서 있을 때 `BlackKnight_B`는 감지하지 않았다. 통로에 들어서면 싸운다.
- **C4 서재:** 왼쪽 끝(X 4.4)에 서 있으면 약 1.6초 뒤에 맞고, 밀려나 아래층으로 떨어진다.
- **C3 옆방:** 입구(X 62.8)에 서 있으면 1.4초 뒤에 맞고, 두 번 맞으면 밀려나 도개교 아래 물길로 떨어진다. 물길에서는 왼쪽으로 뛰어 올라올 수 있다(2026-12-24 확인). 레버 앞(X 51)에서는 감지하지 않았다.
- **C4 둘째 층:** 올라선 자리에 8초 서 있어도 공격받지 않았다. 스파이크 헤드 사이(X 9.3)에서는 1.5초 뒤에 맞고, 오른쪽으로 밀려 스파이크 헤드에도 맞았다.
- C1은 문과 체크포인트가 가까워 어느 자리에 놓아도 입장 직후 감지되므로 파란 마법사를 두지 않았다.
- Console에 새 오류는 없었다. Player는 옮겨 놓고 확인했으며, 벽 점프로 올라오는 실제 조작과 난이도는 확인하지 않았다.

## 33. 도착 후 감지 유예

2026-12-30. 맵에 도착하자마자 일반 적에게 공격받지 않도록 했다.

- **`ArrivalGrace`(새 클래스):** 유예 상태와 시간만 관리한다. 새로 로드된 적이 화면이 열리기 전에 감지하지 않도록 이동 절차가 시작될 때 켜고, 도착한 뒤부터 시간을 잰다. Player가 공격하면 바로 끝낸다.
- **`AdventureRunManager`:** Run 시작, 맵 이동, 가시 복귀, 부활에 유예를 적용한다. 시간은 `_arrivalGraceTime`(1.5초)에서 조정한다.
- **`MonsterTargetHandler`:** 유예 중에는 Player를 감지하지 않는다. 지상·비행 일반 적에 함께 적용되고, 감지 방식이 다른 보스에는 적용되지 않는다.

### 검증

2026-12-30 Play에서 도착한 뒤 가만히 서서 첫 피해까지의 시간을 쟀다.

| 도착 | 변경 전 | 변경 후 |
| --- | --- | --- |
| C3 → C2 | 0.68초 | 2.25초 |
| C4 → C3 | 0.92초 | 2.40초 |
| F3 가시 복귀(X 18.9) | 1.3초 | 2.45초 |
| V6 가시 복귀(X 33.6) | 3.7초 | 3.20초. 순찰하던 Skeleton의 위치에 따라 달라진다 |

- 네 곳 모두 유예는 1.50초에 끝났고, 그 뒤에는 평소처럼 감지하고 공격했다.
- 도착 0.3초 뒤에 공격 요청을 보내면 유예가 바로 끝났다. 부활한 뒤에도 유예가 1.5초 동안 켜졌다.
- Console에 새 오류는 없었다. 공격 요청은 `PlayerInput`의 이벤트를 직접 불러 확인했으며, 키 입력, 보스 맵, 직접 조작한 느낌은 확인하지 않았다.

## 34. 마을·성 기존 적 배치

2026-12-30. V4와 V7에 Skeleton, C1과 C3에 FlyingEye를 놓았다. 새 Script와 Prefab 변경은 없다. 이것으로 마을과 성의 일반 적 배치를 마쳤다.

| 맵 | 오브젝트 | 위치 | 이유 |
| --- | --- | --- | --- |
| V4 | `Skeleton_A` | (12.4, 7.05) | 왼쪽 집 1층. 지하실로 내려가는 구멍 앞이고 문에서 떨어져 있다 |
| V4 | `Skeleton_B` | (29, 2.05) | 오른쪽 집 지하실. 숨은 방으로 가는 부서지는 벽 앞이다 |
| V7 | `Skeleton_A` | (16.8, 14.55) | 입구와 가시 사이. V6 쪽 입장 위치의 감지 거리 밖이다 |
| V7 | `Skeleton_B` | (40, 14.55) | 가시와 돌무더기를 넘은 뒤, 보스 방으로 내려가는 길 앞이다 |
| C1 | `FlyingEye_A` | (17, 7.5) | 내려앉은 다리 위. 적을 적게 두는 맵이라 한 마리만 놓았다 |
| C3 | `FlyingEye_A` | (40, 14.5) | 끊긴 회랑 위. Dash로 건너기 전에 싸우거나 피해야 한다 |

### 검증

2026-12-30 Play에서 Player를 옮겨 놓고 확인했다.

- V4의 두 문, V7의 V6 쪽 입구, C1의 세 입장 위치와 룬석 앞에 3~6초 서 있어도 공격받지 않았다.
- V7의 가시 복귀 지점 두 곳은 석관 위라 Skeleton과 높이가 달라 5초 동안 공격받지 않았다. 보스 방 앞도 안전했다.
- V4 오른쪽 집의 구멍으로 떨어지면 지하실에 내려선 뒤 약 1초 만에 Skeleton에게 맞았다. 떨어지기 전에는 감지하지 않는다.
- C1의 FlyingEye는 다리에 들어서면 공격하고, C3의 FlyingEye는 오른쪽 회랑(X 33)에 서 있으면 1.3초 뒤에 공격했다. C3의 레버 앞과 홀 바닥에서는 감지하지 않았다.
- 순찰하는 Skeleton은 바닥 끝에서 멈춰 떨어지지 않았다. Console에 새 오류는 없었다.
- Dash 도중 FlyingEye에게 맞는 경우와 직접 조작한 난이도는 확인하지 않았다.

## 35. 성 함정 작동

2026-12-30. 그림만 있던 C2 화살과 C3 톱날·화염을 실제 함정으로 바꿨다. 이것으로 월드 설계서에 적힌 성의 함정을 모두 놓았다.

| 맵 | 오브젝트 | 위치 | 설정 |
| --- | --- | --- | --- |
| C2 | `ArrowLauncher` | (26.4, 21.95) | 벽 그림의 발사 구멍에 맞춘 보이지 않는 발사기. 숲과 같은 화살을 2초마다 왼쪽으로 쏘고, 위 성벽길의 낮은 돌(`ArrowStone`)이 막는다 |
| C3 | `Castle_Saw` | X 37.4~40.0, Y 3 | 바닥에 그려진 홈 안에서 왕복한다 |
| C3 | `Castle_FlameJet` | (32.6, 12) | 오른쪽 회랑. 2초 켜지고 2초 꺼진다. 꺼지면 달아오른 쇠살만 남아 자리를 알린다 |

- **`FireTrap`:** 불과 함께 켜고 끌 그림 목록(`burningVisuals`)을 추가했다. 벽에 비친 빛(`Castle_FlameJetGlow`)이 불과 함께 꺼진다. 목록이 빈 기존 `Fire` Prefab의 동작은 같다.
- **`Castle_SawDisc.anim`:** 그림용으로 넣은 좌우 이동을 지우고 회전만 남겼다. 이동은 `SawPatrol`이 맡는다.
- **`Castle_FlameJet_Off`:** 새 그림을 만들지 않고 `Castle_FlameJet.png` 맨 아래의 쇠살 4픽셀을 Sprite로 나눴다.
- `Traps_PictureOnly`는 지웠다.

### 검증

2026-12-30 Play에서 적을 끄고 Player를 옮겨 놓고 확인했다. 함정 피해는 모두 1이다.

- **화살:** 길(X 23)에 서 있으면 2초마다 맞고, 돌 뒤(X 17)와 C3 문 앞에서는 맞지 않았다. 화살은 돌에 닿으면 사라진다.
- **톱날:** 왕복 범위 안에 서 있으면 지나갈 때마다 맞고, 양옆(X 34.5, 42)에서는 맞지 않았다.
- **화염:** 위에 서 있으면 켜질 때 한 번 맞고, 꺼진 동안과 바로 옆(X 30.6)에서는 맞지 않았다. 벽의 빛도 불과 함께 켜지고 꺼졌다.
- Console에 새 오류는 없었다. 함정 소리는 연결하지 않았고, 적과 함정이 함께 있을 때의 난이도는 확인하지 않았다.

## 36. 마을·성 체크포인트

2026-12-30. 그림만 있던 네 맵에 `MapCheckpoint` Prefab을 놓았다. 코드는 바꾸지 않았다. 이것으로 [페이싱](../../../GameDesign/World_Design.md#페이싱)의 8곳이 모두 작동한다.

| 맵 | 오브젝트 | 위치 | Id |
| --- | --- | --- | --- |
| V1 | `Checkpoint_Square` | (20.45, 3) | `Square` |
| V7 | `Checkpoint_Crypt` | (44.4, 3) | `Crypt` |
| C1 | `Checkpoint_Gate` | (4.31, 5) | `Gate` |
| C4 | `Checkpoint_Tower` | (4.7, 4) | `Tower` |

- V1, C1, C4는 룬석 그림 `CheckpointRune`을 지우고 같은 자리에 놓았다. 쓰는 곳이 없어진 `Village_CheckpointRune.png`도 지웠다.
- V7은 입장 위치 `EntryPoint_Checkpoint`를 지우고 제단 오른쪽에 룬석을 세웠다. 제단 촛불을 켜고 끄는 방식은 켜진 모습과 꺼진 모습이 구분되지 않아 쓰지 않았다. 촛불은 늘 켜져 있다.

### 검증

2026-12-30 Play에서 Player를 옮겨 놓고 확인했다.

- 네 곳 모두 닿으면 체력이 6에서 10으로 회복되고 문양이 켜졌다. 다른 룬석을 쓰면 이전 체크포인트의 등록은 풀렸다.
- 사망하면 같은 맵의 룬석 앞에서 최대 체력으로 되살아났고, 3초 동안 공격받지 않았다.
- Console에 새 오류는 없었다.
- V7의 룬석은 오른쪽 통로를 내려와 보스 방으로 가는 길에 있지만, 발판에서 왼쪽으로 멀리 뛰어내리면 지나칠 수 있다. 직접 조작으로 확인하지 않았다.

## 37. 마을 주민 배치

2026-12-30. V1 광장에 주민 2명을 놓았다. 코드는 바꾸지 않았다.

| 오브젝트 | 위치 | 벽 점프를 얻기 전 대사 | 얻은 뒤 대사 |
| --- | --- | --- | --- |
| `Merchant`(좌판 상인) | (39.6, 2) | 주민들이 집에 숨은 사정과 종탑 방향 | 무사히 돌아온 인사 |
| `Gravekeeper`(묘지기) | (45.6, 2) | 되살아난 해골과 묘지 방향, 납골당에 간 대사제 | 대사제의 안부 부탁 |

- 두 Prefab은 `GuideNPC`의 Variant이고 `Assets/Prefabs/Agent/NPC/이름/`에 있다. 대사는 `Assets/Prefabs/@Data/Dialogue/`의 `이름_Default`와 `이름_WallJumpUnlocked`이며, `AbilityDialogueSelector`가 벽 점프 해금 여부로 고른다.
- V1 소품의 그리기 순서가 2~7이라 기본값 0에서는 가려진다. 그래서 Variant의 그리기 순서를 10으로 올렸다.
- 대사제의 타락은 말하지 않는다. 납골당을 마친 뒤의 대사는 4단계에서 대사제 보스를 만들 때 정한다.

### 검증

2026-12-30 Play에서 Player를 앞에 옮겨 놓고 가상 키로 말을 걸었다.

- 벽 점프를 얻기 전과 얻은 뒤의 대사가 두 사람 모두 맞게 나왔다. 대화가 끝나면 게임이 다시 움직였다.
- 두 사람 모두 소품에 가려지지 않았다. 세이브 파일은 그대로였고 Console에 새 오류는 없었다.
- 묘지기와 대화할 때 화면 왼쪽의 상인과 대화창의 이름이 겹쳐 읽기 어렵다. 대화창 위쪽이 투명해서 생기는 문제이고 고치지 않았다.

## 38. 사제 배치와 대화 종료 입력

2026-12-30. 사제를 마을에 놓고, 진행에 따라 한 번에 한 곳에만 나오게 했다. 새 스크립트와 Prefab은 만들지 않았다.

| 맵 | 위치 | 나오는 때 | 조건 오브젝트 |
| --- | --- | --- | --- |
| F1 | (16.55, 3) | 잿불 악마를 쓰러뜨리기 전 | `Progress_CinderDefeated` |
| V1 | (23.6, 2) | 벽 점프를 얻기 전 | `Progress_WallJumpUnlocked` |
| V2 | (18.3, 2) | 벽 점프를 얻은 뒤 | 기존 `State_After` 묶음 |

- 세 곳 모두 `GuideNPC` Prefab이다. V1과 V2에서는 소품에 가려지지 않도록 그리기 순서를 10으로 올렸다.
- V1 대사는 `GuideNPC_Village`다. V2는 콤보를 얻기 전 `GuideNPC_ChapelSwordReady`, 얻은 뒤 `GuideNPC_ChapelSwordTaken`이다.
- V2 대사는 Player가 기사단의 유일한 생존자임을 전한다. 사제가 봉인하던 자리에 있었는지는 정하지 않아 "사제들이" 봉인했다고 말한다. 왕의 저주와 흑기사의 정체는 말하지 않는다.
- 벽 점프를 얻은 뒤의 상인 대사에 사제가 예배당에 있다는 한 줄을 더했다.
- V2의 자리 표시용 `PriestSpot`은 지웠다.
- V1과 V2의 조건에는 4단계에서 대사제 처치를 더한다. [대사제 연결 결과](../../../FSM/Work/Result/High_Priest_Connection_Result.md)

### 대화 종료 입력

Space로 대화를 끝내면 Player가 점프했다. 대화창이 닫히면서 입력을 바로 풀어, 같은 Space가 점프로도 처리됐기 때문이다. `UIDialogueController`가 다음 프레임에 입력을 풀게 했다.

### 검증

2026-12-30 Play에서 Player를 옮겨 놓고 가상 키로 확인했다.

| 끝낸 키 | 수정 전 상승 | 수정 후 상승 |
| --- | --- | --- |
| Space | 0.82 | 0 |
| Space를 누른 채 | 3.23 | 0 |
| Enter, 마우스 클릭 | 0 | 0 |

- 대화를 끝낸 뒤 다시 누른 Space로는 바로 점프했다. V2의 잠긴 뒷문 안내도 결과가 같았다.
- 잿불 악마 처치와 벽 점프 획득 전후로 세 맵을 확인했다. 사제는 매번 한 곳에만 있었고 대사가 맞게 나왔다.
- 검을 얻으면 V2 대사가 바뀌었다. V1 예배당 문, V2 검과 뒷문도 그대로 작동했다.
- 대화 중에 Play를 멈춰도 오류가 없었다. 세이브 파일은 그대로였고 Console에 새 오류는 없었다.
- 직접 조작한 확인은 남았다.

## 39. 놓치기 쉬운 지름길 표시

2026-12-30. F4에서 F1로 가는 문이 F1의 잠긴 문과 똑같이 생겨, 들어갈 수 있는데도 지나치게 됐다. 맵 19개의 문과 레버를 살펴 같은 문제가 있는 두 곳을 함께 고쳤다. 코드는 바꾸지 않았다.

| 맵 | 전 | 후 |
| --- | --- | --- |
| F4 → F1 문 | 닫힌 말뚝. 처음 연 뒤에 사라졌다 | 갱목이 받친 굴(`GoblinTunnel`)이 처음부터 보인다. 입구 양옆에 발광 버섯을 놓았다 |
| V1 → F1 목책 문 | 닫힌 문. 처음 연 뒤에 열린 그림으로 바뀌었다 | 열린 그림(`PalisadeGateOpen`)이 처음부터 보인다 |
| C3 → C1 성문 레버 | 진행 방향과 반대쪽의 어두운 벽 앞에 있었다 | 옆 기둥에 화로(`Castle_FireBasket`)를 하나 더했다 |

- 굴은 안쪽 갱목일수록 작고 낮게 그려 아래로 내려가는 통로로 보이게 했다. 바깥 풍경이 보이면 소굴 바로 건너편이 F1 야영지처럼 느껴져 보이지 않게 했다.
- `GoblinTunnel`과 `GoblinBanner`는 `MapObject` 52·53에 둔다. 모닥불과 버섯의 빛 그림보다 뒤에 두면 굴 안이 뿌옇게 보인다.
- F4와 V1의 `Doorway_To_F1`에서는 그림을 바꿀 일이 없어 `ShortcutOpenCondition`과 `ProgressStateObjects`를 뺐다. 처음 여는 쪽을 정하는 `ShortcutDoorLock`은 그대로다. F1의 두 문은 열리기 전까지 닫힌 그림을 쓴다.
- C3 도개교 레버에는 불을 더하지 않았다. 무너지는 바닥을 건너면 반드시 닿는 자리에 있고, 아래층의 도개교에서 올려다볼 때는 쇠사슬이 길을 알려 준다.

### 검증

2026-12-30 Play에서 Player를 옮겨 놓고 가상 키로 확인했다.

- 새 월드 상태에서 F1의 두 문은 잠겨 있었다. F4 문과 V1 문은 처음부터 열렸고, 연 뒤에는 F1에서도 돌아갈 수 있었다.
- C3 레버를 당기기 전에는 성문으로 나갈 수 없었고, 당긴 뒤에는 C1로 이동했다.
- 세이브 파일은 그대로였고 Console에 새 오류는 없었다. 직접 조작한 확인은 남았다.

## 40. 무기 조각 그림 적용

2026-12-30. F4 첫 망루의 빨간 보물상자를 무기 조각 그림으로 바꿨다. 코드는 바꾸지 않았다.

- **그림:** 은빛 강철 검의 부러진 칼끝(`WeaponShard`, 27×27px)과 푸른 오라(`WeaponShard_Aura`)다. 붉은 보석인 체력 조각, 금빛인 능력 획득물과 모양·색으로 구분한다.
- **Prefab:** `HealthShardPickup`과 같은 구성으로 `WeaponShardPickup`을 만들었다. 조각 정의(`Upgrade_Weapon`)가 들어 있어 배치할 때는 `_id`만 정한다.
- **F4:** 기록 Id `WeaponShard_LeverTower`를 그대로 써서 이전 획득 기록이 이어진다.
- **삭제:** `Chest*` 9개와 상자 그림을 쓰던 `UpgradePickup` Prefab을 지웠다. 스크립트 `UpgradePickup`은 두 조각 Prefab이 쓴다. `AbilityPickup`의 기본 그림과 Controller는 비웠다.

### 검증

- 2026-12-30 Play에서 Player를 옮겨 놓고 가상 키로 확인했다. 조각을 얻으면 떠오르며 사라지고 월드 상태에 무기 조각이 하나 늘었다. F3에 갔다 돌아와도 다시 나타나지 않았다.
- 무기 조각 하나로 `DamageBonus`가 0에서 1이 됐다.
- `AbilityPickup`에서 만든 F5 바람 깃털도 그림이 그대로였고 Dash를 얻었다.
- 세이브 파일은 그대로였고 Console에 새 오류는 없었다. 직접 조작한 확인은 남았다.

## 41. 지키는 적과 조각 배치

2026-12-30. 무기 조각을 지키는 적을 모두 쓰러뜨려야 얻게 하고, 마을과 성에 무기 조각 2개와 체력 조각 4개를 놓았다.

| 맵 | 조각 | 위치 | 조건 |
| --- | --- | --- | --- |
| F4 | 무기 `WeaponShard_LeverTower` | 망루 꼭대기(그대로) | 망루 위 고블린 |
| V7 | 무기 `WeaponShard_RubbleHeap` | 위층 돌무더기 위 | 위층 스켈레톤 둘 |
| C2 | 무기 `WeaponShard_KnightStatue` | 기사 석상 앞 | 흑기사 |
| V3 | 체력 `HealthShard_RoofEnd` | 빈집 지붕 끝 | 벽 점프 |
| V6 | 체력 `HealthShard_CryptRoof` | 납골당 지붕 | Dash |
| C2 | 체력 `HealthShard_HiddenLedge` | 숨은 턱 | 탑 왼쪽 아치로 내려서기 |
| C3 | 체력 `HealthShard_Study` | 옆방 책상 | Dash |

- **마을 위치:** 두 갈래의 순서가 자유로워 V3~V5에 두면 묘지부터 간 Player가 조각 없이 보스를 만난다. 그래서 보스가 있는 V7에 두었다.
- **연출:** 마지막 적이 쓰러지면 0.7초 뒤 카메라가 조각으로 가서(0.75초) 비추고(1.25초) 돌아온다(1초). 소리는 `SFX_AbilityPickup`이다. 맵마다 한 번만 나온다.
- **상호작용:** 땅을 딛고 있을 때만 받는다. V6 지붕 아래에서 뛰면 지붕 위 조각이 탐지 범위에 들어와 Dash 없이 얻을 수 있었다.
- **임시 그림:** C2와 C3에 그려 둔 `RewardMark`를 실제 조각으로 바꿨다.

### 검증

2026-12-30 Play에서 Player를 옮겨 놓고 가상 키로 확인했다. 적은 피해를 직접 줘서 쓰러뜨렸다.

- **무기 조각 3곳:** 쓰러뜨리기 전에는 `E`로 얻을 수 없었다(F4). V7에서 하나만 쓰러뜨리면 그대로였다. 모두 쓰러뜨리면 정한 시간대로 연출이 나오고 조작이 풀렸으며 조각을 얻었다.
- **재입장:** 얻은 뒤에는 나타나지 않았다. 쓰러뜨리고 얻지 않은 채 돌아오면 연출 없이 빛나는 조각이 있었다. 전에 F4 조각을 얻은 세이브에서는 빛을 잃은 모습도 연출도 나오지 않았다.
- **고친 문제:** 연출 도중 맵을 떠나면 조작이 잠긴 채 남았다. `CameraFocusShot`이 꺼질 때 되돌리게 하고 다시 확인했다.
- **체력 조각 4곳:** 모두 얻었다. V6 지붕 아래에서 뛰어 `E`를 누르면 조각이 탐지됐지만 얻어지지 않았다.
- **다른 상호작용:** V6 문, C3 레버, V1 상인 대화가 땅에서 그대로 작동했다.
- 세이브 파일은 그대로였고 마지막 실행에서 새 오류는 없었다. 길을 따라가 직접 싸우고 얻는 확인은 남았다.

## 42. 맵별 배치 점검과 C3 무너지는 바닥

2026-12-30. 맵 Scene 19개에 놓인 것을 읽어 월드 설계서의 맵 목록, 연결도, 페이싱 표와 비교했다.

- **설계와 같은 것:** 체크포인트 8곳, 체력 조각 8개, 무기 조각 3개, 일반 적과 NPC. 출구 46개는 도착할 입장 위치와 돌아오는 출구가 모두 있다.
- **빠진 것:** C3의 무너지는 바닥 4칸이 그림과 고정된 Collider뿐이었다.
- **설계서를 고친 것:** FT와 F4의 가시, FT의 떨어지는 통나무를 맵 목록에 더했다. C5는 전투 전에 C4로 돌아갈 수 있다고 고쳤다.
- **4단계에서 할 것:** V7과 C5의 보스, V2 뒷문·제단·사제의 납골당 보스 조건.

C3에는 `FallingPlatform`의 Variant인 `Castle_CrumblingSlab`을 한 칸씩 4개 놓고, 고정된 Collider와 그림을 지웠다. 새 Script는 없다. 그림은 칸마다 높이가 1~2px 다르지만, 걸을 때 걸리지 않도록 Collider 윗면은 Y 12로 맞췄다.

바닥 아래에 그려져 있던 나무 버팀목은 뺐다. 이 게임에서 버팀목은 안전한 발판의 표시이고, 떨어지는 바닥이 버팀목을 지나갔다. `Castle_InnerWallHearth`와 `Castle_InnerWallRose` 두 장을 바꿨으며 버팀목 자리 말고는 달라진 픽셀이 없다.

### 검증

2026-12-30 Play에서 가상 키로 확인했다.

- 왼쪽 회랑에서 점프와 Dash로 9유닛 틈을 건너 첫 칸에 내리고, 멈추지 않고 달려 레버까지 갔다. 밟은 칸은 0.5초 뒤 차례로 떨어졌고 Player는 떨어지지 않았다.
- 한 칸 위에 서 있으면 그 칸과 함께 떨어져 홀 바닥에 내려섰다. 밟지 않은 칸은 그대로였다. 떨어진 칸은 사라지고 3초 뒤 돌아왔다.
- 레버가 작동했다. 세이브 파일은 그대로였고 Console에 새 오류는 없었다. 직접 조작한 난이도 확인은 남았다.

### F2·FT 통나무 간격

두 맵 모두 통나무 사이가 0.8유닛이라, 첫 통나무에 오르면 뛰지 않고 두 번째 통나무까지 걸어갔다. FT는 끝에서 오른쪽 나무까지도 걸어서 건넜다.

- **F2:** 두 번째 통나무와 밧줄을 1유닛 위, 0.7유닛 오른쪽으로 옮기고 밧줄 길이를 나뭇가지에 맞춰 줄였다.
- **FT:** 폭이 좁아 오른쪽으로 더 옮기면 나무에 붙으므로 1.5유닛 위, 0.6유닛 오른쪽으로 옮겼다.

- 2026-12-30 Play에서 가상 키로 확인했다. 첫 통나무에서 걸으면 떨어지고, 왼쪽 끝에서 한 번에 두 번째 통나무로 뛰어도 닿지 않았다. 통나무마다 뛰면 건넜고 오른쪽에서도 돌아왔다. 두 번째 통나무에서 오른쪽 땅으로는 걸어서 내려선다.
- FT도 첫 통나무에서 걸으면 떨어지고, 통나무마다 뛰면 양쪽 방향으로 건넜다. 왼쪽 끝을 벗어나는 순간에 뛰면 한 번에 두 번째 통나무에 닿는다. 벽 점프를 얻은 뒤의 선택 경로라 그대로 둔다.
- 세이브 파일은 그대로였고 Console에 새 오류는 없었다. 직접 조작한 확인은 남았다.

## 43. 연출 중 일시정지와 단순화

[코드 규칙 점검](../../../QA/Code_Rule_Audit.md)의 A4, B23, F10이다.

- **일시정지:** `CameraFocusShot`이 조작을 막은 동안 Esc로 일시정지했다가 재개하면 연출이 끝나기 전에 조작이 풀렸다. `PauseController`는 이제 입력이 막혀 있으면 열리지 않는다. 대화도 입력을 막으므로 대화창을 따로 확인하던 조건은 뺐다.
- **대화:** `DialogueSequencePlayer.Play`의 종료 콜백과 반환값은 쓰는 곳이 없어 지웠다.
- **함정:** `TrapContactDamage`는 여러 Collider를 세던 목록 두 개를 없애고, 닿을 때 피해만 준다.

### 검증

2026-12-30 Play에서 가상 키로 확인했다.

- 연출을 시작한 직후와 비추는 중에 Esc를 눌러도 일시정지가 열리지 않고 조작이 막혀 있었다. 연출이 끝난 뒤에는 정상으로 열리고 닫혔다.
- NPC 대화와 잠긴 문 대사는 끝까지 넘어가고 다시 열렸다. 대화 중 Esc는 무시됐다.
- 톱날은 머무는 동안 한 번, 나갔다 들어오면 다시 한 번 피해를 줬다. 불은 켜질 때마다 한 번, 낙하 함정은 닿을 때 한 번이었다.
- 세이브 파일은 그대로였고 Console에 새 오류는 없었다.

## 44. 타지 못하는 벽 구분

같은 벽에서 이어 뛸 수 있게 되면서([FSM 로그](../../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#4141-벽-타기-조작-개선)) 투명 벽과 구간을 건너뛰는 면을 타지 못하게 했다. 맵 19개의 세로 면을 그림과 겹쳐 보고 벽 그림이 없는 곳을 골랐다.

| 맵 | 변경 |
| --- | --- |
| F3 | 오른쪽 위와 왼쪽 중간의 화면 끝에 타지 못하는 면을 놓았다. |
| V1 · V3 · V6 | V1 왼쪽, V3·V6 오른쪽 화면 끝에 타지 못하는 면을 놓았다. |
| V6 | 체력 조각 옆 `Stop_CryptGable`을 `Wall` 레이어로 옮겼다. |
| C2 | 왼쪽 화면 끝 `LeftEnd`를 `Wall` 레이어로 옮겼다. 위로 올라 탑을 넘어가는 것도 막는다. |
| C3 | 올라가 있는 도개교에 타지 못하는 면을 놓았다. 레버 없이 위쪽 통로로 오르지 못한다. |
| C5 | 전투 장벽을 `Ground` 레이어로 옮겼다. 왼쪽 장벽이 벽면보다 앞서 있어 전투 중 벽을 타지 못하게 되기 때문이다. |

나머지 투명한 끝벽은 출구 뒤에 있어 닿지 않는다.

### 검증

2027-01-02 Play에서 가상 키로 확인했다. 위 면에는 붙지 않고 계속 밀어도 바닥으로 떨어진다. C5는 장벽이 켜진 상태에서 양쪽 벽을 타고 올랐다.

## 45. V7 문 장벽을 벽면에 맞춤

- 대사제의 번지는 불을 벽에 매달려 피할 수 있게 `Village_V7`의 `LeftBarrier`·`RightBarrier`를 고쳤다. 장벽이 위쪽 벽면보다 0.4유닛 들어가 있어, 벽에 붙어 뛰면 벽 밑 틈에 끼어 오르지 못했다.
- `BoxCollider2D`의 Offset X를 왼쪽 0.4, 오른쪽 -0.4로 두어 안쪽 면을 벽면(x 7, 39)에 맞추고 레이어를 `Ground`로 바꿨다. 쇠창살 그림의 자리는 그대로다.
- **확인:** 저장한 맵의 양쪽 벽에서 두 번씩 바닥부터 올라 불길을 피했다. 교전이 시작될 때 Player는 장벽에서 9유닛 떨어져 있어 겹치지 않고, 대사제를 처치하면 양쪽 문을 지나간다.

## 46. 맵 안내 보강

- **V6 철문:** 문이 출구보다 안쪽에 있어 지난 뒤에도 더 걸어야 맵이 바뀌었다. `Village_V6`의 철문을 화면 왼쪽 끝으로 옮기고 가로등과 울타리를 다시 맞췄다. 출구 판정과 입장 위치는 그대로다.
- **V7 길 안내:** 대사제를 쓰러뜨린 뒤 왼쪽 통로로 올라갈 수 있음을 알기 어려웠다. `BossExitGuide`와 `ExitLantern.prefab`을 만들어, 대사제가 무너지면 통로를 비추고 등불 네 개를 아래에서 위로 켠다.
- **잠긴 무기 조각:** `GuardedWeaponShard.prefab`의 `Sealed`에 깜빡임과 `SealedPickupNotice`를 붙였다. 대화창은 조작을 막아 지키는 적에게 맞을 수 있으므로 화면 알림으로 알린다. F4, V7, C2에 함께 적용된다.
- **C2 체력 조각:** 맵은 그대로 두고, 왼쪽 벽을 타고 올라 점프와 Dash로 건너는 길을 정식 경로로 정했다.

### 검증

2027-01-02 Play에서 확인했다.

- 대사제가 사라진 뒤 통로를 비추고 등불이 1초 안에 모두 켜졌다. 그동안 조작이 막혔다가 Player에게 돌아오며 풀렸다. 나갔다 들어오면 연출 없이 켜져 있었다.
- V6 철문을 지나 V1로 나가고 V1에서 돌아왔다. 돌아온 자리에서 바로 다시 나가지 않았다.
- 무기 조각 세 곳에서 잠긴 동안 깜빡이고, `E`를 연달아 눌러도 알림은 한 번만 떴다. 지키는 적을 쓰러뜨리면 얻을 수 있었고, 얻은 뒤 다시 들어오면 나타나지 않았다.
- C2 왼쪽 벽은 점프를 길게 눌러 1.5초 만에 꼭대기에 올라섰고, 꼭대기에서 숨은 턱까지 세 번 모두 건넜다. 점프를 짧게 누르면 꼭대기 바로 아래에서 더 오르지 못했다.

## 47. 마을과 성의 배경음

- V1~V6과 C1~C4에는 배경음이 없어 앞 맵의 곡이 이어졌다. `MapRoot` 아래에 `SceneBgm`을 두고 `BGM_Village`와 `BGM_Castle`을 지정했다.
- 마을 곡을 33초짜리 Spark of Power에서 61초짜리 Village Green으로 바꿨다(사용자). 마을은 맵이 일곱 개라 짧은 곡이 자주 되풀이됐다. `BGM_Village`의 클립을 바꿨으므로 V7의 전투 전후에도 같은 곡이 난다.
- **확인:** Play에서 F1부터 마을과 성의 모든 맵을 거쳐 F1로 돌아왔다. 곡은 지역이 바뀔 때와 대사제·왕의 교전 때만 바뀌고, 같은 지역의 맵을 옮길 때는 끊기지 않았다.

## 48. 맵 장치의 소리

- 레버, 금 간 벽, 벽 붙기, 획득물의 임시음을 골라 둔 소리로 바꾸고, 소리가 없던 문·쇠창살·도개교, 잠긴 문, 지름길, 대화 넘김에 소리를 넣었다.
- `ProgressMover`는 움직이기만 하고 `MoveStarted`로 알린다. 소리는 새 클래스 `ProgressMoverSoundEmitter`가 맡는다. 맵에 들어와 자리를 맞출 때는 알리지 않으므로 이미 연 문은 다시 울리지 않는다.
- 골라 둔 `SFX_Drawbridge`는 쿵 하는 순간이 다리가 내려앉은 뒤 0.5초 늦었다. 문과 다리의 소리를 움직이는 시간에 맞춰 다시 섞고, 나무 문(`SFX_Gate`)과 쇠창살(`SFX_Portcullis`)을 나눴다(사용자).
- 지름길을 처음 열 때는 여는 소리와 문 이동음이 함께 난다. 문 이동음을 빼려면 `MapDoor`가 지름길의 개방 상태를 알아야 해서 그대로 두었다.
- **확인:** Play에서 레버 세 개, 잠긴 문 네 곳, 지름길, 대화, 금 간 벽, 체력 조각과 능력, 벽 붙기, V7 등불이 각각 정한 소리를 한 번씩 냈다. 레버를 당긴 뒤 F4를 나갔다 들어와도 문소리가 다시 나지 않았다. V2의 황금 검은 조건을 채우기 전이라 얻어 보지 않았고, 같은 코드를 쓰는 다른 능력 두 개로 확인했다.

## 49. 함정 소리와 거리

- 화살, 화염, 스파이크 헤드, 톱날에 소리가 없었다. 화살은 쏠 때와 박힐 때, 스파이크 헤드는 찍을 때와 올라가는 동안, 화염과 톱날은 켜져 있는 동안 소리를 낸다.
- 처음에는 화면에 보일 때만 내려고 했으나, 화면 끝을 넘을 때마다 소리가 켜졌다 꺼지고 미리 듣고 조심할 수 없었다(사용자). 화면 중앙과의 거리에 따라 작아지고 좌우로 치우치게 바꿨다.
- 거리 계산은 `SoundFalloff`, 이어지는 소리는 `SustainedSoundEmitter`가 맡는다. 함정 클래스는 정한 순간에 소리를 내거나 켜고 끄기만 한다. 적용 범위는 함정뿐이며 Scene은 바꾸지 않았다.
- 화염은 골라 둔 소리가 0.6초에 잦아들어 2초짜리 불길에 짧았다. 마법 효과음으로 늘린 판은 불처럼 들리지 않아(사용자) 실제 불 녹음으로 다시 섞었다.
- **확인:** Play에서 F4의 톱날은 21.6유닛에서 들리지 않고 12유닛에서 0.3, 3유닛에서 1.0의 크기였으며 좌우도 맞았다. 일시정지하면 멈췄다가 이어졌다. Player가 맞은 화살은 박히는 소리를 내지 않았다. C4의 체인은 올라가는 2.9초 동안만, C3의 불길은 켜진 2초 동안만 났다. C2에서 17유닛 아래에 있으면 화살 소리가 들리지 않았다.

## 50. 바닥별 발걸음

- 모든 맵에서 풀 밟는 소리가 났다. 맵 18곳의 `MapRoot`와 발판에 `GroundSurface`로 바닥을 지정했다. F2는 기본이 풀이라 Scene을 바꾸지 않고 통나무 Prefab에만 지정했다.
- 타일 지형은 Collider가 하나로 합쳐져 개울과 포장길을 구별할 수 없다. 지형을 나누면 이음매에 걸릴 수 있어, 부딪히지 않는 구역을 새 레이어 `GroundSurface`에 따로 두었다.
- 계획에는 V1·V3·V6의 땅이 흙이었으나 그림은 돌 포장길과 풀밭이라 그림을 따랐다. 흙은 F6의 불탄 전투장에만 쓴다.
- **확인:** Play에서 맵 19곳의 바닥에 떨어져 착지음이 지정과 같은지 확인했다. F1의 풀에서 개울로, V1의 풀과 포장길 사이를 걸을 때 경계를 넘은 다음 걸음부터 소리가 바뀌었다. C3의 도개교는 지정만 확인했고 밟아 보지는 않았다.

## 51. 벽이 무너지는 그림

- 벽이 부서질 때 네모난 파편 30개가 떨어지던 것을, 금이 달아오른 뒤 돌덩이로 무너지는 그림으로 바꿨다. 새로 그린 돌은 원래 벽과 어울리지 않아(사용자) F2와 V4의 벽 그림을 금을 따라 잘라 만들었다.
- 1, 2타의 파편도 그 벽에서 잘라낸 작은 조각으로 바꿨다. 기존 설정은 대부분 벽 앞에서 곧장 떨어져 잘 보이지 않아, 벽 가운데에서 바깥으로 튀게 하고 수를 6개에서 10개로 늘렸다.
- 벽마다 그림이 달라 `WallBreak` 폴더에 숲과 마을의 Prefab과 Material을 두었다. F2와 V4에서 파편 색을 바꾸던 값은 지웠다.
- **확인:** Play에서 두 벽을 세 번씩 때렸다. 무너지는 첫 그림이 원래 벽과 겹쳤고 1.3초 뒤 남은 것이 없었다. 벽을 부순 F2에 다시 들어가면 이펙트 없이 열려 있었다.

## 52. 체력 조각을 얻는 연출

- 보석이 떠오르며 흐려지기만 해 얻었다는 느낌이 약했다. 보석이 달아올라 여섯 조각으로 깨지고, 조각이 하나씩 Player에게 빨려 들어 빛나게 했다. 조각은 쓰던 보석 그림을 면을 따라 잘랐다.
- 깨지는 시점을 클립 Event로 알려 `OneTimePickup`은 바꾸지 않았다. 여는 클립은 무기 조각과 함께 쓰던 것이라 체력 조각용 `HealthShard_Shatter`를 따로 만들었다. 무기 조각은 그대로다.
- 빛이 몸에 들어온 뒤 알림이 뜨도록 체력 조각의 `_revealDelay`를 0.6초에서 1초로 늘렸다. 기록과 최대 체력 증가는 전과 같이 누른 순간에 일어난다.
- **확인:** Play에서 `E`로 F2와 V3의 체력 조각을 얻었다. 서 있을 때와 달아날 때 모두 조각과 빛이 Player에게 모였고, 알림은 약 1초 뒤에 떴으며 최대 체력이 1씩 늘었다. F2에 다시 들어가면 조각이 없었다.
