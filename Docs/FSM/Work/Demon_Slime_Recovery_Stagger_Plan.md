# 데몬 슬라임 교전 구역·패턴 선택·그로기 계획

## 목표

플레이어가 전투 구역에 완전히 진입하면 양 끝을 막고 기존 배율로 구역 안에서 플레이어를 수평 추적한다. 데몬 슬라임은 1초 준비 후 거리에 맞는 공격으로 접근하거나 견제하며 패턴 사이의 회복과 설정 체력 비율에서 한 번 발동하는 그로기로 반격 기회를 준다.

## 변경 범위

### 전투 구역과 카메라

| 파일 | 역할 |
| --- | --- |
| 신규 `BossArena.cs` | Scene에 고정된 전투 구역의 월드 경계와 편집용 Gizmo를 제공한다. |
| `BossEncounter.cs` | Inspector로 연결한 `BossArena`를 사용해 Player 진입과 보스 몸통을 고려한 도약 목표 X를 판정한다. 보스 초기 위치 기준 오프셋과 크기를 제거한다. |
| `BossEngagement.cs` | UniRx의 `IsEngaged`로 교전 상태를 제공하고 `IsReady`로 준비 완료를 판정한다. 최초 교전 때 `Engaged`로 체력 바와 등장음을 알린다. |
| `BossCombatSetup.cs`, `BossController.cs` | Runtime이 교전 참조를 전달한다. Controller는 교전 갱신 → 패턴 취소 판단 → FSM 전이 순서와 대상 교체·비활성화 시 정리를 맡는다. |
| `BossArenaBarriers.cs` | 교전 상태에 따라 두 장벽의 표시와 충돌을 함께 전환한다. |
| `BossArenaCamera.cs` | Player 추적을 유지하고 교전 시작·종료 시 `CameraFollow2D.SetBounds()`로 이동 범위를 전환한다. |

- `Map_06_BossRoom`의 `MapRoot.CameraBounds`는 맵 전체(X −12~38)에 사용한다. 전투 구역은 두 기둥 사이 X 6~30(폭 24)으로 설정한다. 보스 시작 X 20과 입구·지형은 유지한다.
- 보스방을 열고 `FixedMapPlayModeStarter`로 실제 Run에 진입해 검증한다.
- 장벽 안쪽 면을 구역 양 끝에 맞추고 두께 0.5는 바깥으로 둔다. 구역 높이의 일반 `BoxCollider2D`와 `SpriteRenderer`를 사용한다. 물리 레이어는 `Wall`, 정렬 레이어는 `MapObject`다. 임시 `ExitGatePixel.png`의 교체 후보는 보스방 기둥에 맞춘 석문이다.
- 보스방은 `CameraManager.CurrentFollow`를 사용한다. `CameraAnchor`와 대상 전환 코드를 제거한다. 장벽 외곽까지 X 5.5~30.5로 제한하고 화면 중심 Y를 2.5에 고정한다. 장벽 높이와 카메라 세로 표시 범위는 별도로 계산한다. 기존 배율·보간·흔들림을 유지한다.
- 종료 시 보스방은 해당 맵의 `CameraBounds`로 복귀한다.

### 공격 선택과 실행

- `BossAttackHandler.cs`는 보스별 거리 경계 두 개를 Inspector에서 받아 수평 거리 `abs(Player.x - Boss.x)`를 분류하고 장착 슬롯을 예약한다. 초깃값은 근거리 6 이하, 중거리 6 초과~9 이하, 원거리 9 초과다. 원거리에는 상한이 없다.
- `BossAttackSequenceSO.cs`는 공격 순서와 복수 선택 가능한 `BossAttackRange` 플래그를 저장한다. `MaxDistance`와 등록 인자를 제거한다. `BossAttackRangeGizmo.cs`는 두 경계와 구간별 후보를 표시한다.
- `BossAttackSequenceRunner.cs`는 거리 분류와 직전 첫 공격으로 후보를 고르고 단계 진행과 공통 회복을 관리한다. 패턴 이름에 따른 분기는 두지 않는다. 일반 몬스터의 선택 거리와 쿨타임은 유지한다.

| Sequence | 공격 순서 | 시작 가능 거리 |
| --- | --- | --- |
| `DemonSlimeSequenceA` | Cleave → Cleave → Cleave | 근거리 |
| `DemonSlimeSequenceB` | JumpAttack → Cleave → Howling | 근거리·중거리 |
| `DemonSlimeSequenceC` | BigAttack → BigAttack | 중거리·원거리 |
| `DemonSlimeSequenceD` | BounceAttack | 근거리·중거리·원거리 |

기존 JumpAttack과 BounceAttack은 서로 다른 원본 SO로 장착하고 Animator 타입 2를 공유한다.

