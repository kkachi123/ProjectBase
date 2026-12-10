# 기능 완성 계획 (3주 차)

## 목표

기획서 4절 MVP의 남은 기능을 모두 넣는다. 대상은 기본 장비(공격력·최대 체력)와 장비 화면, 새 UI(Title·HUD·일시정지·장비·대화·엔딩, 키보드 조작), 타격감(히트 스톱·화면 흔들림·피격 깜빡임), 사운드 재생 구조다. 주차가 끝나면 그레이박스 지역을 새 UI로 처음부터 엔딩까지 통과하고 플레이 시간을 잰다.

## 현재 구조

- **장비·아이템:** `TestPlayerManager`의 `InventorySystem`·`PlayerEquipment`(메모리 목록)와 `ItemData`·`ItemPickup`이 있다. 저장·Player 수치와는 연결돼 있지 않다. `ItemPickup`과 장비 Prefab은 `InGame.unity`에만 배치돼 있다.
- **UI:** `Play.unity`에 기존 HUD(`HealthView`·`StaminaView`), 대화(`UIDialogueController`), 알림(`UINotificationController`), 탭 메뉴(`UIMenuTabController`: 인벤토리·장비·지도·설정)가 있다. 메뉴는 HUD 버튼으로만 열리고 Esc 입력은 없다. Title은 `TitleScreen`·`ConfirmPopup`이다. 엔딩은 `EndRun`이 대화창에 `GameClear.asset`을 띄운 뒤 Title로 돌아간다.
- **타격감:** `AgentDamageFlash`(피격 색 깜빡임)가 Demon Slime에만 붙어 있다. 히트 스톱과 화면 흔들림은 없다. 일시정지는 `GameManager`가 `Time.timeScale`을 0으로 바꿔 처리한다.
- **사운드:** 재생 코드와 AudioSource가 없다.
- **피해 계산:** Player 근접 공격은 `AgentMeleeHitHandler2D.PerformAttack`이 공격 데이터의 `damage`(콤보 1·2·1, 공중 1)를 그대로 쓴다. 이 Handler는 몬스터도 쓴다. 체력은 `AgentController.Awake`에서 `StatData.maxHealth`(Player 10)로 초기화한다.

## 설계 결정

