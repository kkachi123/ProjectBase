# 공격 SO·Player 콤보 리팩토링

키별로 공격 종류를 고르던 Player 공격을 단일 입력 콤보로 바꾸고, 공격마다 C# 전략과 데이터 SO를 따로 연결하던 구조를 "로직과 수치를 가진 실행 SO"로 합쳤다. 이후 네 Handler에 흩어진 SO 복제·해제와 적 공격 선택을 공용 기반으로 모으고, 타격 데이터와 Player 시작 비용을 분리했다.

Notion 절: 03 공격 SO 전략과 실행 수명 · 현재 구조: [공격 전략과 SO 실행 구조](../../FSM/Architecture/Attack_Strategy_Architecture.md)

## 작업 구간과 작성 방식

| 단계 | 기간 | 기준 커밋 | 작성 방식 |
| --- | --- | --- | --- |
| Player 단일 입력 콤보 | 2026-09-28 ~ 2026-09-30 | `dca067fea` ~ `03d2f132c` | 미지정 |
| 실행 SO 전환 | 2026-10-18 | `4b083bb3d` | 미지정 |
| SO 수명 공용화 | 2026-12-04 | 변경 전 `9cfebe21` | 미지정 |
| 적 공격 실행 공용화·타격 배열 분리 | 2026-12-05 | 변경 전 `d1ff759e` | 미지정 |

## 1. 키별 공격 → 단일 입력 콤보

A/S 키로 공격 종류를 지정하던 방식에서 A 키 하나로 지상 1 → 2 → 3타를 잇고, 공중 공격은 단발로 분리했다.

| 단계 | 이전 문제 | 변경 |
| --- | --- | --- |
| 최초 공격 진입 | Player State가 진입 가능 여부를 판단하고 직접 전이를 호출 | 공용 `AttackTransition`이 `TryStartAttack()`이 성공할 때만 AttackState에 진입 |
| 콤보 진행 | 콤보 전용 Transition·Handler가 다음 공격 실행까지 담당 | 하나의 PlayerAttackState가 콤보 전체를 유지하고, 1→2→3타는 Animator의 `ComboTrigger` 전이로 진행 |
| 잔여 입력 | 마지막 타격 중 입력이 다음 공격을 자동 시작하거나, 빠른 연타로 단계를 건너뜀 | 입력 허용 구간·폐기·소비 시점을 정리하고, 종료 때 남은 Trigger를 초기화 |
| 종료 모션 | 공격 Clip 하나에 타격·종료 Event가 섞임 | 공격 Clip에는 타격 Event, End Clip에는 종료 Event. 콤보를 잇지 않으면 End 모션 뒤 FSM 종료 |

별도 Combo Handler·버퍼·Recovery State를 다시 두지 않고 AnimationClip과 Animator 전이만으로 종료 모션을 구성했다. 이 단계의 Animator(`Hero_*` 클립)는 2026-12 SPUM 캐릭터 교체 전 기준이다.

## 2. C# 전략 + 데이터 SO → 실행 SO

| 주제 | 이전 | 변경 |
| --- | --- | --- |
| Player 공격 | `IPlayerAttackStrategy` + 단계별 `PlayerAttackDataSO` | `PlayerAttackSO` 파생 클래스가 수치 배열과 로직을 함께 가진다. 지상 콤보 SO 하나, 공중 SO 하나 |
| Monster 공격 | 역할 enum Dictionary + `IMonsterAttackStrategy` + `MonsterAttackDataSO` | 장착 SO 목록. 역할 enum과 종류별 `new` 분기 제거 |
| 배후 공격 | 별도 근접 실행 객체를 내부에 보관 | 배후 공격 SO가 근접 공격 SO를 상속해 타격·모션·종료를 재사용 |
| 실행 상태 | 개체별 일반 C# 전략 객체 | 초기화 때 장착 원본을 한 번 복제. 참조·상태·타이머·구독은 복제본에만 둔다 |

구형 데이터 SO 6개와 C# 전략·인터페이스·데이터 클래스 8개를 참조 이전 확인 후 삭제했다. 공격 SO는 작업 지침의 예외(개체마다 복제해 실행하는 전략 SO)로 로직과 실행 상태를 가진다.

## 3. Handler별 SO 관리 → 공용 기반

