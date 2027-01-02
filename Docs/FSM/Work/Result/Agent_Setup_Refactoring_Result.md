# Agent Setup 구조 통일 결과

## 작업 의도

Agent의 부품 초기화와 FSM 실행을 같은 위치에서 찾을 수 있도록 책임을 정리했다. 지상·비행 몬스터가 함께 수정해야 하는 실행 수명과 전이 규칙을 공용화했다.

## 작업 전후

변경 전 기준은 `f342da1d`다. Player와 두 일반 몬스터 Controller가 부품을 직접 연결했고, 보스는 `BossCombatSetup`을 통해 상태와 부품을 받았다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    PlayerController --> PlayerStateFactory
    MonsterController <|-- GroundedMonsterController
    MonsterController <|-- FlyingMonsterController
    GroundedMonsterController --> GroundedMonsterStateFactory
    FlyingMonsterController --> FlyingMonsterStateFactory
    BossController --> BossCombatSetup
```

변경 후 Player·일반 몬스터·보스가 각 Setup에서 초기화된 부품과 State를 받는다. Player는 `Awake`에서 조립하고, 일반 몬스터는 `Awake`에서 부품을 확보한 뒤 `Start`에서 최초 위치와 상태를 확정한다. 보스는 `Start`에서 조립한다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction TB
    PlayerController --> PlayerSetup
    PlayerSetup --> PlayerStateFactory
    MonsterController --> MonsterSetup
    MonsterSetup <|-- GroundedMonsterSetup
    MonsterSetup <|-- FlyingMonsterSetup
    GroundedMonsterSetup --> GroundedMonsterStateFactory
    FlyingMonsterSetup --> FlyingMonsterStateFactory
    BossController --> BossCombatSetup
```

## 개선 효과

| 변경 | 효과 |
| --- | --- |
| 조립을 Setup으로 이동 | Player의 입력·Motor·공격 부품은 `PlayerSetup`, 일반 몬스터의 이동 방식별 부품은 각 `MonsterSetup`, 데몬 슬라임 부품은 `DemonSlimeCombatSetup`에서 찾을 수 있다. |
| 일반 몬스터 실행기 통합 | Player 연결, 감지 갱신, 공격 종료 신호와 실행 SO 해제의 수정 지점이 `MonsterController` 한 곳으로 줄었다. 지상 접지 갱신과 비행 전환 후 넉백은 각 Setup에 연결돼 실행 순서가 드러난다. |
| 전이 정책 공용화 | 사망·피격 우선순위와 재인식 시 추적 전환은 `MonsterTransitionRules`에서 한 번 정의한다. 전이 이벤트 객체는 State마다 독립적으로 생성한다. |
| Prefab 상속 활용 | 기존 지상·비행 Controller 스크립트 GUID를 Setup에 이어받아 Motor·행동 SO Override를 유지했다. 체력 SO Override는 공용 Controller에, Player Variant의 Motor SO Override는 `PlayerSetup`에 옮겼다. |

## 검증 결과

2026-12-06 Unity CLI `eval`과 가상 입력으로 확인했다.

| 범위 | 관찰한 결과 |
| --- | --- |
| **Player · Title → InGameChunk** | 등록 완료 후 HUD 스태미나 바인딩, 이동·점프·낙하·착지, 약 2.4 유닛에서 벽 Dash 종료, 지상 1→2→3타, 공중 공격, 스태미나 소비·회복을 확인했다. 연속 피격에 첫 피해만 수락하고 이후 사망 모션이 Run 실패를 전달했다. |
| **Goblin·Skeleton** | 순찰 대기→순찰→추적, Goblin 일반 공격과 Skeleton 배후 접근 후 공격에서 피해 2씩 적용, 상실 대기→복귀→재인식과 피격·사망을 확인했다. 각 개체의 공격 SO 두 개는 Controller 재활성화 시 재사용되고 사망 제거 후 해제됐다. |
| **Flying Eye** | 순찰→추적, 상실 대기→복귀→재인식을 확인했다. Attack1 피해 2, Attack2의 서로 다른 공격 시점별 피해 3, Attack3의 투사체 생성을 확인했다. Attack1·2는 후퇴를 마칠 때, Attack3은 발사 모션을 마칠 때 1.5초 간격을 시작했다. 공격·후퇴 중 피격 시 넉백이 남았고, 피격 종료 후 후퇴를 다시 시작하지 않았다. 재활성화·파괴 후 실행본 수명도 확인했다. |
| **데몬 슬라임** | Jump 실제 착지 피해 3, Cleave 피해 2, 회복 진입 시 쿨타임, 회복 중 경직과 치명타 우선 전이, 사망 모션 종료 후 제거를 확인했다. |
| **대상 등록과 에셋** | Run에서 지연 등록·Player 교체·등록 해제·몬스터 재활성화 후 재연결을 확인했다. 컴파일 오류와 Prefab 10개·씬 4개의 Missing Script는 0건이다. Setup·Animator·Animation Event·SO 참조를 대조했고, 맵 미리보기의 목표 배치 EditMode 테스트 1건이 통과했다. 보스 구역의 씬 Override는 38 × 18, Y 오프셋 5다. |

`InGame` 직접 실행에서는 기존 `InGameUI.Awake()`의 Managers 참조 오류가 재현됐다. 기존 Player 기본 템플릿의 Motor 참조는 이전 전부터 해석되지 않았고, 실제 스폰에 쓰이는 Variant의 유효한 Motor SO를 이전했다. 씬은 편집 상태를 유지했다.

[현재 클래스 관계도](../../Architecture/Agent_FSM_Architecture.md) · [Agent 제작 가이드](../../ProjectSkill/FSM_Agent_Creation_Guide.md) · [지상 몬스터 제작 가이드](../../ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md)
