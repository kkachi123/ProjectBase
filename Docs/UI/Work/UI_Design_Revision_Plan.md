# UI 디자인 수정 계획

## 목표

"미지의 장소에서 깨어나 왕좌를 찾아 떠나는 기사" 컨셉에 맞춰 Title·HUD·일시정지·장비·대화·엔딩·로딩 화면의 배치와 외형을 어둡고 무게감 있는 분위기로 바꾼다. 평소 HUD는 체력·스태미나만 보이고, 나머지 정보는 사건이 있을 때만 잠깐 띄운다. [교체와 마감 계획](../../GameDesign/Work/Replacement_Polish_Week4_Plan.md) 4단계다.

## 디자인 기준

- 외형: `@tempAssets/7_UI/Artsystack - Fantasy RPG GUI`(어두운 갈색 판, 금색 테두리) 하나로 통일한다. 아이콘은 `@tempAssets/7_UI/RPG Icons Pixel Art`(32×32)를 쓴다. 다른 UI 팩은 섞지 않는다.
- 에셋 참조: Artsystack은 `Resources/` 안에 있어 팩 전체가 빌드에 들어간다. 쓰는 Sprite만 `Assets/Art/UI/`로 복사해 참조하고, 팩 원본을 직접 참조하지 않는다.
- 픽셀 아이콘: 어두운 칸 안에 정수 배율(×3, 96px)·Point 필터로 넣는다.
- 메뉴: 버튼 상자 없이 글자만 둔다. 평소 흰 글자, 선택 항목은 금색 글자와 글자 아래 `selected_line`(금색 밑줄과 마름모)을 표시한다. Title·일시정지·엔딩·확인 창이 같은 형식을 쓴다.
- 여백: HUD는 화면 가장자리에서 3% 안쪽에 둔다. Canvas Scaler 기준 해상도는 지금 설정(1920×1080, Scale With Screen Size)을 유지한다.
- 글꼴: `NotoSansKR-Regular SDF`. 한글은 띄어쓰기 단위로 줄을 바꾼다(TMP Settings `Use Modern Hangul Line Breaking Rules`).
- 조작: 첫 버튼 선택, 방향키·Enter 조작, 확인 창 명시 탐색 등 [UI 진행 현황](../UI_Progress.md)의 화면 추가 규칙을 그대로 지킨다.

## 사용 에셋

경로는 `Artsystack - Fantasy RPG GUI/Resources/Sprites/components/` 기준이다.

| 용도 | 파일 |
| --- | --- |
| 메뉴 선택 표시 | `selected_line.png` |
| Title 제목 아래 선 | `Line 1.png` |
| 확인 창·일시정지 판 | `pop_up.png`(9-slice), 제목 명판 `placeholder.png`(가로 9-slice) |
| 장비 칸 | `item_slot.png` |
| 장비 아이콘 | `RPG Icons Pixel Art`의 `Swords`·`Cuirass` |
| 조작 키 안내 | `Sprites/controller icons/keyboard_mouse/`의 `Esc`·`Enter_1`(가로형)·`arrow_top`·`arrow_bottom` |
| 획득 알림·대화 띠 | 알림 `message_slot_1.png`, 대화 `message_slot_2.png`(위아래 금선). 둘 다 색을 어둡게 곱한다. |
| 체력·스태미나 바 | 채움 `red.png`·`green.png`, 금테 `rank_bar_bg.png`(9-slice) |
| 보스 체력 바 | HUD 체력 바와 같은 `red.png` 채움과 `rank_bar_bg.png` 금테 |
| 로딩 진행 바 | 바탕 `progress_bar_bg.png`, 채움 `progress_bar_top.png`(가는 금색) |

후보가 둘 이상인 항목은 해당 단계에서 화면에 놓아 보고 고른다.

## 화면 배치