### 직접 타격 경고 제거와 검기 3분할

1. `GroundedBossSwordWaveSO.cs`의 내려찍기 경고와 `GroundedBossHowlingSO.cs`의 포효 경고를 제거한다. 두 SO의 `_warningDuration`과 전용 호출을 삭제한다. 실제 타격 범위·피해·넉백·애니메이션·타격 프레임은 유지한다.
2. `GroundedBossBoxAttackSO.cs`의 `ShowHitWarning`·`HideHitWarning`, `BossAttackContext.cs`의 `RangeIndicator`, `DemonSlimeCombatSetup.cs`의 `_attackRangeIndicator`와 전달 경로를 제거한다. Prefab의 전용 표시 오브젝트와 SO 설정을 정리한다. `AttackRangeIndicator2D.ShowPaths`에서 기존 `Visual/SwordWavePath`와 자식 `Fill`의 LineRenderer를 한 줄씩 사용한다.
3. BigAttack 준비 시 전방의 세로 높이를 상·중·하로 나눈다. 매 타격마다 한 구간을 무작위로 비우고 나머지 두 구간에 검기 경로만 동시에 표시한다. 선택 결과는 보스별 실행 복제본에 보관한다.
4. `BossSwordWaveFollowUpSO.cs`와 `IBossFollowUpPathPreview`의 단일 경로 처리를 두 경로로 확장한다. 경고와 발사에 동일한 방향·높이·판정 크기를 적용하고 장애물까지의 경로를 반영한다. 타격 프레임에 검기 두 개를 발사하며 발사·취소 시 표시를 모두 지운다.
5. 검기 Sprite와 Collider를 함께 조정해 판정 높이를 1.4로 맞춘다. 하단과 상단을 비울 때는 검기를 붙이고 중단을 비울 때만 두 검기 사이에 2.75를 둔다. 지상 대기, 점프 후 공중 Dash, 점프 정점으로 각각 통과하는지 확인한다. Dash의 기존 수평 이동과 피격 규칙은 유지한다.

### 도약 공격

- `GroundedBossJumpAttackSO.cs`의 기존 JumpAttack은 Player 위치를 향하는 근·중거리 접근기로 유지한다.
- `GroundedBossLeapAttackSO`에서 양쪽 이동 한계와 벽 검사, 물리 이동, 착지와 도약별 1.2초 제한을 공유한다.
- `GroundedBossBounceAttackSO`는 좌우 중 무작위로 정한 시작 벽까지 피해 없이 도약한다. 이미 시작 벽에 있으면 준비 도약을 생략한다. 반대편까지 기본 3회(2~4회 설정) 균등하게 횡단하며 충격량은 기준값 4에 √(3 / 횟수)를 곱한다.
- 횡단 착지마다 몸통 중심 좌우 대칭 피해 2와 체력별 기존 탄환을 적용한다. 중간 착지 0.2초 후 재도약하며 공중에서도 연사한다. 마지막 착지 모션이 끝나면 공통 회복을 시작한다.

### FSM과 그로기

| 스크립트·클래스 | 역할 |
| --- | --- |
| `DemonSlimeStates.cs`의 `DemonSlimeIdleState`, `DemonSlimeApproachState` | 대기 상태를 사용하고 걷기 접근 상태를 삭제한다. |
| 신규 `DemonSlimeStaggerState.cs`의 `DemonSlimeStaggerState` | 그로기 진입 시 남은 연계를 끝내고 수평 이동을 정지시키며, `IsHit`와 체류 시간을 관리한다. |
| `DemonSlimeStateFactory.cs`의 `DemonSlimeStateFactory`, `DemonSlimeStateData` | 교전 상태에 따라 `Idle`·`Attack`·`Stagger`·`Death` 전이를 구성한다. 공용 `HitState`의 `Approach` 전이와 `MotorData`를 제거한다. |
| `DemonSlimeCombatSetup.cs`의 `DemonSlimeCombatSetup` | 교전·그로기 의존성과 정지용 Motor를 조립한다. `_motorData`와 보스용 `GroundedMovementHandler2D` 생성을 제거한다. |
| `GroundedMotor2D.cs`의 `GroundedMotor2D` | 기존 `StopHorizontal()`로 `IAgentMovementStop.Stop()`을 구현해 수직 속도를 유지한다. |
| `DemonSlimeAnimator.cs`의 `DemonSlimeAnimator` | 공격 그룹과 그로기 모션에서 벗어난 시점을 제공한다. 걷기 접근에만 쓰던 `SetMoving`을 제거한다. |

