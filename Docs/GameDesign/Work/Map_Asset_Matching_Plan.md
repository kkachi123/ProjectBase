# 맵-에셋 매칭 계획

## 목표

[월드 설계서](../World_Design.md)의 맵 19개마다 사용할 배경·타일·소품·입구 에셋을 정한다. 맵별 예시 화면으로 확인한 결과를 월드 설계서의 지역 시트와 에셋 목록에 기록하고, 확정한 원경 레이어와 지역 지형 RuleTile을 프로젝트 에셋으로 준비해 5단계 레벨 제작에서 바로 쓸 수 있게 한다. 맵 Scene 배치는 2단계 기믹을 완성한 뒤 5단계에서 한다.

## 변경 범위

- `Docs/GameDesign/World_Design.md`: 지역 시트의 배경 에셋 행, 에셋 목록에 맵별 확정 에셋을 기록한다. 마을 배경 에셋(Medieval 팩, Skull Garden)과 숲 배경 에셋(Woods)을 pixelcore 직접 제작으로 바꾼다.
- 에셋 Import 설정: 채택한 팩만 아래 밀도 기준에 맞춘다.
- `Assets/Art/Map/FixedMap/Backgrounds/`(신규): 확정한 원경 레이어. pixelcore로 만든 원경은 프로젝트 밖 작업 폴더(`E:\Unity\Project\PixelcoreWork`)에서 만들어 PNG만 복사한다.
- `Assets/Art/Map/FixedMap/Village/`(신규): pixelcore로 만든 마을 집·소품 Sprite. 원본은 `PixelcoreWork`에서 만들고 PNG만 복사한다.
- `Assets/Art/Map/FixedMap/Forest/`(신규): pixelcore로 만든 숲 나무·덤불·소품 Sprite. 만드는 방식은 마을과 같다.
- `Assets/Art/Map/FixedMap/Castle/`(신규): pixelcore로 만든 성 벽·문·석상·소품 Sprite. 만드는 방식은 마을과 같다.
- `Assets/Art/Map/FixedMap/Terrain/`: 지역 지형의 표시용 RuleTile(숲과 마을은 pixelcore로 만든 타일).
- 예시 화면 렌더링 이미지는 작업 세션의 임시 폴더에 두고 사용자에게 전달한다. 프로젝트에는 추가하지 않는다.

## 매칭 기준

- **용도대로만 쓴다:** 에셋은 팩이 만들어진 용도(집, 성 내부, 동굴, 숲 지형 등)로만 쓴다. 다른 팩 조각을 겹치거나 잘라 붙여 없는 구조물(예: 성 벽 + 목조 틀로 만든 집)을 만들지 않는다.
- **텍셀 밀도:** 캐릭터는 밀도 20~25다(Player 25, 몬스터 20). 배경은 밀도 24~32에 맞춘다. 타일 크기가 PPU와 다르면 Grid 셀 크기를 타일 크기 ÷ PPU로 맞춘다.
- **배치 규칙:**
  - 발판·다리·선반 같은 구조물은 기둥·벽·나무·지형에 붙인다. 공중에 뜬 오브젝트를 두지 않는다.
  - 사다리는 아래 바닥과 위 발판을 모두 잇는다.
  - 소품은 구역(생활·거점·외곽·전투)을 먼저 정하고 묶어서 둔다. 화면 끝에 잘린 오브젝트는 맵 경계 바깥까지 이어지는 것만 허용한다.
