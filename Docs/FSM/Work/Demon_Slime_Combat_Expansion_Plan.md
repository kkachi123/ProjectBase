# 데몬 슬라임 보스전 확장 계획

다음 작업은 4단계 BigAttack·Howling 추가다. 보스 전투는 `BossController`가 실행하고, `DemonSlimeCombatSetup`과 `DemonSlimeStateFactory`가 상태·전이를 연결한다. [Agent FSM 리팩토링 결과](Result/Agent_FSM_Refactoring_Result.md)

## 목표

`InGame`의 2-Chunk 전투 구역(38 × 18)에서 Cleave·JumpAttack·BigAttack·Howling을 거리와 공격별 쿨타임에 따라 실행한다. 기존 Attack·Recovery·Hit·Death 흐름과 회복 중 경직을 유지하고, 다른 지상 보스도 Cleave와 JumpAttack을 장착할 수 있도록 공격 구성을 공용화한다.

## 기본 이동과 공격 구성

- `BossController`는 FSM 실행을 맡는다. 평소 걷기·지상 접근과 공중 이동·접근은 각 보스의 `BossCombatSetup`이 연결한 Motor와 State에서 구분한다. 데몬 슬라임은 기존 지상 이동을 사용한다.
- 공격 장착은 `BossAttackSO`를 기준으로 구성한다. 지상·비행 보스에서 함께 쓸 수 있는 전략에는 필요한 부품만 주입한다. `JumpAttack`처럼 실제 착지를 확인하는 전략은 지상 Motor·접지 센서·몸통 Collider를 사용하는 보스에 장착한다.
- 패턴 중 특정 좌표를 유지하거나 일시적으로 공중에 머무는 동작은 해당 전략이 담당한다. 공격이 끝나거나 중단되면 패턴이 바꾼 이동·중력 설정을 복원한다.
- 탄환·레이저·낙하물 패턴은 보스 본체의 발사점 또는 전투 구역의 발사 지점을 사용한다. 전략은 예고·발사·중단 시점을, 생성된 공격 오브젝트는 이동·판정·소멸을 담당한다.

## 진행 방식

한 번에 한 단계만 진행한다. **구현 → Unity 검증 → 결과 보고 → 정지** 순서로 마무리한다. 다음 단계는 사용자 진행 지시를 받은 뒤 시작한다. Git 커밋은 명시적인 요청을 받았을 때 진행하며, 작업 전부터 있던 사용자 변경은 분리한다.

## 단계별 구현과 검증

### 1. 공격별 쿨타임·공통 접근·거리 Gizmo

- [x] 공격 SO에 `Cooldown`을 추가하고 AttackHandler에 개체별 다음 사용 가능 시각을 기록한다. `Recovery` 진입 시 Cleave 1.5초, JumpAttack 3.5초의 쿨타임을 적용한다.
- [x] 장착한 공격이 모두 쿨타임이면 거리 판정보다 먼저 `Approach`에서 수평 이동을 멈추고 Idle 모션을 표시한다. 하나라도 쿨타임이 끝나면 공격과 추적 조건을 다시 평가한다.
- [x] AttackHandler는 발동 거리와 쿨타임을 모두 충족한 공격을 재사용 `List`에 담는다. 후보가 여러 개면 같은 확률로 하나를 선택하고, 하나면 즉시 발동한다.
- [x] 준비된 공격이 모두 사거리 밖이면 `Approach`에서 Player 쪽으로 이동한다. 접근 중에도 공격 발동 조건을 평가한다. 발동 거리는 Cleave 6, JumpAttack 12다.
- [x] 보스 선택 시 전투 구역 Gizmo와 함께 공격별 `MaxDistance`를 이름·값과 높이가 다른 좌우 가로선으로 표시한다. 발동 거리는 공격 SO Inspector에서 조정한다.

