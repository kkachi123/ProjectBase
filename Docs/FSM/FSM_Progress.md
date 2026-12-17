# FSM 개발 진행 현황

Player, 지상 Monster, Flying Monster와 Boss 1종의 동작(FSM) 상태와 남은 검증을 정리한다. 외형·애니메이션 교체는 [캐릭터 진행 현황](../Character/Character_Progress.md)에서, 상세 변경·검증 이력은 [리팩토링 로그](Refactoring_Log/FSM_Refactoring_Source_Log.md)에서 관리한다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Player | 구현 완료/검증 필요 | SPUM 기사 외형으로 이동·Dash·콤보·공중 공격·피격·사망을 확인했다. 세부 입력 경계와 공격 범위 비교가 남았다. |
| 지상 Monster | 구현 완료/검증 필요 | Goblin·Skeleton의 순찰·추적·일반/배후 공격·상실 대기·복귀·피격·사망을 확인했다. 공격 범위와 밸런스 확인이 남았다. |
| Flying Monster | 구현 완료/검증 필요 | Flying Eye의 세 공격·후퇴 간격·넉백·투사체 수명을 확인했다. 중단 시점과 판정 경계 확인이 남았다. |
| Boss 1종 | 진행 중 | 데몬 슬라임은 Idle에서 거리 구간별 패턴을 예약한다. 모든 거리에서 횡단 도약 D를 선택할 수 있고 원거리에서는 검기 2연타 C와 교대한다. 체력 비율로 1회 발동하는 그로기를 연결했다. 통합 검증이 남았다. [전투 개선 계획](Work/Demon_Slime_Recovery_Stagger_Plan.md) |
| 구조 리팩토링 | 완료 | 공용 Controller와 Setup 조립, 공격 SO 수명·선택 공용화, 입력 요청 전이·Player 연결 공용화를 마쳤다. [Agent FSM 결과](Work/Result/Agent_FSM_Refactoring_Result.md) · [Setup 통일 결과](Work/Result/Agent_Setup_Refactoring_Result.md) · [코드 규칙 정리 결과](Work/Result/FSM_Code_Rule_Cleanup_Result.md) |
| 게임 연동 | 완료 | Dash 전이는 `AbilityGatedTransition`으로 해금됐을 때만 성립한다. 고정 맵에 몬스터 8마리와 보스를 배치했고, 처치 기록·엔딩은 맵 쪽이 `Health`를 구독한다. 타격감은 `AgentController.StateChanged`, `AgentMeleeHitHandler2D.Performed`·`HitLanded` 이벤트로 연결한다. [진행 시스템 구조](../Progression/Architecture/Progression_Architecture.md) · [2주 차 결과](../Map/Fixed_Map/Work/Result/Greybox_Region_Week2_Result.md) · [3주 차 결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분하며, 필요한 검증이 남아 있으면 완료로 표시하지 않는다.

## 남은 검증

### Player

현재 Player는 SPUM 기사(`Player_SPUM`)이고, 지상 콤보에는 끝 동작이 없으며 공중 공격은 공중에서 한 번만 쓴다.

- [ ] 지상 콤보 1→2→3에서 빠른 연타와 다음 타 분기 직전·직후 입력이 다음 타를 한 번만 잇고, 최종타 뒤 입력이 새 공격으로 새지 않는다.
- [ ] 공중 공격의 1회 제한, 공격 중 착지, 공격 후 이동·점프 재개 시점이 자연스럽다.
- [ ] 공격·Dash 중 피격과 사망, Hit 종료 후 복귀에서 스태미나·속도·Trigger가 정리된다.
- [ ] Jump·Fall·착지, Dash 반복·벽 접촉·공중 Dash 뒤 착지 초기화가 맞다.
- [ ] 바뀐 외형(배율 1.6)에 맞춰 단계별 타격 범위를 Combat Editor 표시와 실제 판정으로 비교하고 조정한다.

### 지상 Monster

Goblin·Skeleton은 SPUM 캐릭터로 교체할 예정이므로 범위·밸런스 조정은 교체 뒤에 한다.

- [ ] Goblin의 공격 범위와 두 종의 Collider·모션 속도·공격 간격을 확인한다.
- [ ] 배후 준비 중 대상 상실·재인식과 비활성화·재활성화 뒤 정상 종료 간격을 확인한다.

### Flying Monster

- [ ] 공격별 여러 중단 시점과 대각선 돌진·투사체의 표시와 판정 경계를 확인한다.

### Boss

- [ ] 그로기 도중 일시정지·교전 종료·비활성화와 재활성화 후 사용 이력 유지를 확인한다.

- [ ] 횡단 도약의 2회 설정, 시작 벽에서 준비 도약 생략, 착지 시간 초과와 사망·대상 교체 중단을 확인한다.

- [ ] 교전 중 Player 교체와 처치 기록이 있는 맵 복귀 시 장벽·카메라 상태를 확인한다.
- [ ] 검기와 어깨 탄환 발사음의 실제 음량과 겹침, 연속 BigAttack 사이의 반격 여유를 확인한다.

## 보류

- **보스 연속 BigAttack의 반격 여유:** 연계 안에서 반복하거나, 한 패턴의 마지막과 다음 패턴의 첫 공격이 모두 BigAttack이면 검기가 연속으로 나온다. 검기 사이에 Player가 실제로 반격할 여유를 확인한 뒤 조정 여부를 정한다.
- **Cleave 종료 후 조건 분기:** Cleave 정상 종료 시 Player와의 수평 거리를 한 번 평가해 가까우면 Howling, 그 외에는 BigAttack을 잇는 구성을 검토한다.
- **Agent 간 물리 실행 계약:** Player 접지 갱신, 비행 몬스터 공격·후퇴, 보스 센서·공격 갱신은 실행 조건이 달라 공통 계약을 두지 않았다. 같은 호출과 상태가 더 반복되면 고정 주기 갱신 순서와 피격·사망 중단 조건을 대조해 검토한다.
- **Flying Eye 역할:** SPUM에 대신할 캐릭터가 없어 기존 Sprite로 둔다. 역할 교체·삭제는 [캐릭터 진행 현황](../Character/Character_Progress.md)에서 정한다.

## 관련 문서

- **기술 구조:** [Agent FSM 실행과 행동](Architecture/Agent_FSM_Architecture.md) · [공격 전략과 SO](Architecture/Attack_Strategy_Architecture.md) · [Combat Editor](Architecture/Combat_Editor_Architecture.md) · [투사체 ObjectPool](Architecture/Projectile_Pooling_Architecture.md)
- **작업 가이드:** [FSM Agent 제작](ProjectSkill/FSM_Agent_Creation_Guide.md) · [State 확장](ProjectSkill/FSM_State_Extension_Guide.md) · [지상 Monster 제작](ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md) · [Player 공격 확장](ProjectSkill/Player_Attack_Extension_Guide.md)
- **이력과 자료:** [FSM 리팩토링 로그](Refactoring_Log/FSM_Refactoring_Source_Log.md) · [Project RE 포트폴리오 자료](../Portfolio/ProjectRE/README.md) · [Boss FSM 조사 기록](Research/Hollow_Knight_Boss_Research/Research_Notes.md)

작업을 마치면 이 문서의 상태와 남은 검증을 갱신하고, 상세 변경과 관찰 근거는 로그에 남긴다. 진행 중인 계획은 [Work](Work/)에 두고, 끝나면 [Result](Work/Result/)에 결과 문서를 쓰고 계획서를 지운다.
