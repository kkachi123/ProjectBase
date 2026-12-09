# 장르 조사와 구성 제안

> 작성 시점(2026-12-09) 기준 근거 자료다. 확정 내용은 [게임 기획서](../Game_Design_Document.md)를 따른다.

4단계(장르와 레퍼런스) 검토 자료다. 시장 수치는 외부 분석 기관의 추정치이며 출처는 문서 끝에 있다.

## 1. 시장 조사 요약

| 구분 | 확인한 내용 | 시사점 |
| --- | --- | --- |
| **Steam 전체** | 2025년 Steam 매출의 약 25%(약 44억 달러)가 인디 게임이다. 같은 해 출시 2만여 개 중 리뷰 1,000개 이상은 600여 개다. | 인디가 경쟁할 수 있는 시장이지만, 차별점 없이는 노출 자체가 어렵다. |
| **로그라이트** | 2025년 Steam 로그라이트 매출 약 4억 달러(전년 대비 약 80% 증가). 출시 수도 2021년 432개 → 2025년 1,926개. 히트 게임 태그 순위 1·2위. | 가장 성장한 장르지만 상위 소수가 매출 대부분을 가져가고 경쟁작이 급증했다. 반복 플레이용 콘텐츠·메타 성장 설계가 필요하다. |
| **메트로배니아** | 매출 100만 달러 이상 게임 중 평균 매출이 낮은 하위 장르(53개, 평균 790만 달러). 2025년은 Silksong(Steam 420만 장 이상)이 독주했고 2위는 그 1.5% 수준. 2026년 들어 주간 판매 차트에 든 신작이 거의 없다. | 팬층은 크지만 대작 쏠림과 포화가 심하다. 출시 시에는 짧은 분량·선명한 차별점이 필요하다. 포트폴리오로는 레벨·전투·능력 설계를 한 번에 보여 주기 좋은 장르다. |
| **모바일** | 2025년 모바일은 전략 장르만 매출·다운로드·이용 시간이 모두 성장했고, 액션·RPG는 다운로드가 크게 줄었다. 반면 Dead Cells 모바일은 유료로 500만 장 이상 팔렸다(중국에서만 200만 장 이상). | 모바일 액션은 주류가 아니지만, PC에서 검증된 유료 액션 게임의 이식은 성공 사례가 있다. PC 우선·모바일 이식 순서가 맞다. |

## 2. 장르 후보 비교

| 후보 | 재미의 중심 | 1개월·1인 적합도 | 기존 구현 활용 | 포트폴리오 강조점과의 맞음 |
| --- | --- | --- | --- | --- |
| **A. 압축형 메트로배니아** (Hollow Knight·Ori 계열) | 연결된 맵 탐험, 능력 획득으로 막힌 길 열기, 지름길, 보스 | 높음. 맵 5~6개, 능력 1~2개로 한 바퀴 구조를 완성할 수 있다. | 고정 맵·문·체크포인트·Player 이동·몬스터·보스를 그대로 쓴다. | 전투·보스, 레벨·탐험, 구조 모두 직접 드러난다. |
| **B. 로그라이트 액션** (Dead Cells 계열) | 반복 런, 무작위 보상, 빌드 조합, 메타 성장 | 낮음. 무기·보상 풀과 반복용 맵 변형이 많이 필요하다. | 고정 맵 흐름과 맞지 않는다. 랜덤 맵은 범위에서 뺐다. | 레벨 디자인 강조가 약해진다. |
| **C. 보스 러시 액션** (Cuphead 보스전 계열) | 보스 패턴 학습과 공략 | 중간. 보스를 여러 체 만들어야 한다. | 보스 FSM은 쓰지만 맵·몬스터 자산이 남는다. | 레벨·탐험 디자인을 보여 주기 어렵다. |

**추천: A. 압축형 메트로배니아.** 강조점 세 가지를 모두 보여 줄 수 있고, 이미 만든 고정 맵 흐름을 그대로 쓰며, 15~20분 안에 "막힘 → 능력 획득 → 되돌아가 열기 → 보스"라는 장르 핵심 경험을 한 번 완성할 수 있다. 시장 포화는 출시 단계의 과제이므로, 5단계에서 차별점 하나를 정해 대응한다.