**검증** — 전 공격 쿨타임 중 정지와 행동 재개, 근거리 무작위 선택, 중거리 즉시 점프 및 접근 중 공격 발동을 확인했다. Cleave의 타격 판정과 Gizmo가 조회하는 거리값도 확인했다. [검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md#421-데몬-슬라임-controller-책임-분리)

### 2. Player 능력치 분리·피격 무적·공용 이동 정리

- [x] 공용 `AgentStatData`는 최대 체력을, `PlayerStatData`는 스태미나와 피격 무적 시간을 추가로 설정한다. Player 기본 Prefab·Variant의 기존 수치와 몬스터·보스의 연결을 확인했다.
- [x] 피해가 수락되면 체력 알림 전에 무적 종료 시각을 기록한다. 수락된 피해에만 넉백을 적용한다. Player의 초기 무적 시간은 게임 시간 0.5초다.
- [x] 지상·비행 이동 코드와 센서를 `Agent/Move/2D/`에, 두 `StateFactoryData`를 `Agent/StateControl/`에 배치한다. 스크립트 GUID와 Prefab 참조를 대조했다.

**검증** — 같은 프레임의 중첩 피해·넉백, 함정·투사체 충돌, 일시정지, 무적 만료·비활성화, Player 사망 전이를 확인했다. 이동 후 Player 이동·대시, Goblin·Skeleton 순찰, Flying Eye XY 비행, 데몬 슬라임 착지 타격·회복 중 경직을 확인했다. [검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md#437-player-능력치-분리피격-무적공용-이동-정리)

### 3. 보스 공격 장착과 기존 전략 공용화

- [x] `BossAttackHandler`에 `BossAttackSO`와 `AnimatorAttackType`을 장착한다. 빈 슬롯과 이동 구성에 맞지 않는 전략을 제외하고, 기존 SO 복제와 `EnemyAttackHandler`의 선택·예약·실행을 재사용한다. 공격별 쿨타임은 `Recovery` 진입 시 시작한다.
- [x] `BossCombatSetup`에서 실행 복제본에 참조를 전달한다. 공용 지상 Cleave는 지정 Cue에서 타격하며, JumpAttack은 도약 시 목표 X를 고정하고 실제 착지에서 타격한다. JumpAttack은 주입받은 콜백으로 공중 모션을 전환하고 정상 종료·중단 시 복원한다.
- [x] 두 SO의 GUID·장착 순서·Animator 타입과 타격·도약 Cue `1`·`2`를 보존했다. 경직·사망 종료는 `DemonSlimeCombatSetup`에서 처리한다. 발동 거리 Gizmo와 Combat Editor가 공용 장착 컴포넌트의 데이터를 읽는다.

**검증** — 데몬 슬라임의 Cleave 피해 2와 Jump 착지 피해 3, 회복 진입 쿨타임·경직·사망을 확인했다. 별도 지상 Motor·Animator·타격 Handler로 같은 두 SO를 실행해 복제본과 쿨타임의 독립성, 벽·타임아웃·중단 정리를 확인했다. [검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md#438-보스-공격-장착과-지상-전략-공용화)

### 4. BigAttack·Howling 추가

- [ ] BigAttack·Howling을 `BossAttackSO` 전략으로 구현하고, 공용 장착 Handler와 데몬 슬라임 Animator의 `Attack` 서브 상태 머신에 연결한다. 타격·활성 구간·완료 Cue는 `OnAnimationOnFrame(int)`으로 받아 각 전략에서 처리한다. 타격과 실행 완료를 별도 시점에 처리하고, 완료 후 기존 `BossRecoveryState`에 진입한다.
- [ ] **BigAttack**은 검을 양손으로 내려찍는 프레임에 사각형 피해를 한 번 적용하고 공격 방향으로 검기 한 발을 발사한다. 검기의 이동·충돌·소멸은 기존 직선 투사체 구조를 사용한다. 검기 피해와 투사체 수치는 개별 설정에서 관리한다.
- [ ] **Howling**은 첫 피해 전 예고 구간을 둔다. 시작·종료 Event로 타격 구간을 열고 닫으며, 기존 `BossAttackState`의 `FixedExecute()` 경로에서 Howling SO의 피해 간격에 맞춰 같은 사각형을 반복 검사한다.
- [ ] Combat Editor는 **BigAttack 내려찍기와 Howling 한 틱의 피해량·오프셋·크기**를 편집한다. 장착 공격과 편집용 데이터 조회는 기존 계약을 사용한다.

**검증** — BigAttack 지정 프레임에서 내려찍기와 검기 생성이 한 번씩 동작하고, 겹친 타격은 Player 피격 무적을 따른다. Howling의 활성 구간 및 피해 간격이 SO와 일치하고, 범위 밖으로 나가면 다음 피해를 피할 수 있다. 두 사각형의 Combat Editor 표시와 실제 판정을 비교한다.

### 5. JumpAttack 착지 후 어깨 탄환

- [ ] 공용 JumpAttack의 실제 착지에서 기존 찍기 피해를 적용한다. 데몬 슬라임 전용 탄환 동작은 같은 착지 시점에 양쪽 어깨 위치에 탄환을 하나씩 생성한다. 착지 직후 기존 회복 상태에 들어간다.
- [ ] `BossRecoveryState`와 `BossAttackHandler`를 통해 회복 진입·갱신·종료를 전달한다. 데몬 슬라임 전용 탄환 동작은 짧은 준비 시간 뒤 설정한 순서와 간격으로 한 발씩 발사한다. 발사할 때마다 Player의 현재 XY를 읽어 방향을 정하고, 발사한 탄환은 해당 방향으로 직진한다.
- [ ] 회복 종료·경직·사망·비활성화 때 발사 대기 중인 탄환을 정리한다. 발사된 탄환은 기존 직선 투사체 수명으로 관리한다.

**검증** — 실제 착지 후 어깨에서 두 탄환이 순차 발사된다. 첫 발 이후 Player가 이동하면 둘째 발의 조준 방향이 달라진다. 착지하지 못했을 때는 찍기·탄환이 발생하지 않는다. 회복 중 경직과 사망 시 대기탄이 정리된다.

## 완료와 문서 정리

- 단계별로 Unity 컴파일·에셋 연결을 확인하고, `InGame` Play에서 해당 검증을 수행한다. 마지막 단계에서 네 패턴의 선택, 회복 중 경직, 사망 후 공격 중단을 함께 확인한다.
- 각 단계의 변경과 검증 결과를 [FSM 리팩토링 로그](../Refactoring_Log/FSM_Refactoring_Source_Log.md)에 남긴다.
- 통합 검증이 끝나면 `Result/Demon_Slime_Combat_Expansion_Result.md`에 작업 의도, 확장 전·후의 전투 구조와 패턴, 개선점과 검증 근거를 정리한다. [FSM 진행 현황](../FSM_Progress.md)에서 결과 문서를 연결한 뒤 이 계획서를 삭제한다.
