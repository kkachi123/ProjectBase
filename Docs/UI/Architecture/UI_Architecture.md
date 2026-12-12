# UI 화면 구조

화면은 uGUI와 TMP로 만들고, 방향키·Enter만으로 조작한다. Title Scene의 `Managers`가 화면 전환 막(암전·로딩)을 상주로 가지고, Run 중 화면은 Play Scene의 `UIRoot`에 둔다. 맵 Scene의 오브젝트는 `Managers.Instance.UI.InGameUI`를 거쳐 Play Scene UI에 값을 넘긴다.

## 구성

```mermaid
classDiagram
    direction TB
    Managers --> UIManager : UI
    UIManager --> UIOverlayController : Overlay
    UIManager --> InGameUI : Register
    UIOverlayController --> LoadingUI
    InGameUI --> UIDialogueController
    InGameUI --> UINotificationController
    InGameUI --> EndingScreen
    InGameUI --> BossHealthBar
    UIScreen <|-- TitleScreen
    UIScreen <|-- PauseScreen
    UIScreen <|-- EquipmentScreen
    UIScreen <|-- EndingScreen
    TitleScreen --> ConfirmPopup
    PauseController --> UIScreenNavigator
    UIScreenNavigator --> UIScreen
    BossHealthBarSource --> BossEngagement : Engaged 구독
    BossHealthBarSource --> BossProfile
    BossHealthBarSource ..> BossHealthBar : Show·Hide
    BossHealthBar --> HealthView
    HealthViewComposition --> HealthView
    HealthView --> HealthViewModel
    StaminaViewComposition --> StaminaView
    StaminaView --> StaminaViewModel
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `UIManager` | `Managers/UIManager` | `Managers.UI`. 상주 `UIOverlayController`와 Play Scene이 등록한 `InGameUI`를 제공한다. |
| `UIOverlayController`·`LoadingUI` | Title `Managers/OverlayCanvas` | 암전(`ScreenFade`), 피격 깜빡임, 로딩 화면. `LoadingUI`는 Slider 값과 진행률 글자를 갱신한다. 표시 시점은 `SceneFlowManager`가 정한다. |
| `UIScreen`·`UIScreenNavigator` | `Managers/UIManager` | 화면 기반 클래스(열기·닫기·가리기·되돌리기, 첫 버튼 `Select`)와 화면 쌓기 스택. |
| `TitleScreen`·`ConfirmPopup` | `UIManager/Title`, Title `TitleCanvas` | 이어하기(저장이 있을 때만)·새 게임·종료. 저장이 있을 때 새 게임은 확인 창(취소 먼저 선택, 두 버튼만 오가는 명시 탐색)을 띄운다. |
| `VersionLabel` | `UIManager/Title` | `Application.version`을 `v1.0` 형식으로 표시한다. |
| `InGameUI` | Play `UIRoot` | Play Scene UI 참조 묶음. `Awake`에서 `UIManager`에 등록하고, `SetHUDActive`로 HUD 표시와 게임 일시정지를 함께 바꾼다. |
| `HealthViewComposition`·`StaminaViewComposition` | Play `HUDCanvas/HUD` | 현재 Player가 바뀔 때마다 `Health`·`Stamina`를 View에 다시 연결한다. View는 비율로 바를 채운다. |
| `UINotificationController`·`UISaveIndicator` | Play `UIRoot` | `ProgressNotifications.Posted` 문구를 하나씩 차례로 띄우고, `SaveService.Saved` 때 "저장됨"을 1.5초 표시한다. |
| `UIDialogueController` | Play `DialogueCanvas` | 화자·대사 표시와 Enter 진행. 열린 동안 Player 입력을 막고 HUD를 숨긴다(시간 정지). |
| `PauseController`·`PauseScreen`·`EquipmentScreen` | Play `PauseCanvas`(정렬 50) | Esc 입력을 직접 가진다. Run 진행 중이고 이동·대화·사망 중이 아닐 때만 연다. 장비 화면은 장착 장비의 이름·아이콘(`EquipmentDefinition._icon`)과 실제 적용된 공격력 보너스·최대 체력을 보여 준다. |
| `EndingScreen` | Play `EndingCanvas`(정렬 60) | `EndRun` 뒤 열린다. 입력을 막고 엔딩 배경음을 재생하며 Title로 버튼을 선택한다. |
| `BossEngagement` | `FSM/Boss/Controller`, 보스 Prefab | 첫 State(대기)를 처음 벗어나는 전환을 교전 시작으로 보고 `Engaged`를 한 번 알린다. 등장 효과음(`BossEngageSoundEmitter`)도 이 이벤트를 쓴다. |
| `BossProfile` | `FSM/Boss/SOData` | 보스 한 종의 표시 정보(이름) SO. |
| `BossHealthBarSource` | `FSM/Boss/Controller`, 보스 Prefab | `Engaged` 때 `InGameUI.BossHealthBar`에 이름과 `Health`를 넘긴다. 사망 1초(실제 시간) 뒤와 보스 비활성화(리스폰·맵 이동) 때 숨긴다. |
| `BossHealthBar` | `UIManager/InGameUI/HUD`, Play `HUD/BossHealthBar` | 이름 글자와 `HealthView`(`HealthViewModel` 재사용)를 켜고 끈다. `HUD` 아래라 대화 중에도 숨겨진다. |
| `UIButtonSound`·`UISelectionMarker` | `Managers/UIManager` | 버튼 선택·결정 효과음, 선택된 동안 밑줄 표시. 표시는 비활성화 때 끄고 다시 켜질 때 선택 여부로 맞춘다. |

## 외형 규칙

- **에셋:** 판·바·밑줄은 `Artsystack - Fantasy RPG GUI`, 아이콘은 `RPG Icons Pixel Art`만 쓴다. 쓰는 Sprite는 `Assets/Art/UI/`(`Artsystack`·`Icons`·`Title`)로 복사해 참조한다. 팩 원본은 `Resources/` 안이라 직접 참조하지 않는다.
- **Import:** 그림체 판은 Bilinear·무압축, 판 테두리는 9-slice로 둔다. 픽셀 아이콘은 Point·무압축이고 정수 배율(96px)로 표시한다.
- **메뉴 버튼:** `Assets/Prefabs/UI/MenuButton.prefab`을 쓴다. 상자 없이 글자만 있고, 평소 흰 글자, 선택·마우스 올림은 금색 글자와 `selected_line` 밑줄이다. `UIButtonSound`(`UI_Move`·`UI_Confirm`, 취소 계열은 `UI_Cancel`)와 `UISelectionMarker`가 들어 있다.
- **판:** 확인 창·일시정지·장비는 화면 가운데 `pop_up` 판과 `placeholder` 명판이다. 일시정지·장비는 아래 가운데에 조작 키 안내(↑↓·Enter·Esc)를 둔다.
- **HUD:** 화면 가장자리에서 3% 안쪽. 왼쪽 위 체력 바(숫자 없음)와 그 아래 짧은 스태미나 바, 왼쪽 아래 획득 알림 띠, 오른쪽 아래 저장 표시, 하단 중앙(알림 위) 보스 체력 바. 바는 어두운 바탕, 채움(`red`·`green`, Filled), `rank_bar_bg` 금테 순서로 겹친다.
- **글꼴:** `NotoSansKR-Regular SDF`. TMP Settings의 한글 줄바꿈 규칙을 켜 띄어쓰기 단위로 줄을 바꾼다.
- **해상도:** Canvas Scaler는 1920×1080 기준 Scale With Screen Size다. 1280×720에서도 겹치지 않아야 한다.

## 흐름

- **Title:** 저장이 있으면 이어하기, 없으면 새 게임이 선택된 채 열린다. 시작하면 로딩 화면이 바로 켜지고 Run 시작 뒤 꺼진다.
- **HUD:** Player가 리스폰으로 새로 생기면 체력·스태미나 바가 새 Player에 다시 연결된다. 대화·일시정지 중에는 HUD가 숨겨지거나 가려진다.
- **보스전:** 보스는 맵 Scene, UI는 Play Scene이라 Inspector로 이을 수 없어 `BossHealthBarSource`가 `Managers`를 거쳐 등록한다. `Managers`가 없는 `InGame` Scene에서는 체력 바와 효과음이 동작하지 않는다.
- **일시정지:** `UIScreenNavigator`가 일시정지 → 장비 순서로 쌓는다. Esc와 돌아가기는 한 화면씩 닫고 이전 화면의 버튼을 다시 선택하며, 마지막 Esc는 게임을 재개한다.
- **엔딩:** 불투명 검정 바탕이라 뒤의 HUD가 보이지 않는다. Title로를 고르면 Run을 정리하고 Title로 돌아간다.

## 확장

| 추가 대상 | 작업 |
| --- | --- |
| 새 화면 | `UIScreen`을 상속하고 `OnEnter`에서 첫 버튼을 `Select`한다. 다른 화면 위에 겹치면 `UIScreenNavigator`로 쌓고, 자동 탐색이 뒤 화면으로 빠질 수 있으면 버튼 탐색을 명시 지정한다. 버튼은 `MenuButton`을 쓴다. |
| 게임 안 화면 열기 입력 | Player 입력이 아니라 화면 관리 쪽(`PauseController`처럼)이 `InputAction`을 직접 가진다. Player 입력은 일시정지 중 막히고 리스폰마다 새로 만들어진다. |
| 새 보스 | `BossProfile` 에셋을 만들고 보스 Prefab에 `BossEngagement`·`BossHealthBarSource`를 붙여 연결한다. 표 형식 관리가 필요하면 Editor에서 표를 읽어 이 에셋을 채우는 가져오기 도구를 붙이고, 실행 코드는 계속 SO를 참조한다. |
| 새 HUD 알림 | 문구는 `ProgressNotifications`로 보낸다. 알림은 한 줄로 차례대로 나온다. |
| 새 장비 아이콘 | `RPG Icons Pixel Art`에서 `Assets/Art/UI/Icons/`로 복사해 Point·무압축으로 Import하고 `EquipmentDefinition._icon`에 지정한다. |
