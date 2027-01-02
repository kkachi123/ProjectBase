# UI 작업 진행 현황

Title·HUD·일시정지·강화·지도·대화·엔딩 화면의 개발·검증 상태를 정리한다. 화면 구성 기준은 [게임 기획서](../GameDesign/Game_Design_Document.md), 단계 일정은 [2차 완성본 제작 마일스톤](../GameDesign/Second_Build_Milestones.md)을 따른다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Title | 완료 | `TitleScreen`이 이어하기(저장이 있을 때만 표시)·새 게임·종료 중 이어하기, 없으면 새 게임을 먼저 선택한다. 저장이 있을 때 새 게임은 `ConfirmPopup`(취소 먼저 선택, 확인·취소만 오가는 명시 탐색)으로 확인한다. EventSystem은 `InputSystemUIInputModule`이다. 배경은 [움직이는 그림 한 장](../GameDesign/Work/Result/Title_Background_Result.md)이다. [3주 차 결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) |
| HUD | 완료 | 최대 체력만큼 길어지는 체력 바(숫자 없음), 획득 알림(`UINotificationController`), "저장됨" 표시(`UISaveIndicator`). [구조](../Architecture/07_UI.md#hud-표시) |
| 일시정지·모험 화면 | 완료 | `Esc`는 일시정지와 조작표, `Tab`은 모험 화면(강화 화면과 지도)이다. 두 메뉴는 겹쳐 열리지 않는다. [구조](../Architecture/07_UI.md#화면-쌓기) |
| 대화 | 완료 | 글자가 차례로 나오고, 첫 입력은 문장을 다 보여 주고 다음 입력이 넘긴다. 이름을 판 안으로 옮기고 배경을 진하게 했다. [구조](../Architecture/07_UI.md#대화) |
| 보스 등장 연출 | 완료 | 보스 네 명 모두 이름이 크게 나타난 뒤 체력 바가 차오른다. 이름에 어두운 외곽을 주어 밝은 배경에서도 읽힌다. [구조](../Architecture/07_UI.md#hud-표시) |
| 보스 체력 바 | 완료 | 보스 Prefab의 `BossEngagement`가 교전 시작을 알리면 `BossHealthBarSource`가 `InGameUI.BossHealthBar`에 `BossProfile`의 이름과 `Health`를 넘긴다. 사망 1초 뒤와 보스 비활성화 때 숨긴다. |
| 엔딩 | 완료 | `Play.unity` `UIRoot/EndingCanvas`(정렬 60, 불투명 검정 바탕). `EndRun` 뒤 `EndingScreen`이 입력을 막고 엔딩 배경음을 재생하며 Title로 버튼을 선택한다. |
| 버튼 효과음 | 완료 | `UIButtonSound`가 선택 이동·결정에 `UI_Move`·`UI_Confirm`을 재생한다. 열 때 `UI_Pause`, `Esc`로 닫을 때와 강화 화면 뒤로 버튼은 `UI_Cancel`. Title 새 게임 확인 창 `Deny` 버튼도 `UI_Cancel`이다. |
| 지도 화면 | 완료 | 모험 화면의 두 번째 쪽. 가 본 맵과 길, 현재 위치, 체크포인트, 지름길, 조각과 능력을 보여 준다. 새 게임, 이어하기, 기존 저장에서 확인했다. [구조](../Architecture/07_UI.md#지도) |
| 상호작용 표시·조작 안내 | 완료 | 대상 위의 키와 동작, F1의 첫 조작 안내, 능력 획득 안내, 조작표. 키 모양은 입력 방식별 묶음으로 바꾼다. [구조](../Architecture/07_UI.md#조작-표시) |
| 강화 화면 | 완료 | 조각과 능력을 모을수록 검, 보석, 기사 뒤의 빛이 채워진다. 새로 얻은 칸은 다음에 열 때 한 번 강조한다. 새 게임과 이어하기에서 확인했다. [구조](../Architecture/07_UI.md#강화-화면) |
| 옵션 창 | 미시작 | 2차 9단계에서 음량·해상도 조절과 설정 저장을 만든다. 음량 적용은 `SoundManager.SetVolume`으로 할 수 있다. 해상도는 Alt+Enter로 창 모드로 돌아올 때 전체 화면 크기가 남는 문제를 함께 다룬다. |
| UI 디자인 수정 | 완료 | 4주 차 4단계. Title·HUD·일시정지·장비·대화·엔딩·로딩을 기사 컨셉의 배치·외형(Artsystack, `MenuButton`)으로 바꾸고 보스 체력 바를 추가했다. 1920×1080·1280×720에서 전체 흐름을 확인했다. [결과](Work/Result/UI_Design_Revision_Result.md) · [구조](../Architecture/07_UI.md) |
| 2차 7단계 UI | 완료 | HUD 정리, 강화 화면, 조작 안내와 대화창, 지도. [결과](Work/Result/Second_Build_UI_Result.md) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다.

## 모바일 조작

2차 완성본 뒤에 만든다. 지금은 입력 방식에 따라 표시를 바꿀 수 있는 구조까지만 있다. 시작할 때 따로 계획한다.

| 대상 | 할 일 |
| --- | --- |
| 입력 | `PlayerInputCommands`에 모바일 방식을 더하고 화면 버튼을 같은 액션에 연결한다. 이동, 공격 같은 게임 코드는 바꾸지 않는다 |
| 화면 버튼 | 왼쪽 아래에 이동, 오른쪽 아래에 점프·공격·대시, 오른쪽 위에 일시정지와 모험 화면을 둔다 |
| 조작 표시 | 터치 표시 묶음을 더하고, 입력 방식이 바뀌면 `ControlDisplay`가 묶음을 바꾸게 한다 |
| 상호작용과 대화 | 상호작용 표시를 눌러 쓰고, 대화창은 아무 곳이나 눌러 넘긴다 |
| 메뉴 | 키 안내를 숨기고 닫기 버튼을 둔다 |
| HUD 자리 | 아래 양쪽 구석의 획득 알림과 저장 표시가 화면 버튼과 겹치므로 옮긴다 |

## 화면 추가 규칙

- 화면은 `UIScreen`을 상속하고 열릴 때 첫 버튼을 `Select`로 선택해 방향키·Enter만으로 조작되게 한다.
- 겹쳐 뜨는 확인창처럼 자동 탐색이 뒤 화면 버튼으로 빠져나갈 수 있으면 버튼 탐색을 명시 지정한다.
- 게임 안 화면을 여는 입력은 Player 입력이 아니라 화면 관리 쪽이 직접 가진다. Player 입력은 일시정지 중 막히고 리스폰마다 새로 만들어진다.
- 버튼은 `MenuButton` Prefab, 판은 `pop_up`·`placeholder`를 쓰고, Sprite는 `Assets/Art/UI/`로 복사한 것만 참조한다. 글꼴은 `NotoSansKR-Regular SDF`다. 세부 규칙은 [UI 화면 구조](../Architecture/07_UI.md#외형-규칙)에 있다.

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 [UI 화면 구조](../Architecture/07_UI.md)에 추가하고, 이 문서의 현재 상태 표에서 연결한다.
