# Agent FSM 리팩토링 결과

**2026-12-05 완료.** Player·일반 몬스터·보스는 각각의 행동 규칙을 갖고, State 종료와 공격 SO 수명을 공유한다. 같은 행동의 캐릭터는 Prefab Variant로 추가하고, 새로운 공격이나 보스 전이는 해당 SO와 Factory에서 확장한다.

## 작업 의도와 변경 전후

캐릭터가 추가될 때 반복되던 Controller 코드와 공격 SO 관리 코드를 줄였다. 행동과 전이 순서를 클래스별로 찾을 수 있게 역할별 폴더도 통일했다.

| 영역 | 리팩토링 전 (`9cfebe21`) | 리팩토링 후 |
| --- | --- | --- |
| Controller와 이동 | Player는 `GroundedAgentController`, Flying Eye는 `FlyingAgentController`를 상속했다. 지상 몬스터와 데몬 슬라임은 각자 `AgentController`를 직접 상속했다. | Player와 보스는 `AgentController`를 직접 상속한다. 지상·비행 몬스터는 `MonsterController`에서 Player 연결과 FSM 수명을 공유한다. 이동 방식은 Motor·Movement Handler를 연결해 정한다. |
| 일반 몬스터 판단 | 지상·비행 코드가 대상 갱신, 대기, 공격 선택과 종료 전달을 각각 구현했다. | 일반 몬스터가 대상 감지·대기 타이머·공격 예약을 공유한다. 지상 높이 검사, 비행 후퇴, 상태별 전이 순서는 각 Handler와 Factory에 둔다. |
| 공격과 편집 | 각 AttackHandler가 실행 SO를 직접 복제·해제하고 개별 Inspector에서 Combat Editor를 열었다. | `AgentAttackHandler`가 개체별 복제본의 수명을 맡고 공용 Inspector가 Combat Editor를 연다. 각 Handler는 장착 목록과 공격별 정책을 관리한다. |
| 보스 전투 | `DemonSlimeController`가 전용 Factory와 이동·공격 컴포넌트를 연결하고 실행했다. | `BossController`가 장착된 `BossCombatSetup`의 FSM을 실행한다. 전투 구역은 `BossEncounter`, 피격 색상은 `AgentDamageFlash`, 공격 선택·회복은 보스 공용 Handler와 State가 맡는다. |
| 코드·에셋 경로 | Agent마다 Controller·State 폴더의 명명과 배치가 달랐다. | 스크립트 62개를 역할별 폴더로 이동했다. 기존 코드와 스크립트 GUID, Prefab·씬의 에셋 참조를 보존했다. |

### 리팩토링 전 (`9cfebe21`)

```mermaid
classDiagram
    direction TB
    AgentController <|-- GroundedAgentController
    GroundedAgentController <|-- PlayerController
    AgentController <|-- GroundedMonsterController
    AgentController <|-- FlyingAgentController
    FlyingAgentController <|-- FlyingMonsterController
    AgentController <|-- DemonSlimeController
    AgentController --> AgentStateBase : 현재 상태 실행
    AgentStateBase --> ITransitionRule : 등록 순서로 평가
    DemonSlimeController --> DemonSlimeStateFactory : 상태와 규칙 조립
```

### 리팩토링 후

```mermaid
classDiagram
    direction TB
    AgentController <|-- PlayerController
    AgentController <|-- MonsterController
    AgentController <|-- BossController
    MonsterController <|-- GroundedMonsterController
    MonsterController <|-- FlyingMonsterController
    AgentController --> AgentStateBase : 실행과 종료
    AgentStateBase --> ITransitionRule : 등록 순서로 평가
    MonsterController --> MonsterPlayerConnection : 대상 연결
    BossController --> BossCombatSetup : 전투 구성
    BossCombatSetup <|-- DemonSlimeCombatSetup
    DemonSlimeCombatSetup --> DemonSlimeStateFactory : 상태와 규칙 조립
```

## 목표 구조 대조

