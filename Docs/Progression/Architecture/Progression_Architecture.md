# 월드 상태·저장·능력 해금 구조

해금 능력, 1회성 기록, 장착 장비, 마지막 체크포인트는 Player·맵과 분리된 상주 `WorldState`에 둔다. 상태가 바뀌면 `SaveService`가 JSON 파일 하나에 저장한다. Player 전이와 맵 오브젝트는 월드 상태를 조회하거나 기록하며, 저장 파일은 다루지 않는다.

## 구성

```mermaid
classDiagram
    direction TB
    Managers --> WorldState : World
    Managers --> SaveService : Save
    Managers --> GameStartService : GameStart
    SaveService --> WorldState : Changed 구독
    SaveService --> ISaveStorage
    ISaveStorage <|.. JsonFileSaveStorage
    WorldState ..> WorldStateData : ToData·Apply
    IAbilityQuery <|.. WorldState
    IAbilityQuery <|.. AllAbilitiesUnlocked
    AbilityGatedTransition --> IAbilityQuery
    AbilityGatedTransition --> ITransitionRule : 감싼 규칙
    OneTimePickup <|-- AbilityPickup
    OneTimePickup <|-- EquipmentPickup
    OneTimePickup --> ProgressNotifications : 알림 문구
    PlayerEquipmentApplier --> WorldState : Changed 구독
    PlayerEquipmentApplier --> EquipmentCatalog
    EquipmentCatalog --> EquipmentDefinition
    OneTimePickup --> WorldState : 기록
    OneTimePickup ..> MapRecordKey
    DoorLock <|-- ShortcutDoorLock
    ShortcutDoorLock --> WorldState : 개방 기록
    ShortcutDoorSpriteIndicator --> WorldState : Changed 구독
    BossDefeatRecord --> WorldState : 처치 기록·체크포인트
    BossDefeatRecord ..> MapRecordKey
    DialogueSelector <|-- AbilityDialogueSelector
    AbilityDialogueSelector --> IAbilityQuery
    MapCheckpoint --> WorldState : 체크포인트
    CheckpointAnimatorIndicator --> WorldState : Changed 구독
    GameStartService --> SaveService
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `WorldState` | `Progression/World` | 능력 Id·기록 키·장착 장비 Id·체크포인트를 보관하고 조회하며, 바뀌면 `Changed`를 알린다. 같은 값으로 바꾸면 알리지 않는다. `Apply`(불러오기)는 알리지 않고 `Reset`(새 게임)은 알린다. |
| `WorldStateData` | `Progression/World` | 저장 값 묶음(데이터 버전 3, 능력 목록, 기록 목록, 장비 목록, 체크포인트 맵·입장 id). `JsonUtility`로 직렬화한다. |
| `ISaveStorage`·`JsonFileSaveStorage` | `Progression/Save` | 저장 위치 계약과 `persistentDataPath/save.json` 구현. 파일이 없거나 JSON을 읽지 못하면 `TryRead`가 false다. |
| `SaveService` | `Progression/Save` | `Changed` 때마다 저장하고 `Saved`를 알린다. 버전이 맞는 저장만 불러온다. `Disable()` 이후에는 저장하지 않는다. |
| `GameStartService` | `Progression` | 새 게임은 `Reset` 후, 이어하기는 `TryLoad` 후 `SceneFlow.StartGame()`을 호출한다. |
| `AbilityDefinition` | `Progression/Ability` | 능력 Id·표시 이름 SO. Id가 저장 키다. |
| `IAbilityQuery`·`AllAbilitiesUnlocked` | `Progression/Ability` | 해금 조회 계약. Managers가 없는 Scene은 모든 능력을 허용한다. |
| `AbilityGatedTransition` | `FSM/Agent/StateControl/TransitionRules` | 감싼 전이에 해금 조건을 더한다. 잠긴 동안에도 감싼 규칙을 평가해 입력 요청을 소비한다. |
| `MapRecordKey` | `Progression/World` | 기록 키 생성. 맵 오브젝트는 `맵 Scene 이름/Id`, 두 맵이 함께 보는 지름길은 `Shortcut/Id`다. |
| `OneTimePickup`·`AbilityPickup`·`EquipmentPickup` | `Progression/Pickup` | 기록 키 `맵 Scene 이름/_id`. 이미 얻었으면 시작할 때 꺼진다. `IInteractable`이라 상호작용(E)하면 기록한 뒤 구현 클래스의 획득 처리(능력 해금·장비 장착)를 호출하고, 표시 Animator에 `Open` 트리거를 보낸다. `_revealDelay`(0.6초) 뒤 구현 클래스의 알림 문구를 `ProgressNotifications`로 보내고 꺼진다. |
| `EquipmentDefinition`·`EquipmentCatalog` | `Progression/Equipment` | 장비 Id·슬롯·표시 이름·공격력·최대 체력 보너스 SO와 Id 조회 목록. Id가 저장 키다. |
| `PlayerEquipmentApplier` | `Progression/Equipment` | Player Prefab. 시작과 `Changed` 때 장착 장비 수치를 `Health` 최대치와 Player `AgentMeleeHitHandler2D`의 피해 보정값에 반영한다. 이미 더한 최대 체력 보너스는 다시 더하지 않는다. |
| `ProgressNotifications` | `Progression` | `Managers.Notifications`. 획득 알림 문구를 HUD 알림(`UINotificationController`)에 전달한다. |
| `ShortcutDoorLock`·`ShortcutDoorSpriteIndicator` | `Map/FixedMap` | 지름길 문 잠금(`DoorLock` 구현)과 개방 여부 Sprite 표시. 여는 쪽 문이 처음 통과할 때 `Shortcut/Id`를 기록한다. |
| `BossDefeatRecord` | `Map/FixedMap` | 보스가 죽으면 `맵 Scene 이름/_id`를 기록하고 지정 입장 위치를 체크포인트로 등록한다. 이미 처치했으면 `Awake`에서 보스를 끈다. |
| `DialogueSelector`·`AbilityDialogueSelector` | `Interaction/Dialogue` | `NPCDialogue`가 재생할 대사 선택 계약과 능력 해금 여부 구현. |
| `MapCheckpoint`·`CheckpointAnimatorIndicator` | `Map/FixedMap` | 닿으면 체력을 회복하고 체크포인트를 등록한다. 표시는 현재 체크포인트 여부를 Animator의 `IsCurrent`로 넘겨 애니메이션 상태를 바꾼다. |

## 흐름

- **저장 시점:** 능력 해금, 기록 추가, 장비 장착, 다른 체크포인트 등록, 새 게임 초기화 때 저장한다. 맵 오브젝트는 월드 상태만 바꾼다.
- **Title:** 유효한 저장이 있을 때만 이어하기 버튼이 보인다. 저장이 있을 때 새 게임을 고르면 `ConfirmPopup`으로 덮어쓰기를 확인한다.
- **Run 시작·리스폰 위치:** `AdventureRunManager.ResolveStartPoint`가 정한다. 월드 상태에 체크포인트가 있으면 그 맵·입장 id, 없으면 `_startMapScene`·`_startEntryId`다.
- **리스폰:** 맵을 다시 로드해도 월드 상태는 상주하므로 해금·기록·장비가 유지되고(새 Player도 `PlayerEquipmentApplier`가 시작할 때 반영한다), 얻은 획득 지점은 다시 나타나지 않는다. 열린 지름길은 열린 채로, 처치한 보스는 없는 채로 로드된다.
- **보스 처치:** 기록과 보스방 체크포인트 등록이 저장된 뒤 보스가 사라지고 엔딩으로 Run이 끝난다. 이어하기는 보스가 없는 보스방에서 시작한다.
- **에디터 맵 바로 Play:** `FixedMapPlayModeStarter`가 Run을 시작하기 전에 `Save.Disable()`을 호출한다. 빈 월드 상태로 시작하므로 Dash가 잠겨 있고, 이어하기 저장 파일은 바뀌지 않는다.
- **Managers 없는 Scene:** `InGame`처럼 Run 없이 실행하면 `PlayerSetup`이 `AllAbilitiesUnlocked`를 넘긴다. 맵 오브젝트는 Managers가 없으면 아무것도 하지 않는다.

## 확장

| 추가 대상 | 작업 |
| --- | --- |
| 새 능력 | `AbilityDefinition` 에셋을 만들고, 그 능력이 여는 전이를 `PlayerStateFactory`에서 `AbilityGatedTransition`으로 감싼다. 에셋은 `PlayerSetup`에 연결한다. 전이와 무관한 능력은 해당 Handler가 `IAbilityQuery`를 받아 조건으로 쓴다. 획득 지점은 `AbilityPickup`을 배치한다. |
| 새 장비 | `EquipmentDefinition` 에셋을 만들어 `EquipmentCatalog`에 넣고 `EquipmentPickup`을 배치한다. 새 수치 종류가 필요하면 정의와 `PlayerEquipmentApplier`에 추가한다. |
| 새 1회성 오브젝트 | `OneTimePickup`을 상속해 `OnPickedUp`과 알림 문구를 구현한다. 키는 `MapRecordKey`로 만든다. 루트는 `Interact` 레이어 Trigger, 표시 Animator에는 `Open` 트리거로 가는 상태가 필요하다. |
| 새 문 통과 조건 | `DoorLock`을 상속해 `TryPass`를 구현하고 `MapDoor._lock`에 연결한다. |
| 새 NPC 대사 조건 | `DialogueSelector`를 상속해 `Select`를 구현하고 `NPCDialogue._selector`에 연결한다(예: 지름길 개방 여부). |
| 다른 저장 위치 | `ISaveStorage` 구현을 추가하고 `Managers`에서 바꿔 넘긴다. |
| 저장 형식 변경 | `WorldStateData.CurrentVersion`을 올린다. 버전이 다른 저장은 저장 없음으로 처리한다. |

`_id`·`AbilityDefinition.Id`·`EquipmentDefinition.Id`는 저장 키라 배포 후 바꾸지 않는다. `Changed`는 변경 내용을 전달하지 않으므로, 획득 내용이 필요한 HUD 알림은 획득 지점이 `ProgressNotifications`로 직접 보낸다.

[진행 현황](../Progression_Progress.md) · [1주 차 결과](../Work/Result/Progression_System_Week1_Result.md) · [그레이박스 지역 결과](../../Map/Fixed_Map/Work/Result/Greybox_Region_Week2_Result.md) · [기능 완성 3주 차 결과](../../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) · [고정 맵 Scene 로드 구조](../../Map/Fixed_Map/Architecture/Fixed_Map_Scene_Loading_Architecture.md) · [게임 기획서 5절](../../GameDesign/Game_Design_Document.md#5-시스템)