- **장비 데이터:** `EquipmentDefinition` 에셋은 Id·슬롯·표시 이름·공격력 보너스·최대 체력 보너스만 담는다. 불러오기 때 Id로 정의를 찾을 수 있도록 `EquipmentCatalog` 에셋이 정의 목록을 가진다.
- **장비 상태:** 장착 장비 Id를 월드 상태에 슬롯별로 보관하고 저장한다. 데이터 버전은 3으로 올린다. 획득 지점은 `OneTimePickup` 구현(`EquipmentPickup`)으로 만들어 1회성 기록과 장착을 함께 남긴다. 교체가 없으므로 획득하면 바로 장착한다.
- **장비 적용:** Player에 붙는 적용 컴포넌트가 월드 상태를 구독해 장비 수치를 반영한다. 최대 체력은 `Health`에 최대치 변경 기능(늘어난 만큼 현재 체력도 채움)을 추가해 반영한다. 공격력은 Player의 `AgentMeleeHitHandler2D`에 피해 보정값을 두어 더한다. 몬스터는 보정값 0으로 동작이 바뀌지 않는다.
- **기존 기능 정리:** 새 장비로 대체되는 기존 인벤토리·장비·아이템 코드·데이터·Prefab과 기존 탭 메뉴(인벤토리·장비·지도·설정)를 삭제하고, `InGame`·`InGameChunk`의 깨진 참조도 정리한다. 스토리 아이템은 다듬기 기간에 새로 만든다.
- **장비 배치와 수치:** 무기는 맵 2 언덕 위(x 39)에 두고 공격력 +1(콤보 1·2·1 → 2·3·2), 방어구는 맵 4 높은 발판(x 19.5, 높이 4) 위에 두고 최대 체력 +5(10 → 15)다.
- **화면 구성:** uGUI와 `NotoSansKR-Regular SDF`로 다시 만들고, 기본 패널·버튼만 쓴다. 화면 전환은 기존 `UIScreen`·`UIScreenNavigator`를 쓴다. 각 화면은 열릴 때 첫 버튼을 선택해 방향키·Enter만으로 조작한다.
- **일시정지:** Esc 액션은 Player 입력이 아니라 `PauseController`가 직접 가진다. Player 입력은 일시정지 중 막혀 Esc로 닫을 수 없고 리스폰마다 새로 만들어지기 때문이다(대화창의 Enter 액션과 같은 방식). 일시정지 화면은 계속·장비·Title로를 가진다. Title로는 Run 정리(`ClearRun`) 후 이동하며 따로 저장하지 않는다.
- **알림:** 능력 해금·장비 획득 때 HUD에 짧은 알림을 띄운다. 월드 상태의 `Changed`는 내용을 전달하지 않으므로 획득 지점이 알림 문구를 알린다. 저장은 획득 한 번에 연속 2회 일어나므로 알림 큐에 넣지 않고, `SaveService`의 저장 완료 이벤트로 오른쪽 아래 "저장됨" 표시를 잠깐 보여준다(연속 저장은 표시 시간을 다시 센다).
- **엔딩:** `EndRun` 뒤 대화창 메시지 대신 엔딩 화면(처치 메시지, Title로 버튼)을 띄운다.
- **히트 스톱:** 상주 서비스가 짧은 시간 `Time.timeScale`을 낮췄다가 되돌린다. 일시정지 중이면 실행하지 않고, 되돌릴 때 일시정지 상태를 덮어쓰지 않는다.
- **화면 흔들림:** 카메라 추적이 끝난 뒤 위치 오프셋만 더하는 컴포넌트로 처리한다. 경계 제한과 순간 이동 계산은 바꾸지 않는다.
- **타격감 연결:** Player 근접 공격 적중은 히트 스톱, Player 피격은 화면 흔들림·깜빡임, 보스 강공격 착지는 화면 흔들림이다. 수치는 타격감 설정 에셋에 둔다. 적중음·피격음은 2단계의 `PlayerSoundEmitter`가 맡는다. 피격 깜빡임은 기존 `AgentDamageFlash`를 Player와 몬스터 3종 Prefab에도 붙인다.
- **사운드 구조:** 재생 지점은 `SoundCue` 에셋(클립 목록·음량)을 참조한다. 최종 클립은 에셋의 클립만 바꿔 끼운다. 상주 `SoundManager`가 배경음 채널(교차 전환)과 효과음 채널을 가진다. AudioMixer는 그룹·노출 값을 공개 API로 만들 수 없어 쓰지 않고, `SoundManager`가 전체·배경음·효과음 채널 음량을 곱해 적용한다(`SetVolume`). 음량 조절 화면은 다듬기 기간에 만든다.
- **임시 사운드:** 효과음은 높이·길이로 구분한 짧은 생성음, 배경음은 무음 클립으로 둔다. 생성은 Unity CLI로 한 번 실행하고 생성 코드는 프로젝트에 남기지 않는다. 클립은 `Assets/Audio/Placeholder/`에 두고, 4주 차에 `SoundCue`의 클립을 교체한 뒤 폴더째 삭제한다. 이번 주에 연결하는 재생 지점은 변경 범위의 표와 같다.

## 변경 범위

### 코드

