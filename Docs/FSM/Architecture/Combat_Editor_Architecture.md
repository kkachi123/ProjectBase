# Agent Combat Editor

캐릭터에 장착된 원본 SO에서 사각형 타격의 **피해량·오프셋·크기**를 편집한다. 애니메이션 미리보기와 Scene Handle로 범위를 확인하고, `Save to SO`로 값을 저장한다.

## 리팩토링 의도

기준 커밋 `9cfebe21`의 Inspector는 버튼을 그리는 코드를 공유하면서도 Handler별 Editor 클래스 네 개를 등록했다. 파생 Handler를 포괄하는 공용 Inspector로 진입점을 합쳤다. 후속 작업으로 SO마다 다른 직렬화 경로를 처리하던 편집 흐름도 공통 타격 배열에 맞춰 통일했다.

## 구현 내용

| 구성 | 책임 |
| --- | --- |
| `AgentAttackHandlerEditor` | `[CustomEditor(typeof(AgentAttackHandler), true)]` 한 개로 파생 Handler의 Inspector에 **Open Agent Combat Editor** 버튼을 제공한다. 같은 오브젝트의 `AgentController`를 창의 대상으로 전달한다. |
| `IAttackLoadoutSource` | 대상의 Handler에서 장착 원본 `AgentAttackSO`와 표시 이름을 제공한다. |
| `IAttackBoxSource` | 사각형 편집을 지원하는 공격에서 오프셋 기준을 제공한다. |
| `AgentAttackSO` | 공통 타격 배열 `_data._hits`를 보관한다. 창은 배열의 요소별로 편집 항목을 표시한다. |
| `AgentCombatEditor`·`BoxAttackRangeEditor` | 선택한 원본 SO의 편집용 값을 표시하고, 수치와 Scene Handle 입력을 받아 저장한다. 사각형 표시와 실행 판정은 `AttackBoxGeometry2D`의 중심·축 계산을 사용한다. |

편집 창은 데몬 슬라임의 Cleave·Jump처럼 사각형 타격이 있는 공격을 표시한다. Flying Eye는 Attack2가 이 계약을 제공한다. 몸통 돌진과 투사체 설정은 해당 공격 SO의 Inspector에서 관리한다.

### 타격 배열 편집 전후

| 항목 | 변경 전 (`d1ff759e`) | 변경 후 |
| --- | --- | --- |
| 편집 데이터 위치 | `IAttackDataSource`가 제공한 SO별 경로를 조회하고, 단일 값과 배열을 나눠 처리했다. | `AgentAttackSO.Hits`의 항목마다 편집 항목을 만든다. 공통 경로 `_data._hits`와 항목 인덱스로 선택한 값을 저장한다. |
| 사각형 편집 계약 | `IAttackDataSource`가 직렬화 필드 경로와 오프셋 기준을 함께 제공했다. | `IAttackBoxSource`가 사각형 편집 대상과 오프셋 기준을 제공한다. |

## 개선 효과와 검증 근거

### 개선 효과

- **Inspector 등록이 4개에서 1개로 줄었다.** `AgentAttackHandler`를 상속하는 새 Handler는 같은 편집 버튼을 자동으로 제공받는다.
- **사각형 공격의 편집 경로가 하나로 줄었다.** 새 사각형 공격은 공통 타격 배열과 `IAttackBoxSource`를 사용해 목록과 저장 기능을 재사용한다.

### 검증 근거

다섯 캐릭터에서 공용 Inspector와 편집 항목 수가 유지됐다. 임시 Skeleton Variant에 장착한 원본 SO도 목록에 표시됐다. 타격 배열 전환 후 메모리에 복제한 Player 콤보 SO에서 2타 값을 저장해 선택한 항목만 바뀌고, 원본 SO와 시작 비용이 유지됨을 확인했다. [Combat Editor 통합 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#433-fsm-폴더-정리와-통합-검증) · [Variant 확장 검증](../Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증) · [타격 배열 저장 검증](../Refactoring_Log/FSM_Refactoring_Source_Log.md#436-공격-타격-배열과-player-비용-분리)

| 대상 | 확인한 편집 항목 수 |
| --- | ---: |
| Player | 4 |
| Goblin·Skeleton | 각 2 |
| Flying Eye | 1 |
| 데몬 슬라임 | 2 |

[AgentCombatEditor](../../../Assets/Editor/AgentCombat/AgentCombatEditor.cs) · [공격 편집 계약](../../../Assets/Scripts/FSM/Agent/Combat/AttackEditingContracts.cs) · [공격 전략과 SO](Attack_Strategy_Architecture.md)
