# 기능 완성 3주 차 결과

## 작업 의도

기획서 4절 MVP의 남은 기능을 모두 넣어, 그레이박스 지역을 최종 구성의 UI·사운드·타격감으로 처음부터 엔딩까지 플레이할 수 있게 했다. 대상은 기본 장비(공격력·최대 체력)와 장비 화면, 새 UI(Title·HUD·일시정지·장비·엔딩, 키보드 조작), 타격감(히트 스톱·화면 흔들림·피격 깜빡임), 사운드 재생 구조다. 최종 그래픽·사운드 교체는 4주 차에 한다.

## 작업 전후

변경 전 기준은 `7d436462a`다.

| 범위 | 변경 전 | 변경 후 |
| --- | --- | --- |
| 장비 | `TestPlayerManager`의 메모리 인벤토리·장비와 `ItemData`·`ItemPickup`이 있었다. 저장·Player 수치와 연결돼 있지 않았다. | `EquipmentDefinition`(Id·슬롯·표시 이름·공격력·최대 체력 보너스)과 `EquipmentCatalog`를 만들었다. 장착 장비 Id는 월드 상태에 저장하고(데이터 버전 3), `EquipmentPickup`이 획득 즉시 장착한다. `PlayerEquipmentApplier`가 `Health` 최대치와 Player 근접 피해 보정값에 반영한다. 기존 인벤토리·장비·아이템 코드 13개와 데이터 48개를 삭제했다. |
| 사운드 | 재생 코드와 AudioSource가 없었다. | 재생 지점은 `SoundCue`(클립 목록·음량)를 참조하고 상주 `SoundManager`가 효과음(AudioSource 8개 순환)과 배경음(2개 교차 전환)을 재생한다. 맵별 배경음은 `SceneBgm`, Player 효과음은 `PlayerSoundEmitter`가 맡는다. 클립은 임시 생성음이다. |
| 타격감 | `AgentDamageFlash`가 Demon Slime에만 있었다. 히트 스톱·화면 흔들림이 없었다. | `HitStopService`(적중 시 배속 낮춤), `CameraShake`(추적 뒤 오프셋 추가), `PlayerHitFeedback`, 보스 착지 흔들림을 추가했다. 수치는 `HitFeedbackSettings`에 있다. 깜빡임을 Player와 몬스터 3종에 붙였다. |
| 게임 안 UI | HUD 버튼으로 여는 탭 메뉴(인벤토리·장비·지도·설정)와 미니맵이 있었고 Esc 입력은 없었다. | 탭 메뉴·미니맵·`UIHUD`를 지웠다. Esc로 여는 일시정지(계속·장비·Title로)와 장비 화면, HUD 체력 숫자, 획득 알림, "저장됨" 표시를 추가했다. 모두 방향키·Enter로 조작한다. |
| Title·엔딩 | Title은 그림 버튼 4개(옵션 포함)였다. 엔딩은 대화창에 `GameClear.asset`을 띄운 뒤 Title로 돌아갔다. | Title을 기본 버튼 3개(이어하기·새 게임·종료)와 키보드 조작 확인창으로 다시 만들었다. 보스 처치 뒤 `EndingScreen`(클리어 문구, Title로 버튼, 엔딩 배경음)을 띄운다. |

### 구성

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `EquipmentDefinition`·`EquipmentCatalog` | `Progression/Equipment` | 장비 수치 데이터와 Id 조회. 무기 `Weapon_01`(녹슨 검, 공격력 +1), 방어구 `Armor_01`(가죽 갑옷, 최대 체력 +5) |
| `EquipmentPickup` | `Progression/Pickup` | `OneTimePickup` 구현. 획득 시 `World.Equip` 후 알림 문구를 보낸다. 맵 2 언덕 위, 맵 4 높은 발판 위에 배치 |
| `PlayerEquipmentApplier` | `Progression/Equipment` | Player Prefab. 시작과 `World.Changed` 때 장착 장비 수치를 반영하며 같은 보너스를 두 번 더하지 않는다 |
| `ProgressNotifications` | `Progression` | 획득 지점의 알림 문구를 HUD 알림으로 전달(`Managers.Notifications`) |
| `SoundCue`·`SoundManager`·`SceneBgm` | `Managers/SoundManager` | Cue 데이터, 배경음·효과음 재생과 채널 음량(`SetVolume`), Scene 시작 배경음 |
| `PlayerSoundEmitter` | `FSM/Player/Handler` | 점프·Dash(`AgentController.StateChanged`), 휘두르기·적중(`AgentMeleeHitHandler2D.Performed`·`HitLanded`), 피격·사망(`Health`) |
| `HitStopService`·`HitFeedbackSettings` | `Managers/HitFeedback` | 히트 스톱 실행과 타격감 수치. 끝날 때 배속이 자신이 설정한 값일 때만 1로 되돌린다 |
| `CameraShake` | `Managers/CameraManager` | `CameraFollow2D` 뒤(실행 순서 100)에 줄어드는 오프셋을 더한다. 요청은 `CameraManager.Shake` |
| `PlayerHitFeedback` | `FSM/Player/Handler` | 적중 시 히트 스톱, 사망이 아닌 피격 시 화면 흔들림 |
| `PauseController`·`PauseScreen`·`EquipmentScreen` | `Managers/UIManager/InGameUI/Pause` | Esc 입력과 열 수 있는 조건, 일시정지 버튼, 장착 장비와 실제 적용 수치 표시 |
| `UISaveIndicator` | `Managers/UIManager/InGameUI/HUD` | `SaveService.Saved` 때 "저장됨" 표시 |
| `EndingScreen` | `Managers/UIManager/InGameUI` | 입력 차단, 엔딩 배경음, Title로 버튼 |
| `TitleScreen`·`ConfirmPopup`·`UIButtonSound` | `Managers/UIManager` | Title 버튼과 첫 선택, 덮어쓰기 확인, 버튼 선택·결정 효과음 |