- `DemonSlime.prefab`에서 걷기용 `DemonSlimeMotor.asset` 참조를 제거한다. `DemonSlime_Anim.controller`에서 `Move` 상태와 연결된 전이, `IsMoving` 파라미터를 제거한다.
- 공통 회복은 Prefab의 `_attackInterval` **0.8초**를 사용한다. `DemonSlimeCombatSetup`에서 체력 기준(0~100%)과 시간(0.1초 이상)을 지정한다. 초깃값은 **최대 체력 50%**, **1.0초**로 두고 `DemonSlime_Anim.controller`의 `Stagger`·`IsHit`와 `DemonSlime_Hit.anim`으로 표현한다.

## 동작 규칙

| 상황 | 처리 |
| --- | --- |
| 교전 전 | 두 장벽을 열어 둔다. 살아 있는 Player가 구역 안에 있고 몸통 Collider의 좌우 끝이 모두 경계 안으로 들어와야 한다. 경계에 걸친 채 돌아서면 계속 대기한다. |
| 교전 시작 | 완전 진입한 프레임에 장벽을 닫고 카메라 이동 범위를 전투 구역으로 제한한다. 최초 교전 때 체력 바와 등장음을 알린다. |
| 교전 준비 | Inspector의 `Preparation Time` 동안 보스는 Idle에 머문다. 게임 시간 기준으로 계산해 일시정지 중에는 진행하지 않는다. Player 이동·점프·공격을 허용한다. 패턴 종료 후 공통 회복과 별도로 관리한다. |
| 교전 유지 | 점프로 인한 일시적인 Y 범위 이탈은 교전을 끝내지 않는다. 장벽과 카메라 이동 제한은 회복·그로기 중에도 유지한다. |
| 새 패턴 시작 | 교전 중 공통 회복·접지·Animator 조건을 확인해 패턴의 준비 모션을 시작한다. 조건을 충족할 때까지 `Idle`에서 대기한다. |
| 패턴 선택 | 현재 거리 분류를 허용하는 Sequence를 후보로 삼는다. 첫 단계가 실제로 시작될 때 원본 공격 SO를 기록한다. 직전에 시작한 패턴과 첫 공격 SO가 다른 후보가 있으면 그 후보만 남기고, 남은 후보 중 하나를 균등하게 무작위로 고른다. 후보가 하나면 같은 첫 공격을 반복할 수 있다. |
| 패턴 진행·종료 | 이어지는 단계는 접지·Animator 조건이 맞으면 거리를 다시 확인하지 않고 설정 순서대로 시작한다. 마지막 단계가 끝나면 `Idle`로 돌아가 공통 회복을 시작한다. |
| 그로기 진입 | 교전 준비 완료 후 설정 체력 비율 이하에서 생존했고 그로기를 사용하지 않았으면 접지한 대기 상태 또는 공격 단계 종료 시점에 진입한다. 도약은 착지 모션을 마친 뒤, 착지 시간 초과 시에는 실제로 접지한 뒤 진입한다. `Idle`과 `Attack`의 전이는 사망 → 그로기 → 다음 단계·새 패턴 순서로 평가한다. `DemonSlimeStaggerState` 진입 시 Handler가 남은 연계를 끝내고 그로기 기회를 소모한다. |
| 그로기 종료 | 정해진 시간이 지나면 `IsHit`를 해제하고 `Idle`로 돌아가며, 이 시점부터 공통 회복을 다시 시작한다. 그로기 동안 피해를 받을 수 있고 추가 피격과 관계없이 같은 시각에 끝난다. 새 패턴은 Animator가 그로기 모션을 벗어난 뒤 예약한다. |
| 중단·사망 | 사망 전이가 우선한다. 보스 또는 Player 사망, 대상 상실·교체, 보스 비활성화 시 패턴을 취소하고 장벽과 카메라 이동 제한을 해제한다. 같은 보스 개체의 최초 교전 이력과 그로기 사용 여부는 유지한다. 맵 재로드 시 장벽은 열린 상태로 시작한다. |

공격 단계 종료는 전략의 완료 결과를 사용한다. 그로기는 Hit 클립의 Animation Event와 관계없이 정해진 시간으로 끝낸다. 그로기 중에도 준비된 탄환은 발사를 마친다. 이미 발사된 투사체는 해당 투사체의 수명을 따른다.

## 핵심 단계

