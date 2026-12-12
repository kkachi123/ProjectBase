# UI 디자인 수정 계획

## 목표

"미지의 장소에서 깨어나 왕좌를 찾아 떠나는 기사" 컨셉에 맞춰 Title·HUD·일시정지·장비·대화·엔딩 화면의 배치와 외형을 어둡고 무게감 있는 분위기로 바꾼다. 평소 HUD는 체력·스태미나만 보이고, 나머지 정보는 사건이 있을 때만 잠깐 띄운다. [교체와 마감 계획](../../GameDesign/Work/Replacement_Polish_Week4_Plan.md) 4단계다.

## 디자인 기준

- 외형: `@tempAssets/7_UI/Artsystack - Fantasy RPG GUI`(어두운 갈색 판, 금색 테두리) 하나로 통일한다. 아이콘은 `@tempAssets/7_UI/RPG Icons Pixel Art`(32×32)를 쓴다. 다른 UI 팩은 섞지 않는다.
- 에셋 참조: Artsystack은 `Resources/` 안에 있어 팩 전체가 빌드에 들어간다. 쓰는 Sprite만 `Assets/Art/UI/`로 복사해 참조하고, 팩 원본을 직접 참조하지 않는다.
- 픽셀 아이콘: 어두운 칸 안에 정수 배율(×3, 96px)·Point 필터로 넣는다.
- 메뉴: 버튼 상자 없이 글자만 둔다. 평소 흰 글자, 선택 항목은 금색 글자와 글자 아래 `selected_line`(금색 밑줄과 마름모)을 표시한다. Title·일시정지·엔딩·확인 창이 같은 형식을 쓴다.
- 여백: HUD는 화면 가장자리에서 3% 안쪽에 둔다. Canvas Scaler 기준 해상도는 지금 설정(1920×1080, Scale With Screen Size)을 유지한다.
- 글꼴: `NotoSansKR-Regular SDF`.
- 조작: 첫 버튼 선택, 방향키·Enter 조작, 확인 창 명시 탐색 등 [UI 진행 현황](../UI_Progress.md)의 화면 추가 규칙을 그대로 지킨다.

## 사용 에셋

경로는 `Artsystack - Fantasy RPG GUI/Resources/Sprites/components/` 기준이다.

| 용도 | 파일 |
| --- | --- |
| 메뉴 선택 표시 | `selected_line.png` |
| Title 제목 아래 선 | `Line 1.png` |
| 확인 창·일시정지 판 | `pop_up.png`(9-slice), 제목 명판 `placeholder.png`(가로 9-slice) |
| 장비 칸·설명 | `item_slot.png`, `item_selected_slot.png`, `description_box_01~05.png` 중 하나 |
| 장비 아이콘 | `RPG Icons Pixel Art`의 `Swords`·`Cuirass` |
| 조작 키 안내 | `Sprites/controller icons/keyboard_mouse/`의 `Esc`·`Enter`·`E`·방향키 |
| 획득 알림·대화 띠 | `message_slot_1.png`·`message_slot_2.png`(색을 어둡게 곱함) |
| 체력·스태미나 바 | 채움 `red.png`·`green.png`, 바탕 `progress_bar_bg.png` 또는 `rank_bar_bg.png` |
| 보스 체력 바 | `exp_bar_bg.png`·`exp_bar_top.png` 또는 `red.png` |

후보가 둘 이상인 항목은 해당 단계에서 화면에 놓아 보고 고른다.

## 화면 배치

| 화면 | 배치 |
| --- | --- |
| Title | 오른쪽(가로 55~90%)에 어두운 숲 배경과 모닥불 옆 기사 장면을 두고 불빛 깜빡임·불씨를 반복한다. 왼쪽 절반을 어둡게 하고 위쪽 1/3에 제목 `Find The Throne`(임시)과 아래 선, 그 아래 메뉴(이어하기·새 게임·종료), 왼쪽 아래 버전을 둔다. 새 게임 확인 창은 중앙의 금테 판이다. |
| HUD | 왼쪽 위에 체력 바(숫자 없음), 그 아래 더 짧고 얇은 스태미나 바를 둔다. 획득 알림은 왼쪽 아래에서 위로 쌓이고, 저장 표시는 오른쪽 아래에 작게 둔다. |
| 보스전 | 하단 중앙에 화면 폭 60%의 보스 체력 바, 그 위 왼쪽 정렬로 보스 이름을 둔다. 교전이 시작되면 나타나고 보스가 죽으면 사라진다. |
| 일시정지 | 게임 화면을 어둡게 덮고 제목과 메뉴(계속·장비·Title로), 하단 중앙에 조작 키 안내를 둔다. |
| 장비 | 왼쪽에 무기·방어구 칸(픽셀 아이콘), 오른쪽에 선택 항목 설명과 능력치(공격력 보너스·최대 체력), 하단에 조작 키 안내를 둔다. |
| 대화 | 하단 중앙 띠에 대사, 띠 위 왼쪽에 화자 이름, 띠 오른쪽 아래에 진행 표시를 둔다. |
| 엔딩 | 어두운 화면 중앙에 문구, 아래에 Title로 메뉴를 둔다. |

## 변경 범위

