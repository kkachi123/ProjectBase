# 맵 조합 코드 구조

> 프로젝트 범위에서 뺀 랜덤 맵의 기록이다. 남은 항목은 진행하지 않는다. [안내](../README.md)

이 문서는 Chunk를 맵에 선택·연결하고 씬에 생성하는 코드를 설명한다. 랜덤 맵은 프로젝트 범위에서 빼고 코드만 보존한다. 지금 Run의 구조는 [고정 맵 Scene 로드 구조](../../../Architecture/05_Map_Scene_Loading.md)에 있다. Chunk 내부 패턴과 콘텐츠를 선택하는 코드는 [Chunk 내부 조합 코드 구조](../Chunk_Generation/Work/Chunk_Generation_Code_Guide.md)를 참고한다.

## 입력과 결과

| 데이터 | 의미 |
| --- | --- |
| `RoomTemplate`, `RoomTemplateCatalog` | 제작한 방 프리팹과 생성에 사용할 방 목록이다. |
| `RoomTemplateSnapshot` | 카탈로그가 원본을 검사해 만든 계산용 읽기 전용 데이터다. 씬 오브젝트 참조 없이 출입구·통과 방향·마커와 내부 선택지를 보관한다. |
| `MapPlan`, `MapRoomPlan` | 격자·주 경로·시작과 Goal, 각 칸의 방 ID·연결·내부 선택을 보관한다. |
| `MapBuildResult`, `GeneratedMapInfo` | 생성 루트와 계획 또는 실패 사유를 반환하고, 시작·Goal 좌표를 보관한다. |

방 하나는 20×20 단위다. 격자 y는 아래로 증가하므로 `(1, 2)`의 월드 원점은 `(20, -40)`이다. 좌표와 방향 변환은 `RoomDirection`이 담당한다.

## 클래스 관계

화살표는 호출하거나 사용하는 관계다. `*--`는 데이터 포함 관계이며 상속을 뜻하지 않는다. Chunk 내부 선택은 연결 지점만 표시한다.

**런타임에서 맵을 만드는 쪽**

`MapManager`는 어느 Scene과 Prefab에도 놓여 있지 않고, Run은 고정 맵만 쓴다. 이 그림은 `MapManager`를 Scene에 놓았을 때의 관계다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    MapManager ..> RoomMapFactory : 런타임 생성
    GoalTrigger ..> AdventureRunManager : EndRun
```

**현재 맵 정보**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    RoomMapFactory ..> GeneratedMapInfo : 좌표 연결
    MapManager --> GeneratedMapInfo : 현재 맵
```

**에디터 미리보기**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    RoomMapGeneratorWindow ..> RoomMapFactory : 미리보기
    RoomMapGeneratorWindow ..> MapBuildContext : Undo 처리
```

**생성 조율**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    RoomMapFactory ..> RoomObjectiveSetup : 목표 설정 사전 검사와 연결
    RoomMapFactory ..> MapGenerator : 공통 생성
    MapGenerator ..> RoomTemplateCatalog : 스냅샷 요청
    MapGenerator ..> MapPlanner : 계획 요청
    MapGenerator ..> MapBuilder : 생성 요청
```

**설정과 방 원본**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    MapPlanningSettings ..> MapPlanner : CreatePlan
    MapPlanningSettings --> RoomTemplateCatalog : 카탈로그
    RoomTemplateCatalog --> RoomTemplate : 원본 목록
    RoomTemplateCatalog ..> RoomTemplateSnapshot : 검사 후 생성
```

**계획**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    MapPlanner ..> RoomTemplateSnapshot : 후보 확인
    MapPlanner ..> MapPlanValidator : 입력과 결과 검사
    MapPlanner ..> RoomDirection : 방향과 좌표
    MapPlanner ..> RoomTerrainPlanner : 내부 지형 선택
    MapPlanner ..> RoomContentPlanner : 방 역할별 콘텐츠
    MapPlanner ..> RoomHazardPlanner : 함정 생성 여부
    MapPlanner ..> MapPlan : 계획 생성
    MapPlan *-- MapRoomPlan : 방별 계획
```

**씬 생성**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    MapBuilder ..> MapPlanValidator : 생성 전 검사
    MapBuilder ..> MapPlan : 선택 적용
    MapBuilder ..> RoomTemplateCatalog : 프리팹 조회
    MapBuilder ..> MapBuildContext : 생성과 정리
    MapBuilder ..> MapVisualBuilder : 지형 그래픽
