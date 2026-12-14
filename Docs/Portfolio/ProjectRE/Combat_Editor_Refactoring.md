# Combat Editor 리팩토링

캐릭터에 장착된 원본 공격 SO의 사각형 타격(피해·오프셋·크기)을 애니메이션 미리보기와 Scene Handle로 편집하는 Editor 창이다. 공격 SO 구조가 바뀔 때마다 편집 경로를 맞췄고, Handler별 Inspector 진입점과 SO별 직렬화 경로를 하나로 줄였다.

Notion 절: 06 CombatEditor 제작과 현재 SO 구조 대응 · 현재 구조: [Agent Combat Editor](../../FSM/Architecture/Combat_Editor_Architecture.md)

## 작업 구간과 작성 방식

| 단계 | 기간 | 기준 커밋 | 작성 방식 |
| --- | --- | --- | --- |
| 최초 제작 | 2026-04 | `bbe59e4a4`(수정 기록) | 미지정 |
| 사각형 타격 편집 확장(Flying Eye·데몬 슬라임) | 2026-12-01 | — | 미지정 |
| Inspector 진입점 통합 | 2026-12-04 | 변경 전 `9cfebe21` | 미지정 |
| 공통 타격 배열 대응 | 2026-12-05 | 변경 전 `d1ff759e` | 미지정 |

## 이전 구조

- **진입점:** 버튼을 그리는 코드는 공유하면서도 Handler마다 Editor 클래스 네 개를 등록했다. 새 Handler를 만들면 Inspector 클래스도 추가해야 했다.
- **편집 데이터:** `IAttackDataSource`가 SO마다 다른 직렬화 경로와 오프셋 기준을 함께 제공했고, 창은 단일 값과 배열을 나눠 처리했다.

## 개선 구조

| 항목 | 변경 후 |
| --- | --- |
| 진입점 | `[CustomEditor(typeof(AgentAttackHandler), true)]` 하나(`AgentAttackHandlerEditor`)가 모든 파생 Handler에 **Open Agent Combat Editor** 버튼을 제공한다. |
| 장착 목록 | `IAttackLoadoutSource`가 Handler의 장착 원본 SO와 표시 이름을 제공한다. |
| 편집 데이터 | `AgentAttackSO.Hits`의 항목마다 편집 항목을 만들고, 공통 경로 `_data._hits`와 인덱스로 저장한다. |
| 사각형 편집 계약 | `IAttackBoxSource`가 사각형 편집 대상과 오프셋 기준만 제공한다. 표시와 실행 판정은 `AttackBoxGeometry2D`의 계산을 공유한다. |

## 효과

- **Inspector 등록이 4개에서 1개로 줄었다.** `AgentAttackHandler`를 상속한 새 Handler는 같은 편집 버튼을 자동으로 받는다.
- **사각형 공격의 편집 경로가 하나로 줄었다.** 새 사각형 공격은 공통 타격 배열과 `IAttackBoxSource`만 쓰면 목록과 저장 기능을 재사용한다.
- **편집 화면과 실제 판정이 같은 계산을 쓴다.** 범위 표시가 런타임 판정과 어긋나지 않는다.

## 검증

다섯 캐릭터에서 공용 Inspector와 편집 항목 수가 유지됐고, 임시 Skeleton Variant에 장착한 원본 SO도 목록에 나왔다. 메모리에 복제한 Player 콤보 SO에서 2타 값을 저장하자 그 항목만 바뀌고 원본 SO와 시작 비용은 유지됐다.

| 대상 | 편집 항목 수 |
| --- | ---: |
| Player | 4 |
| Goblin·Skeleton | 각 2 |
| Flying Eye | 1 |
| 데몬 슬라임 | 2 |

## 근거

- [FSM 로그](../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md) 4.18절(사각형 편집 확장), 4.29절(진입점 통합), 4.33절(통합 검증), 4.36절(타격 배열)
- [Agent FSM 리팩토링 결과](../../FSM/Work/Result/Agent_FSM_Refactoring_Result.md#신규-확장-검증)
