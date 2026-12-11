# 사운드 진행 현황

효과음·배경음 재생 구조와 클립 교체 상태를 정리한다. 주차 일정은 [1개월 제작 마일스톤](../GameDesign/Production_Milestones.md)을 따른다.

> 2026-12-10 3주 차 재생 구조와 임시 클립을 연결했다. [결과](../GameDesign/Work/Result/Feature_Completion_Week3_Result.md)
> 2026-12-11 4주 차 6단계(사운드 교체)에서 최종 클립으로 교체하고 남은 재생 지점을 연결했다. [계획](../GameDesign/Work/Replacement_Polish_Week4_Plan.md)

## 현재 상태

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| 재생 구조 | 완료 | 재생 지점은 `SoundCue`(클립 목록·음량)를 참조한다. Title `Managers/SoundManager`가 효과음 AudioSource 8개를 돌려 쓰고, 배경음 2개로 1초 교차 전환한다(실제 시간 기준, 같은 Cue면 유지). AudioMixer는 쓰지 않고 전체·배경음·효과음 채널 음량을 곱해 적용한다(`SetVolume`). |
| 배경음 | 구현 완료/검증 필요 | `SceneBgm`이 Title·맵 6개에서 재생한다. 맵 1·2·3·5 숲, 4 사당, 6 보스전, 엔딩은 `EndingScreen`. 최종 클립을 연결했고, 어울림과 음량은 사용자가 듣고 확인한다. |
| 효과음 | 구현 완료/검증 필요 | Player 점프·착지·발걸음·Dash·휘두르기·적중·피격·사망(`PlayerSoundEmitter`), 몬스터·보스 공격·피격·사망(`MonsterSoundEmitter`), 보스 등장(`BossEngageSoundEmitter`), SpikeHead 충돌·떨어지는 발판 붕괴, 체크포인트·문 이동·획득(각 Prefab의 Cue), UI 선택·결정·일시정지·취소. 최종 클립을 연결했고, 어울림과 음량은 사용자가 듣고 확인한다. |
| 클립 교체 | 구현 완료/검증 필요 | Cue 35개가 `@tempAssets/9_Sound/`의 클립을 직접 참조한다. 임시 클립 폴더(`Assets/Audio/`)는 삭제했다. `Title` 새 게임 확인 창의 `Deny` 버튼 취소음은 아직 지정하지 않았다. |
| 추가 재생 지점 | 보류 | 톱날 회전음(맞는 클립 없음, 계속 나는 소리라 거리 처리 필요), 지름길 문 열림음(맵 다듬기 기간에 문 그래픽과 함께). |
| 음량 조절 화면 | 미시작 | 다듬기 기간에 만든다. |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 최종 클립으로 재생을 확인하기 전까지 배경음·효과음은 검증 필요로 둔다.

## 에셋 위치

| 대상 | 위치 |
| --- | --- |
| Cue | `Assets/Prefabs/@Data/Sound/` — 배경음 5(`BGM_*`), Player·월드 효과음 13(`SFX_*`), UI 4(`UI_*`), 몬스터·보스 13(`Goblin_*`·`Skeleton_*`·`FlyingEye_*`·`Boss_*`), 함정 2(`Trap_*`) |
| Cue별 연결 클립 | [사운드 매칭표](Sound_Matching_Table.md) — 사용자 확인·교체 후보 |
| 클립 | `Assets/@tempAssets/9_Sound/` — Fantasy Music Suite(배경음), Ancient Game·Empire Game(효과음·UI, Empire는 96kHz라 Import에서 44.1kHz로 낮춤), Footsteps Pack Expanded(점프·착지·발걸음) |

## 추가 규칙

- 새 소리는 `SoundCue` 에셋을 만들고 재생 지점 컴포넌트의 Cue 필드에 연결한다. 재생은 `Managers.Sound.Play`(효과음)·`PlayBgm`(배경음)을 쓴다.
- Agent의 소리는 해당 Agent의 이벤트(`AgentController.StateChanged`, `AgentMeleeHitHandler2D.Performed`·`HitLanded`, `Health`)를 구독하는 전용 컴포넌트가 낸다. FSM State에 재생 코드를 넣지 않는다.
- 클립 교체는 Cue의 클립 목록만 바꾼다. 목록에 여러 클립을 넣으면 무작위로 하나를 재생한다.
- 효과음은 거리와 상관없이 같은 크기로 들린다. 화면 밖에서 작동할 수 있는 오브젝트는 화면에 보일 때만 재생한다(`SpikeHeadTrap`).
- 새 클립은 Vorbis 0.7로 Import하고, 배경음은 Streaming, 효과음은 Decompress On Load·Mono로 둔다. 44.1kHz보다 높은 클립은 44.1kHz로 낮춘다.
