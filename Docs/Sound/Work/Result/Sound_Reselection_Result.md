# 전체 사운드 재선정 결과

캐릭터와 상황에 맞지 않거나 서로 겹치는 소리를 바꾸고, 앞으로 만들 적·보스·기믹의 소리까지 미리 골랐다. 고른 소리를 게임에 연결하는 일은 [이펙트·사운드 연결 계획](../Sound_Effect_Plan.md)에서 한다.

## 진행 방식

1. 음원 5,027개의 길이, 무음, 음량, 타격 시점, 음색을 측정했다. 측정값은 [Sound_Analysis.csv](../Sound_Analysis.csv)에 있다.
2. 측정값과 파일명으로 Cue마다 비교 후보를 추렸다.
3. 사용자가 점검 창에서 후보를 듣고 정했다. 직접 바꾼 이유는 점검 창 메모에 남겼다.

## 변경 전후

| 항목 | 작업 전 | 작업 후 |
| --- | --- | --- |
| Cue | 111개 | 120개. 유령·파란 마법사·흑기사 7개와 물 발걸음·착지 3개를 더하고 `FlyingEye_Projectile_Launch`를 뺐다. |
| 빈 Cue | 24개 | 0개 |
| 소리 교체 | - | 24개 |
| 배경음 음량 | 마을과 신규 보스 곡이 숲보다 6~12dB 컸다. | 마을 0.25, 대사제 0.3, 타락한 왕 0.55로 낮췄다. |
| FlyingEye 탄 | 준비음과 발사음이 겹쳐 들렸다. | 준비음만 낸다. `ProjectileDataSO`의 발사음은 비워 둘 수 있다. |

- 흑기사의 Cue는 `BlackKnight_*`로 통일했다.
- 그로기 소리 `Boss_Stagger`는 모든 보스가 함께 쓴다.
- 같은 음원을 쓰는 Cue 7쌍은 나는 장소나 상황이 달라 그대로 뒀다: `UI_Confirm`·`UI_Dialogue`, `Goblin_Attack`·`FallenKing_Slash`, `Boss_Attack_Howling`·`FallenGiant_Engage`, `Boss_Impact_Cleave`·`HighPriest_Slam`, `Boss_Fireball_Launch`·`Trap_FireJet`, `SFX_BossBarrier`·`Trap_SpikeHeadSlam`, `Ghost_Hurt`·`HighPriest_Teleport`.

## 검증

- 120개 모두 클립이 있고, 배경음은 Streaming, 효과음은 Mono·Decompress On Load, 공통으로 Vorbis 0.7 설정이 적용됐다.
- 사용자가 119개를 확인했다. Mushroom은 제작 전이라 `Mushroom_Attack`만 확인을 미뤘다.
- F3에서 FlyingEye가 발사음 없이 탄을 다섯 번 쐈고 게임 오류가 없었다.

게임 안의 음량 균형과 동시 재생은 연결할 때 확인한다.
