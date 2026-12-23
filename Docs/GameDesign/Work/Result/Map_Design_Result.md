# 맵 디자인 결과

## 작업 의도

2차 완성본의 맵 19개를 만들기 전에 맵마다 배치와 그림을 확정하고, 레벨 제작에서 바로 쓸 부품을 준비했다. 확정한 규칙과 맵별 경로는 [월드 설계서 맵 디자인](../../World_Design.md#맵-디자인), 배치도·디자인·게임 화면은 [맵 시각 디자인](../../../Portfolio/ProjectRE/Map_Visual_Design.md)에 있다.

## 작업 전후

작업 기간은 2026-12-18 ~ 2026-12-22, 기준 커밋은 `d009d9455` ~ `4bfb9ffe1`이다.

| 범위 | 변경 전 | 변경 후 |
| --- | --- | --- |
| 맵 그림 | 지역마다 에셋 팩 후보만 있었다(Woods, Medieval, Skull Garden, Pixel2DCastle). | 세 지역 모두 pixelcore로 직접 만든 그림을 쓴다. |
| 맵 배치 | 맵별 역할과 크기만 있었다. | 맵마다 경로·단차·Dash 거리·보상 위치를 정했다. |
| 확인 방법 | 없었다. | 맵마다 걸어 다닐 수 있는 디자인 확인용 Scene이 있다. |

**직접 만들기로 한 이유:** 마을은 에셋 팩의 집이 원경·소품과 화풍이 맞지 않았다. 숲(F2)과 성(C1)은 같은 배치를 에셋판과 pixelcore판으로 만들어 비교했다. 에셋판은 빠르지만 이어지는 마을과 화풍이 다르고, 가시덤불·금 간 벽·기사 석상처럼 필요한 그림이 없었다.

### 구성

| 구성 | 위치 | 내용 |
| --- | --- | --- |
| 부품 Sprite | `Assets/Art/Map/FixedMap/`의 `Forest/`, `Village/`, `Castle/` | 지형 덩어리·건물·소품·기믹 오브젝트. 애니메이션은 각 폴더의 `Animations/` |
| 원경 | `Assets/Art/Map/FixedMap/Backgrounds/{지역}/` | 패럴랙스 레이어 |
| 지형 | `Assets/Art/Map/FixedMap/Terrain/` | `Forest_Ground`, `Village_Ground`·`Village_Plaza`와 저녁(`Dusk`)·밤(`Night`) 판 |
| 움직이는 소품 | `Assets/Prefabs/Map/Environment/` | 불·등불·안개·나뭇잎 등 여러 맵에 놓는 Prefab |
| 전용 Prefab | `Prefabs/Map/FixedMap/WindFeatherPickup`, `Prefabs/Trap/SpikeHead/Castle_SpikeHead` | 기존 `AbilityPickup`, `SpikeHead`에서 그림과 크기만 바꿨다 |
| 원본 | `E:\Unity\Project\PixelcoreWork\ProjectBase\` | 그림을 다시 만드는 코드와 결정 기록. 규칙은 [공통 제작 규칙](../../../../../PixelcoreWork/README.md) |

## 맵별 Scene과 부품

Scene은 게임 맵으로 바꿔 `Assets/Scenes/Build/Maps/`에 있고 Build Settings에 등록했다. 시험용 오브젝트 가운데 `TEMP_*`와 Dash 상자는 벽 점프를 만들 때 지운다.

| Scene | 상태 전환 오브젝트 | 시험용 오브젝트 | 부품 이름 |
| --- | --- | --- | --- |
| `Forest_F1` | — | — | `Forest_*` |
| `Forest_F2` | `State_Closed`(부서지는 벽) | — | `Forest_*`, 원경 `Forest_Morning_*` |
| `Forest_F3` | — | — | `Forest_Deep*` |
| `Forest_FT` | — | — | `Forest_Treetop*`, `Forest_HollowTree*`, `Forest_Bough*` |
| `Forest_F4` | — (문이 열린 상태) | — | `Forest_Camp*`, `Forest_WindShrineFront` |
| `Forest_F5` | — | — | `Forest_Shrine*` |
| `Forest_F6` | `State_Fight`, `State_Won` | — (보스는 그림) | `Forest_Burnt*`, `Forest_Cave*`, `Forest_RootBarrier*` |
| `Village_V1` | — | — | `Village_*` |
| `Village_V2` | `State_FirstVisit`, `State_After` | `TEMP_ChapelDoorOpen_UntilWallJump`(열린 뒷문 그림) | `Village_Chapel*` |
| `Village_V3` | — | — | `Village_*`, 원경 `Village_Dusk_*` |
| `Village_V4` | `State_Closed`(부서지는 벽) | — | `Village_HouseIn*` |
| `Village_V5` | — | `TEMP_ShaftStep` | `Village_Tower*`, `Village_LooseBoard*` |
| `Village_V6` | — | `DashPickup`(입구의 상자) | `Village_*`, 원경 `Village_Night_*` |
| `Village_V7` | `State_BarsClosed`, `Crypt_Ritual`의 `Ended` | — | `Village_Crypt*` |
| `Castle_C1` | — | `TEMP_*` | `Castle_*`, 원경 `Castle_Gate_*` |
| `Castle_C2` | — | `TEMP_*`, `DashPickup_ForTest` | `Castle_*`, 원경 `Castle_Wall_*` |
| `Castle_C3` | — (도개교가 내려온 상태) | `TEMP_*`, `DashPickup_ForTest` | `Castle_*`, 원경 `Castle_Hall_*` |
| `Castle_C4` | — | `TEMP_*`, `DashPickup_ForTest` | `Castle_*`, 원경 `Castle_Tower_*` |
| `Castle_C5` | `Phase1_ThroneHall`, `Phase2_Storm`(하나만 켠다) | — | `Castle_*`, 원경 `Castle_Throne_*` |

- **이어진 맵:** 가장자리는 `EdgeExit_To_*`, 문은 `Doorway_To_*`로 월드 연결도대로 이어져 있다. 지름길 3곳은 레버와 함께 연결한다.
- **F4 문을 닫힌 상태로 쓸 때:** `Palisade/Gate_Open`과 `GateRope`를 3유닛 내리고 밧줄 길이를 5.28125로 바꾼다.
- **F6 동굴 입구:** `Forest_CaveToVillage`를 쓴다. 먼저 만든 `Forest_CaveEntrance`는 쓰지 않는다.
- **떨어지는 발판:** `FallingPlatform` Prefab에 그림과 크기만 바꾸고 `PlatformEffector2D`를 더했다. 막힌 발판으로 두면 아래에서 건너뛸 때 머리가 걸린다.
- **F3 밝기:** `Forest_Deep*` 부품은 높이에 따른 어둠이 그림에 들어 있다. F1·F2 부품과 타일은 Renderer·Tilemap 색으로 어둡게 한다.

## 검증 결과

- 맵마다 Play로 입구에서 끝까지 걷기, 카메라 범위, 충돌, 움직임을 확인했다. 벽 점프 구간은 노란 임시 발판으로 대신 올랐거나 확인하지 못했다.
- F4·F5·C2·C3·C4의 틈은 점프만으로는 건널 수 없고 점프와 Dash로 건너지는 것을 확인했다. V6의 틈은 Dash로 건너지는 것을 확인했다.
- 디테일을 보강한 V1~V7은 그림을 바꾼 뒤 서는 높이와 등불 위치를 다시 확인했다.

## 남은 확인

| 확인할 것 | 시기 |
| --- | --- |
| 벽 점프 구간 오르기: F1 나무 속, F3 나무 꼭대기, FT 속 빈 나무, V3 골목, V5 통로, C1~C4 | 2단계 벽 점프 구현 뒤 |
| C4 마지막 벽에서 Dash로 건너는 거리, C5 양쪽 벽에 붙는 높이 | 2단계 벽 점프 구현 뒤 |
| 레버·문·도개교, 부서지는 벽, 무너지는 바닥, 화살 발사 | 2단계 기능 구현 뒤 |
| 체크포인트, 맵 이동, 적과 보상 배치, 원경 패럴랙스 속도 | 2단계 게임 맵 전환, 5단계 |
| F6 불덩이 경고와 V7·C5의 보스 공격이 배경에서 잘 보이는지 | 보스 배치 뒤 |
| F6 장벽·등불, V7 초록 불을 보스 처치와 연결, C5 페이즈 전환 | 2단계 진행 연결, 6단계 |
