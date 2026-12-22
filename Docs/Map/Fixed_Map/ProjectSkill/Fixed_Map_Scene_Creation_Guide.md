# 고정 맵 Scene 제작 가이드

새 고정 맵 Scene을 만들거나 수정할 때 사용하는 작업 지침이다. **맵 Scene에는 맵 데이터만 두고, Player·카메라·UI·상주 시스템은 Play 씬에 둔다.** 로드 흐름은 [고정 맵 Scene 로드 구조](../Architecture/Fixed_Map_Scene_Loading_Architecture.md)를 참고한다. 예시는 `Assets/Scenes/Build/Maps/Map_01_Hub.unity`다.

## 1. Scene 생성과 등록

- `Assets/Scenes/Build/Maps/`에 `Map_{이름}.unity`로 만든다.
- Build Settings에 등록한다. 등록되지 않은 Scene은 Unity 로드 오류가 난다. 문·체크포인트의 입장 id가 `MapRoot._entryPoints`에 없으면 `MapRoot` 오류 로그가 남는다.
- 카메라, Global Light, EventSystem, Player, `Managers`를 넣지 않는다. 새 Scene 기본 템플릿에 포함된 카메라·조명은 삭제한다.
- 지형은 karsiori WOODS 타일, 배경은 karsiori 배경 레이어로 표시한다. 문·체크포인트·획득 지점·NPC와 랜드마크는 Castle·Cave 시트의 Sprite로 표시한다(7절). 기존 환경·장식 프리팹은 사용하지 않는다.

## 2. 필수 구성