- **원경 규칙:** 원경은 지형·소품과 같은 팩이나 같은 화풍(채색 방식·명암 단계·채도)의 에셋을 쓴다. 다른 팩을 쓰면 색 보정만으로 맞추지 않고, 예시 화면에서 확인한다. 원경 레이어는 [맵 Scene 제작 Guide](../../Map/Fixed_Map/ProjectSkill/Fixed_Map_Scene_Creation_Guide.md#6-숲-배경) 6절처럼 배율 4/3으로 높이 12유닛을 덮고 가로로 이음매 없이 반복돼야 한다.
- **pixelcore 원경:** 맞는 원경 에셋이 없을 때 pixelcore로 만든다. 원경 없이 렌더링한 해당 지역 예시 화면을 스타일 기준 이미지로 넣는다. 출력은 512×288(PPU 32, Point, 무압축, Mesh Type `Full Rect`)이고, 레이어별로 하늘을 투명하게 자르고 가로 반복 처리한다(`PixelcoreWork/Tools/export-tiling-layers.sh`).
- **pixelcore 마을:** 마을은 에셋 팩을 쓰지 않고 pixelcore로 원경·지형·집·소품을 모두 직접 만든다. 맵 전체 디자인을 한 장으로 먼저 그려 확인하고, 같은 장면 설정(팔레트·조명)에서 원경 레이어와 집·소품 Sprite를 나눠 뽑는다. 집·소품은 밀도 32(PPU 32)로 그리고 바닥 중앙을 기준점으로 둔다. 빛(저녁빛·창 불빛·등불)은 그림에 굽고, 광장은 따뜻하게, 외곽·묘지는 차갑게 지역별로 굽는다. 6px 이하의 작은 디테일은 뭉개지므로 상자·자루·간판처럼 큰 형태로 디자인한다.
- **pixelcore 숲:** 숲도 마을과 같은 방식으로 모두 직접 만든다. 흙·잔디·나무·덤불·풀·버섯은 숲 공용 부품으로 한 번만 만들어 모든 숲 맵에서 쓰고, 맵마다 새로 그리는 것은 망루·사당처럼 그 맵에만 있는 특징물로 줄인다. 캐릭터 바로 뒤의 덤불은 무늬 없이 어두운 단색과 밝은 윗선만 두어 캐릭터가 잘 보이게 한다.
- **pixelcore 성:** 성도 모두 직접 만든다. 돌·아치·쇠창살·깃발·석상은 공용 그리기 코드(`PixelcoreWork/Tools/castle_kit.py`)로 그려 모든 성 맵에서 쓴다.
- **디테일 기준:** 모든 맵의 그림은 숲 맵(F1~F6) 수준에 맞춘다. 돌·기와·널빤지는 하나마다 밝은 면과 그늘진 면을 두고, 석상·문처럼 큰 물건은 무늬만 넣지 않고 형태를 나눠 그린다. 캐릭터 바로 뒤의 벽은 밟는 지형보다 차분하게 그린다. F2·F3 게임 화면과 나란히 놓고 확인한다. 마을 맵은 공용 그리기 코드(`PixelcoreWork/Tools/rich_kit.py`)로 그린다.
- **Cainos 소품:** 쓰지 않는다. 숲에서만 쓸 예정이었지만 숲을 pixelcore로 만들기로 했다.
- **제외 에셋:** Medieval FREE(평면 채색·원색 팔레트라 다른 에셋과 화풍이 맞지 않는다), FeonY(애니메이션 배경), NovaDevs Skull Garden 타일, Mossy Cavern 타일, WeatherFXFree의 DemoArt. 모두 고해상도 채색이거나 연출용이라 지형과 화풍이 다르다. Mossy Cavern의 BlueWizard 몬스터는 캐릭터 에셋이라 제외하지 않는다.

## 에셋 팩

경로는 `Assets/@tempAssets/1_BackGrounds/` 기준이다. @tempAssets는 `.meta`만 커밋된다.

| 팩 | 경로 | 타일·밀도 | 원래 용도 |
| --- | --- | --- | --- |
| Woods | `karsiori/TileMap/` | 32px, PPU 32 | 숲 지형, 숲 원경(`Backgrounds/`), 덤불·버섯 장식(`Decorations/`) |
| Cainos Village Props | `Cainos/Pixel Art Platformer - Village Props/` | 32px, PPU 32 | 마을 바깥 지형(`TX Tileset Ground`, `TP Ground` 팔레트), 소품 Prefab 124개(우물·좌판·밭·묘비·성상·울타리·사다리·나무 발판·다리·야영지·횃불·Stone of Recall 등) |
| Cainos Interactive Pixel Water | `Cainos/Interactive Pixel Water/` | Cainos와 같음 | 물·독·산·용암 웅덩이 |
| Medieval FREE | `Medieval_pixel_art_asset_FREE/` | 48px, PPU 48. 2배로 써야 밀도 24 | 반목조 집 외벽·박공지붕·돌 바닥(`Medieval_tiles_free2`), 아치 문·레버·사다리·횃불(`Medieval_props_free`) |
| Pixel2DCastle | `Pixel2DCastleTileset/Sprites/Sliced/` | 16px, PPU 32, Grid 셀 0.5. 산맥 원경 `background`는 480×240이라 배율 4/3에서 높이 10유닛, 밀도 24 | 성 내부·외벽(`walls`, `walls_far`, `walls_side_top`), 바닥(`ground`, `terrain`), 소품(`environment`, `env_objects`), 목조 구조(`wood_env`), 산맥 원경(`background`) |
| Cave Platformer | `Cave Platformer Tileset/Enviroment sprite sheets/` | 16px, PPU 100 → 32로 변경 필요. 체크포인트·상자·큰 나무 랜드마크에 쓰는 `objects_fountain_animated`, `objects_misc_animated`, `trees-trunk-dark`는 이미 PPU 32 | 동굴 지형(`cave_tileset`), 동굴 원경(`parallax_*`, `bg_cave_*`), 동굴 소품(`objects_*`), 나무 줄기(`trees-trunk-*`) |
| Free Pixel Art Forest | `Free Pixel Art Forest/PNG/Background layers/` | 928×793, PPU 100. 높이 12유닛에 맞추면 밀도 약 66이라 배경 밀도 기준에 맞지 않는다 | 숲 원경 레이어 12장 |
| WeatherFXFree | `WeatherFXFree/Resources/` | 셰이더 | 비·눈·안개 효과 |

## 맵별 매칭

원안은 월드 설계서의 현재 설계다. 대체안은 원안이 예시 화면에서 어울리지 않을 때 쓰는 추천안이다. 대체안도 게임 구조(락·보상·체크포인트·연결)는 원안과 같게 유지한다.

### 숲

숲은 모두 pixelcore로 직접 만든다. F2를 같은 배치로 Woods·Cainos 에셋판과 pixelcore판으로 만들어 비교했다. 에셋판은 캐릭터가 잘 보이고 만들기 빠르지만, 바로 이어지는 마을과 화풍이 다르고 가시덤불·금 간 벽에 맞는 그림이 없다. 게임 구조(락·보상·체크포인트·연결)는 월드 설계서와 같게 유지한다.

| 맵 | 새로 그릴 특징물 | 확인할 점 |
| --- | --- | --- |
| F1 입구 야영지 | 야영지(모닥불, 통나무 의자, 천막), 체크포인트, 거대한 나무 줄기 | 맵 왼쪽 끝을 막는 나무·바위가 벽으로 읽히는지 |
| F2 밝은 숲 | 밧줄에 매단 떨어지는 통나무, 버섯 발판, 부서지는 벽, 먼 성 | 캐릭터가 풀숲 앞에서 잘 보이는지 |
| F3 깊은 숲 | 어두운 숲 색, 거대한 나무 안의 세로 통로, 쉼터 | 거대한 나무 줄기 표현, 어두운 색에서의 가독성 |
| FT 나무 위 길 | 나뭇가지 길, 줄기에 붙은 발판, 밧줄 다리 | 발판의 지지 구조 |
| F4 고블린 야영지 | 망루, 목책과 목책 문, 레버, 화살 함정 | 망루가 싸울 수 있는 구조로 읽히는지 |
| F5 숲 속 사당 | 사당 실내와 입구, 체크포인트, Dash 획득물 | 사당 실내가 성·예배당과 구분되는지 |
| F6 보스 공터 | 마을로 이어지는 동굴 입구, 공터를 둘러싼 불탄 나무 | 기존 보스 전투 구역을 그대로 쓰는지 |

- **공용 신호:** 가시(붉은 줄기와 끝이 붉은 뼈색), 부서지는 벽(밝은 돌, 굵은 금, 새는 빛), 떨어지는 발판(붉은 끈), 벽 점프 벽은 마을과 같은 모양을 쓴다. 첫 지역인 숲에서 먼저 가르친다.
- **색 흐름:** F1·F2는 아침빛 초록이고, F3부터 어두워져 F6이 가장 어둡다. F2 오른쪽 끝의 나무를 더 어둡고 빽빽하게 그려 F3을 예고한다.
- **F1 경로:** 모닥불 옆에서 시작 → 체크포인트 → 거대한 나무의 뿌리 아치 → 개울 → F2. 나무 속 빈 통로는 벽 점프로 FT에 오르는 길이고, 마을 문과 고블린 문은 나중에 열리는 지름길이다.
- **숲의 움직임:** 모닥불·개울·고블린 문의 천은 프레임 애니메이션, 풀·갈대·덩굴은 흔들림 셰이더, 나뭇잎·빛 먼지·연기·불티는 파티클을 쓴다. 나무 줄기와 먼 배경은 움직이지 않는다.
- **F2 경로:** 입구 → 첫 Goblin → 10유닛 구덩이를 통나무 두 개로 건너기 → 버섯 발판을 밟고 언덕 위 → 내려가 F3. 부서지는 벽은 언덕 아래쪽에 있고 그 뒤가 숨은 방이다.
- **F3 경로:** 왼쪽 위 입구 → 거대한 나무 속을 지나 오른쪽 가지 → 선반 버섯·큰 버섯을 밟고 내려가기 → 나무 속 쉼터(체크포인트) → 왼쪽 발판 두 개 → 뿌리 아치 아래 숲 바닥 → F4. 단차가 모두 2.4유닛 이하라 되돌아 올라갈 수 있다. 쉼터 위의 빈 통로는 벽 점프로 나무 꼭대기(보상, FT 연결)에 오르는 길이다.
- **F3 밝기:** 부품은 낮 색으로 그리고 높이에 따라 어둡게 한다. 위는 F2와 비슷하고 바닥이 가장 어둡다. 가시·등불·빛나는 버섯·체크포인트·보상은 어둡게 하지 않아 어두운 곳에서도 보인다.
- **FT 경로:** F1 거대한 나무의 통로로 올라와 부러진 꼭대기에서 시작 → 가지와 버섯 → 밧줄 다리 → 속 빈 나무 → 떨어지는 통나무 두 개 → F3 위층 가지. 떨어지면 낮은 가지가 받아 주고, 왼쪽 버섯이나 속 빈 나무의 통로(벽 점프)로 다시 오른다. 낮은 가지의 오른쪽 끝에 보상이 있다.
- **F4 경로:** 왼쪽 입구 → 첫 망루에 올라 레버를 당기기 → 목책 문 → 안쪽 마당(모닥불, F1 지름길) → 두 번째 망루 → 사당 앞 언덕 → 사당에서 Dash를 얻고 9유닛 틈을 건너 F6. 틈에 떨어지면 왼쪽 선반을 밟고 사당 앞으로 되돌아온다. 레버와 문은 밧줄로 이어 관계를 보여 준다.
- **F4 밝기:** F3 숲 바닥보다 조금 어둡고 모닥불과 횃불 주변만 밝다. 함정·불·레버·밧줄은 어둡게 하지 않는다.
- **F5 경로:** 28×15유닛 실내. 왼쪽 문 → 체크포인트 → 얕은 물이 고인 바닥으로 내려가 돌 선반으로 제단에 오르기 → 금빛 깃털에서 Dash 획득 → 폭 9유닛 틈을 Dash로 건너 문으로 나가기. 왼쪽 벽은 높이 5유닛이라 다시 오를 수 없고, 떨어지면 선반으로 다시 오른다. F4의 가시 틈과 폭이 같아 먼저 안전하게 연습한다.
- **F5 밝기:** 무너진 지붕에서 드는 햇빛이 가운데를 밝히고 방 양끝은 어둡다. 바람 무늬의 청록빛과 깃털의 금빛은 어둡게 하지 않는다.
- **F6 배치:** 54×12유닛. 왼쪽 턱(F4에서 들어옴) → 고블린의 해골 말뚝 → 불탄 큰 나무 사이의 전투 구역 → 표지판과 동굴 입구(V1). 전투 구역은 `Map_06_BossRoom`의 폭 24유닛 평지, 보스 자리, 카메라를 그대로 쓴다. 원래 좌표에서 X +8, Y +3 옮긴 위치다(X 14~38, 보스 X 28).
- **F6 두 상태:** 전투 중에는 불붙은 뿌리 장벽이 양쪽을 막고, 이긴 뒤에는 장벽이 사라지고 동굴 등불이 켜진다. 주황색은 불과 보스에만 쓰고 전투 구역 뒤에는 낮은 물건만 둔다.

### 사제들의 마을

마을은 모두 pixelcore로 직접 만든다. V1 원경 비교에서 pixelcore 저녁 마을 원경이 가장 맞았고, Medieval 집은 다른 에셋과 화풍이 맞지 않았다. Cainos 소품은 pixelcore 집 앞에서 어울렸지만, 마을의 화풍을 하나로 맞추기 위해 쓰지 않는다. 게임 구조(락·보상·체크포인트·연결)는 월드 설계서와 같게 유지한다.

| 맵 | 디자인 | 확인할 점 |
| --- | --- | --- |
| V1 광장 | 집으로 둘러싼 광장. 저녁 마을 원경(먼 성·지붕선), 반목조 집, 우물·좌판·가로등, 체크포인트, 사제 NPC 자리, 예배당 문, 오른쪽 위 나무 통로와 묘지 문, 왼쪽 위 절벽의 동굴 입구(숲 F6과 연결) | 디자인 한 장과 부품으로 재현한 화면이 같은지 |
| V2 예배당 | 24×10유닛. 마을에 남은 따뜻한 실내. 갈색 돌벽, V1 정면과 같은 둥근 창·붉은 창의 색유리, 긴 의자, 제단, 천으로 가린 대사제 초상, 성으로 나가는 뒷문 | 실내가 성 내부와 구분되는지 |
| V3 빈집 거리 | 72×16유닛. 양 끝(가로등·종탑 등불)만 따뜻하고 가운데는 차가운 거리. 들어가는 빈집 2채(x 40·48), 문이 막힌 집, 무너진 집, 벽 점프 골목, 종탑 문 | 부품으로 재현한 화면이 디자인과 같은지 |
| V4 빈집 실내 | 38×14유닛. V3의 빈집 두 채를 나란히 자른 단면. 왼쪽은 급히 떠난 집(차려진 식탁, 넘어진 의자), 오른쪽은 지붕과 바닥이 뚫린 집. 차가운 저녁빛 사이에서 숨은 방만 촛불로 따뜻하다 | 방마다 구분되는지 |
| V5 종탑 | 18×32유닛. 어두운 종지기 방 → 좁은 창의 무너진 계단 → 하늘이 열린 종루로 갈수록 밝아진다. 황동색은 종과 벽 점프 획득물에만 쓴다 | 세로 3화면 반복감 |
| V6 묘지 | 54×14유닛. 달이 뜬 푸른 밤, 빛은 달과 푸른 등뿐이고 납골당 문 안만 탁한 연두색. 쇠창살 문, 묘비·천사 석상, 석관·묘당·납골당 지붕, 가시밭, 먼 예배당 | 묘지 가시가 배경과 구분되는지 |
| V7 납골당·보스 | 50×24유닛. 문 앞의 푸른 달빛에서 안쪽으로 갈수록 초록빛 돌로 바뀌고, 보스 방 제단에 초록 불이 탄다. 따뜻한 빛은 체크포인트 촛불뿐이다 | 대사제와 공격이 배경에서 잘 보이는지(보스를 만든 뒤) |

- **디자인 순서:** V1 디자인 한 장(3×2화면 = 54×20유닛, 1728×640px)을 먼저 그린다. 배치는 디자인 확인용 초안이고, 실제 레벨 배치는 5단계에서 부품으로 다시 짠다.
- **숲·마을 동굴 통로:** F6 오른쪽 끝과 V1 왼쪽 위 절벽을 동굴로 잇는다. 양쪽 입구는 같은 나무틀·등불·표지판을 써서 한 통로로 읽히게 한다. 나중에 두 입구 사이에 동굴 맵을 넣을 수 있다.
- **성으로 가는 길:** V1 왼쪽 위 언덕길 대신 V2 예배당 뒷문에서 C1로 간다. 성문 조건을 마치면 사제가 뒷문을 열어 준다.
- **먼 성:** 산 능선을 따라 성벽과 탑이 올라가고, 앞쪽 산비탈이 성벽 아래를 가리며, 예배당 뒤에서 시작한 굽은 길이 성문까지 이어진다. 마지막 목적지를 미리 보여 주는 배경이다. V1·V5·F2의 성은 모두 같은 건물이고, 시간은 색과 창문 불빛으로만 나타낸다. 가까이 보이는 맵일수록 자세히 그린다.
- **V2 상태:** 첫 방문에는 제단 촛불이 꺼져 있고 뒷문은 밝은 나무 빗장으로 막혀 있다. 종탑과 납골당을 마치면 촛불이 켜지고, 제단에 콤보 획득물(금빛 검)이 나타나며, 문이 열려 성으로 가는 길이 보인다. 높낮이가 없고 의자·제단은 충돌이 없는 배경이다.
- **V4 경로:** 두 집은 서로 이어지지 않고 V3 거리의 자기 문으로 드나든다. 집마다 바닥 구멍으로 지하실에 내려가며, 왼쪽은 벽 선반, 오른쪽은 돌무더기를 밟고 올라온다. 숨은 방은 오른쪽 지하실의 부서지는 벽으로만 들어간다. 왼쪽 지하실 벽 틈과 부서지는 벽의 금에서 새는 촛불 빛이 힌트다.
- **부서지는 벽 표시:** 주변보다 밝은 돌, 위아래로 이어진 굵은 금, 금 사이의 빛으로 표시한다. 부서지지 않는 벽의 금은 가늘고 어둡게 그린다.
- **능력 획득물 색:** 금빛은 종과 능력 획득물(V5 벽 점프, V2 콤보)에만 쓴다.
- **V3 경로:** 기본 길은 집 앞 거리로 종탑까지다. 지붕은 종탑에서 벽 점프를 얻은 뒤 골목으로 올라가 보상을 얻는 선택 경로이며, 종탑에서 광장으로 돌아오는 지붕길은 만들지 않는다.
- **벽 점프 벽 표시:** 회벽이 벗겨져 드러난 큰 모서리 돌로 표시하고 다른 맵에서도 같은 모양을 쓴다. 돌은 땅에서 3유닛 위부터 시작해 그 아래로 지나갈 수 있다. 충돌은 `PlatformEffector2D`로 골목 쪽에서만 막아, 집 앞을 뛰어서 지나갈 때 걸리지 않게 한다.
- **V6 경로:** 기본 길은 땅 위로 납골당 문까지다. 선택 경로는 무너진 석관 → 묘당 지붕 → 납골당 지붕이며, 지붕 사이 틈 9.3유닛은 점프와 공중 Dash를 함께 써야 건넌다. 지붕은 위에서만 밟히는 한쪽 방향 발판(`PlatformEffector2D`)이라 앞을 지나갈 때 걸리지 않는다.
- **V5 경로:** 발판을 번갈아 밟고 꼭대기까지 오른 뒤, 깊이 6유닛 통로로 내려가 벽 점프를 얻고 그 능력으로 빠져나온다. 통로 벽은 V3 골목과 같은 벽 점프 벽이다.
- **V5 발판 표시:** 안전한 발판은 버팀목이 있는 나무 바닥, 떨어지는 발판은 붉은 끈으로 묶은 갈라진 널빤지다. 널빤지가 떨어져도 벽의 받침은 남는다. 두 발판 모두 아래에서 통과하는 한쪽 방향 발판이다. 널빤지를 막힌 발판으로 두면 아래 선반에서 건너뛸 때 머리가 걸린다.
- **종탑 안팎:** V3 종탑 바깥은 V5와 같은 문 아치·좁은 창·종을 쓴다. 바깥은 거리 카메라에 종이 보이도록 실제 비율보다 낮게 그렸다.
- **V7 경로:** 위층을 왼쪽에서 오른쪽으로 지나 내려가면 체크포인트가 있고, 이어서 아래층 보스 방에 들어간다. 이기면 왼쪽 통로로 올라가 입구로 돌아온다. 통로 위 쇠격자는 아래에서만 올라올 수 있는 한쪽 방향 발판이라 보스를 건너뛸 수 없다.
- **V7 상태:** 초록 불은 대사제를 이기면 꺼지고 돌이 푸른색으로 돌아온다. 창살은 교전 중에만 닫히며 기존 `BossArenaBarriers`를 쓴다. 보스 방의 관 두 개는 앞을 걸어 지나갈 수 있는 한쪽 방향 발판이다.
- **마을의 움직임:** 촛불·등불·능력 획득물·새어 나오는 빛·굴뚝 연기·풀·묘지 안개만 움직인다. 굴뚝 연기는 사람이 사는 V1에만, 안개는 V6에만 둔다. 꺼진 가로등·빈집·마른 나무·가구·묘지 가시는 움직이지 않는다.
- **묘지 가시 표시:** 붉은 줄기와 끝이 붉은 밝은 뼈색 가시로 그리고, 이 색은 배경 식물에 쓰지 않는다.
- **원경:** pixelcore 저녁 마을 원경(하늘·산과 먼 성·지붕선과 교회 첨탑·나무선)을 쓴다. 집은 원경에 굽지 않고 별도 Sprite로 둔다.
- **원경 배치:** 원경은 패럴랙스 레이어로 나눈다. `MapParallaxLayer` `_factor`의 시작값(가로, 세로)은 하늘 (0.95, 0.4), 산맥 (0.85, 0.4), 먼 성 (0.6, 0.4), 언덕 (0.7, 0.32), 지붕선 (0.6, 0.25), 나무선 (0.4, 0.12)이다. 성은 동굴에서 나올 때 크게 보이도록 값을 낮췄다. 실제 움직임은 5단계 배치 때 Play Mode에서 확인하고 조정한다.
- **지형:** 흙·잔디·광장 포장은 `Village_Terrain`의 32px 타일(밀도 32, Grid 셀 1)을 쓴다. 절벽 바위는 타일로 자르면 조각이 반복돼 어색하므로 큰 덩어리 Sprite로 둔다.

### 성

성은 모두 pixelcore로 직접 만든다. C1을 같은 배치로 Pixel2DCastle 에셋판과 pixelcore판으로 만들어 비교했다. 에셋판은 캐릭터가 잘 보이고 빠르지만, 바로 이어지는 마을과 화풍이 다르고 기사 석상과 뾰족지붕 탑이 없다. 게임 구조(락·보상·체크포인트·연결)는 월드 설계서와 같게 유지한다.

| 맵 | 특징물 | 확인할 점 |
| --- | --- | --- |
| C1 성문 다리 | 기사 석상이 선 돌다리, 닫힌 성문, 벽 점프 틈, 내려다보이는 숲·마을과 저녁놀 원경 | 부품으로 재현한 화면이 디자인과 같은지 |
| C2 성벽 | 성벽 위 길, 원경의 성 날개와 산 | 벽 점프 벽면이 시각적으로 구분되는지 |
| C3 내부 홀·회랑 | 넓은 홀, 끊긴 회랑, 도개교, C1 성문을 여는 레버 | 끊긴 회랑 표현 |
| C4 탑 | 세로로 긴 탑 내부 | 세로 4화면 반복감 |
| C5 꼭대기 | 막힌 왕좌 홀에서, 벽과 천장이 무너져 하늘이 열린 홀로 | 보스 전투 구역 가독성 |

- **C1 배치:** 40×14유닛. 왼쪽 벼랑길(V2 뒷문에서 들어옴, 체크포인트) → 기사 석상 사이 → 내려앉은 다리 → 성문 앞(적 소수) → 오른쪽 벽 점프 틈을 올라 C2로 간다.
- **C1 성문:** 닫힌 성문은 C3 안쪽의 레버로 열며, 열리면 C3 → C1 지름길이 된다. 쇠창살은 통로와 벽 사이의 별도 Sprite라 위로 올리면 벽 뒤로 숨는다.
- **C1 벽 점프 틈:** 왼쪽 벽은 바닥에서 3유닛 위부터 시작하고 틈 쪽에서만 막는다. 성문 앞을 뛰어다닐 때 걸리지 않는다.
- **C2 배치:** 36×30유닛. C1의 틈으로 올라옴 → 아래 성벽길(Skeleton 기사) → 첫 벽 점프 → 무너진 성벽(폭 9, Dash) → 둘째 벽 점프 → 위 성벽길(화살 함정) → 파란 마법사가 지키는 단 → C3 문. 떨어지면 아래 성벽길에 내려선다.
- **C2 숨은 턱:** 탑에서 위로 오르지 않고 왼쪽 낮은 아치로 나가 내려선다. 아래 성벽길에서는 점프로 닿지 않는다. 보상은 담쟁이가 절반쯤 가린다.
- **C3 배치:** 72×20유닛. 왼쪽 위 C2 문 → 홀 바닥 → 벽 점프로 회랑에 오름 → 끊긴 회랑(폭 9, Dash) → 무너지는 바닥 → 도개교 레버 → 내려온 도개교를 건너 C4로 간다. 회랑 위에는 화염, 홀 바닥에는 톱날이 있다. 오른쪽 위 옆방(폭 9, Dash)에 보상이 있다.
- **C3 지름길:** 홀 왼쪽 끝의 레버로 C1 성문을 연다. 손잡이가 붉은 것은 조작하는 레버다. 도개교는 올라간 그림과 내려온 그림을 따로 두고 상태에 맞게 바꾼다.
- **C4 배치:** 18×40유닛, 네 층. 왼쪽 아래 C3 문(체크포인트) → 오른쪽 벽 점프 → 스파이크 헤드 둘이 매달린 방 → 왼쪽 벽 점프 → 파란 마법사가 지키는 서재 → 오른쪽 벽 점프 → 폭 9(Dash) → 왼쪽 벽 점프 → 벽에서 Dash로 꼭대기 → C5 문. 건너지 못하면 서재 바닥에 내려선다. 보상은 없다.
- **C4 층 구분:** 세로 반복감을 줄이려고 층마다 다른 방(파수 방·쇠사슬 방·서재·무너진 꼭대기)으로 꾸미고, 위로 갈수록 벽을 밝게 하고 하늘을 넓힌다. 푸른 불꽃은 서재에만 쓴다. 오를 수 없는 곳에는 계단처럼 보이는 그림을 두지 않는다.
- **C5 배치:** 42×12유닛. 왼쪽 C4 문 → 체크포인트가 있는 문 방 → 쇠창살 문 → 폭 28 평지의 전투 구역(양쪽 끝에 벽 점프 벽, 가운데 왕좌). 나가는 길은 없고 이기면 엔딩이다.
- **C5 두 페이즈:** 1페이즈는 색유리 창과 왕좌가 있는 막힌 홀, 2페이즈는 뒷벽과 천장이 무너지고 폭풍이 보이는 홀이다. Scene 하나에서 바닥·벽·문 방은 함께 쓰고 배경 묶음만 바꾼다. 2페이즈의 벽 조각은 천장까지 이어 두고, 발판처럼 보이는 잔해는 두지 않는다. 붉은색은 공격 예고용으로 남긴다.

## 핵심 단계

- [x] Import 설정: Cave Platformer의 나머지 환경 시트 24장을 PPU 32로 바꿨다. 프로젝트 Scene·Prefab이 참조하지 않는 것을 확인했다. Medieval은 쓰지 않아 바꾸지 않는다.
- [ ] 예시 화면 제작: 맵 하나씩 게임 카메라(Orthographic 5, 1920×1080)로 렌더링하고 사용자에게 보여 준다. 순서는 V1(원경 후보 비교) → 숲 → 성이다. 마을과 숲은 아래 제작 단계에서 확인한다. 한 장씩 승인받은 뒤 다음 맵으로 넘어간다.
- [x] 마을 방향 결정: V1 원경 후보 비교와 집·소품 시험 결과로 마을 전체를 pixelcore로 직접 만들기로 정했다.
- [x] 마을 V1 제작: 디자인 한 장을 승인받고 부품으로 나눠 미리보기 Scene에서 재현했다. 원경 5장과 먼 성은 `Backgrounds/Village/`, 집·소품·동굴 입구 20개는 `Village/`, 지형 타일은 `Terrain/Village_Terrain.png`, 숲 쪽 동굴 입구는 `Objects/Sprites/Forest_CaveEntrance.png`에 넣었다(모두 `Assets/Art/Map/FixedMap/` 아래).
- [x] V1 디자인 확인용 Scene: `Assets/Scenes/Tests/Village_V1_DesignTest.unity`에 부품을 배치했다. 확인 전용이며 Build Settings에 넣지 않고, 실제 V1은 5단계에서 새로 배치한다.
- [x] V3 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/V3_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/V3_02_Design.png)).
- [x] V3 부품 제작: 집·종탑·소품 20개는 `Village/`, 차가운 저녁 원경 5장은 `Backgrounds/Village/Village_Dusk_*`, 지형은 `Terrain/Village_Dusk_Terrain.png`에 넣었다. 타일 규칙은 V1 RuleTile을 그대로 쓰는 `RuleOverrideTile`(`Village_Dusk_Ground`, `Village_Dusk_Plaza`)로 연결했다.
- [x] V3 디자인 확인용 Scene: `Assets/Scenes/Tests/Village_V3_DesignTest.unity`(Build Settings 미등록). Play로 거리 양 끝 이동, 카메라 범위, 골목 벽 충돌, 지붕 걷기를 확인했다. 벽 점프 능력은 아직 없다.
- [x] 월드 설계서에 V3 결정 반영: 지붕 귀환길 삭제, V3 크기, 능력 이름 "벽 점프" 통일.
- [x] V6 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/V6_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/V6_02_Design.png)).
- [x] V6 부품 제작: 문·울타리·묘비·석상·묘당·납골당·가시 등 21개는 `Village/`, 밤 원경 5장은 `Backgrounds/Village/Village_Night_*`, 지형은 `Terrain/Village_Night_Terrain.png`와 `RuleOverrideTile`(`Village_Night_Ground`, `Village_Night_Plaza`)에 넣었다.
- [x] V6 디자인 확인용 Scene: `Assets/Scenes/Tests/Village_V6_DesignTest.unity`(Build Settings 미등록). Play로 맵 양 끝 이동, 카메라 범위, 지붕 발판, Dash로 틈 건너기를 확인했다. 틈을 시험할 수 있게 입구에 Dash 획득 상자를 두었다. 가시는 모양만 있고 피해는 5단계에서 붙인다.
- [x] V5 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/V5_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/V5_02_Design.png)). V3 종탑 바깥도 같은 디자인으로 고쳤다.
- [x] V5 부품 제작: 벽·발판·통로·종·소품 등 22개는 `Village/`(`Village_Tower*`, `Village_LooseBoard*`), 종루 밖 원경 4장은 `Backgrounds/Village/Village_Tower_*`에 넣었다.
- [x] V5 디자인 확인용 Scene: `Assets/Scenes/Tests/Village_V5_DesignTest.unity`(Build Settings 미등록). Play로 1층부터 꼭대기까지 오르기, 널빤지 낙하와 복구, 통로 출입을 확인했다. 널빤지는 기존 `FallingPlatform` Prefab에 그림·크기만 바꾸고 `PlatformEffector2D`를 더했다. 통로의 노란 발판(`TEMP_ShaftStep`)은 벽 점프 능력이 없는 동안만 쓰는 임시 발판이며, 획득물은 모양만 있다.
- [x] V2 디자인 확정: 배치도와 디자인 두 장(첫 방문·마친 뒤)을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/V2_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/V2_02_Design.png)).
- [x] V2 부품 제작: 벽·껍데기·의자·제단·촛대·벽 촛불·뒷문·획득물 등 15개를 `Village/Village_Chapel*`에 넣었다. `Lit`이 붙은 것과 `DoorOpen`·`Relic`은 마친 뒤 상태용이다.
- [x] V2 디자인 확인용 Scene: `Assets/Scenes/Tests/Village_V2_DesignTest.unity`(Build Settings 미등록). `State_After` 오브젝트를 켜면 마친 뒤 상태가 보인다. Play로 양 끝 이동, 점프, 카메라 범위, 두 상태 화면을 확인했다. 문 이동·콤보 획득·상태 전환 기능은 없다.
- [x] V4 디자인 확정: 배치도와 디자인 두 장(벽을 부수기 전·후)을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/V4_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/V4_02_Design.png)). 들어갈 수 없는 V3 첫 집은 문을 판자로 막은 그림(`Village_HouseEmpty`)으로 바꿨다.
- [x] V4 부품 제작: 벽·껍데기·가구·돌무더기·숨은 방·부서지는 벽 등 18개를 `Village/Village_HouseIn*`에 넣었다. `Cover`는 숨은 방을 가리는 흙, `CrackedWall`은 부서지는 벽, `Reward`는 탐험 보상 자리 표시다.
- [x] V4 디자인 확인용 Scene: `Assets/Scenes/Tests/Village_V4_DesignTest.unity`(Build Settings 미등록). `State_Closed` 오브젝트를 끄면 벽이 부서지고 숨은 방이 보인다. Play로 두 집의 지상층과 지하실 오르내리기, 숨은 방 출입을 확인했다. 벽 부수기·보상 획득·문 이동 기능과 적은 없다.
- [x] V7 디자인 확정: 배치도와 디자인 두 장(의식 중·이긴 뒤)을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/V7_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/V7_02_Design.png)).
- [x] V7 부품 제작: 벽·껍데기·관·창살·발판·촛불 등 18개를 `Village/Village_Crypt*`에 넣었다. `WallGlow`·`PlayGlow`는 초록 불빛, `AfterWall`·`Remains`는 이긴 뒤에 나타나는 그림이다.
- [x] V7 불 애니메이션: `Village/Animations/`의 `Crypt_Ritual`(초록 불과 불빛)과 `Crypt_Candles`(촛불). `Crypt_Ritual`의 `Ended`를 켜면 불이 꺼지고 이긴 뒤 모습이 된다. 보스 처치와의 연결은 보스를 넣을 때 한다.
- [x] V7 디자인 확인용 Scene: `Assets/Scenes/Tests/Village_V7_DesignTest.unity`(Build Settings 미등록). `State_BarsClosed`를 켜면 창살이 닫힌다. Play로 위층부터 보스 방을 지나 입구로 돌아오는 경로, 창살 막힘, 불 꺼짐을 확인했다. 가시 피해·체크포인트·적·보스는 없다.
- [x] 마을 맵 7개(V1~V7) 디자인과 부품 제작을 마쳤다.
- [x] 마을 움직임(V1~V6): 클립은 `Village/Animations/Village_*`, 여러 맵에 놓을 수 있는 `Village_CandleFlame`·`Village_LampGlow`·`Village_ChimneySmoke`·`Village_GoldenSword`(V2)·`Village_SmallBell`(V5) Prefab은 `Assets/Prefabs/Map/Environment/`에 넣었다. 풀과 안개는 숲의 `Sway_Plant` 재질과 `Forest_GroundFog`를 같이 쓴다. 두 획득물은 `Open` Trigger로 사라지며, 능력 획득 연결은 콤보·벽 점프를 구현할 때 한다. 맵마다 Play로 움직임을 확인했다.
- [ ] 체크포인트 룬석과 떨어지는 널빤지의 움직임: 룬석은 기존 체크포인트 표시와 연결해야 하고 널빤지는 `FallingPlatform`을 고쳐야 하므로, 2차 마일스톤의 기능 작업에서 함께 만든다.
- [x] 숲 방향 결정: F2를 에셋판과 pixelcore판으로 비교해 숲 전체를 pixelcore로 직접 만들기로 정했다.
- [x] F2 디자인 확정: 배치도와 디자인 두 장(벽을 부수기 전·후)을 만들었다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/F2_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/F2_02_Design.png)).
- [x] 숲 공용 부품과 F2 부품 제작: 나무·나뭇잎·절벽 돌·풀·버섯·통나무·밧줄·가시·숨은 방 ·햇살 등 46개는 `Forest/`, 아침 원경 6장(`Forest_Morning_*`)과 먼 성은 `Backgrounds/Forest/`, 지형은 `Terrain/Forest_Terrain.png`와 마을 타일 규칙을 그대로 쓰는 `Forest_Ground`에 넣었다. 밧줄과 풀잎 띠(`Forest_GrassBlades`)는 Sprite Renderer의 `Tiled` 크기로 길이를 바꾸고, 햇살(`Forest_LightBeam*`)은 반투명 그림으로 나무 앞에 겹친다.
- [x] 먼 성 통일: V1·V5의 성 그림(`Village_Castle`, `Village_Tower_Castle`, `Village_Tower_Hills`)을 F2와 같은 건물로 바꿨다. V5는 성이 바위산 위에 서 있도록 성과 언덕이 같이 움직이게 하고, 먼 산은 성 뒤로 낮췄다. 두 맵을 Play로 확인했다.
- [x] F2 디자인 확인용 Scene: `Assets/Scenes/Tests/Forest_F2_DesignTest.unity`(Build Settings 미등록). `State_Closed` 오브젝트를 끄면 벽이 부서지고 숨은 방이 보인다. Play로 맵 양 끝 이동, 통나무 건너기와 낙하, 구덩이에서 나오기, 언덕 오르내리기, 숨은 방 출입을 확인했다. 통나무는 기존 `FallingPlatform` Prefab에 그림·크기만 바꾸고 `PlatformEffector2D`를 더했다. 가시 피해·벽 부수기·보상 획득·맵 이동 기능과 적은 없다.
- [x] F1 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/F1_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/F1_02_Design.png)).
- [x] F1 부품 제작: 천막·모닥불·통나무 의자·거대한 나무·샘·개울·지름길 문 두 개 등 22개를 `Forest/`에 넣었다. 흔들릴 때 잘리지 않도록 고사리·꽃·덩굴 6개는 좌우에 빈 픽셀을 더했고 F2에서 보이는 모습은 같다.
- [x] 숲 움직임: 클립은 `Forest/Animations/`(`Forest_Campfire`, `Forest_Brook`, `Forest_GoblinBanner`), 흔들림 셰이더 `PixelSway`와 재질·입자 그림은 `Environment/`, 다른 숲 맵에도 놓을 수 있는 `Forest_Campfire`·`Forest_FallingLeaves`·`Forest_LightMotes` Prefab은 `Assets/Prefabs/Map/Environment/`에 넣었다. F2에도 흔들림·나뭇잎·빛 먼지를 넣고 Play로 확인했다.
- [x] F1 디자인 확인용 Scene: `Assets/Scenes/Tests/Forest_F1_DesignTest.unity`(Build Settings 미등록). Play로 맵 양 끝 이동, 뿌리 아치 아래 점프, 개울 건너기, 카메라 범위, 움직임을 확인했다. 나무 속 벽은 충돌만 있고 벽 점프 능력이 없어 오르기는 확인하지 못했다. 문 열기·맵 이동·체크포인트 기능과 NPC는 없다.
- [x] F3 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/F3_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/F3_02_Design.png)).
- [x] F3 부품 제작: 거대한 나무(`Forest_DeepTree*`)와 가지(`Forest_DeepBranch*`), 절벽 돌·흙, 큰 버섯, 가시, 빛 등 33개는 `Forest/`, 높이에 따라 어두워지는 원경 4장(`Forest_Deep_*`)은 `Backgrounds/Forest/`에 넣었다. `Forest_Deep*`은 F3 높이에 맞춘 어둠이 그림에 들어 있고, F1·F2 부품과 타일은 Renderer·Tilemap 색으로 어둡게 한다. 다른 숲 맵에도 놓을 수 있는 `Forest_Lantern`·`Forest_GlowMushrooms*`·`Forest_GroundFog` Prefab은 `Assets/Prefabs/Map/Environment/`에 넣었다.
- [x] F3 디자인 확인용 Scene: `Assets/Scenes/Tests/Forest_F3_DesignTest.unity`(Build Settings 미등록). Play로 왼쪽 위에서 오른쪽 아래까지 내려가기, 바닥에서 쉼터와 위층 가지까지 되올라가기, 바닥 가시 뛰어넘기, 등불·빛나는 버섯·안개 움직임을 확인했다. 바닥의 옅은 안개(`Effects/Forest_GroundFog`)는 켠 화면과 끈 화면을 비교해 유지하기로 정했다. 벽 점프 능력이 없어 나무 꼭대기 오르기는 확인하지 못했다. 가시 피해·체크포인트·보상 획득·맵 이동 기능과 적은 없다.
- [x] FT 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/FT_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/FT_02_Design.png)).
- [x] FT 부품 제작: 나무 꼭대기(`Forest_Treetop*`), 속 빈 나무(`Forest_HollowTree*`), 가지(`Forest_Bough*`, `Forest_BridgeBough`), 밧줄 다리(`Forest_RopeBridge*`) 등 16개는 `Forest/`, 위에서 내려다본 나뭇잎 바다 3장(`Forest_Treetops_*`)은 `Backgrounds/Forest/`에 넣었다. 하늘·성·통나무·버섯 발판·식물과 나뭇잎·빛 먼지 효과는 F1·F2 것을 다시 쓴다.
- [x] FT 디자인 확인용 Scene: `Assets/Scenes/Tests/Forest_FT_DesignTest.unity`(Build Settings 미등록). Play로 왼쪽 꼭대기에서 오른쪽 끝까지 건너기, 통나무가 떨어지고 되돌아오기, 낮은 가지에서 가시 넘기, 버섯을 밟고 다리로 되올라가기를 확인했다. 벽 점프 구간은 능력 구현 뒤에 확인한다. `Ground/ShaftCover_UntilF1`(왼쪽 통로 덮개)과 `Ground/EndWall_UntilF3`(오른쪽 끝 벽)은 맵을 연결할 때 지운다.
- [x] F4 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/F4_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/F4_02_Design.png)).
- [x] F4 부품 제작: 망루(`Forest_CampWatchtower*`), 목책과 문(`Forest_CampPalisade`, `Forest_CampGate`, `Forest_CampFence`), 레버 전·후(`Forest_CampLeverOff`, `Forest_CampLeverOn`)와 밧줄, 화살 함정·화살·톱날, 사당 정면(`Forest_WindShrineFront`) 등 28개는 `Forest/`, 원경 4장(`Forest_Camp_*`)은 `Backgrounds/Forest/`에 넣었다. 횃불 불꽃(`Forest_Torch`)과 톱날 회전(`Forest_CampSaw`) 클립은 `Forest/Animations/`, 다른 맵에도 놓을 수 있는 `Forest_Torch` Prefab은 `Assets/Prefabs/Map/Environment/`에 넣었다.
- [x] F4 디자인 확인용 Scene: `Assets/Scenes/Tests/Forest_F4_DesignTest.unity`(Build Settings 미등록). 레버를 당기고 문이 올라간 상태다. Play로 첫 망루 꼭대기까지 오르기, 꼭대기에서 목책을 넘지 못하게 막는 벽, 문 통과, 두 번째 망루를 거쳐 사당 앞까지 가기, 틈이 점프만으로는 안 되고 점프와 Dash로 건너지는 것, 선반으로 되돌아오기를 확인했다. 레버·문 작동, 화살 발사, 톱날 이동과 피해, 가시 피해, 맵 이동 기능과 적은 없다. 문을 닫힌 상태로 쓰려면 `Palisade/Gate_Open`과 `GateRope`를 3유닛 내리고 밧줄 길이를 5.28125로 바꾼다. `DashPickup_UntilF5`(사당 앞 Dash 획득물)는 이 맵만 열어 틈을 시험하기 위한 것으로, 실제 게임 맵에는 넣지 않는다.
- [x] F5 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/F5_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/F5_02_Design.png)).
- [x] F5 부품 제작: 벽과 부조(`Forest_ShrineWall`), 바닥·천장 돌(`Forest_ShrineShell`), 제단, 돌 선반, 덩굴 5개, 물과 물줄기, 햇빛, 바람 무늬 빛, 깃털 등 16개를 `Forest/`에 넣었다. 물·물줄기·햇빛·바람 무늬 빛·깃털 클립은 `Forest/Animations/`에 있다. Dash 획득물은 `AbilityPickup`의 Variant인 `Assets/Prefabs/Map/FixedMap/WindFeatherPickup.prefab`이다.
- [x] F5 디자인 확인용 Scene: `Assets/Scenes/Tests/Forest_F5_DesignTest.unity`(Build Settings 미등록). Play로 Dash가 없을 때 틈과 왼쪽 벽을 넘지 못하는 것, 돌 선반으로 제단에 오르기, 깃털에서 Dash를 얻고 알림이 뜨는 것, 점프와 Dash로 틈을 건너 문 앞까지 돌아오기를 확인했다. 체크포인트와 맵 이동 기능은 없다.
- [x] F6 디자인 확정: 배치도와 두 상태의 디자인을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/F6_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/F6_02_Design.png)).
- [x] F6 부품 제작: 불탄 나무·그루터기·통나무·땅과 불씨(`Forest_Burnt*`), 동굴 입구·표지판·등불(`Forest_Cave*`), 장벽(`Forest_RootBarrier*`) 등 21개를 `Forest/`에, 원경 4장(`Forest_Clearing_*`)을 `Backgrounds/Forest/`에 넣었다. Prefab은 `Assets/Prefabs/Map/Environment/`의 `Forest_RootBarrier`(켜면 땅에서 솟은 뒤 계속 탄다), `Forest_CaveLantern`, `Forest_Embers`, `Forest_Smoke`다. 동굴 입구는 `Forest_CaveToVillage`를 쓰고, 먼저 만든 `Forest_CaveEntrance`는 쓰지 않는다.
- [x] F6 디자인 확인용 Scene: `Assets/Scenes/Tests/Forest_F6_DesignTest.unity`(Build Settings 미등록). `State_Fight`와 `State_Won`을 켜고 꺼서 두 상태를 본다. Play로 왼쪽 턱에서 동굴까지 걷기, 턱으로 되돌아 오르기, 장벽이 솟는 움직임, 등불이 켜진 상태를 확인했다. 보스는 그림이고 장벽은 길을 막지 않는다. 검기 경고 표시가 배경에서 잘 보이는지, 보스 처치에 맞춘 장벽과 등불의 작동, 맵 이동은 확인하지 않았다.
- [x] 성 방향 결정: C1을 에셋판과 pixelcore판으로 비교해 성 전체를 pixelcore로 직접 만들기로 정했다.
- [x] C1 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/C1_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/C1_02_Design.png)).
- [x] C1 부품 제작: 다리·절벽·성문·쇠창살·벽 점프 벽·석상·깃발·담쟁이 등 `Castle_*` 23개를 `Castle/`에, 원경 7장(`Castle_Gate_*`)을 `Backgrounds/Castle/`에 넣었다. 불꽃이 움직이는 화로는 `Assets/Prefabs/Map/Environment/Castle_FireBasket.prefab`이고, 깃발과 담쟁이는 `Sway_Vine` 재질로 흔들린다.
- [x] C1 디자인 확인용 Scene: `Assets/Scenes/Tests/Castle_C1_DesignTest.unity`(Build Settings 미등록). Play로 다리 끝까지 걷기, 내려앉은 구간에서 점프로 올라오기, 성문 앞에서 벽에 걸리지 않고 뛰기, 틈 안에서 양쪽 벽에 막히는 것을 확인했다. 벽 점프 능력, 성문 레버, 체크포인트, 맵 이동 기능은 없다.
- [x] C2 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/C2_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/C2_02_Design.png)).
- [x] C2 부품 제작: 성벽·탑·아치·벽 점프 벽·돌더미·문·깃발·담쟁이 등 `Castle_*` 25개를 `Castle/`에, 원경 7장(`Castle_Wall_*`)을 `Backgrounds/Castle/`에 넣었다. 탑 깃발은 `Castle/Animations/Castle_TowerFlag` 클립으로 펄럭인다. 화로는 `Castle_FireBasket`, 보상 자리는 `Village_HouseInReward`를 다시 쓴다.
- [x] C2 디자인 확인용 Scene: `Assets/Scenes/Tests/Castle_C2_DesignTest.unity`(Build Settings 미등록). Play로 아래 성벽길, 두 오르막, 무너진 성벽이 점프만으로는 안 되고 점프와 Dash로 건너지는 것, 숨은 턱에 내려가고 돌아오는 것, C3 문 앞까지 가는 것을 확인했다. `TEMP_ClimbSteps_UntilWallJump`(노란 발판)와 `DashPickup_ForTest`는 시험용이며 실제 게임 맵에는 넣지 않는다. 벽 점프 능력, 화살 발사, 보상 획득, 맵 이동 기능과 적은 없다.
- [x] C3 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/C3_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/C3_02_Design.png)).
- [x] C3 부품 제작: 벽·회랑·도개교 두 상태·레버·무너지는 바닥 판·현수막·달빛 등 `Castle_*` 44개를 `Castle/`에, 창밖 원경 8장(`Castle_Hall_*`)을 `Backgrounds/Castle/`에 넣었다. 화염과 톱날은 `Castle/Animations/`의 `Castle_FlameJet`, `Castle_SawDisc` 클립으로 움직인다. 화로는 `Castle_FireBasket`, 촛불은 `Village_CandleFlame`, 보상 자리는 `Village_HouseInReward`를 다시 쓴다.
- [x] C3 디자인 확인용 Scene: `Assets/Scenes/Tests/Castle_C3_DesignTest.unity`(Build Settings 미등록, 도개교는 내려온 상태로 시작). Play로 홀에 내려가기, 회랑의 틈이 점프만으로는 안 되고 점프와 Dash로 건너지는 것, 옆방에 다녀오기, 도개교를 건너 C4 쪽 끝까지 가기, 도개교가 올라간 상태로 물길에서 나오기를 확인했다. 노란 발판으로 회랑에 오르는 구간은 사용자가 직접 플레이해 확인했다. `TEMP_ClimbSteps_UntilWallJump`(노란 발판), `DashPickup_ForTest`, `TEMP_WayToC4`(끝막이 벽)는 시험용이며 실제 게임 맵에는 넣지 않는다. 벽 점프 능력, 레버 작동, 바닥 무너짐, 화염·톱날 피해, 보상 획득, 맵 이동 기능과 적은 없다.
- [x] C4 디자인 확정: 배치도와 디자인 한 장을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/C4_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/C4_02_Design.png)).
- [x] C4 부품 제작: 탑 벽·바닥·벽 점프 벽·책장·갑옷 걸이·망원경·톱니·담쟁이·달빛 등 `Castle_*` 36개를 `Castle/`에, 창밖 원경 11장(`Castle_Tower_*`)을 `Backgrounds/Castle/`에 넣었다. 푸른 촛불은 `Castle_CandleFlameBlue` 클립과 Prefab으로 움직인다. 화로는 `Castle_FireBasket`, 체크포인트는 `Village_CheckpointRune`을 다시 쓴다. 현수막은 `Sway_Banner` Material로 물결이 끝쪽으로 흐르듯 흔들리며, C1~C3의 현수막 10장에도 같은 Material을 쓴다.
- [x] C4 스파이크 헤드: `Assets/Prefabs/Trap/SpikeHead/Castle_SpikeHead.prefab`. 기존 `SpikeHead` Prefab에서 그림과 충돌 크기만 바꾸고 동작 코드(`SpikeHeadTrap`)는 그대로 쓴다. 사슬은 머리를 따라 내려오고, 천장 위로 올라간 부분은 Sprite Mask로 가린다.
- [x] C4 디자인 확인용 Scene: `Assets/Scenes/Tests/Castle_C4_DesignTest.unity`(Build Settings 미등록). Play로 1층부터 꼭대기까지 노란 발판으로 오르기, Dash가 필요한 두 곳이 점프만으로는 안 되고 점프와 Dash로 건너지는 것, 실패하면 서재에 내려서는 것, 스파이크 헤드가 떨어져 피해를 주고 돌아가는 것, 멈추지 않고 지나가면 맞지 않는 것을 확인했다. `TEMP_ClimbSteps_UntilWallJump`(노란 발판), `DashPickup_ForTest`, `TEMP_WayToC3`·`TEMP_WayToC5`(끝막이 벽)는 시험용이며 실제 게임 맵에는 넣지 않는다. 벽 점프 능력, 체크포인트 작동, 맵 이동 기능과 적은 없다. 마지막 벽에서 Dash로 건너는 거리는 벽 점프 능력을 만든 뒤 다시 잰다.
- [x] C5 디자인 확정: 배치도와 두 페이즈 디자인을 승인받았다([배치도](../../Portfolio/ProjectRE/Images/Map_Design/C5_01_Layout.png), [디자인](../../Portfolio/ProjectRE/Images/Map_Design/C5_02_Design.png)). 보스는 타락한 왕, 2페이즈는 거인으로 정했다.
- [x] C5 부품 제작: 홀·문 방·왕좌·색유리 창·무너진 벽·부러진 기둥 등 `Castle_*` 27개를 `Castle/`에, 밤하늘과 폭풍 원경 7장(`Castle_Throne_*`)을 `Backgrounds/Castle/`에 넣었다. 바닥·양쪽 벽·문 방은 한 벌을 두 페이즈가 함께 쓴다. 화로·체크포인트·현수막 Material은 기존 것을 다시 쓴다.
- [x] C5 움직임: 소용돌이 구름은 `PixelSwirl` 셰이더(`Swirl_Storm.mat`)로 천천히 돌리고, 초록 빛기둥은 8프레임 Prefab(`Castle_RiteLightWide`·`Castle_RiteLightNarrow`), 번개는 `Castle_Lightning` 클립으로 가끔 번쩍인다.
- [x] C5 디자인 확인용 Scene: `Assets/Scenes/Tests/Castle_C5_DesignTest.unity`(Build Settings 미등록). `Phase1_ThroneHall`과 `Phase2_Storm` 중 하나만 켜서 비교하며, 저장된 상태는 1페이즈다. Play로 문 방에서 전투 구역 오른쪽까지 걷기, 두 페이즈의 화면, 번개·빛기둥·소용돌이 움직임을 확인했다. 2페이즈의 닫힌 쇠창살은 그림만 있고 충돌이 없다. `TEMP_WayToC4`(끝막이 벽)는 시험용이다. 보스, 창살 개폐, 페이즈 전환은 넣지 않았다.
- [x] 마을 디테일 보강: V1~V7을 위 디테일 기준에 맞춰 다시 그렸다. 그림은 같은 이름·기준점으로 바꿔 Scene 배치와 충돌을 유지하고, 맵마다 Play로 다시 확인한다.
  - [x] V3: 집·종탑·소품 20개, 원경 5장, 땅 타일을 바꿨다. Play로 거리 걷기, 지붕 위에 서는 높이, 등불 위치가 그대로인 것을 확인했다.
  - [x] V1: 집·예배당·동굴·소품 20개, 원경 5장, 땅 타일을 바꿨다. 산 위의 성은 그대로 쓴다. 룬석(`Village_CheckpointRune`)은 C1·F1·F3·F5에도 함께 쓰이므로 네 맵에서도 바닥에 맞게 서는 것을 확인했다.
  - [x] V2: 두 상태의 벽·문·제단·촛대·긴 의자 등 15개를 바꿨다. 촛불 불꽃과 등불 위치가 그대로인 것을 Play로 확인했다.
  - [x] V4: 벽·가구·숨은 방 등 19개를 바꿨다. 벽을 부수기 전과 후, 촛불 불꽃과 금 사이 빛의 위치를 Play로 확인했다.
  - [x] V5: 벽·발판·종·가구 22개와 원경 4장을 바꿨다. 문 아치·좁은 창·벽 점프 벽은 V3 종탑 바깥과 같다. 2층 바닥·돌 선반·유물 방에 서는 높이를 Play로 확인했다.
  - [x] V6: 묘비·천사상·가족묘·납골당 등 21개와 원경 5장, 밤 땅 타일을 바꿨다. 납골당 문 안의 깜박이는 빛은 `Village_CryptDoorLight`로 따로 두고 위치를 Play로 확인했다.
  - [x] V7: 두 상태의 벽·석관·돌더미·창살 등 16개를 바꿨다. 의식의 불과 촛불 위치, 의식이 끝난 뒤의 방을 Play로 확인했다.
