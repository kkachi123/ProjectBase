# 레벨 디자인 조사: 할로우 나이트·다크 소울 외

> 작성 시점(2026-12-16) 기준 근거 자료다. 확정 내용은 [게임 기획서](../Game_Design_Document.md)와 [2차 완성본 마일스톤](../Second_Build_Milestones.md)을 따른다.

2차 완성본 1단계(레벨 디자인 기획) 조사다. 할로우 나이트·다크 소울이 월드를 어떻게 구성하고 어떤 장치로 탐험의 재미를 만드는지 정리하고, 테마가 다른 실외·실내 지역 구성은 Blasphemous·Castlevania·ENDER LILIES 등의 사례를 더한다. 끝으로 ProjectBase에 적용할 점을 뽑는다. 출처는 문서 끝에 있다. 출처 표시가 없는 게임 내 사실(능력 이름·획득 위치 등)은 일반 공개 정보다.

## 1. 용어

| 용어 | 뜻 |
| --- | --- |
| **월드 디자인** | 여러 지역·맵이 어떻게 이어지는지 정하는 설계. 방 하나의 배치는 레벨 디자인, 전체 연결은 월드 디자인이라고 나눠 부르기도 한다. |
| **지역(Area)·바이옴(Biome)** | 테마(시각·적·함정·기믹)가 같은 맵 묶음. |
| **크리티컬 패스 / 선택 경로** | 엔딩까지 반드시 지나는 길 / 보상을 위해 들르는 길. |
| **락 앤 키(Lock and Key)·능력 게이트** | 특정 능력(키)이 있어야 지나는 장애물(락). |
| **하드 게이트 / 소프트 게이트** | 능력 없이는 절대 못 지나는 막힘 / 어렵거나 위험해서 나중에 오도록 유도하는 막힘. |
| **시퀀스 브레이크** | 설계 순서를 건너뛰어 진행하는 것. |
| **루프·지름길** | 깊이 들어간 뒤 문·엘리베이터를 열어 거점·체크포인트로 돌아오는 연결. |

## 2. 할로우 나이트

### 월드 구조