| 화면 | 배치 |
| --- | --- |
| Title | 오른쪽(가로 55~90%)에 어두운 숲 배경과 모닥불 옆 기사 장면을 두고 불빛 깜빡임·불씨를 반복한다. 왼쪽 절반을 어둡게 하고 위쪽 1/3에 제목 `Find The Throne`(임시)과 아래 선, 그 아래 메뉴(이어하기·새 게임·종료), 왼쪽 아래 버전을 둔다. 새 게임 확인 창은 중앙의 금테 판이다. |
| HUD | 왼쪽 위에 체력 바(숫자 없음), 그 아래 더 짧고 얇은 스태미나 바를 둔다. 획득 알림은 왼쪽 아래 어두운 띠에 한 번에 하나씩 차례로 나오고, 저장 표시는 오른쪽 아래에 작게 둔다. |
| 보스전 | 하단 중앙(획득 알림 위)에 화면 폭 60%의 보스 체력 바, 그 위 왼쪽 정렬로 보스 이름을 둔다. 교전이 시작되면 나타나고 보스가 죽으면 사라진다. |
| 일시정지 | 게임 화면을 어둡게 덮고 제목과 메뉴(계속·장비·Title로), 하단 중앙에 조작 키 안내를 둔다. |
| 장비 | 왼쪽에 무기·방어구 칸(픽셀 아이콘), 오른쪽에 선택 항목 설명과 능력치(공격력 보너스·최대 체력), 하단에 조작 키 안내를 둔다. |
| 대화 | 하단 중앙 띠에 대사, 띠 위 왼쪽에 화자 이름, 띠 오른쪽 아래에 진행 표시를 둔다. |
| 엔딩 | 어두운 화면 중앙에 문구, 아래에 Title로 메뉴를 둔다. |
| 로딩 | 검은 화면 오른쪽 아래에 "불러오는 중" 글자와 그 아래 가는 진행 바·진행률을 작게 둔다. |

## 변경 범위

- `Assets/Art/UI/`: 사용 에셋을 복사한 Sprite. 판은 9-slice 테두리, 픽셀 아이콘은 Point·무압축으로 Import한다.
- `UISelectionMarker`(신규, `Scripts/Managers/UIManager/`): 버튼이 선택된 동안 표시 오브젝트(`selected_line`)를 켠다. 선택 해제와 비활성화(`OnDisable`) 때 끄고, 다시 켜질 때 자신이 선택돼 있으면 켠다. 화면이 꺼진 동안에는 선택 해제 알림을 받지 못하므로 비활성화 처리가 필요하다.
- `Assets/Prefabs/UI/MenuButton.prefab`(신규): 루트에 Button(Color Tint 대상은 글자: 평소 흰색, 선택·마우스 올림 금색), `UIButtonSound`(`UI_Move`·`UI_Confirm`), `UISelectionMarker`. 자식 `Label`(TMP, 가운데 정렬)과 그 아래 `Marker`(`selected_line`). 기존 버튼 10개는 2·4단계에서 이 Prefab으로 바꾸고, 각 화면 스크립트의 `Button` 필드와 확인 창 명시 탐색을 다시 연결한다.
- `Assets/Scenes/Build/Title.unity` `TitleCanvas`: 제목·메뉴·확인 창 배치와 외형, 배경 장면 추가. 장면은 Canvas 밖 `TitleScene` 루트에 두고, 기사는 교체가 쉽도록 SPUM 캐릭터 Prefab 하나, 모닥불은 `@tempAssets/5_Effect/pvfx-foundry-thirteen-spritesheets`의 `campfire`·`campfire-sparks`로 구성한다. 확인 창 `Deny` 버튼의 `UIButtonSound` `_confirmSound`는 `UI_Cancel`이다.
- `Assets/Scenes/Build/Play.unity` `UIRoot`: `HUDCanvas`·`NotificationCanvas`·`PauseCanvas`·`DialogueCanvas`·`EndingCanvas`의 배치와 외형. 기존 화면 스크립트의 참조 연결은 유지한다.
- 로딩 화면: Title Scene `Managers`의 `OverlayCanvas/Loading`(`LoadingUI`). 흰 배경과 기본 Slider(손잡이 포함)를 검은 배경과 진행 바로 바꾼다. Slider는 그대로 쓰되 손잡이를 지우고 조작을 끈다. `LoadingUI`의 진행률 연결과 `SceneFlowManager`의 표시 흐름은 바꾸지 않는다.
- 체력 숫자 삭제: `HUDCanvas`의 `HpText` 오브젝트, `HealthView._hpText`, `HealthViewModel.HpText`를 지운다. `HealthView`는 체력 비율로 바를 채우는 일만 한다.
- 보스 체력 바(새 기능)
  - `BossEngagement`(신규, `FSM/Boss/Controller/`): 첫 State(대기)를 처음 벗어나는 전환을 교전 시작으로 판정해 `Engaged`를 한 번 알린다. `BossEngageSoundEmitter`에 있던 판정을 옮겼고, 효과음은 이 이벤트를 구독해 재생한다.
  - `BossProfile`(신규 SO, `FSM/Boss/SOData/`): 보스 한 종의 표시 정보(지금은 이름)를 담는다. 보스를 추가하면 에셋을 새로 만들어 Prefab에 연결한다. 표 형식 관리가 필요해지면 Editor에서 표를 읽어 이 에셋을 채우는 가져오기 도구를 붙이고, 실행 코드는 계속 SO를 참조한다.
  - `BossHealthBarSource`(신규, 보스 Prefab): `BossProfile`을 참조하고 표시 시점을 맡는다. `Engaged`에 `Managers.Instance.UI.InGameUI.BossHealthBar`로 이름과 `Health`를 넘기고, 사망 1초(실제 시간) 뒤와 보스 비활성화(리스폰·맵 이동) 때 숨긴다. 보스는 맵 Scene, UI는 Play Scene에 있어 Inspector로 이을 수 없어서 이 경로를 쓴다.
  - `BossHealthBar`(신규, `UIManager/InGameUI/HUD/`): 이름 글자와 `HealthView`(`HealthViewModel` 재사용)를 켜고 끈다. `InGameUI`가 참조를 갖는다.
  - `Managers`가 없는 `InGame` Scene에서는 효과음·체력 바 등록 모두 동작하지 않는다.
