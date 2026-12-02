# 몬스터 Controller 책임 분리 계획

## 목표

데몬 슬라임의 행동 판단을 State와 Handler로 옮기고, 지상·비행 몬스터에 중복된 Player 연결을 공통화한다. Controller는 컴포넌트 초기화, FSM 실행, 프레임·이벤트 전달과 생명주기 연결을 맡는다.

## 1단계 — 데몬 슬라임 행동 판단 분리

- [x] `DemonSlimeStateData.Boss`를 제거하고 State와 Factory에 대상·구역, 이동, 공격 의존성을 직접 전달한다. `DemonSlimeEncounter`가 Player의 생존·위치·구역 진입을 판정하고, 최초 위치에 고정된 구역과 몸통 폭을 반영한 X 경계를 제공한다. `Approach`와 JumpAttack이 이 경계를 공유한다.
- [x] AttackHandler는 접지 상태에서 쿨타임이 끝났고 수평 거리가 해당 공격의 `MaxDistance` 이내인 후보를 고른다. 후보 하나는 즉시 발동하고, 여러 개는 균등 추첨한다. Factory는 이 판정을 기존 전이 순서에서 평가한다.
- [x] `DemonSlimeApproachState`가 공통 접근을 맡는다. 즉시 발동할 후보가 없고 쿨타임이 끝난 공격이 있으면 구역 경계 안에서 플레이어 쪽으로 이동한다. 모든 공격이 쿨타임이면 거리와 관계없이 정지한다. 이동 중에도 매 프레임 공격을 평가한다. Cleave 전용 접근 예약과 `Pursuit Distance`·`Pursuit Duration` 설정을 제거한다.
- [x] Cleave는 발동 거리 6 이내에서 근접 타격을 실행한다. JumpAttack은 발동 거리 12 이내에서 시작하고 도약 이벤트에서 Player X를 고정한다. 이동 속도는 목표까지의 거리와 예상 체공 시간으로 정한다. 타격 범위와 회복 진입부터 적용하는 쿨타임을 유지한다.
- [x] 피해 색상 표현을 별도 객체로 옮긴다. `Recovery`에만 기존 `GetHitTransition`을 등록하고 사망 전이를 먼저 평가한다. Controller는 Hit·Death 종료 이벤트를 해당 상태에 전달하고, 공격 이벤트는 생존 조건을 확인한 뒤 활성 공격 State에 전달한다. 각 공격 전략이 자기 이벤트를 해석한다.

**검증**

- `InGame`에서 수평 거리 8일 때 준비된 JumpAttack의 즉시 발동을 확인한다. JumpAttack이 쿨타임이고 Cleave가 준비됐으면 접근하며, 쿨타임이 이어지면 거리 6 이내에서 Cleave를 발동한다. 접근 중 거리 6에 들어오기 전에 JumpAttack이 준비되면 즉시 선택되는지도 확인한다.
- 두 공격이 준비된 거리 6 이내의 무작위 선택과 모든 공격이 쿨타임일 때의 정지·재개를 확인한다. JumpAttack의 착지·구역 경계와 두 공격의 피해 판정도 확인한다.
- 비치명 피격의 색상 변화·복원, 회복 중 경직, 사망 우선 처리, 비활성화 시 구독 정리를 확인한다. Unity 컴파일, Prefab·Scene 설정, 장착 SO 조회와 발동 거리 Gizmo도 확인한다.

Unity 컴파일과 전투 Play 시나리오를 통과했다. Gizmo 조회는 Cleave 6, JumpAttack 12를 반환했다. Scene 뷰 캡처에서 거리 라벨은 확인하지 못했다. [검증 기록](Refactoring_Log/FSM_Refactoring_Source_Log.md#421-데몬-슬라임-controller-책임-분리)을 참고한다.

## 2단계 — 지상·비행 몬스터 Player 연결 공통화

- [ ] 두 Controller가 소유하는 공용 Player 연결 객체를 추가한다. `ScenePlayerManager`에 Player가 있으면 즉시 전달하고, 그 외에는 `Managers.Instance.Player`의 변경 이벤트에 구독한 뒤 현재 Player를 전달한다. 비활성화 때 구독을 해제하고 재활성화 때 현재 Player를 다시 연결한다.
- [ ] Controller의 기존 바인딩 콜백에서 각 TargetHandler에 필요한 Health·Collider를 전달하고 Player 해제 시 대상을 지운다. 지상의 높이 조건, 비행의 거리·시야 조건과 대상 갱신 후 FSM을 실행하는 순서를 보존한다. 비행은 전이와 이동 정리 다음에 대기 중인 넉백을 적용한다.

**검증** — 직접 배치된 Player가 있는 `InGame`과 등록 이벤트를 사용하는 `InGameChunk`에서 지상·비행 몬스터가 Player를 연결하는지 확인한다. 등록·해제·교체와 몬스터 비활성화·재활성화 시 대상과 구독이 정상 정리되는지 확인한다. 두 몬스터의 대상 상실·복귀, 비행의 공격·후퇴와 피격 넉백을 회귀 검증한다.

## 완료 처리

- 두 단계의 Unity 컴파일·Play 결과를 [FSM 리팩토링 로그](Refactoring_Log/FSM_Refactoring_Source_Log.md)에 기록하고, 확인하지 못한 항목은 별도로 남긴다. Git 커밋은 명시적인 요청을 받았을 때 진행한다.
- 두 단계의 검증이 끝나면 [데몬 슬라임 보스전 확장 계획](Demon_Slime_Combat_Expansion_Plan.md)의 일시정지 표시를 해제하고 이 리팩토링 계획 문서를 삭제한다.
