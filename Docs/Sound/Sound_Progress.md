# 사운드 개발 진행 현황

효과음·배경음 재생 구조와 클립 교체의 개발·검증 상태를 정리한다. 단계 일정은 [2차 완성본 제작 마일스톤](../GameDesign/Second_Build_Milestones.md)을 따른다.

## 현재 상태

> 2026-12-10 3주 차 Cue 기반 재생 구조와 임시 클립을 연결했다. [결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) · [구조](Architecture/Sound_Architecture.md)
>
> 2026-12-11 4주 차 6단계에서 Cue를 최종 클립으로 바꾸고 남은 재생 지점을 연결했다. [결과](../GameDesign/Work/Result/Replacement_Polish_Week4_Result.md)
>
> 2026-12-13 발걸음을 SPUM 달리기 클립의 발 닿는 프레임 Event로 바꾸고, 효과음이 겹칠 때 쉬는 AudioSource를 먼저 쓰게 했다.
>
> 2026-12-14 Cue 점검 창을 만들고 사운드 매칭표의 설명·후보·확인 기록을 옮긴 뒤 매칭표를 삭제했다.
>
> 2026-12-15 공격·발걸음을 상황별 Cue로 나누고 보스 타격음·투사체 발사/적중음을 더했다. 적중음은 맞은 쪽 피격음으로 정리했다. [결과](Work/Result/Sound_Clip_Matching_Result.md)

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| 재생 구조 | 완료 | `SoundCue`를 `Managers.Sound`가 재생한다. [구조](Architecture/Sound_Architecture.md) |
| 배경음 | 구현 완료/검증 필요 | Title, 숲(맵 1·2·3·5), 사당(맵 4), 보스전, 엔딩. 사용자가 듣고 확인한다. |
| 효과음 | 구현 완료/검증 필요 | Player·몬스터·보스·함정·맵 오브젝트·UI 재생 지점 연결. 사용자가 듣고 확인한다. |
| 발걸음 | 구현 완료/검증 필요 | 달리기 클립의 발 닿는 프레임에 발 번호별 Cue(`SFX_Footstep_1`·`_2`)를 재생. 빈도는 사용자가 듣고 확인한다. [구조](Architecture/Sound_Architecture.md#발걸음-경로) |
| 클립 교체 | 완료 | 점검 창에서 모든 Cue의 클립을 골랐다. 공격·발걸음·보스 타격·투사체 소리는 상황마다 Cue 하나씩 둔다. [결과](Work/Result/Sound_Clip_Matching_Result.md) |
| Cue 점검 창 | 완료 | `Window/Custom/Sound Cue Auditor`. [결과](Work/Result/Sound_Clip_Matching_Result.md) · [사용법](Architecture/Sound_Architecture.md#사용법) |
| 피격 소리 정리 | 완료 | 맞은 쪽이 피격 타격음을 내고 처치 타격에도 낸다. [결과](Work/Result/Sound_Clip_Matching_Result.md) |
| 추가 재생 지점 | 보류 | 톱날 회전음(맞는 클립 없음). 2차 완성본 뒤로 미뤘다. |
| 지역·신규 보스 배경음 | 진행 중 | [음악 선정 기준](Work/Sound_Reselection_Plan.md#음악-선정-기준)에 따라 재검토한다. 숲은 이미 연결돼 교체 즉시 반영된다. 마을·성·대사제·타락한 왕은 2차 7단계에 연결한다. 신규 보스 두 곡은 전투 박자가 약한 임시곡이다. |
| 신규 기믹·적·보스 효과음 | 진행 중 | [전체 사운드 재선정](Work/Sound_Reselection_Plan.md)에서 확정한 Cue를 [효과음 구현·연결 계획](Work/Sound_Effect_Plan.md)에 따라 연결한다. |
| 바닥별 발걸음 | 미시작 | 지금은 모든 맵에서 풀 밟는 소리가 난다. [바닥별 발걸음 구성](Work/Sound_Effect_Plan.md#바닥별-발걸음-구성)에 따라 풀·흙·돌·나무로 나눈다. |
| 음량 조절 화면 | 미시작 | 2차 9단계에 옵션 창에서 음량 저장과 함께 만든다. [UI 진행 현황](../UI/UI_Progress.md) |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 최종 클립으로 재생을 확인하기 전까지 배경음·효과음은 검증 필요로 둔다.

## 에셋 위치

| 대상 | 위치 |
| --- | --- |
| Cue | `Assets/Prefabs/@Data/Sound/` — 배경음 9(`BGM_*`), Player·월드 효과음 30(`SFX_*`), UI 5(`UI_*`), 몬스터·보스 62(적 이름 또는 `Boss_*`), 함정 5(`Trap_*`). 이 중 37개는 1차로 고른 소리이고 24개는 아직 비어 있다. 이 61개는 사용자 확인 전이라 게임에 연결하지 않았다 |
| Cue별 설명·후보·확인 | `Assets/Editor/Sound/SoundCueReview.asset` — `Window/Custom/Sound Cue Auditor`에서 보고 고친다 |
| 클립 | `Assets/@tempAssets/9_Sound/` — Fantasy Music Suite(배경음), Ancient Game·Empire Game(효과음·UI), Footsteps Pack Expanded(점프·착지·발걸음) |

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 `Architecture/`에 구조 문서로 추가하고, 이 문서의 현재 상태 표에서 연결한다.
- Cue별 연결 클립·후보·확인 여부는 문서가 아니라 점검 창(`Window/Custom/Sound Cue Auditor`)에서 관리한다.
- `Research/`에는 쓰지 않은 사운드 소스 조사 자료를 둔다([GDC Bundle 2026 사용처](Research/GDC_Bundle_2026_Sound_Usage.md)).