- 문서: [UI 진행 현황](../UI_Progress.md)의 화면 상태와 화면 추가 규칙(`MenuButton` 사용, Artsystack 외형).

## 핵심 단계

각 단계는 시작 전에 바꿀 오브젝트·스크립트·테스트 방법을 설명하고 승인받는다. Scene 저장은 단계마다 승인 후에 한다.

- [x] 1. 공통 외형 준비: 메뉴·판에 쓰는 Sprite(`selected_line`, `pop_up`, `placeholder`, 제목 아래 선)를 `Assets/Art/UI/`로 복사해 Import를 맞추고, `UISelectionMarker`와 `MenuButton` Prefab을 만든다. 나머지 Sprite는 쓰는 단계에서 복사한다.
  - Sprite 4장을 `Assets/Art/UI/Artsystack/`에 PNG만 복사해 새 GUID로 넣었다. Sprite·Bilinear·무압축·Mipmap 없음, `pop_up` 테두리 34px, `placeholder` 좌우 48px. 그림체 UI라 픽셀용 Point 대신 Bilinear를 쓴다.
  - `MenuButton`(420×80): Button Color Tint 대상 `Label`(평소 0.93·0.90·0.85, 선택·마우스 올림 0.94·0.725·0.41, 누름 0.75·0.58·0.33, 0.1초), `UIButtonSound`(`UI_Move`·`UI_Confirm`), `UISelectionMarker`. `Label`은 TMP 40 가운데 정렬, `Marker`는 240×34 `selected_line`(평소 꺼짐)이다.
  - 검증: 컴파일 오류 0건, Prefab 참조와 Import 값, 원본과 다른 GUID를 확인했다. Title Play 중에만 판·명판·버튼 3개를 띄워, 선택한 버튼에만 금색 글자와 밑줄이 나오고 숨긴 사이 다른 버튼을 선택한 뒤 다시 켜도 밑줄이 남지 않으며 선택된 채 껐다 켜면 밑줄이 유지되는 것을 확인했다. 첫 실행에서 통과했고 게임 Console 오류 0건이었다(Pipeline 서버 오류 2건은 CLI 대기 시간 초과로 생긴 것). Title Scene은 바뀌지 않았고 저장 파일도 그대로였다.
