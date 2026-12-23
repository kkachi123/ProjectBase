# 2차 완성본 제작 마일스톤

[1차 완성본](First_Build_Milestones.md) 뒤 [기획서 다듬기 항목](Game_Design_Document.md#다듬기-기간으로-넘기는-항목) 중 일부를 가져와, 지역 3개(숲·사제들의 마을·성)로 이어진 레벨 디자인과 그에 필요한 기능을 만든다. 지역·능력·보스·맵 설계는 [월드 설계서](World_Design.md)를 따른다. 기능별 세부 진행과 검증 기록은 분야별 진행 현황 문서에 적고, 이 문서에는 단계 목표 달성 여부만 남긴다.

상태는 **미시작·진행 중·완료·보류·이월·제외**를 사용한다. 이월은 2차 완성본 뒤로 넘긴 작업이고, 제외는 하지 않기로 한 작업이다. 단계 제목의 날짜는 실제 작업 날짜로 채운다.

## 목표

- **기간:** 2026-12-16 ~ 2027-01-09
- **완성 기준:** 숲·마을·성 3개 지역(맵 19개)이 가장자리 이동·루프·지름길·숨은 길로 이어지고, 보스 3체를 거쳐 성 꼭대기 엔딩까지 처음 하는 플레이어가 막힘 없이 통과하는 PC 빌드와 플레이 영상이 있다. 총 플레이 시간은 목표로 두지 않는다.
- **방향:** 할로우 나이트·다크 소울의 레벨 디자인을 참고한다. 기믹 기능을 먼저 완성한 뒤 맵에 배치해, 배치를 다시 하는 일을 줄인다.
- **보스:** 숲 보스를 [잿불 악마로 교체](../Character/Work/Result/Cinder_Unity_Connection_Result.md)했다. F6은 기존 보스방과 같은 크기의 전투 구역으로 만들었다. 마을·성의 신규 보스 두 체는 6단계에서 만든다.

## 1단계 — 레벨 디자인 기획 (12-16 ~ 12-17)

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 할로우 나이트·다크 소울 레벨 디자인 조사(지역 구성, 필수·선택 경로, 능력 게이트, 루프·지름길, 숨은 길, 체크포인트 간격) | 완료 | [레벨 디자인 조사](Research/Level_Design_Research.md) |
| 지역 콘셉트, 능력·진행 그래프, 월드 연결도·맵 목록, 페이싱, 기능·보스·에셋 종류 목록 | 완료 | [월드 설계서](World_Design.md) |
| 기획서 반영(2차 완성본 범위) | 완료 | [기획서](Game_Design_Document.md#2차-완성본) |

## 2단계 — 에셋 결정·레벨 기믹

기믹은 기존 확장 지점(`MapExit`·`AdventureRunManager.TravelTo`, `OneTimePickup`, `AbilityDefinition`·`AbilityGatedTransition`, `WorldState` 기록)에 구현 클래스를 추가하는 방식으로 만든다. 목록과 클래스 역할은 [월드 설계서 기능 목록](World_Design.md#기능-목록)을 따른다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 맵 그림 결정·제작: 맵 19개의 배치·디자인을 정하고 원경·지형·소품·기믹 오브젝트 그림과 디자인 확인용 Scene을 만들었다 | 완료 | [월드 설계서](World_Design.md#맵-디자인) · [결과](Work/Result/Map_Design_Result.md) |
| 나머지 에셋 결정: [에셋 목록](World_Design.md#에셋-목록)에서 일반 적, NPC, 음악, 효과음을 고르고 사용자 준비 범위를 정한다. 신규 보스 외형은 6단계에서 정한다 | 미시작 | [월드 설계서](World_Design.md#캐릭터-에셋-기준) |
| 맵 가장자리 이동(좌우·상하) | 완료 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 가시 피해를 복귀 방식으로 교체(닿으면 피해 1, 마지막 복귀 지점으로 이동) | 완료 | [결과](../Map/Fixed_Map/Work/Result/Hazard_Return_Result.md) |
| 보스 처치 뒤 진행 연결(숲·마을 보스는 처치 기록으로 다음 길을 열고, 엔딩은 최종 보스에만 둔다) | 미시작 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 레버와 연동 오브젝트(목책 문·지름길 문·도개교, 한쪽만 열리는 지름길) | 미시작 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 부서지는 벽(숨은 길), 진행 조건 장벽(숲 → 마을 길, 성문, 콤보 전수 제단) | 미시작 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) · [진행 시스템](../Progression/Progression_Progress.md) |
| 체력 강화 조각(2개마다 최대 체력 +1) | 미시작 | [진행 시스템](../Progression/Progression_Progress.md) |
| 벽 점프(벽 붙기 포함) Player State와 해금 | 미시작 | [FSM](../FSM/FSM_Progress.md) · [진행 시스템](../Progression/Progression_Progress.md) |
| 체크포인트 룬석과 떨어지는 통나무·널빤지의 움직임(룬석은 체크포인트 표시와 연결하고, 발판은 `FallingPlatform`을 고친다) | 미시작 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 콤보 단계 해금(전수 전후 콤보 단계 수는 구현할 때 정한다) | 미시작 | [FSM](../FSM/FSM_Progress.md) · [진행 시스템](../Progression/Progression_Progress.md) |

## 캐릭터 외형 교체 (12-22 ~ 12-23)

1차 완성본에서 SPUM 기사였던 Player와 기존 보스를 Pixelcore로 직접 만든 캐릭터로 바꿨다. 숲 맵 그림과 어울리게 하고, 공격이 보이는 궤적에서만 맞도록 판정을 다시 맞췄다. SPUM으로 몬스터·보스·NPC를 바꾸려던 계획은 취소했다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 숲 보스: 데몬 슬라임 → 잿불 악마. 동작 14개와 근거리 3콤보, 갈라지는 불덩이, 도약, 포효 | 완료 | [동작 제작](../Character/Work/Result/Cinder_Animation_Result.md) · [연결 결과](../Character/Work/Result/Cinder_Unity_Connection_Result.md) |
| Player: SPUM 기사 → Pixelcore 기사. 이동·대시·지상 3타·공중 공격·피격·사망 | 완료 | [교체 결과](../Character/Work/Result/Knight_Player_Replacement_Result.md) |
| Title: SPUM 기사 → 모닥불 옆에 앉아 쉬는 Pixelcore 기사 | 완료 | [캐릭터 진행 현황](../Character/Character_Progress.md) |
| 기존 몬스터(Goblin·Skeleton) 외형 교체와 변종 | 보류 | [캐릭터 진행 현황](../Character/Character_Progress.md) |
| 장비 외형, 무기 종류별 공격 | 제외 | [캐릭터 진행 현황](../Character/Character_Progress.md) |

SPUM은 부위별 그림을 조합해 무기와 방어구만 바꿔 끼울 수 있었다. 새 캐릭터는 동작마다 몸 전체를 한 장으로 그린 시트라 부위만 바꿀 수 없으므로, 교체한 시점부터 장비 외형과 무기 종류별 공격은 지원하지 않는다. 장비는 공격력과 최대 체력만 올린다.

## 3단계 — 데이터 테이블

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 밸런스 수치(체력·피해량·쿨타임·사거리·장비·보상)를 표(CSV)에서 편집해 Editor에서 SO로 가져오는 구조. 실행 중에는 SO를 그대로 쓰고, 타격 범위처럼 Scene에서 맞추는 값은 SO에 남긴다 | 미시작 | 신규 |
| 기존 몬스터·공격·장비 수치를 표로 옮기고 가져오기 결과가 기존 값과 같은지 확인 | 미시작 | 신규 |

## 4단계 — 지도 UI

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 맵 연결 데이터(지역·맵·가장자리·문 연결)와 방문 기록 저장 | 미시작 | [진행 시스템](../Progression/Progression_Progress.md) |
| 지도 화면(방문한 맵, 현재 위치, 체크포인트) | 미시작 | [UI](../UI/UI_Progress.md) |

## 5단계 — 레벨 제작

디자인 확인용 Scene 19개를 게임 맵으로 쓴다. 지형·충돌·입장 위치·카메라 범위·배경이 이미 있으므로 새로 만들지 않고, 맵끼리 연결하고 콘텐츠를 배치한다. 맵 구성·크기는 [월드 설계서 맵 목록](World_Design.md#맵-목록), 경로와 배치는 [맵 디자인](World_Design.md#맵-디자인)을 따른다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 숲 7개·마을 7개·성 5개 맵의 지형·충돌·입장 위치·카메라 범위·배경 | 완료 | [맵 디자인 결과](Work/Result/Map_Design_Result.md) |
| 게임 맵 전환: 이름과 폴더(`Assets/Scenes/Build/Maps`)를 정하고 [시험용 오브젝트](Work/Result/Map_Design_Result.md#맵별-scene과-부품)를 지운 뒤 Build Settings에 등록한다. 시작 맵을 F1로 바꾸고 기존 맵 6개를 대체한다. 맵 이름이 바뀌어 기존 저장 파일은 쓸 수 없다 | 미시작 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 맵 연결: 가장자리·문·지름길을 [월드 연결도](World_Design.md#월드-연결도)대로 잇는다. F1↔F2, C1↔C2는 연결했다 | 진행 중 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 레버·부서지는 벽·장벽·함정(화살·톱날·화염), 체크포인트 8곳, 탐험 보상 8곳, 장비, NPC 배치 | 미시작 | [고정 맵](../Map/Fixed_Map/Fixed_Map_Progress.md) |
| 지역별 신규 일반 적(Mushroom, 유령 계열, Skeleton 기사, 파란 마법사) 제작과 배치 | 미시작 | [FSM](../FSM/FSM_Progress.md) |

## 6단계 — 신규 보스

패턴과 전투 구역은 [월드 설계서 보스](World_Design.md#보스)를 따른다. V7·C5의 전투 구역 지형과 배경은 맵 디자인에서 만들었다.

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 보스 외형 결정(직접 제작 또는 픽셀 보스 에셋) | 미시작 | [월드 설계서](World_Design.md#캐릭터-에셋-기준) |
| 신규 공격 전략(순차 장판 공격, 순간이동, 돌진 공격) | 미시작 | [FSM](../FSM/FSM_Progress.md) |
| 타락한 대사제(마을 납골당) 패턴 3개·2페이즈, 장벽·카메라 연결 | 미시작 | [FSM](../FSM/FSM_Progress.md) |
| 타락한 왕(성 꼭대기) 패턴 3개·2페이즈 거인, 장벽·카메라 연결, 페이즈 전환·엔딩 연결 | 미시작 | [FSM](../FSM/FSM_Progress.md) |
| 처음부터 엔딩까지 통과 확인(마을 두 갈래를 양쪽 순서로) | 미시작 | — |

## 7단계 — 이펙트·사운드

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 지역별 지형·배경·소품·기믹 오브젝트 그림, 숲 실내 입구·랜드마크 교체 | 완료 | [맵 디자인 결과](Work/Result/Map_Design_Result.md) |
| 신규 기믹·보스 이펙트 | 미시작 | [월드 설계서](World_Design.md#에셋-목록) |
| 잿불 악마 보스전 연출(등장·타격·그로기·처치) | 미시작 | [연출 계획](../FSM/Work/Boss_Battle_Presentation_Plan.md) |
| 지역별 배경음·보스 배경음·효과음 연결 | 미시작 | [사운드](../Sound/Sound_Progress.md) |

## 8단계 — 페이싱·밸런스

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 처음 하는 플레이어의 통과 시간·사망 위치·막힌 곳 기록, [페이싱 표](World_Design.md#페이싱)와 비교 | 미시작 | — |
| 데이터 테이블로 세밀한 난이도 조정, 구간별 페이싱 조정 | 미시작 | — |

## 9단계 — 마감

| 작업 | 상태 | 분야 문서 |
| --- | --- | --- |
| 옵션 창(음량·해상도 조절과 설정 저장, Alt+Enter 창 크기 문제) | 미시작 | [UI](../UI/UI_Progress.md) |
| 빌드 크기 줄이기(`@tempAssets` 안 `Resources` 폴더의 미사용 에셋), 제품·회사 이름 결정 | 미시작 | — |
| PC 빌드, 플레이 영상 | 미시작 | — |

## 일정 위험과 대응

- 신규 보스 두 체와 신규 일반 적 제작이 가장 큰 작업이다. 늦어지면 **신규 보스 2페이즈 → 선택 경로(나무 위 길 등) → 지도 UI** 순서로 다음으로 넘긴다.
- 지역 3개, 레벨 기믹, 보스 3체의 기본 패턴, 처음부터 엔딩까지 통과, 빌드는 줄이지 않는다.
- 맵 그림은 준비를 마쳤다. 나머지 에셋은 2단계 에셋 결정에서 고르고, 적·NPC는 5단계 전, 음악·효과음은 7단계 전까지 준비한다.

## 2차에 포함하지 않는 항목

[기획서 다듬기 항목](Game_Design_Document.md#다듬기-기간으로-넘기는-항목) 중 다음은 2차 완성본 뒤로 둔다.

- 2단 점프, 내려찍기 능력
- 기존 몬스터(Goblin·Skeleton)의 외형 교체와 변종, FlyingEye 처리(보류). 새 NPC·적은 [캐릭터 에셋 기준](World_Design.md#캐릭터-에셋-기준)을 따른다
- Addressables(맵 Scene은 이미 Additive로 나눠 불러오고, 빌드 크기 원인은 미사용 `Resources` 에셋이다)
- 스토리·퀘스트 아이템, 게임패드·모바일 입력과 모바일 빌드
- 보스 처치 후 지역 변화, 픽셀 적 외곽선
- 톱날 회전음·지름길 문 열림음, 보스 첫 점프 공격의 프레임 드랍, 최종 소개 영상

## 미정 사항

- 일반 적·NPC·음악·효과음의 구체 에셋(2단계 나머지 에셋 결정)
- 신규 보스 외형(6단계 보스 외형 결정)
- 콤보 전수 전후 콤보 단계 수(2단계 구현)

## 관련 문서

- [월드 설계서](World_Design.md) · [레벨 디자인 조사](Research/Level_Design_Research.md)
- [1차 완성본 제작 마일스톤](First_Build_Milestones.md) · [게임 기획서](Game_Design_Document.md) · [교체와 마감 4주 차 결과](Work/Result/Replacement_Polish_Week4_Result.md)
- [고정 맵 진행 현황](../Map/Fixed_Map/Fixed_Map_Progress.md) · [진행 시스템 진행 현황](../Progression/Progression_Progress.md) · [UI 진행 현황](../UI/UI_Progress.md) · [FSM 진행 현황](../FSM/FSM_Progress.md)
