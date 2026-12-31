# 지상 일반 Monster FSM 제작 가이드

대기·순찰 → 인식 → 접근·공격 → 다음 행동을 공유하는 2D 지상 일반 Monster 제작용. Player 입력·BT·HFSM·Flying·Boss는 이 프로필에 끼워 넣지 않는다.

## 1. 작업 전 확인

- [AGENTS.md](../../Skill/AGENTS.md)와 [Plan_Guide.md](../../Skill/Plan_Guide.md)를 읽고 사용자 변경을 보존한다.
- 종 이름, Sprite·Idle/Move/Attack/Hit/Death 모션, Stat·Motor·행동·공격 수치, 장착 전략, 검증 씬을 확인한다.
- `MonsterController`·`GroundedMonsterSetup`·`GroundedMonsterStateFactory`·`GroundedMonsterTargetHandler`·`GroundedMonsterAttackHandler`와 `GroundedMonsterAttackSO`의 파생 SO를 읽는다.
- 연결 예시는 BasicMonster.prefab과 Goblin·Skeleton Variant. 변경 전후 구조·검증 이력은 [리팩토링 로그](../Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.10~4.12절 참고.
- 스크립트는 `Assets/Scripts/FSM/Monster/Grounded/`의 `Controller/`, `StateControl/`, `Attack/`, `Handler/`, `SOData/`에서 확인한다. 공용 `PlayerDetector`는 `Monster/Detector/`에 있다.

## 2. 재사용 경계

- `MonsterController`가 Player 연결과 실행 수명을 맡는다. `GroundedMonsterSetup`은 `Agent/Move/2D/Grounded/`의 `GroundedMotor2D`·`GroundDetector`·`LedgeDetector`·`WallDetector`와 지상용 Factory를 연결한다.
- 걷는 행동은 `GroundedMonsterMovementHandler2D.HandleMove`로 움직인다. 앞에 디딜 바닥이 없거나 벽이 있으면 멈추고 `false`를 돌려주므로, 호출한 쪽은 걷는 모션을 끄거나 행동을 끝낸다. 걷는 속도가 아닌 속도로 움직일 때는 `Move`에 속도를 넘긴다.
- 공통 흐름이 같으면 Controller·State를 복제하지 않고 BasicMonster의 Variant로 제작.
- State: PatrolWait·Patrol·Chase·LostTargetWait·Return·Attack·Hit·Death. 시작 PatrolWait.
- Factory 순서: 공통 State → 전용 State → Death/Hit/행동 Rule. 실제 전이는 ITransitionRule만 결정.
- MonsterInput·MonsterBehaviorContext·Blackboard·BT는 추가하지 않음.
- 시작·재활성화 시 `Managers.Instance.Player`의 현재 Player를 연결하고 등록·교체 이벤트를 구독한다. 등록된 Player가 없으면 대상을 비운다.
- HomeX는 최초 Start 위치. 초기 위치와의 거리로 추적을 중단하지 않음.

## 3. 공격 장착·확장

몬스터 루트의 `GroundedMonsterAttackHandler` 컴포넌트에 `AnimatorAttackType`과 `GroundedMonsterAttackSO`를 장착한다. 종별 설정은 해당 Variant에서 Override한다. 각 장착 항목이 후보 하나이며, 같은 행동의 서로 다른 설정도 별도 SO로 장착할 수 있다.

| 공격 SO | 구현 |
|---|---|
| GroundedMonsterMotionAttackSO(추상) | 정지·방향 정렬·공격 모션의 시작과 종료 |
| GroundedMonsterMeleeAttackSO : GroundedMonsterMotionAttackSO | Frame 타격·범위 표시 |
| GroundedMonsterRearMeleeAttackSO : GroundedMonsterMeleeAttackSO | 시작 방향 기준 배후 접근 후 상위 근접 공격 실행 |
| GroundedMonsterRushAttackSO : GroundedMonsterMeleeAttackSO | 준비 뒤 대상 앞까지 돌진하고 멈춘 자리에서 타격. 벽·낭떠러지·최대 거리에서도 멈춤 |
| GroundedMonsterProjectileAttackSO : GroundedMonsterMotionAttackSO | 모션 시작 때 방향을 고정하고 Frame Event에서 투사체 한 발 발사 |

- 조건 충족 전략 중 동일 확률 선택. 선택과 실행은 TryPrepareAttack / BeginAttack으로 분리.
- 수치만 다르면 같은 SO 클래스의 에셋을 생성한다. 새 동작은 `Attack/AttackStrategy/`에 `GroundedMonsterAttackSO` 파생 클래스와 대응 에셋을 추가해 장착한다. Handler의 enum·생성 분기를 수정하지 않는다.
- 타격 배열의 항목마다 피해량·오프셋·크기를 입력하고 `AttackDistance`·`AttackInterval`을 설정한다. `RearApproachTimeout`은 배후 SO에만, `RushSpeed`·`RushDistance`·`StopDistance`는 돌진 SO에만 둔다. 투사체 SO는 첫 항목의 피해량만 쓰며, `SpawnOffset`에 발밑에서 투사체가 생기는 위치를, `Projectile`에 속도·수명·벽 레이어·소리를 담은 `ProjectileDataSO`를 지정한다.
- 계약: Initialize·Status·Begin·Execute(float)·OnAttackFrame(int)·OnAnimationEnd·End.
- 전략은 State를 전환하지 않고 Preparing/Attacking/Completed/Failed/TargetLost 결과만 기록.
- 지속 처리는 GroundedMonsterAttackState.OnExecute에서 호출. 전략 자체 Update·Coroutine 없음.
- End는 정상·피격·사망·Disable·Destroy에 필요한 이동·표시·구독 정리.
- Handler.Initialize에서 장착 SO를 개체별로 한 번 Instantiate하고 `Initialize(GroundedMonsterAttackContext, animatorAttackType)`으로 주입. context(Motor·이동·대상·Animator·타격·도착 범위)는 한 번 만들어 모든 복제본이 공유하고, 모션값은 장착 항목마다 따로 전달. 각 구현은 사용하는 참조만 저장.
- 실행 참조·Status·타이머는 복제본에만 보관. 원본의 Play 중 수정은 다음 초기화부터 반영하며 SO 생명주기 콜백에서 공격을 시작하지 않음.
- Disable/Enable은 복제본을 재사용. Controller.OnDestroy는 State Exit 후 Handler.Dispose로 복제본 제거. 배후 SO 내부에 하위 SO·별도 전략 객체를 생성하지 않음.
- 정상 공격 End부터 다음 간격 적용. 실패·중단을 정상 완료로 기록하지 않음.

## 4. 에셋 연결

1. 지상 공용 BasicMonster.prefab의 종별 Variant를 `Assets/Prefabs/Agent/Monster/Grounded/{종}/{종}.prefab`에 생성.
2. 종별 Animations·ScriptableObjects·Sprites는 `Assets/Prefabs/Agent/Monster/Grounded/{종}/` 아래 배치.
3. 종별 Variant에서 `MonsterController`의 Stat, `GroundedMonsterSetup`의 Motor·행동 SO, `GroundedMonsterAttackHandler`의 공격 SO 목록, `MonsterSoundEmitter`의 피격·사망 Cue(`Assets/Prefabs/@Data/Sound/{종}_*`)를 할당한다. 공격음은 각 공격 SO의 `_startSound`에 지정한다. 기본 템플릿의 Controller와 Setup 연결을 상속한다. Cue가 비어 있으면 재생 시 오류가 난다.
4. PlayerDetector의 `View Radius`·`Offset`·`Obstacle Mask`와 Collider 설정. Root의 Detector는 하나만 유지. `Obstacle Mask`는 BasicMonster에서 비어 있으므로 종별로 Ground·Wall을 지정해야 벽 너머를 보지 못한다. `LedgeDetector`의 바닥 레이어와 내려갈 수 있는 높이, `WallDetector`의 벽 레이어와 검사 거리는 BasicMonster에서 상속한다.
5. Visual의 실제 Animator·SpriteRenderer·Proxy 하나를 MonsterAnimator와 Controller에 연결.
6. AnimatorOverride로 Idle·Move·Attack·Hit·Death Clip을 교체한다. 지상 공용 Animator와 파라미터 설정 MonsterAnimationData는 Monster/Grounded/Animations에 둔다. 공용 Animator의 AttackType 1·2는 각각 Monster_Attack·Monster_Attack2 슬롯에 대응한다. 돌진 공격은 AttackType 2를 쓰고 Monster_Attack2(준비)·Monster_Attack2_Rush·Monster_Attack2_End를 채운다. 장착한 공격의 AnimatorAttackType과 Override 슬롯을 일치시키고, 그 밖의 모션 분기는 기반 Animator를 확장한다.
7. 타격 Frame Event는 OnAnimationOnFrame(intParameter), 종료는 OnAnimationEnd. 근접 공격의 인자는 타격 배열의 순서(첫 타격 0)다. 돌진 공격은 준비 클립 끝에 1을 넣어 돌진을 시작한다. 동작 도중의 소리는 `PlaySound`에 SoundCue를 지정하고 Animator 오브젝트에 `AnimationSoundRelay`를 붙인다.
8. 공격 모션 시작 전에는 IsAttack을 켜지 않음. 준비 이동은 Grounded/MoveSpeed 사용.
9. `GroundedMonsterAttackHandler` Inspector에서 Agent Combat Editor를 연다. 편집기는 장착 원본 SO를 에셋 이름으로 표시하고 타격과 시작 거리·간격 등을 편집한다. 몬스터를 선택하면 시작 거리가 머리 위 가로선으로 보인다. 편집 대상은 원본 SO이며 타격·Gizmo·Scene Handle은 같은 범위 계산을 사용한다.

공격 수치와 로직의 원본은 `GroundedMonsterAttackSO` 에셋이다. SO의 `AttackDistance`는 진입 거리이며 첫 타격의 `size`·`offset`은 실제 타격 범위다. Goblin은 일반·배후 공격 모두 모션값 1을 사용하고, Skeleton은 각각 1·2를 사용한다. 파란 마법사의 시전은 1을, 흑기사의 2연타와 돌진 베기는 각각 1·2를 사용한다. 다른 몬스터의 초기값을 복사한 경우 실제 모션과 Collider·타격 범위를 Play에서 확인한다.

## 5. 검증·완료 보고

- Unity 컴파일·Missing Script·필수 참조·SO·목적지 Type 등록·Rule 순서·Event 확인.
- 검증 상황과 기대 결과를 안내한 뒤 Unity CLI `eval`과 가상 입력으로 State·Animator·Console을 확인한다.
- 순찰·인식·거리·일반/배후 공격·상실 대기·복귀·재인식·피격·사망·반복 진입 확인.
- Player 회귀와 이동·Preview·이벤트 구독 잔류 확인.
- 같은 SO를 사용하는 두 개체의 상태·참조·타이머 독립과 개체 파괴 후 실행 SO 제거 확인.
- 미저장 씬을 보존하고, 검증 후 가상 입력·기기와 Play 중 임시 배치를 정리한다.
- 실제 확인한 결과와 미검증 항목을 구분해서 보고한다. 커밋·PDF 재생성은 별도 요청 범위.
