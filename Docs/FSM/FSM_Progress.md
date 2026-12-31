# FSM 개발 진행 현황

Player, 지상 Monster, Flying Monster와 Boss 1종의 동작(FSM) 상태와 남은 검증을 정리한다. 외형·애니메이션 교체는 [캐릭터 진행 현황](../Character/Character_Progress.md)에서, 상세 변경·검증 이력은 [리팩토링 로그](Refactoring_Log/FSM_Refactoring_Source_Log.md)에서 관리한다. 단계 일정은 [2차 완성본 제작 마일스톤](../GameDesign/Second_Build_Milestones.md)을 따른다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Player | 구현 완료/검증 필요 | Pixelcore 기사 외형으로 이동·Dash·콤보·공중 공격·피격·사망과 공격 범위를 확인했다. 지상 콤보는 공격이 끝난 뒤 0.35초 안에 눌러도 이어진다. 1타·2타가 끝나는 순간의 입력이 버려지는 구간(약 0.04초)이 있고, 세부 입력 경계 확인이 남았다. |
| 지상 Monster | 구현 완료/검증 필요 | Goblin·Skeleton의 순찰·추적·일반/배후 공격·상실 대기·복귀·피격·사망을 확인했다. 공격 범위와 밸런스 확인이 남았다. |
| Flying Monster | 구현 완료/검증 필요 | Flying Eye의 세 공격·후퇴 간격·넉백·투사체 수명을 확인했다. 중단 시점과 판정 경계 확인이 남았다. |
| Boss 1종 | 완료 | 잿불 악마의 거리별 A~D 선택, 1회 그로기와 일어남, Player 사망 후 재도전, 처치 후 진행(F6은 마을로, C5는 임시 엔딩으로)을 확인했다. [연결 결과](../Character/Work/Result/Cinder_Unity_Connection_Result.md) |
| 보스 공용 구조 | 완료 | Setup이 공격·그로기 조건을 전달하고 새 패턴을 페이즈와 거리로 선택한다. [검증 기록](Refactoring_Log/FSM_Refactoring_Source_Log.md#486-보스-공용-구조-정리) |
| 잿불 악마 이동 | 구현 완료/검증 필요 | 패턴 사이에 Player 쪽으로 걷는다. 직접 플레이로 난이도를 확인해야 한다. [구조](Architecture/Agent_FSM_Architecture.md#지상-보스-행동) |
| 잿불 악마 연출 | 완료 | F6에 등장·타격·그로기·처치 연출을 연결하고 임시 저장 파일로 이어하기와 직접 플레이를 확인했다. [결과](Work/Result/Boss_Battle_Presentation_Result.md) |
| Player 벽 점프 | 구현 완료/검증 필요 | 벽 붙기·벽 점프 State와 해금 조건을 구현하고 V5 획득 지점과 벽 점프 통로에 적용했다. 실제 키로 오르는 난이도 확인이 남았다. [결과](Work/Result/Player_Wall_Jump_Result.md) |
| Player 점프 개선 | 구현 완료/검증 필요 | 누르는 길이로 높이를 조절하고 빠르게 떨어지는 점프로 바꿨다. 맵의 틈·턱·벽 점프 통로와 잿불 악마 공격 회피를 가상 키 입력으로 확인했다. 실제 키 확인이 남았다. [결과](../GameDesign/Work/Result/Jump_And_Lever_Result.md) |
| 콤보 단계 해금 | 구현 완료/검증 필요 | 해금 전에는 2타까지, 해금 뒤에는 3타까지 나간다. 3타 피해는 6이다. V2 제단의 금빛 검으로 해금한다. 실제 키로 3타의 느낌 확인이 남았다. |
| 신규 일반 적 | 구현 완료/검증 필요 | Mushroom, 유령, 흑기사, 파란 마법사. 2차 3단계에서 만든다. 유령의 관통 돌진과 에너지 볼, 파란 마법사의 마법 구슬, 흑기사의 2연타와 돌진 베기, Mushroom의 들이받기와 포자를 구현하고 F1에서 확인했다. Mushroom은 F2와 F3, 유령은 V5와 V6, 흑기사는 C2와 C3, 파란 마법사는 C2, C3, C4에 놓았다. 직접 조작한 난이도 확인이 남았다. 공격 수치와 배치할 때 주의할 점은 [제작 결과](../Character/Work/Result/Enemy_And_NPC_Asset_Result.md)에 있다. |
| 지상 몬스터 낭떠러지 회피 | 구현 완료/검증 필요 | 순찰·추적·복귀·배후 접근 중 앞에 바닥이 없거나 0.5유닛 넘게 낮으면 멈춘다. F2의 구덩이와 턱, F4의 높은 발판에서 확인했다. 순찰하는 Skeleton이 바닥 끝에서 멈추는 것은 [마을 배치](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#34-마을성-기존-적-배치)에서 확인했다. 파란 마법사는 아직 확인하지 않았다. |
| 신규 보스 2체 | 진행 중 | 대사제의 등장·대기·성화 탄환·텔레포트와 특수 패턴·바닥 성화·순간이동 내리꽂기·그로기·2페이즈·사망을 V7에 연결했다. 처치 뒤 V7·V2·V1의 변화도 연결했다. 직접 플레이로 난이도와 소리를 확인해야 한다. 왕은 C5에 등장, 걷기, 횡베기와 내려찍기, 돌진 찌르기, 도약 내려찍기와 충격파, 검기, 그로기, 쓰러짐과 소리를 연결했고, 직접 플레이로 난이도와 소리를 확인해야 한다. 거인은 왕이 쓰러진 뒤의 홀 붕괴, 등장, 손의 피격, 주먹과 바닥 쓸기, 번개 내려찍기, 심장 방전, 그로기, 쓰러짐과 소리, 엔딩을 연결했고, 직접 플레이로 난이도와 소리를 확인해야 한다. 2차 4단계에서 [대사제](Work/High_Priest_Connection_Plan.md)와 [왕](Work/Fallen_King_Connection_Plan.md)·[거인](Work/Fallen_Giant_Connection_Plan.md)을 차례로 연결했고, 통합 검증이 남았다. [통합 계획](Work/Boss_Combat_And_Presentation_Plan.md) · [패턴](../GameDesign/World_Design.md#보스) |
| 구조 리팩토링 | 완료 | 공용 Controller와 Setup 조립, 공격 SO 수명·선택 공용화, 입력 요청 전이·Player 연결 공용화를 마쳤다. [Agent FSM 결과](Work/Result/Agent_FSM_Refactoring_Result.md) · [Setup 통일 결과](Work/Result/Agent_Setup_Refactoring_Result.md) · [코드 규칙 정리 결과](Work/Result/FSM_Code_Rule_Cleanup_Result.md) |
| 게임 연동 | 완료 | Dash 전이는 `AbilityGatedTransition`으로 해금됐을 때만 성립한다. 숲 맵에 몬스터와 보스를 배치했고, 처치 기록·엔딩은 맵 쪽이 `Health.Died`를 구독한다. 타격감은 `AgentController.StateChanged`, `AgentMeleeHitHandler2D.Performed`·`HitLanded`·`TargetHit` 이벤트로 연결한다. [진행 시스템 구조](../Progression/Architecture/Progression_Architecture.md) · [2주 차 결과](../Map/Fixed_Map/Work/Result/Greybox_Region_Week2_Result.md) · [3주 차 결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분하며, 필요한 검증이 남아 있으면 완료로 표시하지 않는다.

## 남은 검증

### Player

현재 Player는 Pixelcore 기사(`Knight_Anim`)이고, 지상 1타·2타 뒤에는 복귀 동작이 있으며 공중 공격은 공중에서 한 번만 쓴다. 공격별 판정은 [Player 기사 교체 결과](../Character/Work/Result/Knight_Player_Replacement_Result.md#최종-공격)에 있다.

- [ ] 지상 콤보 1→2→3에서 빠른 연타와 다음 타 분기 직전·직후 입력이 다음 타를 한 번만 잇고, 최종타 뒤 입력이 새 공격으로 새지 않는다.
- [ ] 공격·Dash 중 피격과 사망, Hit 종료 후 복귀에서 스태미나·속도·Trigger가 정리된다.
- [ ] 실제 키로 숲(F1~F6)을 지나고 벽 점프 통로를 오르는 난이도가 맞다. C4 위쪽 두 틈은 점프 정점을 지나 Dash해야 건넌다.
- [ ] Jump·Fall·착지, Dash 반복·벽 접촉·공중 Dash 뒤 착지 초기화가 맞다.

### 지상 Monster

Goblin·Skeleton의 외형 교체는 보류했다. 현재 그림을 기준으로 범위와 밸런스를 확인한다.

- [ ] Goblin의 공격 범위와 두 종의 Collider·모션 속도·공격 간격을 확인한다.
- [ ] 배후 준비 중 대상 상실·재인식과 비활성화·재활성화 뒤 정상 종료 간격을 확인한다.

### Flying Monster

- [ ] 공격별 여러 중단 시점과 대각선 돌진·투사체의 표시와 판정 경계를 확인한다.

## 보류

- **스트레이트 종료 후 조건 분기:** 스트레이트 정상 종료 시 Player와의 수평 거리를 한 번 평가해 가까우면 포효, 그 외에는 불덩이 던지기를 잇는 구성을 검토한다.
- **Agent 간 물리 실행 계약:** Player 접지 갱신, 비행 몬스터 공격·후퇴, 보스 센서·공격 갱신은 실행 조건이 달라 공통 계약을 두지 않았다. 같은 호출과 상태가 더 반복되면 고정 주기 갱신 순서와 피격·사망 중단 조건을 대조해 검토한다.
- **Flying Eye 역할:** 기존 Sprite로 둔다. 역할 교체·삭제는 [캐릭터 진행 현황](../Character/Character_Progress.md)에서 정한다.

## 관련 문서

- **기술 구조:** [Agent FSM 실행과 행동](Architecture/Agent_FSM_Architecture.md) · [공격 전략과 SO](Architecture/Attack_Strategy_Architecture.md) · [Combat Editor](Architecture/Combat_Editor_Architecture.md) · [투사체 ObjectPool](Architecture/Projectile_Pooling_Architecture.md)
- **작업 가이드:** [FSM Agent 제작](ProjectSkill/FSM_Agent_Creation_Guide.md) · [State 확장](ProjectSkill/FSM_State_Extension_Guide.md) · [지상 Monster 제작](ProjectSkill/FSM_Grounded_Monster_Creation_Guide.md) · [Player 공격 확장](ProjectSkill/Player_Attack_Extension_Guide.md)
- **이력과 자료:** [FSM 리팩토링 로그](Refactoring_Log/FSM_Refactoring_Source_Log.md) · [Project RE 포트폴리오 자료](../Portfolio/ProjectRE/README.md) · [Boss FSM 조사 기록](Research/Hollow_Knight_Boss_Research/Research_Notes.md)

작업을 마치면 이 문서의 상태와 남은 검증을 갱신하고, 상세 변경과 관찰 근거는 로그에 남긴다. 진행 중인 계획은 [Work](Work/)에 두고, 끝나면 [Result](Work/Result/)에 결과 문서를 쓰고 계획서를 지운다.
