# 고정 맵 Scene 로드 구조

[목차](README.md) · 이전: [04 Combat Editor](04_Combat_Editor.md) · 다음: [06 진행과 저장](06_Progression.md)

Run은 상주하는 Play 씬 위에 고정 맵 Scene 하나를 Additive로 로드한다. Player·카메라·UI는 Play 씬에, 지형·입장 위치·문·맵 오브젝트는 맵 Scene에 둔다. 시작·맵 이동·리스폰은 모두 같은 맵 진입 경로(`MapEntryService`)를 쓴다.

## 규칙

- **Scene 소속:** 맵 로드 후 Active Scene은 맵 Scene이다. Run 중 부모 없이 생성된 오브젝트는 맵 Scene에 속해 맵과 함께 정리되고, Player는 생성 직후 Play 씬으로 옮겨 맵 교체에도 유지된다.
- **조명:** Global Light 2D는 Play 씬에 하나만 배치한다. 맵 Scene에는 넣지 않는다.
- **카메라:** Play 씬 `Main Camera`의 `PlayCamera`가 `Awake`에서 `CameraManager`에 자신을 등록한다. 추적·경계·흔들림 요청은 모두 `CameraManager`를 거친다.
- **Scene 간 참조:** 직렬화할 수 없으므로 맵 Scene의 `MapRoot`가 `Awake`에서 상주 로더에 자신을 등록한다. 런타임 탐색(`Find`, `GetComponentsInChildren`)은 쓰지 않는다.
- **실패 복구 없음:** 맵 제작 오류는 원인이 드러나게 남긴다. Build Settings에 없는 Scene은 Unity 로드 오류, 입장 id 오타는 `MapRoot.GetEntryPosition`의 오류 로그(위치는 `MapRoot` 위치로 대체)로 확인한다.

맵 Scene 제작 규칙은 [고정 맵 Scene 제작 가이드](../Map/Fixed_Map/ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)를 따른다.

## Scene 구성

```text
Title (Managers: DontDestroyOnLoad — SceneFlowManager, MapSceneLoader, AdventureRunManager …)
  → Play (EventSystem, UIRoot, Main Camera, Global Light 2D, Player)
      └─ Additive 맵 Scene 1개 (MapRoot, Grid/Ground, EntryPoint, MapDoor, 체크포인트·몬스터·보스 등) — Active Scene
```

## Run 절차 구성

**요청과 절차:** 모든 요청은 `AdventureRunManager`를 거쳐 절차 하나로 이어진다.

```mermaid
flowchart LR
    SF["SceneFlowManager"] -- "StartRun 대기" --> ARM["AdventureRunManager"]
    Exit["MapExit<br>MapDoor · MapEdgeExit"] -- "TravelTo" --> ARM
    Death["PlayerController<br>사망 완료"] -- "FailRun" --> ARM
    Hazard["ReturnHazard<br>가시 접촉"] -- "ReturnFromHazard" --> ARM
    ARM -- "Run 시작" --> Start["MapEntryService<br>RunPlayerSpawner"]
    ARM -- "맵 이동" --> Travel["MapTravelFlow"]
    ARM -- "사망 복귀" --> Resp["RespawnFlow"]
    ARM -- "가시 복귀" --> HR["HazardReturnFlow"]
```

**절차가 쓰는 부품:** `—`는 쓰지 않는다는 뜻이다.

| 절차 | `ScreenTransition` | `MapEntryService` | Player 배치 |
| --- | --- | --- | --- |
| Run 시작(`AdventureRunManager`) | — | 맵 진입 | `RunPlayerSpawner`로 생성 |
| `MapTravelFlow` | 가림·해제 | 맵 진입 | `PlayerSpawnManager`로 이동 |
| `RespawnFlow` | 가림·해제 | 맵 진입 | `RunPlayerSpawner`로 다시 생성 |
| `HazardReturnFlow` | 가림·해제 | 복귀 지점 조회 | `PlayerSpawnManager`로 이동 |

**부품과 상주 관리자**

