# 고정 맵 개발 진행 현황

손으로 배치한 맵 Scene을 Play 씬 위에 Additive로 로드하는 횡스크롤 탐험 구성의 개발·검증 상태와 다음 작업을 정리한다. 완료한 계획의 결과는 [고정 맵 Additive 구성 결과](Work/Result/Fixed_Map_Additive_Result.md), 상세 변경·검증 이력은 [고정 맵 로그](Refactoring_Log/Fixed_Map_Refactoring_Log.md)를 기준으로 한다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Play 씬과 최소 경로 | 완료 | Title → Play + `Map_Start` Additive → Goal → Title, 재시작과 실패 복귀를 확인했다. [씬 로드 구조](Architecture/Fixed_Map_Scene_Loading_Architecture.md) |
| 맵 이동 | 완료 | 문 상호작용으로 `Map_Start`↔`Map_Second`를 왕복한다. Player·카메라·UI·Global Light가 같은 인스턴스로 유지된다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#3-맵-이동) |
| 맵 가장자리 이동 | 완료 | `MapEdgeExit`에 닿으면 이웃 맵으로 이동한다. 확인용 맵 F1↔F2(좌우)와 C1↔C2(상하)를 연결했다. 나머지 맵은 2차 마일스톤 5단계에서 게임 맵을 만들 때 연결한다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#8-맵-가장자리-이동) |
| 가시 피해 복귀 | 완료 | 가시에 닿으면 피해 1을 받고 마지막 복귀 지점으로 돌아간다. `Map_02`·`Map_05`와 가시가 있는 확인용 맵 6개에 배치했다. [결과](Work/Result/Hazard_Return_Result.md) |
| 카메라 | 완료 | 맵별 `MapRoot._cameraBounds` 안으로 카메라를 제한하고, 맵 진입 시 경계 안 위치로 즉시 맞춘다. 배경은 `MapParallaxLayer`로 원경·중경을 다르게 움직인다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#4-카메라-경계와-패럴랙스) |
| 체크포인트·리스폰 | 완료 | `MapCheckpoint`에 닿으면 기록하고, 사망 시 체크포인트 맵을 다시 로드해 새 Player로 시작한다. 맵 안 상태는 초기화되고 월드 상태(능력·기록·장비)는 유지된다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#5-체크포인트와-리스폰) |
| 에디터 실행 보조 | 완료 | 맵 Scene을 연 상태에서 Play하면 Title을 거쳐 그 맵으로 Run을 시작한다. 선택한 `MapEntryPoint`, 없으면 첫 입장 위치에 선다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#6-에디터-실행-보조) |
| 보스방 교전 | 완료 | 기둥 사이의 장벽 충돌·수평 추적·리스폰 후 복구와 처치 기록 복원 시 보스·장벽 비활성 및 맵 카메라 경계를 확인했다. [교전 검증](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#467-보스방-전투-구역과-카메라-수평-추적) · [복귀 검증](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#474-데몬-슬라임-전투-통합-검증) |
| 그레이박스 지역(2주 차) | 완료 | 맵 6개(`Map_01_Hub`~`Map_06_BossRoom`)를 문으로 연결하고 Dash 간격, 지름길 문, 몬스터·함정, 보스·엔딩, 안내 NPC를 배치했다. 새 게임부터 엔딩까지 직접 플레이로 통과를 확인했다. [결과](Work/Result/Greybox_Region_Week2_Result.md) |
| 에셋 교체(4주 차) | 완료 | 맵 6개의 지형을 표시용 `GroundArt`(WOODS)로, 배경을 숲 레이어 패럴랙스로, 문·체크포인트·획득 지점·NPC를 Sprite·Animator로 바꿨다. 충돌과 상호작용 범위는 그대로다. [결과](../../GameDesign/Work/Result/Replacement_Polish_Week4_Result.md) |
| 2차 맵 디자인 | 완료 | 숲·마을·성 맵 19개의 그림과 디자인 확인용 Scene(`Assets/Scenes/Tests/*_DesignTest`, Build 미등록)을 만들었다. 게임 맵 Scene 제작은 [2차 마일스톤](../../GameDesign/Second_Build_Milestones.md) 5단계에서 한다. [결과](../../GameDesign/Work/Result/Map_Design_Result.md) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분하며, 필요한 검증이 남아 있으면 완료로 표시하지 않는다.

## 단계별 작업

### 1. Play 씬과 최소 경로 — 완료

목표: Title에서 시작한 Run이 고정 맵 Scene 하나를 Additive로 로드하고 Goal 도달 후 Title로 돌아간다.

- [x] `InGameChunk` 구성을 복사한 `Play.unity`를 만들고 Title의 `SceneFlowManager._gameScene`을 `Play`로 바꿨다.
- [x] `MapRoot`·`MapEntryPoint`·`MapSceneLoader`를 추가하고 `AdventureRunManager.StartRun`이 시작 맵 로드 후 입장 위치에 Player를 생성하도록 바꿨다.
- [x] 시작 맵 `Map_Start`(지면, `Start` 입장 위치, Goal)를 만들고 Build Settings에 등록했다.
- [x] `MapManager`를 `Managers`와 Title 씬에서 분리했다. 클래스와 랜덤 맵 코드·데이터는 보존한다.
- [x] Play에서 입장·Goal 도달·클리어 메시지·Title 복귀, 재시작, 없는 맵 이름의 실패 복귀를 확인했다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#1-play-씬과-최소-경로)

완료 기준: Title → 시작 맵 → Goal → Title과 재시작·실패 복귀가 Console 오류 없이 동작한다.

### 2. 맵 이동 — 완료

목표: 문 상호작용으로 페이드 중 맵 Scene을 교체하고 Player가 대상 입장 위치에 선다.

- [x] Global Light는 Play 씬 공통으로 둔다. `StartRun`이 맵 로드 전에 조명을 준비해 Play 씬에 생성된다.
- [x] `MapDoor`와 `AdventureRunManager.TravelTo`, 시작·이동 공용 `EnterMap`을 구현했다. Player 순간 이동은 `PlayerSpawnManager.MoveCurrentPlayer`가 Rigidbody 위치와 속도를 함께 초기화한다.
- [x] 두 번째 맵 `Map_Second`를 만들고 Goal을 옮겼다. 문·Goal은 기본 2D 사각형 프리팹(`MapDoor`, `MapGoal`)으로 만들었다.
- [x] 왕복 10회 이상, 잠긴 문, 없는 Scene 이름, 없는 입장 id, Goal 종료와 재시작을 확인했다.

완료 기준: 왕복 중 로드된 맵 Scene이 항상 하나이고, Player·카메라·UI가 같은 인스턴스로 유지되며 Missing Reference 오류가 없다.

### 3. 카메라 — 완료

목표: 카메라가 맵 경계 밖을 비추지 않고, 맵 교체 시 미끄러지지 않는다.

- [x] `MapRoot._cameraBounds`가 카메라 경계를 제공하고, 맵 진입(`EnterMap`) 때 `CameraManager.SetBounds`로 전달한다. `CameraFollow2D`가 추적·순간 이동 모두 경계 안으로 제한한다.
- [x] 맵 교체 직후 `ResetCameraPosition`이 경계 안 위치로 즉시 맞춘다.
- [x] 맵 배경 레이어 `MapParallaxLayer`를 추가하고 두 맵에 기본 사각형 원경(0.7)·중경(0.4) 레이어를 배치했다.
- [x] 경계 양끝·위쪽에서 카메라가 멈추고, 문 이동 직후 카메라·배경이 계산 위치에 있는 것을 수치와 화면 캡처로 확인했다.

완료 기준: 각 맵의 경계 끝에서 카메라가 멈추고 맵 교체 후 첫 프레임부터 대상 위치를 비춘다.

### 4. 체크포인트·리스폰 — 완료

목표: 사망 시 마지막 체크포인트의 맵·위치로 복귀한다.

- [x] 유지 범위: 리스폰은 체크포인트 맵을 다시 로드하므로 몬스터·문·맵 아이템은 초기 상태로 돌아간다. 인벤토리·장비(`TestPlayerManager`)는 유지된다. Run 시작 위치가 첫 체크포인트다.
- [x] `MapCheckpoint`(기본 사각형 프리팹)와 `AdventureRunManager.SetCheckpoint`·리스폰을 구현했다. 사망 시 기존 `FailRun` 호출에서 리스폰으로 분기하며 FSM 코드는 수정하지 않았다. `_respawnOnDeath`를 끄면 기존 게임 오버 흐름을 사용한다.
- [x] 체크포인트 없이 사망, 다른 맵에서 사망 후 체크포인트 맵 복귀, 리스폰 후 Goal·재시작, 게임 오버 흐름을 확인했다.
- [x] 진행 시스템 1주 차에서 체크포인트 보관을 월드 상태로 옮겨 저장·이어하기에 쓰고, 닿을 때 체력 회복과 `CheckpointIndicator` 표시를 추가했다. 체크포인트가 없으면 Run 시작 맵으로 리스폰한다. 1회성 획득 지점(`AbilityPickup`)은 리스폰 후에도 다시 나타나지 않는다. [진행 시스템 구조](../../Progression/Architecture/Progression_Architecture.md)

완료 기준: 다른 맵에서 사망해도 체크포인트 맵·위치로 복귀하고 정한 유지 범위가 적용된다.

### 5. 에디터 실행 보조 — 완료

목표: 맵 Scene 작업 중 바로 Play해 확인할 수 있다.

- [x] `FixedMapPlayModeStarter`(Editor)가 Active Scene에 `MapRoot`가 있으면 Play 시작 Scene을 Title로 지정하고, Managers 초기화 후 `AdventureRunManager.SetStartMap`과 `StartGame`으로 열린 맵에서 Run을 시작한다.
- [x] 입장 위치는 Hierarchy에서 선택한 `MapEntryPoint`, 없으면 `MapRoot._entryPoints`의 첫 항목이다. `Tools > Fixed Map > Play From Open Map`으로 끌 수 있다.
- [x] Build Settings에 없는 확인용 맵도 `UnlistedMapSceneLoader`(Editor)로 바로 Play한다.
- [x] 선택 체크포인트·첫 입장 위치 진입, 진입 후 문 이동, 기능 끄기, Play 종료 후 시작 Scene 해제, Title 직접 Play를 확인했다.

완료 기준: 열린 맵 Scene에서 Play해도 Managers·Player·UI가 정상 초기화된다.

### 6. 그레이박스 지역 — 완료

목표: 기획서 4절의 맵 6개를 연결해 새 게임부터 엔딩까지 한 번에 통과한다.

- [x] `Map_Start`·`Map_Second`를 `Map_01_Hub`·`Map_02_Forest`로 바꾸고 맵 3~6을 만들었다. 시작 맵은 `Map_01_Hub`, 데이터 버전은 2다. 정렬 레이어 `Landmark`·`MapObject`를 추가했다.
- [x] 맵 3·5에 점프로 닿지 않는 Dash 간격(9칸)을 만들고 Dash 획득 지점을 맵 4로 옮겼다.
- [x] 맵 1·5 사이에 한쪽에서만 여는 지름길 문(`DoorLock`·`ShortcutDoorLock`)을 두었다.
- [x] 맵 2~5에 몬스터 8마리와 함정 4종을 배치했다.
- [x] 맵 6의 Demon Slime 처치 기록·보스방 체크포인트와 엔딩 → Title을 연결했다. Goal은 배치하지 않는다.
- [x] 맵 1에 Dash 해금 전후로 대사가 바뀌는 안내 NPC를 두었다.
- [x] 단계별 CLI Play 검증과 사용자의 처음부터 엔딩까지 플레이로 통과를 확인했다. [결과](Work/Result/Greybox_Region_Week2_Result.md)

완료 기준: 새 게임부터 엔딩·Title 복귀까지 막힘 없이 통과하고, 지름길·보스 처치 상태가 리스폰과 이어하기 후에도 유지된다.

## 보류·의존성

- **랜덤 맵:** 프로젝트 범위에 포함하지 않는다. `MapManager`, `RoomMapFactory`, `MapGenerator`, RoomTemplate 카탈로그, `RoomMapGeneratorWindow`는 코드·데이터만 보존하고 Run에서 분리했다. 랜덤 맵 EditMode 테스트(`Assets/Tests/EditMode/MapGeneration`)와 테스트 전용 `AssemblyInfo.cs`는 삭제했다.
- **Title 복귀 메뉴:** `AdventureRunManager`가 `Playing` 상태면 `StartRun`을 건너뛰므로, Run 종료 경로 밖에서 Title로 돌아가는 기능은 `ClearRun`을 먼저 호출해야 한다. 일시정지 화면의 Title로가 이 순서를 따른다.
- **조명 탐색:** `AdventureRunManager.PrepareLighting`과 `LightingManager`는 Run 시작 시 한 번 `FindFirstObjectByType`·`FindObjectsByType`로 기존 객체를 찾는다. 기존 코드이며 직접 할당 방식으로의 정리는 별도 작업이다.
- **미사용 Goal:** `MapGoal` Prefab(`GoalTrigger`)은 보스 엔딩으로 대체돼 어느 맵에도 배치하지 않는다. 삭제 여부는 별도로 정한다.
- **기존 패럴랙스:** `Assets/Scripts/Map/ParallaxLayer.cs`(`MapSystem`)는 어떤 Scene·프리팹에서도 사용하지 않는다. `Camera.main`과 이동량 누적 방식이라 맵 진입 시 카메라 순간 이동에 배경이 밀리므로 고정 맵에는 쓰지 않는다. 삭제 여부는 별도로 정한다.
- **맵 미술:** 현재 게임 맵 6개는 문(Castle 아치)·랜드마크가 숲 환경과 어울리지 않고 맵 3 표지판은 그레이박스다. 2차 마일스톤 5단계에서 새 [맵 디자인](../../GameDesign/World_Design.md#맵-디자인)으로 바꾼다.

## 관련 문서와 갱신

- **기술 구조** — [고정 맵 Scene 로드 구조](Architecture/Fixed_Map_Scene_Loading_Architecture.md)
- **제작 가이드** — [고정 맵 Scene 제작](ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)
- [고정 맵 Additive 구성 결과](Work/Result/Fixed_Map_Additive_Result.md) · [그레이박스 지역 결과](Work/Result/Greybox_Region_Week2_Result.md) · [고정 맵 로그](Refactoring_Log/Fixed_Map_Refactoring_Log.md)
- [맵 작업 진행 현황](../Map_Progress.md) · [AI 협업 개발 절차](../../AI_Assisted_Development_Workflow.md) · [Plan 작성 기준](../../Skill/Plan_Guide.md)

각 작업을 마치면 이 문서의 상태·체크리스트·다음 작업을 갱신한다. 상세 변경과 관찰 근거는 로그에 남기고, 맵 Scene 구성 규칙이 바뀌면 제작 가이드를 갱신한다. 확인하지 않은 결과는 미검증으로 유지한다.

기술 구조는 `Architecture/`의 해당 문서에서 현재 구현에 맞춰 갱신한다. 도입 의도와 검증 근거에는 기준 커밋이나 로그를 연결한다.

진행 중인 계획과 검증용 목표 구조는 [Work](Work/)에 둔다. 계획의 구현과 검증을 마치면 [Result](Work/Result/)에 작업 의도, 작업 전·후 구조, 개선 효과, 검증 결과를 한 문서로 정리한다. 진행 현황의 링크를 결과 문서로 교체하고, 해당 계획서를 작업 완료 처리의 일부로 삭제한다.
