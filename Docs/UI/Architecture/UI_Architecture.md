# UI 화면 구조

화면은 uGUI와 TMP로 만들고, 방향키·Enter만으로 조작한다. Title Scene의 `Managers`가 화면 전환 막(암전·로딩)을 상주로 가지고, Run 중 화면은 Play Scene의 `UIRoot`에 둔다.

## 규칙

- 맵 Scene 오브젝트는 Play Scene UI를 Inspector로 이을 수 없으므로 `Managers.Instance.UI.InGameUI`를 거쳐 값을 넘긴다.
- 게임 안 화면을 여는 입력은 Player 입력이 아니라 화면 관리 쪽(`PauseController`, `AdventureMenuController`)이 `InputAction`으로 직접 가진다. Player 입력은 일시정지 중 막히고 리스폰마다 새로 만들어진다.

## 화면 관리

```mermaid
flowchart LR
    M[Managers] -- UI --> UM[UIManager]
    UM -- Overlay --> OC["UIOverlayController<br>Title OverlayCanvas"]
    OC --> LU[LoadingUI]
    IGU["InGameUI<br>Play UIRoot"] -- "Awake에서 Register" --> UM
    SF[SceneFlowManager] -- "암전 · 로딩 표시" --> OC
    STr[ScreenTransition] -- 암전 --> OC
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `UIManager` | `Managers/UIManager` | `Managers.UI`. 상주 `UIOverlayController`와 Play Scene이 등록한 `InGameUI`를 제공한다. |
| `UIOverlayController`·`LoadingUI` | Title `Managers/OverlayCanvas` | 암전과 로딩 화면(Slider와 진행률 글자). 암전은 DOTween의 `DOFade`로 현재 밝기에서 이어 가며 실제 시간으로 진행한다. 표시 시점은 `SceneFlowManager`·`ScreenTransition`이 정한다. |
| `InGameUI` | Play `UIRoot` | Play Scene UI 참조 묶음. `SetHUDActive`로 HUD를 켜고 끈다. |

- **Title:** 저장이 있으면 이어하기, 없으면 새 게임이 선택된 채 열린다. 시작하면 로딩 화면이 바로 켜지고 Run 시작 뒤 꺼진다.

## 화면 쌓기

```mermaid
flowchart LR
    PC["PauseController<br>Esc 입력"] --> Nav[UIScreenNavigator]
    Nav -- "열기 · 닫기" --> PS[PauseScreen]
    PC --> Gate["GameMenuGate<br>열 수 있는지 확인"]
    AC["AdventureMenuController<br>Tab 입력"] --> Gate
    AC -- "열기 · 닫기 · 쪽 넘기기" --> US["UpgradeScreen · MapScreen"]
    TS[TitleScreen] -- "새 게임 확인" --> CP[ConfirmPopup]
