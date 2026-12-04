# Agent FSM 구조 리팩토링 계획

## 목표

Player·일반 Monster·Boss의 실행 수명을 분리하고, 이동·타격·공격 SO 수명을 재사용한다. 같은 행동의 새 캐릭터는 Prefab·SO·Animator 설정으로 추가하고, 패턴이나 전이 규칙이 달라질 때 해당 전략과 State만 확장한다. [목표 구조와 클래스별 책임](Agent_Refactoring_Target_Architecture.md)

## 설계 기준

- Controller는 필요한 의존성 연결과 FSM 수명을 관리한다. Factory는 상태·전이를 구성하고, State는 현재 행동을 실행한다. 대상·구역 판정, 공격 선택·타격, 피격 연출은 해당 컴포넌트와 SO가 맡는다.
- 지상·비행 몬스터의 순찰 흐름과 역할은 유사하다. 지상은 접지·높이·수평 이동, 비행은 XY 이동·후퇴·넉백 적용 순서에 차이가 있으므로 각 Factory가 전이와 이동 규칙을 가진다.
- 공용 타입은 동일한 책임과 실행 규칙이 확인된 기능에 사용한다. 하위 클래스는 기반의 시작·종료 순서를 지키고, 필요한 계약만 주입받는다. 새 종이나 패턴 한 개를 연결할 때 공용 Controller의 타입 분기 수정이 생기면 확장 지점을 재검토한다.

## 구현 순서

### 1. Agent 실행 수명과 Controller 상속

- [x] Player·Goblin·Skeleton·Flying Eye·데몬 슬라임의 Prefab·씬 참조, 초기 State와 Animation Event, 공격 중단 순서를 기준으로 기록했다.
- [x] `AgentController`의 State 종료를 비활성화와 파괴에서 재사용한다. State 참조를 비운 뒤 `Exit()`를 한 번 실행하며, 전이 등록 순서와 이벤트 구독 수명을 유지한다.
- [x] `PlayerController`는 `AgentController`를 직접 상속한다. 기존 Motor·이동 Handler·GroundDetector 연결과 접지 갱신을 옮기고 Player Factory를 유지했다.
- [x] `MonsterController`에서 Player 연결·해제, 대상 갱신, FSM 실행·정리를 공유한다. 지상·비행 Controller는 시작·재개 State와 전용 의존성을 전달한다. 참조가 없어진 이동 기반 Controller를 정리했다.
- [x] 거리·시야 검사, 조건식 전이, 애니메이션 종료 전이를 공용화했다. 지상 추적의 높이 조건과 이전 State 정리 후 비행 넉백 적용 순서를 보존했다.

