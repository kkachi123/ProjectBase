# 맵-에셋 매칭 계획

## 목표

[월드 설계서](../World_Design.md)의 맵 19개마다 사용할 배경·타일·소품·입구 에셋을 정한다. 맵별 예시 화면으로 확인한 결과를 월드 설계서의 지역 시트와 에셋 목록에 기록해, 5단계 레벨 제작에서 바로 쓸 수 있게 한다.

## 변경 범위

- `Docs/GameDesign/World_Design.md`: 지역 시트의 배경 에셋 행, 에셋 목록에 맵별 확정 에셋을 기록한다. 마을을 대체안으로 정하면 맵 목록의 해당 맵 역할·배치를 함께 고친다.
- 에셋 Import 설정: 채택한 팩만 아래 밀도 기준에 맞춘다. 확인 결과 Cave Platformer는 PPU 100이다.
- 렌더링 이미지는 작업 세션의 임시 폴더에 두고 사용자에게 전달한다. 프로젝트에는 추가하지 않는다.

## 매칭 기준

- **용도대로만 쓴다:** 에셋은 팩이 만들어진 용도(집, 성 내부, 동굴, 숲 지형 등)로만 쓴다. 다른 팩 조각을 겹치거나 잘라 붙여 없는 구조물(예: 성 벽 + 목조 틀로 만든 집)을 만들지 않는다.
- **텍셀 밀도:** 캐릭터는 밀도 20~25다(Player 25, 몬스터 20). 배경은 밀도 24~32에 맞춘다. 타일 크기가 PPU와 다르면 Grid 셀 크기를 타일 크기 ÷ PPU로 맞춘다.
- **배치 규칙:**
  - 발판·다리·선반 같은 구조물은 기둥·벽·나무·지형에 붙인다. 공중에 뜬 오브젝트를 두지 않는다.
  - 사다리는 아래 바닥과 위 발판을 모두 잇는다.
  - 소품은 구역(생활·거점·외곽·전투)을 먼저 정하고 묶어서 둔다. 화면 끝에 잘린 오브젝트는 맵 경계 바깥까지 이어지는 것만 허용한다.
- **원경 규칙:** 원경은 지형·소품과 같은 팩이나 같은 화풍(채색 방식·명암 단계·채도)의 에셋을 쓴다. 다른 팩을 쓰면 색 보정만으로 맞추지 않고, 예시 화면에서 확인한다.
- **제외 에셋:** FeonY(애니메이션 배경), NovaDevs Skull Garden 타일, Mossy Cavern 타일, WeatherFXFree의 DemoArt. 모두 고해상도 채색이거나 연출용이라 지형과 화풍이 다르다. Mossy Cavern의 BlueWizard 몬스터는 캐릭터 에셋이라 제외하지 않는다.

## 에셋 팩

경로는 `Assets/@tempAssets/1_BackGrounds/` 기준이다. @tempAssets는 `.meta`만 커밋된다.

| 팩 | 경로 | 타일·밀도 | 원래 용도 |
| --- | --- | --- | --- |
| Woods | `karsiori/TileMap/` | 32px, PPU 32 | 숲 지형, 숲 원경(`Backgrounds/`), 덤불·버섯 장식(`Decorations/`) |
| Cainos Village Props | `Cainos/Pixel Art Platformer - Village Props/` | 32px, PPU 32 | 마을 바깥 지형(`TX Tileset Ground`, `TP Ground` 팔레트), 소품 Prefab 124개(우물·좌판·밭·묘비·성상·울타리·사다리·나무 발판·다리·야영지·횃불·Stone of Recall 등) |
| Cainos Interactive Pixel Water | `Cainos/Interactive Pixel Water/` | Cainos와 같음 | 물·독·산·용암 웅덩이 |
| Medieval FREE | `Medieval_pixel_art_asset_FREE/` | 48px, PPU 48. 2배로 써야 밀도 24 | 반목조 집 외벽·박공지붕·돌 바닥(`Medieval_tiles_free2`), 아치 문·레버·사다리·횃불(`Medieval_props_free`) |
| Pixel2DCastle | `Pixel2DCastleTileset/Sprites/Sliced/` | 16px, PPU 32, Grid 셀 0.5 | 성 내부·외벽(`walls`, `walls_far`, `walls_side_top`), 바닥(`ground`, `terrain`), 소품(`environment`, `env_objects`), 목조 구조(`wood_env`), 산맥 원경(`background`) |
| Cave Platformer | `Cave Platformer Tileset/Enviroment sprite sheets/` | 16px, PPU 100 → 32로 변경 필요 | 동굴 지형(`cave_tileset`), 동굴 원경(`parallax_*`, `bg_cave_*`), 동굴 소품(`objects_*`), 나무 줄기(`trees-trunk-*`) |
| Free Pixel Art Forest | `Free Pixel Art Forest/PNG/Background layers/` | 확인 필요 | 숲 원경 레이어 12장 |
| WeatherFXFree | `WeatherFXFree/Resources/` | 셰이더 | 비·눈·안개 효과 |

