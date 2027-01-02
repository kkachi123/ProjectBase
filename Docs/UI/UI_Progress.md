# UI 작업 진행 현황

Title·HUD·일시정지·강화·대화·엔딩 화면의 개발·검증 상태를 정리한다. 화면 구성 기준은 [게임 기획서](../GameDesign/Game_Design_Document.md), 단계 일정은 [2차 완성본 제작 마일스톤](../GameDesign/Second_Build_Milestones.md)을 따른다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Title | 완료 | `TitleScreen`이 이어하기(저장이 있을 때만 표시)·새 게임·종료 중 이어하기, 없으면 새 게임을 먼저 선택한다. 저장이 있을 때 새 게임은 `ConfirmPopup`(취소 먼저 선택, 확인·취소만 오가는 명시 탐색)으로 확인한다. EventSystem은 `InputSystemUIInputModule`이다. 배경은 [움직이는 그림 한 장](../GameDesign/Work/Title_Background_Plan.md)이다. [3주 차 결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) |
| HUD | 완료 | 체력 바(숫자 없음, `HealthView`·`HealthViewModel`), 스태미나 바, 획득 알림(`UINotificationController`), "저장됨" 표시(`UISaveIndicator`). 미니맵과 `UIHUD`는 삭제했다. |
| 일시정지·강화 | 완료 | `Play.unity` `UIRoot/PauseCanvas`(정렬 50). `PauseController`가 Esc 입력을 직접 가지며 Run 진행 중이고 이동·대화·카메라 연출·사망 중이 아닐 때만 연다. `PauseScreen`(계속·강화·Title로), `UpgradeScreen`(실제 적용된 공격력 보너스·최대 체력). 전환은 `UIScreenNavigator`, 첫 버튼 선택은 `UIScreen.Select`. |
| 대화 | 완료 | 기존 `UIDialogueController`(시간 정지·HUD 숨김·Enter·Space·클릭 진행)를 유지했다. Space로 대화를 끝내면 점프까지 하던 문제를 고쳤다. [기록](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#38-사제-배치와-대화-종료-입력). 대화창 위쪽이 투명해 말하는 사람의 이름이 배경에 묻히는 문제가 남았다. |
| 보스 등장 자막 | 완료 | F6에서 이름 표시와 소멸, 자막 도중 교전이 끊기는 경우를 확인했다. [검증 기록](../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#4100-등장-자막-중단과-거리-표시-확인) |
| 보스 체력 바 | 완료 | 보스 Prefab의 `BossEngagement`가 교전 시작을 알리면 `BossHealthBarSource`가 `InGameUI.BossHealthBar`에 `BossProfile`의 이름과 `Health`를 넘긴다. 사망 1초 뒤와 보스 비활성화 때 숨긴다. |
| 엔딩 | 완료 | `Play.unity` `UIRoot/EndingCanvas`(정렬 60, 불투명 검정 바탕). `EndRun` 뒤 `EndingScreen`이 입력을 막고 엔딩 배경음을 재생하며 Title로 버튼을 선택한다. |
| 버튼 효과음 | 완료 | `UIButtonSound`가 선택 이동·결정에 `UI_Move`·`UI_Confirm`을 재생한다. 열 때 `UI_Pause`, `Esc`로 닫을 때와 강화 화면 뒤로 버튼은 `UI_Cancel`. Title 새 게임 확인 창 `Deny` 버튼도 `UI_Cancel`이다. |
| 지도 화면 | 미시작 | 2차 7단계에서 방문한 맵, 현재 위치, 체크포인트를 보여 주는 화면을 만든다. 방문 기록은 [진행 시스템](../Progression/Progression_Progress.md)이 저장한다. |
| 상호작용 표시·조작 안내 | 미시작 | 2차 7단계에서 만든다. 대상 위에 키와 동작을 띄우고, 처음 필요한 곳에서 조작을 알려 준다. [계획](../GameDesign/Work/Playthrough_Feedback_Plan.md#ui-단계로-넘긴-항목) |
| 강화 단계 표시 | 미시작 | 우선순위는 낮다. 강화 화면에 검과 체력 그림을 두고, 조각을 얻을수록 검이 좋아지고 체력이 늘어나는 모습을 보여 준다. 할로우 나이트 인벤토리의 대못 강화와 가면 조각 구성을 참고한다. 무기 조각 3개(검 4단계), 체력 조각 8개가 기준이다. |
| 옵션 창 | 미시작 | 2차 9단계에서 음량·해상도 조절과 설정 저장을 만든다. 음량 적용은 `SoundManager.SetVolume`으로 할 수 있다. 해상도는 Alt+Enter로 창 모드로 돌아올 때 전체 화면 크기가 남는 문제를 함께 다룬다. |
| UI 디자인 수정 | 완료 | 4주 차 4단계. Title·HUD·일시정지·장비·대화·엔딩·로딩을 기사 컨셉의 배치·외형(Artsystack, `MenuButton`)으로 바꾸고 보스 체력 바를 추가했다. 1920×1080·1280×720에서 전체 흐름을 확인했다. [결과](Work/Result/UI_Design_Revision_Result.md) · [구조](Architecture/UI_Architecture.md) |
| 방별 목표 UI | 보류 | 랜덤 맵(`RoomObjectiveController`) 전용 계획이다. 랜덤 맵이 프로젝트 범위에서 빠져 진행하지 않는다. [방별 진행 목표 설정](../Map/Chunk_Generation/Room_Content_User_Guide.md#방별-진행-목표-설정) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다.

## 화면 추가 규칙

- 화면은 `UIScreen`을 상속하고 열릴 때 첫 버튼을 `Select`로 선택해 방향키·Enter만으로 조작되게 한다.
- 겹쳐 뜨는 확인창처럼 자동 탐색이 뒤 화면 버튼으로 빠져나갈 수 있으면 버튼 탐색을 명시 지정한다.
- 게임 안 화면을 여는 입력은 Player 입력이 아니라 화면 관리 쪽이 직접 가진다. Player 입력은 일시정지 중 막히고 리스폰마다 새로 만들어진다.
- 버튼은 `MenuButton` Prefab, 판은 `pop_up`·`placeholder`를 쓰고, Sprite는 `Assets/Art/UI/`로 복사한 것만 참조한다. 글꼴은 `NotoSansKR-Regular SDF`다. 세부 규칙은 [UI 화면 구조](Architecture/UI_Architecture.md#외형-규칙)에 있다.

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 `Architecture/`에 구조 문서로 추가하고, 이 문서의 현재 상태 표에서 연결한다.