- `Assets/Art/UI/`: 사용 에셋을 복사한 Sprite. 판은 9-slice 테두리, 픽셀 아이콘은 Point·무압축으로 Import한다.
- `UISelectionMarker`(신규, `Scripts/Managers/UIManager/`): 버튼이 선택된 동안 표시 오브젝트(`selected_line`)를 켠다. 선택 해제와 비활성화(`OnDisable`) 때 끄고, 다시 켜질 때 자신이 선택돼 있으면 켠다. 화면이 꺼진 동안에는 선택 해제 알림을 받지 못하므로 비활성화 처리가 필요하다.
- `Assets/Prefabs/UI/MenuButton.prefab`(신규): 루트에 Button(Color Tint 대상은 글자: 평소 흰색, 선택·마우스 올림 금색), `UIButtonSound`(`UI_Move`·`UI_Confirm`), `UISelectionMarker`. 자식 `Label`(TMP, 가운데 정렬)과 그 아래 `Marker`(`selected_line`). 기존 버튼 10개는 2·4단계에서 이 Prefab으로 바꾸고, 각 화면 스크립트의 `Button` 필드와 확인 창 명시 탐색을 다시 연결한다.
- `Assets/Scenes/Build/Title.unity` `TitleCanvas`: 제목·메뉴·확인 창 배치와 외형, 배경 장면 추가. 장면은 Canvas 밖 `TitleScene` 루트에 두고, 기사는 교체가 쉽도록 SPUM 캐릭터 Prefab 하나, 모닥불은 `@tempAssets/5_Effect/pvfx-foundry-thirteen-spritesheets`의 `campfire`·`campfire-sparks`로 구성한다. 확인 창 `Deny` 버튼의 `UIButtonSound` `_confirmSound`는 `UI_Cancel`이다.
- `Assets/Scenes/Build/Play.unity` `UIRoot`: `HUDCanvas`·`NotificationCanvas`·`PauseCanvas`·`DialogueCanvas`·`EndingCanvas`의 배치와 외형. 기존 화면 스크립트의 참조 연결은 유지한다.
- 체력 숫자 삭제: `HUDCanvas`의 `HpText` 오브젝트, `HealthView._hpText`, `HealthViewModel.HpText`를 지운다. `HealthView`는 체력 비율로 바를 채우는 일만 한다.
- 보스 체력 바(새 기능)
  - 바 표시는 `HealthView`·`HealthViewModel`을 재사용한다.
  - 보스 체력 표시 클래스: 등록된 보스의 `Health`를 바에 연결하고, 교전 시작에 보이고 사망에 숨긴다.
  - 보스는 맵 Scene, UI는 Play Scene에 있어 Inspector로 이을 수 없다. 보스가 교전 시작 때 UI에 자신의 `Health`와 이름을 등록한다.
  - 교전 시작 판정(첫 State 전환)은 지금 `BossEngageSoundEmitter` 안에 있다. 이 판정을 보스 쪽 한 곳의 교전 시작 이벤트로 옮기고, 효과음과 체력 바 등록이 같이 구독한다.
  - 보스 이름은 보스 Prefab에서 Inspector로 지정한다.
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
- [ ] 3. HUD: 체력 숫자를 지우고, 체력·스태미나·획득 알림·저장 표시를 새 위치와 외형으로 옮긴다.
- [ ] 4. 일시정지·장비·대화·엔딩: 버튼을 `MenuButton`으로 바꾸고 같은 판·메뉴 형식으로 배치를 바꾼다. 장비 칸에 픽셀 아이콘을 넣는다.
- [ ] 5. 보스 체력 바: 교전 시작 이벤트를 분리하고, 체력 바 UI와 등록 연결을 만든다.
- [ ] 6. 전체 확인과 문서 갱신: 아래 검증 기준을 Play로 확인하고 UI 진행 현황을 갱신한다.

## 검증 기준

- 컴파일 오류가 없고, Console에 새 오류나 참조 누락 경고가 없다. Missing Sprite가 없다.
- UI가 참조하는 Sprite가 모두 `Assets/Art/UI/` 아래에 있고, Artsystack 팩 원본을 참조하지 않는다.
- 1920×1080과 1280×720에서 모든 화면의 요소가 화면 안에 있고 서로 겹치지 않는다. 보스 체력 바와 획득 알림도 겹치지 않는다. 픽셀 아이콘이 흐리거나 찌그러지지 않는다.
- Title·일시정지·장비·확인 창·엔딩을 방향키·Enter만으로 조작할 수 있고, 첫 버튼이 선택된 상태로 열린다. 선택 표시는 선택된 버튼 하나에만 보이고, 화면을 오간 뒤에도 남지 않는다. 새 게임 확인 창에서 `Deny`는 `UI_Cancel`을 재생한다.
- 체력·스태미나 바가 피해·회복·소모에 맞게 변하고, 획득 알림과 저장 표시가 새 위치에 나타난다.
- 보스 교전 시작에 이름과 체력 바가 나타나 피해에 맞게 줄고, 보스 사망 시 사라진다. 등장 효과음은 지금처럼 한 번만 재생된다.
- 대화 중 HUD 숨김, 일시정지 조건, 엔딩 입력 차단 등 기존 동작이 그대로다.
- Play 테스트 전 `save.json`을 백업하고, 끝난 뒤 복원해 원본과 같은지 확인한다.

## 확인 사항

- 새 기능 범위: 지역 이름 표시와 상호작용 안내를 추가할지 정한다.
- 일시정지 배치: 왼쪽 정렬 메뉴와 화면 중앙 금테 판(`pop_up`) 안의 메뉴 중 하나를 4단계 시작 때 정한다.
- Title 기사: 지금은 SPUM 캐릭터가 기본 대기 동작으로 서 있다. 앉은 자세(`Legacy` `0_Sit`)나 쓰러진 자세로 바꿀지는 4주 차 5단계 SPUM 점검 뒤 정한다.
- 게임 제목은 최종 이름이 정해지면 Title 문구와 빌드 제품 이름(4주 차 8단계)에 함께 반영한다.
