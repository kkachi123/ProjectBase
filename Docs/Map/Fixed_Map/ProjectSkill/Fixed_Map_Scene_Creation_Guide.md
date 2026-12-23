# 고정 맵 Scene 제작 가이드

새 고정 맵 Scene을 만들거나 수정할 때 사용하는 작업 지침이다. **맵 Scene에는 맵 데이터만 두고, Player·카메라·UI·상주 시스템은 Play 씬에 둔다.** 로드 흐름은 [고정 맵 Scene 로드 구조](../Architecture/Fixed_Map_Scene_Loading_Architecture.md)를 참고한다. 지형·배경 예시는 `Assets/Scenes/Tests/`의 디자인 확인용 Scene, 문·체크포인트·몬스터·보스방 예시는 `Assets/Scenes/Build/Maps/`의 `Map_01`~`06`이다.

2차 맵 19개는 [2차 마일스톤](../../../GameDesign/Second_Build_Milestones.md) 2단계에서 숲 배치를 마치면 `Map_01`~`06`을 대체한다. 아래에서 **기존 맵**은 `Map_01`~`06`을 뜻하며, 대체를 마치면 기존 맵 설명도 지운다.

## 1. Scene 생성과 등록

- `Assets/Scenes/Build/Maps/`에 `Map_{이름}.unity`로 만든다.
- Build Settings에 등록한다. 등록되지 않은 Scene은 Unity 로드 오류가 난다. 문·체크포인트의 입장 id가 `MapRoot._entryPoints`에 없으면 `MapRoot` 오류 로그가 남는다.
- 카메라, Global Light, EventSystem, Player, `Managers`를 넣지 않는다. 새 Scene 기본 템플릿에 포함된 카메라·조명은 삭제한다.
- 지형·배경·소품은 `Assets/Art/Map/FixedMap/`의 직접 만든 그림을 쓴다. 그림 규칙과 공용 신호는 [월드 설계서](../../../GameDesign/World_Design.md#맵-디자인), 맵별 부품 이름은 [맵 디자인 결과](../../../GameDesign/Work/Result/Map_Design_Result.md#맵별-scene과-부품)를 따른다.
- 불·등불·안개처럼 여러 맵에 놓는 소품은 `Assets/Prefabs/Map/Environment/`의 `Forest_*`·`Village_*`·`Castle_*` Prefab을 쓴다.

## 2. 필수 구성

| 오브젝트 | 구성 |
| --- | --- |
| `MapRoot` | Scene 루트에 하나만 둔다. `_entryPoints`에 Scene의 `MapEntryPoint`를 모두 할당하고, `_cameraBounds`를 지형 바깥 테두리(벽·바닥 타일 외곽)에 맞춘다. Scene 뷰의 노란 사각형으로 확인한다. |
| `EntryPoint_{id}` | `MapEntryPoint` 컴포넌트와 고유 `_id`. 위치는 지면에서 1칸 위로 둔다. Player는 아래 1.5칸 안의 바닥을 찾아 그 위에 선다. 떨어지며 도착해야 하는 곳은 바닥에서 1.5칸보다 높게 둔다. 시작 맵은 Run 설정 `_startEntryId`(기본 `Start`)와 같은 id가 있어야 한다. 문으로 들어오는 위치는 `From{출발 맵}`처럼 이름 짓는다. |
| 지형 | 타일 지형(`Grid/Ground`·`Grid/GroundArt`)이나 구조물 지형(`Solids`·`Structure`)으로 만든다. [3절](#3-지형)을 따른다. |
| `Door_To_{대상 맵}` | `Assets/Prefabs/Map/FixedMap/MapDoor.prefab`. 바닥(지면 윗면)에 두고 `_targetScene`·`_targetEntryId`를 설정한다. 대상 맵에는 돌아오는 문과 입장 위치를 함께 둔다. |
| `Doorway_To_{대상 맵}` | 맵에 문 그림이 이미 있을 때 쓰는 문. `MapDoor`에서 그림만 뺀 `Assets/Prefabs/Map/FixedMap/MapDoorway.prefab`을 문 그림의 가운데 바닥에 둔다. 설정은 `MapDoor`와 같다. |
| `EdgeExit_To_{대상 맵}` | 바깥끼리 이어진 맵의 가장자리. `Assets/Prefabs/Map/FixedMap/MapEdgeExit.prefab`을 두고 `_targetScene`·`_targetEntryId`와 Collider 크기를 설정한다. 배치 규칙은 아래 [맵 가장자리](#맵-가장자리)를 따른다. |
| `Background` | 하위에 레이어 오브젝트를 두고 `MapParallaxLayer`의 `_factor`를 원경일수록 크게 설정한다. [6절](#6-배경)을 따른다. |
| `Checkpoint_{이름}` | 선택. `Assets/Prefabs/Map/FixedMap/MapCheckpoint.prefab`을 입장 위치처럼 지면 바로 위(y = 지면 + 1)에 두고, `MapEntryPoint._id`를 맵 안에서 고유하게 바꾼 뒤 `MapRoot._entryPoints`에 추가한다. 맵에 그려 둔 룬석 그림(`CheckpointRune`)은 지운다. 닿으면 체력이 회복된다. 현재 체크포인트를 구분하는 표시는 룬석 움직임 작업에서 만든다. 리스폰은 이 맵을 다시 로드하므로 맵 안의 몬스터·문·아이템은 초기 상태가 된다. |
| `{능력}Pickup` | 선택. `Assets/Prefabs/Map/FixedMap/AbilityPickup.prefab`(보물상자)을 문처럼 지면 높이(바닥 칸 윗면)에 두고 `_id`(맵 안에서 고유, 배포 후 변경 금지)와 `_ability`(예: `@Data/Ability/Dash.asset`)를 설정한다. `E`로 열면 획득되고, 열린 모습을 0.6초 보인 뒤 알림과 함께 사라진다. 한 번 얻으면 월드 상태에 기록돼 다시 나타나지 않는다. |
| `{조각}Pickup` | 선택. `Assets/Prefabs/Map/FixedMap/UpgradePickup.prefab`(보물상자)을 지면 높이에 두고 `_id`(맵 안에서 고유, 배포 후 변경 금지)와 조각 정의(`@Data/Upgrade/Upgrade_Weapon`·`Upgrade_Health`)를 설정한다. `E`로 열면 바로 강해지고 다시 나타나지 않는다. 상자 색은 배치의 `Visual` Animator Controller로 정한다(7절). |
| `ShortcutDoor_To_{대상 맵}` | 선택. 한쪽에서만 여는 지름길 문. `Assets/Prefabs/Map/FixedMap/ShortcutDoor.prefab`을 두 맵에 하나씩 두고 `MapDoor`의 대상 맵·입장 id와 `ShortcutDoorLock._shortcutId`(두 문이 같은 값, 배포 후 변경 금지)를 설정한다. 여는 쪽 문만 `_canOpenFromHere`를 켠다. 잠긴 동안은 `ShortcutDoorSpriteIndicator`가 쇠창살 아치 Sprite로 바꿔 보여 준다. 다른 통과 조건이 필요하면 `DoorLock` 구현 클래스를 추가해 `MapDoor._lock`에 연결한다. |
| `Monsters` | 선택. 몬스터 Prefab(`Assets/Prefabs/Agent/Monster/...`)을 하위에 둔다. Player 연결은 자동이며, 순찰은 배치 위치 기준이다. 지상 몬스터는 몸통 Collider 바닥이 지면에 닿는 높이(Goblin은 지면 + 0.045)에 둔다. 더 높이 두면 맵에 들어갈 때 떨어지는 모습이 보인다. 비행 몬스터는 감지 반경(5)이 몬스터 위 1칸에서 재므로 지면 위 3칸 이하에 둔다. 체크포인트·입장 위치 근처는 비운다. |
| `Traps` | 선택. 함정 Prefab(`Assets/Prefabs/Trap/...`, `FallingPlatform`)을 하위에 둔다. 가시(`Trap/Spikes/`)는 1칸 단위 `Spikes`를 나란히 두거나 숲·묘지·납골당 가시 Prefab을 쓰고, 복귀 지점을 함께 둔다([가시 복귀 지점](#가시-복귀-지점)). 숲 톱날·화살은 `Forest_CampSaw`·`Forest_CampArrowLauncher`를 쓴다. 톱날은 놓은 자리에서 오른쪽으로 `Travel Distance`만큼 왕복한다. 화살은 `Projectile Speed` × `Projectile Lifetime`만큼 날아가므로 입장 위치까지 닿지 않게 수명을 줄인다. |
| `Boss`·`BossArena` | 보스방에만 둔다. `Boss` 하위에 보스 Prefab을 바닥에 둔다. `MapRoot/BossArena`에 월드 경계를 설정하고 보스 인스턴스의 `BossEncounter`에 연결한다. `BossArena`에 `BossDefeatRecord`(`_id`, 보스 `Health`, 처치 후 체크포인트로 쓸 입장 위치)와 `BossEndingTrigger`(보스 `Health`)를 붙인다. 처치하면 기록 후 엔딩으로 Run이 끝나고, 이후에는 보스가 나타나지 않는다. |
| `BossArena`의 장벽 | `BossArenaBarriers`에 `BossArena`·보스의 `BossEngagement`와 비활성 자식 `LeftBarrier`·`RightBarrier`의 일반 `BoxCollider2D`를 연결한다. 안쪽 면을 전투 구역 양 끝에 맞추고 두께는 바깥으로 둔다. 물리 레이어는 `Wall`, 표시 크기는 구역 높이와 충돌 범위에 맞춘다. |
| `BossArena`의 카메라 | `BossArenaCamera`에 `BossEngagement`, `BossArena`, `BossArenaBarriers`, `MapRoot`를 연결한다. `Center Y`에 교전 중 화면 중심 높이를 지정한다. 보스방을 열어 Play하고 장벽 양 끝에서 Player 추적 범위를 확인한다. |
| `GuideNPC` 등 NPC | 선택. `NPCDialogue`는 같은 오브젝트의 `DialogueSelector` 구현이 고른 대사를 재생한다. 조건 없는 대사도 선택기를 거치며, 능력 해금 여부로 바꿀 때는 `AbilityDialogueSelector`를 쓴다. 오브젝트는 `Interact` 레이어 Trigger 콜라이더를 가져야 상호작용(E)으로 감지된다. |

`MapRoot` 외의 맵 오브젝트는 모두 `MapRoot` 하위에 둔다. 입장 위치는 문 Trigger와 겹치지 않게 1~2칸 떨어뜨린다.

맵 오브젝트끼리의 참조는 Inspector로 할당하고, Player는 `Managers.Instance.Player.CurrentPlayer`로 참조한다. `Find`·`GetComponentsInChildren` 같은 런타임 탐색은 쓰지 않는다. 상주 객체의 이벤트를 구독하면 `OnDisable`에서 해제한다.

## 3. 지형

| 방식 | 쓰는 맵 | 충돌 | 표시 |
| --- | --- | --- | --- |
| 타일 지형 | F1~F4, F6, V1, V3, V6, 기존 맵 | `Grid/Ground` Tilemap | `Grid/GroundArt` Tilemap |
| 구조물 지형 | F5, FT, V2, V4, V5, V7, 성 전체 | `BoxCollider2D` 묶음 | 벽·바닥을 그린 큰 Sprite |

타일 지형 맵에서도 나무 줄기·목책처럼 타일이 아닌 벽은 구조물 지형처럼 상자로 막는다. 다른 맵과 이어지지 않는 끝은 지형으로 막아 Player가 맵 밖으로 나가지 않게 한다.

### 충돌 Tilemap(`Ground`)

- 레이어: `Ground`
- 컴포넌트: Static `Rigidbody2D`, `TilemapCollider2D`(Composite Operation `Merge`), `CompositeCollider2D`
- 충돌 타일: Grid 충돌 타일 `SampleSolid`를 칠한다.
- `GridTileGround` RuleTile은 충돌 형식이 Sprite라 충돌 형상이 생기지 않는다. 그래픽용 Tilemap에만 사용한다.
- `TilemapRenderer`는 끈다. 화면에는 `GroundArt`만 그린다.
- 스크립트로 타일을 바꾸면 저장된 충돌 형상이 예전 그대로 남는다. `TilemapCollider2D`를 껐다 켜고 `RefreshAllTiles`·`ProcessTilemapChanges`·`GenerateGeometry`를 부른 뒤 저장하고, Raycast로 벽 위치를 확인한다.

### 맵 가장자리

- **좌우:** 바닥을 카메라 경계 밖으로 3칸 이상 잇고, 그 끝에 벽을 세운다. `MapEdgeExit`은 경계에서 1칸 바깥, 벽 안쪽에 두고 맵 높이를 모두 덮는다. 벽은 쫓아온 몬스터가 떨어지는 것도 막는다.
- **상하:** 통로 폭에 맞춰 경계에서 2칸 바깥에 둔다. 아래에서 올라오는 맵의 입장 위치는 구멍 위가 아니라 옆 바닥에 둔다. 구멍 위에 두면 다시 떨어져 두 맵을 반복해서 오간다.
- **입장 위치:** 경계에서 1.5칸 안쪽에 두고, id는 `From{출발 맵}`(예: `FromF2`)으로 짓는다.
- **타일 충돌:** 스크립트로 타일을 바꾸면 저장된 충돌 모양이 그대로 남는다. `TilemapCollider2D`를 껐다 켠 뒤 `ProcessTilemapChanges`와 `CompositeCollider2D.GenerateGeometry`를 부르고 저장한다.
- **조건이 있는 길:** 가장자리 앞을 장벽으로 막는다.

### 가시 복귀 지점

- 가시 구간 양옆에 `Assets/Prefabs/Map/FixedMap/HazardReturnPoint.prefab`을 하나씩 두고 `HazardReturnPoints` 아래에 모은다. 지나간 쪽으로 돌아가므로 한쪽만 두면 건넌 뒤에 다시 앞으로 돌아간다.
- 가시나 구덩이 끝에서 1칸 이상 떨어진 평평한 땅에, 바닥에서 1칸 위로 둔다. Trigger는 바닥에서 3칸 높이까지 덮는다.
- 떨어지는 발판 위, 적의 순찰 경로, 다른 함정 옆에는 두지 않는다.
- 복귀 지점을 지나지 않았으면 맵의 입장 위치로 돌아간다.

### 표시 Tilemap(`GroundArt`)

- `Grid` 아래에 `Tilemap`·`TilemapRenderer`만 둔다. 레이어 `Default`, 정렬 레이어 `Ground`, 충돌 컴포넌트 없음.
- `Ground`와 같은 칸을 `Assets/Art/Map/FixedMap/Terrain/`의 RuleTile로 칠한다. 지형을 고칠 때는 두 Tilemap을 함께 고치고 칸이 같은지 확인한다.
- 숲은 `Forest_Ground`, 마을은 `Village_Ground`(V1)·`Village_Dusk_Ground`(V3)·`Village_Night_Ground`(V6)를 쓴다. 마을의 돌바닥은 `PlazaArt` Tilemap에 같은 시간대의 `*_Plaza`로 칠한다. 기존 맵은 `WOODS_Ground`를 쓴다([규칙](../../../BackGround/WOODS_Ground_RuleTile_Draft.md)).
- 픽셀 크기: 셀 크기 1, PPU 32로 타일 1개가 1 단위다. Pixel Perfect Camera는 쓰지 않는다.

### 구조물 지형(`Solids`·`Structure`)

- 충돌은 `Solids` 아래 `BoxCollider2D`로 두고 레이어는 `Ground`로 한다. 크기는 그림의 밟는 면과 벽면에 맞춘다. F5와 FT는 묶음 이름이 `Ground`다.
- 아래에서 통과하는 발판은 `Platforms`에 두고 `PlatformEffector2D`를 쓴다. 위에서만 밟히는 지붕과 한쪽에서만 막는 벽도 같은 방식이다.
- 벽과 바닥 그림은 `Structure`, 캐릭터 뒤의 벽은 `Walls`에 둔다. 그림에는 Collider를 붙이지 않는다.

## 4. 정렬 레이어

맵 Scene의 렌더러는 아래 정렬 레이어를 쓴다. 뒤에서 앞 순서이며, `Default`는 배경보다 뒤에 그려지므로 맵에서 쓰지 않는다.

| 정렬 레이어 | 대상 |
| --- | --- |
| `BG_Far` | 원경 패럴랙스 레이어 |
| `BG_Mid` | 중경 패럴랙스 레이어 |
| `Landmark` | 충돌 없는 랜드마크·장식 |
| `Ground` | 지형 Tilemap(`TilemapRenderer`), 구조물 지형 Sprite |
| `MapObject` | 문·체크포인트·획득 지점·NPC·함정·보스 전투 장벽 |
| `BackGround_Front` | 캐릭터 뒤이지만 다른 맵 오브젝트보다 앞에 보이는 장식(FT의 나뭇잎) |
| `Monster`·`Boss`·`Player` | 각 Agent Prefab(이미 설정됨) |

`MapDoor`·`MapCheckpoint`·`AbilityPickup`·`UpgradePickup` Prefab은 `MapObject`로 설정돼 있다.

## 5. 시작 맵 지정

Title 씬 `Managers`의 `AdventureRunManager`에서 `_startMapScene`에 Scene 이름, `_startEntryId`에 입장 id를 설정한다.

## 6. 배경

`Background` 아래 레이어마다 오브젝트 하나에 `MapParallaxLayer`를 두고, 원경 Sprite는 `Assets/Art/Map/FixedMap/Backgrounds/{지역}/`에서 고른다. 하늘은 `_factor`를 가장 크게, 가까운 숲이나 지붕은 작게 둔다. 값과 배치는 분위기가 같은 확인용 Scene에서 가져온다.

| 배경 | 예시 Scene |
| --- | --- |
| 밝은 숲 / 어두운 숲 | F1 / F3 |
| 마을 저녁 / 해질녘 / 밤 | V1 / V3 / V6 |
| 성 저녁놀 / 성벽 밤 / 창밖 | C1 / C2 / C4 |

- 창밖만 보이는 실내는 `_factor`를 작게 둔다. 크게 두면 원경이 창틀 밖으로 밀려난다.
- 창이 없는 실내(F5, V2, V4, V7)는 원경 레이어를 두지 않는다.

### 기존 맵의 숲 배경

`Assets/@tempAssets/1_BackGrounds/karsiori/TileMap/Backgrounds/`의 레이어(512×288px, PPU 32, Mesh Type `Full Rect`)를 쓴다. `Background` 아래 레이어마다 오브젝트 하나에 `MapParallaxLayer`(`_factor` y는 0)와 SpriteRenderer를 둔다.

| 오브젝트 | Sprite | 정렬 | `_factor` x |
| --- | --- | --- | --- |
| `Sky` | `BACKGROUND` | `BG_Far` 0 | 1 |
| `Woods_Fourth` | `WOODS - Fourth` | `BG_Far` 1 | 0.8 |
| `Woods_Third` | `WOODS - Third` | `BG_Far` 2 | 0.65 |
| `Woods_Second` | 자식 `WOODS_Second`·`VINES_Second` | `BG_Mid` 0·1 | 0.5 |
| `Bush` | `BUSH - BACKGROUND` | `BG_Mid` 2 | 0.35 |

- 위치는 `_cameraBounds` 중심, 배율은 모든 맵에서 4/3(높이 12)이다. 경계 높이가 12보다 크면 하늘 외 레이어의 `_factor` y를 0.7, 하늘은 1로 둬 세로로도 카메라를 따라가게 한다(맵 5, 높이 16).
- 색으로 지역을 구분할 때는 배경 SpriteRenderer 색과 `GroundArt`의 Tilemap 색을 곱한다. 동굴 사당은 배경 (0.35, 0.3, 0.5)·지형 (0.6, 0.55, 0.75), 보스방은 배경 (0.45, 0.25, 0.25)·지형 (0.7, 0.55, 0.55)이다.
- SpriteRenderer는 Draw Mode `Tiled`, 크기 (`(_cameraBounds` 폭 + 20) ÷ 배율, 9)로 가로를 반복한다. `Sky`는 카메라를 따라가므로 폭 18이면 된다.
- `WOODS - First`(검은 앞 나무 틀)는 화면을 가려 쓰지 않는다.

## 7. 오브젝트 표시

2차 맵의 문은 그림 위에 `MapDoorway`를 둔다. 레버의 새 그림은 맵에 배치돼 있고, 기능을 배치할 때 아래 Prefab의 동작과 연결하며, 연결 방식은 그 작업에서 정해 이 절에 기록한다. 아래 표는 Prefab의 현재 표시다.

Prefab과 랜드마크의 표시는 자식 SpriteRenderer(`Visual`)가 맡고, 루트의 Collider·스크립트는 표시와 상관없이 그대로 둔다. Sprite는 PPU 32·Point·무압축으로 가져와 정수 배율로만 키운다.

| 대상 | Sprite | 배율 | 애니메이션 |
| --- | --- | --- | --- |
| `MapDoor` | `Castle_ArchOpen` | 1 | 없음 |
| `ShortcutDoor` | 열림 `Castle_ArchOpen`, 잠김 `Castle_ArchBarred` | 1 | 없음 |
| `MapCheckpoint` | 룬석 `Village_CheckpointRune` | 1 | 없음 |
| `AbilityPickup` | Cave `objects_misc_animated`의 파랑 상자 | 2 | `Chest`(반짝임 반복 → `Open` 트리거로 열기) |
| `UpgradePickup` | 같은 시트의 빨강 상자(무기 조각), 금색 상자(체력 조각) | 2 | `Chest_Red`·`Chest_Gold` Override Controller(배치에서 지정) |
| `GuideNPC` | `2_Player/ArmoredWarrior`의 idle 시트 | 1(PPU 20) | `GuideNpc_Idle` |

- Castle Sprite는 `Assets/Art/Map/FixedMap/Objects/Sprites/`에 잘라 둔 PNG이고 피벗이 아래 가운데라 바닥 높이에 그대로 둔다. 원본은 `@tempAssets/1_BackGrounds/Pixel2DCastleTileset/Sprites/Sliced/env_objects.png`이다.
- 애니메이션은 `Assets/Art/Map/FixedMap/Objects/Animations/`의 클립과 Animator Controller다. Animator는 `Visual`에 붙이고 Sprite만 바꾼다. 상자 색은 기본 `Chest` Controller(파랑)의 클립만 바꾼 Override Controller로 만든다.
- 상자의 루트는 지면 높이에 두고, 그림(`Visual`)과 Collider는 0.5칸 위에 있다.
- 기존 맵의 랜드마크는 `Landmark_{이름}` 아래 SpriteRenderer(정렬 `Landmark`)로 둔다. 큰 나무는 Cave `trees-trunk-dark_1` ×4, 바위는 `Castle_RockHeap` ×2, 사당 기둥은 `Castle_PillarRune` ×1, 보스방 기둥은 `Castle_PillarIntact`·`Castle_PillarBroken` ×2다. 지역 색을 입힌 맵은 랜드마크에도 지형과 같은 색을 곱한다.
- `@tempAssets/7_UI`의 팩은 교체 예정이라 맵 오브젝트에 쓰지 않는다.

## 8. 검증

1. 작업 중인 맵 Scene을 열고 Play한다. Title을 거쳐 이 맵에서 Run이 바로 시작된다. 특정 입장 위치·체크포인트에서 시작하려면 Hierarchy에서 그 `MapEntryPoint` 오브젝트를 선택한 뒤 Play한다. 선택이 없으면 `MapRoot._entryPoints`의 첫 항목에서 시작한다. Build Settings에 없는 확인용 맵도 연 상태로 Play하고 같은 폴더의 맵끼리 오갈 수 있지만, 게임에서 쓰는 맵은 등록해야 문으로 이동하고 빌드에 포함된다. 저장하지 않은 변경은 Play 전에 저장 여부를 묻는다. 이 기능은 `Tools > Fixed Map > Play From Open Map`으로 끌 수 있다. 처음부터 확인하려면 Title 씬을 열고 Play한다.
2. Hierarchy에 Play 씬과 맵 Scene이 함께 로드되고 맵 Scene이 Active인지 확인한다.
3. Player가 입장 위치에 낙하 없이 서고 좌우 이동·점프가 되는지 확인한다.
4. 맵 양 끝으로 이동해 카메라가 경계 밖(빈 공간)을 비추지 않는지 확인한다.
5. 문 앞에서 `E`로 상호작용해 대상 맵의 입장 위치에 서는지, 돌아오는 문으로 복귀하는지 확인한다. 가장자리는 화면을 벗어난 뒤 이동하는지, 도착 직후 되돌아가지 않는지 양방향으로 확인한다. 가시는 양쪽에서 들어가 닿았을 때 지나온 쪽 복귀 지점에 서는지 확인한다.
6. 보스방이면 완전 진입 시 양 끝 장벽과 카메라 고정, 준비 중 Player 조작, 사망 시 해제를 확인한다. 처치 후 엔딩 메시지와 Title 복귀를 확인한다.
7. Console에 새 오류가 없는지 확인한다.