| 대상 | 종류 | 역할·변경 |
| --- | --- | --- |
| `EquipmentDefinition` | 신규 SO | 장비 Id·슬롯·표시 이름·공격력·최대 체력 보너스 |
| `EquipmentCatalog` | 신규 SO | Id로 장비 정의 조회 |
| `WorldState`·`WorldStateData` | 수정 | 슬롯별 장착 장비 Id 보관·저장, 데이터 버전 3 |
| `EquipmentPickup` | 신규, `OneTimePickup` 구현 | 획득 시 장착 기록과 알림 문구 전달 |
| `PlayerEquipmentApplier` | 신규 | 장착 장비 수치를 Player 최대 체력과 근접 피해 보정값에 반영 |
| `Health` | 수정 | 최대 체력 변경 기능 |
| `AgentMeleeHitHandler2D` | 수정 | 피해 보정값, 적중 이벤트 |
| `ProgressNotifications` | 신규 | 획득 지점의 알림 문구 전달 |
| `SaveService` | 수정 | 저장 완료 이벤트 |
| `UISaveIndicator` | 신규 | 저장 완료 시 저장 표시 |
| `PauseController` | 신규 | Esc 입력, 일시정지 열기·닫기, 화면 스택 |
| `UIButtonSound` | 신규 | 버튼 선택·결정 효과음 |
| `HitStopService` | 신규 | 히트 스톱 실행, 일시정지 상태 보존 |
| `CameraShake` | 신규 | 카메라 위치에 흔들림 오프셋 추가 |
| `HitFeedbackSettings` | 신규 SO | 히트 스톱 시간·흔들림 세기와 시간 |
| `PlayerHitFeedback` | 신규 | Player 적중·피격을 히트 스톱·흔들림으로 연결 |
| `SoundCue` | 신규 SO | 클립 목록·음량 |
| `SoundManager` | 신규 | 배경음·효과음 재생, 채널 음량 설정 |
| `SceneBgm` | 신규 | Scene 시작 시 배경음 재생 |
| `PlayerSoundEmitter` | 신규 | Player 상태 진입·공격·적중·피격·사망 효과음 |
| UI 화면(`HUDScreen`·`PauseScreen`·`EquipmentScreen`·`EndingScreen`, Title 재구성) | 신규·교체 | 화면별 표시와 버튼 처리. 체력·스태미나 표시는 기존 ViewModel을 재사용할 수 있으면 쓴다 |
| 기존 `InventorySystem`·`PlayerEquipment`·`ItemData`·`ItemPickup`·탭 메뉴 화면 | 삭제 | 새 장비·UI로 대체 |

### 에셋·Scene

| 대상 | 내용 |
| --- | --- |
| 장비 에셋 | `@Data/Equipment/`에 무기·방어구 정의와 카탈로그 |
| `EquipmentPickup.prefab` | 기본 도형 획득 지점(`MapObject` 정렬). 맵 2·4에 배치 |
| 타격감·사운드 에셋 | `HitFeedbackSettings`, `SoundCue` 에셋, 임시 클립(`Audio/Placeholder/`) |
| `Play.unity`·`Title.unity` | 기존 UI 오브젝트를 새 화면으로 교체, `SoundManager`·`HitStopService` 등록 |
| Agent Prefab | Player·Goblin·Skeleton·FlyingEye Visual에 `AgentDamageFlash` 추가 |
| 기존 아이템·장비 데이터와 Prefab | `@Data/Equip`·`Prefabs/Item` 삭제. `InGame`·`InGameChunk`의 관련 참조 정리 |

### 이번 주 사운드 재생 지점

| 분류 | 재생 지점 |
| --- | --- |
| 배경음 | Title, 숲(맵 1~3·5), 동굴 사당(4), 보스전, 엔딩 |
| Player | 점프, Dash, 공격 휘두르기, 적중, 피격, 사망 |
| 월드 | 체크포인트, 문 이동, 능력·장비 획득 |
| UI | 선택 이동, 결정, 일시정지 |

발걸음·착지·몬스터별 소리·함정 소리는 클립을 구한 뒤 4주 차 교체 때 연결한다.

## 핵심 단계