새 장비는 `EquipmentDefinition` 에셋을 만들어 카탈로그에 넣고 `EquipmentPickup`을 배치하면 된다. 새 소리는 `SoundCue`를 만들어 재생 지점에 연결한다. 최종 클립은 Cue의 클립만 바꾼다.

## 개선 효과

- **기획서 MVP 기능이 모두 들어갔다.** 진행·장비·저장·UI·사운드·타격감이 연결돼, 4주 차에는 에셋 교체와 다듬기만 남는다.
- **장비가 진행 기록과 같은 방식으로 저장된다.** 획득은 1회성 기록과 장착을 함께 남기고, 리스폰·맵 재진입·이어하기 후에도 수치가 유지된다.
- **소리 교체가 에셋 작업으로 끝난다.** 재생 코드는 Cue만 참조하므로 최종 클립을 넣을 때 코드를 고치지 않는다.
- **타격감이 일시정지·Scene 전환과 충돌하지 않는다.** 히트 스톱은 다른 기능이 바꾼 배속을 덮어쓰지 않고, 흔들림은 카메라 경계 계산을 바꾸지 않는다.
- **키보드만으로 플레이할 수 있다.** Title부터 일시정지·장비·엔딩까지 마우스가 필요 없다.

## 검증 결과

2026-12-10에 Unity CLI Play, Input System 가상 키 입력, 위치 이동으로 단계마다 확인했다. 단계마다 컴파일·Console 오류는 0건이었고, 검증 후 저장 파일은 매번 삭제했다.

| 범위 | 관찰한 결과 |
| --- | --- |
| **장비** | 무기 획득 전 Goblin에 주는 피해 1, 획득 후 2였다. Goblin이 Player에게 주는 피해는 전후 모두 2였다. 방어구 획득 시 체력이 4/10에서 9/15가 됐다. 리스폰·맵 재진입·이어하기 후에도 15/15·보정 1이 유지됐고 지점은 다시 나타나지 않았다. 버전 2 저장은 저장 없음으로 처리됐다. |
| **사운드** | 맵 이동에 따라 Title·숲·사당·보스전 곡으로 바뀌었고 같은 곡이면 다시 전환하지 않았다. 각 재생 지점에서 해당 Cue가 재생됐다. 빈 곳 공격은 휘두르기만, 적중하면 적중음도 났다. 채널 음량 값이 곱해져 적용됐다. |
| **타격감** | 적중 시 배속이 0.05로 낮아졌다가 1로 돌아왔다. 히트 스톱 중 배속을 0으로 바꾸면 끝난 뒤에도 0이었다. Player 피격과 보스 착지에서 흔들림이 생겼고, 끝나면 추적 위치와의 차이가 0이었다. 피격 시 Agent 색이 바뀌었다가 돌아왔다. |
| **게임 안 UI** | Esc로 열고 닫혔고 배속·입력이 멈췄다가 풀렸다. 장비 화면이 장비 전후 값을 맞게 보였다. 대화·맵 이동 중에는 열리지 않았다. 체력 숫자·바가 실제 값과 같았고 알림과 "저장됨"이 떴다가 사라졌다. Title로 이동 후 이어하기·새 게임이 정상 동작했다. |
| **Title·엔딩** | 저장이 없으면 이어하기가 숨겨졌다. 보스 처치 후 엔딩 화면이 입력 차단·엔딩 배경음과 함께 떴고 Esc로 일시정지가 열리지 않았다. Title로 돌아가 이어하기하면 보스 없는 보스방에서 시작했다. 확인창의 취소·확인과 종료 버튼이 동작했다. |
| **통과 플레이** | 사용자가 새 게임부터 엔딩까지 막힘 없이 통과했다. 약 5분이 걸렸고 거슬리는 점은 없었다. |

검증 중 발견해 고친 문제는 다음과 같다.

- 확인창에서 ←를 누르면 확인창 뒤 Title 버튼이 선택됐다. 자동 탐색이 가장 가까운 버튼을 골랐기 때문이며, 확인·취소 버튼의 탐색을 서로만 오가도록 명시 지정했다.
- 획득 알림 코드 수정이 줄바꿈 형식이 섞인 파일에서 적용되지 않아, 파일 형식에 맞춰 다시 적용했다.

## 남은 작업

- **분량:** 제작자 통과 시간 약 5분은 목표 15~20분보다 짧다. 4주 차 플레이테스트에서 처음 하는 플레이어의 시간을 잰 뒤 대응을 정한다.
- **최종 에셋:** 사운드 클립은 모두 임시 생성음(배경음은 무음)이다. 발걸음·착지·몬스터·보스·함정·UI 취소 소리는 아직 연결하지 않았다. 4주 차 교체 때 한다.
- **음량 조절 화면·스토리 아이템:** 다듬기 기간에 만든다. 음량 값은 `SoundManager.SetVolume`으로 이미 적용할 수 있다.
