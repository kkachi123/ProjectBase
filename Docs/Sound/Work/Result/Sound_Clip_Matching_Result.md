# 사운드 Cue 점검과 상황별 클립 매칭 결과

Cue 클립을 Editor 창에서 듣고 고르도록 바꾼 뒤, 대상마다 무작위로 나던 소리를 상황마다 정한 소리로 나누고, 적중 소리를 맞은 쪽이 내도록 정리했다. 세 계획(Cue 점검 창, 공격·발걸음 클립 지정, 피격 소리 정리)을 한 흐름으로 진행했다. [사운드 구조](../../Architecture/Sound_Architecture.md) · [점검 창 사용법](../../Architecture/Sound_Architecture.md#사용법)

## 변경 전후

| 항목 | 작업 전 | 작업 후 · 효과 |
| --- | --- | --- |
| Cue 점검 | 매칭표 문서에서 클립 경로를 찾아 Project 창에서 하나씩 들었다. | `Window/Custom/Sound Cue Auditor`에서 모든 Cue의 현재 클립과 후보를 듣고, 후보를 넣거나 바꾸고, 확인 여부를 기록한다. 기록은 Editor 전용 `SoundCueReview`가 원본이며 매칭표는 삭제했다. |
| 몬스터·보스 공격음 | 대상마다 공격 Cue 하나에서 클립을 무작위로 골랐다. | 공격 SO가 자기 시작음(`_startSound`)을 가진다. `EnemyAttackHandler`가 `IEnemyAttackEvents.AttackBegan`으로 시작한 공격을 알리고 `MonsterSoundEmitter`가 그 Cue를 낸다. 새 공격은 SO에 Cue만 지정한다. |
| 보스 타격·후속 공격 | 공격 시작 때만 소리가 났다. | 보스 지상 공격 공용 기반 `GroundedBossBoxAttackSO`의 `_impactSound`가 타격 적용 순간(점프는 실제 착지)에 난다. 검기·어깨 탄환·FlyingEye 탄은 `ProjectileDataSO`의 발사음·적중음을 `AgentProjectile2D`가 발사·충돌 때 낸다. |
| 발걸음 | 두 클립 중 무작위였다. | 이동 클립 Event가 발 번호를 넘기고 `PlayerSoundEmitter`가 발마다 정한 Cue를 낸다. |
| 적중·피격 | 때린 Player가 대상과 관계없이 같은 적중음을 냈고, 맞은 쪽은 살아 있을 때만 피격음을 냈다. | 때린 쪽은 휘두르기 소리만 내고, 맞은 쪽이 자기 피격 타격음을 낸다. 처치 타격에도 내며 사망음이 함께 난다. 피격 목소리는 두지 않았다. |
| Cue 구성 | 35개. 일부 Cue에 여러 클립이 무작위로 섞였다. | 50개. 상황마다 클립 하나씩 둔 Cue로 나눴고, 여러 클립인 Cue는 Player 휘두르기만 남았다. SpikeHead 충돌음과 Player 적중음 Cue는 삭제했다. |

점검 창은 재생(`EditorSoundPreview`), 점검 기록(`SoundCueReview`), Cue 클립·음량 변경과 Import 규칙 적용(`SoundCueClipApplier`), 창 화면(`SoundCueAuditorWindow`)으로 나눴다. 재생 방식(`SoundCue`가 클립 목록에서 무작위로 고르는 구조)은 바꾸지 않고 Cue를 나누는 것으로 1대1 매칭을 만들었다.

## 검증

- 점검 창에서 재생·정지, 후보 추가·교체와 Undo, 음량 변경, Import 규칙 적용을 확인한 뒤 시험한 Cue를 되돌렸다. 사용자가 이 창으로 모든 Cue의 클립을 골라 확인 표시를 마쳤다.
- 공격음은 Play 실제 교전에서 Goblin·Skeleton·FlyingEye 공격 7종과 보스 4종이 각자의 클립을 냈고, 보스 연계 공격은 단계마다 냈다. 발걸음은 0번 발과 1번 발이 정한 클립을 번갈아 냈다. [공격음 검증](../../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#465-적-공격-시작음을-공격-so로-이동)
- 보스방 교전에서 Cleave·Howling·BigAttack의 타격 프레임과 JumpAttack 착지의 타격음, 검기·어깨 탄환의 발사·적중음을 확인했다. 맵 5에서 FlyingEye 탄의 발사·적중음을 확인했다. [타격음 검증](../../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#466-보스-타격음과-투사체-발사적중음)
- 피격은 Player가 Goblin·FlyingEye·Skeleton·보스를 때릴 때 휘두르기와 대상 피격음만 났고, 처치 타격에서는 피격음과 사망음이 함께 났다. Player가 함정·보스에 맞을 때 `SFX_Damaged`, 사망할 때 `SFX_Damaged`와 사망음이 났다.
- 모든 확인 후 Cue 50개에 빈 Cue가 없고, 삭제한 Cue를 참조하는 Scene·Prefab·코드가 없다. Play 종료 후 Scene 변경은 없었고 저장 파일은 백업으로 되돌렸다.