| 확인 항목 | 현재 구성과 확장 기준 |
| --- | --- |
| 상속과 의존성 | 공용 Controller에서 State를 실행하고, 구체 Controller와 전투 구성이 이동·센서·애니메이션 의존성을 연결한다. 지상과 비행 몬스터는 각각 Factory를 사용한다. |
| State 종료와 SO 수명 | Controller가 현재 State와 전이 구독을 정리한 뒤 Handler가 SO 복제본을 해제한다. 비활성화·재활성화에서는 기존 복제본을 재사용한다. 개체별 입력·쿨타임·공격 중단 검증은 로그에 기록했다. |
| 보스 구성 | `DemonSlimeCombatSetup`이 지상 부품과 Factory를 연결한다. `BossAttackHandler`는 공격별 쿨타임을 관리하고, `DemonSlimeAttackHandler`는 타입이 지정된 장착 목록과 전략 초기화를 담당한다. Hit·Death 종료는 현재 State와 일치하는 Cue에서만 전달한다. |
| Combat Editor | 장착 원본은 Handler의 `IAttackLoadoutSource`, 사각형 데이터는 SO의 `IAttackDataSource`에서 읽는다. 편집 대상은 피해량·오프셋·크기다. |

구체적인 피격·사망과 재활성화 검증, 에셋 이동 전후 비교는 리팩토링 로그에 남겼다. [FSM 리팩토링 로그](../../Refactoring_Log/FSM_Refactoring_Source_Log.md#428-agent-controller-상속과-fsm-실행-수명)

## 신규 확장 검증

| 검증 | 연결과 관찰 결과 |
| --- | --- |
| **같은 행동의 새 종** | Unity Editor API로 `BasicMonster → Skeleton → 임시 Variant`를 만들었다. 체력 17, 피해 4의 SO와 Animator Override를 할당하자 기존 Controller·Factory가 순찰 대기 → 추적 → `Skeleton_Attack1` → 대상 상실 후 복귀를 실행했다. Combat Editor에는 장착한 SO 1개가 표시됐다. |
| **새 지상 공격 전략** | 타격 Cue를 한 번만 소비하는 파생 SO를 메모리에서 만들어 장착했다. 기존 Handler가 복제본을 만들고 실제 Animation Event에서 피해 3을 한 번 적용했다. 원본의 실행 상태는 초기값이었고 개체 제거 후 복제본이 해제됐다. |
| **보스 공격 장착** | 임시 Cleave SO를 기존 보스의 장착 목록에 넣었다. `BossAttackState`가 지정 Cue에서 피해 1을 적용한 뒤 회복으로 전환했고, 사망 모션 종료 후 복제본이 제거됐다. 새 보스 모션과 독립 공격 패턴은 보스전 확장 범위다. |
| **체력 조건 보스 페이즈** | Factory가 구성한 State 목록과 `Approach`의 전이 규칙에 Play 중 임시 State를 등록했다. 체력 17/30에서 페이즈가 한 번 진입·종료한 뒤 `Approach → Attack → Recovery`로 이어졌다. 검증한 범위는 체력 조건과 타이머 기반 전이다. 전용 Animation Cue를 사용하는 페이즈는 별도 동작 연결이 필요하다. |

네 사례는 공용 Controller 소스 수정 없이 동작했다. Variant·SO와 가상 입력은 검증 후 제거했다. Prefab 10개와 `InGame`·`InGameChunk`의 Missing Script는 0건이며 Unity 컴파일 오류도 0건이다. Combat Editor 항목 수는 Player 4, Goblin·Skeleton 각 2, Flying Eye 1, 데몬 슬라임 2개다. `InGame` 직접 실행에서 알려진 Managers 참조 오류가 재현됐다.

## 후속 작업

- **보스전 확장** — Player 피격 무적부터 진행한다. BigAttack·Howling은 데몬 슬라임 전략과 Animator에, Jump 어깨 탄환은 회복 갱신·중단 계약에 연결한다. [보스전 확장 계획](../Demon_Slime_Combat_Expansion_Plan.md)
- **통합 이후 확인** — Player 입력 경계, 종별 공격 범위·밸런스, Flying Eye 공격 중단 경계, Title에서 이어지는 보스방 통합은 해당 진행 항목에서 확인한다. [FSM 진행 현황](../../FSM_Progress.md)
