# 보스 공격 패턴화 결과

데몬 슬라임의 공격을 Inspector에서 조합해 단독 공격과 연계를 구성하고, 조합마다 재사용 간격을 조정할 수 있게 했다. 데몬 슬라임에 장착된 네 공격을 재사용해 단독 패턴 네 개와 연계 두 개를 구성했다. [공격 전략 구조](../../Architecture/Attack_Strategy_Architecture.md#보스-공격) · [보스 FSM 구조](../../Architecture/Agent_FSM_Architecture.md)

## 변경 전후

| 항목 | 작업 전 | 작업 후 · 효과 |
| --- | --- | --- |
| 패턴 구성 | 개별 공격 SO마다 사거리와 쿨타임을 둬 한 번에 하나씩 선택했다. | Sequence SO에서 순서와 패턴 쿨타임을 편집한다. 같은 공격을 여러 단계에서 써도 개체에 장착한 실행 복제본 하나를 재사용한다. |
| 선택과 재진입 | 매 공격 시작 시 사거리와 쿨타임을 충족하는 개별 공격을 골랐다. | 첫 공격의 사거리로 패턴을 고르고, 이후에는 접지와 Animator의 공격 그룹 이탈을 기다려 지정한 순서대로 재진입한다. |
| 종료와 취소 | Attack State 종료에서 공격별 쿨타임을 적용했다. | Runner가 정상 완료·착지 시간 초과·구역 이탈에 따라 간격을 시작한다. Handler가 상태 전이 전에 취소를 확정한다. 실행 중 Player를 바꾸면 기존 단계에 물리 실행과 타격 이벤트가 전달되지 않는다. |
| 공통 슬롯과 설정 점검 | 보스와 일반 몬스터가 공격 후보 선택 API를 함께 사용했다. | 공통 Handler는 슬롯 수명을 맡고, 몬스터 Handler는 거리·쿨타임 후보 선택을 맡는다. 보스 Handler는 잘못된 패턴을 등록에서 제외하고 Editor Play에서 초기화당 한 번 이유를 출력한다. |

최종 에셋의 연계 A는 Cleave 3회, 연계 B는 BigAttack 3회로 구성했다. 장착된 공격으로 순서를 조정하는 방법은 구조 문서에, 전투 밸런스 후속 검토는 진행 현황에 있다. [패턴 설정](../../Architecture/Attack_Strategy_Architecture.md#확장) · [보류 항목](../../FSM_Progress.md#보류)

## 검증

- 첫 구현의 보스방 Play에서 단독 패턴 네 개와 당시 연계 두 개, 동일 공격 재진입, 독립 쿨타임, 착지 탄환·검기와 착지 시간 초과를 확인했다. 구역 이탈과 사망·비활성화 시 남은 단계가 정리됐다. [기능 검증](../../Refactoring_Log/FSM_Refactoring_Source_Log.md#460-보스-공격-패턴화)
- 구조 개선 뒤에는 실행 중 Player 교체로 이전 패턴이 취소되고 새 대상으로 첫 단계부터 시작하는 것을 확인했다. Goblin과 Flying Eye는 사거리 안에서 공격을 선택하고 재사용 시각 이후 다음 공격을 시작했다. [구조 개선 검증](../../Refactoring_Log/FSM_Refactoring_Source_Log.md#461-보스-취소-판단과-몬스터-공격-선택-분리)
- 마무리에서 Unity 컴파일이 통과했고 DemonSlime·Goblin·Flying Eye Prefab 모두 Missing Script가 0개였다. `MonsterAttackHandler`의 이동 전후 GUID는 같았다.
- 최종 보스방 Play에서 수정된 연계 B가 BigAttack 모션에 세 번 진입해 타격 판정을 한 번씩 실행했다. Play 중에만 JumpAttack을 중복 장착하자 해당 패턴이 후보에서 빠지고, 제외 경고에 `1단계 중복 장착된 SO 'DemonSlimeJumpAttack'`가 한 번 표시됐다.