**검증** — Player의 점프·착지·Dash·공격, 일반 몬스터의 순찰·추적·공격·복귀, Player 재등록과 몬스터 재활성화 때 상태·구독 정리를 확인했다. Player·지상 몬스터·비행 몬스터·데몬 슬라임의 애니메이션 종료 전이도 확인했다. [검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md#428-agent-controller-상속과-fsm-실행-수명)

### 2. 공격 SO 수명과 Combat Editor 진입점

- [x] `AgentAttackHandler`는 개체별 실행 SO 복제와 해제를 맡는다. 각 Handler가 원본 장착 목록과 공격 선택·비용·간격을 관리한다. State 종료 후 복제본을 제거하고, 비활성화·재활성화 시 기존 복제본을 재사용한다.
- [x] 공용 Handler 타입의 Inspector 하나에서 Combat Editor를 연다. `IAttackLoadoutSource`·`IAttackDataSource`를 사용하는 장착 원본 조회와 피해량·오프셋·크기 편집을 유지한다.
- [x] 복제 대상은 `AgentAttackSO`로 제한했다. `MonsterAttackHandler<TAttack>`가 지상·비행 공격의 후보 선택·예약·간격 계산을 공유하며 각 Handler가 거리와 실행 시점을 결정한다.

**완료 기준** — Player의 콤보·Stamina, 지상 몬스터의 정상 공격 종료 간격, 비행 몬스터의 후퇴 종료 간격, 데몬 슬라임의 공격별 회복 진입 쿨타임이 유지된다. Combat Editor 항목 수는 Player 4, Goblin·Skeleton 각 2, Flying Eye 1, 데몬 슬라임 2다.

**검증** — Unity 재컴파일, Prefab·씬 장착 설정 대조, 공용 Inspector와 Combat Editor 목록, 공격·중단·복제본 수명 Play 검증을 완료했다. [공격 SO 수명 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#429-공격-so-수명과-combat-editor-진입점) · [지상·비행 공격 선택 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#430-지상비행-몬스터-공격-선택-공용화)

### 2-1. 일반 몬스터 공통 흐름 정리

- [x] 지상·비행 대상 Handler의 Player 참조 연결·해제와 생존·활성·거리·시야 판정을 공유한다. 지상은 감지된 대상의 높이 조건과 `DeltaX`, 비행은 공격용 몸통 Collider를 제공한다.
- [x] 순찰 대기와 상실 대기의 이동 정지·타이머를 공유한다. 기존 State 키와 대기 시간, 지상 Animator 동작을 유지한다. 두 Factory에서 State별 사망·피격 규칙과 대기 전이 등록 순서를 확인했다.
- [x] `MonsterController`에서 공격 종료 Animation Event를 현재 공격 State로 전달한다. 각 공격의 완료 판정, 간격 적용 시점, Hit·Death 이벤트 경로를 보존한다.

**검증** — Unity 컴파일, Prefab·Animator 참조, Player 연결과 감지 조건, 대기 전이 우선순위, 지상 공격 재진입과 비행 공격 간격을 확인했다. [검증 기록](../Refactoring_Log/FSM_Refactoring_Source_Log.md#431-일반-몬스터-대상대기공격-종료-공용화)

### 3. 보스 실행과 전투 구성 분리

- [ ] 공용 `BossController`가 Prefab에 연결된 전투 구성에서 State 목록과 시작 State를 받아 실행한다. `DemonSlimeStateFactory`는 기존 구역 진입·상실, 공격 후 회복, 회복 중 경직과 전이 우선순위를 구성한다. 일반 Monster와 Boss는 각각의 실행 수명을 사용한다.
- [ ] `DemonSlimeEncounter`와 `DemonSlimeDamageFeedback`에서 구역 판정과 색상 연출을 각각 `BossEncounter`, `AgentDamageFlash`로 이전한다. 데몬 슬라임의 구역 크기·오프셋과 Visual의 피격 구독·색상 복원 설정을 보존한다.
- [ ] `BossAttackHandler`와 `BossAttackSO`는 장착 공격 선택과 공통 실행 계약을 제공한다. 접지·거리 조건은 해당 공격 사용 규칙에서 판단하고, Animation Cue와 수평 정지·점프 착지·단발 타격은 데몬 슬라임 전략에 둔다. `BossAttackState`는 실행을 전달하고 `BossRecoveryState`는 시간·모션을 처리한다. 후속 패턴을 연결할 수 있도록 실제 착지, 회복 진입·이탈, 공격 중단의 호출 순서를 확인한다.
- [ ] 경직·사망 Clip의 종료가 같은 시점에 기존 `OnAnimationEnd`를 한 번 호출할 수 있는지 확인한다. 해당 조건을 충족하면 공용 종료 경로를 사용한다. 타격·도약 Cue는 각 전략으로 전달한다.

**완료 기준** — `InGame`의 38 × 18 구역, Cleave·Jump의 발동 거리 6·12와 쿨타임 1.5·3.5초, 전 공격 쿨타임 중 정지, 실제 착지 단발 피해, 회복 중 경직, 사망 후 제거와 거리 Gizmo를 기존 동작과 비교한다.

### 4. 에셋·폴더 정리와 통합 검증

- [ ] 공용화가 끝난 타입과 파일명을 함께 변경한다. `Agent`에는 공용 실행·전투 코드, `GroundedAgent`·`FlyingAgent`에는 이동 부품, `Player`·`Monster`·`Boss`에는 개별 전투 구성을 둔다. 같은 역할의 하위 폴더명을 맞춘다.
- [ ] 에셋 연결은 Unity Editor API로 이전하고 `.meta` GUID, 직렬화 설정, 장착 순서, Prefab·씬 Override와 Animator·Animation Event 참조를 대조한다. 미저장 씬을 보존한다.
- [ ] Unity 컴파일·Missing Script·Console을 확인하고 앞 단계의 회귀 검증을 통합 수행한다.
- [ ] 제작 가이드와 [FSM 진행 현황](../FSM_Progress.md)을 실제 구현에 맞춰 갱신하고 검증 결과를 [리팩토링 로그](../Refactoring_Log/FSM_Refactoring_Source_Log.md)에 남긴다.

### 5. 목표 구조 대조와 결과 정리

- [ ] [Agent_Refactoring_Target_Architecture](Agent_Refactoring_Target_Architecture.md)의 클래스 관계와 책임을 실제 코드·Prefab 연결과 대조한다. Controller 상속과 의존성 방향, 공용 State 종료와 공격 SO 수명, 보스 FSM 구성, Combat Editor 연결을 항목별로 확인한다.
- [ ] 같은 행동의 새 종을 Variant로 구성하고, 새 공격·페이즈를 공용 Controller 수정 없이 연결할 수 있는지 확인한다. 목표와 다른 부분은 누락을 보완하고 합의된 설계 변경은 이유와 검증 근거를 남긴다.
- [ ] 통합 검증을 마치면 `Result/Agent_FSM_Refactoring_Result.md`에 작업 의도, 리팩토링 전·후 구조, 개선점, 목표와의 대조 결과 및 검증 근거를 정리한다. FSM 진행 현황에서 결과 문서를 연결하고 보스전 확장 계획을 최종 구조에 맞게 갱신한다. 기록을 옮긴 뒤 이 계획서와 목표 구조 문서를 삭제한다.
