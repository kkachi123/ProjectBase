# 몬스터 Controller 책임 분리 계획

## 목표

데몬 슬라임의 행동 판단을 State와 Handler로 옮기고, 지상·비행 몬스터에 중복된 Player 연결을 공통화한다. Controller는 컴포넌트 초기화, FSM 실행, 프레임·이벤트 전달과 생명주기 연결을 맡는다.

## 1단계 — 데몬 슬라임 행동 판단 분리

- [ ] `DemonSlimeStateData.Boss`를 제거하고 State와 Factory에 대상·구역, 이동, 공격에 필요한 의존성을 전달한다. 보스 전투 구역 객체가 Player의 생존·위치·구역 진입 여부를 제공한다. 최초 구역 좌표와 몸통 폭을 반영한 X 경계 계산을 `Approach`와 JumpAttack이 공유한다. 씬에 배치된 Player를 연결하는 기존 시점과 구역의 직렬화 설정을 보존한다.
- [ ] `DemonSlimeApproachState`가 쿨타임 대기, 접지 상태와 구역 경계를 고려한 접근, 이동 모션을 처리한다. AttackHandler가 접지 후 공격 준비와 예약을 맡고 Factory가 그 메서드를 전이 조건으로 연결한다. 공격 거리, 쿨타임, 예약 시간과 전이 등록 순서를 보존한다.
- [ ] 피해 색상 표현을 별도 객체로 옮긴다. `Recovery`에만 기존 `GetHitTransition`을 등록해 경직을 처리하고, 사망 전이를 먼저 평가한다. Controller는 Hit·Death 종료 이벤트를 현재 상태에 맞춰 전달하고, 공격 이벤트는 생존 조건을 확인한 뒤 활성 공격 State에 전달한다. 각 공격 전략이 자기 이벤트를 해석한다.

**검증** — `InGame`에서 동일한 입력과 거리로 구역 진입·이탈, 전 공격 쿨타임 대기, Cleave 추적·타격, JumpAttack 착지·경계를 비교한다. 비치명 피격 시 색상 변화와 복원, 회복 중에만 경직, 사망 시 공격 중단·종료를 확인한다. Prefab·Scene 직렬화 값, 공격 거리 Gizmo와 장착 SO 조회도 확인한다.

## 2단계 — 지상·비행 몬스터 Player 연결 공통화

- [ ] 두 Controller가 소유하는 공용 Player 연결 객체를 추가한다. `ScenePlayerManager`에 Player가 있으면 즉시 전달하고, 그 외에는 `Managers.Instance.Player`의 변경 이벤트에 구독한 뒤 현재 Player를 전달한다. 비활성화 때 구독을 해제하고 재활성화 때 현재 Player를 다시 연결한다.
- [ ] Controller의 기존 바인딩 콜백에서 각 TargetHandler에 필요한 Health·Collider를 전달하고 Player 해제 시 대상을 지운다. 지상의 높이 조건, 비행의 거리·시야 조건과 대상 갱신 후 FSM을 실행하는 순서를 보존한다. 비행은 전이와 이동 정리 다음에 대기 중인 넉백을 적용한다.

**검증** — 직접 배치된 Player가 있는 `InGame`과 등록 이벤트를 사용하는 `InGameChunk`에서 지상·비행 몬스터가 Player를 연결하는지 확인한다. 등록·해제·교체와 몬스터 비활성화·재활성화 시 대상과 구독이 정상 정리되는지 확인한다. 두 몬스터의 대상 상실·복귀, 비행의 공격·후퇴와 피격 넉백을 회귀 검증한다.

## 완료 처리

- 두 단계의 Unity 컴파일·Play 결과를 [FSM 리팩토링 로그](Refactoring_Log/FSM_Refactoring_Source_Log.md)에 기록하고, 확인하지 못한 항목은 별도로 남긴다. Git 커밋은 명시적인 요청을 받았을 때 진행한다.
- 두 단계의 검증이 끝나면 [데몬 슬라임 보스전 확장 계획](Demon_Slime_Combat_Expansion_Plan.md)의 일시정지 표시를 해제하고 이 리팩토링 계획 문서를 삭제한다.