| 오브젝트 | 구성 |
| --- | --- |
| `MapRoot` | Scene 루트에 하나만 둔다. `_entryPoints`에 Scene의 `MapEntryPoint`를 모두 할당하고, `_cameraBounds`를 지형 바깥 테두리(벽·바닥 타일 외곽)에 맞춘다. Scene 뷰의 노란 사각형으로 확인한다. |
| `EntryPoint_{id}` | `MapEntryPoint` 컴포넌트와 고유 `_id`. 위치는 지면에서 1칸 위로 둔다. Player는 아래 1.5칸 안의 바닥을 찾아 그 위에 선다. 떨어지며 도착해야 하는 곳은 바닥에서 1.5칸보다 높게 둔다. 시작 맵은 Run 설정 `_startEntryId`(기본 `Start`)와 같은 id가 있어야 한다. 문으로 들어오는 위치는 `From{출발 맵}`처럼 이름 짓는다. |
| `Grid/Ground` | 충돌 지형 Tilemap. 렌더러는 끈다. 아래 규칙을 따른다. |
| `Grid/GroundArt` | 표시용 지형 Tilemap. `Ground`와 같은 칸을 `WOODS_Ground`로 칠한다. 아래 규칙을 따른다. |
| `Door_To_{대상 맵}` | `Assets/Prefabs/Map/FixedMap/MapDoor.prefab`. 바닥(지면 윗면)에 두고 `_targetScene`·`_targetEntryId`를 설정한다. 대상 맵에는 돌아오는 문과 입장 위치를 함께 둔다. |
| `EdgeExit_To_{대상 맵}` | 바깥끼리 이어진 맵의 가장자리. `Assets/Prefabs/Map/FixedMap/MapEdgeExit.prefab`을 두고 `_targetScene`·`_targetEntryId`와 Collider 크기를 설정한다. 배치 규칙은 아래 [맵 가장자리](#맵-가장자리)를 따른다. |
| `Background` | 하위에 레이어 오브젝트를 두고 `MapParallaxLayer`의 `_factor`를 원경일수록 크게 설정한다. 숲 배경 구성은 아래 6절을 따른다. |
| `Checkpoint_{이름}` | 선택. `Assets/Prefabs/Map/FixedMap/MapCheckpoint.prefab`을 입장 위치처럼 지면 바로 위(y = 지면 + 1)에 두고, `MapEntryPoint._id`를 맵 안에서 고유하게 바꾼 뒤 `MapRoot._entryPoints`에 추가한다. 닿으면 체력이 회복되고, 현재 체크포인트는 `CheckpointAnimatorIndicator`가 파란 물 애니메이션으로 표시한다(나머지는 빨간 물). 리스폰은 이 맵을 다시 로드하므로 맵 안의 몬스터·문·아이템은 초기 상태가 된다. |
| `{능력}Pickup` | 선택. `Assets/Prefabs/Map/FixedMap/AbilityPickup.prefab`(보물상자)을 문처럼 지면 높이(바닥 칸 윗면)에 두고 `_id`(맵 안에서 고유, 배포 후 변경 금지)와 `_ability`(예: `@Data/Ability/Dash.asset`)를 설정한다. `E`로 열면 획득되고, 열린 모습을 0.6초 보인 뒤 알림과 함께 사라진다. 한 번 얻으면 월드 상태에 기록돼 다시 나타나지 않는다. |
| `{장비}Pickup` | 선택. `Assets/Prefabs/Map/FixedMap/EquipmentPickup.prefab`(보물상자)을 지면 높이에 두고 `_id`(맵 안에서 고유, 배포 후 변경 금지)와 장비 정의(`EquipmentDefinition`)를 설정한다. 정의는 `EquipmentCatalog`에 들어 있어야 이어하기 때 수치가 반영된다. `E`로 열면 바로 장착되고 다시 나타나지 않는다. 상자 색은 배치의 `Visual` Animator Controller로 정한다(7절). |
| `ShortcutDoor_To_{대상 맵}` | 선택. 한쪽에서만 여는 지름길 문. `Assets/Prefabs/Map/FixedMap/ShortcutDoor.prefab`을 두 맵에 하나씩 두고 `MapDoor`의 대상 맵·입장 id와 `ShortcutDoorLock._shortcutId`(두 문이 같은 값, 배포 후 변경 금지)를 설정한다. 여는 쪽 문만 `_canOpenFromHere`를 켠다. 잠긴 동안은 `ShortcutDoorSpriteIndicator`가 쇠창살 아치 Sprite로 바꿔 보여 준다. 다른 통과 조건이 필요하면 `DoorLock` 구현 클래스를 추가해 `MapDoor._lock`에 연결한다. |
| `Monsters` | 선택. 몬스터 Prefab(`Assets/Prefabs/Agent/Monster/...`)을 하위에 둔다. Player 연결은 자동이며, 순찰은 배치 위치 기준이다. 비행 몬스터는 감지 반경(5)이 몬스터 위 1칸에서 재므로 지면 위 3칸 이하에 둔다. 체크포인트·입장 위치 근처는 비운다. |
| `Traps` | 선택. 함정 Prefab(`Assets/Prefabs/Trap/...`, `FallingPlatform`)을 하위에 둔다. 가시(`Trap/Spikes/`)는 1칸 단위 `Spikes`를 나란히 두거나 숲·묘지·납골당 가시 Prefab을 쓰고, 복귀 지점을 함께 둔다([가시 복귀 지점](#가시-복귀-지점)). |
| `Boss`·`BossArena` | 보스방에만 둔다. `Boss` 하위에 보스 Prefab을 바닥에 둔다. `MapRoot/BossArena`에 월드 경계를 설정하고 보스 인스턴스의 `BossEncounter`에 연결한다. `BossArena`에 `BossDefeatRecord`(`_id`, 보스 `Health`, 처치 후 체크포인트로 쓸 입장 위치)와 `BossEndingTrigger`(보스 `Health`)를 붙인다. 처치하면 기록 후 엔딩으로 Run이 끝나고, 이후에는 보스가 나타나지 않는다. |
| `BossArena`의 장벽 | `BossArenaBarriers`에 `BossArena`·보스의 `BossEngagement`와 비활성 자식 `LeftBarrier`·`RightBarrier`의 일반 `BoxCollider2D`를 연결한다. 안쪽 면을 전투 구역 양 끝에 맞추고 두께는 바깥으로 둔다. 물리 레이어는 `Wall`, 표시 크기는 구역 높이와 충돌 범위에 맞춘다. |
| `BossArena`의 카메라 | `BossArenaCamera`에 `BossEngagement`, `BossArena`, `BossArenaBarriers`, `MapRoot`를 연결한다. `Center Y`에 교전 중 화면 중심 높이를 지정한다. 보스방을 열어 Play하고 장벽 양 끝에서 Player 추적 범위를 확인한다. |
| `GuideNPC` 등 NPC | 선택. `NPCDialogue`는 같은 오브젝트의 `DialogueSelector` 구현이 고른 대사를 재생한다. 조건 없는 대사도 선택기를 거치며, 능력 해금 여부로 바꿀 때는 `AbilityDialogueSelector`를 쓴다. 오브젝트는 `Interact` 레이어 Trigger 콜라이더를 가져야 상호작용(E)으로 감지된다. |

`MapRoot` 외의 맵 오브젝트는 모두 `MapRoot` 하위에 둔다. 입장 위치는 문 Trigger와 겹치지 않게 1~2칸 떨어뜨린다.

맵 오브젝트끼리의 참조는 Inspector로 할당하고, Player는 `Managers.Instance.Player.CurrentPlayer`로 참조한다. `Find`·`GetComponentsInChildren` 같은 런타임 탐색은 쓰지 않는다. 상주 객체의 이벤트를 구독하면 `OnDisable`에서 해제한다.

## 3. 충돌 지형 Tilemap

- 레이어: `Ground`
- 컴포넌트: Static `Rigidbody2D`, `TilemapCollider2D`(Composite Operation `Merge`), `CompositeCollider2D`
- 충돌 타일: Grid 충돌 타일 `SampleSolid`를 칠한다.
- `GridTileGround` RuleTile은 충돌 형식이 Sprite라 충돌 형상이 생기지 않는다. 그래픽용 Tilemap에만 사용한다.
- 다른 맵과 이어지지 않는 끝은 벽 타일로 막아 Player가 맵 밖으로 나가지 않게 한다.
- `TilemapRenderer`는 끈다. 화면에는 `GroundArt`만 그린다.
- 스크립트로 타일을 바꾸면 저장된 충돌 형상이 예전 그대로 남는다. `TilemapCollider2D`를 껐다 켜고 `RefreshAllTiles`·`ProcessTilemapChanges`·`GenerateGeometry`를 부른 뒤 저장하고, Raycast로 벽 위치를 확인한다.

### 맵 가장자리

- **좌우:** 바닥을 카메라 경계 밖으로 3칸 이상 잇고, 그 끝에 벽을 세운다. `MapEdgeExit`은 경계에서 1칸 바깥, 벽 안쪽에 두고 맵 높이를 모두 덮는다. 벽은 쫓아온 몬스터가 떨어지는 것도 막는다.
- **상하:** 통로 폭에 맞춰 경계에서 2칸 바깥에 둔다. 아래에서 올라오는 맵의 입장 위치는 구멍 위가 아니라 옆 바닥에 둔다. 구멍 위에 두면 다시 떨어져 두 맵을 반복해서 오간다.
- **입장 위치:** 경계에서 1.5칸 안쪽에 둔다.
- **조건이 있는 길:** 가장자리 앞을 장벽으로 막는다.

### 가시 복귀 지점

- 가시 구간 양옆에 `Assets/Prefabs/Map/FixedMap/HazardReturnPoint.prefab`을 하나씩 두고 `HazardReturnPoints` 아래에 모은다. 지나간 쪽으로 돌아가므로 한쪽만 두면 건넌 뒤에 다시 앞으로 돌아간다.
- 가시나 구덩이 끝에서 1칸 이상 떨어진 평평한 땅에, 바닥에서 1칸 위로 둔다. Trigger는 바닥에서 3칸 높이까지 덮는다.
- 떨어지는 발판 위, 적의 순찰 경로, 다른 함정 옆에는 두지 않는다.
- 복귀 지점을 지나지 않았으면 맵의 입장 위치로 돌아간다.

### 표시 Tilemap(`GroundArt`)

- `Grid` 아래에 `Tilemap`·`TilemapRenderer`만 둔다. 레이어 `Default`, 정렬 레이어 `Ground`, 충돌 컴포넌트 없음.
- `Ground`와 같은 칸을 `Assets/Art/Map/FixedMap/Terrain/WOODS_Ground.asset`으로 칠한다. 지형을 고칠 때는 두 Tilemap을 함께 고치고 칸이 같은지 확인한다. 규칙은 [WOODS Ground RuleTile 규칙](../../../BackGround/WOODS_Ground_RuleTile_Draft.md)을 참고한다.
- 픽셀 크기: 셀 크기 1, WOODS PPU 32로 타일 1개가 1 단위다. 캐릭터 Sprite는 PPU 20이라 픽셀 밀도가 다르지만 그대로 둔다. Pixel Perfect Camera는 쓰지 않는다.

## 4. 정렬 레이어

맵 Scene의 렌더러는 아래 정렬 레이어를 쓴다. 뒤에서 앞 순서이며, `Default`는 배경보다 뒤에 그려지므로 맵에서 쓰지 않는다.

| 정렬 레이어 | 대상 |
| --- | --- |
| `BG_Far` | 원경 패럴랙스 레이어 |
| `BG_Mid` | 중경 패럴랙스 레이어 |
| `Landmark` | 충돌 없는 랜드마크·장식 |
| `Ground` | 지형 Tilemap(`TilemapRenderer`) |
| `MapObject` | 문·체크포인트·획득 지점·NPC·함정·보스 전투 장벽 |
| `Monster`·`Boss`·`Player` | 각 Agent Prefab(이미 설정됨) |

`MapDoor`·`MapCheckpoint`·`AbilityPickup`·`EquipmentPickup` Prefab은 `MapObject`로 설정돼 있다. `BackGround_Front`는 기존 환경 Prefab용이라 고정 맵에서 쓰지 않는다.

## 5. 시작 맵 지정

Title 씬 `Managers`의 `AdventureRunManager`에서 `_startMapScene`에 Scene 이름, `_startEntryId`에 입장 id를 설정한다.

## 6. 숲 배경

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

Prefab과 랜드마크의 표시는 자식 SpriteRenderer(`Visual`)가 맡고, 루트의 Collider·스크립트는 표시와 상관없이 그대로 둔다. Sprite는 PPU 32·Point·무압축으로 가져와 정수 배율로만 키운다.

| 대상 | Sprite | 배율 | 애니메이션 |
| --- | --- | --- | --- |
| `MapDoor` | `Castle_ArchOpen` | 1 | 없음 |
| `ShortcutDoor` | 열림 `Castle_ArchOpen`, 잠김 `Castle_ArchBarred` | 1 | 없음 |
| `MapCheckpoint` | Cave `objects_fountain_animated`. 빨간 물 `fountain_5~8`, 파란 물 `fountain_1~4` | 1 | `Checkpoint_Fountain`(`IsCurrent`로 두 상태 전환) |
| `AbilityPickup` | Cave `objects_misc_animated`의 파랑 상자 | 2 | `Chest`(반짝임 반복 → `Open` 트리거로 열기) |
| `EquipmentPickup` | 같은 시트의 빨강 상자(무기), 금색 상자(방어구) | 2 | `Chest_Red`·`Chest_Gold` Override Controller(배치에서 지정) |
| `GuideNPC` | `2_Player/ArmoredWarrior`의 idle 시트 | 1(PPU 20) | `GuideNpc_Idle` |

- Castle Sprite는 `Assets/Art/Map/FixedMap/Objects/Sprites/`에 잘라 둔 PNG이고 피벗이 아래 가운데라 바닥 높이에 그대로 둔다. 원본은 `@tempAssets/1_BackGrounds/Pixel2DCastleTileset/Sprites/Sliced/env_objects.png`이다.
- 애니메이션은 `Assets/Art/Map/FixedMap/Objects/Animations/`의 클립과 Animator Controller다. Animator는 `Visual`에 붙이고 Sprite만 바꾼다. 상자 색은 기본 `Chest` Controller(파랑)의 클립만 바꾼 Override Controller로 만든다.
- 상자의 루트는 지면 높이에 두고, 그림(`Visual`)과 Collider는 0.5칸 위에 있다.
- 랜드마크는 `Landmark_{이름}` 아래 SpriteRenderer(정렬 `Landmark`)로 둔다. 큰 나무는 Cave `trees-trunk-dark_1` ×4, 바위는 `Castle_RockHeap` ×2, 사당 기둥은 `Castle_PillarRune` ×1, 보스방 기둥은 `Castle_PillarIntact`·`Castle_PillarBroken` ×2다. 지역 색을 입힌 맵은 랜드마크에도 지형과 같은 색을 곱한다.
- `@tempAssets/7_UI`의 팩은 교체 예정이라 맵 오브젝트에 쓰지 않는다.

## 8. 검증

1. 작업 중인 맵 Scene을 열고 Play한다. Title을 거쳐 이 맵에서 Run이 바로 시작된다. 특정 입장 위치·체크포인트에서 시작하려면 Hierarchy에서 그 `MapEntryPoint` 오브젝트를 선택한 뒤 Play한다. 선택이 없으면 `MapRoot._entryPoints`의 첫 항목에서 시작한다. Build Settings에 없는 확인용 맵도 연 상태로 Play하고 같은 폴더의 맵끼리 오갈 수 있지만, 게임에서 쓰는 맵은 등록해야 문으로 이동하고 빌드에 포함된다. 저장하지 않은 변경은 Play 전에 저장 여부를 묻는다. 이 기능은 `Tools > Fixed Map > Play From Open Map`으로 끌 수 있다. 처음부터 확인하려면 Title 씬을 열고 Play한다.
2. Hierarchy에 Play 씬과 맵 Scene이 함께 로드되고 맵 Scene이 Active인지 확인한다.
3. Player가 입장 위치에 낙하 없이 서고 좌우 이동·점프가 되는지 확인한다.
4. 맵 양 끝으로 이동해 카메라가 경계 밖(빈 공간)을 비추지 않는지 확인한다.
5. 문 앞에서 `E`로 상호작용해 대상 맵의 입장 위치에 서는지, 돌아오는 문으로 복귀하는지 확인한다. 가장자리는 화면을 벗어난 뒤 이동하는지, 도착 직후 되돌아가지 않는지 양방향으로 확인한다. 가시는 양쪽에서 들어가 닿았을 때 지나온 쪽 복귀 지점에 서는지 확인한다.
6. 보스방이면 완전 진입 시 양 끝 장벽과 카메라 고정, 준비 중 Player 조작, 사망 시 해제를 확인한다. 처치 후 엔딩 메시지와 Title 복귀를 확인한다.
7. Console에 새 오류가 없는지 확인한다.