- [x] 2. Title: 버튼을 `MenuButton`으로 바꾸고 배치·확인 창 외형을 적용한 뒤 기사·모닥불 장면을 넣는다. `Deny`에 `UI_Cancel`을 지정한다.
  - `TitleCanvas`: 흰 배경판과 기존 제목 판을 지우고, 왼쪽 60%에 검정→투명 그라데이션(`Assets/Art/UI/Title/LeftShade.png`)을 깔았다. 제목 `Find The Throne`(TMP 96, 금색)과 `Line 1`, 그 아래 메뉴 3개(`MenuButton`, 기존 이름 유지)를 화면 왼쪽 500px 열에 두고, 왼쪽 아래에 버전(`VersionLabel`)을 둔다. `TitleScreen` 버튼 필드 3개를 새 버튼으로 다시 이었다.
  - 확인 창: `Panel`은 `pop_up` 9-slice(860×420), 위쪽 가운데에 `placeholder` 명판 "새 게임", `Accept`·`Deny`는 좌우 `MenuButton`(서로만 오가는 명시 탐색)이다. `Deny` 결정음은 `UI_Cancel`이다.
  - `VersionLabel`(신규, `Scripts/Managers/UIManager/Title/`): `Application.version`을 `v1.0` 형식으로 표시한다.
  - `TitleScene`(Canvas 밖 월드 루트): karsiori 숲 배경 6장과 `WOODS_Ground` 지면(색을 어둡게 곱함), 모닥불·불씨(기존 `.anim`, Unlit 재질), Title 전용 2D 조명(어두운 전역 조명, 모닥불 주황 점광원과 밝기 깜빡임 클립), 기사(SPUM `SPUM_20260927163048106` Prefab, `Player` 정렬 레이어 Sorting Group). 카메라 배경은 짙은 단색이다. Animator Controller 3개와 깜빡임 클립은 `Assets/Art/UI/Title/`에 있다.
  - 검증: 컴파일 오류 0건, 화면 스크립트 참조 누락·Missing Script 0건, UI Sprite가 모두 `Assets/Art/UI/` 아래인 것을 확인했다. Play(1920×1080)에서 저장이 있으면 이어하기가 선택돼 시작하고 위아래 이동에 맞춰 밑줄이 하나만 옮겨 갔다. 확인 창은 취소가 먼저 선택되고 좌우로만 오갔으며, 취소는 `UI_Cancel`을 재생하고 창을 닫은 뒤 새 게임으로 돌아왔다. 저장 파일을 잠시 치운 상태에서는 이어하기가 숨겨지고 새 게임이 선택됐다. 모닥불 프레임과 불빛 밝기 변화도 확인했다. 모두 첫 실행에서 통과했고, Console에는 Account API 경고만 있었다. 저장 파일은 복원 후 원본과 같았다.
- [x] 3. HUD: 체력 숫자를 지우고, 체력·스태미나·획득 알림·저장 표시를 새 위치와 외형으로 옮긴다.
  - 코드: `HealthView._hpText`와 `HealthViewModel.HpText`를 지웠다.
  - Sprite: `red`·`green`·`rank_bar_bg`(테두리 12px)·`message_slot_1`(좌우 330px)을 `Assets/Art/UI/Artsystack/`에 복사했다.
  - `HUD`를 화면 전체에 맞추고, 왼쪽 위(58, 32px 안쪽)에 체력 바 500×36과 그 아래 스태미나 바 360×20을 뒀다. 각 바는 어두운 바탕, 채움(`red`·`green`, Filled Horizontal), 금테(`rank_bar_bg`) 순서로 겹친다. `HpText`는 지웠다.
  - 획득 알림은 왼쪽 아래 640×72 띠(`message_slot_1`, 색을 어둡게 곱함)와 왼쪽 정렬 글자(30)다. 저장 표시는 오른쪽 아래 금색 글자(28)다. 기존 화면 스크립트 연결은 그대로다.
  - 검증: 컴파일 오류 0건, 참조 누락·Missing Script 0건을 확인했다. 이어하기로 들어간 Play(1920×1080)에서 피해·회복에 맞춰 체력 바가, 소모·회복에 맞춰 스태미나 바가 변했다. 알림 2개는 왼쪽 아래에 차례로 하나씩 나왔다. 저장 표시는 오른쪽 아래에 나왔다가 사라졌고, 대화 중에는 HUD가 숨겨졌다. 첫 실행에서 알림 글자가 예전 TMP 여백(음수) 때문에 왼쪽 화면 밖으로 밀려, 여백을 0으로 고친 뒤 두 번째 실행에서 통과했다. Console에는 Account API 경고만 있었고, 저장 파일은 바뀌지 않았다.
