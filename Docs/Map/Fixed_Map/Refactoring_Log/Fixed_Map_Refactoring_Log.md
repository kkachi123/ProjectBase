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
