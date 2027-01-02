# Agent Combat Editor

[목차](README.md) · 이전: [03 투사체 풀](03_Projectile_Pooling.md) · 다음: [05 맵 로드](05_Map_Scene_Loading.md)

캐릭터에 장착된 원본 공격 SO의 **타격(피해량·오프셋·크기)과 나머지 설정(시작 거리·간격·돌진 속도 등)**을 편집한다. 애니메이션 미리보기와 Scene Handle로 범위를 확인하고 `Save to SO`로 저장한다.

진입점과 편집 경로를 하나로 줄인 과정은 [Combat Editor 리팩토링](../Portfolio/ProjectRE/Combat_Editor_Refactoring.md)에 있다.

## 규칙

- **원본 SO만 편집한다.** Play 중 저장한 값은 실행 복제본에 바로 반영되지 않고 다음 Play부터 쓰인다.
- **입력은 저장 전까지 SO에 쓰지 않는다.** `Save to SO` 한 번이 Undo 한 단계다. Undo는 에디터 안의 값만 되돌리므로, 파일까지 되돌리려면 프로젝트를 저장한다. 저장하지 않은 입력이 있으면 Undo를 해도 입력을 그대로 둔다.
- **편집 화면과 실행 판정은 같은 계산을 쓴다.** 사각형 중심·축은 `AttackBoxGeometry2D`가 계산한다.
- **장착한 공격은 모두 목록에 나온다.** 오프셋·크기와 Scene Handle은 사각형 타격에만 나온다. 투사체의 속도·수명은 `ProjectileDataSO`의 Inspector에서 바꾼다.
- **미리보기와 Scene Handle은 화면에 있는 캐릭터에만 나온다.** 대상이 Prefab 파일이면 수치만 편집하고, 그 Prefab을 열면 열린 캐릭터로 대상을 바꾼다. 닫으면 파일로 되돌린다. 고른 공격과 저장 전 입력은 유지한다.
- **스크립트를 다시 컴파일해도 대상·공격·클립 선택은 유지한다.** 저장 전 입력은 사라진다.
- **시작 거리는 타격 범위와 따로 정한다.** 지상 공격은 두 중심의 수평 거리, 비행 공격은 2D 거리로 고른다. Scene의 표시는 저장된 값을 그린다.

## 구조

```mermaid
flowchart LR
    Insp["AgentAttackHandlerEditor<br>Open Agent Combat Editor"] --> Win["AgentCombatEditor"]
    Menu["Window/Custom/<br>Agent Combat Editor"] --> Win
    Win -- "대상 AgentController" --> Load["IAttackLoadoutSource<br>장착 원본·표시 이름"]
    Load --> Entry["편집 항목<br>SO × Hits 인덱스"]
    Entry --> Damage["피해량"]
    Entry -- "IAttackBoxSource" --> Box["BoxAttackRangeEditor<br>Offset·Size·Scene Handle"]
    Entry --> Settings["AttackSettingsFields<br>나머지 설정"]
    Damage --> Save["Save to SO"]
    Box --> Save
    Settings --> Save
```

### 편집 창

`AgentCombatEditor`는 대상과 공격을 고르고 화면을 배치한다. 입력값, 미리보기, 입력란은 각 클래스에 맡긴다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    AgentAttackHandlerEditor --> AgentCombatEditor : 창 열기
    AgentCombatEditor --> AttackDraft : 입력값
    AgentCombatEditor --> AgentAnimationPreview : 자세 미리보기
    AgentCombatEditor --> IAttackLoadoutSource : 장착 목록
    AgentCombatEditor --> IAttackBoxSource : 오프셋 기준
    AgentCombatEditor --> BoxAttackRangeEditor : 사각형 편집
    AgentCombatEditor --> AttackSettingsFields : 나머지 설정
    AgentCombatEditor --> PrefabStageTarget : 대상 전환
    AttackDraft --> AgentAttackSO : 읽기와 저장