- [ ] 원경 제작: 확정한 pixelcore 원경(마을 원경과 숲 아침 원경 완료, 어두운 숲 원경)을 레이어별 가로 반복 PNG로 만들고 `Assets/Art/Map/FixedMap/Backgrounds/{지역}/`에 넣는다. 기존 팩에서 채택한 원경 레이어도 같은 폴더에 복사해 Import 설정을 맞춘다.
- [ ] 지형 RuleTile: 지역별 표시용 RuleTile을 `Assets/Art/Map/FixedMap/Terrain/`에 만든다. 마을은 `Village_Ground`(흙·잔디)와 그 위에 겹쳐 칠하는 `Village_Plaza`(포장)를, 숲은 `Forest_Ground`를 만들었다.
- [ ] 기록: 월드 설계서의 지역 시트 배경 에셋 행과 에셋 목록에 맵별 확정 에셋과 준비한 에셋 경로를 쓴다. 마일스톤 2단계 에셋 결정을 완료로 바꾸고 이 계획서는 삭제한다.

**렌더링 방법:**
- Unity CLI eval로 Preview Scene(`EditorSceneManager.OpenPreviewScene`·`NewPreviewScene`)을 열어 조립한다. URP 2D Lit Sprite가 보이도록 Preview Scene에 Global Light 2D를 둔다. 카메라의 `scene`을 Preview Scene으로 두고 RenderTexture로 PNG를 저장한다.
- Player(`Assets/Prefabs/Agent/Player/Player.prefab`)와 해당 맵의 몬스터를 Collider 아랫면이 지면에 닿게 세워 크기를 비교한다. Player의 `SortingGroup`은 수동 렌더링에서 갱신되지 않으므로 렌더링 전에 `SortingGroup.UpdateAllSortingGroups()`를 부른다.
- 프로젝트 Scene은 열거나 저장하지 않는다.

## 검증 기준

- 각 예시 화면에서 캐릭터와 배경의 픽셀 크기 차이가 눈에 띄지 않는다.
- 공중에 뜬 구조물과 잘린 오브젝트가 없다. 사다리와 발판이 지형에 이어진다.
- 원경과 지형·소품의 화풍이 한 화면 안에서 어긋나지 않는다.
- 지역마다 원경·조명 색으로 숲·마을·성이 구분된다.
- 마을 부품(원경 레이어·집·소품 Sprite)으로 재현한 V1이 승인받은 디자인 한 장과 같게 보인다.
- 준비한 원경 레이어는 배율 4/3에서 밀도 24이고, 두 장을 이어 붙인 렌더링에서 이음매가 보이지 않는다.
- 준비한 RuleTile을 칠한 렌더링에서 테두리·모서리·안쪽 칸이 끊기지 않는다.
- 모든 맵에 확정 에셋이 기록되고, 맵의 락·보상·체크포인트·연결이 월드 설계서와 같다.
- `python Tools/check_doc_links.py`가 통과한다.
