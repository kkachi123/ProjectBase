# 고정 맵 개발 진행 현황

손으로 배치한 맵 Scene을 Play 씬 위에 Additive로 로드하는 횡스크롤 탐험 구성의 개발·검증 상태와 다음 작업을 정리한다. 완료한 계획의 결과는 [고정 맵 Additive 구성 결과](Work/Result/Fixed_Map_Additive_Result.md), 상세 변경·검증 이력은 [고정 맵 로그](Refactoring_Log/Fixed_Map_Refactoring_Log.md)를 기준으로 한다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Play 씬과 최소 경로 | 완료 | Title에서 Run을 시작하면 Play 씬 위에 시작 맵을 Additive로 로드하고, Run이 끝나면 Title로 돌아간다. 재시작과 실패 복귀를 확인했다. [씬 로드 구조](Architecture/Fixed_Map_Scene_Loading_Architecture.md) |
| 맵 이동 | 완료 | 문 상호작용으로 맵 사이를 왕복한다. Player·카메라·UI·Global Light가 같은 인스턴스로 유지된다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#3-맵-이동) |
| 맵 가장자리 이동 | 완료 | `MapEdgeExit`에 닿으면 이웃 맵으로 이동한다. 통로를 막는 벽은 화면 밖에 둔다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#8-맵-가장자리-이동) |
| 가시 피해 복귀 | 완료 | 가시에 닿으면 피해 1을 받고 마지막 복귀 지점으로 돌아간다. 화면이 다 밝아지고 0.2초가 지날 때까지 입력을 막는다. 가시가 있는 맵 6개에 배치했다. [결과](Work/Result/Hazard_Return_Result.md) |
| 카메라 | 완료 | 맵별 `MapRoot._cameraBounds` 안으로 카메라를 제한하고, 맵 진입 시 경계 안 위치로 즉시 맞춘다. 배경은 `MapParallaxLayer`로 원경·중경을 다르게 움직인다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#4-카메라-경계와-패럴랙스) |
| 체크포인트·리스폰 | 완료 | `MapCheckpoint`에 닿으면 기록하고, 사망 시 체크포인트 맵을 다시 로드해 새 Player로 시작한다. 맵 안 상태는 초기화되고 월드 상태(능력·기록·강화 조각)는 유지된다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#5-체크포인트와-리스폰) |
| 에디터 실행 보조 | 완료 | 맵 Scene을 연 상태에서 Play하면 Title을 거쳐 그 맵으로 Run을 시작한다. 선택한 `MapEntryPoint`, 없으면 첫 입장 위치에 선다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#6-에디터-실행-보조) |
| F6 등장 구도 | 완료 | 16:9와 16:10에서 첫 공격 전에 Player와 보스가 한 화면에 들어온다. 재도전과 처치 뒤 카메라 범위 복귀도 확인했다. [검증 기록](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#495-f6-등장-구도-수정) |
| F6 처치 연출 | 완료 | 잔해 소멸, V1을 거친 재방문과 임시 저장 파일을 통한 이어하기를 확인했다. [검증 기록](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#494-f6-교전부터-이어하기까지-통합-검증) |
| 보스방 교전 | 완료 | 기둥 사이의 장벽 충돌·수평 추적·리스폰 후 복구와 처치 기록 복원 시 보스·장벽 비활성 및 맵 카메라 경계를 확인했다. [교전 검증](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#467-보스방-전투-구역과-카메라-수평-추적) · [복귀 검증](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#474-데몬-슬라임-전투-통합-검증) |
| 그레이박스 지역(2주 차) | 완료 | 맵 6개(`Map_01_Hub`~`Map_06_BossRoom`)를 문으로 연결하고 Dash 간격, 지름길 문, 몬스터·함정, 보스·엔딩, 안내 NPC를 배치했다. 새 게임부터 엔딩까지 직접 플레이로 통과를 확인했다. 숲 맵으로 대체하며 삭제했다. [결과](Work/Result/Greybox_Region_Week2_Result.md) |
| 에셋 교체(4주 차) | 완료 | 맵 6개의 지형을 표시용 `GroundArt`(WOODS)로, 배경을 숲 레이어 패럴랙스로, 문·체크포인트·획득 지점·NPC를 Sprite·Animator로 바꿨다. 충돌과 상호작용 범위는 그대로다. [결과](../../GameDesign/Work/Result/Replacement_Polish_Week4_Result.md) |
| 2차 맵 디자인 | 완료 | 숲·마을·성 맵 19개의 그림과 Scene을 만들었다. 지형·충돌·입장 위치·카메라 범위·배경이 들어 있다. [결과](../../GameDesign/Work/Result/Map_Design_Result.md) |
| 게임 맵 전환과 연결 | 완료 | 19개를 `Assets/Scenes/Build/Maps`에 등록하고 가장자리와 문을 이었다. 기존 맵 6개는 숲 배치를 마친 뒤 삭제했다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#10-게임-맵-전환과-연결) |
| 숲 배치 | 구현 완료/검증 필요 | 숲 맵 7개에 체크포인트, 안내 NPC, 몬스터, 함정, 무기·체력 조각, 배경음, 잿불 악마 전투를 놓았다. 새 게임은 F1에서 시작하고 F6까지 실제 출구로 이어진다. 직접 조작해 통과하는 확인이 남았다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#11-숲-배치) · [Mushroom 배치](Refactoring_Log/Fixed_Map_Refactoring_Log.md#30-숲-mushroom-배치) |
| 마을 배치 | 구현 완료/검증 필요 | V3·V4·V7에 Skeleton, V5에 유령, V6에 유령과 Skeleton을 놓아 일반 적 배치를 마쳤다. V1·V7의 체크포인트가 작동한다. V1에 주민 2명을, V1과 V2에 사제를 놓았다. V7에 무기 조각, V3·V4·V6에 체력 조각을 놓았다. 직접 조작한 확인이 남았다. [조각](Refactoring_Log/Fixed_Map_Refactoring_Log.md#41-지키는-적과-조각-배치) · [사제](Refactoring_Log/Fixed_Map_Refactoring_Log.md#38-사제-배치와-대화-종료-입력) · [주민](Refactoring_Log/Fixed_Map_Refactoring_Log.md#37-마을-주민-배치) · [체크포인트](Refactoring_Log/Fixed_Map_Refactoring_Log.md#36-마을성-체크포인트) · [신규 적 배치](Refactoring_Log/Fixed_Map_Refactoring_Log.md#31-마을-적-배치) · [기존 적 배치](Refactoring_Log/Fixed_Map_Refactoring_Log.md#34-마을성-기존-적-배치) |
| 성 배치 | 구현 완료/검증 필요 | C2에 흑기사와 파란 마법사, C3에 흑기사 2마리와 파란 마법사, C4에 파란 마법사 2마리, C1과 C3에 FlyingEye를 놓아 일반 적 배치를 마쳤다. C2 화살, C3 톱날·화염·무너지는 바닥, C4 스파이크 헤드와 C1·C4의 체크포인트가 작동한다. C2에 무기 조각, C2와 C3에 체력 조각을 놓았다. 직접 조작한 난이도 확인이 남았다. [조각](Refactoring_Log/Fixed_Map_Refactoring_Log.md#41-지키는-적과-조각-배치) · [체크포인트](Refactoring_Log/Fixed_Map_Refactoring_Log.md#36-마을성-체크포인트) · [함정](Refactoring_Log/Fixed_Map_Refactoring_Log.md#35-성-함정-작동) · [기존 적 배치](Refactoring_Log/Fixed_Map_Refactoring_Log.md#34-마을성-기존-적-배치) · [신규 적 배치](Refactoring_Log/Fixed_Map_Refactoring_Log.md#32-성-신규-적-배치) |
| 맵별 배치 점검 | 구현 완료/검증 필요 | 맵 19개의 배치를 월드 설계서와 비교했다. 체크포인트 8곳, 체력 조각 8개, 무기 조각 3개, 출구 46개가 맞고, 빠져 있던 C3의 무너지는 바닥을 넣었다. 걸어서 건널 수 있던 F2와 FT의 통나무도 뛰어야 건너게 옮겼다. 직접 조작한 확인이 남았다. [점검 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#42-맵별-배치-점검과-c3-무너지는-바닥) |
| 도착 후 감지 유예 | 구현 완료/검증 필요 | 맵 이동·가시 복귀·부활 뒤 1.5초 동안, 또는 Player가 공격할 때까지 일반 적이 감지하지 않는다. 직접 조작한 느낌과 시간 조정이 남았다. [구현 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#33-도착-후-감지-유예) |
| 보스 처치 뒤 진행 연결 | 완료 | 숲 보스를 이기면 엔딩 없이 동굴 등불이 켜지고 배경음이 바뀌며 마을로 이어진다. 성 꼭대기(C5)에는 체크포인트와 타락한 왕, 엔딩을 두었다. 엔딩은 왕 다음에 나오는 거인을 처치한 뒤에 나온다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#14-보스-처치-뒤-진행-연결) |
| 벽 점프 맵 적용 | 구현 완료/검증 필요 | V5에 획득 지점을 놓고 임시 발판과 시험용 Dash 상자를 지웠다. 벽 점프 통로를 끝까지 오르는 것을 확인했다. 실제 키로 오르는 난이도 확인이 남았다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#15-벽-점프-맵-적용) |
| 레버와 연동 오브젝트 | 구현 완료/검증 필요 | F4 목책 문, C3 도개교, C3 → C1 성문을 레버로 열고, F4 → F1과 V1 → F1 지름길은 여는 쪽 문에서 처음 연다. 실제 세이브 파일로 이어하기와 빌드 확인이 남았다. 레버 소리는 문 소리(`SFX_Door`)를 임시로 쓴다. 검증 기록: [F4](Refactoring_Log/Fixed_Map_Refactoring_Log.md#18-f4-레버와-목책-문), [C3](Refactoring_Log/Fixed_Map_Refactoring_Log.md#19-c3-도개교), [지름길](Refactoring_Log/Fixed_Map_Refactoring_Log.md#20-지름길-3곳), [지름길 표시](Refactoring_Log/Fixed_Map_Refactoring_Log.md#39-놓치기-쉬운-지름길-표시) · [결과](../../GameDesign/Work/Result/Jump_And_Lever_Result.md) |
| 부서지는 벽 | 구현 완료/검증 필요 | F2와 V4의 금 간 벽을 공격 3번으로 부수면 숨은 방이 열리고 다시 막히지 않는다. V4 숨은 방에 체력 조각을 놓았다. 가상 키 입력으로 확인했고 실제 세이브 파일로 이어하기 확인이 남았다. 파편은 실제 벽에서 잘라낸 그림이고 소리도 골라 둔 것이다. [검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#21-부서지는-벽) |
| 진행 조건 장벽 | 진행 중 | C3 → C1 성문과 V2 뒷문을 연결했다. 벽 점프를 얻고 대사제를 처치하면 V2 뒷문이 열리고, 예배당 촛불이 켜지며, 제단에 금빛 검이, 그 옆에 사제가 나타난다. 직접 조작한 확인이 남았다. 검증 기록: [뒷문](Refactoring_Log/Fixed_Map_Refactoring_Log.md#22-v2-뒷문), [금빛 검](Refactoring_Log/Fixed_Map_Refactoring_Log.md#24-v2-금빛-검), [대사제 조건](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#4108-대사제-처치-뒤-연결) |
| 룬석과 떨어지는 발판의 움직임 | 완료 | 룬석은 현재 체크포인트일 때만 켜진다([검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#27-체크포인트-룬석)). 통나무·널빤지·성 바닥은 세 번 떨린 뒤 점점 빨라지며 떨어진다([검증 기록](Refactoring_Log/Fixed_Map_Refactoring_Log.md#28-떨어지는-발판)). |

순서는 [2차 마일스톤 2단계](../../GameDesign/Second_Build_Milestones.md#2단계--게임-맵-전환레벨-기믹)를 따른다. 기믹의 역할과 확장 지점은 [월드 설계서 기능 목록](../../GameDesign/World_Design.md#2차에서-추가한-기능)을 따른다.

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분하며, 필요한 검증이 남아 있으면 완료로 표시하지 않는다.

## 보류·의존성

- **랜덤 맵:** 프로젝트 범위에 포함하지 않는다. `MapManager`, `RoomMapFactory`, `MapGenerator`, RoomTemplate 카탈로그, `RoomMapGeneratorWindow`는 코드·데이터만 보존하고 Run에서 분리했다. 랜덤 맵 EditMode 테스트(`Assets/Tests/EditMode/MapGeneration`)와 테스트 전용 `AssemblyInfo.cs`는 삭제했다.
- **Title 복귀 메뉴:** `AdventureRunManager`가 `Playing` 상태면 `StartRun`을 건너뛰므로, Run 종료 경로 밖에서 Title로 돌아가는 기능은 `ClearRun`을 먼저 호출해야 한다. 일시정지 화면의 Title로가 이 순서를 따른다.
- **미사용 Goal:** `MapGoal` Prefab(`GoalTrigger`)은 보스 엔딩으로 대체돼 어느 맵에도 배치하지 않는다. 삭제 여부는 별도로 정한다.
- **지운 에셋:** 쓰는 곳이 없어진 `Assets/Art/Map/FixedMap/Objects/Sprites/`의 `Castle_*` 그림 7장을 지우고, `MapDoor`의 아치 문 그림을 비웠다. `Skeleton` Prefab은 마을·성 배치에서 쓴다.
- **보물상자:** 무기 조각 그림으로 바꾼 뒤 상자 그림과 Prefab을 지웠다. 원본 팩 `Cave Platformer Tileset`도 쓰는 곳이 없어 지웠다.

## 관련 문서와 갱신

- **기술 구조** — [고정 맵 Scene 로드 구조](Architecture/Fixed_Map_Scene_Loading_Architecture.md)
- **제작 가이드** — [고정 맵 Scene 제작](ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)
- [고정 맵 Additive 구성 결과](Work/Result/Fixed_Map_Additive_Result.md) · [그레이박스 지역 결과](Work/Result/Greybox_Region_Week2_Result.md) · [고정 맵 로그](Refactoring_Log/Fixed_Map_Refactoring_Log.md)
- [맵 작업 진행 현황](../Map_Progress.md) · [AI 협업 개발 절차](../../AI_Assisted_Development_Workflow.md) · [Plan 작성 기준](../../Skill/Plan_Guide.md)

각 작업을 마치면 이 문서의 상태와 다음 작업을 갱신한다. 상세 변경과 관찰 근거는 로그에 남기고, 맵 Scene 구성 규칙이 바뀌면 제작 가이드를 갱신한다. 확인하지 않은 결과는 미검증으로 유지한다.

기술 구조는 `Architecture/`의 해당 문서에서 현재 구현에 맞춰 갱신한다. 도입 의도와 검증 근거에는 기준 커밋이나 로그를 연결한다.

진행 중인 계획과 검증용 목표 구조는 [Work](Work/)에 둔다. 계획의 구현과 검증을 마치면 [Result](Work/Result/)에 작업 의도, 작업 전·후 구조, 개선 효과, 검증 결과를 한 문서로 정리한다. 진행 현황의 링크를 결과 문서로 교체하고, 해당 계획서를 작업 완료 처리의 일부로 삭제한다.
