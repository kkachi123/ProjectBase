# 사운드 개발 진행 현황

효과음·배경음 재생 구조와 클립 교체의 개발·검증 상태를 정리한다. 단계 일정은 [2차 완성본 제작 마일스톤](../GameDesign/Second_Build_Milestones.md)을 따른다.

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| 재생 구조 | 완료 | `SoundCue`를 `Managers.Sound`가 재생한다. [구조](Architecture/Sound_Architecture.md) · [결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) |
| 배경음 | 구현 완료/검증 필요 | Title, 숲(F1~F4, FT, 교전 전과 처치 뒤 F6), 사당(F5), 마을(V1~V7), 성(C1~C5), 보스전(F6, V7, C5의 왕과 거인), 엔딩. 사용자가 듣고 확인한다. |
| 효과음 | 구현 완료/검증 필요 | Player·몬스터·보스·함정·맵 오브젝트·UI 재생 지점 연결. 사용자가 듣고 확인한다. |
| 발걸음 | 구현 완료/검증 필요 | 달리기 클립의 발 닿는 프레임에 발 번호별 Cue(`SFX_Footstep_1`·`_2`)를 재생. 빈도는 사용자가 듣고 확인한다. [구조](Architecture/Sound_Architecture.md#발걸음-경로) |
| 클립 교체 | 완료 | 모든 Cue의 클립을 골랐다. Mushroom은 제작 전이라 `Mushroom_Attack`만 확인을 미뤘다. [결과](Work/Result/Sound_Reselection_Result.md) · [1차 교체 결과](../GameDesign/Work/Result/Replacement_Polish_Week4_Result.md) |
| Cue 점검 창 | 완료 | `Window/Custom/Sound Cue Auditor`. [결과](Work/Result/Sound_Clip_Matching_Result.md) · [사용법](Architecture/Sound_Architecture.md#사용법) |
| 피격 소리 정리 | 완료 | 맞은 쪽이 피격 타격음을 내고 처치 타격에도 낸다. [결과](Work/Result/Sound_Clip_Matching_Result.md) |
| 추가 재생 지점 | 진행 중 | [플레이에서 찾은 소리](../GameDesign/Work/Playthrough_Feedback_Plan.md#사운드-단계로-넘긴-항목) 중 잿불 악마가 무너지는 소리와 거인이 번개를 쥔 소리, C3의 쇠창살과 도개교, V7 등불, 톱날 회전음을 연결했다. |
| 지역·신규 보스 배경음 | 구현 완료/검증 필요 | 숲, 마을, 성과 보스 네 명의 곡을 모두 연결했다. 마을 곡은 짧게 되풀이되던 33초 곡 대신 61초짜리 Village Green을 쓴다. 왕과 거인의 곡은 반복용이 아니라 끝과 처음 사이에 2~3초 조용하다. |
| 신규 기믹·적·보스 효과음 | 진행 중 | 소리를 모두 골랐다. 유령·파란 마법사·흑기사와 보스 네 명의 효과음, 보스방의 장벽 소리, 레버·문·도개교·획득·대화 소리, 함정 소리를 연결했다. 남은 작업은 [이펙트·사운드 연결 계획](Work/Sound_Effect_Plan.md)을 따른다. |
| 바닥별 발걸음 | 미시작 | 지금은 모든 맵에서 풀 밟는 소리가 난다. [바닥별 발걸음 구성](Work/Sound_Effect_Plan.md#바닥별-발걸음-구성)에 따라 풀·흙·돌·나무·물로 나눈다. 나무 발걸음 2개는 한 걸음씩 잘라야 한다. |
| 음량 조절 화면 | 미시작 | 2차 9단계에 옵션 창에서 음량 저장과 함께 만든다. [UI 진행 현황](../UI/UI_Progress.md) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 최종 클립으로 재생을 확인하기 전까지 배경음·효과음은 검증 필요로 둔다.

## 에셋 위치

| 대상 | 위치 |
| --- | --- |
| Cue | `Assets/Prefabs/@Data/Sound/` — 배경음 10(`BGM_*`), Player·월드 효과음 36(`SFX_*`), UI 5(`UI_*`), 몬스터·보스 81(적 이름 또는 `Boss_*`), 함정 7(`Trap_*`) |
| Cue별 설명·후보·확인 | `Assets/Editor/Sound/SoundCueReview.asset` — `Window/Custom/Sound Cue Auditor`에서 보고 고친다 |
| 클립 | `Assets/@tempAssets/9_Sound/` — Fantasy Music Suite·RPG Soundtrack 100 Tracks(배경음), Ancient Game·Empire Game(효과음·UI), Footsteps Pack Expanded(점프·착지·발걸음). 섞어 만든 소리는 쓰는 Prefab 폴더의 `Sound/`에 둔다. 불길(`Trap_FireJet`)은 GDC Bundle 2026의 불 녹음 두 개를 섞었다 |

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 `Architecture/`에 구조 문서로 추가하고, 이 문서의 현재 상태 표에서 연결한다.
- Cue별 연결 클립·후보·확인 여부는 문서가 아니라 점검 창(`Window/Custom/Sound Cue Auditor`)에서 관리한다.
- `Research/`에는 쓰지 않은 사운드 소스 조사 자료를 둔다([GDC Bundle 2026 사용처](Research/GDC_Bundle_2026_Sound_Usage.md)).