```

### 범위 계산과 Scene 표시

편집 화면과 실행 판정이 같은 계산을 쓴다. 시작 거리 표시는 일반 몬스터와 보스가 따로 그린다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BoxAttackRangeEditor --> AttackBoxGeometry2D : 편집 범위
    AgentAttackBox2D --> AttackBoxGeometry2D : 실행 판정
    FlyingFrameRushAttackSO --> AttackBoxGeometry2D : 실행 판정
    MonsterAttackRangeGizmo --> MonsterAttackSO : 시작 거리
    BossAttackRangeGizmo --> BossAttackHandler : 거리 구간
```

### 장착 목록을 제공하는 Handler

`«»`는 그 인터페이스를 구현하는 클래스다. 자식 Handler는 부모의 구현을 그대로 쓴다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    class PlayerAttackHandler {
        <<IAttackLoadoutSource>>
    }
    class EnemyAttackHandler {
        <<IAttackLoadoutSource>>
    }
    AgentAttackHandler <|-- PlayerAttackHandler
    AgentAttackHandler <|-- EnemyAttackHandler
    EnemyAttackHandler <|-- MonsterAttackHandler
    EnemyAttackHandler <|-- BossAttackHandler
    MonsterAttackHandler <|-- GroundedMonsterAttackHandler
    MonsterAttackHandler <|-- FlyingMonsterAttackHandler
```

### 사각형 범위를 편집하는 공격 SO

적 공격은 실제로 사각형으로 타격하는 SO만 `IAttackBoxSource`를 구현한다. Player 공격은 모두 사각형이라 부모인 `PlayerAttackSO`가 구현한다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    EnemyAttackSO <|-- MonsterAttackSO
    EnemyAttackSO <|-- BossAttackSO
    MonsterAttackSO <|-- GroundedMonsterAttackSO
    MonsterAttackSO <|-- FlyingMonsterAttackSO
    GroundedMonsterAttackSO <|-- GroundedMonsterMotionAttackSO
    GroundedMonsterMotionAttackSO <|-- GroundedMonsterMeleeAttackSO
    GroundedMonsterMotionAttackSO <|-- GroundedMonsterProjectileAttackSO
    FlyingMonsterAttackSO <|-- FlyingFrameRushAttackSO
    BossAttackSO <|-- GroundedBossBoxAttackSO
    class GroundedBossBoxAttackSO {
        <<IAttackBoxSource>>
    }
    class GroundedMonsterMeleeAttackSO {
        <<IAttackBoxSource>>
    }
    class FlyingFrameRushAttackSO {
        <<IAttackBoxSource>>
    }
```

### 클래스별 역할

| 클래스 | 역할 |
| --- | --- |
| `AgentAttackHandlerEditor` | `[CustomEditor(typeof(AgentAttackHandler), true)]` 하나로 모든 파생 Handler의 Inspector에 창 열기 버튼을 그린다. 같은 오브젝트의 `AgentController`를 창의 대상으로 넘긴다. |
| `IAttackLoadoutSource` · `IAttackBoxSource` | Handler가 장착 원본과 표시 이름을 제공한다. 적은 에셋 이름, Player는 역할 이름으로 표시한다. 사각형 타격을 쓰는 SO는 `IAttackBoxSource`로 오프셋 기준(좌우 반전 또는 공격 방향 회전)을 제공한다. |
| `AgentCombatEditor` | 대상과 공격을 고르고 화면을 배치한다. 타격이 여러 개인 SO는 `이름 / 번호`로 항목을 나누고, 타격이 없는 SO는 한 항목으로 둔다. |
| `AttackDraft` | 고른 공격의 저장 전 입력값을 보관하고 저장하거나 다시 불러온다. |
| `AgentAnimationPreview` | 클립과 시점을 골라 자세를 보여 주고 원래 자세로 되돌린다. |
| `AttackSettingsFields` | SO에서 타격 목록을 뺀 나머지 직렬화 값을 모두 그린다. 공격 종류별 분기가 없다. |
| `BoxAttackRangeEditor` | 입력란과 Scene의 사각형·중심 이동·크기 조절 Handle을 그린다. |
| `PrefabStageTarget` | Prefab 파일의 캐릭터와 열린 Prefab 안의 캐릭터를 서로 바꿔 준다. |
| `MonsterAttackRangeGizmo` | 일반 몬스터를 선택하면 공격별 시작 거리를 Scene에 표시한다. 지상은 머리 위 가로선, 비행은 원이다. 편집 기능은 없다. |
| `BossAttackRangeGizmo` | 보스를 선택하면 `BossAttackHandler`의 공격별 발동 거리를 Scene에 선으로 표시한다. 편집 기능은 없다. |