- [x] 1단계. 공격 실행과 패턴 선택을 분리하고 A·B·C, 직전 첫 공격 반복 제한, 공통 회복을 적용했다. 단독 Sequence 4개를 삭제했다.
- [x] 2단계. 완전 진입 판정과 준비 시간, 보스방 장벽과 교전 해제를 연결했다. 구역 이탈에 따른 연계 중단을 제거했다.
- [x] 2-1단계 구현. 전투 구역을 Scene의 `BossArena`로 옮기고 보스방을 기둥 사이로 확장한다. 장벽과 카메라 제한 추적을 연결하고 테스트용 `InGame` Scene을 삭제한다.
- [x] 2-1단계 검증. 완전 진입 후 장벽 충돌·카메라 제한과 복구, 준비 시간과 원거리 접근을 확인한다.
- [x] 3-A 구현. 직접 타격 경고와 전용 코드를 제거하고 BigAttack 검기를 3분할한다.
- [x] 3-A 검기 검증. 연속 발사와 취소, 높이 조정 후 세 구간 연속 무피격을 확인했다. [검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md#470-검기-간격과-공중-dash-회피)
- [x] 3-A 추가 검증. 내려찍기·포효의 직접 타격과 화면 표시, 검기·어깨 탄환 발사 클립 재생을 확인했다. 실제 음량과 겹침은 청취 검증이 남았다.
- [x] 3-B 거리 선택. 근거리 A·B, 중거리 B·C, 원거리 C를 적용했다. 거리 24에서 C가 후보에 남고 보스방에서 원거리 C 반복과 왼쪽 장벽까지 검기 도달을 확인했다.
- [x] 3-B 마무리. 원거리 대응을 확인한 뒤 `Approach`, `CanApproach`와 걷기 의존성을 제거했다. `Idle`에서 준비·회복을 기다리고 공격을 예약한다.
- [x] 3-B 추가 검증. 양쪽 끝에서 반대편 Player 피격과 패턴 선택 거리 7.5에서 B·C·B 교대를 확인했다.
- [x] 4단계. 모든 거리에서 횡단 도약 D를 선택하도록 연결했다. [도약 검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md#472-데몬-슬라임-횡단-도약)
- [x] 5단계. 체력 비율·시간 설정과 그로기 전이, 연계 종료, Hit 모션과 회복을 연결했다. [검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md#473-데몬-슬라임-체력-기반-그로기)
- [ ] 6단계. 통합 검증 후 구조 문서·진행 현황·로그·결과 문서에 반영한다.

## 검증 기준

- Unity 컴파일과 보스방 Scene·Prefab·SO의 Missing Script, 끊긴 참조, 제거한 API 잔여 사용을 확인한다. Gizmo의 경계와 후보가 Inspector 설정과 일치하고 일반 몬스터 선택·쿨타임이 유지되어야 한다.
- 일부 진입 시 되돌아갈 수 있고 완전 진입 시 몸통이 끼지 않으며 양쪽 장벽이 닫힌다. 체력 바·등장음은 최초 한 번만 발생한다. 준비 1초 동안 Player 이동·점프·공격이 가능하고 보스는 대기한다.
- 보스방 Run에서 16:9·16:10 화면의 수평 추적, 양 끝 제한, Y 고정과 흔들림 복귀를 확인한다. 걷기·점프·Dash·넉백으로 장벽을 통과하거나 갇히지 않는다.
- 양측 사망·대상 상실·교체·보스 비활성화 시 패턴과 표시를 정리하고 장벽 및 카메라 경계를 복구한다. 재도전과 처치 기록이 있는 맵 진입 시 통로가 열려 있어야 한다.
- 내려찍기와 포효의 직접 타격 표시는 사라지고 실제 타격과 넉백은 유지된다. 연속 BigAttack 각각에서 두 경고와 검기의 위치·크기가 일치하며 취소 시 표시가 남지 않는다. 세 안전 구간의 회피 가능성, 화면 밖 발사 시 경고 가시성, 축소한 검기의 픽셀 품질을 확인한다.
- 거리 6·9의 경계와 12 초과, 구역 양 끝에서 후보 누락과 공격 정지가 없는지 확인한다. 첫 공격 반복 제한과 단일 후보 재사용, 도중 거리 변화에도 이어지는 연계와 종료 후 0.8초 회복을 확인한다.
- 기존 도약의 직접 접근과 신규 도약의 목표·경계·착지 타격을 구분해 확인한다. 착지 시간 초과나 취소 뒤 이동이 남지 않아야 한다.
- 가상 입력으로 체력 50% 위의 피격과 도약 중 50% 통과를 비교한다. 착지 후 한 번만 그로기에 진입하고 추가 피해로 1초가 연장되지 않으며 치명타는 사망으로 이어진다. 종료 후 0.8초 회복과 Animator 재진입을 확인한다.
- [AI 협업 개발 절차의 Play 검증](../../AI_Assisted_Development_Workflow.md#7-실제-동작-검증)을 따른다. 가상 입력과 장치를 정리하고 Play를 종료한 뒤 Scene·저장 파일 변경 여부를 확인하고 원래 Scene으로 돌아간다.