```mermaid
flowchart LR
    Entry["MapEntryService"] -- "맵 교체" --> Loader["MapSceneLoader"]
    Root["MapRoot<br>맵 Scene"] -. "Awake 등록" .-> Loader
    Spawner["RunPlayerSpawner"] -- "생성·등록" --> PSM["PlayerSpawnManager"]
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `SceneFlowManager` | Title `Managers` | Title↔Play 전환과 페이드·로딩. Play 로드 후 `StartRun`을 기다리고, `Playing`이 아니면 Title로 돌아간다. |
| `AdventureRunManager` | Title `Managers` | Run 상태와 시작·이동·종료 분기. 시작 맵(`_startMapScene`)·입장 id(`_startEntryId`)를 가지며, `Start`에서 아래 절차 객체를 조립한다. 공개 API는 `StartRun`·`TravelTo`·`EndRun`·`FailRun`·`ClearRun`. |
| `MapEntryService` | Run 절차(C#) | 맵 Scene 교체, 입장 위치 확인(`EntryPosition`), 카메라 경계 지정. 가시 복귀 지점(`HazardReturnPosition`)을 보관하고 맵에 들어올 때 입장 위치로 초기화한다. 들어온 맵은 [지도](07_UI.md#지도)가 읽도록 `WorldState`에 방문으로 기록한다. |
| `RunPlayerSpawner` | Run 절차(C#) | Player 생성, Play 씬 이동, 한 프레임 뒤 등록·카메라 연결. |
| `MapTravelFlow`·`RespawnFlow`·`HazardReturnFlow` | Run 절차(C#) | 맵 이동, 사망 복귀, 가시 복귀 절차. |
| `ArrivalGrace` | Run 절차(C#) | 도착 후 감지 유예. 절차가 시작될 때 켜지고, 끝난 뒤 `AdventureRunManager._arrivalGraceTime`(1.5초)이 지나거나 Player가 공격하면 끝난다. 일반 적의 `MonsterTargetHandler`가 `IsArrivalGraceActive`로 확인하며 보스에는 적용하지 않는다. |
| `ScreenTransition` | Run 절차(C#) | 화면 가림(`Cover`: 페이드·일시정지)과 해제(`Reveal`, 화면이 다 보일 때까지 기다리면 `RevealAndWait`). 암전은 `UIOverlayController`가 그린다. |
| `CameraManager`·`PlayCamera` | Title `Managers`·Play `Main Camera` | `PlayCamera`가 등록한 카메라에 추적 대상·경계·순간 이동·흔들림을 전달한다. |
| `MapSceneLoader` | Title `Managers` | 맵 Scene 하나의 Unload·Additive 로드와 Active Scene 지정. 등록된 `MapRoot`를 `CurrentMap`으로 둔다. |
| `MapRoot`·`MapEntryPoint` | 맵 Scene | 맵 루트(입장 위치 목록 `_entryPoints`, 카메라 경계 `_cameraBounds`)와 입장 id·위치. |
| `PlayerSpawnManager` | Run 하위 | Player 생성·이동·등록·제거. 생성하거나 옮길 때 `GroundPlacement`가 계산한 위치에 세운다. |
| `GroundPlacement` | Run 절차(C#) | 몸통 Collider를 입장 위치에서 아래로 내려 바닥에 닿는 위치를 계산한다. 1.5유닛 안에 바닥이 없으면 입장 위치를 그대로 쓴다. |
| `MapExit` | 맵 Scene(추상) | 목적지(`_targetScene`·`_targetEntryId`)를 갖고 `TravelTo`로 이동을 요청한다. 언제 나갈지는 구현 클래스가 정한다. |
| `MapDoor` | 맵 Scene | 상호작용하면 나가는 문. `_lock`(`DoorLock`)이 있으면 허용할 때만 이동하고 문소리를 낸다. |
| `MapEdgeExit` | 맵 Scene | 살아 있는 Player가 닿으면 나가는 맵 가장자리. |
| `HazardReturnPoint` | 맵 Scene | Player가 지나가면 자기 위치를 가시 복귀 지점으로 알린다. |
| `ReturnHazard` | 맵 Scene | Player가 닿으면 피해를 주고, 살아 있으면 복귀를 요청하는 가시. |
| `BossEndingTrigger` | 보스방 맵 Scene | 보스 사망 연출이 끝나 사라지면 지연 시간 뒤 `EndRun`을 호출한다. |
| `BossDeathFeedback` | F6·V7의 `BossArena` | `DeathState` 진입에 감속과 흔들림을 시작하고 사망 모션이 무너지는 시점에 파편을 생성한다. |
| `CinderRemains` | F6의 `BossArena/CinderRemains` | `DeathFinished`에서 마지막 그림과 위치·방향을 넘겨받는다. 보스가 사라진 뒤 2초 동안 표시하고 DOTween의 `DOFade`로 0.5초 동안 서서히 지운다. |
| `BossRemains` | V7의 `Ritual/Remains`, C5의 `BossArena` | `DeathFinished`에서 유품을 보스가 쓰러진 자리와 방향에 맞춰 남긴다. V7은 처치한 뒤 다시 들어오면 Scene에 놓아 둔 제단 앞에 보여 준다. 처치를 기록하지 않는 C5는 조건을 비워 둔다. |
| `BossExitGuide` | V7의 `ExitGuide` | `DeathFinished`에서 `CameraFocusShot`으로 나가는 길을 비추고, 도착하면 등불을 차례로 켠다. 처치한 뒤 다시 들어오면 연출 없이 켜 둔다. |
| `ThroneHallCollapse` | C5의 `BossArena` | 왕의 `DeathFinished`에서 화면을 흰빛으로 덮고 배경을 `Phase1_ThroneHall`에서 `Phase2_Storm`으로, 배경음을 거인전 곡으로 바꾼다. 빛이 걷히면 꺼 둔 거인을 켠다. |
| `BossArenaLock` | 보스방의 `BossArena` | 전투 구역이 잠겨 있는지 정한다. 보스를 싸우는 순서대로 담아 첫 교전에 잠근다. 마지막 보스가 쓰러지거나 Player가 죽으면 풀고, 다음 보스가 있는 처치에는 유지한다. |
| `BossArenaBarriers` | 보스방의 `BossArena` | 구역이 잠기면 장벽의 안쪽 면을 구역 양 끝에 맞추고 표시와 충돌을 함께 켠다. 풀리면 둘 다 끈다. |
| `BossArenaCamera` | 보스방의 `BossArena` | 구역이 잠기면 경계를 장벽 외곽으로 좁혀 Player를 수평 추적한다. 추적 대상과 확대율은 유지한다. 풀리면 `MapRoot.CameraBounds`로 복구한다. |
| `BossArenaBgm` | C5의 `BossArena` | 구역이 잠기면 배경음을 전투 곡으로 바꾼다. 풀릴 때는 바꾸지 않는다. Player가 죽으면 맵을 다시 불러와 입장 곡이 나온다. |

체크포인트·지름길 문·보스 처치 기록은 [월드 상태·저장 구조](06_Progression.md#1회성-기록과-체크포인트)에 있다.

`BossArenaLock`은 [보스의 교전 상태](01_Agent_FSM.md#지상-보스-행동)를, 장벽, 카메라, 전투 배경음은 `BossArenaLock`을 구독한다. `BossArena.Bounds`는 진입과 이동에 쓰는 월드 영역(F6은 X 14~38, Y 2~8)이다. `CameraFollow2D.SetBounds()`에는 좌우 장벽 폭까지 더한 X 13.5~38.5와 고정 중심 Y 5.5를 전달한다.

V7은 구역(X 6.6~39.4)이 화면보다 넓어 입구에서 보스가 보이지 않는다. `BossArena.EngageInset`을 9.4로 두어 Player가 X 30 안쪽까지 들어왔을 때 교전을 시작한다. 장벽과 카메라는 그대로 구역 양 끝을 쓴다. F6과 C5는 0이다.

[BossArenaLock](../../Assets/Scripts/Map/FixedMap/BossArenaLock.cs) · [BossArenaBarriers](../../Assets/Scripts/Map/FixedMap/BossArenaBarriers.cs) · [BossArenaCamera](../../Assets/Scripts/Map/FixedMap/BossArenaCamera.cs) · [BossArenaBgm](../../Assets/Scripts/Map/FixedMap/BossArenaBgm.cs)

## Run 시작

```mermaid
flowchart LR
    A["Play Single 로드"] --> B["Play 씬 기록"] --> C["시작 위치 결정<br>체크포인트 또는 시작 맵"] --> D["MapEntryService.Enter<br>맵 로드 · 입장 위치<br>카메라 경계 · 방문 기록"] --> E["RunPlayerSpawner.Spawn<br>생성 · 한 프레임 뒤 등록"] --> F[Playing]
