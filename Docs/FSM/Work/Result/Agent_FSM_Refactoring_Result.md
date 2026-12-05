# Agent FSM 리팩토링 결과

**2026-12-05 완료.** Player·일반 몬스터·보스는 각각의 행동 규칙을 갖고, State 종료와 공격 SO 수명을 공유한다. 같은 행동의 캐릭터는 Prefab Variant로 추가하고, 새로운 공격이나 보스 전이는 해당 SO와 Factory에서 확장한다.

## 작업 의도와 변경 전후

기준 커밋 `9cfebe21`에서는 일반 몬스터의 연결·종료 처리와 공격 SO 관리가 여러 클래스에 반복됐다. 보스는 전투 부품 조립과 FSM 실행이 한 Controller에 묶여 있었다. 공통 실행 수명을 모으고, 종별 행동과 공격 정책을 각각의 확장 지점에서 구성하는 것이 목표였다.

## 핵심 구현

| 기술 | 개선 효과와 검증 근거 |
| --- | --- |
| **Agent FSM** | 같은 행동의 새 지상 몬스터는 Variant로 추가하고, 보스 전이는 공용 실행부를 재사용한 채 State와 전투 구성에서 확장할 수 있다. 임시 Skeleton Variant와 체력 조건 페이즈로 두 확장 경로를 검증했다. [FSM 개선 효과](../../Architecture/Agent_FSM_Architecture.md#개선-효과와-검증-근거) |
| **공격 전략과 SO** | 복제·해제의 변경 지점이 네 Handler에서 공용 기반 한 곳으로 줄었다. 같은 원본을 장착한 개체끼리 실행 상태가 독립적이고 제거 시 해당 복제본만 해제되는 것을 확인했다. 후속 작업에서 일반 몬스터·보스의 공격 실행을 공용화하고, 타격 데이터와 Player의 스태미나 비용을 분리했다. [공격 구조 개선 효과](../../Architecture/Attack_Strategy_Architecture.md#개선-효과와-검증-근거) |
| **Combat Editor** | Inspector 등록이 **4개에서 1개**로 줄어 새 파생 Handler가 기존 편집 버튼을 재사용한다. 다섯 캐릭터의 항목 수가 유지됐고 새 Variant에서도 장착한 원본 SO가 편집 목록에 표시됐다. 후속 작업에서 창이 공통 타격 배열을 읽고 저장하도록 통일했다. [편집 도구 개선 효과](../../Architecture/Combat_Editor_Architecture.md#개선-효과와-검증-근거) |

FSM 스크립트 62개는 역할별 폴더로 이동했다. 코드와 스크립트 GUID, 검사한 Prefab 10개·씬 2개의 연결을 유지했고, Player·몬스터·보스의 주요 Play 동작을 회귀 검증했다. [통합 검증 기록](../../Refactoring_Log/FSM_Refactoring_Source_Log.md#433-fsm-폴더-정리와-통합-검증)

## 신규 확장 검증

| 검증 | 연결과 관찰 결과 |
| --- | --- |
| **같은 행동의 새 종** | Unity Editor API로 `BasicMonster → Skeleton → 임시 Variant`를 만들었다. 체력 17, 피해 4의 SO와 Animator Override를 할당하자 기존 Controller·Factory가 순찰 대기 → 추적 → `Skeleton_Attack1` → 대상 상실 후 복귀를 실행했다. Combat Editor에는 장착한 SO 1개가 표시됐다. |
| **새 지상 공격 전략** | 타격 Cue를 한 번만 소비하는 파생 SO를 메모리에서 만들어 장착했다. 기존 Handler가 복제본을 만들고 실제 Animation Event에서 피해 3을 한 번 적용했다. 원본의 실행 상태는 초기값이었고 개체 제거 후 복제본이 해제됐다. |
| **보스 공격 장착** | 임시 Cleave SO를 기존 보스의 장착 목록에 넣었다. `BossAttackState`가 지정 Cue에서 피해 1을 적용한 뒤 회복으로 전환했고, 사망 모션 종료 후 복제본이 제거됐다. 새 보스 모션과 독립 공격 패턴은 보스전 확장 범위다. |
| **체력 조건 보스 페이즈** | Factory가 구성한 State 목록과 `Approach`의 전이 규칙에 Play 중 임시 State를 등록했다. 체력 17/30에서 페이즈가 한 번 진입·종료한 뒤 `Approach → Attack → Recovery`로 이어졌다. 검증한 범위는 체력 조건과 타이머 기반 전이다. 전용 Animation Cue를 사용하는 페이즈는 별도 동작 연결이 필요하다. |

네 사례는 공용 Controller 소스 수정 없이 동작했다. Variant·SO와 가상 입력은 검증 후 제거했다. Prefab 10개와 `InGame`·`InGameChunk`의 Missing Script는 0건이며 Unity 컴파일 오류도 0건이다. `InGame` 직접 실행에서 알려진 Managers 참조 오류가 재현됐다.

## 후속 작업

- **보스전 확장** — Player 피격 무적부터 진행한다. BigAttack·Howling은 데몬 슬라임 전략과 Animator에, Jump 어깨 탄환은 회복 갱신·중단 계약에 연결한다. [보스전 확장 계획](../Demon_Slime_Combat_Expansion_Plan.md)
- **통합 이후 확인** — Player 입력 경계, 종별 공격 범위·밸런스, Flying Eye 공격 중단 경계, Title에서 이어지는 보스방 통합은 해당 진행 항목에서 확인한다. [FSM 진행 현황](../../FSM_Progress.md)
