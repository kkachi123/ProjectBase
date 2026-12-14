# FSM 개발 진행 현황

Player, 지상 Monster, Flying Monster와 Boss 1종의 개발·검증 상태와 다음 작업을 정리한다. 작업 방법은 Guide를, 상세 변경·검증 이력은 [리팩토링 로그](Refactoring_Log/FSM_Refactoring_Source_Log.md)를 기준으로 한다.

> 2026-12-05 Agent FSM 리팩토링을 완료했다. 목표 구조와 신규 확장 경로를 검증했다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Agent FSM 리팩토링 | 완료 | 목표 구조를 실제 코드·Prefab과 대조하고 Variant·새 공격·보스 페이즈 확장을 검증했다. [리팩토링 결과](Work/Result/Agent_FSM_Refactoring_Result.md) |
| Agent Setup 구조 통일 | 완료 | Player·몬스터 조립을 Setup에 두고 일반 몬스터는 Controller와 공통 전이 등록을 공유한다. Play 회귀, Prefab·씬 참조와 맵 미리보기 테스트를 확인했다. [Setup 구조 통일 결과](Work/Result/Agent_Setup_Refactoring_Result.md) |
| Player | 구현 완료/검증 필요 | Title에서 진입한 Variant의 이동·벽 Dash·콤보·공중 공격·피격·사망을 확인했다. 세부 입력 경계·공격 범위 비교가 남았다. |
| 지상 Monster | 구현 완료/검증 필요 | Goblin·Skeleton의 순찰·추적·일반/배후 공격·상실 대기·복귀·피격·사망을 확인했다. 종별 공격 범위와 밸런스 확인이 남았다. |
| Flying Monster | 구현 완료/검증 필요 | Flying Eye의 세 공격·후퇴 간격·넉백·투사체 수명을 확인했다. 공격별 범위와 추가 경계 조건 확인이 남았다. |
| Boss 1종 | 완료 | 데몬 슬라임의 네 공격과 사망 처리를 확인했다. 통합 공격 클립이 끝나면 바로 다음 행동을 판단한다. 조건부 경직 규칙은 별도로 정의한다. [검증 기록](Refactoring_Log/FSM_Refactoring_Source_Log.md#451-데몬-슬라임-공격-클립-통합과-회복-상태-제거) |
| 데몬 슬라임 전투 확장 | 완료 | `InGame`에서 BigAttack·Howling과 JumpAttack의 체력별 어깨 탄환을 확인했다. 어깨 탄환은 착지 후속 전략으로 실행되며, 다음 행동을 판단하는 동안에도 연사가 이어진다. Title 이후 보스방 연결은 별도 작업이다. [확장 결과](Work/Result/Demon_Slime_Combat_Expansion_Result.md) |
| 통합 마무리 | 완료 | 폴더 이동 전후 참조, Agent 간 회귀, 목표 구조와 확장 경로를 확인했다. 대상별 남은 검증은 각 단계에 기록했다. |
| Dash 해금 조건 | 완료 | Player의 Dash 전이 3곳을 `AbilityGatedTransition`으로 감싸 월드 상태에서 해금됐을 때만 전이한다. Player State와 `DashTransition`은 바꾸지 않았다. [진행 시스템 구조](../Progression/Architecture/Progression_Architecture.md) |
| 고정 맵 몬스터·보스 배치 | 완료 | 2주 차 그레이박스 지역에 Goblin·Skeleton·FlyingEye 8마리와 Demon Slime을 배치했다. FSM 코드는 바꾸지 않았다. 비행 몬스터는 감지 반경 기준상 지면 위 3칸 이하에 둔다. 보스 처치 기록과 엔딩은 맵 쪽 `BossDefeatRecord`·`BossEndingTrigger`가 `Health`를 구독해 처리한다. [결과](../Map/Fixed_Map/Work/Result/Greybox_Region_Week2_Result.md) |
| 타격감·Agent 이벤트 | 완료 | 3주 차에 `AgentController.StateChanged`, `AgentMeleeHitHandler2D.Performed`·`HitLanded`(피해를 준 대상이 있을 때만)와 피해 보정값을 추가했다. Player 적중 히트 스톱·피격 흔들림은 `PlayerHitFeedback`, 보스 점프 공격 착지 흔들림은 `GroundedBossJumpAttackSO`가 건다. `AgentDamageFlash`를 Player와 `BasicMonster`·`BasicFlyingMonster`에 붙였다. State 코드는 바꾸지 않았다. [결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) |
| FSM 코드 규칙 정리 | 완료 | 보스가 일반 몬스터와 같은 Player 연결을 쓰고, 사망 시 탄환 연사를 중단한다. 지형 검사·입력 요청 전이·보스 1회 타격·공격 초기화 context를 공용화하고 방어 코드를 제거했다. Player Variant는 기본 Prefab에 합쳤다. [정리 결과](Work/Result/FSM_Code_Rule_Cleanup_Result.md) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분하며, 필요한 검증이 남아 있으면 완료로 표시하지 않는다.

## 단계별 작업

### 1. 기존 FSM 확인 — 진행 중

목표: 이후 작업의 기준이 되는 현재 구현과 검증 상태를 확인한다.

- [x] Player·지상 Monster의 Factory와 Flying 이동 기반을 소스에서 확인한다.
- [x] Skeleton Variant·공격 에셋과 기존 검증 이력을 확인한다.
- [x] 보스 구현 전 FSM 스크립트의 C# 참조와 Unity 에셋 의존성을 확인하고 미사용 코드와 설정을 정리했다. 검증 범위는 [리팩토링 로그](Refactoring_Log/FSM_Refactoring_Source_Log.md#415-보스-구현-전-fsm-미사용-코드-정리)를 참고한다.
- [x] 지상·비행 몬스터의 Player 연결을 공통화했다. `InGame` 직접 배치 연결과 `InGameChunk` 등록·해제·교체, 몬스터 재활성화 때의 구독을 확인했다. [검증 기록](Refactoring_Log/FSM_Refactoring_Source_Log.md#423-지상비행-몬스터-player-연결-공통화)
- [x] Agent FSM 리팩토링 1단계에서 Controller 상속과 State 종료를 정리했다. Prefab 7개의 GUID·SO·Animation Event와 InGame 씬 참조를 대조하고 Player 입력, 몬스터 재연결·공격 중단, 보스 전이를 검증했다. [검증 기록](Refactoring_Log/FSM_Refactoring_Source_Log.md#428-agent-controller-상속과-fsm-실행-수명)

완료 기준: 대상별 실제 연결과 남은 검증을 확인하고 후속 단계의 기준을 갱신한다.

### 2. Player 마무리 — 구현 완료/검증 필요

목표: 직접 입력과 FSM·Animator가 정상 실행과 중단 후에도 일치한다.

- [ ] 지상 이동, Jump·Fall·착지, Dash 반복·벽 접촉·공중 Dash 착지 초기화를 확인한다.
- [ ] 지상 콤보 1→2→3, 공중 공격, End Event·이동 재개와 공격 입력 정리를 확인한다.
- [ ] 공격·Dash 중 피격과 사망, Hit 종료 후 복귀, Stamina·속도·Trigger 정리를 확인한다.
- [ ] 지상 단발·2타·3타·빠른 연타와 분기 직전/직후 입력에서 올바른 End 모션과 종료 Event가 한 번 발생하는지 확인한다.
- [ ] 최종타·End 중 입력 누수, 공중 공격 중 착지, 피격 중단, 종료 포즈와 이동·점프 재개 시점을 확인한다.
- [ ] 단계별 피해·범위와 공중 다단 타격·진입당 Stamina를 확인하고, Combat Editor의 SO 선택·Handle·Undo·Preview와 실제 타격 범위를 비교한다.

완료 기준: 현재 Player Prefab과 Animator로 정상·반복·중단 흐름을 Play에서 확인하고 발견한 문제를 해결한다.

### 3. 지상 Monster 마무리 — 구현 완료/검증 필요

목표: Goblin·Skeleton이 공용 FSM을 사용하면서 각 공격 설정과 모션에 맞게 동작한다.

- [x] Skeleton의 대상 인식·추적과 피격에 따른 체력 감소를 관찰했다. 일반·배후 공격 재생은 사용자 확인을 받았다.
- [x] Skeleton의 일반·배후 공격 범위를 AgentCombatEditor로 조정하고 검증했다. 사용자 확인: 2026-11-20.
- [ ] Goblin·Skeleton의 순찰·추적·대상 상실 대기·복귀·재인식을 현재 FSM에서 확인한다.
- [ ] 일반·배후 공격의 타격 시점·간격과 피격·사망 중단 및 종료 후 전이를 확인한다. Goblin의 공격 범위를 확인한다.
- [ ] Skeleton과 Goblin의 Collider·모션 속도·밸런스를 확인하고 필요한 종별 설정을 조정한다.
- [ ] 같은 공격 SO를 장착한 두 개체의 참조·실행 상태·타이머가 독립적인지, 원본에 실행 상태가 남지 않고 개체 제거 시 해당 복제본이 정리되는지 확인한다.
- [ ] 배후 준비 중 대상 상실·재인식과 Disable/Enable 시 SO 재사용, 정상 종료 후 공격 간격을 확인한다.

완료 기준: 두 Variant의 정상·상실·중단·사망 흐름과 개체별 공격 실행을 Play에서 확인한다.

### 4. Flying Monster 제작 — 구현 완료/검증 필요

목표: 공중 이동과 요구된 공격을 수행하는 Flying Monster를 제작한다.

- [x] 기존 비행 이동 기반과 Flying Eye 원본 에셋이 있다.
- [x] Flying Eye Sprite 복사본과 Flight·Hit·Death·Attack 1~3·투사체 Animation Clip을 제작했다. Flight·Attack1·Hit·Death를 Animator에 연결하고 종료 Event를 설정했다.
- [x] 원형 XY 순찰·대상 추적·상실 대기·복귀·피격·사망 FSM과 Animator·SO·Prefab을 연결했다.
- [x] Play에서 순찰 대기·XY 추적·Attack1 모션 반복과 상실 대기 전환을 관찰했다. 피격 넉백과 사망 모션 후 제거는 사용자 확인을 받았다.
- [x] Play에서 Player 위치를 이동하며 대상 상실 대기 → 복귀와 복귀 중 재인식 → 추적 전이를 확인했다.
- [x] 돌진·단발 타격·투사체 공격을 SO 전략으로 1차 구현했다. Play에서 세 공격의 선택과 피해 적용, 두 개체의 SO 복제본 독립성을 확인했다.
- [x] 최종 공격 코드의 컴파일과 세 공격 선택·피해, 공격 간격·근접 거리 접근을 확인했다.
- [x] Attack1의 첫 타격·벽·최대 거리 종료와 Attack2의 벽 접촉 후 타격 Event·모션 진행을 확인했다.
- [x] 투사체의 대상·벽 충돌과 수명 종료, 발사 후 소유자 사망, 공격 중 피격·돌진 중 사망/비활성화 정리를 확인했다.
- [x] Attack2 표시의 중심·크기·대각선 방향과 판정을 비교하고, 두 Flying Eye의 공격 SO 독립 및 제거 시 복제본 정리를 확인했다.
- [x] 공용 피해 전달 변경 후 Player가 Goblin·Skeleton을 타격하고 두 Monster가 Player를 공격하는 것을 확인했다.
- [x] Attack1·2 후퇴와 후퇴 종료 기준 공격 간격, 추적·후퇴 속도를 연결했다. Attack3은 기존처럼 공격 종료 기준 간격을 사용한다.
- [x] Play에서 후퇴 거리·벽·최대 시간 종료, 대상 상실, 후퇴 중 피격·사망·비활성화와 Hit 후 기존 행동 복귀를 확인했다.
- [ ] 공격별 다양한 중단 시점과 대각선 돌진·투사체의 표시 및 판정 경계를 추가로 확인한다.
- [ ] Player의 콤보·공중 공격·Dash와 지상 Monster의 전체 행동·넉백을 회귀 확인한다.

완료 기준: 확정된 행동과 공격이 Prefab에서 동작하고 정상·중단 흐름을 Play에서 확인한다.

### 5. Boss 1종 제작 — 완료

목표: 패턴 선택부터 피격·사망까지 동작하는 보스 한 종류를 완성한다.

- [x] 원본 Aseprite 모션 8개를 기존 테스트 Prefab에서 순차 재생할 수 있다.
- [x] 실제 전투 Prefab·Animator·공격 SO를 연결했다. InGame에서 구역 진입·이탈과 거리별 접근·Cleave·JumpAttack을 확인했다.
- [x] Cleave의 좌우 단발 타격·회피와 JumpAttack의 고정 목표, 벽 정지, 착지 단발 피해·제한 시간 종료를 확인했다.
- [x] 실제 Player 공격으로 일반 피격과 두 패턴의 회복 중 경직을 확인했다. 추가 피격의 경직 시간, 공중 사망, 비활성화·재활성화, SO 복제본 제거를 확인했다.

1차 전투의 검증 범위는 InGame 구역 진입부터 보스 사망 및 제거까지다. [검증 기록](Refactoring_Log/FSM_Refactoring_Source_Log.md#416-데몬-슬라임-1차-전투-fsm)을 참고한다.

### 6. 통합 마무리 — 완료

목표: 완성한 Agent들이 함께 동작하고 후속 작업을 위한 문서가 현재 구조를 반영한다.

- [x] Player·Goblin·Skeleton·Flying Eye·데몬 슬라임의 행동과 종료·중단 흐름을 회귀 검증했다.
- [x] Prefab·SO·Animation Event·필수 참조, Combat Editor 목록과 Console을 확인했다.
- [x] 제작 가이드의 경로와 연결 예시를 갱신하고 [통합 검증 결과](Refactoring_Log/FSM_Refactoring_Source_Log.md#433-fsm-폴더-정리와-통합-검증)를 기록했다.
- [x] 목표 구조를 대조하고 임시 Variant·신규 공격 SO·보스 페이즈의 Play 동작을 확인했다. [리팩토링 결과](Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증)

완료 기준: 각 대상의 필수 검증과 공용 변경 회귀가 끝나고 미해결 사항이 정리된다.

## 보류·의존성

- **Managers 연결:** Title에서 시작한 InGameChunk에서 맵·Player·HUD 초기화, 클리어 후 Title 복귀·재시작을 확인했다. InGame 직접 실행에서는 기존 InGameUI 초기화 오류가 재현됐으며, Player 사망 처리는 기존 오류 이력이 있다.
- **Player Dash 참조 이력:** 과거 로그에는 Player Variant의 DashHandler 누락이 기록되어 있으나 현재 Variant에 컴포넌트가 있다. 현재 Prefab 초기화와 Play 동작을 다시 확인한다.
- **Agent 간 물리 실행 계약:** Player 접지 갱신, 비행 몬스터 공격·후퇴, 보스 센서·공격 갱신은 실행 조건이 달라 공통 계약을 두지 않았다. 같은 호출과 상태가 더 반복되면 고정 주기 갱신 순서와 피격·사망 중단 조건을 대조해 검토한다.
- **보스방 통합:** 데몬 슬라임은 InGame에 배치돼 있다. Title 이후 Run의 보스방 진입·처치 후 진행은 별도 작업이다.

## 관련 문서와 갱신

- **기술 구조** — [Agent FSM 실행과 행동](Architecture/Agent_FSM_Architecture.md) · [공격 전략과 SO](Architecture/Attack_Strategy_Architecture.md) · [Combat Editor](Architecture/Combat_Editor_Architecture.md) · [투사체 ObjectPool](Architecture/Projectile_Pooling_Architecture.md)
- [AI 협업 개발 절차](../AI_Assisted_Development_Workflow.md) · [Plan 작성 기준](../Skill/Plan_Guide.md)
- [FSM Agent 제작](ProjectSkill/FSM_Agent_Creation_Guide.md) · [State 확장](ProjectSkill/FSM_State_Extension_Guide.md) · [지상 Monster 제작](ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md) · [Player 공격 확장](ProjectSkill/Player_Attack_Extension_Guide.md)
- [FSM 리팩토링 로그와 공격 SO 전환 이력](Refactoring_Log/FSM_Refactoring_Source_Log.md) · [Boss FSM 조사 기록](Research/Hollow_Knight_Boss_Research/Research_Notes.md)

각 작업을 마치면 이 문서의 상태·체크리스트·다음 작업을 갱신한다. 상세 변경과 관찰 근거는 로그에 남기고, 반복 작업 절차가 바뀌면 해당 Guide를 갱신한다. 확인하지 않은 결과는 미검증으로 유지한다.

기술 구조는 `Architecture/`의 해당 문서에서 갱신한다. 리팩토링 의도와 검증 결과에는 기준 커밋이나 로그를 연결해 당시 변경 이유를 확인할 수 있게 한다.

진행 중인 FSM 계획과 검증에 필요한 목표 구조는 [Work](Work/)에 모은다. 구현과 검증을 마치면 [Result](Work/Result/)에 작업 의도, 작업 전·후 구조, 개선점, 검증 근거를 한 문서로 정리한다. 진행 현황의 링크를 결과 문서로 교체하고, 해당 계획서와 검증용 목표 구조를 작업 완료 처리의 일부로 삭제한다.
