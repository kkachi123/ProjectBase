# 랜덤 맵 기록

**프로젝트 범위에서 뺀 기능이다.** 기본 생성까지 동작을 확인했지만, 탐험 진행을 먼저 완성하려고 2026-12-08에 미리 만들어 둔 [고정 맵](../../Map/Fixed_Map/Fixed_Map_Progress.md)으로 바꿨다. 코드와 데이터는 보존하고, 여기 있는 문서의 남은 항목은 진행하지 않는다.

## 만든 것

Chunk(방 템플릿)를 시작점부터 출구까지 이어 맵을 만들고, 방마다 지형과 몬스터·함정·아이템을 바꿔 넣는다.

| 대상 | 확인한 것 |
| --- | --- |
| 맵 조합 | 방 템플릿 20종의 실제 생성과 1,000개 seed의 계획·재현성을 확인했다. 대표 맵 두 개에서 선택 방을 왕복하고 Goal에 도달했다. |
| 방 내부 조합 | 패턴과 확률 셀로 지형을 바꾸고, 선택 방의 콘텐츠를 적용했다. 실제 조합 검증은 샘플 방에 한정된다. |
| 방 그래픽 | 이동 지형만 있는 Base를 상속해 그래픽을 입힌 Variant를 만들었다. |
| 방별 진행 조건 | 몬스터 처치 같은 목표를 하나 골라 주 출구의 문을 연다. |

## 하지 않은 것

- 나머지 방의 탐사형 구조와 콘텐츠 조합 검증
- 상층 경로의 무피해 통과 확인
- 난이도별 출현 확률
- 방별 목표 UI

## 문서

- **전체:** [재설계 계획](Spelunky_Chunk_Map_Plan.md) · [코드 안내](Map_Code_Architecture_Guide.md) · [작업 로그](Map_Refactoring_Log.md)
- **맵 조합:** [진행 현황](Map_Assembly/Map_Assembly_Progress.md) · [코드 구조](Map_Assembly/Map_Assembly_Code_Guide.md) · [맵 연결 계획](Map_Assembly/Map_Planning_Guide.md) · [분기 확장 계획](Map_Assembly/Map_Branch_Expansion_Plan.md)
- **방 내부:** [문서 안내](Chunk_Generation/README.md) · [진행 현황](Chunk_Generation/Chunk_Generation_Progress.md) · [설정 방법](Chunk_Generation/Room_Content_User_Guide.md)
