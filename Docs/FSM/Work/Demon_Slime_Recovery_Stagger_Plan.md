# 데몬 슬라임 교전 구역·패턴 선택·그로기 계획

## 목표

플레이어가 전투 구역에 완전히 진입하면 양 끝을 막고 카메라를 구역 중앙에 고정한다. 데몬 슬라임은 1초 준비 후 수평 거리에 따라 A·B·C 패턴으로 접근하거나 견제한다. 패턴 사이의 회복과 체력 절반에서 한 번 발동하는 그로기로 반격 기회를 준다.

## 변경 범위

| 스크립트·클래스 | 역할 |
| --- | --- |
| `BossAttackSequenceSO.cs`의 `BossAttackSequenceSO` | 패턴의 단계 순서와 최대 시작 거리를 저장한다. 개별 쿨타임 필드를 제거한다. |
| `BossAttackSO.cs`의 `BossAttackSO` | 개별 공격의 동작·판정·종료 계약을 제공한다. 최대 선택 거리를 Sequence로 옮긴다. |
| `EnemyAttackSO.cs`, 일반 몬스터 공격 SO 및 Handler | 공용 공격 실행 계약에서 `MaxAttackDistance`를 분리해 지상·비행 몬스터의 자동 선택에서 사용한다. |
| `BossEncounter.cs`의 `BossEncounter` | 초기 위치에 고정한 `Arena`로 진입과 도약 경계를 판정한다. Player를 바인딩할 때 몸통 Collider를 확보해 진입 시 수평 범위를 확인한다. |
| `BossEngagement.cs`의 `BossEngagement` | 교전 여부를 UniRx의 `IsEngaged`로 제공하고 `IsReady`로 준비 완료를 판정한다. 최초 교전 때 `Engaged`로 체력 바와 등장음을 알린다. |
| `BossCombatSetup.cs`의 `BossCombatRuntime`, `BossController.cs`의 `BossController` | Runtime이 교전 참조를 전달한다. Controller는 교전 갱신 → 패턴 취소 판단 → FSM 전이 순서와 대상 교체·비활성화 시 정리 순서를 맡는다. |
| `BossArenaBarriers.cs`의 `BossArenaBarriers` | 교전 상태를 구독해 양 끝 장벽의 표시와 충돌을 함께 전환한다. |
| `BossArenaCamera.cs`의 `BossArenaCamera` | 교전 중 `CameraAnchor`를 추적하고 종료 시 Player 추적을 복구한다. |
| `BossAttackHandler.cs`의 `BossAttackHandler` | Sequence의 시작 거리와 단계를 Runner에 등록하고 장착 슬롯을 예약한다. 대상 상실·교체와 그로기에 따른 패턴 종료를 전달한다. |
| `BossAttackSequenceRunner.cs`의 `BossAttackSequenceRunner` | 거리와 직전 첫 공격으로 패턴을 고르고 현재 단계와 공통 회복 시각을 관리한다. `CanApproach`와 패턴별 재사용 시각을 제거한다. |
| `DemonSlimeStates.cs`의 `DemonSlimeIdleState`, `DemonSlimeApproachState` | 대기 상태를 사용하고 걷기 접근 상태를 삭제한다. |
| 신규 `DemonSlimeStaggerState.cs`의 `DemonSlimeStaggerState` | 그로기 진입 시 남은 연계를 끝내고 수평 이동을 정지시키며, `IsHit`와 체류 시간을 관리한다. |
| `DemonSlimeStateFactory.cs`의 `DemonSlimeStateFactory`, `DemonSlimeStateData` | 교전 상태에 따라 `Idle`·`Attack`·`Stagger`·`Death` 전이를 구성한다. 공용 `HitState`의 `Approach` 전이와 `MotorData`를 제거한다. |
| `DemonSlimeCombatSetup.cs`의 `DemonSlimeCombatSetup` | 교전·그로기 의존성과 정지용 Motor를 조립한다. `_motorData`와 보스용 `GroundedMovementHandler2D` 생성을 제거한다. |
| `GroundedMotor2D.cs`의 `GroundedMotor2D` | 기존 `StopHorizontal()`로 `IAgentMovementStop.Stop()`을 구현해 수직 속도를 유지한다. |
| `DemonSlimeAnimator.cs`의 `DemonSlimeAnimator` | 공격 그룹과 그로기 모션에서 벗어난 시점을 제공한다. 걷기 접근에만 쓰던 `SetMoving`을 제거한다. |
| `BossAttackRangeGizmo.cs`의 `BossAttackRangeGizmo` | Inspector에서 연결한 Sequence 이름과 최대 시작 거리를 그린다. |

### 전투 구역과 장벽·카메라

