# UI 작업 진행 현황

Title·HUD·일시정지·장비·대화·엔딩 화면의 개발·검증 상태를 정리한다. 화면 구성 기준은 [게임 기획서](../GameDesign/Game_Design_Document.md), 주차 일정은 [1개월 제작 마일스톤](../GameDesign/Production_Milestones.md)을 따른다.

> 2026-12-10 3주 차 UI를 uGUI 기본 패널·버튼과 `NotoSansKR-Regular SDF`로 다시 만들고 키보드 조작을 연결했다. [결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md)

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Title | 완료 | `TitleScreen`이 이어하기(저장이 있을 때만 표시)·새 게임·종료 중 이어하기, 없으면 새 게임을 먼저 선택한다. 저장이 있을 때 새 게임은 `ConfirmPopup`(취소 먼저 선택, 확인·취소만 오가는 명시 탐색)으로 확인한다. EventSystem은 `InputSystemUIInputModule`이다. |
| HUD | 완료 | 체력 바(숫자 없음, `HealthView`·`HealthViewModel`), 스태미나 바, 획득 알림(`UINotificationController`), "저장됨" 표시(`UISaveIndicator`). 미니맵과 `UIHUD`는 삭제했다. |
| 일시정지·장비 | 완료 | `Play.unity` `UIRoot/PauseCanvas`(정렬 50). `PauseController`가 Esc 입력을 직접 가지며 Run 진행 중이고 이동·대화·사망 중이 아닐 때만 연다. `PauseScreen`(계속·장비·Title로), `EquipmentScreen`(장착 장비의 이름·아이콘, 실제 적용된 공격력 보너스·최대 체력). 아이콘은 `EquipmentDefinition`에 지정한다. 전환은 `UIScreenNavigator`, 첫 버튼 선택은 `UIScreen.Select`. |
| 대화 | 완료 | 기존 `UIDialogueController`(시간 정지·HUD 숨김·Enter 진행)를 유지했다. |
| 보스 체력 바 | 완료 | 보스 Prefab의 `BossEngagement`가 교전 시작을 알리면 `BossHealthBarSource`가 `InGameUI.BossHealthBar`에 `BossProfile`의 이름과 `Health`를 넘긴다. 사망 1초 뒤와 보스 비활성화 때 숨긴다. |
| 엔딩 | 완료 | `Play.unity` `UIRoot/EndingCanvas`(정렬 60, 불투명 검정 바탕). `EndRun` 뒤 `EndingScreen`이 입력을 막고 엔딩 배경음을 재생하며 Title로 버튼을 선택한다. |
| 버튼 효과음 | 완료 | `UIButtonSound`가 선택 이동·결정에 `UI_Move`·`UI_Confirm`을 재생한다. 열 때 `UI_Pause`, `Esc`로 닫을 때와 장비 화면 뒤로 버튼은 `UI_Cancel`. Title 새 게임 확인 창 `Deny` 버튼도 `UI_Cancel`이다. |
| 음량 조절 화면 | 미시작 | 다듬기 기간에 만든다. 값 적용은 `SoundManager.SetVolume`으로 할 수 있다. |
| UI 디자인 수정 | 완료 | 4주 차 4단계. Title·HUD·일시정지·장비·대화·엔딩·로딩을 기사 컨셉의 배치·외형(Artsystack, `MenuButton`)으로 바꾸고 보스 체력 바를 추가했다. 1920×1080·1280×720에서 전체 흐름을 확인했다. [UI 디자인 수정 계획](Work/UI_Design_Revision_Plan.md) |
| 방별 목표 UI | 보류 | 랜덤 맵(`RoomObjectiveController`) 전용 계획이다. 랜덤 맵이 프로젝트 범위에서 빠져 진행하지 않는다. [방별 진행 조건 계획](../Map/Chunk_Generation/Work/Room_Progression_Plan.md) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다.

## 화면 추가 규칙

- 화면은 `UIScreen`을 상속하고 열릴 때 첫 버튼을 `Select`로 선택해 방향키·Enter만으로 조작되게 한다.
- 겹쳐 뜨는 확인창처럼 자동 탐색이 뒤 화면 버튼으로 빠져나갈 수 있으면 버튼 탐색을 명시 지정한다.
- 게임 안 화면을 여는 입력은 Player 입력이 아니라 화면 관리 쪽이 직접 가진다. Player 입력은 일시정지 중 막히고 리스폰마다 새로 만들어진다.
- 글꼴은 `NotoSansKR-Regular SDF`를 쓴다.
