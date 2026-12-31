# 코드 규칙 점검 결과

점검일 2026-12-23, 기준 커밋 `fbc9dffed`. 줄 번호와 설명은 이 커밋 기준이다. A 묶음과 불필요한 코드 정리(11절 2번)는 끝났고, 번호 옆에 **완료**로 표시했다. 나머지는 [남은 정리 계획](Work/Code_Rule_Followup_Plan.md)대로 진행한다. 2026-12-30에 다시 점검해 F6·F7·G4·G5의 사용처와 개수를 고치고 A4, B23, E12, E13, F10을 더했다. 이때 KISS·YAGNI를 기준에 넣었다.

## 1. 한눈에 보기

**구조는 규칙에 맞고 확장하기 좋다. 고칠 것은 실제 버그 3건, 불필요한 방어 코드, 몇 군데 중복이다.**

| 묶음 | 내용 | 건수 | 급한 정도 |
| --- | --- | --- | --- |
| A | 버그 | 4 | 수정 완료 |
| B | 일어나지 않는 상황을 막는 코드, 의미 없는 코드 | 23 | 완료 |
| C | `Managers`가 없을 때를 위한 검사 | 27곳(파일 23개) | 완료 |
| D | 런타임 탐색(Find 계열) | 4 | 완료 |
| E | 중복과 확장에 걸리는 구조 | 13 | E5를 제외한 12건 완료 |
| F | 호출되지 않는 코드 | 10 | F1~F5, F10과 `ParallaxLayer` 완료, 나머지는 유지 |
| G | 저장, 데이터 보호, 표기 | 5 | G2·G3·G5 완료, 나머지는 관련 작업 직전 |

## 2. 범위와 기준

- **대상:** 빌드 Scene 21개(Title, Play, 맵 19개)와 Resources에서 이어지는 스크립트 269개, 약 11,000줄. 자동 생성 파일 `PlayerInputCommands`는 뺐다.
- **제외:** 이어지지 않는 53개. 대부분 보류 중인 랜덤 맵 코드이며 8절에 적었다.
- **기준:** [작업 지침](../../AGENTS.md)의 코드 구조, [공통 지침](../Skill/AGENTS.md)의 단순함 우선, 방어 코드와 런타임 탐색 금지 규칙.
- **방법:** 전체를 읽고, 지적할 항목은 호출처·Prefab·Scene 값으로 다시 확인했다. A 묶음은 Unity Play에서 재현했다.

아래 경로는 `Assets/Scripts/` 기준이고 숫자는 줄 번호다.

## 3. A. 재현된 버그

| 번호 | 증상 | 원인 | 수정 |
| --- | --- | --- | --- |
| A1 | **최종 보스를 잡고 엔딩이 뜨기 전에 나가면 그 세이브에서는 엔딩을 다시 볼 수 없다.** 사망 연출 2.2초와 지연 1초, 약 3.2초 동안 가능하다. | 처치 기록은 사망 즉시 남는다(`Map/FixedMap/BossDefeatRecord.cs:39`). 다시 들어오면 보스가 꺼져 있어 `BossEndingTrigger.cs:22`가 기다리는 사망 알림이 오지 않는다. | C5에서 `BossDefeatRecord`를 뗐다. 최종 보스는 처치를 기록하지 않고, 엔딩 전에 나가거나 쓰러지면 다시 싸운다. |
| A2 | **쓰러진 Player가 상호작용할 수 있다.** 사망 연출 1.47초 동안 획득 지점이 열리고 기록도 남는다. | `FSM/Player/Handler/PlayerInteractionHandler.cs:54`는 게임 상태만 보고 사망은 보지 않는다. 사망해도 입력을 막지 않는다. | 상호작용 요청을 받을 때 사망 여부를 확인한다. 입력 차단은 가시 복귀·대화·일시정지가 함께 써서 다른 쪽이 풀 수 있으므로 쓰지 않았다. |
| A3 | **획득 알림이 떠 있을 때 Title로 가면 `MissingReferenceException`이 난다.** | `Managers/UIManager/InGameUI/UINotificationController.cs:34`의 2초 대기가 화면이 파괴된 뒤에도 이어진다. | 대기에 `destroyCancellationToken`을 넘겼다. |
| A4 | **카메라 연출 중 Esc로 일시정지했다가 재개하면 연출이 끝나기 전에 조작이 풀린다.** | `PauseController.CanOpen`이 입력이 막힌 상태를 보지 않고, 재개할 때 무조건 입력을 푼다. 고치기 전 증상은 코드로만 확인했다. | 입력이 막혀 있으면 일시정지를 열지 않는다. |

