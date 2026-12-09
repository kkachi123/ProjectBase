# FSM 코드 규칙 정리 결과

## 작업 의도

FSM과 보스 탄환 코드를 작업 지침의 코드 구조 원칙에 맞췄다. 원칙은 클래스당 역할 하나, 확장 지점의 추상화, DRY, 불가능한 상태에 대한 방어 코드 금지다. 고정 맵 Run에 배치한 보스가 Player를 인식하지 못하는 문제가 있었다. 연사 도중 보스가 사망해도 남은 탄이 발사되는 문제도 함께 해결했다.

공격 SO(`AgentAttackSO` 계열)는 AGENTS.md의 예외 규정에 따라 로직과 실행 상태를 가진 전략 객체로 유지한다. 실행 상태는 개체별 복제본에만 둔다.

## 작업 전후

변경 전 기준은 `38e1d007e`다.

| 범위 | 변경 전 | 변경 후 |
| --- | --- | --- |
| Player 연결 | `MonsterPlayerConnection`은 일반 몬스터만 썼다. 보스는 `ScenePlayerManager`가 없는 고정 맵 Run에서 Player를 받지 못했다. | `AgentPlayerConnection`을 몬스터와 보스가 함께 쓴다. Scene 배치 Player를 먼저 쓰고, 없으면 `Managers.Player`의 현재 Player를 쓴다. 보스는 Player 교체 알림도 받는다. |
| 보스 탄환 | `PooledBulletEmitter2D`가 일정 관리, 반원 배치, 벽 제한, 탄환 Animator 초기화를 함께 처리했다. | 반원 배치와 벽 제한은 `BulletFormation2D`, 탄환 초기화는 `PooledProjectile2D.PrepareHeld()`가 맡는다. 발사기는 일정과 조준만 맡는다. 보스나 Player가 사망하면 준비탄을 풀로 돌려보낸다. |
| 지형 검사 | 점프 공격과 Flying Eye가 접촉·Cast 검사를 각각 구현했다. | `BodyTerrainProbe2D`가 바닥 접촉과 벽까지 거리를 계산한다. 벽 판정 법선 기준은 생성자로 받는다. 점프 진행 상태는 `Ready·Airborne·Landed` enum으로 관리한다. |
| 방어 코드 | Controller·Animator·Dash·Setup·보스에 null 조건부 호출, 오류 로그, try/finally가 있었다. Dash 핸들러와 `WallDetector`는 Player Variant에만 있었다. | 필수 컴포넌트는 `RequireComponent`로 선언한다. 두 컴포넌트와 Variant의 설정을 기본 `Player.prefab`에 합치고 Variant를 삭제했다. 입력 등록은 `TestPlayerManager.RegisterPlayer`로 옮겼다. |
| 입력 전이 | Attack·Dash·Jump 전이가 구독·해제·요청 플래그를 각각 구현했다. | `InputRequestTransition`이 공통 처리를 맡는다. 파생 클래스는 시작 조건과 요청 유지 여부만 정한다. |
| 보스 1회 타격 | Cleave·Howling·SwordWave가 `_hitApplied` 검사를 각각 구현했다. | `GroundedBossBoxAttackSO.TryApplyHitOnce`를 함께 쓴다. |
| 공격 초기화 | Player와 지상 몬스터의 `Initialize`가 참조를 4~7개 매개변수로 받았다. | `PlayerAttackContext`와 `GroundedMonsterAttackContext`를 하나씩 받는다. 보스와 비행 몬스터는 이미 이 방식을 쓰고 있었다. |
| 표기·캡슐화 | `AgentStateBase`의 전이 목록과 전환 콜백이 public 필드였다. 이름·BOM·들여쓰기도 파일마다 달랐다. | 전이 목록은 private이고 전환 알림은 event다. State 의존성 필드는 readonly다. `AgentDashHandler2D`는 `PlayerDashHandler2D`로 이름을 바꿨으며 GUID는 그대로다. |

## 개선 효과

- **보스를 고정 맵에 배치할 수 있다.** 몬스터와 보스가 같은 연결 규칙을 쓰므로 3주 차 보스방도 별도 연결 코드 없이 만들 수 있다.
- **보스가 사망한 뒤 공격이 남지 않는다.** 탄환 배치 수식을 고칠 곳은 `BulletFormation2D` 한 곳이다. 모션 문자열은 투사체 쪽에만 있다.
- **같은 규칙의 수정 지점이 하나로 줄었다.** 지형 검사, 입력 요청 처리, 1회 타격 확인이 각각 한 클래스에 모였다.
- **새 공격 전략이 시그니처 변경 없이 참조를 꺼내 쓴다.** 실행 참조를 추가할 때 context에 속성만 더하면 된다. 기존 전략은 고치지 않는다.
- **누락이 숨겨지지 않는다.** 필수 부품이 빠지면 Prefab 편집 단계나 첫 호출에서 바로 드러난다.

## 검증 결과

2026-12-09~10에 Unity CLI Play와 가상 입력으로 확인했다. 모든 단계에서 컴파일 오류와 Console 오류는 0건이었다.

| 범위 | 관찰한 결과 |
| --- | --- |
| **보스 연결** | `Map_Start`에 임시 생성한 데몬 슬라임이 Run Player에 연결돼 공격했다. 리스폰 후에도 오류가 없었다. `InGame`에서는 `ScenePlayerManager`의 Player에 연결됐다. |
| **보스 탄환** | 체력 100%에서 2발, 40%에서 5발을 준비했다. 준비 중 보스나 Player가 사망하면 준비탄이 풀로 돌아가고 발사되지 않았다. |
| **지형 검사** | 점프 공격은 목표를 고정했고, 임시 벽 앞에서 멈췄다. 착지 피해는 1회 들어갔고, 시간 초과 시에는 피해 없이 끝났다. Flying Eye 돌진은 벽 면에서 멈췄고, 벽에 붙은 상태의 후퇴는 바로 끝났다. |
| **Player** | 이동, 점프 중 공격, Dash, 콤보, 피격을 확인했다. 대화 중 입력 차단과 해제, 사망 리스폰 후 새 입력 등록도 확인했다. 스태미나 0에서 넣은 공격 요청은 회복 시점에 시작됐다. 공중에서 받은 Dash·Jump 요청은 착지 뒤 전이를 일으키지 않았다. |
| **공격 초기화** | Player 콤보·공중 공격 복제본과 Skeleton 일반·배후 공격 복제본이 모두 자기 개체의 참조를 받았다. 지상 콤보 피해는 1·1·3, 공중 공격 피해는 1이었다. Skeleton은 약 1.6초 간격으로 2 피해를 줬다. |
| **보스 1회 타격** | Cleave·SwordWave·Howling의 타격 프레임을 세 번 호출해도 피해는 한 번만 들어갔다. |
| **에셋** | `Assets/Prefabs` 전체의 Missing Script는 0건이었다. Title·InGame·RoomTemplateMovementSample Scene은 기본 Player Prefab을 참조하고 인스턴스 Override도 유지됐다. |

벽 근처 탄환 배치는 계산식이 바뀌지 않아 따로 확인하지 않았다. `InGame`을 직접 실행하면 기존 `InGameUI.Awake()`의 Managers 참조 오류가 재현되며, 이번 변경과는 관계가 없다.

[공격 전략 구조](../../Architecture/Attack_Strategy_Architecture.md) · [Agent FSM 구조](../../Architecture/Agent_FSM_Architecture.md) · [투사체 ObjectPool](../../Architecture/Projectile_Pooling_Architecture.md) · [State 확장 가이드](../../ProjectSkill/FSM_State_Extension_Guide.md)