- [x] 1. 장비와 기존 기능 정리: 장비 정의·카탈로그, 월드 상태 장비 저장(버전 3), `EquipmentPickup`, `PlayerEquipmentApplier`, `Health` 최대치 변경, 피해 보정값을 만들고 무기·방어구를 맵에 배치한다. 기존 인벤토리·장비·아이템 코드와 데이터를 삭제한다. 결과: 획득하면 공격력·최대 체력이 오르고 리스폰·이어하기 후에도 유지된다.
  - 장비 정의는 `@Data/Equipment/`의 `Weapon_01`(녹슨 검, 공격력 +1)·`Armor_01`(가죽 갑옷, 최대 체력 +5)이고 `EquipmentCatalog`가 둘을 가진다. 월드 상태는 장착 장비 Id 목록을 보관하고 저장 데이터 버전은 3이다.
  - `EquipmentPickup.prefab`은 `AbilityPickup`과 같은 구성(닿으면 획득)이다. 무기는 `Map_02_Forest` 언덕 위 (39.5, 3), 방어구는 `Map_04_Shrine` 높은 발판 위 (19.5, 6)에 두고 Id는 `WeaponPickup`·`ArmorPickup`이다. Player Prefab에 `PlayerEquipmentApplier`(카탈로그 연결)를 붙였다. 적용기는 `Start`에서 반영하고 `World.Changed`를 구독하며, 이미 반영한 최대 체력 보너스는 다시 더하지 않는다.
  - 기존 `ItemPickup`·`ItemData`·`InventorySystem`·`PlayerEquipment`·탭 메뉴 화면 코드 13개와 `Prefabs/Item`·`@Data/Equip`·`@Data/Item`(Prefab 4개, ItemData 44개)를 삭제했다. `Play`·`InGame`·`InGameChunk`에서 `MenuCanvas`·HUD `MainMenu` 버튼, `InGame`의 아이템 획득 오브젝트 4개를 지웠다. 세 Scene과 Title에 빈 스크립트 참조는 없다. 4단계 전까지 게임 안 메뉴는 없다.
  - 검증: 새 게임은 체력 10/10, 보정 0이었다. 무기 전 같은 공격(피해 1)으로 Goblin 체력이 1 줄었고, 무기 획득 후 기록·장착·저장되고 지점이 사라졌으며 같은 공격이 2를 줬다. Goblin이 Player에게 주는 피해는 전후 모두 2였다. 방어구 획득 시 체력 4/10 → 9/15가 됐다. 사망 리스폰 후 15/15·보정 1이었고, 맵 2 재진입 시 무기 지점은 다시 나타나지 않았다. Title로 나가 메모리 상태를 비우고 이어하기해도 15/15·보정 1과 장비 2개가 유지됐다. 버전 2 저장 파일은 저장 없음으로 처리됐다. 컴파일·Console 오류 0건, 첫 실행에서 통과했고 검증 후 저장 파일은 삭제했다.
- [x] 2. 사운드 재생 구조: `SoundCue`·`SoundManager`와 임시 클립을 만들고, 위 표의 재생 지점과 맵별 배경음을 연결한다. 결과: 재생 지점마다 소리가 나고 맵 이동 시 배경음이 바뀌며 채널 음량 값이 적용된다.
  - `SoundManager`(Title `Managers/SoundManager`)는 효과음 AudioSource 8개를 돌려 쓰고, 배경음은 AudioSource 2개로 1초 교차 전환한다(실제 시간 기준, 같은 곡이면 유지). `SceneBgm`을 Title(`TitleBgm`)과 맵 6개(`MapRoot/SceneBgm`)에 두었다. 맵 1·2·3·5는 숲, 4는 사당, 6은 보스전 곡이다. 보스방은 처치 후에도 보스전 곡이다.
  - Player 효과음은 `PlayerSoundEmitter`(Player Prefab)가 맡는다. 점프·Dash는 `AgentController.StateChanged`, 휘두르기·적중은 `AgentMeleeHitHandler2D.Performed`·`HitLanded`(피해를 준 대상이 있을 때만), 피격·사망은 `Health`를 구독한다. `AgentAttackHitUtility2D`가 피해 적용 여부를 반환하도록 바꿨다. 체크포인트는 새로 등록될 때, 문은 이동이 시작될 때, 획득 지점은 얻을 때 Prefab에 연결한 Cue를 재생한다.
  - 임시 클립 13개(효과음 12, 무음 배경음 1)는 `Assets/Audio/Placeholder/`, Cue 16개(효과음 12, 배경음 4)는 `@Data/Sound/`에 있다. UI Cue 3개는 4·5단계 화면에 연결한다. 엔딩 배경음 Cue는 5단계에서 만든다.
  - 검증: Title에서 Title 곡, 새 게임 후 숲 곡이 재생됐다. 문으로 맵 2에 가도 숲 곡이 다시 전환되지 않았고, 사당·보스방에서는 각 곡으로 바뀌었다. 체크포인트는 처음 닿을 때만, 문·점프·Dash·장비 획득·피격·사망은 각각 해당 클립이 재생됐다. 빈 곳 공격은 휘두르기만, Goblin 공격은 휘두르기·적중이 재생됐다. 배경음 0.6에서 배경음 채널 0.5 → 0.30, 전체 0.5 → 0.15, 효과음 채널 0.5·전체 0.5에서 효과음 0.25가 적용됐다. 컴파일·Console 오류 0건, 첫 실행에서 통과했고 검증 후 저장 파일은 삭제했다.