수정 전 재현 방법은 다음과 같다. 수정한 뒤 같은 방법으로 세 증상이 모두 사라진 것을 확인했다. A1의 자세한 결과는 [고정 맵 로그](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#16-최종-보스-처치-기록-제거)에 있다.

- **A1:** `Castle_C5`에서 보스를 쓰러뜨리고 1초 뒤 `Castle_C4`로 나갔다가 돌아왔다. 6초 뒤에도 보스는 꺼져 있고 엔딩은 뜨지 않았다.
- **A2:** `Village_V5`의 종 앞에서 Player를 쓰러뜨리고 상호작용을 요청했다. 사망 상태에서 획득 기록이 추가됐다.
- **A3:** 알림을 띄운 채 Run을 정리하고 Title로 갔다. Console에 오류 1건이 남았다.

## 4. B. 불필요한 방어 코드와 의미 없는 코드

### 4.1 작성 실수를 숨기는 코드

오류가 나야 할 상황을 조용히 넘기므로 먼저 지울 가치가 있다.

| 번호 | 위치 | 문제 | 제안 |
| --- | --- | --- | --- |
| B1 **완료** | `FSM/Agent/Controller/AgentController.cs:67` | 등록하지 않은 State로 바꾸면 아무 일도 하지 않는다. Factory에서 State를 빠뜨려도 드러나지 않는다. | `_states[stateType]`로 바로 조회한다. |
| B2 **완료** | `FSM/Boss/Attack/BossAttackHandler.cs:39-49` | 빈 공격, 중복 공격, 맞지 않는 공격을 말없이 뺀다. | 검사를 지운다. 중복은 `Dictionary.Add`가 오류로 알린다. |
| B3 **완료** | 같은 파일 `:57`, `:65-73` | 단계가 비었거나 장착하지 않은 공격이 있으면 그 패턴 전체가 말없이 빠진다. 패턴이 안 나오는 원인을 찾기 어렵다. | 검사를 지우고 바로 등록한다. |
| B4 **완료** | `FSM/Player/Attack/AttackStrategy/PlayerGroundComboAttackSO.cs:32` | 클립 Event의 단계 번호가 틀리면 타격이 조용히 사라진다. | 검사를 지운다. |
| B5 **완료** | `FlyingContinuousRushAttackSO.cs:48`, `FlyingFrameRushAttackSO.cs:39`, `FlyingProjectileAttackSO.cs:24` | 타격 데이터가 없는 비행 공격을 피해 없이 넘긴다. | 타격이 반드시 있는 전략은 `Hits[0]`을 쓴다. |
| B6 **완료** | `Managers/UIManager/UIScreenNavigator.cs:21`, `:34` | 등록하지 않은 화면을 열거나 빈 스택을 닫아도 넘어간다. | 검사를 지운다. |
| B7 **완료** | `Managers/UIManager/InGameUI/Dialogue/DialogueSequencePlayer.cs:27`, `:52`, `:61`, `:81` | 대화창, 데이터, 문장의 빈 값을 네 군데서 검사한다. 대화창은 맵보다 먼저 준비된다. | 다른 대화가 열려 있는지(`:30`)와 재생 중인지(`:44`)만 남긴다. 대화 중에 게임을 끄면 대화창이 먼저 파괴되므로 `Cancel`의 검사도 남겼다. |

### 4.2 도달하지 않거나 결과가 같은 코드

| 번호 | 위치 | 문제 |
| --- | --- | --- |
| B8 **완료** | `InputRequestTransition.cs:29`, `:38`, `AnimationEndTransition.cs:35`, `:44`, `GetHitTransition.cs:19` | 구독 중복 검사. State의 `Enter`와 `Exit`가 항상 짝이라 두 번 구독하지 않는다. |
| B9 **완료** | `FSM/Agent/Combat/Health.cs:63` | 앞에서 사망과 0 이하 피해를 걸렀으므로 체력은 반드시 줄어든다. |
| B10 **완료** | `Health.cs:58`의 `_hitInvulnerabilityDuration > 0f` | 0이면 종료 시각이 현재 시각과 같아 뒤 조건만으로 결과가 같다. |
| B11 **완료** | `FSM/Player/Handler/PlayerDashHandler2D.cs:44`, `:79` | 횟수는 처음부터 0이다. Dash가 끝나면 전이가 먼저 일어나 다시 실행되지 않는다. |
| B12 **완료** | `FSM/Player/Input/PlayerInput.cs:57`, `:63`, `:69`, `:75` | `performed`에만 등록했는데 `context.performed`를 다시 확인한다. |
| B13 **완료** | `PlayerAnimator.cs:43-46`, `GroundedMonsterAnimator.cs:22-24` | 한 번만 초기화하는 빈 Dictionary를 비운다. 비행 몬스터 쪽에는 이 코드가 없다. |
| B14 **완료** | `HitState.cs:17`, `DeathState.cs:22` | 빈 함수의 `return;`. |
| B15 **완료** | `PlayerAttackHandler.cs:90`, `MonsterAttackHandler.cs:55`, `BossAttackHandler.cs:151`, `EnemyAttackHandler.cs:63` 등 | 파괴 직전에 참조를 모두 비운다. 오브젝트와 함께 사라지므로 `ClearRuntimeReferences` 전체가 필요 없다. |
| B16 **완료** | `AgentAnimationEventProxy.cs:20-21` | `_controller`는 Awake에서 항상 채워진다. |
| B17 **완료** | `Managers/PlayerManager/PlayerSpawnManager.cs:32`, `:37`, `RunPlayerSpawner.cs:24` | Player가 있는 동안만 호출한다. `_playerParent`는 비어 있어 부모 검사도 늘 참이다. |
| B18 **완료** | `UIDialogueController.cs:32-33`, `:46-47`, `HealthViewComposition.cs:23`, `:31`, `StaminaViewComposition.cs:23`, `:31`, `LoadingUI.cs:23-24` | Inspector로 연결했거나 항상 있는 대상에 `?.`와 null 검사를 붙였다. |
| B19 **완료** | `CameraFollow2D.cs:66` | 필수 컴포넌트인 카메라와 직교 여부를 매번 확인한다. |
| B20 **완료** | `ScenePlayerManager.cs:16-21`, `ArrowTrapLauncher.cs:35-38` | 중복 배치와 빈 참조를 로그로 막는다. Unity 오류로 충분하다. 둘 다 지웠다. |
| B21 **완료** | `BossController.cs:21`, `:43`, `:88` | 피격 깜빡임을 따로 켜고 끈다. 오브젝트를 끄면 컴포넌트도 함께 꺼진다. Cinder Prefab에서 꺼져 있던 컴포넌트는 켜 두었다. |
| B22 **완료** | `HealthView.cs:12`, `HealthViewComposition.cs:7`, `StaminaViewComposition.cs:7`, `BossAttackSO.cs:66` | 쓰지 않는 필드, 실행 중에만 쓰는데 Inspector에 드러난 필드, 아무도 받지 않는 반환값. |
| B23 **완료** | `TrapContactDamage` | 대상의 Collider가 여러 개인 경우를 세지만, 대상인 Player의 Collider는 하나다. |

## 5. C. Managers가 없을 때를 위한 검사

런타임 파일 23개, 27곳에 `Managers.Instance == null` 또는 `?.` 검사가 있다. 주석의 이유는 "맵 Scene을 Run 없이 그대로 Play하는 경우"다.

**지금은 이 이유가 거의 성립하지 않는다.**

- 맵을 바로 Play하면 `FixedMapPlayModeStarter`가 Title부터 실행하므로 Managers가 항상 있다. 메뉴에서 이 기능을 껐을 때만 예외다.
- 검사가 있어도 끝까지 동작하지 않는다. `ReturnHazard.cs:13`, `MapEdgeExit.cs:13`, `HazardReturnPoint.cs:11`, `FallingPlatform.cs:63`, `OneTimePickup.cs:42`, `PlayerInteractionHandler.cs:56`, `PlayerController.cs:47`은 검사 없이 쓴다.
- 해제 쪽까지 짝을 맞추느라 `if (_sound == null) return;` 같은 두 번째 검사가 붙는다.

Managers 없이 Player를 쓰는 Scene은 `SPUM_Player_Test`, `RoomTemplateMovementSample`이다. 둘 다 빌드에 없다.

| 선택 | 결과 |
| --- | --- |
| **모두 삭제(추천)** | 27곳과 짝 검사, `AllAbilitiesUnlocked`가 사라진다. 위 세 Scene은 단독 Play에서 오류가 난다. |
| Player Prefab 것만 유지 | `PlayerSetup`, `PlayerSoundEmitter`, `PlayerHitFeedback`, `PlayerUpgradeApplier`만 남긴다. 시험 Scene은 계속 쓸 수 있다. |
| 유지 | 새 컴포넌트를 만들 때마다 같은 검사를 계속 붙여야 한다. |

**완료.** 모두 삭제했다. 끌 때 실행되는 검사도 종료 시험에서 필요한 것이 없어 함께 지웠다. 변경과 검증은 [고정 맵 로그](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#29-managers-검사-삭제)에 있다.

`AgentPlayerConnection`의 `ScenePlayerManager` 우선 연결도 같은 문제라 `ScenePlayerManager`와 함께 지웠다.

## 6. D. 런타임 탐색

| 번호 | 위치 | 문제 | 제안 |
| --- | --- | --- | --- |
| D1 **완료** | `Managers/CameraManager/CameraManager.cs:50-72`, `:84-105` | `Camera.main` → Prefab 생성 → `FindFirstObjectByType` 순서로 찾고, 없는 컴포넌트는 붙인다. Play Scene에 필요한 것이 모두 있어 뒤 단계는 쓰이지 않는다. | 카메라가 Awake에서 스스로 등록한다. `MapRoot`와 같은 방식이다. 파일이 절반 이하로 준다. |
| D2 **완료** | `Managers/LightingManager/LightingManager.cs:38-47` | Play Scene과 맵에 전역 조명이 없어 매번 찾다가 실패하고 새로 만든다. | Play Scene에 Global Light 2D를 하나 두고 `LightingManager`를 지운다. |
| D3 **완료** | `FSM/Boss/Controller/BossController.cs:21` | `GetComponentInChildren`으로 깜빡임 컴포넌트를 찾는다. | B21과 함께 지운다. |
| D4 **완료** | `FSM/Agent/Handler/AgentDamageFlash.cs:25` | `GetComponentInParent`로 체력을 찾는다. | Inspector 참조로 바꾼다. |

함정이 부딪힌 Collider의 부모에서 `IDamageable`이나 `PlayerController`를 찾는 코드(`TrapContactDamage.cs:21`, `ArrowTrapProjectile.cs:43`, `SpikeHeadTrap.cs:109`, `FallingPlatform.cs:58`)는 충돌 대상 확인이라 위반으로 세지 않았다. 다만 가시와 출구는 `IsCurrentPlayer`를 쓰므로 방식이 두 가지다.

## 7. E. 중복과 확장

### 7.1 고치면 좋은 구조

| 번호 | 위치 | 문제 | 제안 | 시점 |
| --- | --- | --- | --- | --- |
| E1 **완료** | `GroundedMonsterPatrolState`, `GroundedMonsterReturnState` | 도착 판정, 이동, 종료 코드가 같고 목적지만 다르다. | 목적지로 걷는 State 하나로 합친다. | 낭떠러지 회피 전 |
| E2 **완료** | `GetHitTransition:22`, `AgentDamageFlash:34`, `MonsterSoundEmitter:34`, `PlayerSoundEmitter:67`, `PlayerHitFeedback:28` | 체력 감소를 다섯 곳이 각자 계산한다. 치명타를 피격으로 볼지도 달라, 죽을 때 소리는 피격음과 사망음이 함께 난다. | `Health`에 피해와 사망 이벤트를 하나씩 둔다. | B와 함께 |
| E3 **완료** | `GroundedMonsterAttackEndTransition:31`, `GroundedMonsterStateFactory:64` | 공격 뒤와 피격 뒤의 다음 State 규칙이 똑같이 두 번 있다. | Factory의 함수 하나를 함께 쓴다. | E1과 함께 |
| E4 **완료** | `BossAttackSO.cs:34` | 후속 공격이 경로 미리보기를 구현했을 때만 복제한다. 미리보기 없이 상태를 가진 후속 공격을 만들면 원본 에셋이 바뀐다. | 후속 공격은 항상 복제한다. | 새 보스 전 |
| E5 | `Managers/UIManager/InGameUI/HUD/HealthUI/`, `StaminaUI/` | View, ViewModel, Composition 6개가 이름과 시간만 다르다. | 비율 막대 View 하나와 연결 클래스 두 개로 줄인다. | 지도 UI 전 |
| E6 **완료** | `AdventureRunManager.cs:91`, `:109`, `:139` | `IsTraveling`을 켜고 절차를 실행한 뒤 끄는 코드가 세 번 나온다. | 절차를 받는 코루틴 하나로 합친다. | B와 함께 |
| E7 **완료** | `BossDefeatRecord.cs` | 처치 기록, 체크포인트 등록, 처치한 보스 끄기를 함께 맡는다. | 보스 끄기를 새 클래스로 나눈다. `ProgressStateObjects`로 옮기면 처치를 기록하는 순간 보스가 꺼져 사망 연출이 끊긴다. | 새 보스 전 |
| E8 **완료** | `InGameUI.cs:32` | `SetHUDActive`가 HUD 표시와 게임 정지를 함께 한다. 이름만 보고는 알 수 없다. | 정지는 대화창이 직접 요청한다. | B와 함께 |
| E9 **완료** | `SawPatrol:27`, `SpikeHeadTrap:47`, `FallingPlatform:45` | 부모가 움직이는 경우를 위한 시작 위치 계산이 세 번 나온다. 랜덤 맵용이며 고정 맵에서는 필요 없다. | `transform.position`으로 바꾼다. | 떨어지는 발판 작업 전 |
| E10 **완료** | `Managers/PlayerManager/PlayerManager.cs` | 실제 Player 관리 클래스 이름이 `TestPlayerManager`이고 파일 이름과도 다르다. | `PlayerManager`로 바꾼다. | B와 함께 |
| E11 **완료** | `GroundedBossAnimator.cs:7-10` | 파라미터 이름을 상수로 둔다. 다른 Animator는 데이터 SO에서 읽는다. | 새 보스를 만들 때 한쪽으로 맞춘다. | 새 보스 전 |
| E12 **완료** | `FlyingProjectileAttackSO`, `GroundedMonsterProjectileAttackSO`의 `OnFrame` | 각도를 구해 탄환을 만들고 초기화하는 코드가 같다. | 발사 코드 하나로 합친다. | 묶음 8 |
| E13 **완료** | `AgentAnimator`, `PlayerAnimator`, `GroundedMonsterAnimator`, `FlyingMonsterAnimator` | 파라미터 해시를 enum과 Dictionary로 찾는다. 보스는 해시 필드만 두고 같은 일을 한다. | 보스 방식으로 맞춘다. | 묶음 8 |

### 7.2 앞으로 할 작업을 넣어 본 결과

| 예정 작업 | 기존 코드 수정 | 판단 |
| --- | --- | --- |
| 레버, 목책 문, 도개교 | 없음. 레버는 `IInteractable`, 조건은 `ProgressCondition`, 결과는 `ProgressReaction`을 새로 구현한다. | 좋음 |
| 지름길 문 | 없음. `MapDoor`와 `DoorLock`이 준비돼 있다. | 좋음 |
| 부서지는 벽 | 없음. `IDamageable`을 구현하고 공격 대상 레이어에 더한다. | 좋음 |
| 콤보 단계 해금 | `PlayerAttackContext`에 능력 조회를 더하고 콤보 공격의 입력 처리에 조건을 건다. | 보통 |
| 새 지상·비행 몬스터 | 없음. Prefab, 데이터, 필요하면 새 공격 SO만 만든다. | 좋음 |
| 서 있는 거인 보스 | 새 `BossCombatSetup`, Factory, 공격 SO. 공용 Controller는 그대로다. | 좋음 |
| 2페이즈 최종 보스 | `BossEndingTrigger`가 체력 하나만 본다. 페이즈마다 보스가 다르면 종료 조건을 새로 정해야 한다. | 설계 필요 |
| 새 저장 항목 | `WorldState`, `WorldStateData`와 버전 번호. | 보통. G1 참고 |

## 8. F. 호출되지 않는 코드

| 번호 | 대상 | 제안 |
| --- | --- | --- |
| F1 **완료** | 게임 오버 경로: `AdventureRunManager._respawnOnDeath`, `RunState.Failed`, `GameManager.TriggerGameOver`, `NotifyDialogue`, 게임 오버 문구 에셋 | 리스폰이 항상 켜져 있어 실행되지 않는다. 쓸 계획이 없으면 지운다. |
| F2 **완료** | `SceneFlowManager.RestartGame` | 삭제 |
| F3 **완료** | `CameraFollow2D.ClearBounds`, `Offset`, `Target` | 삭제 |
| F4 **완료** | `ISaveStorage.Delete`, `ISaveStorage.Exists` | 인터페이스에서 뺀다. `Exists`는 구현 안에서만 쓴다. |
| F5 **완료** | `InGameUI.Notification` | 삭제. 알림은 이벤트로 전달된다. |
| F6 | `ParallaxLayer`, `TrapBullet*`, `PooledTrapBullet`, `GoalTrigger`, `SpikedBallSwing`, `FireTrap` | `ParallaxLayer`는 쓰는 곳이 없어 지웠다. `TrapBullet*`과 `PooledTrapBullet`은 쓰던 `SampleScene`을 지워 쓰는 곳이 없어 탄환 Prefab과 함께 지웠다. `FireTrap`은 `Castle_C3`에서 쓴다. `GoalTrigger`와 `SpikedBallSwing`은 빌드 맵에 없어 랜덤 맵과 함께 둔다. |
| F7 | `CheckpointAnimatorIndicator`, `ShortcutDoorLock`, `ShortcutDoorSpriteIndicator`, `MapDoor` | **사용 중.** 지름길 문과 체크포인트가 빌드 맵에서 쓴다. `ShortcutDoorSpriteIndicator`는 지웠다. |
| F8 | `SoundManager.SetVolume`, `GetVolume` | **유지.** 9단계 옵션 창에서 쓴다. |
| F9 | `Map/MapRuntime/`, `Map/RoomTemplates/`, `MapManager` | **유지.** 랜덤 맵은 보류 상태로 보존한다. |
| F10 **완료** | `DialogueSequencePlayer.Play`의 종료 콜백과 반환값 | 삭제 |

## 9. G. 저장, 데이터 보호, 표기

| 번호 | 내용 | 제안 |
| --- | --- | --- |
| G1 | 데이터 버전이 다르면 저장 전체를 버린다(`SaveService.cs:45`). 배포 뒤 항목을 더하면 이전 진행이 사라진다. | 개발 중에는 유지한다. 배포 전에 버전 변환이 필요한지 정한다. |
| G2 **완료** | 저장 파일을 바로 덮어쓴다(`JsonFileSaveStorage.cs:38`). 쓰는 도중 꺼지면 파일이 깨져 이어하기가 사라진다. 실제로 일어날 수 있는 외부 실패다. | 임시 파일에 쓴 뒤 교체한다. |
| G3 **완료** | 획득과 보스 처치가 저장을 두 번 한다. 기록이 먼저라 그 사이 꺼지면 물건은 없고 획득 지점만 사라진다(`OneTimePickup.cs:43-44`). | 획득과 기록을 한 번에 저장한다. 순서만 바꾸면 강화 조각을 두 번 얻을 수 있다. |
| G4 | 데이터 SO 25개의 수치가 public 필드라 실행 중에 에셋을 바꿀 수 있다. 바꾸는 코드는 없다. | 새 데이터는 `[SerializeField] private`와 읽기 속성으로 만든다. 기존 것은 고칠 때 함께 바꾼다. |
| G5 **완료** | `namespace`가 없는 파일은 3개다(`DialogueDataSO`, `IInteractable`, `NPCDialogue`). 필드 이름의 `_`, 접근 제한자, `#region`, 주석 위치도 파일마다 다르다. | 기능 수정과 섞지 않고 표기만 따로 정리한다. |

G2와 G3의 변경과 검증은 [진행 시스템 진행 현황](../Progression/Progression_Progress.md#현재-상태)에 있다. 강제 종료 시험은 하지 않았다.

## 10. 잘 된 점과 지우면 안 되는 코드

**잘 된 점**

- **전이 규칙이 State 밖에 있다.** 능력 해금은 `AbilityGatedTransition`으로 감싸기만 한다. 벽 점프도 기존 State를 고치지 않고 추가됐다.
- **공격 전략이 분리돼 있다.** 원본 SO를 개체마다 복제해 원본에 상태가 남지 않는다. 후속 공격 복제 누락(E4)도 수정했다.
- **몬스터와 보스 조립이 나뉘어 있다.** Controller는 실행만 하고 종류별 부품은 Setup과 Factory가 만든다.
- **진행 시스템의 조건과 결과가 나뉘어 있다.** 새 조건과 새 결과를 서로 모른 채 더할 수 있다.
- **화면 전환 절차가 나뉘어 있다.** 맵 이동, 리스폰, 가시 복귀가 각각 한 클래스이고 화면 가림을 함께 쓴다.

**방어 코드처럼 보이지만 필요한 코드**

| 위치 | 이유 |
| --- | --- |
| `JsonFileSaveStorage.cs:25-32` | 파일 읽기는 실제로 실패할 수 있다. |
| `MapRoot.cs:35` | 입장 위치 오타를 로그 하나로 알린다. 규칙이 허용한 방식이다. |
| `BossHealthBarSource.cs:70` | Title로 갈 때 체력 바가 먼저 파괴될 수 있다. |
| `CameraFollow2D.cs:30` | 리스폰하는 동안 추적 대상이 없다. |
| `MonsterController.cs:37`, `:61`, `BossController.cs:36`, `:81` | 처치한 보스처럼 `Start` 전에 꺼지는 개체가 있다. |
| `HitStopService.cs:24` | 그사이 일시정지가 바꾼 시간 배속을 지킨다. |
| `AgentAnimator.cs:30` | 빈 이름을 등록하지 않아야 사용할 때 오류로 드러난다. E13을 정리하며 없앴고, 이제 잘못된 이름은 Unity 경고로 드러난다. |
| `GameManager.cs:13`, `:20` | 겹친 정지 요청에서 상태를 지킨다. |
| `DialogueSequencePlayer.cs`의 `Cancel` | 대화 중에 게임을 끄면 대화창이 먼저 파괴된다. |

## 11. 권장 순서

1. **A1~A4 버그.** 수정했다.
2. **B, D, F1~F5와 E2, E6, E8, E10.** 끝났다. 변경과 검증은 [FSM·전투](../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#478-불필요한-코드-정리와-피해사망-이벤트), [Managers·카메라·UI](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#17-managers카메라ui-코드-정리)에 있다.
3. **남은 항목.** [남은 정리 계획](Work/Code_Rule_Followup_Plan.md)의 남은 네 묶음을 마일스톤의 관련 작업 앞뒤에서 한다.

## 12. 확인하지 못한 점

- 삭제 제안의 안전성은 호출처와 에셋 값으로만 판단했다. 고칠 때 묶음마다 Play로 다시 확인해야 한다.
- 빌드한 게임에서는 확인하지 않았다. 재현은 에디터에서 했고 피해와 상호작용은 코드로 일으켰다.
- 성능은 측정하지 않았다.
- Editor 도구(`Assets/Editor/`, `Scripts/Editor/`)는 게임에 들어가지 않아 자세히 보지 않았다.