```

## 실행 순서

### 계획

1. `MapGenerator.Generate()`가 설정과 카탈로그를 확인하고 `RoomTemplateCatalog.TryCreateSnapshot()`으로 원본 프리팹을 검사한다.
2. `MapPlanner.Create()`가 입력을 검사한 뒤 seed로 맨 위 행에서 시작하는 주 경로를 만든다. 각 행에서는 한 방향으로 이동하거나 다음 행으로 내려간다.
3. 경로의 각 칸에서 출입구·검증된 통과 방향·시작과 Goal 조건에 맞는 후보를 걸러낸 뒤 Base 그룹과 그 안의 템플릿을 순서대로 선택한다. 경로 밖은 출입구가 없는 `Side` 방으로 채운다. 이때 `RoomTerrainPlanner`가 해당 방의 내부 선택을 기록한다.
4. 조건을 만족하는 분기와 막다른 방을 주 경로의 좌우에 최대 세 개 연결한다. 같은 방의 좌우 분기는 함께 평가하고 분기 방향은 비트로 기록한다. 각 방은 Base 그룹과 템플릿 순으로 선택하며, 후보가 없으면 주 경로만 진행한다. 이후 확정된 중간 경로 방과 선택 방에 대해 `RoomContentPlanner`가 역할별 콘텐츠를, `RoomHazardPlanner`가 함정 생성 여부를 선택한다.
5. `MapPlanValidator`가 경로·이웃 출입구·마커·분기와 기록된 내부 선택을 검사한다. 실패하면 최대 시도 횟수까지 다시 계획하고, 끝내 실패하면 seed와 사유를 반환한다.

같은 설정·카탈로그·코드와 seed에서는 같은 계획을 만든다. Base 그룹과 템플릿을 ID 순서로 정렬하며 그룹 선택과 Variant 선택은 별도 난수를 사용한다. 같은 그룹에 Variant를 추가해도 해당 그룹의 선택 비중은 늘지 않는다. 지형·콘텐츠 선택도 별도 난수를 사용한다. 그룹 선택 도입이나 카탈로그·ID 변경 후에는 이전 seed의 결과가 달라질 수 있다.

### 씬 생성

1. `MapManager.GenerateMap()`이 Inspector 설정에 따라 고정 또는 랜덤 seed로 생성을 시작한다. `Generate On Start`를 켜면 `Start`에서 스스로 호출한다.
2. `RoomMapFactory.TryCreate()`가 Goal 프리팹과 카탈로그에 등록된 방의 목표 설정을 검사한 뒤 `MapGenerator`를 호출한다. 목표 설정 오류는 해당 방이 선택되지 않는 seed에서도 생성 전에 반환된다.
3. `MapBuilder.Build()`가 카탈로그와 계획을 다시 검사한 뒤 비활성 루트 아래에 방과 확정된 패턴·콘텐츠·Goal을 만든다. 지형 그래픽이 설정돼 있으면 `MapVisualBuilder`가 방과 패턴의 지형을 공통 그래픽 Tilemap으로 표시한다.
4. `RoomMapFactory`가 생성된 방의 목표와 주 출구 문을 구성하고 루트에 `GeneratedMapInfo`를 추가해 시작·Goal 좌표를 기록한다. 문은 목표가 선택된 경우에만 필요하다. `MapManager`는 새 맵을 활성화한 뒤 이전 맵을 정리한다.
5. `GoalTrigger`는 접촉 또는 상호작용 시 `AdventureRunManager.EndRun()`을 요청한다. `GeneratedMapInfo`의 시작 좌표를 읽어 Player를 놓는 코드는 없으므로, 랜덤 맵을 다시 쓰려면 Run과의 연결을 새로 만들어야 한다.

생성 도중 실패하면 새 루트를 정리하고 오류를 반환한다. 새 맵 생성에 실패하면 기존 맵을 유지하고, 활성화 중 예외가 나면 기존 맵을 다시 활성화한다.

### 에디터 미리보기

`RoomMapGeneratorWindow`도 `RoomMapFactory`를 호출한다. `MapBuildContext`에 Unity `Undo`용 생성·삭제·기록 함수를 전달하며, 성공 시 창이 소유한 이전 미리보기를 교체한다. 생성이 실패하면 기존 미리보기는 유지한다.

## 클래스와 소스

| 클래스 | 소스 | 역할 |
| --- | --- | --- |
| `RoomTemplateCatalog` | [RoomTemplateCatalog.cs](../../../../Assets/Scripts/Map/RoomTemplates/RoomTemplateCatalog.cs) | 방 원본을 검사하고 ID 중복을 확인해 스냅샷을 만든다. |
| `MapPlanningSettings` | [MapPlanningSettings.cs](../../../../Assets/Scripts/Map/RoomTemplates/MapPlanningSettings.cs) | 카탈로그·격자·최대 시도 횟수와 선택적 그래픽 타일·머티리얼을 보관한다. |
| `RoomTemplateSnapshot` | [RoomTemplateSnapshot.cs](../../../../Assets/Scripts/Map/RoomTemplates/RoomTemplateSnapshot.cs) | 계획기에 필요한 방 정보와 검증된 통과 조건을 제공한다. |
| `MapPlanner`, `StableRandom` | [MapPlanner.cs](../../../../Assets/Scripts/Map/RoomTemplates/MapPlanner.cs) | 주 경로·방·선택 방을 계획한다. `StableRandom`은 내부 난수 생성기다. |
| `RoomDirection` | [RoomDirection.cs](../../../../Assets/Scripts/Map/RoomTemplates/RoomDirection.cs) | 방향의 반대편·인접 칸·방 원점과 유형별 출입구를 계산한다. |
| `MapPlan`, `MapRoomPlan`, `MapPlanningResult` | [MapPlan.cs](../../../../Assets/Scripts/Map/RoomTemplates/MapPlan.cs) | 맵과 방별 계획, 계획 성공 또는 실패 정보를 담는다. |
| `MapPlanValidator` | [MapPlanValidator.cs](../../../../Assets/Scripts/Map/RoomTemplates/MapPlanValidator.cs) | 입력과 완성 계획의 연결·마커·분기·내부 선택을 검사한다. |
| `MapGenerator` | [MapGenerator.cs](../../../../Assets/Scripts/Map/RoomTemplates/MapGenerator.cs) | 스냅샷 생성, 계획과 Builder 호출을 조율한다. |
| `MapBuilder`, `MapBuildResult` | [MapBuilder.cs](../../../../Assets/Scripts/Map/RoomTemplates/MapBuilder.cs) | 검증된 계획으로 씬을 생성하고 결과 또는 오류를 반환한다. |
| `MapVisualBuilder` | [MapVisualBuilder.cs](../../../../Assets/Scripts/Map/RoomTemplates/MapVisualBuilder.cs) | Grid 충돌 셀을 수집해 공통 그래픽 Tilemap에 표시한다. 중복 셀이나 미지원 충돌 타입은 실패한다. |
| `MapBuildContext` | [MapBuildContext.cs](../../../../Assets/Scripts/Map/RoomTemplates/MapBuildContext.cs) | 오브젝트 생성·기록·삭제 방식을 런타임과 에디터에서 제공한다. |
| `RoomMapFactory`, `GeneratedMapInfo` | [RoomMapFactory.cs](../../../../Assets/Scripts/Map/MapRuntime/RoomMapFactory.cs), [GeneratedMapInfo.cs](../../../../Assets/Scripts/Map/MapRuntime/GeneratedMapInfo.cs) | Goal과 방 목표 설정을 검사하고, 방의 목표를 구성하고 시작·Goal 좌표를 기록한다. |
| `MapManager` | [MapManager.cs](../../../../Assets/Scripts/Managers/GameManager/MapManger/MapManager.cs) | 런타임 seed와 현재 맵의 활성화·교체·정리를 담당한다. Scene에 놓여 있지 않다. |
| `RoomMapGeneratorWindow` | [RoomMapGeneratorWindow.cs](../../../../Assets/Editor/MapGenerator/RoomTemplates/RoomMapGeneratorWindow.cs) | 에디터 미리보기와 Undo·Redo를 담당한다. |
| `GoalTrigger` | [GoalTrigger.cs](../../../../Assets/Scripts/Managers/AdventureRunManager/GoalTrigger.cs) | Player가 닿거나 상호작용하면 Run 종료를 요청한다. |

## 코드와 테스트 읽는 순서

1. `MapManager.GenerateMap()` → `RoomMapFactory.TryCreate()`로 런타임 진입점을 확인한다.
2. `MapGenerator.Generate()` → `MapPlanner.Create()`를 읽고 `MapPlan`과 `MapPlanValidator`를 비교한다.
3. `MapBuilder.Build()`에서 방 ID와 계획의 선택을 실제 프리팹·타일로 바꾸는 부분을 읽는다. `RoomMapGeneratorWindow`의 컨텍스트와 비교하면 Undo 처리 차이를 볼 수 있다.
4. 계획·실패 정리·미리보기를 검증하던 `MapPlannerTests.cs`, `MapBuilderTests.cs`, `RoomMapPreviewTests.cs`는 `069de0cc7`에서 삭제했다. 필요하면 그 커밋 이전 기록에서 참고한다.

계산 코드는 [ProjectRE.MapGeneration.asmdef](../../../../Assets/Scripts/Map/RoomTemplates/ProjectRE.MapGeneration.asmdef)에 속한다. Factory와 `MapManager`, `GoalTrigger`는 프로젝트 기본 어셈블리에 있다. 정적 계획 검사는 실제 Player의 충돌·이동을 보증하지 않으므로 Play 검증이 별도로 필요하다.