```

- 시작 위치는 `ResolveStartPoint`가 정한다. 월드 상태에 체크포인트가 있으면(이어하기) 그 맵·입장 id, 없으면 `_startMapScene`·`_startEntryId`. 리스폰도 같은 규칙을 쓴다.
- 로더는 이전 맵을 Unload한 뒤 새 맵을 Additive로 로드하고, 로드 중 등록된 `MapRoot`의 Scene을 Active Scene으로 지정한다.
- Player 등록은 생성 프레임에 첫 State로 들어간 뒤 한다.

## 맵 이동

```mermaid
flowchart LR
    A["MapDoor.Interact<br>MapEdgeExit 접촉"] --> B["TravelTo<br>IsTraveling 켬"] --> C["Cover<br>정지 후 페이드"] --> D["Enter<br>맵 교체"] --> E["Player · 카메라<br>입장 위치로"] --> F["Reveal<br>재개 · 페이드 해제"]
```

- `Playing`이 아니거나 이미 이동 중이면 무시한다.
- Player는 새로 만들지 않고 `MoveCurrentPlayer`가 `Rigidbody2D` 위치와 Transform을 옮기고 속도를 0으로 만든다. 시작·이동·리스폰 모두 바닥에 닿은 위치에 세우므로 화면이 밝아질 때 떨어지지 않는다. 카메라는 `ResetCameraPosition`으로 즉시 맞춘다. 이동 중에도 방향키 입력은 유지돼, 누르고 있으면 도착한 뒤 이어서 걷는다.
- 가장자리 영역은 카메라 경계 바깥에 있어 Player가 화면을 벗어난 뒤 페이드가 시작된다. 조건이 있는 길은 가장자리에 잠금을 두지 않고 앞을 막는 장벽으로 만든다.

## 가시 복귀

```mermaid
flowchart LR
    A["ReturnHazard 접촉<br>피해"] --> B{"체력 0"}
    B -- 아니오 --> C["입력 차단<br>Cover: 정지 후 페이드"] --> D["Player를 시작 상태로<br>복귀 지점으로 이동"] --> E["RevealAndWait<br>재개 · 페이드 해제"] --> G["0.2초 뒤<br>입력 허용"]
    B -- 예 --> F["사망 · 리스폰"]
