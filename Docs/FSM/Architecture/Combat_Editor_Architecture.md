# Agent Combat Editor

캐릭터에 장착된 원본 SO에서 사각형 타격의 **피해량·오프셋·크기**를 편집한다. 애니메이션 미리보기와 Scene Handle로 범위를 확인하고, `Save to SO`로 값을 저장한다.

## 리팩토링 의도

기준 커밋 `9cfebe21`의 Inspector는 버튼을 그리는 코드를 공유하면서도 Handler별 Editor 클래스 네 개를 등록했다. 새 Handler에도 같은 버튼을 붙이기 위해 별도 등록이 필요했다. 파생 Handler를 포괄하는 공용 Inspector로 진입점을 합치고, 이미 쓰던 장착 공격과 타격 데이터 조회 계약을 유지했다.

## 구현 내용

| 구성 | 책임 |
| --- | --- |
| `AgentAttackHandlerEditor` | `[CustomEditor(typeof(AgentAttackHandler), true)]` 한 개로 파생 Handler의 Inspector에 **Open Agent Combat Editor** 버튼을 제공한다. 같은 오브젝트의 `AgentController`를 창의 대상으로 전달한다. |
| `IAttackLoadoutSource` | 대상의 Handler에서 장착 원본 SO와 표시 이름을 제공한다. |
| `IAttackDataSource` | 공격 SO의 직렬화된 타격 데이터 필드명과 오프셋 기준을 제공한다. 단일 데이터는 한 항목으로, 배열은 콤보 단계별 항목으로 표시한다. |
| `AgentCombatEditor`·`BoxAttackRangeEditor` | 선택한 원본 SO의 편집용 값을 표시하고, 수치와 Scene Handle 입력을 받아 저장한다. 사각형 표시와 실행 판정은 `AttackBoxGeometry2D`의 중심·축 계산을 사용한다. |

편집 창은 데몬 슬라임의 Cleave·Jump처럼 사각형 타격이 있는 공격을 표시한다. Flying Eye는 Attack2가 이 계약을 제공한다. 몸통 돌진과 투사체 설정은 해당 공격 SO의 Inspector에서 관리한다.

## 개선 효과와 검증 근거

### 개선 효과

- **Inspector 등록이 4개에서 1개로 줄었다.** `AgentAttackHandler`를 상속하는 새 Handler는 같은 편집 버튼을 자동으로 제공받는다.
- **새 사각형 공격을 같은 도구로 편집할 수 있다.** Handler가 장착 원본을 제공하고 SO가 타격 데이터 계약을 구현하면 기존 창이 편집 항목을 만든다. 공격을 추가할 때 필요한 작업은 장착 설정과 SO의 편집 계약에 집중된다.

### 검증 근거

다섯 캐릭터에서 공용 Inspector와 기존 편집 항목이 유지됐다. 임시 Skeleton Variant에 새 원본 SO 한 개를 연결했을 때 해당 SO가 편집 목록에 표시되는 것도 확인했다. [Combat Editor 통합 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#433-fsm-폴더-정리와-통합-검증) · [Variant 확장 검증](../Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증)

| 대상 | 확인한 편집 항목 수 |
| --- | ---: |
| Player | 4 |
| Goblin·Skeleton | 각 2 |
| Flying Eye | 1 |
| 데몬 슬라임 | 2 |

[AgentCombatEditor](../../../Assets/Editor/AgentCombat/AgentCombatEditor.cs) · [공격 편집 계약](../../../Assets/Scripts/FSM/Agent/Combat/AttackEditingContracts.cs) · [공격 전략과 SO](Attack_Strategy_Architecture.md)
