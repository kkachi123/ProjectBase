# 2차 완성본 제작 마일스톤

[1차 완성본](First_Build_Milestones.md) 뒤 [기획서 다듬기 항목](Game_Design_Document.md#다듬기-기간으로-넘기는-항목) 중 일부를 가져와, 지역 3개(숲·사제들의 마을·성)로 이어진 레벨 디자인과 그에 필요한 기능을 만든다. 지역·능력·보스·맵 설계는 [월드 설계서](World_Design.md)를 따른다. 기능별 세부 진행과 검증 기록은 분야별 진행 현황 문서에 적고, 이 문서에는 단계 목표 달성 여부만 남긴다.

상태는 **미시작·진행 중·완료·보류·이월·제외**를 사용한다. 이월은 2차 완성본 뒤로 넘긴 작업이고, 제외는 하지 않기로 한 작업이다. 단계 제목의 날짜는 실제 작업 날짜로 채운다.

1단계부터 번호 순서대로 진행하고, 단계 안에서는 표의 위에서 아래로 진행한다. **코드 정리** 행은 [코드 규칙 남은 정리 계획](../QA/Work/Code_Rule_Followup_Plan.md)의 묶음이며, 앞 행이 끝나면 다음 행을 시작하기 전에 먼저 한다. 차례가 되면 묶음의 세부 계획을 설명하고 승인받아 시작한다.

## 목표

- **기간:** 2026-12-16 ~ 2027-01-09
- **완성 기준:** 숲·마을·성 3개 지역(맵 19개)이 가장자리 이동·루프·지름길·숨은 길로 이어지고, 보스 3체를 거쳐 성 꼭대기 엔딩까지 처음 하는 플레이어가 막힘 없이 통과하는 PC 빌드와 플레이 영상이 있다. 총 플레이 시간은 목표로 두지 않는다.
- **방향:** 할로우 나이트·다크 소울의 레벨 디자인을 참고한다. 맵을 먼저 게임 흐름에 연결하고 기능을 만들 때마다 실제 맵에 배치해, 시험용 배치를 따로 만들지 않는다.
- **보스:** 숲 보스를 [잿불 악마로 교체](../Character/Work/Result/Cinder_Unity_Connection_Result.md)했다. F6은 기존 보스방과 같은 크기의 전투 구역으로 만들었다. 마을의 대사제와 성의 왕(2페이즈 거인)은 4단계에서 만들었다.

## 1단계 — 레벨 디자인 기획 (12-16 ~ 12-17)

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 할로우 나이트·다크 소울 레벨 디자인 조사(지역 구성, 필수·선택 경로, 능력 게이트, 루프·지름길, 숨은 길, 체크포인트 간격) | 완료 | [레벨 디자인 조사](Research/Level_Design_Research.md) |
| 지역 콘셉트, 능력·진행 그래프, 월드 연결도·맵 목록, 페이싱, 기능·보스·에셋 종류 목록 | 완료 | [월드 설계서](World_Design.md) |
| 기획서 반영(2차 완성본 범위) | 완료 | [기획서](Game_Design_Document.md#2차-완성본) |

## 2단계 — 게임 맵 전환·레벨 기믹

디자인 확인용 Scene을 먼저 게임 맵으로 바꾸고 이어서, 새 기능을 만들 때마다 실제로 쓸 맵에 배치하고 확인한다. 기믹은 기존 확장 지점(`MapExit`·`AdventureRunManager.TravelTo`, `OneTimePickup`, `AbilityDefinition`·`AbilityGatedTransition`, `WorldState` 기록)에 구현 클래스를 추가하는 방식으로 만든다. 목록과 클래스 역할은 [월드 설계서 기능 목록](World_Design.md#기능-목록)을 따른다.

끝난 작업:

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 맵 그림 결정·제작: 맵 19개의 배치·디자인을 정하고 원경·지형·소품·기믹 오브젝트 그림과 디자인 확인용 Scene을 만들었다. 지형·충돌·입장 위치·카메라 범위·배경이 들어 있다 | 완료 | [월드 설계서](World_Design.md#맵-디자인) · [결과](Work/Result/Map_Design_Result.md) |
| 맵 가장자리 이동(좌우·상하) | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 가시 피해를 복귀 방식으로 교체(닿으면 피해 1, 마지막 복귀 지점으로 이동) | 완료 | [결과](../Map/Fixed_Map/Work/Result/Hazard_Return_Result.md) |

남은 작업은 아래 순서로 한다.

| 순서 | 작업 | 상태 | 분야 문서 |
| --- | --- | --- | --- |
| 1 | 게임 맵 전환과 연결: 확인용 Scene 19개를 `Assets/Scenes/Build/Maps`로 옮겨 등록하고, 가장자리와 문을 [월드 연결도](World_Design.md#월드-연결도)대로 잇는다. 지름길은 5번에서 연결한다 | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| — | 조각 강화: 장비를 없애고 [무기·체력 조각](Game_Design_Document.md#강화-조각)으로 바꾼다. 옛 장비를 놓았다가 지우지 않도록 숲 배치보다 먼저 한다. 마을과 성의 조각은 그 지역을 배치할 때 놓는다 | 완료 | [진행 시스템](../Progression/Progression_Progress.md) |
| 2 | 숲 배치: 체크포인트, Dash, 안내 NPC, 무기·체력 조각, 기존 적·함정, 잿불 악마를 놓는다. 시작 맵을 F1로 바꾸고 기존 맵 6개를 지운다. F1에서 F6까지 직접 조작해 통과하는 확인이 남았다 | 구현 완료/검증 필요 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 3 | 보스 처치 뒤 진행 연결: 숲 보스를 이기면 엔딩 대신 마을로 이어진다. 성 꼭대기에는 잿불 악마를 임시 최종 보스로 두고 엔딩을 연결해, 새 게임부터 엔딩까지 통과한다. 성으로 가는 V2 뒷문은 6번까지 열어 둔다 | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 4 | 벽 점프(벽 붙기 포함) Player State와 해금. V5에 획득 지점을 놓고 맵의 임시 발판을 지운다. 실제 키로 통로를 오르는 확인이 남았다 | 구현 완료/검증 필요 | [벽 점프 결과](../FSM/Work/Result/Player_Wall_Jump_Result.md) · [FSM](../FSM/FSM_Progress.md) · [진행 시스템](../Progression/Progression_Progress.md) |
| — | **코드 정리:** 획득과 저장이 도중에 끊겨도 진행을 잃지 않게 한다. 레버가 새 기록을 더하기 전에 한다 | 완료 | [코드 규칙 점검](../QA/Code_Rule_Audit.md) |
| — | 점프 개선: 누르는 길이로 높이를 조절하고 빠르게 떨어지는 점프로 바꾼다. 맵의 틈과 발판을 확인하는 기준이 되므로 레버보다 먼저 한다. 점프를 바꾸고 전체 맵을 가상 키 입력으로 확인했다. 실제 키 확인이 남았다 | 구현 완료/검증 필요 | [점프·레버 결과](Work/Result/Jump_And_Lever_Result.md) · [FSM](../FSM/FSM_Progress.md) |
| 5 | 레버와 연동 오브젝트(F4 목책 문, C3 도개교, 한쪽만 열리는 지름길 F4 → F1·V1 → F1·C3 → C1). 모두 연결하고 가상 키 입력으로 확인했다. 실제 세이브 파일로 이어하기 확인이 남았다 | 구현 완료/검증 필요 | [점프·레버 결과](Work/Result/Jump_And_Lever_Result.md) · [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 6 | 부서지는 벽(숨은 길)과 진행 조건 장벽(성문, 검 제단). V2 뒷문에 벽 점프 조건을 걸고, 납골당 보스 조건은 4단계에서 더했다. 부서지는 벽은 F2와 V4에 넣었고, V2 뒷문은 벽 점프를 얻고 대사제를 처치하면 열린다. 제단은 7번에서 콤보 획득물과 함께 연결했다. 실제 세이브 파일로 이어하기 확인이 남았다 | 구현 완료/검증 필요 | [부서지는 벽·진행 조건 결과](Work/Result/Breakable_Wall_And_Condition_Result.md) · [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) · [진행 시스템](../Progression/Progression_Progress.md) |
| 7 | 콤보 단계 해금(2타에서 3타). V2 제단의 금빛 검을 얻으면 3타가 열린다. 검은 벽 점프를 얻고 대사제를 처치하면 나타난다. 실제 세이브 파일로 이어하기 확인이 남았다 | 구현 완료/검증 필요 | [FSM](../FSM/FSM_Progress.md) · [진행 시스템](../Progression/Progression_Progress.md) |
| — | **코드 정리:** 함정의 시작 위치 계산을 줄인다. 8번에서 `FallingPlatform`을 고치기 직전에 한다 | 완료 | [코드 규칙 점검](../QA/Code_Rule_Audit.md) |
| 8 | 체크포인트 룬석과 떨어지는 통나무·널빤지의 움직임. 룬석은 현재 체크포인트일 때만 켜지고, 발판은 세 번 떨린 뒤 떨어진다 | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| — | **코드 정리:** `Managers`가 없을 때를 위한 검사를 지운다. 5~8번이 같은 파일을 고치므로 모두 끝난 뒤에 한다 | 완료 | [코드 규칙 점검](../QA/Code_Rule_Audit.md) |
| — | 나머지 에셋 결정: [에셋 목록](World_Design.md#에셋-목록)의 일반 적, NPC, 음악, 효과음을 골랐다 | 완료 | [적·NPC 결과](../Character/Work/Result/Enemy_And_NPC_Asset_Result.md) · [전체 사운드 재선정 결과](../Sound/Work/Result/Sound_Reselection_Result.md) |

## 캐릭터 외형 교체 (12-22 ~ 12-23)

1차 완성본의 Player와 보스를 Pixelcore로 직접 만든 캐릭터로 바꿨다. 숲 맵 그림과 어울리게 하고, 공격이 보이는 궤적에서만 맞도록 판정을 다시 맞췄다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 숲 보스: 데몬 슬라임 → 잿불 악마. 동작 14개와 근거리 3콤보, 불덩이 두 개 던지기, 도약, 포효 | 완료 | [동작 제작](../Character/Work/Result/Cinder_Animation_Result.md) · [연결 결과](../Character/Work/Result/Cinder_Unity_Connection_Result.md) |
| Player: Pixelcore 기사로 교체. 이동·대시·지상 3타·공중 공격·피격·사망 | 완료 | [교체 결과](../Character/Work/Result/Knight_Player_Replacement_Result.md) |
| Title: 모닥불 옆에 앉아 쉬는 Pixelcore 기사로 교체 | 완료 | [캐릭터 진행 현황](../Character/Character_Progress.md) |
| 기존 몬스터(Goblin·Skeleton) 외형 교체와 변종 | 보류 | [캐릭터 진행 현황](../Character/Character_Progress.md) |
| 장비 외형, 무기 종류별 공격 | 제외 | [캐릭터 진행 현황](../Character/Character_Progress.md) |

새 캐릭터는 동작마다 몸 전체를 한 장으로 그린 시트라 부위만 바꿀 수 없으므로 장비 외형과 무기 종류별 공격은 지원하지 않는다.

## 3단계 — 레벨 제작 마무리

맵 전환과 기믹 배치는 2단계에서 끝낸다. 이 단계에서는 남은 콘텐츠를 채운다. 배치는 [월드 설계서 맵 목록](World_Design.md#맵-목록)을 따른다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| **코드 정리:** 순찰·복귀 State와 다음 State 규칙을 합친다. 낭떠러지 회피, 흑기사, Mushroom이 이 State를 쓰므로 가장 먼저 한다 | 완료 | [코드 규칙 점검](../QA/Code_Rule_Audit.md) |
| 지상 몬스터의 낭떠러지 회피: 순찰·추격·복귀 중 발 앞에 바닥이 없으면 끝에서 멈춘다. 흑기사의 돌진도 같은 바닥 확인을 쓰므로 흑기사보다 먼저 한다 | 완료. V7에서 순찰하는 Skeleton이 바닥 끝에서 멈추는 것도 확인했다 | [FSM](../FSM/FSM_Progress.md) |
| 지역별 신규 일반 적(Mushroom, 유령, 흑기사, 파란 마법사) 제작과 배치 | 구현 완료/검증 필요. Mushroom은 F2·F3, 유령은 V5·V6, 흑기사는 C2·C3, 파란 마법사는 C2·C3·C4에 놓았다. 직접 조작한 난이도 확인이 남았다 | [FSM](../FSM/FSM_Progress.md), [캐릭터](../Character/Character_Progress.md) |
| 마을·성의 기존 적·함정(화살·톱날·화염·스파이크 헤드), 체크포인트 배치. 체크포인트는 [지름길 체감 기준과 성 배치안](World_Design.md#페이싱)에 맞춰 두고 직접 해 보며 정한다 | 구현 완료/검증 필요. 직접 조작한 난이도 확인이 남았다 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| V1 주민 2명(좌판 상인, 묘지기)의 외형과 대기 동작 제작 | 완료 | [캐릭터](../Character/Character_Progress.md) |
| 마을 NPC 배치와 대사: V1의 사제와 주민 2명, 두 갈래를 마친 뒤 검을 맡기는 V2의 사제. F1의 사제는 잿불 악마를 쓰러뜨리면 사라진다. V2의 사제는 뒷문·제단과 같은 조건(벽 점프와 대사제 처치)으로 나타난다 | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md), [이야기 순서 규칙](Game_Design_Document.md#이야기-순서-규칙) |
| 무기 조각 그림 제작과 적용, 마을·성의 무기·체력 조각 배치. 무기 조각은 지키는 적을 모두 쓰러뜨려야 얻고, 카메라가 비추며 빛이 돌아온다. 무기 조각 3개와 체력 조각 8개를 모두 놓았다. 직접 조작한 확인이 남았다 | 구현 완료/검증 필요 | [그림](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#40-무기-조각-그림-적용) · [배치](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#41-지키는-적과-조각-배치) |
| 맵별 배치 점검(체크포인트 8곳, 탐험 보상 8곳, 맵 목록과 비교). 맵 19개를 비교해 빠져 있던 C3의 무너지는 바닥을 넣었다. 걸어서 건널 수 있던 F2와 FT의 통나무도 뛰어야 건너게 옮겼다. 직접 조작한 확인이 남았다 | 구현 완료/검증 필요 | [점검 기록](../Map/Fixed_Map/Refactoring_Log/Fixed_Map_Refactoring_Log.md#42-맵별-배치-점검과-c3-무너지는-바닥) |

## 4단계 — 신규 보스

패턴과 전투 구역은 [월드 설계서 보스](World_Design.md#보스)를 따른다. 6단계의 보스 연출·사운드를 앞당겨 함께 마쳤다. 공용 구조, 연출, 검증은 [보스 전투와 연출 결과](../FSM/Work/Result/Boss_Combat_And_Presentation_Result.md)에 있다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| **코드 정리:** 후속 공격 복제, 보스 처치 기록, Animator 이름 관리를 정리한다. 새 보스 두 체가 이 구조를 쓴다 | 완료 | [코드 규칙 점검](../QA/Code_Rule_Audit.md) |
| 보스 외형·동작·이펙트 그림(직접 제작) | 완료 | [신규 보스 디자인 결과](../Character/Work/Result/New_Boss_Design_Result.md) |
| 공용 전이·그로기·페이즈별 패턴 선택 정리 | 완료 | [보스 전투와 연출 결과](../FSM/Work/Result/Boss_Combat_And_Presentation_Result.md#작업-전후) |
| 타락한 대사제(마을 납골당) 패턴 3개와 특수 패턴·2페이즈, 순차 장판·텔레포트·부채꼴 발사, 장벽·카메라 연결. V2 뒷문과 제단에 처치 조건을 더한다 | 완료 | [대사제 연결 결과](../FSM/Work/Result/High_Priest_Connection_Result.md) |
| 타락한 왕(성 꼭대기, 임시로 둔 잿불 악마를 교체) 패턴 4개·2페이즈 거인 패턴 4개, 패턴 사이 접근·돌진·충격파, 장벽·카메라·페이즈 전환·엔딩 연결 | 완료 | [왕 연결 결과](../FSM/Work/Result/Fallen_King_Connection_Result.md) · [거인 연결 결과](../FSM/Work/Result/Fallen_Giant_Connection_Result.md) |
| 잿불 악마에 왕의 이동 상태를 적용하고 패턴 종료 후 접근과 회복을 확인한다 | 완료 | [구조](../FSM/Architecture/Agent_FSM_Architecture.md#지상-보스-행동) |
| 처음부터 엔딩까지 통과 확인(마을 두 갈래를 양쪽 순서로) | 완료. 진행 조건·저장·이어하기·재도전은 자동으로 확인했고 끝까지 직접 통과했다 | [검증 기록](../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#4124-보스-통합-검증) |
| **코드 정리:** 동작을 바꾸지 않고 코드 표기만 맞춘다 | 완료 | [코드 규칙 점검](../QA/Code_Rule_Audit.md) |

## 5단계 — 플레이 피드백 수정

4단계 뒤 처음부터 엔딩까지 직접 플레이하며 찾은 불편을 먼저 고친다. 소리와 UI에 속하는 항목은 6·7단계에서 만든다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 벽 타기 조작 개선과 투명 벽 정리 | 완료 | [수정 계획](Work/Playthrough_Feedback_Plan.md) |
| 대사제 내리꽂기에 번지는 불길 추가 | 완료 | [수정 계획](Work/Playthrough_Feedback_Plan.md) |
| V6 입구, 대사제 처치 뒤 길 안내, 잠긴 무기 조각 표시 | 완료 | [수정 계획](Work/Playthrough_Feedback_Plan.md) |

## 6단계 — 이펙트·사운드

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 지역별 지형·배경·소품·기믹 오브젝트 그림, 숲 실내 입구·랜드마크 교체 | 완료 | [맵 디자인 결과](Work/Result/Map_Design_Result.md) |
| Title 배경 교체: 외부 에셋 배경과 모닥불을 F1 야영지의 밤 그림으로 바꾼다. UI는 그대로 둔다 | 완료 | [교체 계획](Work/Title_Background_Plan.md) |
| 신규 기믹·보스 이펙트 | 완료 | [월드 설계서](World_Design.md#에셋-목록) · [연결 결과](../Sound/Work/Result/Sound_Effect_Result.md#이펙트-그림) |
| 잿불 악마 기본 연출과 신규 보스별 연출·배경음·효과음 연결(4단계에서 먼저 진행) | 완료 | [보스 전투와 연출 결과](../FSM/Work/Result/Boss_Combat_And_Presentation_Result.md) · [기본 연출 결과](../FSM/Work/Result/Boss_Battle_Presentation_Result.md) |
| 지역별 배경음·나머지 효과음 연결, 바닥별 발걸음, 플레이 피드백에서 찾은 소리 | 완료 | [이펙트·사운드 연결 결과](../Sound/Work/Result/Sound_Effect_Result.md) |

## 7단계 — UI

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| HUD 정리: 스태미나 제거, 최대 체력만큼 길어지는 체력바, 보스 등장 연출 | 완료 | [UI 구조](../UI/Architecture/UI_Architecture.md#hud-표시) |
| 강화 화면: 조각과 능력을 모을수록 강해지는 모습 | 완료 | [UI 구조](../UI/Architecture/UI_Architecture.md#강화-화면) |
| 강화를 `Tab` 화면으로 분리, 상호작용 키 표시, 조작 안내, 대화창 글자 연출과 가독성 | 미시작 | [UI 계획](../UI/Work/Second_Build_UI_Plan.md#3단계-조작-안내와-대화창) |
| 맵 연결 데이터(지역·맵·가장자리·문 연결)와 방문 기록 저장 | 미시작 | [UI 계획](../UI/Work/Second_Build_UI_Plan.md#4단계-지도) |
| 지도 화면(방문한 맵, 현재 위치, 체크포인트) | 미시작 | [UI 계획](../UI/Work/Second_Build_UI_Plan.md#4단계-지도) |

## 8단계 — 페이싱·밸런스

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 처음 하는 플레이어의 통과 시간·사망 위치·막힌 곳 기록, [페이싱 표](World_Design.md#페이싱)와 비교 | 미시작 | — |
| 데이터 에셋에서 세밀한 난이도 조정, 구간별 페이싱 조정 | 미시작 | — |

## 9단계 — 마감

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 옵션 창(음량·해상도 조절과 설정 저장, Alt+Enter 창 크기 문제) | 미시작 | [UI](../UI/UI_Progress.md) |
| 빌드 크기 줄이기(`@tempAssets` 안 `Resources` 폴더의 미사용 에셋), 제품·회사 이름 결정 | 미시작 | — |
| **코드 정리:** 버전이 다른 세이브의 처리 방식을 정한다 | 미시작 | [남은 정리 계획](../QA/Work/Code_Rule_Followup_Plan.md#묶음-9-세이브-버전) |
| PC 빌드, 플레이 영상 | 미시작 | — |

## 10단계 — 데이터 테이블

완성을 먼저 하기 위해 마지막에 한다. 플레이는 바꾸지 않고 8단계에서 맞춘 수치를 표로 옮긴다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| **코드 정리:** 데이터 SO의 필드를 실행 중에 바꿀 수 없게 한다 | 미시작 | [남은 정리 계획](../QA/Work/Code_Rule_Followup_Plan.md#묶음-4-데이터-필드-보호) |
| 밸런스 수치(체력·피해량·쿨타임·사거리·강화 조각·보상)를 표(CSV)에서 편집해 Editor에서 SO로 가져오는 구조. 실행 중에는 SO를 그대로 쓰고, 타격 범위처럼 Scene에서 맞추는 값은 SO에 남긴다 | 미시작 | 신규 |
| 기존 몬스터·공격·강화 조각 수치를 표로 옮기고 가져오기 결과가 기존 값과 같은지 확인 | 미시작 | 신규 |

## 일정 위험과 대응

- 가장 큰 작업인 신규 보스와 신규 일반 적 제작은 마쳤다. 남은 일정이 늦어지면 **데이터 테이블 → 지도 UI → 선택 경로(나무 위 길 등)** 순서로 다음으로 넘긴다.
- 지역 3개, 레벨 기믹, 보스 3체의 기본 패턴, 처음부터 엔딩까지 통과, 빌드는 줄이지 않는다.
- 맵 그림과 적·NPC·보스 그림, 음악·효과음 선택은 마쳤다. 적은 3단계, 보스와 보스전 사운드는 4단계에서 연결했고, 나머지 음악·효과음은 6단계에서 연결한다.

## 2차에 포함하지 않는 항목

[기획서 다듬기 항목](Game_Design_Document.md#다듬기-기간으로-넘기는-항목) 중 다음은 2차 완성본 뒤로 둔다.

- 2단 점프, 내려찍기 능력
- 기존 몬스터(Goblin·Skeleton)의 외형 교체와 변종, FlyingEye 처리(보류). 새 NPC·적은 [캐릭터 에셋 기준](World_Design.md#캐릭터-에셋-기준)을 따른다
- Addressables(맵 Scene은 이미 Additive로 나눠 불러오고, 빌드 크기 원인은 미사용 `Resources` 에셋이다)
- [스토리 컷신](Game_Design_Document.md#컷신) 4개(과거, 봉인 해제, 왕의 거인화, 엔딩)와 컷신 재생 기능
- 스토리·퀘스트 아이템, 게임패드·[모바일 입력](../UI/Work/Second_Build_UI_Plan.md#모바일-조작)과 모바일 빌드
- 보스 처치 후 지역 변화, 픽셀 적 외곽선
- 보스 첫 점프 공격의 프레임 드랍, 최종 소개 영상

## 관련 문서

- [월드 설계서](World_Design.md) · [레벨 디자인 조사](Research/Level_Design_Research.md)
- [1차 완성본 제작 마일스톤](First_Build_Milestones.md) · [게임 기획서](Game_Design_Document.md) · [교체와 마감 4주 차 결과](Work/Result/Replacement_Polish_Week4_Result.md)
- [고정 맵 진행 현황](../Map/Fixed_Map/Fixed_Map_Progress.md) · [진행 시스템 진행 현황](../Progression/Progression_Progress.md) · [UI 진행 현황](../UI/UI_Progress.md) · [FSM 진행 현황](../FSM/FSM_Progress.md)