```

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    UIScreen <|-- TitleScreen
    UIScreen <|-- PauseScreen
    UIScreen <|-- UpgradeScreen
    UIScreen <|-- MapScreen
    UIScreen <|-- EndingScreen
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `UIScreen`·`UIScreenNavigator` | `Managers/UIManager` | 화면 기반 클래스(열기·닫기·가리기·되돌리기, 첫 버튼 `Select`)와 화면 쌓기 스택. |
| `TitleScreen`·`ConfirmPopup`·`VersionLabel` | `UIManager/Title`, Title `TitleCanvas` | 이어하기(저장이 있을 때만)·새 게임·종료. 저장이 있을 때 새 게임은 확인 창을 띄운다(취소 먼저 선택, 두 버튼만 오가는 명시 탐색). 버전은 `v1.0` 형식. |
| `GameMenuGate` | `UIManager/InGameUI` | 두 메뉴가 함께 쓰는 여닫기 규칙. Run 진행 중이고 이동·사망 중이 아니며 입력이 막혀 있지 않을 때만 열게 하고, 여는 동안 게임 시간과 Player 입력을 멈추고 HUD를 숨긴다. |
| `PauseController`·`PauseScreen` | Play `PauseCanvas`(정렬 50) | `Esc`로 여는 일시정지. 왼쪽은 계속·Title로, 오른쪽은 조작표다. |
| `AdventureMenuController` | Play `AdventureCanvas`(정렬 50) | `Tab`으로 여는 모험 화면. `←→`로 기사(강화 화면)와 지도를 오가고, 다시 열면 마지막에 본 쪽을 보여 준다. |
| `EndingScreen` | Play `EndingCanvas`(정렬 60) | `EndRun` 뒤 열린다. 입력을 막고 엔딩 배경음을 재생하며 Title로 버튼을 선택한다. 불투명 검정 바탕이라 HUD가 보이지 않는다. |

- **두 메뉴:** 한쪽이 열려 있으면 Player 입력이 막혀 있어 다른 쪽이 열리지 않는다. 대화와 카메라 연출도 같은 이유로 막는다.
- **닫기:** 일시정지는 `Esc`, 모험 화면은 `Tab`이나 `Esc`로 닫는다. Player 입력은 다음 프레임에 풀린다. 바로 풀면 모험 화면을 닫은 `Esc`가 일시정지를 연다.

## 강화 화면

기사, 검, 보석, 능력으로 지금까지 강해진 모습을 보여 준다.

```mermaid
flowchart TB
    WS[("WorldState<br>조각 · 능력")] --> US[UpgradeScreen]
    US --> AV["UpgradeAuraView<br>기사 뒤의 빛"]
    US --> PV["UpgradePieceView<br>검 · 보석"]
    US --> SV["AbilitySlotView<br>능력 칸"]
    PV --> RV["UpgradeReveal<br>칸 하나"]
    SV --> RV
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `UpgradeScreen` | Play `AdventureCanvas/UpgradeScreen` | 얻은 조각과 능력을 읽어 아래 표시에 넘긴다. 공격력 보너스와 최대 체력은 Player에 실제 적용된 값을 쓴다. |
| `UpgradePieceView` | `Weapon`(3칸), `Health`(8칸) | 조각 한 종류를 얻은 수만큼 앞에서부터 켠다. 지난번에 보여 준 수보다 늘어난 칸을 차례로 강조한다. |
| `AbilitySlotView` | `Ability_*` 3개 | 얻은 능력은 그림과 이름을, 얻기 전에는 그림자와 `?`를 보여 준다. |
| `UpgradeAuraView` | `Aura` | 모은 조각의 비율만큼 빛을 키운다. |
| `UpgradeReveal` | 조각과 능력의 칸마다 | 칸을 켜고 끈다. 새로 얻었으면 크게 나타나 제자리에 내려앉으며 번쩍인다. |

- **새로 얻은 것:** `AdventureMenuController`가 `Play` Scene을 열 때 `ShowCollected`로 이미 가진 것을 연출 없이 채운다. 그 뒤에 늘어난 것만 다음에 열 때 한 번 강조한다. 보여 준 기록은 저장하지 않는다.
- **시간:** 게임이 멈춘 동안 열리므로 연출은 모두 실제 시간으로 재생한다. 도중에 닫으면 채워진 상태로 끝낸다.

## 지도

가 본 맵과 길, 얻은 것을 모험 화면의 두 번째 쪽에 보여 준다. 열 때마다 `WorldState`를 읽어 다시 그린다.

