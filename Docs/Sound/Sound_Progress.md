# 사운드 진행 현황

효과음·배경음 재생 구조와 클립 교체 상태를 정리한다. 주차 일정은 [1개월 제작 마일스톤](../GameDesign/Production_Milestones.md)을 따른다.

> 2026-12-10 3주 차 재생 구조와 임시 클립을 연결했다. [결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md)

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| 재생 구조 | 완료 | 재생 지점은 `SoundCue`(클립 목록·음량)를 참조한다. Title `Managers/SoundManager`가 효과음 AudioSource 8개를 돌려 쓰고, 배경음 2개로 1초 교차 전환한다(실제 시간 기준, 같은 Cue면 유지). AudioMixer는 쓰지 않고 전체·배경음·효과음 채널 음량을 곱해 적용한다(`SetVolume`). |
| 배경음 | 구현 완료/검증 필요 | `SceneBgm`이 Title·맵 6개에서 재생한다. 맵 1·2·3·5 숲, 4 사당, 6 보스전, 엔딩은 `EndingScreen`. 클립은 무음 임시 클립이다. |
| 효과음 | 구현 완료/검증 필요 | Player 점프·Dash·휘두르기·적중·피격·사망(`PlayerSoundEmitter`), 체크포인트·문 이동·획득(각 Prefab의 Cue), UI 선택·결정·일시정지. 클립은 높이·길이로 구분한 임시 생성음이다. |
| 클립 교체 | 미시작 | 4주 차에 최종 클립으로 Cue의 클립을 바꾸고 `Assets/Audio/Placeholder/`를 삭제한다. [교체와 마감 계획](../GameDesign/Work/Replacement_Polish_Week4_Plan.md) |
| 추가 재생 지점 | 미시작 | 발걸음·착지, 몬스터·보스 공격·피격·사망, 보스 등장, 함정, UI 취소. 4주 차에 클립이 준비된 항목만 연결한다. |
| 음량 조절 화면 | 미시작 | 다듬기 기간에 만든다. |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 최종 클립으로 재생을 확인하기 전까지 배경음·효과음은 검증 필요로 둔다.

## 에셋 위치

| 대상 | 위치 |
| --- | --- |
| Cue | `Assets/Prefabs/@Data/Sound/` — 효과음 12(`SFX_*`, `UI_*`), 배경음 5(`BGM_Title`·`Forest`·`Shrine`·`Boss`·`Ending`) |
| 임시 클립 | `Assets/Audio/Placeholder/` — 생성음 12, 무음 배경음 1 |

## 추가 규칙

- 새 소리는 `SoundCue` 에셋을 만들고 재생 지점 컴포넌트의 Cue 필드에 연결한다. 재생은 `Managers.Sound.Play`(효과음)·`PlayBgm`(배경음)을 쓴다.
- Agent의 소리는 해당 Agent의 이벤트(`AgentController.StateChanged`, `AgentMeleeHitHandler2D.Performed`·`HitLanded`, `Health`)를 구독하는 전용 컴포넌트가 낸다. FSM State에 재생 코드를 넣지 않는다.
- 클립 교체는 Cue의 클립 목록만 바꾼다. 목록에 여러 클립을 넣으면 무작위로 하나를 재생한다.