- 지상 마을(Dirtmouth)에서 내려가면 중앙 지역(Forgotten Crossroads)이 있고, 여러 지역이 중앙과 서로를 여러 지점에서 잇는다. 한 지역에 들어가는 길이 하나가 아니다([Boss Keys 검색 요약](#출처)).
- 기본 순환: **지역 입구의 시험(보스 또는 플랫폼 구간) → 보상으로 능력 획득 → 그 능력으로 새 지역이 열림**. 예: 첫 보스(False Knight)를 잡고 얻은 마법으로 Greenpath 입구를 막던 적을 처치한다([SuperJump](#출처)).
- 처음에는 무작위 생성 맵을 구상했다가 버리고, 직접 설계한 맵으로 바꿨다. 계산보다 직감으로, "세계의 아이디어"에서 시작해 스케치와 시제품을 반복했다([Game Developer](#출처)).
- 후속작 Silksong 1막은 지역 12개가 U자로 이어진 거의 일자 구조이고, 2막은 세 목표를 순서 없이 진행하는 열린 구조다. 필수 보스 12체보다 선택 보스 17체가 더 많아, 선택 경로가 필수 경로보다 크다([GMTK](#출처)).

### 능력 게이트

| 능력 | 길을 여는 지형 | 전투 활용 |
| --- | --- | --- |
| Mothwing Cloak (Dash) | 넓은 틈 | 회피 |
| Mantis Claw (벽 타기) | 세로 통로 | 벽에서 공격 위치 잡기 |
| Monarch Wings (2단 점프) | 높은 턱 | 공중 회피 |
| Crystal Heart (긴 돌진) | 아주 넓은 틈 | 돌진 |
| Isma's Tear | 산성 물 | — |
| Desolate Dive (내려찍기) | 깨지는 바닥 | 범위 공격 |

- **지형 자체가 게이트다.** 아래에서 뚫고 올라가는 발판이 없어서, 높은 턱·세로 통로·넓은 틈이 곧 능력 요구를 뜻한다. 플레이어는 지형만 보고 "지금 못 가는 곳"을 알아본다([Ludonauta](#출처)).
- **하드 게이트를 일부러 줄였다.** 개발 중에 하드 게이트를 많이 깎아서 여러 능력이 사실상 선택이 됐고, 스피드런은 능력을 거의 얻지 않고 깬다([PC Gamer 검색 요약](#출처)).
- **키 하나가 여는 락의 수.** Silksong 1막은 키 하나가 락 1~2개만 열고, 다음 락이 키 바로 근처에 있다. 반대로 2막은 키 하나(Clawline)가 많은 락을 열어 경로가 복잡하게 얽힌다([GMTK](#출처)). 메트로이드 드레드 분석도 같은 결론이다: 락이 키 근처에 있으면 방금 본 곳이라 기억에 남는다([Boss Keys 검색 요약](#출처)).

### 지도와 길 안내

- 지역에 처음 들어가면 지도가 없다. 지도 제작자(Cornifer)를 찾아 지도를 사고, 깃펜이 있으면 가 본 곳이 벤치에서 쉴 때 채워진다([SuperJump](#출처), [AV Club](#출처)).
- 지도에는 가 본 곳만 표시된다. 그래서 지도는 "내 탐험 기록"이 되고, 비어 있는 경계를 보고 다음 갈 곳을 찾는다. 숨은 벽은 찾기 전까지 지도에 없다([AV Club](#출처), [GMTK](#출처)).
- 나침반·표식은 따로 산다. 플레이어가 길 안내 수준을 고르는 셈이다([SuperJump](#출처)).
- 벤치·역(사슴 정거장, 트램) 근처에는 표지판·그림이 있어 세계 안에서 길을 알려 준다([SuperJump](#출처)).
- 개발진은 "발견의 즐거움을 지키면서 쓸모 있는 지도를 주는 것"이 가장 큰 설계 과제였다고 했다([Game Informer 검색 요약](#출처)).

### 체크포인트·이동

- 벤치가 체크포인트다. 사슴 정거장·트램이 빠른 이동이다([SuperJump](#출처)).
- 죽으면 돈(Geo)을 사망 위치에 두고 오고, 다시 가서 찾아야 한다. 지도 진행은 남는다([SuperJump](#출처)).

## 3. 다크 소울 (1편 중심)

### 월드 구조

- 하나로 이어진 세계(Lordran)를 테마가 다른 지역으로 나누고, 열 수 있는 지름길로 잇는다. 여러 지역에 여러 경로로 갈 수 있고, 일부 길만 조건을 채워야 열린다([Wikipedia](#출처)).
- 지역 하나는 **주 경로 하나 + 많은 샛길·숨은 곳·지름길**로 되어 있고, 다른 지역과 여러 지점에서 이어진다([Boyd](#출처)).
- 거점(Firelink Shrine)에서 출발해 멀리 간 뒤 엘리베이터·문을 열면 거점으로 바로 돌아온다. 로딩으로 나뉜 별개 레벨이 아니라 한 세계라는 것을 이때 체감한다([TheGamer 검색 요약](#출처)).
- 계단·경사·사다리·절벽으로 높이 차가 커서 평면을 걷는 느낌이 적다([Boyd](#출처)).
- 지도가 없지만 길을 잃는 일이 드물다. 적이 다시 살아나 같은 길을 여러 번 지나므로 출퇴근길처럼 익숙해진다([Boyd](#출처), [Silber](#출처)).

### 지름길과 화톳불

- 지름길 덕분에 죽어도 화톳불(체크포인트)에서 보스까지 몇 분 안에 다시 간다([Boyd](#출처)).
- 지름길을 열면 "여기까지 온 진행이 영구히 남는다"는 느낌이 생긴다. 반대로 지름길이 적고 화톳불이 멀면 매번 같은 구간을 다시 지나야 해 지루하다는 비판이 있다(블라이트타운 등)([Bycer 1·2편](#출처)).
- 화톳불에서 쉬면 체력·회복약이 차고 일반 적이 다시 살아난다. 보스·중간 보스는 살아나지 않는다([Wikipedia](#출처)).
- 죽으면 소울을 그 자리에 떨어뜨리고, 다시 가서 주우면 되찾는다. 아이템은 잃지 않는다. 이 위험이 탐험의 긴장을 만든다([Boyd](#출처)).

### 게이트와 순서

- 어려운 지역을 인위적으로 막지 않고 열어 두는 위험을 감수했고, 이것이 비밀과 수수께끼를 만들었다([Silber](#출처)).
- 도전 순서를 어느 정도 고를 수 있고, 지역마다 난이도 차이가 있다([Boyd](#출처)). 시작 선물 중 하나(Master Key)는 잠긴 문을 일찍 열어 순서를 바꾸게 한다.
- 후반에 화톳불 간 이동(워프)이 열리면 걸어서 이어지던 연결감이 약해진다는 평이 많다.

### 가르치는 방식과 랜드마크

- 적 배치가 길을 알려 준다. 저격수가 있는 높은 곳은 플레이어도 올라갈 수 있는 곳이라는 신호다([Silber](#출처)).
- 지형이 전투의 일부다. 좁은 통로는 큰 무기를 불리하게 하고, 낭떠러지로 적을 떨어뜨릴 수 있다([Boyd](#출처)).
- 멀리 보이던 성에 나중에 실제로 간다. 보이는 곳을 나중에 밟는 경험이 세계의 크기를 느끼게 한다([Boyd](#출처)).
- 지역마다 테마(신과 기사, 혼돈과 악마, 죽음과 부패 등)와 시각 스타일이 뚜렷해 기억하기 쉽다. 시각 요소가 너무 많으면 길이 가려진다는 비판도 있다([Wikipedia](#출처), [Boyd](#출처), [Bycer 2편](#출처)).

## 4. 두 게임 비교

| 항목 | 할로우 나이트 | 다크 소울 |
| --- | --- | --- |
| 진행을 여는 것 | 능력(이동 능력이 주된 키) | 지름길·열쇠·보스 처치 |
| 재미의 핵심 | 못 가던 곳을 새 능력으로 여는 순간 | 지름길이 열려 아는 곳과 이어지는 순간 |
| 지도 | 있음(직접 얻고 채움) | 없음(기억과 랜드마크) |
| 체크포인트 | 벤치, 빠른 이동 많음 | 화톳불, 지름길로 간격을 줄임 |
| 사망 | 돈을 사망 위치에 남김 | 소울을 사망 위치에 남김 |
| 게이트 강도 | 하드 게이트를 줄여 선택 능력이 많음 | 인위적 게이트가 적고 순서 선택 폭이 큼 |
| 비판 | 길 잃음, 되돌아가는 시간 | 화톳불 간격·지름길 부족 구간, 후반 워프 |

## 5. 테마가 다른 지역과 실외·실내 구성

할로우 나이트는 대부분 지하 동굴이다. 숲·마을·성처럼 바깥 풍경과 건물 안이 섞인 구성은 다른 작품이 더 가깝다.

| 작품 | 구성 | 참고할 점 |
| --- | --- | --- |
| **Blasphemous** | 실외가 많은 세계. 구역(district) > 존(zone) > 화면(scene) 3단 구조이고, 같은 구역은 테마·아트·기믹을 공유한다. 앞쪽 문(z축 문)으로 건물에 들어간다. | 처음은 일자로 전투·플랫폼을 익히게 하고, 첫 갈림길은 출구 3개 중 2개가 맞는 길이다. 체크포인트(제단)는 구역마다 하나 안팎, 화면 7개 이상 떨어뜨리지 않는다. 보스 근처에 지름길을 둬 처치 후 바로 원하는 곳으로 간다([Blasphemous](#출처)). |
| **Castlevania: SotN** | 성 하나를 테마가 다른 구역(예배당, 도서관, 지하 묘지 등)으로 나눈다. 크고 인상적인 주요 방 주변에 작은 방을 붙인다. | 방이 크고 독립적이라 규모감이 있다. 예배당은 숲에서 하늘로 올라가는 상승 구성처럼, 구역 안에서도 풍경이 변한다. 긴 복도는 구간별로 적을 바꿔 지루함을 줄인다([SotN 분석](#출처)). |
| **ENDER LILIES** | 마을·성·숲·지하 등 지역마다 분위기가 다르다. | 위험 요소(독기)가 강한 지역은 뒤쪽에 둔다. 진행할수록 음악이 어두워진다. 보스 앞에는 항상 체크포인트를 두고, 사망 대가는 시간뿐이다([ENDER LILIES 인터뷰](#출처)). |
| **젤다·Super Metroid 계열** | 열린 바깥(필드)과 짧고 정돈된 안쪽(던전)을 번갈아 둔다. | 바깥은 자유롭게 돌아다니는 곳, 안쪽은 설계된 순서로 통과하는 곳으로 역할을 나눈다. 던전 하나를 깨면 바깥의 새 구역이 열린다([Region-Based Narrative](#출처), [World Design 발췌](#출처)). |

- **지역의 정체성은 아트만으로 만들지 않는다.** 지역마다 고유한 적·함정·기믹이 있어야 기억에 남는다. 예: 불 지역은 열기, 물 지역은 부수는 벽과 새 적([Region-Based Narrative](#출처), [World Design 발췌](#출처)).
- **목표를 보여 주고 바로는 못 가게 한다.** 멀리 보이는 성, 닿지 않는 문이 다음 목표를 알린다([World Design 발췌](#출처), [Super Metroid 분석](#출처)).
- 실외에서 성 안으로 들어가는 전환 자체를 분석한 자료는 찾지 못했다. 아래 적용 방향의 실외·실내 전환은 위 사례를 조합한 제안이다.

## 6. 지역 내부 흐름·능력 교육·숨은 길

### 지역 내부 흐름

- **처음은 좁고 일자로.** Super Metroid 1막은 작은 구역에서 거의 앞으로만 나아가 길 잃을 위험을 줄인다. 초반에는 갈림길을 많이 두지 않는다([Super Metroid 분석](#출처), [Pacing 데브로그](#출처)).
- **초반 뒤에는 갈 곳 2~3곳을 동시에 연다**([Bycer: Making Sense](#출처)).
- **키(보상)를 고르게 배치한다.** 보상 사이가 길면 답답해진다. 다시 올 이유가 없는 지역은 막거나 지름길을 둔다([Pacing 데브로그](#출처)).
- **락을 키보다 먼저 보여 준다.** 미리 본 장애물이 있어야 되돌아가는 길이 의미가 생긴다([Pacing 데브로그](#출처)).
- **보스는 미리 예고한다.** 보스 영역을 먼 곳에서 먼저 보여 주면 긴장이 쌓인다([Super Metroid 분석](#출처)).

### 능력 교육

- **안전한 곳에서 익히고, 실전에서 시험하고, 나중에 비틀어 쓴다.** Super Metroid는 능력마다 안전한 연습 방을 두고, 같은 구조를 뒤에 진짜 도전으로 다시 쓴다([Super Metroid 분석](#출처)).
- **필요하면 방에 가둔다.** 능력을 써야만 나갈 수 있는 방에 넣으면 자연스럽게 배운다. 다만 나갈 방법은 반드시 있어야 한다([Pacing 데브로그](#출처)).
- **능력은 이동과 전투를 함께 바꿔야 한다.** 한 구간에서만 쓰는 능력은 "열쇠"일 뿐이라 약한 설계다. 이동 능력이 늘수록 발판 간격과 높이를 키운다([Bycer: Foundation](#출처), [Bycer: Making Sense](#출처)).

### 숨은 길과 길 안내

- **숨은 길의 시각 언어를 일관되게 한다.** Shovel Knight는 비밀방 대부분을 부서지는 벽 뒤에 두어, 플레이어가 벽을 확인하는 습관을 들이게 했다([Yacht Club](#출처)).
- **주 경로의 방향을 일정하게 하고, 비밀은 옆으로 둔다.** 주 경로가 왼쪽으로 가지 않으므로 왼쪽 출구가 곧 비밀 신호다. 비밀방은 대부분 화면 하나 크기라 들어가자마자 막다른 곳임을 안다([Yacht Club](#출처)).
- **"갈 수 없는 곳은 갈 수 있어 보이면 안 된다."** 의도한 점프 거리는 3~4칸 안으로 둔다. 능력 게이트는 지금 능력으로 확실히 닿지 않아 보여야 한다([Yacht Club](#출처)).
- **눈에 띄는 블록·끊긴 바닥이 힌트다.** 튀는 것을 쳐 보는 플레이어는 찾고, 그렇지 않으면 놓친다. 표시 없는 벽을 모두 쳐 봐야 하는 방식은 초보에게 답답하다([Super Metroid 분석](#출처), [Dread 토론](#출처)).

## 7. ProjectBase 적용 방향 (검토용)

사용자 구상:
- 지역별로 능력을 해금하고(Dash, 2단 점프, 벽 타기, 콤보 추가 등), 그 능력으로 보스가 쉬워지거나 새 경로를 탐색한다.
- 할로우 나이트의 동굴 일색과 달리 **숲 탐방, 사제들의 마을, 성 탐방**처럼 다양한 지역을 두고, **바깥에서 건물 안으로 들어가는 느낌**을 준다.
- 재미를 우선한다.

1단계 기획에서 확정한다.

### 지역별 놀이 정체성

테마마다 시각뿐 아니라 **움직임과 전투가 달라지게** 한다. 아래는 예시안이다.

| 지역 | 공간 | 놀이 | 실외·실내 |
| --- | --- | --- | --- |
| **숲** | 넓고 가로로 긴 실외 | 탐험과 이동 중심. 자연 함정(떨어지는 발판, 가시덤불), 높은 나무 위 숨은 길. 멀리 성이 배경으로 보인다. | 실외 중심. 나무 속 동굴·폐가 같은 짧은 실내 |
| **사제들의 마을** | 거리(실외)와 건물(실내)이 번갈아 나오는 거점형 | NPC·상점·쉼터. 집과 예배당 안으로 들어가는 짧은 실내. 전투 능력(콤보 추가)을 사제에게 배우는 식으로 연결할 수 있다. | 거리 ↔ 건물 안을 자주 오간다 |
| **성** | 세로로 높은 실내 | 좁은 통로 전투, 함정, 정예 몬스터. 성벽·탑 꼭대기 같은 실외 구간으로 잠깐 나왔다 들어간다. 보스가 마지막. | 성문 앞(실외) → 홀·복도(실내) → 탑·성벽(실외) |

### 실외에서 실내로 들어가는 연출

- **전환 순간을 크게 만든다.** 바깥에서 건물 정면(파사드)을 충분히 보여 주고, 문을 지나면 조명·배경음·카메라 범위·적 종류가 한 번에 바뀌게 한다. 대비가 클수록 "들어왔다"는 느낌이 산다.
- **구현 방식 두 가지:**
  - 문으로 다른 맵 Scene으로 넘어가기: 지금 `MapDoor` 구조 그대로다(Blasphemous의 z축 문과 같다). 집·예배당처럼 짧은 실내에 맞다.
  - 한 맵 안에서 걸어 들어가기: 입구를 지나면 배경 레이어와 카메라 범위가 바뀐다. 성문처럼 연출이 중요한 곳에 맞다. 현재 코드에 없는 기능이라 비용을 확인해야 한다.
- **안에서 바깥을 다시 보게 한다.** 성 탑에서 지나온 숲과 마을이 내려다보이면 세계가 이어져 있다는 느낌이 생긴다(다크 소울의 랜드마크).

### 진행 구조

1. **지역 = 능력 하나.** 지역 끝(또는 중간 보스)에서 능력을 얻고, 그 능력이 다음 지역을 연다.
2. **이동 능력은 지형으로 보이게 막는다.** 높은 턱 = 2단 점프, 세로 통로 = 벽 타기, 넓은 틈 = Dash. 지금 능력으로는 확실히 닿지 않아 보여야 한다. 점프력 증가처럼 눈에 보이지 않는 차이는 게이트로 쓰지 않는다.
3. **전투 능력(콤보 추가 등)은 길을 막지 않고 보스 공략 보상으로 쓴다.** 없어도 깰 수 있지만 있으면 쉬워진다.
4. **능력은 이동과 전투에 모두 쓰이게 한다.** Dash = 틈 건너기 + 회피, 2단 점프 = 높은 턱 + 공중 회피, 벽 타기 = 세로 통로 + 위에서 공격.
5. **능력 교육 순서.** 능력을 얻은 직후 안전한 연습 구간 → 그 지역 안의 실전 → 다음 지역에서 다른 능력과 조합.
6. **키 하나에 락 1~3개.** 필수 락은 키 바로 근처, 나머지 1~2개는 이전 지역의 선택 보상. 락은 키보다 먼저 보여 준다.
7. **지역마다 지름길 루프 하나, 보스 앞 체크포인트.** 체크포인트·지름길이 모두 먼 구간은 만들지 않는다.
8. **숨은 길은 하나의 시각 언어로.** 예: 금 간 벽만 부서진다. 비밀은 주 경로 옆으로 둔다.
9. **월드 구조.** 첫 지역은 일자로 가르치고, 이후에는 마을을 거점으로 두 지역(숲 깊은 곳·성 등)을 순서 선택 가능하게 여는 방식을 검토한다.
10. **지도는 단순하게.** 가 본 맵이 자동으로 채워지고, 현재 위치와 체크포인트를 보여 준다. 숨은 길은 미리 표시하지 않는다.
11. **설계 순서.** 진행 그래프(지역·능력·락 목록) → 월드 연결도 스케치 → 그레이박스.

### 현재 구조에서 확인할 점

- 현재 맵·Prefab에는 아래에서 뚫고 올라가는 발판(`PlatformEffector2D`)이 없다(2026-12-16 확인). 높이 게이트를 지형으로 만들 수 있으며, 앞으로도 쓰지 않는 규칙을 둘지 정한다.
- 2단 점프·벽 타기는 Player FSM에 새 State가 필요하다. Dash는 `AbilityGatedTransition`으로 막고 있어 같은 방식으로 확장한다.
- 콤보 단계 제한은 공격 SO의 타격 배열 길이를 해금 여부로 막는 방식이 가능하다.
- 지금 맵은 모두 숲 타일 하나로 만들어졌다. 마을·성 테마용 타일·배경·실내 에셋이 필요하다.

## 8. 다음 조사 후보

- 짧은 메트로배니아 사례(분량 1~3시간 작품의 지역 수·능력 수)
- 실외에서 건물·성 안으로 들어가는 전환을 다룬 작품별 사례(직접 플레이 영상 확인)
- 마을형 거점 사례(NPC·상점·쉼터 배치)

## 출처

조사 한계: Mark Brown의 Boss Keys 할로우 나이트·다크 소울 편 대본과 PC Gamer 인터뷰 본문은 접근이 막혀 검색 결과 요약만 썼다. 기사 대부분은 개인 분석·의견글이다.

- **Boss Keys 검색 요약:** [The World Design of Hollow Knight](https://amara.org/subtitles/1YBjcP2T6VPf/en/1/download/The%20World%20Design%20of%20Hollow%20Knight%20%20Boss%20Keys.en.txt) · [Why You Didn't Get Lost in Metroid Dread](https://amara.org/subtitles/Aci4iDbgsAtY/en/1/download/Why%20You%20Didnt%20Get%20Lost%20in%20Metroid%20Dread.en.txt)
- **PC Gamer 검색 요약:** [How to design a great Metroidvania map](https://www.pcgamer.com/how-to-design-a-great-metroidvania-map)
- **Game Developer:** [How the Hollow Knight devs mapped out their Metroidvania](https://gamedeveloper.com/design/how-the-i-hollow-knight-i-devs-mapped-out-their-metroidvania-)
- **Game Informer 검색 요약:** [The Making of Hollow Knight](https://www.gameinformer.com/2018/10/16/the-making-of-hollow-knight)
- **SuperJump:** [Getting Lost (by Design) in Hollow Knight](https://www.superjumpmagazine.com/getting-lost-by-design-in-hollow-knight/)
- **AV Club:** [Hollow Knight's Ingenious Map System](https://www.avclub.com/hollow-knights-ingenious-map-system-ensures-theres)
- **GMTK:** [The World Design of Hollow Knight: Silksong](https://gmtk.substack.com/p/the-world-design-of-hollow-knight)
- **Ludonauta:** [The Hidden Genius Behind Hollow Knight's Terrain Design](https://ludonauta.itch.io/platformer-essentials/devlog/1084669/the-hidden-genius-behind-hollow-knights-terrain-design)
- **Wikipedia:** [Dark Souls (video game)](https://en.wikipedia.org/wiki/Dark_Souls_(video_game))
- **Boyd:** [9 Things We Can Learn About Game Design From Dark Souls](https://gamedeveloper.com/design/9-things-we-can-learn-about-game-design-from-dark-souls)
- **Silber:** [On the Design of Dark Souls](https://gamedeveloper.com/design/on-the-design-of-dark-souls)
- **Bycer 1·2편:** [Cutting Through the Fog of Dark Souls Part One](https://www.gamedeveloper.com/design/cutting-through-the-fog-of-dark-souls-part-one-) · [Part Two](https://www.gamedeveloper.com/design/cutting-through-the-fog-of-dark-souls-part-two-) · [Training Day in the Souls Series](https://www.gamedeveloper.com/design/training-day-in-the-souls-series)
- **TheGamer 검색 요약:** [Dark Souls 1: FromSoftware's Magnum Opus of Interconnected Level Design](https://www.thegamer.com/dark-souls-1-fromsoftwares-magnum-opus-of-interconnected-level-design/)
- **Blasphemous:** [How Blasphemous' level design iterates on classic Metroidvanias](https://gamedeveloper.com/design/how-i-blasphemous-i-level-design-iterates-on-classic-metroidvanias)
- **SotN 분석:** [Economy and Thematic Structure: Symphony of the Night's Level Design](https://www.gamedeveloper.com/design/economy-and-thematic-structure-symphony-of-the-night-s-level-design)
- **ENDER LILIES 인터뷰:** [ENDER LILIES 개발자 인터뷰(일본어, 2쪽)](https://www.gamespark.jp/article/2021/09/05/111615_2.html)
- **Region-Based Narrative:** [Region-Based Narrative](https://gamedeveloper.com/design/region-based-narrative)
- **World Design 발췌:** [Book Excerpt: World Design for 2D Action-Adventures](https://gamedeveloper.com/design/book-excerpt-world-design-for-2d-action-adventures)
- **Super Metroid 분석:** [The Invisible Hand of Super Metroid](https://www.gamedeveloper.com/design/the-invisible-hand-of-super-metroid)
- **Yacht Club:** [Specter of Torment Level Design Deep Dive 5/5](https://www.yachtclubgames.com/blog/specter-of-torment-level-design-deep-dive-5-of-5)
- **Bycer: Making Sense:** [Making Sense of Metroidvania Game Design](https://www.gamedeveloper.com/design/making-sense-of-metroidvania-game-design)
- **Bycer: Foundation:** [The Foundation of Metroidvania Design](https://www.gamedeveloper.com/design/the-foundation-of-metroidvania-design)
- **Pacing 데브로그:** [The Pacing of Metroidvania Games](https://itch.io/devlog/87273/the-pacing-of-metroidvania-games.amp)
- **Dread 토론:** [Why You Didn't Get Lost in Metroid Dread (Tildes 토론)](https://tildes.net/~games/z02/why_you_didnt_get_lost_in_metroid_dread)