- [x] 4. 일시정지·장비·대화·엔딩: 버튼을 `MenuButton`으로 바꾸고 같은 판·메뉴 형식으로 배치를 바꾼다. 장비 칸에 픽셀 아이콘을 넣는다.
  - 코드: `EquipmentDefinition`에 아이콘 `_icon`을 추가하고, `EquipmentScreen`이 무기·방어구 칸에 장착 장비의 이름과 아이콘을 넣는다(빈 칸은 아이콘을 끄고 "없음"). `Weapon_01`은 `Assets/Art/UI/Icons/Sword_Rusty`(`Swords` `Icon25`), `Armor_01`은 `Cuirass_Leather`(`Cuirass` `Icon7`)다. 픽셀 아이콘은 Point·무압축, 96px로 표시한다.
  - 일시정지: 화면 가운데 `pop_up` 판(640×520)과 `placeholder` 명판 "일시정지", 메뉴 3개(`MenuButton`). `Background` 자식으로 화면 아래 가운데에 조작 키 안내(↑↓ 선택·Enter 결정·Esc 뒤로)를 둬, 일시정지가 열린 동안만 보인다.
  - 장비: `pop_up` 판(920×560)과 명판 "장비". 왼쪽에 `item_slot` 칸 2개(아이콘, 이름표, 장비 이름), 금색 세로 구분선, 오른쪽에 능력치, 아래에 돌아가기다.
  - 대화: 화면 아래 가운데 3% 안쪽의 1400×220 띠(`message_slot_2`). 띠 위 왼쪽에 화자(금색 36), 띠 안에 대사(34, 왼쪽 위 정렬), 오른쪽 아래에 `Enter_1` 아이콘을 둔다. 글자 상자가 200×50으로 잘못 잡혀 있던 것도 바로잡았다.
  - 엔딩: 판을 빼고 어두운 막(7단계에서 HUD가 비치지 않게 불투명 검정으로 바꿈) 위 가운데에 "클리어"(금색 72), `Line 1`, 메시지(36), Title로(`MenuButton`)를 둔다.
  - 버튼 5개는 이전 `UIButtonSound` 설정을 그대로 옮겼다(장비 돌아가기는 `UI_Cancel`). Play Scene은 이제 예전 팩(`7_UI`) Sprite를 참조하지 않는다.
  - 검증: 컴파일 오류 0건, 화면 스크립트 참조 누락·Missing Script 0건을 확인했다. Play(1920×1080)에서 일시정지는 계속이 선택된 채 열리고 위아래 이동에 맞춰 밑줄이 하나만 옮겨 갔다. 장비 화면은 아이콘·이름·능력치(공격력 보너스 +1, 최대 체력 15)가 맞았고, 빈 칸 처리를 직접 호출해 아이콘이 꺼지고 "없음"이 나오는 것도 확인했다. 돌아가기와 Esc는 한 화면씩 닫으며 장비 버튼으로 선택을 되돌렸고, 마지막 Esc는 게임을 재개했다. 긴 대사는 띠 안에 두 줄로 들어갔고 대화 중 HUD가 숨겨졌다. 엔딩은 Title로가 선택된 채 열렸다. 모두 첫 실행에서 통과했고, Console에는 Account API 경고만 있었으며 저장 파일은 바뀌지 않았다.