```

- 맵을 다시 로드하지 않으므로 적과 발판의 상태가 유지된다. 복귀 지점은 저장하지 않는다.
- 무적 중에 닿으면 피해 없이 복귀한다. 이때는 피격으로 Dash가 끊기지 않으므로, 복귀할 때 `PlayerController.ReturnToInitialState`로 진행 중인 동작을 끝낸다.
- 입력은 닿는 순간부터 화면이 다 밝아지고 `AdventureRunManager._hazardInputLockTime`(0.2초)이 지날 때까지 막는다. 누르고 있던 이동키로 화면이 보이기 전에 다시 가시로 걸어가지 않게 하기 위해서다. 맵 이동은 달리던 움직임을 잇도록 입력을 막지 않는다.
- 맵 이동·리스폰 중(`IsTraveling`)에는 복귀 요청을 무시한다.
- 톱날 등 다른 함정은 `TrapContactDamage`로 피해만 준다.

## 리스폰과 Run 종료

```mermaid
flowchart LR
    A["사망 완료<br>FailRun"] --> C["Cover<br>페이드 후 정지"] --> D["이전 Player 제거<br>한 프레임 대기"] --> E["Enter<br>체크포인트 맵 재로드"] --> F["Spawn<br>새 Player"] --> G[Reveal]