### 이전 구조 (`9cfebe21`)

Player·지상 몬스터·비행 몬스터·데몬 슬라임의 Handler 네 곳이 각자 SO를 복제·해제했다. 지상·비행 몬스터는 후보 선정과 예약도 따로 구현했다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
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

| 항목 | 중간 단계 (`d1ff759e`) |
| --- | --- |
| 공격 실행 | `MonsterAttackHandler<TAttack>`와 `BossAttackHandler`가 후보 선택·예약을 각각 구현하고, 갱신과 Animation Event도 각 Handler가 전략에 전달했다. |
| 타격 데이터 | Player는 SO의 단계별 배열, 몬스터와 데몬 슬라임은 SO마다 단일 값을 읽었다. `usedStamina`가 공통 타격 값에 섞여 있었다. |

### 개선 구조

**Handler**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    MonoBehaviour <|-- AgentAttackHandler
    AgentAttackHandler <|-- PlayerAttackHandler
    AgentAttackHandler <|-- EnemyAttackHandler
```

**적 Handler**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    EnemyAttackHandler <|-- GroundedMonsterAttackHandler
    EnemyAttackHandler <|-- FlyingMonsterAttackHandler
    EnemyAttackHandler <|-- BossAttackHandler
```

**공격 SO**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    AgentAttackHandler --> AgentAttackSO : 복제·해제
    AgentAttackSO *-- AttackData : 공통 타격 배열
```

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentAttackSO <|-- PlayerAttackSO
    AgentAttackSO <|-- EnemyAttackSO
```

**선택과 실행**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    PlayerAttackHandler --> PlayerAttackSO : 역할 선택과 실행
    EnemyAttackHandler --> EnemyAttackSO : 현재 전략 실행
```

- `AgentAttackHandler`가 장착 항목별 복제본을 한 번 만들어 추적하고, 재활성화 때 재사용하며, 개체 제거 때 해제한다.
- `EnemyAttackHandler<TAttack>`가 사거리·재사용 시각을 만족한 후보 선택, 예약, 실행 전달, 종료를 맡는다. 방향과 공격 간격 기준은 각 Handler가 정한다.
- `AgentAttackSO`가 공통 타격 배열(`AttackHitData`: 피해·오프셋·크기)을 갖고, Player 시작 비용은 `PlayerAttackSO.UsedStamina`로 분리했다.

**설계 판단:** Player는 입력·스태미나로, 적은 대상 거리·쿨타임으로 공격을 고른다. 한 Handler에서 처리하면 두 기준의 분기가 생기므로, 선택·실행 정책은 따로 두고 SO 수명과 타격 배열만 공유했다.

## 효과

- **SO 수명 관리의 변경 지점이 네 곳에서 한 곳으로 줄었다.** 새 Handler도 같은 생성·해제 규칙을 재사용한다.
- **적 공격의 후보 선택·예약 수정 지점이 두 곳에서 한 곳으로 줄었다.** 새 공격은 기존 State·Handler를 재사용하고, 타격·이동·이벤트 처리만 전략 SO에 구현한다.
- **타격과 시작 비용을 따로 편집한다.** 콤보의 지정 항목만 바꿔도 시작 비용과 다른 타격 값은 유지된다.
- **지상 보스가 기존 공격 SO를 장착해 재사용한다.** Cleave·JumpAttack의 이동·타격 규칙이 전략 SO에 모인다.

## 검증

- 같은 원본을 장착한 두 개체의 복제본이 서로 달랐고, 재활성화 때 재사용, 제거 때 해당 복제본만 해제됐다.
- 메모리에서 만든 새 지상 공격 SO를 장착하자 기존 State·Handler가 Animation Event의 타격을 한 번 전달했다.
- 타격 배열 분리 후 SO 11개·타격 항목 13개의 값과 GUID가 보존됐고, 지상 콤보 비용 0.3·공중 1이 State 진입 때 한 번만 쓰였다.

## 근거

- [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.5절(콤보), 4.11절(실행 SO), 4.29·4.30·4.35·4.36·4.38절(공용화)
- [Agent FSM 리팩토링 결과](../../FSM/Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증) · [Player 공격 확장 가이드](../../FSM/ProjectSkill/Player_Attack_Extension_Guide.md)