- [x] 5. 로딩: `Loading`의 배경·진행 바·글자를 새 배치와 외형으로 바꾼다.
  - `progress_bar_bg`(가로 2727px라 최대 크기 4096)·`progress_bar_top`을 `Assets/Art/UI/Artsystack/`에 복사했다.
  - `Loading` 배경은 불투명 검정이다. 오른쪽 아래(58, 32px 안쪽) `Progress`(360×60)에 "불러오는 중"(30), 진행률 `loadingText`(24, 흐린 색), 6px 진행 바 `loadingBar`를 둔다.
  - Slider는 손잡이 영역을 지우고 조작·색 변화·키 탐색을 껐다. 채움 영역 여백은 0이다. `LoadingUI` 연결과 코드, 즉시 표시하는 흐름은 그대로다.
  - 검증: 참조 누락·Missing Script 0건을 확인했다. Title Play에서 로딩을 직접 켜 0%·42%·100%의 채움과 글자를 확인했다. 이어하기 때 로딩이 켜졌다가 런 시작 뒤 꺼지고 암전이 풀렸으며, 일시정지 Title로 복귀 뒤에도 암전이 풀리고 이어하기가 선택됐다. 모두 첫 실행에서 통과했고, Console에는 Account API 경고만 있었으며 저장 파일은 바뀌지 않았다.
- [x] 6. 보스 체력 바: 교전 시작 이벤트를 분리하고, 체력 바 UI와 등록 연결을 만든다.
  - `DemonSlime.prefab`에 `BossEngagement`·`BossHealthBarSource`를 추가하고, 이름 "데몬 슬라임"을 담은 `DemonSlimeProfile`(`Prefabs/Agent/Boss/DemonSlime/ScriptableObjects/`)을 연결했다.
  - `Play.unity` `HUDCanvas/HUD/BossHealthBar`: 가로 앵커 20~80%, 아래에서 130px(획득 알림 위). 이름(32, 금색)과 24px 바(어두운 바탕, `red` 채움, `rank_bar_bg` 금테)다. 평소 꺼져 있고 `HUD` 아래라 대화 중에도 숨겨진다.
  - 검증: 컴파일 오류 0건, Prefab·Scene 참조를 확인했다. 지금 저장 파일은 보스 처치 기록이 있어 Play 중에만 보스를 다시 켜서 시험했다. 교전 전에는 바가 없었고, Player를 전투 구역에 넣자 "데몬 슬라임"과 가득 찬 바가 나타나며 `Boss_Engage`가 한 번 재생됐다. 획득 알림과 겹치지 않았다. 피해 9(30 중)에 바가 70%로 줄었고, 처치하자 0까지 줄어 약 1초 뒤 사라진 다음 보스 파괴와 엔딩이 이어졌다. Play를 다시 시작해 교전 중 Player가 죽자 리스폰 뒤 바가 사라졌다. 모두 첫 실행에서 통과했고, Console에는 Account API 경고만 있었으며 저장 파일은 바뀌지 않았다. 이름을 `BossProfile`로 옮긴 뒤 다시 교전을 시작해 같은 이름이 나오는 것도 확인했다.
