# Combat Editor 리팩토링

캐릭터에 장착된 원본 공격 SO의 사각형 타격(피해·오프셋·크기)을 애니메이션 미리보기와 Scene Handle로 편집하는 Editor 창이다. 공격 SO 구조가 바뀔 때마다 편집 경로를 맞췄고, Handler별 Inspector 진입점, SO별 직렬화 경로, 적 Handler별 장착 목록 코드를 각각 하나로 줄였다. 이후 공격의 나머지 설정까지 편집하게 하고, 창 하나에 모였던 역할을 나눴다.

Notion 절: 06 CombatEditor 제작과 현재 SO 구조 대응 · 현재 구조: [Agent Combat Editor](../../FSM/Architecture/Combat_Editor_Architecture.md)

## 작업 구간과 작성 방식

| 단계 | 기간 | 기준 커밋 | 작성 방식 |
| --- | --- | --- | --- |
| 최초 제작 | 2026-04 | `bbe59e4a4`(수정 기록) | 미지정 |
| 사각형 타격 편집 확장(Flying Eye·데몬 슬라임) | 2026-12-01 | — | 미지정 |
| Inspector 진입점 통합 | 2026-12-04 | 변경 전 `8dd1539d` | 미지정 |
| 공통 타격 배열 대응 | 2026-12-05 | 변경 전 `b56f25a0` | 미지정 |
| 시작 거리 편집과 Prefab 미리보기 | 2026-12-29 | `63ad8feef` | 미지정 |
| 창 역할 분리와 장착 목록 공용화 | 2026-12-29 | `b44c5d056` | 미지정 |

## 이전 구조

**Inspector 진입점(2026-12-04 이전)**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    AgentAttackHandlerEditor <|-- PlayerAttackHandlerEditor
    AgentAttackHandlerEditor <|-- GroundedMonsterAttackHandlerEditor
    AgentAttackHandlerEditor <|-- FlyingMonsterAttackHandlerEditor
    AgentAttackHandlerEditor <|-- DemonSlimeAttackHandlerEditor
```

**장착 목록(`b44c5d056` 이전)** — `«»`는 그 인터페이스를 직접 구현한 클래스다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    class GroundedMonsterAttackHandler {
        <<IAttackLoadoutSource>>
    }
    class FlyingMonsterAttackHandler {
        <<IAttackLoadoutSource>>
    }
    class BossAttackHandler {
        <<IAttackLoadoutSource>>
    }
    EnemyAttackHandler <|-- MonsterAttackHandler
    EnemyAttackHandler <|-- BossAttackHandler
    MonsterAttackHandler <|-- GroundedMonsterAttackHandler
    MonsterAttackHandler <|-- FlyingMonsterAttackHandler
```

- **진입점:** 버튼을 그리는 코드는 공유하면서도 Handler마다 Editor 클래스 네 개를 등록했다. 새 Handler를 만들면 Inspector 클래스도 추가해야 했다.
- **편집 데이터:** `IAttackDataSource`가 SO마다 다른 직렬화 경로와 오프셋 기준을 함께 제공했고, 창은 단일 값과 배열을 나눠 처리했다.
- **장착 목록:** 지상·비행·보스 Handler가 같은 목록 코드를 따로 가졌다.
- **편집 창:** `AgentCombatEditor` 하나가 대상 선택, 저장 전 입력값, 자세 미리보기를 모두 맡았다. 다른 작업을 Undo하면 저장 전 입력이 사라졌고, 창을 연 채 컴파일하면 공격 목록이 비었다.
- **편집 범위:** 피해량과 사각형 범위만 다뤄, 시작 거리를 고치려면 SO를 따로 열어야 했다.

## 개선 구조

**편집 창과 담당 클래스**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    AgentAttackHandlerEditor --> AgentCombatEditor : 창 열기
    AgentCombatEditor --> AttackDraft : 저장 전 입력값
    AgentCombatEditor --> AgentAnimationPreview : 자세 미리보기
    AgentCombatEditor --> BoxAttackRangeEditor : 사각형 편집
    AgentCombatEditor --> AttackSettingsFields : 나머지 설정
    AgentCombatEditor --> PrefabStageTarget : Prefab 대상 전환