## 맵별 매칭

원안은 월드 설계서의 현재 설계다. 대체안은 원안이 예시 화면에서 어울리지 않을 때 쓰는 추천안이다. 대체안도 게임 구조(락·보상·체크포인트·연결)는 원안과 같게 유지한다.

### 숲

원안을 그대로 쓴다. 지형·원경은 Woods다.

| 맵 | 지형·원경 | 소품·입구 | 확인할 점 |
| --- | --- | --- | --- |
| F1 입구 야영지 | Woods | Cainos 야영지(Campfire, Log Bench, Wood Logs, Stall), CP는 Cainos Stone of Recall | 맵 끝을 막는 나무·바위가 Woods 장식으로 충분한지 |
| F2 밝은 숲 | Woods | Woods 장식, 떨어지는 통나무 발판은 Cainos Wood Log | 금 간 벽이 Woods 지형과 어울리는지 |
| F3 깊은 숲 | Woods(어둡게), 세로 통로는 Cave Platformer `trees-trunk-*` | 쉼터는 Cainos Campfire | 거대한 나무 줄기 표현 |
| FT 나무 위 길 | Woods 원경, 발판은 Cainos Platform·Wooden Bridge | 발판은 나무 줄기에 붙인다 | 공중 발판의 지지 구조 |
| F4 고블린 야영지 | Woods | Cainos Barricade·Fence·Weapon Rack·Archery Target·Ladder·Platform으로 망루, Medieval 레버를 2배로 | 망루가 Cainos 조각만으로 서는지 |
| F5 숲 속 사당 | 실내: Pixel2DCastle `walls`·`ground` | 입구는 숲 테마(Cainos Statue·Torch와 돌 입구) | 사당 실내가 성과 구분되는지 |
| F6 보스 공터 | Woods | 기존 맵 유지 | 없음 |

### 사제들의 마을

| 맵 | 원안 | 추천 대체안 |
| --- | --- | --- |
| V1 광장 | 집으로 둘러싼 광장. 집 외관은 Medieval 반목조 집(2배). 바닥·소품은 Cainos(우물, 좌판, 가로등, Stone of Recall) | 숲 가장자리 변두리 공터. Cainos 지형·소품만 쓰고 구역을 생활(우물·좌판)·거점(CP·사제)·외곽(밭·허수아비)으로 나눈다 |
| V2 예배당 | 실내. Pixel2DCastle `walls`·`env_objects` | 원안과 같다. 입구는 V1 끝의 돌벽 아랫부분과 문 |
| V3 빈집 거리 | 집 문 여러 개와 지붕 위 경로. Medieval 집 외벽·지붕(2배), 문은 Medieval 아치 문 | 변두리 숲길. Woods 지형 + Cainos 나무 발판·사다리·다리로 높은 길(벽 타기 선택 락). 집 문 대신 동굴 입구 |
| V4 빈집 실내 | Medieval 실내 벽·바닥(2배) | Cave Platformer 작은 동굴 3~4개. 부서지는 벽 뒤 숨은 방 |
| V5 종탑 | 실내 등반은 Pixel2DCastle. 바깥벽을 타고 Medieval 지붕길로 광장 귀환 | 실내 등반은 같다. 꼭대기에서 나와 Cainos 나무 발판길로 공터에 귀환 |
| V6 묘지 | Cainos Gravestone·Statue·Fence + Cainos 지형 | 원안과 같다 |
| V7 납골당·보스 | Pixel2DCastle 실내 + Cave Platformer 지하 | 원안과 같다 |