현재 편집 항목은 Player 4, Goblin·Skeleton 각 2, 파란 마법사 1, 흑기사 3(횡베기·내려찍기·돌진 베기), Flying Eye 3, 유령 2, 잿불 악마 7(스트레이트·반대 손 스트레이트·내려찍기·포효·도약·연속 도약·던지기)개다. Flying Eye의 Attack1·3과 유령·파란 마법사의 공격은 피해량과 나머지 설정만, 타격 목록이 빈 던지기는 나머지 설정만 나온다.

## 사용법

1. **창을 연다.** 캐릭터의 공격 Handler Inspector에서 **Open Agent Combat Editor**를 누른다. 메뉴 `Window > Custom > Agent Combat Editor`로 열면 `Target Agent`에 캐릭터를 직접 넣는다.
2. **공격을 고른다.** `Select Attack`에서 편집할 항목을 고른다. `Attack Strategy Asset`에 편집 대상 원본 SO가 표시된다.
3. **모션을 맞춘다.** 대상이 Prefab 파일이면 `Open Prefab`으로 연다. `Animation Preview`에서 공격 Clip을 고르고 `Timeline`을 타격 프레임에 맞춘다.
4. **범위를 조절한다.** `Damage`·오프셋·크기를 입력하거나, Scene에서 노란 사각형의 중심을 끌고 흰 점으로 크기를 바꾼다. Handle을 숨기려면 `Show Scene Handles`를 끈다.
5. **시작 거리를 맞춘다.** `Attack Distance`를 바꾸고 저장한 뒤, 몬스터를 선택해 Scene의 하늘색 선이나 원으로 확인한다.
6. **저장한다.** `Save to SO`로 원본에 쓴다. 저장 전 값으로 돌아가려면 `Load from SO`, 저장 후 되돌리려면 Undo를 쓴다.
7. **미리보기를 끝낸다.** `Reset Pose / Stop Mode`로 캐릭터 포즈를 복원한다. 창을 닫아도 복원된다.

## 확장

| 추가할 것 | 할 일 |
| --- | --- |
| 새 사각형 공격 | `AgentAttackSO`의 공통 타격 배열을 쓰고 `IAttackBoxSource`를 구현한다. 목록·저장·Handle은 그대로 재사용한다. |
| 새 설정 값 | 공격 SO에 직렬화 필드를 추가하면 입력란이 저절로 생긴다. |
| 새 적 Handler | `EnemyAttackHandler`를 상속하고 `AttackSources`로 장착한 원본을 알려 주면 Inspector 버튼과 목록이 생긴다. |
| 새 오프셋 기준 | `AttackBoxOffsetMode`에 값을 추가하고 `AttackBoxGeometry2D`에 계산을 넣는다. 편집과 판정이 함께 바뀐다. |

[AgentCombatEditor](../../Assets/Editor/AgentCombat/AgentCombatEditor.cs) · [공격 편집 계약](../../Assets/Scripts/FSM/Agent/Combat/AttackEditingContracts.cs) · [공격 전략과 SO](02_Attack_Strategy.md)