## 3. 구성 제안 (A 기준)

- **월드:** 한 지역, 서로 연결된 맵 6개 안팎. 출발 거점 → 두 갈래 → 능력 획득 지점 → 막혀 있던 길 → 보스방. 보스 전 체크포인트와 출발 거점으로 돌아오는 지름길 1개.
- **진행:** 능력 1~2개가 길을 연다. 같은 능력이 전투에도 쓰이도록 설계해, 탐험과 전투가 서로 이어지게 한다.
- **전투:** 기존 Player 콤보·공중 공격 + 몬스터 3종 + 보스 1체. 회복 수단을 하나 추가한다(현재 `Health`에 회복 기능이 없다).
- **흐름:** Title → 게임 시작(또는 이어하기) → 탐험 → 사망 시 마지막 체크포인트 → 보스 처치 → 엔딩 → Title. 현재 Run 구조는 이 흐름에 맞게 바꿀 수 있다.
- **입력:** 이동·점프·공격·Dash·상호작용 5개로 유지한다. 모바일 버튼 수가 늘지 않게 능력은 기존 버튼에 얹는다(예: 공중에서 점프 = 2단 점프).

## 4. 능력 추가 검토

현재 Player 전이는 `PlayerStateFactory.ConfigureTransitions`에서 구성하며, Dash는 `DashTransition`이 입력과 `PlayerDashHandler2D`로 판단한다.

| 능력 | 탐험 용도 | 전투 용도 | 구현 방법과 규모 |
| --- | --- | --- | --- |
| **Dash 잠금 해제** | 넓은 낭떠러지, Dash로만 통과하는 벽·장막 | 회피(무적 시간 추가 시) | 작음. 해금 상태를 보관하는 `PlayerAbilities`를 두고 `DashTransition` 조건에 해금 여부를 더한다. 이미 구현된 Dash를 진행 보상으로 바꾸는 방식이라 FSM 변경이 가장 적다. |
| **2단 점프** | 높은 턱, 넓은 수직 공간 | 공중 공격 연계 | 작음~중간. Jump·Fall에 공중 점프 전이를 추가하고 착지 시 횟수를 되돌린다. 기존 `JumpState` 재사용. |
| **벽 점프·벽 매달리기** | 수직 통로 | 적음 | 큼. 벽 감지와 새 State가 필요하고 맵 지형 규칙도 늘어난다. 1개월 범위에서는 제외를 권한다. |

해금 상태는 Player가 리스폰 때 새로 생성되므로 Player 밖(현재 `TestPlayerManager`의 인벤토리처럼 상주 객체)에 둬야 한다. **권장: Dash 해금 + 2단 점프 중 하나 또는 둘.**

## 5. 포트폴리오용 기술 검토

| 기술 | 프로젝트에서의 쓰임 | 포트폴리오 효과 | 규모 | 권장 |
| --- | --- | --- | --- | --- |
| **데이터 테이블** (CSV·스프레드시트 → ScriptableObject 가져오기) | 몬스터 체력·공격력, 능력, 아이템, 대사를 표로 관리 | 기획 데이터 파이프라인을 직접 설계했다는 근거. 밸런스 조정 속도도 빨라진다. | 2~3일 | **1개월 안에 넣기** |
| **저장 시스템** (JSON 직렬화) | 체크포인트, 해금 능력, 열린 지름길, 보스 처치 여부 저장·이어하기 | 상태 영속화 설계. 메트로배니아 구조와 직접 맞물린다. | 2일 | **1개월 안에 넣기** |
| **Addressables** | 맵 Scene과 몬스터·보스 프리팹 비동기 로드·해제 | 메모리·로딩 관리 경험. `MapSceneLoader` 한 곳만 바꾸면 맵 로드에 적용할 수 있어 설명하기 좋다. | 3~4일 | 1개월 후반 또는 다듬기 기간. 패키지 미설치 상태 |
| **현지화** (Unity Localization) | 한국어·영어 | 출시 준비도 | 2일 | 다듬기 기간 |
| **서버 DB** (클라우드 저장, 리더보드 등) | 싱글 플레이라 필수 기능이 없다 | 서버 연동 경험 | 큼 | 제외. 필요하면 출시 검토 단계에서 리더보드 정도 |

