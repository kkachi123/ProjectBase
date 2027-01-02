# 월드 상태·저장·능력 해금 구조

해금 능력, 1회성 기록, 강화 조각, 마지막 체크포인트는 Player·맵과 분리된 상주 `WorldState`에 둔다. 상태가 바뀌면 `SaveService`가 JSON 파일 하나에 저장한다.

## 규칙

- Player 전이와 맵 오브젝트는 `WorldState`를 조회하거나 기록만 한다. 저장 파일은 `SaveService`만 다룬다.
- 저장 키(`_id`, `AbilityDefinition.Id`, `UpgradeDefinition.Id`)는 배포 후 바꾸지 않는다.
- 함께 저장돼야 하는 변경은 `WorldState.ChangeTogether`로 묶는다. 획득과 기록, 보스 처치와 체크포인트가 해당한다.
- `Changed`는 바뀐 내용을 전달하지 않는다. 획득 내용이 필요한 HUD 알림은 획득 지점이 `ProgressNotifications`로 직접 보낸다.
- 맵 오브젝트와 Player는 `Managers`가 있는 실행(Title부터 시작)을 전제로 한다. 맵을 바로 Play해도 Title부터 실행된다.

## 저장 핵심

```mermaid
flowchart LR
    Writers["기록하는 쪽<br>획득 지점 · 지름길 문 · 보스 처치 · 체크포인트"] -- 기록 --> WS[WorldState]
    WS -- Changed --> SS[SaveService]
    SS --> ST["ISaveStorage<br>JsonFileSaveStorage"]
    ST --> File[("save.json")]
    GS[GameStartService] -- "Reset · TryLoad" --> SS
    SS -- Saved --> Ind[UISaveIndicator]
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `WorldState` | `Progression/World` | `Managers.World`. 능력 Id·기록 키·강화 조각 Id·체크포인트를 보관·조회하고, 바뀌면 `Changed`를 알린다. `ChangeTogether`로 묶은 변경은 끝난 뒤 한 번만 알린다. |
| `WorldStateData` | `Progression/World` | 저장 값 묶음. `JsonUtility`로 직렬화한다. |
| `SaveService` | `Progression/Save` | `Managers.Save`. `Changed` 때마다 저장하고, 성공하면 `Saved`를 알린다. |
| `ISaveStorage`·`JsonFileSaveStorage` | `Progression/Save` | 저장 위치 계약과 `persistentDataPath/save.json` 구현. |
| `GameStartService` | `Progression` | `Managers.GameStart`. 새 게임·이어하기 준비 후 `SceneFlow.StartGame()`. |

- **알림 규칙:** 같은 값으로 바꾸면 알리지 않는다. `Apply`(불러오기)는 알리지 않고 `Reset`(새 게임)은 알린다.
- **쓰기:** 임시 파일(`save.json.tmp`)에 다 쓴 뒤 `save.json`과 교체한다. 쓰는 도중 게임이 꺼져도 이전 저장이 남는다. 쓰지 못하면 경고를 남기고 게임은 계속하며, 다음 변경 때 전체 상태를 다시 쓴다.
- **불러오기:** 데이터 버전(`WorldStateData.CurrentVersion`)이 같은 저장만 불러온다. 파일이 없거나 읽지 못하거나 버전이 다르면 저장 없음으로 본다.
- **시작:** Title은 유효한 저장이 있을 때만 이어하기를 보인다. 새 게임은 `Reset`, 이어하기는 `TryLoad` 후 시작한다.
- **에디터 맵 바로 Play:** `FixedMapPlayModeStarter`가 `Save.Disable()`을 호출해 빈 월드 상태로 시작하고 저장 파일을 바꾸지 않는다.

## 능력 해금

```mermaid
flowchart LR
    AP[AbilityPickup] -- UnlockAbility --> WS[WorldState]
    WS -. IAbilityQuery .-> AGT[AbilityGatedTransition]
    AGT --> Rule["감싼 전이 규칙<br>PlayerStateFactory"]
    WS -. IAbilityQuery .-> ADS[AbilityDialogueSelector]
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `AbilityDefinition` | `Progression/Ability` | 능력 Id·표시 이름·조작 안내 SO. Id가 저장 키다. |
| `IAbilityQuery` | `Progression/Ability` | 해금 조회 계약. `WorldState`가 구현하고 `PlayerSetup`이 전이와 공격에 넘긴다. |
| `AbilityGatedTransition` | `FSM/Agent/StateControl/TransitionRules` | 감싼 전이에 해금 조건을 더한다. 잠긴 동안에도 감싼 규칙을 평가해 입력 요청을 소비한다. |
| `AbilityDialogueSelector` | `Interaction/Dialogue` | 해금 여부로 [대사](../../UI/Architecture/UI_Architecture.md#대화)를 고른다. |

## 1회성 기록과 체크포인트

**기록과 조회**

```mermaid
flowchart LR
    OTP["OneTimePickup<br>AbilityPickup · UpgradePickup"] -- "AddRecord(맵/_id)" --> WS["WorldState"]
    SDL["ShortcutDoorLock"] -- "AddRecord(Shortcut/Id)" --> WS
    BDR["BossDefeatRecord"] -- "AddRecord · SetCheckpoint" --> WS
    MC["MapCheckpoint"] -- "SetCheckpoint" --> WS
    MES["MapEntryService"] -- "AddRecord(Visit/맵)" --> WS
    BDL["BossDefeatOnLoad"] -- "Awake에서 HasRecord" --> WS
```

**기록에 따른 변화:** `ProgressCondition`의 구현은 아래 표에 있다.

```mermaid
flowchart LR
    WS["WorldState"] -- "Changed" --> PR["ProgressReaction<br>오브젝트 전환 · Animator · 배경음"]
    PC["ProgressCondition"] -- "만족 여부" --> PR
    PC -- "만족 여부" --> PDS["ProgressDialogueSelector<br>대사 선택"]
```

**획득과 잠김 알림**

```mermaid
flowchart LR
    OTP["OneTimePickup<br>얻었을 때"] -- "알림 문구" --> PN["ProgressNotifications"] --> UN["UINotificationController"]
    SPN["SealedPickupNotice<br>아직 잠겼을 때"] -- "알림 문구" --> PN
```

**체력 조각을 얻는 연출**

```mermaid
flowchart LR
    OTP["OneTimePickup<br>얻었을 때"] -- "Open" --> AN["Animator<br>보석이 깨지는 클립"] -- "깨지는 프레임 Event" --> PAE["PickupAbsorbEffect"] -- "몸 가운데를 따라감" --> PL["현재 Player"]
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `MapRecordKey` | `Progression/World` | 기록 키 생성. 맵 오브젝트는 `맵 Scene 이름/Id`, 두 맵이 함께 보는 지름길은 `Shortcut/Id`, 다른 맵에서도 확인하는 보스 처치와 만남, 레버는 `Boss/프로필 Id`, `BossMet/프로필 Id`, `Lever/Id`, 맵 방문은 `Visit/맵 Scene 이름`. |
| `OneTimePickup` | `Progression/Pickup` | 획득 지점 기반 클래스(`IInteractable`). 이미 얻었으면 시작할 때 꺼진다. 획득 처리는 `AbilityPickup`(능력 해금과 조작 안내)·`UpgradePickup`(강화 조각 추가)이 구현한다. |
| `PickupAbsorbEffect` | `Progression/Pickup` | 깨진 조각을 흩뿌렸다가 하나씩 Player의 몸으로 모으고, 닿을 때마다 빛을 낸다. 얻는 처리는 알지 못하며 여는 클립의 Event로만 시작한다. 지금은 `HealthShardPickup`만 쓴다. |
| `ProgressNotifications` | `Progression` | `Managers.Notifications`. 획득과 잠김 알림 문구를 HUD 알림에 전달한다. 문구는 쌓인 차례대로 2초씩 보인다. |
| `DoorLock`·`ShortcutDoorLock`·`ConditionDoorLock` | `Map/FixedMap` | 문의 잠금. `DoorLock`이 막혔을 때의 소리와 안내 대사를 맡고, 구현 클래스가 통과 규칙을 정한다. `ShortcutDoorLock`은 여는 쪽 문을 처음 통과할 때 기록하며 여는 소리를 내고, `ConditionDoorLock`은 진행 조건을 만족하면 통과시킨다. |
| `BreakableWall`·`BreakableWallFeedback` | `Map/FixedMap` | `BreakableWall`은 Player 공격을 받은 횟수를 세고 다 맞으면 `맵 Scene 이름/Id`로 기록한다. `BreakableWallFeedback`은 맞으면 작은 파편과 소리를 내고, 부서지면 무너지는 그림(`WallBreak_Forest`·`WallBreak_Village`)을 벽 바닥에 맞춰 띄우며 소리와 화면 흔들림을 낸다. 그림은 재생이 끝나면 스스로 사라진다. |
| `BossDefeatRecord` | `Map/FixedMap` | 보스가 죽으면 처치를 기록하고 지정 입장 위치를 체크포인트로 등록한다. |
| `GuardDefeatRecord` | `Map/FixedMap` | 지키는 적이 모두 쓰러지면 `맵 Scene 이름/Id`로 기록한다. 일부만 쓰러뜨리고 맵을 떠나면 처음부터 다시 센다. |
| `BossDefeatOnLoad` | `Map/FixedMap` | `Awake`에서 같은 `BossProfile`의 기록을 한 번 읽고 이미 처치한 보스만 끈다. 사망 중 기록 변경에는 반응하지 않는다. |
| `ProgressCondition`·`BossDefeatedCondition`·`LeverPulledCondition`·`ShortcutOpenCondition`·`ShortcutOpenedCondition`·`WallBrokenCondition`·`AbilityUnlockedCondition`·`GuardDefeatedCondition`·`AllMetCondition` | `Progression/Condition` | 월드 상태로 판단하는 진행 조건과 보스 처치·레버·지름길·부서진 벽·능력·지키는 적 조건. `AllMetCondition`은 묶은 조건을 모두 만족해야 만족한다. 지름길은 같은 Scene에 문이 있으면 문을 연결하는 `ShortcutOpenCondition`, 지도처럼 문이 없는 Scene에서는 Id를 적는 `ShortcutOpenedCondition`을 쓴다. |
| `ProgressDialogueSelector` | `Interaction/Dialogue` | 진행 조건으로 [대사](../../UI/Architecture/UI_Architecture.md#대화)를 고른다. |
| `ProgressReaction` | `Progression/Condition` | 맵이 시작될 때와 `Changed` 때 조건 결과를 구현 클래스에 넘긴다. `ProgressStateObjects`는 오브젝트를 켜고 끄고, `ProgressMover`는 대상을 두 자세 사이에서 움직이며 움직이기 시작할 때 `MoveStarted`를 알리고(`ProgressMoverSoundEmitter`가 받아 소리를 낸다), `ProgressAnimatorState`는 결과를 Animator의 bool 값으로 넘기고, `ProgressSceneBgm`은 조건과 선택적으로 연결한 보스의 교전 상태로 [배경음](../../Sound/Architecture/Sound_Architecture.md)을 고른다. |
| `PickupSealReveal` | `Progression/Pickup` | `ProgressReaction` 구현. 조건 전에는 빛을 잃은 모습만 보여 주고, 맵 안에서 조건을 만족하면 `CameraFocusShot`으로 비추며 획득물로 바꾼다. 맵에 들어올 때 이미 만족했으면 연출 없이 획득물을 켠다. |
| `SealedPickupNotice` | `Progression/Pickup` | 빛을 잃은 모습에 붙는 `IInteractable`. 상호작용하면 아직 얻을 수 없는 이유를 알린다. 알림이 떠 있는 2초 동안은 다시 보내지 않는다. |
| `CameraFocusShot` | `Map/FixedMap` | Player 조작을 멈추고 카메라로 지정한 곳을 비춘 뒤 되돌린다. 봉인된 획득물과 보스의 첫 등장(`BossEntranceShot`), 페이즈 전환(`BossPhaseShot`), 처치 뒤 길 안내(`BossExitGuide`)가 함께 쓴다. 도중에 맵이 내려가도 카메라와 조작을 되돌린다. |
| `MapCheckpoint` | `Map/FixedMap` | 닿으면 체력 회복과 체크포인트 등록. 현재 체크포인트인지는 `CheckpointAnimatorIndicator`가 룬석 Animator에 넘긴다. |

- **획득 순서:** 땅에서 상호작용(E) → 기록 → 획득 처리 → 표시 Animator `Open` → `_revealDelay`(0.6초) 뒤 알림 문구 전송 후 꺼짐.
- **리스폰·이어하기:** 맵을 다시 로드해도 월드 상태는 상주하므로 얻은 획득 지점은 다시 나타나지 않고, 열린 지름길은 열린 채로, 처치한 보스는 없는 채로 로드된다. 시작·리스폰 위치는 `AdventureRunManager.ResolveStartPoint`가 체크포인트(없으면 시작 맵)로 정한다.
- **보스 처치:** 기록과 체크포인트 저장 뒤 보스가 사라진다. 숲 보스(F6)는 Run이 이어져 동굴 등불이 켜지고 배경음이 바뀌며, 체크포인트는 마을 쪽 입장 위치 `FromV1`이다. 대사제(V7)를 처치하면 의식의 불이 꺼지고 유품이 남은 뒤 왼쪽 통로의 등불이 켜지며, 체크포인트는 묘실 앞 `Crypt`이다. 벽 점프까지 얻으면 V2의 뒷문과 제단이 열리고 사제가 V1에서 V2로 옮겨 간다. 최종 보스(C5)는 처치를 기록하지 않고 `BossEndingTrigger`가 엔딩으로 Run을 끝낸다. 엔딩 전에 나가거나 쓰러지면 다시 싸우고, 엔딩 뒤 이어하기는 보스 앞 체크포인트에서 시작한다.

## 강화 조각 적용

```mermaid
flowchart LR
    UP[UpgradePickup] -- AddUpgrade --> WS[WorldState]
    WS -- "Changed · 시작" --> PUA["PlayerUpgradeApplier<br>Player Prefab"]
    PUA -- Id 조회 --> UC[UpgradeCatalog] --> UD[UpgradeDefinition]
    PUA --> HP["Health 최대치"]
    PUA --> AT["AgentAttackBox2D 피해 보정"]
```

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `UpgradeDefinition`·`UpgradeCatalog` | `Progression/Upgrade` | 조각 Id·표시 이름·하나당 공격력·최대 체력 보너스 SO와 Id 조회 목록. |
| `PlayerUpgradeApplier` | `Progression/Upgrade` | 시작과 `Changed` 때 얻은 조각 수치를 합쳐 반영한다. 이미 더한 최대 체력 보너스는 다시 더하지 않는다. 리스폰으로 새로 생긴 Player도 시작할 때 반영한다. |

## 확장

| 추가 대상 | 작업 |
| --- | --- |
| 새 능력 | `AbilityDefinition` 에셋을 만들어 `PlayerSetup`에 연결하고, 여는 전이를 `PlayerStateFactory`에서 `AbilityGatedTransition`으로 감싼다. 전이와 무관한 능력은 해당 Handler가 `IAbilityQuery`를 조건으로 쓴다. 획득 지점은 `AbilityPickup`. |
| 새 강화 조각 | `UpgradeDefinition`을 만들어 `UpgradeCatalog`에 넣고 `UpgradePickup`을 배치한다. 새 수치 종류는 정의와 `PlayerUpgradeApplier`에 추가한다. |
| 새 1회성 오브젝트 | `OneTimePickup`을 상속해 `OnPickedUp`과 알림 문구를 구현한다. 루트는 `Interact` 레이어 Trigger, 표시 Animator에는 `Open` 트리거로 가는 상태가 필요하다. Player에게 모이는 연출을 쓰려면 `PickupAbsorbEffect`를 붙이고 여는 클립의 깨지는 프레임에 `Absorb` Event를 넣는다. `_revealDelay`는 연출이 끝나는 시간에 맞춘다. |
| 새 문 통과 조건 | 월드 상태로 판단하는 조건은 `ProgressCondition` 구현을 추가해 `ConditionDoorLock`에 연결한다. 통과할 때 기록이 필요하면 `DoorLock`을 상속해 `TryUnlock`을 구현하고 `MapDoor._lock`에 연결한다. |
| 새 진행 조건 | `ProgressCondition`을 상속해 `IsMet`을 구현한다. 결과에 따른 새 동작은 `ProgressReaction`을 상속해 `Apply`를 구현한다. |
| 다른 저장 위치 | `ISaveStorage` 구현을 추가해 `Managers`에서 넘긴다. |
| 저장 형식 변경 | `WorldStateData.CurrentVersion`을 올린다. 이전 저장은 저장 없음으로 처리된다. |

[진행 현황](../Progression_Progress.md) · [1주 차 결과](../Work/Result/Progression_System_Week1_Result.md) · [그레이박스 지역 결과](../../Map/Fixed_Map/Work/Result/Greybox_Region_Week2_Result.md) · [기능 완성 3주 차 결과](../../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) · [고정 맵 Scene 로드 구조](../../Map/Fixed_Map/Architecture/Fixed_Map_Scene_Loading_Architecture.md) · [게임 기획서 5절](../../GameDesign/Game_Design_Document.md#5-시스템)
