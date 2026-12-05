# 공격 전략과 SO 실행 구조

AttackHandler는 장착 공격을 선택하고 State와 연결한다. 공격 SO는 해당 전략의 모션·타격·이동·발사를 실행한다. 장착 원본은 설정을 보유하고, 실행 상태는 개체별 복제본에 저장한다.

## 리팩토링 의도

기준 커밋 `9cfebe21`에서는 Player·지상 몬스터·비행 몬스터·데몬 슬라임의 Handler 네 곳에서 각각 SO를 복제하고 해제했다. 지상·비행 몬스터는 후보 선정과 예약도 따로 구현했다. 동일한 수명 관리와 일반 몬스터의 예약을 모으고, 공격 거리와 간격 시작 시점처럼 달라지는 정책은 각 Handler와 State에 두기로 했다.

### 리팩토링 전

```mermaid
classDiagram
    direction TB
    MonoBehaviour <|-- PlayerAttackHandler
    MonoBehaviour <|-- GroundedMonsterAttackHandler
    MonoBehaviour <|-- FlyingMonsterAttackHandler
    MonoBehaviour <|-- DemonSlimeAttackHandler
    PlayerAttackHandler --> PlayerAttackSO : 복제와 해제
    GroundedMonsterAttackHandler --> GroundedMonsterAttackSO : 복제와 해제
    FlyingMonsterAttackHandler --> FlyingMonsterAttackSO : 복제와 해제
    DemonSlimeAttackHandler --> DemonSlimeAttackSO : 복제와 해제
```

## 구현 내용

```mermaid
classDiagram
    direction TB
    MonoBehaviour <|-- AgentAttackHandler
    AgentAttackHandler <|-- PlayerAttackHandler
    AgentAttackHandler <|-- MonsterAttackHandler
    AgentAttackHandler <|-- BossAttackHandler
    MonsterAttackHandler <|-- GroundedMonsterAttackHandler
    MonsterAttackHandler <|-- FlyingMonsterAttackHandler
    BossAttackHandler <|-- DemonSlimeAttackHandler
    AgentAttackHandler --> AgentAttackSO : 개체별 복제와 해제
```

- **SO 수명** — 초기화 때 `AgentAttackHandler`가 장착 항목별 실행 복제본을 한 번 만들고 추적한다. 재활성화 시 복제본을 재사용하고, 개체 제거 시 Controller가 State를 종료한 뒤 Handler가 복제본을 해제한다.
- **일반 몬스터 공격 예약** — `MonsterAttackHandler<TAttack>`가 대상 유효성과 간격을 확인한 뒤 사거리 안의 후보를 균등하게 선택한다. 예약과 현재 실행을 별도로 보관해 이전 공격이 끝날 때 다음 공격 예약을 유지한다.
- **보스 공격과 회복** — `BossAttackHandler`가 준비·실행·완료 공격과 공격별 재사용 가능 시각을 관리한다. 데몬 슬라임의 장착 Handler가 각 SO에 실행 의존성을 주입하고, 공격·회복 State가 시작과 종료를 호출한다.

| 대상 | 선택과 실행 | 비용·간격 기준 |
| --- | --- | --- |
| Player | 접지 상태에 따라 지상 3단 콤보 또는 공중 공격을 선택하고 Stamina를 확인한다. State는 Animation Event의 타격 단계를 전략에 보낸다. | 공격 State 진입 시 Stamina 한 번 차감 |
| Goblin·Skeleton | 수평 거리로 후보를 고른다. 배후 공격은 배후 도착 후 일반 근접 타격을 재사용한다. | 정상 공격 모션 종료 시 사용한 공격의 간격 적용 |
| Flying Eye | XY 거리로 후보를 고른다. Attack1은 몸통 돌진, Attack2는 돌진 중 사각형 타격, Attack3은 투사체다. | Attack1·2는 후퇴 State 종료, Attack3은 모션 종료 시 간격 적용. 후퇴 예정 공격 완료 시 대상이 없으면 상실 대기 전환에서 적용 |
| 데몬 슬라임 | Factory에서 접지·수평 거리를 전달하고 Handler가 공격별 쿨타임을 확인한다. Cleave는 Animation Cue, Jump는 실제 착지에서 타격한다. | 회복 State 진입 시 사용한 공격의 쿨타임 적용 |

## 개선 효과와 검증 근거

### 개선 효과

- **SO 수명 관리의 변경 지점이 네 곳에서 한 곳으로 줄었다.** `AgentAttackHandler`에서 복제본을 추적하고 해제하므로 새 Handler도 같은 생성·해제 규칙을 재사용한다. 실행 상태는 각 개체의 복제본에 보관한다.
- **일반 몬스터의 후보 선택·예약 규칙을 한곳에서 수정한다.** 지상·비행 Handler는 공용 구현을 사용하고, 각자의 거리 계산과 간격 시작 시점을 결정한다. 새 공격은 기존 State·Handler를 재사용하며, 타격·이동·이벤트 처리의 차이는 전략 SO에서 구현한다.

### 검증 근거

- 동일 원본을 장착한 개체의 복제본이 서로 달랐다. 비활성화·재활성화 때 복제본을 재사용했고 개체를 제거하면 해당 복제본만 해제됐다. Player의 콤보 진입 비용과 각 몬스터의 공격 간격도 유지됐다. [SO 수명 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#429-공격-so-수명과-combat-editor-진입점)
- Goblin의 `Attack → Attack` 전이에서 이전 공격을 종료한 뒤 예약된 공격을 실행했다. 별도 지상 공격 SO를 임시 장착했을 때 기존 State와 Handler가 Animation Event의 타격을 전달했다. [공격 예약 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#430-지상비행-몬스터-공격-선택-공용화) · [새 공격 검증](../Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증)

[AgentAttackHandler](../../../Assets/Scripts/FSM/Agent/Combat/AgentAttackHandler.cs) · [Player 공격 확장 가이드](../ProjectSkill/Player_Attack_Extension_Guide.md) · [Combat Editor](Combat_Editor_Architecture.md)
