# 진행 시스템 개발 진행 현황

월드 상태·저장·능력 해금처럼 플레이 진행을 기록하고 이어 주는 시스템의 개발·검증 상태를 정리한다. 동작 기준은 [게임 기획서 5절](../GameDesign/Game_Design_Document.md#5-시스템), 단계 일정은 [2차 완성본 제작 마일스톤](../GameDesign/Second_Build_Milestones.md)을 따른다.

## 현재 상태

> 2026-12-10 1주 차 진행 시스템을 완료했다. [결과](Work/Result/Progression_System_Week1_Result.md) · [구조](Architecture/Progression_Architecture.md)
>
> 2026-12-10 2주 차 그레이박스 지역에서 지름길·보스 처치 기록과 능력별 NPC 대사를 추가했다. [결과](../Map/Fixed_Map/Work/Result/Greybox_Region_Week2_Result.md)
>
> 2026-12-10 3주 차 장비 획득·적용과 획득 알림·저장 표시를 추가했다. [결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md)
>
> 2026-12-23 장비를 무기·체력 조각으로 바꿨다. Title의 새 게임부터 두 조각 획득, 같은 조각 2개(+2), 맵 재입장, 사망, 이어하기, 강화 화면, 실제 피해량을 Play에서 확인했다. 저장 형식이 바뀌어 이전 저장은 이어할 수 없다.
>
> 2026-12-23 저장 도중 꺼져도 이전 저장이 남게 하고, 획득과 기록을 한 번에 저장하게 했다. 시험 파일로 첫 저장, 덮어쓰기, 쓰다 만 임시 파일, 잠긴 파일을 확인했다. Play에서는 능력·조각·보스 처치마다 저장이 한 번인 것과 Title의 이어하기를 확인했다. 실제 강제 종료와 빌드는 확인하지 않았다.

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Run 역할 분리 | 완료 | `AdventureRunManager`의 절차를 맵 진입·Player 생성·이동·리스폰·화면 전환 클래스로 나눴다. 기존 Run 흐름 Play 회귀 확인. [Scene 로드 구조](../Map/Fixed_Map/Architecture/Fixed_Map_Scene_Loading_Architecture.md) |
| 월드 상태·저장 | 완료 | `Managers.World`가 능력·1회성 기록·체크포인트를 보관하고, `Managers.Save`가 변경 때마다 `save.json`에 저장한다. 함께 바뀐 내용은 한 번에 저장한다. 에디터 맵 바로 Play는 저장하지 않는다. |
| 체크포인트 회복 | 완료 | `MapCheckpoint`가 닿을 때 체력을 회복하고 체크포인트를 월드 상태에 등록·저장한다. 그림은 룬석이고, 현재 체크포인트 표시는 룬석 움직임 작업에서 다시 연결한다. 리스폰은 월드 상태의 체크포인트를 쓴다. |
| 새 게임·이어하기 | 완료 | Title의 새 게임은 월드 상태·저장을 비우고(저장이 있으면 확인창), 이어하기는 저장된 체크포인트에서 시작한다. 저장이 없으면 이어하기 버튼을 숨긴다. |
| Dash 해금 | 완료 | Dash 전이 3곳을 `AbilityGatedTransition`으로 감싸 월드 상태의 해금 여부를 확인한다. F5의 `AbilityPickup` 상자를 열면 해금·기록·저장되고 다시 나타나지 않는다. |
| 지름길 문 기록 | 완료 | `ShortcutDoorLock`이 여는 쪽 문을 처음 통과할 때 `Shortcut/Id`를 기록한다. 두 맵의 문이 같은 기록을 보고, 리스폰·이어하기 후에도 열려 있다. |
| 보스 처치 기록 | 완료 | `BossDefeatRecord`가 처치를 기록하고 보스방 입장 위치를 체크포인트로 등록한다. 이어하기는 보스 없는 보스방에서 시작한다. 엔딩으로 끝나는 최종 보스는 기록하지 않는다. 기록 키는 `Boss/프로필 Id`라 다른 맵에서도 확인할 수 있다. |
| 강화 조각 | 완료 | `UpgradePickup`이 얻은 조각 Id를 월드 상태에 더하고(같은 조각은 얻은 수만큼 기록), `PlayerUpgradeApplier`가 공격력·최대 체력에 반영한다. 무기 조각과 체력 조각 모두 하나당 +1이다. 숲에는 무기 조각 1개와 체력 조각 3개, 마을 V4에는 체력 조각 1개를 놓았다. 나머지는 마을·성 배치 때 놓는다. |
| 획득 알림·저장 표시 | 완료 | 획득 지점이 `ProgressNotifications`로 알림 문구를 보내 HUD에 띄운다. `SaveService.Saved` 때 HUD 오른쪽 아래에 "저장됨"을 잠깐 표시한다. |
| 상태별 NPC 대사 | 완료 | `NPCDialogue`가 `DialogueSelector` 구현이 고른 대사를 재생한다. 안내 NPC는 `AbilityDialogueSelector`로 Dash 해금 전후 대사를 바꾼다. |
| 진행 조건 | 진행 중 | 보스 처치 조건(`BossDefeatedCondition`)으로 F6의 등불과 배경음을 바꾸고, 레버 조건(`LeverPulledCondition`)으로 F4 목책 문, C3 도개교, C3 → C1 성문을 연다. 지름길 조건(`ShortcutOpenCondition`)은 문 그림을, 벽 조건(`WallBrokenCondition`)은 숨은 방의 벽과 가림막을 바꾼다. 능력 조건(`AbilityUnlockedCondition`)은 V2 뒷문을 열고 제단의 금빛 검을 드러낸다. 여러 조건을 묶는 조건은 납골당 보스를 만들 때 더한다. |
| 벽 점프 해금 | 완료 | V5 통로의 작은 종(`AbilityPickup`)이 벽 점프를 해금하고 기록한다. 다시 들어가도 나타나지 않는다. |
| 콤보 단계 해금 | 구현 완료/검증 필요 | V2 제단의 금빛 검(`GoldenSwordPickup`)이 능력 `ComboFinisher`(3단 베기)를 해금해 지상 콤보의 3타를 연다. 실제 세이브 파일로 이어하기 확인이 남았다. 동작은 [FSM 진행 현황](../FSM/FSM_Progress.md)에서 다룬다. |
| 맵 방문 기록 | 미시작 | 지도 화면이 쓸 맵 연결 데이터와 방문 기록을 저장한다. |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분한다.

월드 상태는 맵 Scene 이름으로 기록하므로, 맵 이름을 바꾸거나 지우면 이전 저장 파일은 쓸 수 없다. 이때 데이터 버전을 올린다(현재 6).

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 `Architecture/`에 구조 문서로 추가하고, 이 문서의 현재 상태 표에서 연결한다.