- **원안 확인 순서:** V3 빈집 거리 예시를 먼저 만든다. Medieval은 화풍(평면 채색, 보라·적색 팔레트)과 2배 Grid가 Cainos와 다르다. 이 맵이 어울리지 않으면 V1·V3·V4·V5를 대체안으로 바꾼다.
- **원경:** 원안·대체안 모두 정해지지 않았다. Woods 원경은 Cainos와 화풍이 달라 쓰지 않는다. 후보는 Pixel2DCastle `background`(산맥), Free Pixel Art Forest 레이어, 하늘 그라데이션 + WeatherFX 안개다. 각 후보를 V1에서 비교한다.
- **대체안을 쓸 때:** 마을이 숲과 분위기가 겹친다. 원경·조명 색(마을은 따뜻한 저녁빛, 숲은 청록 그늘)과 Cainos 소품으로 구분한다.

### 성

원안을 그대로 쓴다. 모든 맵은 Pixel2DCastle(밀도 32, Grid 셀 0.5)이다.

| 맵 | 지형·원경 | 확인할 점 |
| --- | --- | --- |
| C1 성문 다리 | `walls`·`terrain`, 원경은 `background` + 숲·마을 원경 | 지나온 지역 원경을 무엇으로 보여 줄지 |
| C2 성벽 | `walls`·`walls_side_top`, 원경 `walls_far`·`background` | 벽 타기 벽면이 시각적으로 구분되는지 |
| C3 내부 홀·회랑 | `walls`·`ground`·`env_objects`·`wood_env`, 도개교는 `wood_env` | 끊긴 회랑 표현 |
| C4 탑 | `walls`·`walls_side_top` | 세로 4화면 반복감 |
| C5 꼭대기 | `walls`·`terrain`, 원경 `background` | 보스 전투 구역 가독성 |

## 핵심 단계

- [ ] Import 설정: Cave Platformer 환경 시트를 PPU 32로 바꾼다. Medieval은 쓰기로 정한 뒤에만 PPU 48 → 24로 바꾼다(밀도 24, 타일 1칸 = 2유닛). 원안 예시 화면에서는 Import를 바꾸지 않고 Scale 2로 배치한다. 바꾸기 전에 프로젝트 Scene·Prefab이 참조하지 않는지 확인한다.
- [ ] 예시 화면 제작: 맵 하나씩 게임 카메라(Orthographic 5, 1920×1080)로 렌더링하고 사용자에게 보여 준다. 순서는 V1(원경 후보 비교) → V3 원안 → 마을 나머지 → 숲 → 성이다. 한 장씩 승인받은 뒤 다음 맵으로 넘어간다.
- [ ] 마을 방향 결정: V3 원안 결과로 원안 또는 대체안을 사용자가 정한다.
- [ ] 기록: 월드 설계서의 지역 시트 배경 에셋 행과 에셋 목록에 맵별 확정 에셋을 쓴다. 대체안이면 맵 목록의 V1·V3·V4·V5 역할·배치도 고친다. 이 계획서는 삭제한다.

**렌더링 방법:**
- Unity CLI eval로 Preview Scene(`EditorSceneManager.OpenPreviewScene`·`NewPreviewScene`)을 열어 조립한다. 카메라의 `scene`을 Preview Scene으로 두고 RenderTexture로 PNG를 저장한다.
- Player(`Assets/Prefabs/Agent/Player/Player.prefab`)와 해당 맵의 몬스터를 Collider 아랫면이 지면에 닿게 세워 크기를 비교한다.
- 프로젝트 Scene은 열거나 저장하지 않는다.

## 검증 기준

- 각 예시 화면에서 캐릭터와 배경의 픽셀 크기 차이가 눈에 띄지 않는다.
- 공중에 뜬 구조물과 잘린 오브젝트가 없다. 사다리와 발판이 지형에 이어진다.
- 원경과 지형·소품의 화풍이 한 화면 안에서 어긋나지 않는다.
- 지역마다 원경·조명 색으로 숲·마을·성이 구분된다.
- 모든 맵에 확정 에셋이 기록되고, 맵의 락·보상·체크포인트·연결이 월드 설계서와 같다.
- `python Tools/check_doc_links.py`가 통과한다.