```

**장착 목록**

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    class EnemyAttackHandler {
        <<IAttackLoadoutSource>>
    }
    EnemyAttackHandler <|-- MonsterAttackHandler
    EnemyAttackHandler <|-- BossAttackHandler
    MonsterAttackHandler <|-- GroundedMonsterAttackHandler
    MonsterAttackHandler <|-- FlyingMonsterAttackHandler
```

| 항목 | 변경 후 |
| --- | --- |
| 진입점 | `[CustomEditor(typeof(AgentAttackHandler), true)]` 하나(`AgentAttackHandlerEditor`)가 모든 파생 Handler에 **Open Agent Combat Editor** 버튼을 제공한다. |
| 장착 목록 | `IAttackLoadoutSource`가 Handler의 장착 원본 SO와 표시 이름을 제공한다. 적은 `EnemyAttackHandler`가 한 번만 구현하고 자식은 장착한 SO만 알려 준다. |
| 편집 창 | `AgentCombatEditor`는 대상과 공격 선택, 화면 배치만 한다. 입력값과 저장은 `AttackDraft`, 자세 미리보기는 `AgentAnimationPreview`가 맡는다. |
| 나머지 설정 | `AttackSettingsFields`가 타격 목록을 뺀 직렬화 값을 모두 그린다. 공격 종류별 분기가 없다. |
| Prefab 편집 | `PrefabStageTarget`이 Prefab을 열고 닫을 때 편집 대상을 바꿔, 열린 캐릭터로 미리보기를 볼 수 있다. |
| 편집 데이터 | `AgentAttackSO.Hits`의 항목마다 편집 항목을 만들고, 공통 경로 `_data._hits`와 인덱스로 저장한다. |
| 사각형 편집 계약 | `IAttackBoxSource`가 사각형 편집 대상과 오프셋 기준만 제공한다. 적은 실제로 사각형으로 타격하는 SO만 구현한다. 표시와 실행 판정은 `AttackBoxGeometry2D`의 계산을 공유한다. |

## 효과

- **Inspector 등록이 4개에서 1개로 줄었다.** `AgentAttackHandler`를 상속한 새 Handler는 같은 편집 버튼을 자동으로 받는다.
- **사각형 공격의 편집 경로가 하나로 줄었다.** 새 사각형 공격은 공통 타격 배열과 `IAttackBoxSource`만 쓰면 목록과 저장 기능을 재사용한다.
- **편집 화면과 실제 판정이 같은 계산을 쓴다.** 범위 표시가 런타임 판정과 어긋나지 않는다.
- **새 적 Handler는 장착한 SO만 알려 주면 된다.** 적의 목록 코드가 세 곳에서 한 곳으로 줄었다.
- **한 창에서 공격 설정을 모두 고친다.** SO에 새 설정을 추가해도 편집 창을 고치지 않는다.
- **저장 전 입력과 선택이 유지된다.** 다른 작업을 Undo해도 입력이 남고, 컴파일 뒤에도 대상과 공격 선택이 남는다. 컴파일하면 저장 전 입력은 사라진다.

## 검증

**2026-12-05 타격 배열 대응.** 다섯 캐릭터에서 공용 Inspector와 편집 항목 수가 유지됐고, 임시 Skeleton Variant에 장착한 원본 SO도 목록에 나왔다. 메모리에 복제한 Player 콤보 SO에서 2타 값을 저장하자 그 항목만 바뀌고 원본 SO와 시작 비용은 유지됐다.

| 대상 | 편집 항목 수 |
| --- | ---: |
| Player | 4 |
| Goblin·Skeleton | 각 2 |
| Flying Eye | 1 |
| 데몬 슬라임 | 2 |

**2026-12-29 역할 분리.** Player, 일반 몬스터 6종, 잿불 악마의 편집 항목 24개를 고치기 전과 비교했다. 효과가 없던 파란 마법사의 사각형 표시만 없어지고 나머지는 같았다. 저장·Undo와 Prefab 미리보기를 확인했고, F1에서 Goblin·Skeleton·파란 마법사의 타격 시점과 상태 전환도 같았다. Skeleton의 배후 공격, 비행 몬스터, 보스는 Play로 보지 않았다.

## 근거

- [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.18절(사각형 편집 확장), 4.29절(진입점 통합), 4.33절(통합 검증), 4.36절(타격 배열), 4.89절(시작 거리와 Prefab 미리보기), 4.90절(역할 분리)
- [Agent FSM 리팩토링 결과](../../FSM/Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증)
