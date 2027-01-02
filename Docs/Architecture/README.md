# 게임 구조 안내

2D 횡스크롤 탐험 액션 게임 "기사는 하루를 보낸다"(*A Knight Spends the Day*)의 코드 구조다. 전체 연결을 먼저 보고, 필요한 분야의 문서로 들어간다.

처음 읽는다면 **[01 Agent FSM](01_Agent_FSM.md) → [02 공격 전략](02_Attack_Strategy.md) → [05 맵 로드](05_Map_Scene_Loading.md)** 순서를 권한다. 이 세 문서가 게임의 중심 구조다.

## 전체 구조

괄호 안의 숫자는 문서 번호다.

```mermaid
flowchart TD
    Start["<b>게임 시작</b><br>GameStartService<br>SceneFlowManager"]
    Run["<b>맵 진입·리스폰</b> (05)<br>AdventureRunManager"]
    Map["<b>맵 Scene</b> (05)<br>문 · 체크포인트<br>아이템 · 보스방"]
    World["<b>진행 기록과 저장</b> (06)<br>WorldState<br>SaveService"]
    Player["<b>Player FSM</b> (01)"]
    Enemy["<b>몬스터·보스 FSM</b> (01)"]
    Attack["<b>공격 SO</b> (02)"]
    Shot["<b>탄환</b> (03)"]
    Start --> Run
    Run -->|생성| Player
    Run -->|Additive 로드| Map
    Map -->|배치| Enemy
    Map -->|획득·처치 기록| World
    Player --> Attack
    Enemy --> Attack
    Attack -->|발사| Shot
```

- **능력과 강화:** Player는 `WorldState`에 기록된 능력이 있을 때만 대시 같은 동작으로 전이하고, 모은 강화 조각만큼 강해진다.
- **UI와 사운드:** 여러 분야에서 쓰므로 그림에서 뺐다. 화면은 Player와 진행 기록의 변화를 받아 표시하고, 소리는 각 재생 지점이 `SoundManager`에 요청한다.

## 문서

| 번호 | 문서 | 다루는 내용 |
| --- | --- | --- |
| 01 | [Agent FSM](01_Agent_FSM.md) | Player·몬스터·보스의 상태, 전이 규칙, 부품 조립 |
| 02 | [공격 전략](02_Attack_Strategy.md) | 공격마다 나눈 실행 SO, 공격 선택, 타격 판정 |
| 03 | [투사체 풀](03_Projectile_Pooling.md) | 탄환의 대여와 반환, 발사와 종료 |
| 04 | [Combat Editor](04_Combat_Editor.md) | 공격 범위와 수치를 화면에서 고치는 에디터 도구 |
| 05 | [맵 로드](05_Map_Scene_Loading.md) | 맵 Scene 교체, 맵 이동, 리스폰, 카메라 경계 |
| 06 | [진행과 저장](06_Progression.md) | 능력 해금, 한 번만 일어나는 일의 기록, 저장 |
| 07 | [UI](07_UI.md) | 화면 쌓기, HUD, 강화·지도 화면, 대화 |
| 08 | [사운드](08_Sound.md) | 소리 재생, 거리에 따른 음량, 발걸음, 배경음 |

문서마다 요약과 규칙, 구조와 흐름, 확장 방법 순서로 적었다. 현재 코드만 설명하며, 이전 구조에서 바꾼 과정은 [Project RE 포트폴리오 자료](../Portfolio/ProjectRE/README.md)에 있다.