- [x] 3. 타격감: `HitStopService`·`CameraShake`·`HitFeedbackSettings`·`PlayerHitFeedback`, 적중 이벤트, Agent Prefab 깜빡임을 추가한다. 결과: 적중 시 히트 스톱과 적중음, 피격 시 흔들림·깜빡임이 나고 일시정지와 겹쳐도 시간이 멈춘 상태가 유지된다.
  - `HitStopService`(Title `Managers/HitStopService`)는 실제 시간 0.06초 동안 0.05배속으로 낮춘다. 끝날 때 배속이 자신이 설정한 값 그대로일 때만 1로 되돌려, 그사이 걸린 일시정지나 Scene 전환의 값을 유지한다. 적중은 2단계의 `AgentMeleeHitHandler2D.HitLanded`를 쓴다.
  - `CameraFollow2D`는 추적 위치를 따로 보관해 매 프레임 그 위치를 카메라에 쓰고, `CameraShake`(Main Camera Prefab, 실행 순서 100)가 그 뒤에 줄어드는 오프셋을 더한다. 흔들림은 `CameraManager.Shake`로 요청하며, 남은 흔들림보다 셀 때만 바뀐다.
  - `PlayerHitFeedback`(Player Prefab)은 적중 시 히트 스톱, 사망이 아닌 피격 시 흔들림(0.15, 0.2초)을 건다. `GroundedBossJumpAttackSO`는 착지 타격 순간에 흔들림(0.3, 0.3초)을 건다. 수치는 `@Data/HitFeedback/HitFeedbackSettings`에 있다.
  - `AgentDamageFlash`를 Player `Hero`와 `BasicMonster`·`BasicFlyingMonster` 원본의 `Visual`에 붙였다(Goblin·Skeleton·FlyingEye는 Variant로 적용). Player에는 기존 무적 시간 연출이 없어 겹치지 않는다.
  - 검증: 빈 곳 공격은 배속 1을 유지했고, Goblin 적중 시 0.05로 낮아졌다가 0.15초 뒤 1로 돌아왔다. 히트 스톱 중 배속을 0으로 바꾸면 끝난 뒤에도 0이었다. Goblin·Player 피격 시 색이 바뀌었다가 원래 색으로 돌아왔다. Player 피격 시 세기 0.15 흔들림(최대 오프셋 0.131)이 생기고, 끝나면 추적 위치와의 차이가 0이었다. 보스 점프 공격 착지에서 세기 0.3 흔들림(최대 오프셋 0.255)이 생기고 끝나면 0이었다. 1회차는 프로브가 Title에서 카메라를 먼저 찾아 실패했고, 2회차는 보스 착지 흔들림만 60초 안에 관찰되지 않았다(체력 회복 조건이 느슨해 Player가 보스방 밖으로 부활한 것으로 보인다). 3회차에서 체력을 매 프레임 채워 확인했다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 4. 인게임 UI: 새 HUD(체력·스태미나·알림), 대화창, 일시정지(Esc, 계속·장비·Title로), 장비 화면을 만들고 기존 UI를 제거한다. 결과: 키보드만으로 일시정지·장비 확인·Title 이동을 할 수 있고 알림이 뜬다.
  - `Play.unity`의 `UIRoot/PauseCanvas`(정렬 50)에 어두운 배경, `PauseScreen`(계속·장비·Title로), `EquipmentScreen`(무기·방어구·공격력 보너스·최대 체력, 돌아가기)과 `PauseController`(Esc)를 두었다. 화면 전환은 `UIScreenNavigator`(화면 수 `Count` 추가)를 쓰고, 화면이 열리면 `UIScreen.Select`로 첫 버튼을 선택한다. 장비 화면의 수치는 Player에 실제 적용된 피해 보정값과 최대 체력을 읽는다.
  - 일시정지는 Run 진행 중이고 이동·대화·사망 중이 아닐 때만 열린다. 열린 상태의 Esc는 장비 화면이면 일시정지 화면으로, 일시정지 화면이면 재개로 동작한다. 열 때 `UI_Pause`, 버튼 선택·결정 때 `UI_Move`·`UI_Confirm`(`UIButtonSound`)을 재생한다.
  - HUD는 미니맵과 `UIHUD`를 지우고 체력 숫자(`HealthViewModel.HpText`)와 `UISaveIndicator`를 추가했다. 알림은 `OneTimePickup`이 구현 클래스의 문구("능력 획득: 대시", "장비 장착: 녹슨 검")를 `ProgressNotifications`로 보내고 기존 `UINotificationController`가 표시한다. 대화창은 기존 동작(시간 정지·HUD 숨김·Enter 진행)을 유지했다.
  - 검증(Input System 가상 키 입력): Esc로 열리면 배속 0·입력 차단·계속 선택, ↓·Enter로 장비 화면(장비 전 "없음"·+0·10, 무기·방어구 후 녹슨 검·가죽 갑옷·+1·15), Esc 두 번으로 일시정지 화면을 거쳐 재개(배속 1·입력 해제)됐다. 대화 중과 맵 이동 중에는 Esc로 열리지 않았다. 체력 숫자와 바(피해 후 7/15, 0.467), 스태미나 바가 실제 값과 같았다. 장비·능력 획득 시 해당 문구 알림과 "저장됨"이 떴고 각각 2초·1.5초 뒤 사라졌다. Title로 이동 후 Run 상태 None·배속 1이었고, 이어하기(장비 2개, 15/15)와 새 게임(장비 0개, 10/10)이 정상 동작했다. 1회차에서 프로브가 같은 이름의 다른 오브젝트를 읽은 배경·알림 문구 두 항목은 2회차에서 확인했다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 5. Title·엔딩: Title 화면(새 게임·이어하기·종료, 덮어쓰기 확인창)과 엔딩 화면을 다시 만들고 종료 버튼을 연결한다. 결과: Title에서 키보드로 시작·이어하기·종료를 하고, 보스 처치 후 엔딩 화면에서 Title로 돌아간다.
  - `Title.unity`: 그림 버튼 4개(옵션 포함)를 기본 버튼 3개(이어하기·새 게임·종료)로 바꾸고, 제목 글꼴을 `NotoSansKR`로 바꿨다. EventSystem은 `InputSystemUIInputModule`(Play와 같은 기본 UI 액션)로 교체했다. `TitleScreen`은 이어하기(없으면 새 게임)를 먼저 선택하고, 종료는 빌드에서 `Application.Quit`, Editor에서 Play 종료다.
  - `ConfirmPopup`은 확인·취소 버튼을 직접 참조하고 열릴 때 취소를 선택한다. 취소하면 새 게임 버튼을 다시 선택한다. 자동 탐색이 확인창 뒤 Title 버튼으로 빠져나가므로 두 버튼의 탐색을 서로만 오가는 명시 지정으로 바꿨다.
  - 엔딩: `EndRun`이 대화 메시지 대신 `EndingScreen`(Play `UIRoot/EndingCanvas`, 정렬 60)을 띄운다. 화면은 "클리어"와 처치 문구 두 줄, Title로 버튼이며, 열리면 입력을 막고 `BGM_Ending`(임시 무음 Cue)을 재생한다. `NotifyDialogue`의 클리어 메시지와 `GameClear.asset`은 삭제했다.
  - 검증(가상 키 입력): 저장이 없으면 이어하기가 숨겨지고 새 게임이 선택되며 ↓·↑로 종료와 오갔다(`UI_Move`·`UI_Confirm` 재생). 보스를 처치하면 엔딩 화면이 Title로 선택·`BGM_Ending`·Run 종료·입력 차단 상태로 떴고 Esc로 일시정지가 열리지 않았다. Enter로 Title에 돌아가 Title 곡이 재생되고 이어하기가 선택됐으며, 이어하기로 들어간 보스방에는 보스가 없었다. 확인창은 취소가 선택된 채 열리고 ←·→가 확인·취소 사이만 오갔으며, 취소 후 새 게임이 다시 선택됐다. 확인하면 기록·장비가 빈 상태로 시작했다. 종료 버튼으로 Editor Play가 끝났다. 1회차에서 확인창 ← 이동이 뒤 버튼으로 빠져나가는 문제를 찾았고, 2회차에서 원인을 확인한 뒤 탐색을 고쳐 3회차에서 통과했다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 6. 통과 확인: 사용자가 새 게임부터 엔딩까지 플레이하고 소요 시간과 거슬리는 점을 기록한다.
  - 2026-12-10 사용자 플레이: 새 게임부터 엔딩까지 막힘 없이 통과했고 약 5분이 걸렸다. 거슬리는 점은 없었다.
  - 기획서 목표 분량(15~20분)보다 짧다. 경로를 아는 제작자의 기록이므로 처음 하는 플레이어의 시간은 더 길 수 있다. 분량 대응은 4주 차 "밸런스 조정·플레이테스트"에서 처음 하는 플레이어의 시간을 잰 뒤 정한다(사용자 결정).
