# 사운드 개발 진행 현황

효과음·배경음 재생 구조와 클립 교체의 개발·검증 상태를 정리한다. 주차 일정은 [1개월 제작 마일스톤](../GameDesign/Production_Milestones.md)을 따른다.

## 현재 상태

> 2026-12-10 3주 차 Cue 기반 재생 구조와 임시 클립을 연결했다. [결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md) · [구조](Architecture/Sound_Architecture.md)
>
> 2026-12-11 4주 차 6단계에서 Cue를 최종 클립으로 바꾸고 남은 재생 지점을 연결했다. [계획](../GameDesign/Work/Replacement_Polish_Week4_Plan.md)
>
> 2026-12-13 발걸음을 SPUM 달리기 클립의 발 닿는 프레임 Event로 바꾸고, 효과음이 겹칠 때 쉬는 AudioSource를 먼저 쓰게 했다.

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| 재생 구조 | 완료 | 재생 지점이 `SoundCue`를 참조하고 `Managers.Sound`가 재생한다. 효과음 8개 동시 재생(쉬는 AudioSource 우선), 배경음 1초 교차 전환, 채널 음량. [구조](Architecture/Sound_Architecture.md) |
| 배경음 | 구현 완료/검증 필요 | Title, 맵 1·2·3·5 숲, 4 사당, 6 보스전, 엔딩. 어울림과 음량은 사용자가 듣고 확인한다. |
| 효과음 | 구현 완료/검증 필요 | Player·몬스터·보스·함정·맵 오브젝트·UI 재생 지점을 모두 연결했다. 어울림과 음량은 사용자가 듣고 확인한다. |
| 발걸음 | 구현 완료/검증 필요 | Player `MOVE` 클립의 두 발이 닿는 프레임(0.167초 간격)에 재생하고, 착지 후 0.15초는 내지 않는다. 빈도와 어울림은 사용자가 듣고 확인한다. |
| 클립 교체 | 진행 중 | Cue 35개가 `@tempAssets/9_Sound/` 클립을 직접 참조한다. 교체가 필요한 Cue 8개는 사용자가 [사운드 매칭표](Sound_Matching_Table.md)에서 후보를 고르면 바꾼다. |
| Cue 점검 창 | 미시작 | Editor 창 하나에서 Cue의 현재 클립·후보를 듣고 교체·확인한다. 끝나면 매칭표를 대신한다. [계획](Work/Sound_Cue_Auditor_Plan.md) |
| 피격 소리 분리 | 미시작 | 때린 쪽 적중음을 없애고, 맞은 쪽이 자기 재질의 타격음과 피격 목소리를 함께 낸다. Cue 점검 창 다음에 진행한다. [계획](Work/Hurt_Sound_Split_Plan.md) |
| 추가 재생 지점 | 보류 | 톱날 회전음(맞는 클립 없음, 계속 나는 소리라 거리 처리 필요), 지름길 문 열림음(맵 다듬기 기간에 문 그래픽과 함께). |
| 음량 조절 화면 | 미시작 | 다듬기 기간에 만든다. 음량 저장을 함께 넣는다. |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 최종 클립으로 재생을 확인하기 전까지 배경음·효과음은 검증 필요로 둔다.

## 에셋 위치

| 대상 | 위치 |
| --- | --- |
| Cue | `Assets/Prefabs/@Data/Sound/` — 배경음 5(`BGM_*`), Player·월드 효과음 13(`SFX_*`), UI 4(`UI_*`), 몬스터·보스 13(`Goblin_*`·`Skeleton_*`·`FlyingEye_*`·`Boss_*`), 함정 2(`Trap_*`) |
| Cue별 연결 클립 | [사운드 매칭표](Sound_Matching_Table.md) — 사용자 확인·교체 후보 |
| 클립 | `Assets/@tempAssets/9_Sound/` — Fantasy Music Suite(배경음), Ancient Game·Empire Game(효과음·UI), Footsteps Pack Expanded(점프·착지·발걸음) |

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 `Architecture/`에 구조 문서로 추가하고, 이 문서의 현재 상태 표에서 연결한다.
- [사운드 매칭표](Sound_Matching_Table.md)는 Cue별 연결 클립과 사용자 확인을 계속 갱신하는 표다.
- `Research/`에는 쓰지 않은 사운드 소스 조사 자료를 둔다([GDC Bundle 2026 사용처](Research/GDC_Bundle_2026_Sound_Usage.md)).