- 두 Scene의 고정된 `BossEncounter` 오브젝트에 `BossArenaBarriers`와 `BossArenaCamera`를 붙인다. 자식으로 `LeftBarrier`·`RightBarrier`·`CameraAnchor`를 둔다.
- `Map_06_BossRoom`은 12×6, 양 끝 X는 14와 26이다. `InGame`은 12×18, 양 끝 X는 −8.78과 3.22다. 장벽 안쪽 면을 `Arena.xMin`·`Arena.xMax`에 맞추고 두께 0.5는 구역 바깥에 둔다.
- 장벽은 구역 높이의 일반 `BoxCollider2D`와 `SpriteRenderer`를 사용한다. 물리 레이어는 `Wall`, 정렬 레이어는 `MapObject`다. 임시 `ExitGatePixel.png`의 교체 후보는 보스방 기둥에 맞춘 석문이다.
- 보스방은 `CameraManager.CurrentFollow`, `InGame`은 Inspector에 연결한 `CameraFollow2D`를 사용한다. `SetTarget(anchor, false)`로 구역 중앙을 향해 보간하고 카메라 확대 비율과 흔들림을 유지한다.

### 공격과 그로기 설정

`DemonSlime.prefab`의 `Attack Sequences` 목록을 아래 세 에셋으로 바꾼다. 최대 시작 거리 초깃값은 각 패턴의 첫 공격에 설정된 현재 거리에서 옮긴다. 패턴 이름과 관계없이 Inspector에 연결된 목록을 선택에 사용한다. `Attack Definitions`의 공격 4개는 그대로 유지한다.

| Sequence | 단계 구성 | 최대 시작 거리 초깃값 |
| --- | --- | ---: |
| `DemonSlimeSequenceA` | Cleave → Cleave → Cleave | 6유닛 |
| `DemonSlimeSequenceB` | JumpAttack → Cleave → Howling | 12유닛 |
| `DemonSlimeSequenceC` | BigAttack → BigAttack | 9유닛 |

- 목록을 바꾼 뒤 단독 Sequence 에셋 `DemonSlimeCleaveSequence`, `DemonSlimeJumpAttackSequence`, `DemonSlimeBigAttackSequence`, `DemonSlimeHowlingSequence`를 삭제한다.
- `DemonSlime.prefab`에서 걷기용 `DemonSlimeMotor.asset` 참조를 제거한다. `DemonSlime_Anim.controller`에서 `Move` 상태와 연결된 전이, `IsMoving` 파라미터를 제거한다.
- 공통 회복은 Prefab의 `_attackInterval` **0.8초**를 사용한다. 그로기 초깃값은 **최대 체력 50%**, **1.0초**로 두고 `DemonSlime_Anim.controller`의 `Stagger`·`IsHit`와 `DemonSlime_Hit.anim`으로 표현한다.

## 동작 규칙

| 상황 | 처리 |
| --- | --- |
| 교전 전 | 두 장벽을 열어 둔다. 살아 있는 Player가 구역 안에 있고 몸통 Collider의 좌우 끝이 모두 경계 안으로 들어와야 한다. 경계에 걸친 채 돌아서면 계속 대기한다. |
| 교전 시작 | 완전 진입한 프레임에 장벽을 닫고 카메라 고정을 시작한다. 최초 교전 때 체력 바와 등장음을 알린다. |
| 교전 준비 | Inspector의 `Preparation Time` 동안 보스는 Idle에 머문다. 게임 시간 기준으로 계산해 일시정지 중에는 진행하지 않는다. Player 이동·점프·공격을 허용한다. 패턴 종료 후 공통 회복과 별도로 관리한다. |
| 교전 유지 | 점프로 인한 일시적인 Y 범위 이탈은 교전을 끝내지 않는다. 장벽과 카메라 고정은 회복·그로기 중에도 유지한다. |
| 새 패턴 시작 | 교전 중 공통 회복·접지·Animator 조건을 확인해 패턴의 준비 모션을 시작한다. 조건을 충족할 때까지 `Idle`에서 대기한다. |
| 패턴 선택 | `abs(Player.x - Boss.x)`가 최대 시작 거리 이내인 Sequence를 후보로 삼는다. 직전에 시작한 패턴과 첫 공격 SO가 다른 후보가 있으면 그 후보만 남기고, 남은 후보 중 하나를 균등하게 무작위로 고른다. 후보가 하나면 같은 첫 공격을 반복할 수 있다. |
| 패턴 진행·종료 | 이어지는 단계는 접지·Animator 조건이 맞으면 거리를 다시 확인하지 않고 설정 순서대로 시작한다. 마지막 단계가 끝나면 `Idle`로 돌아가 공통 회복을 시작한다. |
| 그로기 진입 | 교전 중 체력 50% 이하에서 생존했고 그로기를 사용하지 않았으면 접지한 대기 상태 또는 공격 단계 종료 시점에 진입한다. 도약은 착지 모션을 마친 뒤, 착지 시간 초과 시에는 실제로 접지한 뒤 진입한다. `Idle`과 `Attack`의 전이는 사망 → 그로기 → 다음 단계·새 패턴 순서로 평가한다. `DemonSlimeStaggerState` 진입 시 Handler가 남은 연계를 끝내고 그로기 기회를 소모한다. |
| 그로기 종료 | 정해진 시간이 지나면 `IsHit`를 해제하고 `Idle`로 돌아가며, 이 시점부터 공통 회복을 다시 시작한다. 그로기 동안 피해를 받을 수 있고 추가 피격과 관계없이 같은 시각에 끝난다. 새 패턴은 Animator가 그로기 모션을 벗어난 뒤 예약한다. |
| 중단·사망 | 사망 전이가 우선한다. 보스 또는 Player 사망, 대상 상실·교체, 보스 비활성화 시 패턴을 취소하고 장벽과 카메라 고정을 해제한다. 같은 보스 개체의 최초 교전 이력과 그로기 사용 여부는 유지한다. 맵 재로드 시 장벽은 열린 상태로 시작한다. |

