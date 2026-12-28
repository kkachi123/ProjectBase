# 맵 작업 진행 현황

전체 상태를 요약한다. 세부 단계의 완료 여부와 검증 범위는 각 영역의 진행 현황을 기준으로 갱신한다. 현재 진행 중인 고정 맵은 [고정 맵 진행 현황](Fixed_Map/Fixed_Map_Progress.md), 랜덤 맵의 목표와 구조는 [맵 재설계 계획](Spelunky_Chunk_Map_Plan.md), 작업 이력은 [맵 제작·리팩토링 로그](Map_Refactoring_Log.md)를 참고한다.

## Fixed Map — 고정 맵 Additive 구성

손으로 배치한 맵 Scene을 Play 씬 위에 Additive로 로드하는 횡스크롤 탐험 구성을 진행한다. 아래 Map Assembly와 Chunk Generation(랜덤 맵)은 프로젝트 범위에서 뺐다. 코드·데이터·문서는 보존만 하며, 체크하지 않은 항목은 진행하지 않는다. 고정 맵 문서는 [Fixed_Map](Fixed_Map/) 폴더에서 진행 현황·Work·Result·Architecture·Guide·Log로 나눠 관리하며, 단계별 상태는 [고정 맵 진행 현황](Fixed_Map/Fixed_Map_Progress.md)을 기준으로 한다.

- [x] **최소 경로:** Title → 시작 맵 → Goal → Title과 재시작·실패 복귀를 확인했다.
- [x] **맵 이동:** 문으로 맵 Scene을 교체해 두 맵을 왕복하는 것을 확인했다.
- [x] **카메라:** 맵별 경계 안으로 카메라를 제한하고 패럴랙스 배경을 연결했다.
- [x] **체크포인트·리스폰:** 사망 시 마지막 체크포인트 맵을 다시 로드해 새 Player로 시작한다.
- [x] **에디터 실행 보조:** 맵 Scene을 연 상태에서 Play하면 그 맵에서 Run을 시작한다. 고정 맵 Additive 계획을 완료했다. [결과](Fixed_Map/Work/Result/Fixed_Map_Additive_Result.md)
- [x] **2차 맵 디자인:** 숲·마을·성 맵 19개의 그림과 확인용 Scene을 만들었다. [결과](../GameDesign/Work/Result/Map_Design_Result.md)
- [x] **게임 맵 전환:** 19개 맵을 등록하고 이었다. 숲을 배치하고 기존 맵 6개를 삭제했다. [고정 맵 진행 현황](Fixed_Map/Fixed_Map_Progress.md)

## Map Assembly — 맵 조합

- [x] **기본 맵 조합 구현:** 주 경로·방 선택, 계획 검증, 씬 생성과 Run 연결을 구현하고 대표 설정을 검증했다. 검증 범위와 조건은 [맵 조합 진행 현황](Map_Assembly/Map_Assembly_Progress.md)을 참고한다.
- [x] **여러 분기와 네 방향 방:** Base 20종의 실제 생성과 1,000개 seed의 계획·재현성을 확인했다. 대표 맵 두 개에서 각각 선택 방 세 곳을 왕복하고 Goal에 도달했다. [검증 결과](Map_Refactoring_Log.md#대표-맵-조합-검증).

## Chunk Generation — Chunk 내부 생성

목표 규칙과 자동 출구 문을 구현하고 실제 Player의 몬스터 목표 완료, 화염·스위치·Goal 연결을 확인했다. 몬스터·아이템 설정을 분리하고 기존 함정·목표와 함께 Variant로 이전했다. 신규 배치는 대표 가로 방에서 아이템 획득을 확인했다. [단계별 진행 현황](Chunk_Generation/Chunk_Generation_Progress.md#콘텐츠-설정-분리-및-claude-code-검토-준비).

- [x] **내부 조합의 기본 기능:** 패턴·확률 셀과 선택 방 콘텐츠의 선택·적용을 구현했다. 내부 지형의 실제 조합 검증은 샘플 방에 한정된다.
- [x] **Base·Nova Variant 전환:** Base를 상속한 Nova Variant를 기본 카탈로그에 등록하고 씬·에디터·테스트 연결을 확인했다. 현재 카탈로그에는 22개가 있다.
- [x] **방 역할별 콘텐츠 배치:** 일반 경로 Variant 11개에 고블린·아이템 슬롯을 설정하고 선택 방 3곳의 아이템을 유지했다. 엘리트 몬스터는 제작 후 연결한다.
- [x] **그래픽과 내부 조합 확인:** 수관 이음새와 대표 인접 방의 반복 배치를 정리하고, 두 가로 Variant의 내부 지형 조합과 대표 연결을 임시 화면으로 확인했다. 실제 게임 조명과 모든 방 연결은 미검증이며 작은 확률 셀의 대비와 같은 방의 연속 배치는 추가 확인이 필요하다.
- [ ] **방 구조와 함정 배치:** 화살 함정·투사체 풀과 Spikes·Fire·Saw·SpikeHead·SpikedBall을 구현해 대표 방에 확률 배치했다. FallingPlatform은 다층 방의 플랫폼 패턴으로 설정했다. 가시·가시 공·낙하 발판이 함께 생성된 다층 방의 아래 경로를 체력 10으로 통과했다. 상층 경로의 무피해 통과는 미확인이다. [세부 단계](Chunk_Generation/Chunk_Generation_Progress.md)를 참고한다.
- [x] **방별 진행 조건:** `Down_ForestStep`과 `Junction_Down`에서 실제 생성된 대상에 적용 가능한 목표 규칙 하나를 선택하고 주 출구에 공통 문을 자동 배치한다. 이전 설정에서 실제 Player의 몬스터·스위치 목표 완료, 남쪽 문 통과와 미완료 분기 왕복을 확인했다. 이전 후 목표 완료는 실제 Player로 확인하지 않았다. 정식 목표 UI는 [UI 작업](../UI/UI_Progress.md)으로 이월한다. [검증 범위](Chunk_Generation/Chunk_Generation_Progress.md#프리팹-및-chunk-리팩토링).
- [ ] **탐사형 방 구조와 콘텐츠 배치:** 대표 상층 우회 방을 제작하고 일반 경로 방 12개의 콘텐츠 배치를 검토했다. 별도 테스트 씬에서 조정한 하강 방과 상층 우회 방의 아이템 획득·복귀를 확인했다. 다음 단계는 실제 생성 맵의 인접 방 연결과 콘텐츠 조합 검증이다. [세부 단계](Chunk_Generation/Chunk_Generation_Progress.md)를 따른다.
- [ ] **난이도별 출현 확률:** 마지막 단계에서 난이도 설정에 따라 몬스터·아이템·함정의 슬롯별 출현 확률을 조절한다.

세부 완료 상태, 남은 확인과 다음 작업은 [Chunk 내부 생성 진행 현황](Chunk_Generation/Chunk_Generation_Progress.md)을 기준으로 한다.
