# Project RE 포트폴리오 자료

Notion Project RE 페이지를 쓸 때 옮겨 쓸 원본 자료다. 주제마다 이전 구조와 개선 구조, 작업 구간, 작성 방식, 근거 문서를 모은다. 현재 구조 설명은 각 분야의 `Architecture/` 문서가 기준이다. 이 베타를 이어받아 완성하는 게임의 페이지 초안은 [기사는 하루를 보낸다](../AKnightSpendsTheDay/README.md)에 있다.

## 개발 구간

git 이력 기준이다. 포트폴리오에 쓸 구간은 정리할 때 고른다.

| 구간 | 기간 | 경계 커밋 | 주요 작업 |
| --- | --- | --- | --- |
| 기반 제작 | 2026-03-18 ~ 2026-09-16 | `9281d1b4a` ~ `3cacbbdcd` | Player FSM, BT 기반 Player·Monster AI, UI·인벤토리·장비 화면, 청크 랜덤 맵 |
| 포트폴리오 샘플 프로젝트 | 2026-09-01 ~ 2026-09-05 | `221ac2933` ~ | 별도 샘플 프로젝트 제작 |
| 구조 리팩토링 | 2026-09-20 ~ 2026-12-08 | `887255a8f` ~ `94bef733b` | FSM·공격 SO·Agent 분리, Monster·보스 제작, Combat Editor, 고정 맵 전환 |
| 목표 제작(1차 완성본) | 2026-12-09 ~ 2026-12-15 | `fbb41cf80` ~ `a9525269d` | 게임 기획서 기준 진행 시스템·맵·UI·사운드·캐릭터 교체 |

- Notion에 적힌 시작일은 2026.03.11, 첫 커밋은 2026-03-18이다.
- 구조 리팩토링 구간은 정한 목표 없이 코드 개선을 이어 간 기간이고, 목표 제작 구간은 [게임 기획서](../../GameDesign/Game_Design_Document.md)와 [1차 완성본 제작 마일스톤](../../GameDesign/First_Build_Milestones.md)을 기준으로 진행한 기간이다.

## 주제

작성 방식은 "직접 작성 / 바이브 코딩 기반" 중 하나로 주제마다 지정한다.

| Notion 절 | 주제 | 작성 방식 | 근거 |
| --- | --- | --- | --- |
| 02 FSM 구성과 전환 책임 | [FSM 전이·조립 리팩토링](FSM_Transition_Refactoring.md) | 미지정 | [Agent FSM 리팩토링 결과](../../FSM/Work/Result/Agent_FSM_Refactoring_Result.md) · [Agent Setup 구조 통일 결과](../../FSM/Work/Result/Agent_Setup_Refactoring_Result.md) · [FSM 코드 규칙 정리 결과](../../FSM/Work/Result/FSM_Code_Rule_Cleanup_Result.md) · [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 1·2절 |
| 03 공격 SO 전략과 실행 수명 | [공격 SO·Player 콤보 리팩토링](Attack_SO_Refactoring.md) | 미지정 | [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.5·4.11·4.29·4.35·4.36절 |
| 04 아이템 획득 알림과 장비 장착 반영 | 주제 문서 없음 | 미지정 | [진행 시스템 1주 차 결과](../../Progression/Work/Result/Progression_System_Week1_Result.md) · [기능 완성 3주 차 결과](../../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) |
| 05 UI 책임 분리와 체력 반응형 데이터 | 주제 문서 없음 | 미지정 | [UI 디자인 수정 결과](../../UI/Work/Result/UI_Design_Revision_Result.md) |
| 06 CombatEditor 제작과 현재 SO 구조 대응 | [Combat Editor 리팩토링](Combat_Editor_Refactoring.md) | 미지정 | [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.18·4.29·4.36·4.89·4.90절 |
| (새 절 후보) | [보스 Controller 책임 분리·투사체 풀](Boss_Controller_Refactoring.md) | 미지정 | [데몬 슬라임 전투 확장 결과](../../FSM/Work/Result/Demon_Slime_Combat_Expansion_Result.md) · [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.21·4.32절 |
| (새 절 후보) | 랜덤 맵에서 고정 맵 Additive로 전환 | 미지정 | [고정 맵 Additive 결과](../../Map/Fixed_Map/Work/Result/Fixed_Map_Additive_Result.md) · [그레이박스 지역 결과](../../Map/Fixed_Map/Work/Result/Greybox_Region_Week2_Result.md) |
| (새 절 후보) | [맵 시각 디자인](Map_Visual_Design.md) | 구조 방향 설계·지시, 배치도 확인·수정, AI 스킬 선택은 직접, 배치도·그림·스크립트 제작은 AI | [월드 설계서](../../GameDesign/World_Design.md) |

- 주제 문서 형식: 요약 → 작업 구간·기준 커밋 → 작성 방식 → 이전 구조(그림·문제) → 개선 구조(그림·변경) → 효과 → 근거. 결과 문서 내용은 복사하지 않고 요약과 링크로 둔다.
- 주제 문서가 없는 절은 필요할 때 같은 형식으로 추가한다.
- 맵 시각 디자인은 제작 방식을 정한 과정과 맵 디자인 과정의 요약만 둔다. 맵을 승인하면 맵별 결과 표에 배치도와 디자인을 한 줄로 추가한다.

## 보관 자료

`Archive/`의 PDF는 2026-09-27 작성 당시 기준이다. FSM 리팩토링 초기와 Goblin 제작까지를 다루며 현재 구조와 다르다.

| 파일 | 작성 기준(당시 FSM 로그의 PDF 갱신 규칙) |
| --- | --- |
| [FSM_Refactoring_Change_Log.pdf](Archive/FSM_Refactoring_Change_Log.pdf) | 리팩토링 이전 구조, Factory 주입 전환, 주제별 변경 전후, 검증 상태 |
| [FSM_Refactoring_Portfolio.pdf](Archive/FSM_Refactoring_Portfolio.pdf) | 체감 문제, Factory 주입 설계 판단, GroundedState·Animator 계약 개선, Animator 바인딩 디버깅 사례 |
