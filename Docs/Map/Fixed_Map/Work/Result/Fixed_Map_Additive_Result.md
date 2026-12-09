# 고정 맵 Additive 구성 결과

## 작업 의도

랜덤 조합 맵 대신 손으로 배치한 맵 Scene으로 횡스크롤 탐험을 진행하도록 Run 흐름을 바꿨다. Player·카메라·UI는 상주 Play 씬에 두고 맵 Scene만 교체해, 맵 제작은 Scene 단위로 하고 Run 상태는 맵 교체와 분리한다. 랜덤 맵 코드와 데이터는 수정하지 않고 Run에서만 분리했다.

## 작업 전후

변경 전 기준은 `b4e62d799` 이전이다. Title에서 `InGameChunk` 씬을 Single 로드하고, `AdventureRunManager.StartRun`이 `MapManager.GenerateMap()`으로 방을 조합해 Player를 배치했다.

```mermaid
flowchart LR
    Title["Title (Managers)"] -->|Single| InGameChunk["InGameChunk<br/>Player · 카메라 · UI"]
    InGameChunk --> MapManager["MapManager.GenerateMap<br/>랜덤 방 조합"]
```

변경 후 Title에서 `Play` 씬을 Single 로드하고, 맵 Scene 하나를 Additive로 로드한다. 문 이동과 리스폰은 맵 Scene만 교체한다.

```mermaid
flowchart LR
    Title["Title (Managers)"] -->|Single| Play["Play<br/>Player · 카메라 · UI · Global Light"]
    Play -->|Additive 1개| Map["맵 Scene<br/>MapRoot · 지형 · 입장 위치 · 문 · 체크포인트 · Goal"]
    Map -->|MapDoor · 리스폰| Map
```

## 개선 효과

| 변경 | 효과 |
| --- | --- |
| Play 씬 상주, 맵 Scene Additive 교체 | 맵을 오가도 Player·카메라·UI·조명이 같은 인스턴스로 유지된다. 맵에서 생성된 오브젝트는 맵과 함께 정리된다. |
| `MapRoot` 자기 등록과 `EnterMap` 공용화 | 시작·문 이동·리스폰이 같은 경로로 맵 로드, 입장 위치, 카메라 경계를 처리한다. Scene 간 참조는 `Find` 없이 상주 로더 등록으로 전달한다. |
| 맵별 카메라 경계와 `MapParallaxLayer` | 맵 밖 빈 공간이 보이지 않고, 카메라 순간 이동 후에도 배경이 계산 위치에 놓인다. |
| 체크포인트 맵 재로드 리스폰 | 맵 상태 저장 없이 맵을 초기화하고 새 Player로 시작한다. FSM 코드는 수정하지 않았다. |
| 맵 Scene에서 바로 Play | 맵 작업 중 Title을 거쳐 열린 맵으로 진입해, 정상 Run과 같은 초기화로 확인할 수 있다. |

## 검증 결과

2026-12-09까지 Unity CLI `eval`로 확인했다. 단계별 수치는 [고정 맵 로그](../../Refactoring_Log/Fixed_Map_Refactoring_Log.md)에 있다.

| 범위 | 관찰한 결과 |
| --- | --- |
| **최소 경로** | Title → `Map_Start` 입장 → Goal → 클리어 메시지 → Title, 재시작, 없는 맵 이름의 실패 복귀를 확인했다. |
| **맵 이동** | `Map_Start`↔`Map_Second` 10회 이상 왕복에서 로드된 맵은 항상 하나였고 Player·카메라·UI·조명이 유지됐다. 잠긴 문, 없는 Scene(현재 맵 유지), 없는 입장 id(Run 종료), 낙하 속도 초기화를 확인했다. |
| **카메라** | 16:9에서 경계 x −12~33 맵의 카메라가 x −3.11~24.11, y 2~4로 제한됐다. 문 이동 직후 카메라와 배경 레이어가 계산 위치에 있었다. |
| **체크포인트·리스폰** | 다른 맵에서 사망해도 체크포인트 맵이 다시 로드되고 새 Player에 입력·HUD·카메라가 연결됐다. 리스폰을 끄면 기존 게임 오버 흐름을 탔다. |
| **에디터 실행 보조** | `Map_Second`를 연 상태에서 Play하면 Title을 거쳐 선택한 체크포인트 또는 첫 입장 위치로 진입했다. 종료 후 시작 Scene 지정이 해제되고 Title 직접 Play는 기존과 같았다. |

실제 키 입력으로 이동하며 화면 떨림을 보는 확인, 몬스터·함정 피격에 의한 사망, 저장하지 않은 맵 Scene에서 Play할 때의 저장 확인 창은 확인하지 않았다. 랜덤 맵은 프로젝트 범위 밖이라 EditMode 테스트를 삭제했다.

[현재 구조](../../Architecture/Fixed_Map_Scene_Loading_Architecture.md) · [맵 Scene 제작 가이드](../../ProjectSkill/Fixed_Map_Scene_Creation_Guide.md) · [고정 맵 진행 현황](../../Fixed_Map_Progress.md)