```mermaid
flowchart TB
    ME["MapEntryService<br>맵에 들어갈 때"] -- "방문 기록" --> WS[("WorldState<br>방문 · 획득 · 체크포인트")]
    WS --> MS[MapScreen]
    MS --> NV["MapNodeView<br>맵 한 칸"]
    MS --> PV["MapPathView<br>두 칸 사이의 길"]
    MS --> RV["MapRewardView<br>조각 · 능력"]
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `MapScreen` | `AdventureMenu/Map`, Play `AdventureCanvas/MapScreen` | 월드 상태를 읽어 칸, 길, 획득물에 넘기고 종류별 개수를 센다. 현재 위치와 되살아나는 곳 표식은 하나씩만 두고 해당 칸의 자리로 옮긴다. |
| `MapNodeView` | `Nodes` 아래 19개 | 맵 한 칸. 가 봤으면 그림과 이름을, 이어진 길만 알면 어두운 윤곽을 보여 준다. 지금 있는 맵은 이름이 금색이다. |
| `MapPathView` | `Paths` 아래 19개 | 두 칸을 잇는 길. 양쪽을 다 가 봤으면 밝게, 한쪽만 가 봤으면 어둡게 그리고 반대쪽 칸의 윤곽을 켠다. |
| `MapRewardView` | 칸 안의 `Reward_*` 14개 | 획득물 하나. 얻었으면 원래 그림을, 아직이면 그림자를 보여 준다. 능력은 표식 하나로 통일한다. |
| `ShortcutOpenedCondition` | `Shortcuts` 아래 | 지름길 선은 맵과 같은 `ProgressStateObjects`로 켠다. 문이 다른 Scene에 있어 Id로 확인하며, C3 → C1은 `LeverPulledCondition`을 쓴다. |

- **기록:** 방문은 `Visit/맵 Scene 이름`, 획득물은 맵의 `OneTimePickup`이 남긴 기록을 그대로 읽는다. 지도만 쓰는 저장 항목은 없다.
- **처음 들어간 맵:** 방문 기록이 저장되므로 저장 표시가 한 번 뜬다.
- **이 기능 전의 저장:** 다시 들어간 맵부터 칸이 열린다. 획득한 개수와 지름길은 바로 맞게 나온다.
- **가 보지 않은 맵:** 획득물과 이름을 보여 주지 않는다. 지역 이름은 그 지역에서 처음 들어가는 맵(F1, V1, C1)을 가 봤을 때 나온다.
- **길이 겹치는 구간:** 가장자리를 모두 뒤에 깔고, 가 본 길을 맨 위로 올려 밝은 선이 가려지지 않게 한다.

## 조작 표시

문구에는 키 이름을 쓰지 않고 조작의 종류만 담는다. 키를 알릴 필요가 없는 표시는 그림 하나로 통일한다. 어떤 키 모양으로 보일지는 지금 입력 방식의 묶음이 정한다.

**키 모양**

```mermaid
flowchart LR
    GS[("ControlGlyphSet<br>입력 방식별 키 모양")] --> CD["ControlDisplay<br>지금 쓰는 묶음"]
    CD -- "바뀌면 다시 그린다" --> CR["ControlHintRow<br>키와 문구 한 줄"]
```

**표시하는 곳**

```mermaid
flowchart LR
    PI[PlayerInteractionHandler] -- "쓸 수 있는 대상" --> IP["InteractionPromptView<br>대상 위"]
    CT["ControlHintTrigger<br>F1의 안내 자리"] --> CV["ControlHintView<br>화면 아래 가운데"]
    AP["AbilityPickup<br>능력 획득"] --> CV
    AH["AdventureMenuHint<br>첫 조각"] --> CV
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `ControlAction`·`ControlHint` | `UIManager/InGameUI/Controls` | 조작의 종류와, 종류에 문구를 더한 안내 한 줄. |
| `ControlGlyphSet` | `Controls`, 에셋은 `Assets/Prefabs/@Data/UI/` | 입력 방식 하나에서 조작마다 보여 줄 키 그림과 글자. 지금은 `ControlGlyphs_Keyboard` 하나다. |
| `ControlDisplay` | Play `UIRoot` | 지금 쓰는 묶음을 알려 준다. `Use`로 바꾸면 켜져 있는 표시가 모두 바뀐다. |
| `ControlHintRow` | `Assets/Prefabs/UI/ControlHintRow.prefab` | 키와 문구 한 줄을 그린다. 상호작용 표시, 조작 안내, 조작표, 메뉴 아래 키 안내가 함께 쓴다. |
| `InteractionPromptView` | Play `HUD/InteractionPrompt` | `PlayerInteractionHandler.AvailableTarget` 위에 키와 `IInteractable.ActionName`을 띄운다. 공중, 사망, 이동, 대화 중에는 대상이 없어 숨는다. |
| `ControlHintView` | Play `HUD/ControlHint` | 안내를 4.5초 보여 준다. 새로 받으면 바꿔 보여 준다. |
| `ControlHintTrigger` | `Progression/Hint`, F1 `ControlHints` | Player가 처음 들어오면 안내를 보내고 1회성 기록을 남긴다. 이동은 시작 지점, 점프는 첫 턱 앞, 공격은 F4로 가는 문 앞이다. |
| `AdventureMenuHint` | Play `AdventureCanvas` | 첫 강화 조각을 얻으면 모험 화면을 여는 키를 알린다. |
| `AbilityControlRow` | 조작표의 `Ability_*` | 대시와 벽 점프 줄을 얻은 뒤에만 보여 준다. |