공격 단계 종료는 전략의 완료 결과를 사용한다. 그로기는 Hit 클립의 Animation Event와 관계없이 정해진 시간으로 끝낸다. 이미 발사된 투사체는 해당 투사체의 수명을 따른다.

## 핵심 단계

- [x] 보스 공격 SO에서 시작 거리를 Sequence로 옮기고 Handler·Runner·Gizmo에 연결한다. 거리·직전 첫 공격에 따른 선택과 공통 회복을 적용한다. Prefab에 A·B·C를 연결하고 단독 Sequence 4개를 삭제한다.
- [x] 완전 진입에 따른 교전 시작과 준비 시간을 적용한다. 보스방에 장벽과 카메라 고정을 연결하고 교전 종료 시 해제한다. Handler·Runner의 구역 이탈 처리를 제거한다.
- [ ] InGame에 장벽과 카메라를 연결하고 독립 실행을 다시 확인한다.
- [ ] 교전 준비가 끝난 뒤 `Idle`에서 패턴 예약과 공통 회복 대기를 처리한다. `Approach`와 걷기 의존성을 제거하고 정지 처리를 Motor로 연결한다.
- [ ] 현재 공격 단계의 정상 종료와 그로기 전이, 그로기 진입 시 패턴 종료를 연결하고 Prefab에 그로기 설정을 적용한다.
- [ ] 보스방에서 대표 흐름을 확인하고 실제 검증 결과를 구조 문서·진행 현황·로그·결과 문서에 반영한다.

## 검증 기준

- Unity 컴파일과 `DemonSlime.prefab`의 참조를 확인한다. A·B·C 세 Sequence와 네 Attack SO가 모두 연결되고, 패턴 목록에 빈 칸·Missing Script·끊긴 참조가 없어야 한다. Gizmo는 세 패턴의 시작 거리를 표시해야 한다. 일반 몬스터의 공격 선택과 쿨타임도 확인한다.
- 완전 진입 전에는 되돌아갈 수 있다. 진입 시 Player가 끼지 않고 장벽이 닫히며 체력 바와 등장음이 한 번 나온다. 준비 중 Player 조작이 가능하고 보스의 첫 공격은 준비 시간이 지난 뒤 시작한다.
- 16:9·16:10에서 고정 카메라에 양쪽 경계와 보스가 들어오고 흔들림 후 기준 위치로 복귀한다. 걷기·점프·Dash·넉백으로 장벽을 통과하거나 Dash에 갇히지 않는다. 양 끝에서 실제 최대 수평 거리와 B의 접근을 확인한다.
- 양측 사망·보스 비활성화 시 표시와 충돌이 함께 해제되고 대상 교체 중 새 Player를 밖에 가두지 않는다. 재도전 및 처치 기록이 있는 맵 진입 시에도 통로가 열려 있어야 한다.
- 거리 6 이하에서 A 다음에는 B·C, C 다음에는 A·B가 무작위로 나오고, 같은 첫 공격이 연속되지 않는다. `9 < 거리 ≤ 12`에서는 B만 가능하고 연속 선택돼도 마지막 단계 뒤 공통 회복만 적용된다. C의 두 BigAttack 사이에 플레이어가 각 타격을 알아보고 회피할 수 있는지와, 0.8초 공통 회복이 반격 기회로 충분한지 확인한다.
- 가상 입력으로 50% 위의 피격과 도약 중 50%를 통과하는 피격을 비교한다. 착지 모션 뒤 한 번 그로기에 들어가고 남은 단계는 종료된다. 추가 피해로 종료 시각이 밀리지 않고 치명타는 사망으로 이어져야 한다. 그로기 1초와 이후 공통 회복 0.8초 동안 반격할 수 있는지, Hit 모션이 끝난 뒤 대기가 길게 느껴지는지 확인한다.
- `Map_06_BossRoom`에서는 `FixedMapPlayModeStarter`가 시작한 Run의 Player와 카메라를 사용한다. `InGame`에서는 Managers 없이 Scene의 Player와 카메라로 교전한다.
- [AI 협업 개발 절차의 Play 검증](../../AI_Assisted_Development_Workflow.md#7-실제-동작-검증)을 따른다. 가상 입력과 장치를 정리하고 Play를 종료한 뒤 Scene·저장 파일 변경 여부를 확인하고 원래 Scene으로 돌아간다.
