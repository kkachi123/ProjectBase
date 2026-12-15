# 1차 완성본 제작 마일스톤

[게임 기획서](Game_Design_Document.md) 7절 일정의 단계별 작업과 상태를 관리한다. 기능별 세부 진행과 검증 기록은 분야별 진행 현황 문서에 적고, 이 문서에는 단계 목표 달성 여부만 남긴다.

상태는 **미시작·진행 중·완료·보류·이월**을 사용한다. 이월은 다듬기 기간으로 넘긴 작업이다.

> 1차 완성본은 단계당 1주씩 4주(2026-12-10 ~ 2027-01-09)로 계획했고, 실제로는 2026-12-09 ~ 12-15의 7일에 네 단계를 모두 마쳤다. 단계 제목의 날짜는 실제 작업 날짜다. 계획 기간은 [기획서 7절](Game_Design_Document.md#7-일정)에 있다.

## 1단계 — 진행 시스템 (12-09 ~ 12-10)

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| `AdventureRunManager` 역할 분리(맵 진입·Player 생성·이동·리스폰·전환 연출) | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |
| 월드 상태 상주 객체(능력·문·획득 지점·장비·보스·체크포인트) | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |
| JSON 저장·불러오기, 데이터 버전 확인 | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |
| Title 새 게임·이어하기, 덮어쓰기 확인 | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |
| `Health` 회복 기능, 체크포인트 회복·저장 | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |
| Dash 해금(`DashTransition` 조건, 획득 지점) | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |
| 리스폰 시 월드 상태 유지 확인 | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |

## 2단계 — 그레이박스 지역 완성 (12-10)

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 맵 6개 그레이박스와 문 연결(거점·숲길·갈림길·동굴 사당·Dash 구간·보스방) | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 일방향 지름길 문, 획득 지점 상태 반영 | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 몬스터·함정 배치 | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 보스방 연결, 보스 처치 기록, 보스전 사망 복귀 | 완료 | [FSM](../FSM/FSM_Progress.md) |
| 안내 NPC(월드 상태별 대사) | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 엔딩 → Title | 완료 | [UI](../UI/UI_Progress.md) |
| 처음부터 끝까지 통과 확인 | 완료 | — |

## 3단계 — 기능 완성 (12-10)

결과: [기능 완성 3주 차 결과](Work/Result/Feature_Completion_Week3_Result.md)

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 장비 데이터 에셋, 획득·자동 적용(공격력·최대 체력) | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |
| UI 재제작: Title·HUD·일시정지·장비·대화·엔딩, 키보드 조작 | 완료 | [UI](../UI/UI_Progress.md) |
| 타격감: 히트 스톱·화면 흔들림·피격 깜빡임 | 완료 | [FSM](../FSM/FSM_Progress.md) |
| 사운드 재생 구조(Cue 기반 효과음·배경음, 음량) | 완료 | [사운드](../Sound/Sound_Progress.md) |
| 기존 아이템·장비 테스트 기능 정리 | 완료 | — |

제작자 통과 시간은 약 5분으로 목표(15~20분)보다 짧다. 4단계에서는 진행 차단 없이 통과하는 것만 확인했고, 분량 대응과 세밀한 난이도 조정은 다듬기 기간에 한다([기획서](Game_Design_Document.md#다듬기-기간으로-넘기는-항목)).

## 4단계 — 교체와 마감 (12-10 ~ 12-15)

결과: [교체와 마감 4주 차 결과](Work/Result/Replacement_Polish_Week4_Result.md)

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 픽셀 크기(PPU) 결정, 첫 맵 지형·배경 교체 | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 나머지 맵·오브젝트 교체 | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 사운드 클립 교체 | 완료 | [사운드](../Sound/Sound_Progress.md) |
| 밸런스 조정·플레이테스트·버그 수정 | 완료 | 빌드로 엔딩까지 진행 차단 없이 통과. 세밀한 난이도 조정·분량 대응은 다듬기 기간 |
| PC 빌드, 플레이 영상 | 완료 | — |

## 문서 규칙

- 기획 변경은 [게임 기획서](Game_Design_Document.md)를 먼저 고친다. 기획서가 유일한 기준이다.
- 조사·분석 자료는 `Research/`에 두고 작성 시점을 표시한다. 자료는 근거로만 참고한다.
- 시스템 명세는 기획서 한 절에 담기 어려울 때만 `Spec/`에 시스템별 문서로 나누고 기획서에서 연결한다.
- 분야 문서가 "신규"인 작업은 시작할 때 맞는 분야 진행 문서를 만들거나 기존 문서에 절을 추가하고 이 표의 링크를 바꾼다.
- 기본 에셋으로 배치한 항목은 분야 문서에 교체 후보와 함께 적는다([기획서 6절](Game_Design_Document.md#6-아트사운드)).

## 관련 문서

- [고정 맵 진행 현황](../Map/Fixed_Map/Fixed_Map_Progress.md) · [FSM 진행 현황](../FSM/FSM_Progress.md) · [UI 진행 현황](../UI/UI_Progress.md)
- [AI 협업 개발 절차](../AI_Assisted_Development_Workflow.md) · [Plan 작성 기준](../Skill/Plan_Guide.md)