```

- 같은 맵이어도 다시 로드하므로 몬스터·문·맵 아이템은 초기 상태가 된다. 월드 상태(해금·기록·강화 조각)는 상주라 유지된다.
- 이전 Player를 먼저 제거해 입력·HUD 등록 해제가 새 Player 등록과 겹치지 않는다. HUD와 몬스터는 `OnPlayerChanged`로 새 Player에 다시 연결된다.
- **Run 종료:** 보스방 `BossEndingTrigger`가 `EndRun`을 호출하면 엔딩 화면 뒤 Title로 돌아간다. 엔딩과 리스폰·이동은 먼저 시작된 쪽만 진행한다. 일시정지 화면의 Title로는 `ClearRun` 뒤 이동하며 따로 저장하지 않는다. 정리(`ClearRunObjects`)는 Player 제거, 로더 기록 초기화이고, 맵 Scene은 Title Single 로드로 함께 내려간다.

## 카메라 경계와 패럴랙스

- `MapRoot._cameraBounds`(월드 Rect)가 카메라 화면이 벗어나지 않을 영역이다. 지형 Tilemap의 바깥 테두리에 맞춘다. `MapEntryService.Enter`가 맵 로드 직후 지정해 첫 위치부터 적용된다.
- `CameraFollow2D`는 화면 절반 크기만큼 안쪽으로 목표 위치를 제한하고, 경계가 화면보다 좁은 축은 경계 중앙에 고정한다. 추적(`LateUpdate`)과 순간 이동(`SnapTo`)이 같은 제한을 쓴다.
- `MapParallaxLayer`는 `위치 = 기준 + (카메라 − 기준) × factor`를 매 프레임 계산한다. 이동량을 누적하지 않아 카메라가 순간 이동해도 같은 위치에 놓인다. `[DefaultExecutionOrder(100)]`로 카메라 추적 이후에 실행한다.

## 에디터 실행 보조

`FixedMapPlayModeStarter`(Editor)는 맵 Scene을 연 상태의 Play를 "Title 시작 + 열린 맵 Run 시작"으로 바꾼다.

1. Play 진입 때 Active Scene 루트에 `MapRoot`가 있으면 `playModeStartScene`을 Title로 지정한다. 맵 Scene에 저장하지 않은 변경이 있으면 저장 여부를 묻고, 취소하면 Play를 취소한다.
2. 입장 id는 선택한 `MapEntryPoint`, 없으면 `_entryPoints`의 첫 유효 항목이다. 맵 Scene 경로와 함께 `SessionState`에 둔다.
3. `Managers`가 준비되고 Title 상태가 되면 `Save.Disable()` → `SetStartMap(맵, 입장 id)` → `SceneFlow.StartGame()`. 이후는 Title에서 시작한 Run과 같다.
4. 열린 맵이 Build Settings에 없으면 시작 전에 `UnlistedMapSceneLoader`(Editor)를 켠다. Play 중에는 Unity가 열린 Scene을 빌드 목록에 임시로 넣으므로 `EditorBuildSettings`로 판정한다. 로더는 `SceneManagerAPI`를 대신해 열린 맵과 같은 폴더의 Scene을 경로로 로드하고(확인용 맵끼리 이동 가능), 나머지 Scene은 원래 방식으로 로드한다. 런타임 코드는 바뀌지 않으며 빌드에는 포함되지 않는다.
5. Play가 끝나면 시작 Scene 지정·대기 값·`UnlistedMapSceneLoader`를 해제한다. Title의 `_startMapScene` 설정은 바뀌지 않는다.

## 확장

| 추가 대상 | 작업 |
| --- | --- |
| 새 맵 | [고정 맵 Scene 제작 가이드](../Map/Fixed_Map/ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)대로 만들고 Build Settings에 등록한다. 다른 맵의 `MapDoor`나 `MapEdgeExit`에서 Scene 이름과 입장 id로 연결한다. |
| 새 출구 방식 | `MapExit`을 상속해 나가는 조건에서 `TryTravel`을 호출한다. |
| 새 문 통과 조건 | 진행 조건이면 `ConditionDoorLock`에 연결하고, 아니면 `DoorLock`을 상속해 `TryUnlock`을 구현한다. 잠금은 `MapDoor._lock`에 연결한다. |
| 새 맵 전환 절차 | `ScreenTransition`과 `MapEntryService`를 받아 쓰는 절차 클래스를 추가하고 `AdventureRunManager`에서 조립한다. |

작업 의도·전후 비교·검증은 [고정 맵 Additive 구성 결과](../Map/Fixed_Map/Work/Result/Fixed_Map_Additive_Result.md), 단계별 판단과 수치는 [고정 맵 로그](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md), Run 절차 분리는 [진행 시스템 1주 차 결과](../Progression/Work/Result/Progression_System_Week1_Result.md)에 있다.