- [x] 7. 전체 확인과 문서 갱신: 아래 검증 기준을 Play로 확인하고 UI 진행 현황을 갱신한다.
  - 정리: 엔딩 `Background`를 불투명 검정으로 바꿔 뒤의 HUD가 비치지 않게 했다. TMP Settings의 한글 줄바꿈 규칙을 켜 대사가 단어 중간에서 끊기지 않는다.
  - 정적 점검: Title·Play Scene의 의존 에셋에 `7_UI` 팩 원본이 없고, UI Image Sprite는 모두 `Assets/Art/UI/` 아래다(Overlay 암전·피격 깜빡임·일시정지 막은 Unity 기본 Sprite 단색). Missing Script·Missing Sprite 0건이고 TMP 글자 33개가 모두 `NotoSansKR-Regular SDF`다.
  - 1920×1080 한 번의 Play 흐름: Title은 이어하기가 선택된 채 열리고 이동에 맞춰 밑줄이 하나만 옮겨 갔다. 새 게임 확인 창은 취소가 먼저 선택되고 `UI_Cancel` 뒤 새 게임으로 선택이 돌아왔다. 이어하기 → 런에서 체력·스태미나 바, 획득 알림·저장 표시, 대화(HUD 숨김·시간 정지, 긴 대사 3줄이 띄어쓰기에서 줄바꿈), 일시정지(계속 선택·조작 키 안내) → 장비(아이콘 96px Point·이름·능력치) → 돌아가기(장비 버튼 선택) → Esc 복귀가 맞았다. 보스 교전에 이름·바가 나타나 피해에 맞게 줄고, 처치 뒤 사라지고 엔딩(Title로 선택, 입력 차단)이 열렸다. Title로 돌아가자 로딩 진행 값이 0→1로 바뀐 뒤 꺼지고 이어하기가 선택됐다. 로딩은 1초 안에 끝나 진행 바가 0%에서 100%로 바로 넘어간다.
  - 1280×720(Game 창 해상도를 잠시 바꿈): Title·확인 창·로딩(42%)·HUD와 보스 바·알림·대화·일시정지·장비·엔딩이 모두 화면 안에 있고 겹치지 않았다. 픽셀 아이콘은 64px(원본의 2배)로 선명했다. 저장 표시는 1.5초 표시가 캡처 전에 끝나 이 해상도에서는 찍히지 않았다.
  - 모두 첫 실행에서 통과했고, Console에는 Account API 경고만 있었으며 저장 파일은 바뀌지 않았다.

## 검증 기준

- 컴파일 오류가 없고, Console에 새 오류나 참조 누락 경고가 없다. Missing Sprite가 없다.
- UI가 참조하는 Sprite가 모두 `Assets/Art/UI/` 아래에 있고, Artsystack 팩 원본을 참조하지 않는다.
- 1920×1080과 1280×720에서 모든 화면의 요소가 화면 안에 있고 서로 겹치지 않는다. 보스 체력 바와 획득 알림도 겹치지 않는다. 픽셀 아이콘이 흐리거나 찌그러지지 않는다.
- Title·일시정지·장비·확인 창·엔딩을 방향키·Enter만으로 조작할 수 있고, 첫 버튼이 선택된 상태로 열린다. 선택 표시는 선택된 버튼 하나에만 보이고, 화면을 오간 뒤에도 남지 않는다. 새 게임 확인 창에서 `Deny`는 `UI_Cancel`을 재생한다.
- Title에서 게임을 시작하거나 Title로 돌아갈 때 로딩 화면이 새 외형으로 나타나고, 진행 바와 진행률이 0%에서 100%까지 채워진 뒤 사라진다.
- 체력·스태미나 바가 피해·회복·소모에 맞게 변하고, 획득 알림과 저장 표시가 새 위치에 나타난다.
- 보스 교전 시작에 이름과 체력 바가 나타나 피해에 맞게 줄고, 보스 사망 시 사라진다. 등장 효과음은 지금처럼 한 번만 재생된다.
- 대화 중 HUD 숨김, 일시정지 조건, 엔딩 입력 차단 등 기존 동작이 그대로다.
- Play 테스트 전 `save.json`을 백업하고, 끝난 뒤 복원해 원본과 같은지 확인한다.

## 확인 사항

- 새 기능 범위: 지역 이름 표시와 상호작용 안내는 4주 차 7단계 플레이테스트에서 필요한지 보고 정한다.
- Title 기사: 지금은 SPUM 캐릭터가 기본 대기 동작으로 서 있다. 앉은 자세(`Legacy` `0_Sit`)나 쓰러진 자세로 바꿀지는 4주 차 5단계 SPUM 점검 뒤 정한다.
- 게임 제목은 최종 이름이 정해지면 Title 문구와 빌드 제품 이름(4주 차 8단계)에 함께 반영한다.