- **능력의 안내:** `AbilityDefinition`이 이름과 함께 조작 안내를 담는다. 획득할 때와 조작표가 같은 문구를 쓴다.
- **새 게임의 첫 안내:** Player는 시작 지점 안에 생긴 다음 프레임에 등록된다. 들어온 순간만 보면 놓치므로 `ControlHintTrigger`는 안에 있는 동안 확인한다.
- **모바일:** 터치용 `ControlGlyphSet`을 만들고 입력 방식이 바뀔 때 `ControlDisplay.Use`를 부른다. 화면 버튼과 나머지 할 일은 [UI 계획](../Work/Second_Build_UI_Plan.md#모바일-조작)에 있다.

## HUD 표시

```mermaid
flowchart LR
    subgraph PlayerBar["Player 바"]
        HVC[HealthViewComposition] -- "채움" --> HV[HealthView]
        HVC -- "길이" --> HBL[HealthBarLength]
    end
    subgraph BossBar["보스 바"]
        BE["BossEngagement<br>Revealed"] --> BHS["BossHealthBarSource<br>보스 Prefab"]
        BHS -- "Show · Hide" --> BHB[BossHealthBar] --> HV2["HealthView 재사용"]
        BHB -- "등장 순서" --> BHI[BossHealthBarIntro]
        BHS --> BP[BossProfile]
    end
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `HealthViewComposition` | Play `HUDCanvas/HUD` | 현재 Player가 바뀔 때마다 `Health`를 `HealthView`와 `HealthBarLength`에 다시 연결한다. |
| `HealthView` | Player·보스 체력 바 | 현재 체력 비율로 막대를 채운다. |
| `HealthBarLength` | Player 체력 바 | 최대 체력이 늘면 막대를 오른쪽으로 늘린다. 체력 1에 36px이라 10이면 360px, 18이면 648px이다. 줄이지는 않는다. |
| `BossEngagement` | `FSM/Boss/Controller`, 보스 Prefab | 보스의 이름과 체력을 보여 줄 때 `Revealed`를 보스 개체당 한 번 알린다. 보통 교전을 시작할 때이고, 카메라로 비추며 등장하는 보스는 모습을 다 드러낸 때다. |
| `BossProfile` | `FSM/Boss/SOData` | 보스 표시 정보(이름) SO. |
| `BossHealthBarSource` | `FSM/Boss/Controller`, 보스 Prefab | `Revealed` 때 `InGameUI.BossHealthBar`에 이름과 `Health`를 넘긴다. 사망 1초(실제 시간) 뒤와 보스 비활성화(리스폰·맵 이동) 때 숨긴다. |
| `BossHealthBarIntro` | Play `HUD/BossHealthBar` | 등장 순서를 재생한다. 이름이 가운데에 크게 나타나 잠시 머물고, 제 크기로 줄어드는 동안 체력 바가 드러난다. 체력은 이때부터 왼쪽에서 차오른다. |
| `BossHealthBar` | Play `HUD/BossHealthBar` | 보스 이름과 체력을 받아 등장 연출과 `HealthView`를 켜고 끈다. `HUD` 아래라 대화 중에는 함께 숨겨진다. |

- **리스폰:** 새 Player가 생기면 체력 바가 다시 연결된다. 직후에는 조각 보너스가 아직 붙지 않아 최대 체력이 잠깐 작으므로, 막대 길이는 줄이지 않는다.
- **보스 등장:** 연출은 보스의 행동과 따로 흐른다. 연출 중에 보스가 맞아도 막대는 그때의 체력까지 찬다.

## 알림

```mermaid
flowchart LR
    PN["ProgressNotifications<br>Posted"] --> UN[UINotificationController]
    SS["SaveService<br>Saved"] --> USI[UISaveIndicator]
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `UINotificationController` | Play `UIRoot` | 획득 알림 문구를 하나씩 차례로 띄운다. |
| `UISaveIndicator` | Play `UIRoot` | 저장될 때 "저장됨"을 1.5초 표시한다. 끄는 시점은 DOTween의 `DelayedCall`로 예약하고, 이어서 저장하면 처음부터 다시 센다. |

## 대화

NPC와 잠긴 문이 같은 재생 방식을 쓴다. 상황은 대화를 시작할 때 한 번 판단하고, 시작한 대사는 끝까지 차례로 나온다.

**재생 흐름**

```mermaid
flowchart LR
    NPC["NPCDialogue<br>말을 건다"] -- "고른 대사" --> DSP["DialogueSequencePlayer<br>문장을 차례로 넘긴다"]
    DL["DoorLock<br>문이 막힌다"] -- "잠금 안내" --> DSP
    DSP -- "열기 · 다음 문장 · 닫기" --> UD["UIDialogueController<br>대화창"]
```

**대사 고르기**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    NPCDialogue --> DialogueSelector : 대사 요청
    DialogueSelector <|-- AbilityDialogueSelector
    DialogueSelector <|-- ProgressDialogueSelector
    class DialogueSelector {
        <<abstract>>
    }
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `NPCDialogue` | `Interaction/Dialogue`, NPC Prefab | 상호작용(E)을 받으면 선택기가 고른 대사를 재생한다. |
| `DialogueSelector` | `Interaction/Dialogue` | 지금 상황에 맞는 대사를 고르는 추상 클래스. |
| `AbilityDialogueSelector` | `Interaction/Dialogue` | 능력 하나의 해금 전후로 대사를 나눈다. |
| `ProgressDialogueSelector` | `Interaction/Dialogue` | 진행 조건 목록을 위에서부터 확인해 처음 만족한 대사를 고른다. 없으면 기본 대사를 쓴다. |
| `DialogueDataSO` | `Interaction/Dialogue`, 에셋은 `Assets/Prefabs/@Data/Dialogue/` | 화자 이름과 문장 목록만 담는다. |
| `DoorLock` | `Map/FixedMap` | 통과를 막았을 때 지정한 안내 대사를 재생한다. |
| `DialogueSequencePlayer` | `UIManager/InGameUI/Dialogue` | 문장을 순서대로 넘기고 마지막 문장 뒤에 대화창을 닫는다. 이미 열린 대화가 있으면 시작하지 않는다. NPC나 문이 꺼지면 대화를 취소한다. |
| `UIDialogueController` | Play `DialogueCanvas` | 대화창을 여닫고 Enter·Space·클릭을 받는다. 문장은 DOTween의 `DOMaxVisibleCharacters`로 1초에 30자씩 보여 준다. 나오는 중에 누르면 문장을 다 보여 주고, 다 나왔으면 다음 대사로 넘긴다. 열린 동안 Player 입력을 막고, 게임을 멈추고, HUD를 숨긴다. 닫을 때 Player 입력은 다음 프레임에 푼다. 바로 풀면 대화를 닫은 Space가 점프로도 처리된다. |

**배치된 대사**

| 대상 | 고르는 기준 (위에서부터 확인) |
| --- | --- |
| F1 사제 | Dash 해금 전후 |
| V1 사제 | 벽 점프 획득 → 대사제 처치 → 기본. 둘 다 마치면 V2로 옮겨 간다 |
| V1 묘지기 | 대사제 처치 → 벽 점프 획득 → 기본 |
| V1 상인 | 둘 다 완료 → 벽 점프 획득 → 기본 |
| V2 사제 | 금빛 검 획득 전후 |
| V2 뒷문, C1 성문, 지름길 문 | 잠금 안내 하나 |

- 조건 목록에서는 더 구체적인 조건을 위에 둔다. "둘 다 완료"가 "벽 점프 획득"보다 아래에 있으면 나오지 않는다.
- **글자 연출:** 문장을 먼저 다 넣고 보이는 글자 수만 늘린다. 한 글자씩 붙이는 `DOText`는 줄 끝의 단어가 나오다가 아랫줄로 옮겨 가서 쓰지 않는다. 게임이 멈춰 있으므로 실제 시간으로 재생한다.
- **다음 화살표:** 문장이 다 나오면 나타나 까딱인다. 키 이름이 없어 입력 방식과 관계없이 같은 표시를 쓴다.
- 대사에는 키 이름을 쓰지 않는다. 대사는 입력 방식에 따라 바뀌지 않는다.
- 대사 선택은 월드 상태만 읽고, 대화한 기록은 저장하지 않는다. 조건은 [진행 조건](../../Progression/Architecture/Progression_Architecture.md#1회성-기록과-체크포인트)에서 정한다.

[NPCDialogue](../../../Assets/Scripts/Interaction/Dialogue/NPCDialogue.cs) · [DialogueSelector](../../../Assets/Scripts/Interaction/Dialogue/DialogueSelector.cs) · [AbilityDialogueSelector](../../../Assets/Scripts/Interaction/Dialogue/AbilityDialogueSelector.cs) · [ProgressDialogueSelector](../../../Assets/Scripts/Interaction/Dialogue/ProgressDialogueSelector.cs) · [DialogueDataSO](../../../Assets/Scripts/Interaction/Dialogue/DialogueDataSO.cs) · [DoorLock](../../../Assets/Scripts/Map/FixedMap/DoorLock.cs) · [DialogueSequencePlayer](../../../Assets/Scripts/Managers/UIManager/InGameUI/Dialogue/DialogueSequencePlayer.cs) · [UIDialogueController](../../../Assets/Scripts/Managers/UIManager/InGameUI/Dialogue/UIDialogueController.cs)

## 외형 규칙

- **에셋:** 판·바·밑줄은 `Artsystack - Fantasy RPG GUI`를 쓴다. 강화 화면은 직접 그린 그림(`Assets/Art/UI/Upgrade`)과 게임의 기사·보석 그림을, 지도는 맵 화면에서 잘라 낸 그림과 직접 그린 틀·표식(`Assets/Art/UI/Map`)을, 키 그림과 일시정지·대화창 판은 직접 그린 그림(`Assets/Art/UI/Frames`)을 쓴다. 팩에서 쓰는 Sprite는 `Assets/Art/UI/Artsystack`으로 복사해 참조한다. 팩 원본은 `Resources/` 안이라 직접 참조하지 않는다.
- **Import:** 그림체 판은 Bilinear·무압축, 판 테두리는 9-slice. 픽셀 그림은 Point·무압축이고 1px을 화면 6px로 표시한다. 지도의 맵 그림과 틀은 1px을 1px로, 표식은 2~3px로 표시하고, 1280×720에서 줄여 보일 때 도트가 빠지지 않도록 맵 그림과 틀만 Bilinear로 둔다.
- **메뉴 버튼:** `Assets/Prefabs/UI/MenuButton.prefab`. 상자 없이 글자만 있고, 평소 흰 글자, 선택·마우스 올림은 금색 글자와 `selected_line` 밑줄이다. `UIButtonSound`(`UI_Move`·`UI_Confirm`, 취소 계열은 `UI_Cancel`)와 `UISelectionMarker`(선택된 동안 밑줄, 다시 켜질 때 선택 여부로 맞춤)가 들어 있다.
- **판:** 확인 창은 `pop_up` 판과 `placeholder` 명판, 일시정지는 `MenuPanel`, 대화창은 `DialogueBox`다. 모험 화면은 판 없이 화면 전체를 어둡게 덮고, 위에 쪽 이름과 넘기는 키를 둔다. 메뉴 아래 가운데에 키 안내를 둔다.
- **HUD:** 화면 가장자리에서 3% 안쪽. 아래 양쪽 구석에는 나중에 터치 버튼이 들어가므로 새 표시를 두지 않는다. 왼쪽 위 체력 바(숫자 없음), 왼쪽 아래 획득 알림 띠, 오른쪽 아래 저장 표시, 하단 중앙(알림 위) 보스 체력 바. 바는 어두운 바탕, 채움(`red`, Filled), `rank_bar_bg` 금테 순서로 겹친다.
- **글꼴:** `NotoSansKR-Regular SDF`. 작은 크기로 만든 글꼴이라 한글에 굵게를 켜면 획이 뭉개진다. 크게 쓰는 Title 제목은 `NotoSansKR Title SDF`(`Assets/Art/UI/Title`)를 쓴다. 이 글꼴에는 지금 제목의 글자만 들어 있으므로, 제목을 바꾸면 128pt로 다시 만든다. 배경 위에 바로 쓰는 글자는 `NotoSansKR Outline` 재질로 어두운 외곽을 준다. TMP Settings의 한글 줄바꿈 규칙을 켜 띄어쓰기 단위로 줄을 바꾼다.
- **해상도:** Canvas Scaler는 1920×1080 기준 Scale With Screen Size다. 1280×720에서도 겹치지 않아야 한다.

## 확장

| 추가 대상 | 작업 |
| --- | --- |
| 새 화면 | `UIScreen`을 상속하고 `OnEnter`에서 첫 버튼을 `Select`한다. 다른 화면 위에 겹치면 `UIScreenNavigator`로 쌓고, 자동 탐색이 뒤 화면으로 빠질 수 있으면 버튼 탐색을 명시 지정한다. 버튼은 `MenuButton`을 쓴다. |
| 게임 안 화면 열기 입력 | 화면 관리 쪽 컴포넌트가 `InputAction`을 직접 가지고, `GameMenuGate`로 여닫는다(`AdventureMenuController` 방식). |
| 새 보스 | `BossProfile` 에셋을 만들고 보스 Prefab에 `BossEngagement`·`BossHealthBarSource`를 붙여 연결한다. 표 형식 관리가 필요하면 Editor에서 표를 읽어 이 에셋을 채우는 가져오기 도구를 붙이고, 실행 코드는 계속 SO를 참조한다. |
| 새 대사 | `DialogueDataSO` 에셋을 만들고 NPC의 선택기에 연결한다. 진행 상황에 따라 바뀌면 `ProgressDialogueSelector`의 목록에 조건과 대사를 추가한다. 다른 기준이 필요하면 `DialogueSelector`를 상속해 `Select`를 구현하고 `NPCDialogue._selector`에 연결한다. |
| 새 조작이나 안내 | `ControlAction` 끝에 종류를 더하고 `ControlGlyphSet` 에셋마다 키를 넣는다. 맵의 안내는 `ControlHintTrigger`를 놓고, 코드에서는 `InGameUI.ControlHints.Show`를 부른다. |
| 새 입력 방식 | `ControlGlyphSet` 에셋을 만들고 방식이 바뀔 때 `ControlDisplay.Use`로 바꾼다. |
| 새 HUD 알림 | 문구는 `ProgressNotifications`로 보낸다. 알림은 한 줄로 차례대로 나온다. |
| 새 강화 조각이나 능력 | `Play.unity`의 강화 화면에 `UpgradePieceView`나 `AbilitySlotView`를 배치하고 `UpgradeScreen`의 목록에 넣는다. 조각 수를 늘리면 `UpgradePieceView`의 칸도 늘린다. 지도의 해당 칸에도 `MapRewardView`를 두고 `MapScreen`의 종류별 목록에 넣는다. |
| 지도에 새 맵 | `MapScreen`에 `MapNodeView`와 이어진 `MapPathView`를 배치하고 목록에 넣는다. 지름길은 선 오브젝트와 진행 조건, `ProgressStateObjects`로 켠다. |
