# Agent Combat Editor

캐릭터에 장착된 원본 SO에서 사각형 타격의 **피해량·오프셋·크기**를 편집한다. 애니메이션 미리보기와 Scene Handle로 범위를 확인하고 `Save to SO`로 저장한다.

진입점과 편집 경로를 하나로 줄인 과정은 [Combat Editor 리팩토링](../../Portfolio/ProjectRE/Combat_Editor_Refactoring.md)에 있다.

## 규칙

- **원본 SO만 편집한다.** Play 중 저장한 값은 실행 복제본에 바로 반영되지 않고 다음 Play부터 쓰인다.
- **입력은 저장 전까지 SO에 쓰지 않는다.** `Save to SO` 한 번이 Undo 한 단계다.
- **편집 화면과 실행 판정은 같은 계산을 쓴다.** 사각형 중심·축은 `AttackBoxGeometry2D`가 계산한다.
- **사각형 타격만 이 창에서 편집한다.** 몸통 돌진·투사체 설정은 해당 공격 SO의 Inspector에서 바꾼다.

## 구조

```mermaid
flowchart LR
    Insp["AgentAttackHandlerEditor<br>Open Agent Combat Editor"] --> Win["AgentCombatEditor"]
    Menu["Window/Custom/<br>Agent Combat Editor"] --> Win
    Win -- "대상 AgentController" --> Load["IAttackLoadoutSource<br>장착 원본·표시 이름"]
    Load -- "IAttackBoxSource인 SO만" --> Entry["편집 항목<br>SO × Hits 인덱스"]
    Entry --> Fields["입력란<br>Damage·Offset·Size"]
    Entry --> Handle["BoxAttackRangeEditor<br>Scene Handle"]
    Fields --> Save["Save to SO<br>_data._hits[인덱스]"]
    Handle --> Save
```

| 클래스 | 역할 |
| --- | --- |
| `AgentAttackHandlerEditor` | `[CustomEditor(typeof(AgentAttackHandler), true)]` 하나로 모든 파생 Handler의 Inspector에 창 열기 버튼을 그린다. 같은 오브젝트의 `AgentController`를 창의 대상으로 넘긴다. |
| `IAttackLoadoutSource` · `IAttackBoxSource` | Handler가 장착 원본과 표시 이름을 제공한다. 사각형 편집을 지원하는 SO는 `IAttackBoxSource`로 오프셋 기준(좌우 반전 또는 공격 방향 회전)을 제공한다. |
| `AgentCombatEditor` | 편집 항목 목록, 입력란, 애니메이션 미리보기, 저장·불러오기를 맡는다. 타격이 여러 개인 SO는 `이름 / 번호`로 항목을 나눈다. |
| `BoxAttackRangeEditor` | 입력란과 Scene의 사각형·중심 이동·크기 조절 Handle을 그린다. |
| `BossAttackRangeGizmo` | 보스를 선택하면 `BossAttackHandler`의 공격별 발동 거리를 Scene에 선으로 표시한다. 편집 기능은 없다. |

현재 편집 항목은 Player 4, Goblin·Skeleton 각 2, 파란 마법사 1, 흑기사 3(횡베기·내려찍기·돌진 베기), Flying Eye 1(Attack2), 잿불 악마 6(스트레이트·반대 손 스트레이트·내려찍기·포효·도약·연속 도약)개다. 타격 목록이 빈 던지기와 사각형 편집을 지원하지 않는 유령의 공격은 항목에 나오지 않는다.

## 사용법

1. **창을 연다.** 캐릭터의 공격 Handler Inspector에서 **Open Agent Combat Editor**를 누른다. 메뉴 `Window > Custom > Agent Combat Editor`로 열면 `Target Agent`에 캐릭터를 직접 넣는다.
2. **공격을 고른다.** `Select Attack`에서 편집할 항목을 고른다. `Attack Strategy Asset`에 편집 대상 원본 SO가 표시된다.
3. **모션을 맞춘다.** `Animation Preview`에서 공격 Clip을 고르고 `Timeline`을 타격 프레임에 맞춘다.
4. **범위를 조절한다.** `Damage`·오프셋·크기를 입력하거나, Scene에서 노란 사각형의 중심을 끌고 흰 점으로 크기를 바꾼다. Handle을 숨기려면 `Show Scene Handles`를 끈다.
5. **저장한다.** `Save to SO`로 원본에 쓴다. 저장 전 값으로 돌아가려면 `Load from SO`, 저장 후 되돌리려면 Undo를 쓴다.
6. **미리보기를 끝낸다.** `Reset Pose / Stop Mode`로 캐릭터 포즈를 복원한다. 창을 닫아도 복원된다.

## 확장

| 추가할 것 | 할 일 |
| --- | --- |
| 새 사각형 공격 | `AgentAttackSO`의 공통 타격 배열을 쓰고 `IAttackBoxSource`를 구현한다. 목록·저장·Handle은 그대로 재사용한다. |
| 새 Handler | `AgentAttackHandler`를 상속하고 `IAttackLoadoutSource`를 구현하면 Inspector 버튼과 목록이 생긴다. |
| 새 오프셋 기준 | `AttackBoxOffsetMode`에 값을 추가하고 `AttackBoxGeometry2D`에 계산을 넣는다. 편집과 판정이 함께 바뀐다. |

[AgentCombatEditor](../../../Assets/Editor/AgentCombat/AgentCombatEditor.cs) · [공격 편집 계약](../../../Assets/Scripts/FSM/Agent/Combat/AttackEditingContracts.cs) · [공격 전략과 SO](Attack_Strategy_Architecture.md)