- [ ] 7. 문서: 결과 문서를 정리하고 이 계획을 삭제한다. 진행 시스템·UI·FSM 진행 현황과 구조 문서, 맵 Scene 제작 Guide(장비 획득 지점), 마일스톤을 갱신한다.

## 검증 기준

Unity CLI Play 검증(`eval`, Input System 가상 입력, 위치 이동)으로 확인하고, 같은 항목은 최대 3회까지 실행한다. 검증 중 만든 저장 파일은 삭제한다.

- 단계마다 컴파일 오류와 Console 오류가 없다.
- 장비: 획득하면 장착·기록·저장되고 지점이 사라진다. 무기를 얻은 뒤 같은 공격의 피해가 1 늘고, 방어구를 얻으면 최대 체력과 현재 체력이 5 늘어난다. 몬스터 피해는 그대로다. 리스폰·맵 재진입·이어하기 후에도 장비 수치가 유지된다. 버전 2 저장은 이어하기가 숨겨진다.
- 사운드: 각 재생 지점에서 해당 `SoundCue` 재생이 일어나고, 맵 이동·보스전 진입·엔딩에서 배경음이 바뀐다. 채널 음량 값이 적용된다.
- 타격감: 적중 시 `Time.timeScale`이 설정 시간 동안 낮아졌다가 1로 돌아온다. 히트 스톱 중 일시정지하면 0으로 유지되고 해제 후 1로 돌아온다. 피격 시 카메라가 흔들린 뒤 경계 안 원래 위치로 돌아오고, Agent 색이 잠깐 바뀐다.
- UI: Esc로 일시정지가 열리고 게임 시간이 멈춘다. 방향키·Enter만으로 계속·장비·Title로를 실행한다. 장비 화면에 장착 장비와 현재 공격력·최대 체력이 맞게 표시된다. 체력·스태미나 표시가 실제 값과 같다. 능력 해금·장비 획득·저장 때 알림이 뜬다. 대화 중에는 일시정지가 열리지 않는다.
- Title·엔딩: 저장 유무에 따라 이어하기가 보이고, 키보드로 새 게임·이어하기·덮어쓰기 확인을 할 수 있다. 보스 처치 후 엔딩 화면이 뜨고 Title로 돌아간다. 일시정지의 Title로 후 새 게임·이어하기가 정상 동작한다.
- 새 게임부터 엔딩까지 막힘 없이 통과한다.
