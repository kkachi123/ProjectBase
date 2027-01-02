# 신규 적·사제 NPC 제작 결과

## 작업 의도

마을과 성에 어울리는 신규 적과 두 거점에 서는 사제 NPC의 그림을 준비하고, 게임에서 움직이는 Prefab으로 만들었다. Player와 같은 픽셀 크기로 보이고, 공격 동작만 봐도 언제 맞는지 알 수 있는 것을 기준으로 삼았다.

맵 배치는 이 작업에 넣지 않았다. [마일스톤 3단계](../../../GameDesign/Second_Build_Milestones.md#3단계--레벨-제작-마무리)에서 한다.

## 작업 전후

작업 기간은 2026-12-24 ~ 2026-12-29이다.

| 대상 | 변경 전 | 변경 후 | 커밋 |
| --- | --- | --- | --- |
| 안내 NPC | 전사 모습의 `ArmoredWarrior` | pixelcore로 그린 백발 사제. `GuideNPC.prefab`의 그림과 Animator를 바꿨다 | `306341ee1`, `3501aa601` |
| 유령 | 없음 | [Ghost.prefab](../../../../Assets/Prefabs/Agent/Monster/Flying/Ghost/Ghost.prefab). 관통 돌진, 에너지 볼 | `bae730a92` |
| 파란 마법사 | 없음 | [BlueWizard.prefab](../../../../Assets/Prefabs/Agent/Monster/Grounded/BlueWizard/BlueWizard.prefab). 마법 구슬 | `d4955cff3` |
| 흑기사 | 없음 | [BlackKnight.prefab](../../../../Assets/Prefabs/Agent/Monster/Grounded/BlackKnight/BlackKnight.prefab). 2연타, 돌진 베기 | `44f17983c`, `a50463c2b` |
| Mushroom | 없음 | [Mushroom.prefab](../../../../Assets/Prefabs/Agent/Monster/Grounded/Mushroom/Mushroom.prefab). 들이받기, 포자 발사 | `018396c29` |
| 지상 적의 공격 | 근접 공격만 가능 | 투사체, 돌진, 여러 번 때리는 공격도 가능 | — |
| 비행 적의 돌진 | 맞은 대상 앞에서 멈춤 | 뚫고 지나가는 돌진을 추가 | — |

사제, 유령, 파란 마법사, 흑기사의 원본은 `E:\Unity\Project\PixelcoreWork\ProjectBase\Character\`의 `Priest`, `Ghost`, `BlueWizard`, `BlackKnight`에 있다. 시트 크기, 기준점, 장별 시간은 각 폴더의 `DECISIONS.md`를 따른다. 이 폴더는 git으로 관리되지 않는다. Mushroom의 원본은 `Assets/@tempAssets/3_Monster/Monsters_Creatures_Fantasy`에 있고, 쓰는 시트 7장만 복사했다.

## 최종 외형

pixelcore로 그린 넷은 모두 Player처럼 비스듬한 정면이다.

| 대상 | 특징 |
| --- | --- |
| 사제 NPC | 두건을 내린 백발, 낡은 로브와 지팡이. 무기와 투구가 없어 적이 아님을 알 수 있다 |
| 유령 | 발 없이 떠 있는 창백한 수의. 빈 두건 속 청록색 눈이 빛난다 |
| 파란 마법사 | 챙 넓은 모자와 파란 로브, 노란 눈. 시전할 때 지팡이 끝이 빛나고 그곳에서 구슬이 나간다 |
| 흑기사 | 가시 돋친 검은 판금과 대검, 위로 피어오르는 붉은 안광. 키는 Player의 약 1.4배다 |
| Mushroom | Goblin, Skeleton과 같은 팩의 그림. 1유닛에 20픽셀이다 |

## 최종 공격

작업을 마친 때의 처음 수치다. 현재 값은 각 Prefab의 `ScriptableObjects/`를 따르고, 밸런스는 마일스톤 8단계에서 맞춘다. 거리의 단위는 유닛이다.

| 적 | 체력 | 이동 속도 | 감지 거리 |
| --- | ---: | --- | ---: |
| 유령 | 8 | 순찰 2, 추적 3.5 | 9 |
| 파란 마법사 | 8 | 1.9 | 8 |
| 흑기사 | 20 | 1.7 | 8 |
| Mushroom | 8 | 3 | 7 |

| 공격 | 피해 | 시작 거리 | 맞는 시점 | 특징 |
| --- | ---: | ---: | --- | --- |
| 유령 관통 돌진 | 2 | 3.5 | 0.42초에 출발 | 속도 10으로 6유닛을 지나가며 몸으로 때린다 |
| 유령 에너지 볼 | 2 | 5.5 | 0.45초에 발사 | 속도 6 |
| 파란 마법사 마법 구슬 | 3 | 6 | 0.46초에 발사 | 속도 6 |
| 흑기사 2연타 | 2, 3 | 2.2 | 0.61초, 1.14초 | 횡베기와 양손 내려찍기 |
| 흑기사 돌진 베기 | 3 | 6 | 0.61초에 출발, 도착할 때 타격 | 속도 11, 최대 7유닛. 도착 베기만 피해를 준다 |
| Mushroom 들이받기 | 2 | 1.8 | 0.5초 | 앞을 한 번 친다 |
| Mushroom 포자 | 1 | 5 | 0.58초에 발사 | 속도 5 |

공격 SO의 구조와 확장 방법은 [공격 전략 구조](../../../Architecture/02_Attack_Strategy.md#일반-몬스터-공격), 코드 변경의 이유는 FSM 로그의 [유령](../../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#482-유령과-비행-돌진-공용화), [파란 마법사](../../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#483-파란-마법사와-지상-공격-모션-공용화), [흑기사](../../../FSM/Refactoring_Log/FSM_Refactoring_Source_Log.md#488-흑기사와-지상-돌진-공격) 절에 있다. Mushroom은 새 코드 없이 기존 공격 SO를 재사용했다.

## 연결한 사운드

시각은 동작을 시작한 때부터 잰다.

| 적 | 소리가 나는 순간 | 소리 항목 |
| --- | --- | --- |
| 유령 | 관통 돌진 시작 | `Ghost_Attack` |
| 유령 | 에너지를 모으기 시작, 발사, 명중 | `Ghost_Cast`, `Ghost_Projectile_Launch`, `Ghost_Projectile_Hit` |
| 파란 마법사 | 시전 시작, 발사, 명중 | `BlueMage_Cast`, `BlueMage_Projectile_Launch`, `BlueMage_Projectile_Hit` |
| 흑기사 | 두 공격의 시작 | `BlackKnight_Attack` |
| 흑기사 | 횡베기(0.61초)와 돌진 도착 베기 | `BlackKnight_Slash` |
| 흑기사 | 내려찍기(1.14초) | `BlackKnight_Slam` |
| 흑기사 | 달려드는 순간(0.61초) | `BlackKnight_Rush` |
| Mushroom | 두 공격의 시작 | `Mushroom_Attack` |
| Mushroom | 포자 명중 | `FlyingEye_Projectile_Hit` 함께 사용 |
| 네 적 모두 | 피격, 사망 | `{이름}_Hurt`, `{이름}_Death`. 파란 마법사의 이름은 `BlueMage`다 |

흑기사가 동작 도중에 내는 소리는 클립 Event와 `AnimationSoundRelay`로 재생한다. 걷는 소리와 Mushroom의 발사음은 없다.

## 결정

- **그림을 만드는 방식:** 픽셀 캐릭터와 어울리는 가진 에셋이 없는 넷은 pixelcore로 그렸다. Mushroom은 Goblin, Skeleton과 크기와 그림체가 같아 그대로 썼다.
- **조준 고정:** 투사체의 방향은 공격을 시작할 때의 Player 위치로 정한다. 동작을 보고 움직이면 피할 수 있다.
- **벽 너머를 보지 않음:** 멀리서 공격하는 적이 벽 뒤에서 먼저 쏘지 않도록 Ground와 Wall이 시야를 막는다.
- **공격 중 버티는 흑기사:** 첫 타격까지 0.61초라 맞을 때마다 끊기면 한 번도 베지 못한다. 흑기사만 공격 중에 맞아도 멈추지 않는다.
- **공용 Animator의 돌진 State:** 교체본은 클립만 바꿀 수 있어, 흑기사만 따로 두면 Animator 전체를 복사해야 한다. 돌진 공격을 장착한 적만 이 State에 들어간다.
- **주민:** 이 작업에서는 만들지 않았다. V1 광장의 2명은 이후 따로 만들었다([캐릭터 진행 현황](../../Character_Progress.md)).

## 맵에 놓을 때 주의할 점

- **턱:** 지상 적은 0.5유닛 넘게 낮은 곳으로 내려가지 않아 턱 아래의 Player를 쫓아가지 않는다.
- **유령의 높이:** 바닥에서 2.7유닛 이상 띄운다. 더 낮으면 순찰 목적지가 바닥 속에 잡혀 바닥을 계속 밀 수 있다.
- **흑기사 주변:** 6유닛 안에 돌진이 닿지 않는 높은 발판이나 구덩이 건너편이 있으면 제자리에서 돌진 베기를 반복한다. 2연타는 Player가 2.2유닛 안에 있을 때만 나온다.
- **파란 마법사와의 거리:** Player와 약 0.7유닛 안으로 겹치면 구슬이 Player 뒤에서 생겨 맞지 않는다.

## 검증

F1에서 Play 중에만 적을 임시로 놓고 확인했다. Scene은 고치지 않았고, 대상마다 사용자 확인을 받은 뒤 커밋했다.

- **사제:** 대기 동작의 반복, 발 위치, 크기, 대화를 확인했다.
- **네 적 공통:** 추적, 공격의 피해와 시점, 피격, 사망, 대상 상실과 복귀, 소리 재생이 정상이다. 두 마리를 함께 놓아도 공격이 섞이지 않는다.
- **유령:** 관통 돌진이 벽에서 멈추고, 바닥에 닿으면 수평으로 이어진다.
- **파란 마법사:** 시전 중 Player가 움직여도 처음 방향으로 쏘고, 시전 중에 맞으면 구슬이 나오지 않는다.
- **흑기사:** 돌진이 Player 앞, 벽, 낭떠러지 끝, 최대 거리에서 각각 멈춘다. 공격 중에 맞아도 끝까지 공격한다.
- **기존 적:** 공통 코드를 고친 뒤에도 FlyingEye, Goblin, Skeleton의 공격 순서와 피해가 이전과 같다.

## 남은 확인

모두 맵에 놓은 뒤 확인한다.

- 소리의 느낌과 난이도
- Mushroom의 포자가 벽에 맞아 사라지는 모습
- 지상 적이 순찰 중에 바닥 끝에서 멈추는지

마법 구슬과 에너지 볼의 출처는 [외부 저작물 출처 표기](../../../Third_Party_Notices.md)에 있다.