1인·1개월에서는 "데이터 테이블 + 저장"이 기획·구조 강조점과 가장 잘 맞고, Addressables는 맵 로더에 한정해 다듬기 기간에 넣는 것을 권한다.

## 6. 추가로 정해야 할 사항

- **차별점 1개**(5단계): 포화된 장르에서 한 줄로 설명할 수 있는 특징. 예: 능력이 탐험·전투에 동시에 쓰이는 설계, 보스전 중심 구성, 독특한 세계관.
- **회복 수단:** 현재 회복 기능이 없다. 체크포인트 회복만 둘지, 전투 중 회복 자원을 둘지 정한다.
- **사망 페널티:** 체크포인트 복귀만 할지, 재화 손실 등을 둘지 정한다.
- **지도:** 메트로배니아의 핵심 UI다. 맵 6개 규모면 간단한 방 단위 지도로 충분한지 정한다.
- **기존 아이템·장비·NPC:** 능력 해금 아이템, 회복 아이템, 안내 NPC처럼 새 구성에 맞는 역할로 바꿀지 제외할지 6단계에서 정한다.

## 출처

- [Indie projects generated a quarter of Steam revenue in 2025 (Game World Observer)](https://gameworldobserver.com/2025/12/22/indie-projects-generated-a-quarter-of-the-total-game-revenue-on-steam-by-the-end-of-2025-analytics)
- [20,282 games released on Steam in 2025 (GamesRadar)](https://www.gamesradar.com/games/a-terrifying-20-282-games-were-released-on-steam-in-2025-and-just-608-managed-to-get-1-000-reviews-expert-finds-we-might-be-in-a-bit-of-an-indie-golden-age)
- [The roguelite cull hasn't happened (Recognizing Patterns)](https://recognizingpatterns.substack.com/p/the-roguelite-cull-hasnt-happened)
- [GameDiscoverCo: Steam revenue distribution by genre (GameDev Reports)](https://gamedevreports.substack.com/p/gamediscoverco-steam-revenue-distribution)
- [How have the genres of hit PC games changed (GameDiscoverCo)](https://newsletter.gamediscover.co/p/how-have-the-genres-of-hit-pc-games)
- [5 things you didn't know about Hollow Knight: Silksong (GameDiscoverCo)](https://newsletter.gamediscover.co/p/5-things-you-didnt-know-about-hollow)
- [Analysts estimate Silksong sold over 4.2 million copies (80.lv)](https://80.lv/articles/analysts-estimate-hollow-knight-silksong-has-sold-over-4-2-million-copies)
- [Metroidvanias are still coming thick and fast, but has the world moved on? (PC Gamer)](https://pcgamer.com/gaming-industry/steam-week-in-review-metroidvanias-are-still-coming-thick-and-fast-but-has-the-world-moved-on)
- [Strategy games surge as RPG revenue tumbles in H1 2025 (PocketGamer.biz)](https://www.pocketgamer.biz/strategy-games-surge-as-rpg-revenue-tumbles-h1-2025s-top-genres-revealed)
- [Sensor Tower: State of Gaming 2026 (GameDev Reports)](https://gamedevreports.substack.com/p/sensor-tower-state-of-gaming-2026)
- [Dead Cells mobile reaches 5 million units sold (Playdigious)](https://playdigious.com/dead-cells-mobile-5-million-units-sold)
- [Dead Cells mobile sold over two million units in China (Pocket Gamer)](https://www.pocketgamer.com/articles/087356/dead-cells-revolutionary-mobile-port-of-the-roguelite-action-platformer-has-sold-over-two-million-units-in-china/)
