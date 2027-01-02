# 고정 맵 Scene 제작 가이드

새 고정 맵 Scene을 만들거나 수정할 때 사용하는 작업 지침이다. **맵 Scene에는 맵 데이터만 두고, Player·카메라·UI·상주 시스템은 Play 씬에 둔다.** 로드 흐름은 [고정 맵 Scene 로드 구조](../Architecture/Fixed_Map_Scene_Loading_Architecture.md)를 참고한다. 예시는 `Assets/Scenes/Build/Maps/`의 숲 맵이다. 체크포인트·NPC는 F1, 몬스터·함정은 F4, 능력 획득은 F5, 보스방은 F6을 본다.

## 1. Scene 생성과 등록

- `Assets/Scenes/Build/Maps/`에 `{지역}_{맵 번호}.unity`(예: `Forest_F1`)로 만든다.
- Build Settings에 등록한다. 등록되지 않은 Scene은 Unity 로드 오류가 난다. 문·체크포인트의 입장 id가 `MapRoot._entryPoints`에 없으면 `MapRoot` 오류 로그가 남는다.
- 카메라, Global Light, EventSystem, Player, `Managers`를 넣지 않는다. 새 Scene 기본 템플릿에 포함된 카메라·조명은 삭제한다.
- 지형·배경·소품은 `Assets/Art/Map/FixedMap/`의 직접 만든 그림을 쓴다. 그림 규칙과 공용 신호는 [월드 설계서](../../../GameDesign/World_Design.md#맵-디자인), 맵별 부품 이름은 [맵 디자인 결과](../../../GameDesign/Work/Result/Map_Design_Result.md#맵별-scene과-부품)를 따른다.
- 불·등불·안개처럼 여러 맵에 놓는 소품은 `Assets/Prefabs/Map/Environment/`의 `Forest_*`·`Village_*`·`Castle_*` Prefab을 쓴다.

## 2. 필수 구성

| 오브젝트 | 구성 |
| --- | --- |
| `MapRoot` | Scene 루트에 하나만 둔다. `_entryPoints`에 Scene의 `MapEntryPoint`를 모두 할당하고, `_cameraBounds`를 지형 바깥 테두리(벽·바닥 타일 외곽)에 맞춘다. Scene 뷰의 노란 사각형으로 확인한다. |
| `EntryPoint_{id}` | `MapEntryPoint` 컴포넌트와 고유 `_id`. 위치는 지면에서 1칸 위로 둔다. Player는 아래 1.5칸 안의 바닥을 찾아 그 위에 선다. 떨어지며 도착해야 하는 곳은 바닥에서 1.5칸보다 높게 둔다. 시작 맵은 Run 설정 `_startEntryId`(기본 `GameStart`)와 같은 id가 있어야 한다. 문으로 들어오는 위치는 `From{출발 맵}`처럼 이름 짓는다. |
| 지형 | 타일 지형(`Grid/Ground`·`Grid/GroundArt`)이나 구조물 지형(`Solids`·`Structure`)으로 만든다. [3절](#3-지형)을 따른다. |
| `Door_To_{대상 맵}` | `Assets/Prefabs/Map/FixedMap/MapDoor.prefab`. 바닥(지면 윗면)에 두고 `_targetScene`·`_targetEntryId`를 설정한다. 대상 맵에는 돌아오는 문과 입장 위치를 함께 둔다. |
| `Doorway_To_{대상 맵}` | 맵에 문 그림이 이미 있을 때 쓰는 문. `MapDoor`에서 그림만 뺀 `Assets/Prefabs/Map/FixedMap/MapDoorway.prefab`을 문 그림의 가운데 바닥에 둔다. 설정은 `MapDoor`와 같다. |
| `EdgeExit_To_{대상 맵}` | 바깥끼리 이어진 맵의 가장자리. `Assets/Prefabs/Map/FixedMap/MapEdgeExit.prefab`을 두고 `_targetScene`·`_targetEntryId`와 Collider 크기를 설정한다. 배치 규칙은 아래 [맵 가장자리](#맵-가장자리)를 따른다. |
| `Background` | 하위에 레이어 오브젝트를 두고 `MapParallaxLayer`의 `_factor`를 원경일수록 크게 설정한다. [6절](#6-배경)을 따른다. |
| `Checkpoint_{이름}` | 선택. `Assets/Prefabs/Map/FixedMap/MapCheckpoint.prefab`을 입장 위치처럼 지면 바로 위(y = 지면 + 1)에 두고, `MapEntryPoint._id`를 맵 안에서 고유하게 바꾼 뒤 `MapRoot._entryPoints`에 추가한다. 맵에 그려 둔 룬석 그림(`CheckpointRune`)은 지운다. 닿으면 체력이 회복된다. 룬석은 현재 체크포인트일 때만 켜진다. 리스폰은 이 맵을 다시 로드하므로 맵 안의 몬스터·문·아이템은 초기 상태가 된다. |
| `{능력}Pickup` | 선택. 능력마다 만든 Prefab(`WindFeatherPickup`, `GoldenSwordPickup` 등)을 문처럼 지면 높이(바닥 칸 윗면)에 두고 `_id`(맵 안에서 고유, 배포 후 변경 금지)와 `_ability`(예: `@Data/Ability/Dash.asset`)를 설정한다. `E`를 누르면 획득되고, 0.6초 동안 사라지는 모습을 보인 뒤 알림을 띄운다. 한 번 얻으면 월드 상태에 기록돼 다시 나타나지 않는다. |
| `{조각}Pickup` | 선택. 체력 조각은 `HealthShardPickup.prefab`(붉은 보석), 무기 조각은 `GuardedWeaponShard.prefab`(부러진 칼끝)을 두고 `_id`(맵 안에서 고유, 배포 후 변경 금지)를 정한다. `E`를 누르면 바로 강해지고 다시 나타나지 않는다. 무기 조각은 [지키는 적](#지키는-적이-있는-무기-조각)도 연결한다. 놓는 높이는 7절을 따른다. |
| `Doorway_To_{대상 맵}`(지름길) | 선택. 한쪽에서만 처음 여는 문. `Assets/Prefabs/Map/FixedMap/ShortcutDoor.prefab`을 두 맵에 하나씩 두고 `MapDoor`의 대상 맵·입장 id와 `ShortcutDoorLock._shortcutId`(두 문이 같은 값, 배포 후 변경 금지)를 설정한다. 여는 쪽 문만 `_canOpenFromHere`를 켠다. 문의 그림은 맵에 따로 놓고, Prefab의 `ProgressStateObjects`에서 열리기 전에 보일 그림과 열린 뒤에 보일 그림을 연결한다. 여는 쪽 문은 처음부터 열린 그림으로 두고, 그 문의 `ShortcutOpenCondition`과 `ProgressStateObjects`를 뺀다. |
| `Monsters` | 선택. 몬스터 Prefab(`Assets/Prefabs/Agent/Monster/...`)을 하위에 둔다. Player 연결은 자동이며, 순찰은 배치 위치 기준이다. 지상 몬스터는 몸통 Collider 바닥이 지면에 닿는 높이(Goblin은 지면 + 0.045, Mushroom은 지면과 같은 높이)에 둔다. 더 높이 두면 맵에 들어갈 때 떨어지는 모습이 보인다. 비행 몬스터는 감지 반경(5)이 몬스터 위 1칸에서 재므로 지면 위 3칸 이하에 둔다. 체크포인트·입장 위치 근처는 비운다. |
| `Traps` | 선택. 함정 Prefab(`Assets/Prefabs/Trap/...`)과 떨어지는 발판(`Prefabs/Map/Platforms/FallingPlatform/`의 `Forest_FallingLog`, `Village_FallingBoard`, `Castle_CrumblingSlab`)을 하위에 둔다. 새 모양의 발판은 `FallingPlatform`의 Variant로 만든다. `Castle_CrumblingSlab`은 1유닛 간격으로 나란히 놓고, 칸마다 그림(`Castle_CrumbleSlab1`~`4`)을 바꾸며 Collider 윗면을 같은 높이로 맞춘다. 뛰어서 건너야 하는 발판은 같은 높이면 1.7유닛 넘게 띄우거나, 1.5유닛쯤 띄우고 다음 발판을 1유닛 높인다. 1.1유닛 이하의 틈은 걸어서 넘어간다. 가시(`Trap/Spikes/`)는 1칸 단위 `Spikes`를 나란히 두거나 숲·묘지·납골당 가시 Prefab을 쓰고, 복귀 지점을 함께 둔다([가시 복귀 지점](#가시-복귀-지점)). 숲 톱날·화살은 `Forest_CampSaw`·`Forest_CampArrowLauncher`를 쓴다. 톱날은 놓은 자리에서 오른쪽으로 `Travel Distance`만큼 왕복한다. 화살은 `Projectile Speed` × `Projectile Lifetime`만큼 날아가므로 입장 위치까지 닿지 않게 수명을 줄인다. |
| `Boss`·`BossArena` | 보스방에만 둔다. `Boss` 하위에 보스 Prefab을 바닥에 둔다. `MapRoot/BossArena`에 월드 경계를 설정하고 보스 인스턴스의 `BossEncounter`에 연결한다. `BossArena`에 `BossDefeatRecord`(`BossProfile`, 보스 `Health`, 처치 후 체크포인트로 쓸 입장 위치)를 붙인다. `BossDefeatOnLoad`에 같은 프로필과 보스 루트를 연결한다. 처치 기록은 사망 시 저장하고 보스 비활성화는 맵 로드 때만 한다. 엔딩으로 끝나는 최종 보스에는 두 컴포넌트 대신 `BossEndingTrigger`(보스 `Health`)를 붙이고, 보스 앞에 체크포인트를 둔다. 둘을 함께 붙이면 엔딩 전에 나갔을 때 엔딩을 다시 볼 수 없다. 같은 보스 Prefab을 다른 보스로 쓰면 `BossHealthBarSource`와 처치 기록·로드 컴포넌트의 `BossProfile`을 함께 바꾼다. |
| `Progress_{조건}` | 선택. 진행에 따라 맵이 달라질 때 둔다. `ProgressCondition` 구현(예: `BossDefeatedCondition`)과 `ProgressStateObjects`(만족 전·후에 켤 오브젝트)를 붙인다. 배경음도 달라지면 `SceneBgm` 대신 `ProgressSceneBgm`을 쓴다. F6처럼 전투 음악을 쓰면 `Engagement`와 `Battle`을 연결하고 `Before Met`과 `After Met`에 교전 전과 처치 후 음악을 둔다. |
| `BossArena`의 잠금 | `BossArenaLock`의 `Bosses`에 이 구역에서 싸우는 보스의 `BossEngagement`를 순서대로 넣는다. 보스가 하나면 하나만 넣는다. 이어서 싸우는 보스(C5의 거인)는 꺼 둔 채 놓고 마지막에 넣으며, `BossEndingTrigger`에는 마지막 보스의 `Health`를 연결한다. |
| `BossArena`의 장벽 | `BossArenaBarriers`에 `BossArena`·`BossArenaLock`과 비활성 자식 `LeftBarrier`·`RightBarrier`의 일반 `BoxCollider2D`를 연결한다. 안쪽 면을 전투 구역 양 끝에 맞추고 두께는 바깥으로 둔다. 물리 레이어는 `Wall`이며, 벽을 타고 피하는 방(C5, V7)에서는 `Ground`로 한다. 이때 장벽 면이 벽면보다 들어가면 Player가 벽 밑 틈에 끼어 오르지 못하므로, `BoxCollider2D`의 Offset으로 안쪽 면을 벽면에 맞춘다(V7은 0.4유닛). 표시 크기는 구역 높이와 충돌 범위에 맞춘다. 교전할 때 장벽의 높이가 구역 가운데로 옮겨지므로, 문 높이만 막는 장벽은 `BoxCollider2D`의 Offset과 자식 그림의 위치로 문에 맞춘다. 같은 오브젝트에 `BossBarrierSoundEmitter`를 붙이고 `BossEngagement`와 `SFX_BossBarrier`를 연결한다. |
| 보스 처치 연출 | `BossDeathFeedback`에 보스·효과 설정·파편을 연결하고 사망 클립의 붕괴 시점을 지정한다. F6의 `CinderRemains`에는 보스·원본 그림·잔해용 SpriteRenderer를 연결하고 잔해 렌더러는 처음에 끈다. 처치 뒤에도 유품을 남기는 V7은 `BossRemains`에 처치 조건·보스·원본 그림·유품 렌더러를 연결하고, 유품은 사망 모션의 마지막 그림을 넣어 다시 들어왔을 때 보일 자리에 둔다. |
| 처치 뒤 길 안내 | 선택. 보스를 쓰러뜨린 뒤 갈 곳이 보이지 않는 방에 둔다. `CameraFocusShot`과 `BossExitGuide`를 붙인 오브젝트 아래에 비출 위치, 카메라 이동 지점, `ExitLantern.prefab`을 두고, 각 등불의 꺼진 자식 `Light`를 켤 순서대로 넣는다. 비추는 시간은 등불이 모두 켜지는 시간보다 길게 잡는다. |
| `BossArena`의 카메라 | `BossArenaCamera`에 `BossArenaLock`, `BossArena`, `BossArenaBarriers`, `MapRoot`를 연결한다. `Center Y`에 교전 중 화면 중심 높이를 지정한다. 보스는 Player가 입구에 섰을 때 그림 전체가 화면에 들어오는 자리에 놓는다. 이때 화면 왼쪽 끝은 왼쪽 장벽의 바깥 면이고, 16:10의 화면 폭은 16유닛이다. 구역이 넓어 입구에서 보스를 비출 수 없으면 `BossArena`의 `Engage Inset`으로 교전 시작 경계를 안으로 당긴다. 하단 자막은 해당 보스 인스턴스의 `BossHealthBarSource.Show Intro Caption`을 켠다. 보스방을 열어 Play하고 장벽 양 끝에서 Player 추적 범위를 확인한다. |
| `GuideNPC` 등 NPC | 선택. 같은 오브젝트에 `NPCDialogue`와 대사 선택기를 둔다. 조건 없는 대사도 선택기를 거친다. 선택기의 종류는 [대화 구조](../../../UI/Architecture/UI_Architecture.md#대화)에서 고른다. 오브젝트는 `Interact` 레이어 Trigger 콜라이더를 가져야 상호작용(E)으로 감지된다. |

`MapRoot` 외의 맵 오브젝트는 모두 `MapRoot` 하위에 둔다. 입장 위치는 문 Trigger와 겹치지 않게 1~2칸 떨어뜨린다.

맵 오브젝트끼리의 참조는 Inspector로 할당하고, Player는 `Managers.Instance.Player.CurrentPlayer`로 참조한다. `Find`·`GetComponentsInChildren` 같은 런타임 탐색은 쓰지 않는다. 상주 객체의 이벤트를 구독하면 `OnDisable`에서 해제한다.

## 3. 지형

| 방식 | 쓰는 맵 | 충돌 | 표시 |
| --- | --- | --- | --- |
| 타일 지형 | F1~F4, F6, V1, V3, V6 | `Grid/Ground` Tilemap | `Grid/GroundArt` Tilemap |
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
- **조건이 있는 길:** 가장자리 앞을 장벽으로 막는다.

### 가시 복귀 지점

- 가시 구간 양옆에 `Assets/Prefabs/Map/FixedMap/HazardReturnPoint.prefab`을 하나씩 두고 `HazardReturnPoints` 아래에 모은다. 지나간 쪽으로 돌아가므로 한쪽만 두면 건넌 뒤에 다시 앞으로 돌아간다.
- 가시나 구덩이 끝에서 1칸 이상 떨어진 평평한 땅에, 바닥에서 1칸 위로 둔다. Trigger는 바닥에서 3칸 높이까지 덮는다.
- 떨어지는 발판 위, 적의 순찰 경로, 다른 함정 옆에는 두지 않는다.
- 복귀 지점을 지나지 않았으면 맵의 입장 위치로 돌아간다.

### 바닥 소리

- 맵에서 가장 넓은 바닥을 `MapRoot`의 `GroundSurface`에 지정한다. 풀이면 붙이지 않는다.
- 재질이 다른 발판은 묶음 오브젝트(`Platforms` 등)나 발판 하나에 `GroundSurface`를 붙인다. 가까운 쪽이 우선한다.
- 한 덩어리로 합쳐진 `Ground`의 일부만 다르면 `MapRoot/GroundSurfaceZones` 아래에 `GroundSurface` 레이어의 Trigger `BoxCollider2D`와 `GroundSurface`를 둔다. 바닥 윗면을 아래위로 덮어야 하며(윗면 −0.3~+0.6), 폭은 그림에 맞춘다.
- 에셋은 `Assets/Prefabs/@Data/GroundSound/`의 풀·흙·돌·나무·물 다섯 가지다. 찾는 순서는 [사운드 구조](../../../Sound/Architecture/Sound_Architecture.md#바닥-고르기)에 있다.

### 표시 Tilemap(`GroundArt`)

- `Grid` 아래에 `Tilemap`·`TilemapRenderer`만 둔다. 레이어 `Default`, 정렬 레이어 `Ground`, 충돌 컴포넌트 없음.
- `Ground`와 같은 칸을 `Assets/Art/Map/FixedMap/Terrain/`의 RuleTile로 칠한다. 지형을 고칠 때는 두 Tilemap을 함께 고치고 칸이 같은지 확인한다.
- 숲은 `Forest_Ground`, 마을은 `Village_Ground`(V1)·`Village_Dusk_Ground`(V3)·`Village_Night_Ground`(V6)를 쓴다. 마을의 돌바닥은 `PlazaArt` Tilemap에 같은 시간대의 `*_Plaza`로 칠한다.
- 픽셀 크기: 셀 크기 1, PPU 32로 타일 1개가 1 단위다. Pixel Perfect Camera는 쓰지 않는다.

### 구조물 지형(`Solids`·`Structure`)

- 충돌은 `Solids` 아래 `BoxCollider2D`로 두고 레이어는 `Ground`로 한다. 크기는 그림의 밟는 면과 벽면에 맞춘다. F5와 FT는 묶음 이름이 `Ground`다.
- Player는 `Ground` 레이어의 벽만 탄다. 벽 그림이 없는 화면 끝, 길을 막는 투명 벽, 타고 오르면 구간을 건너뛰는 면은 `Wall` 레이어에 둔다. 면이 Tilemap이나 보이는 구조물에 포함돼 레이어를 나눌 수 없으면, 그 앞에 0.05유닛 나온 얇은 `BoxCollider2D`를 `UnclimbableEdges` 아래(움직이는 구조물은 그 자식)에 둔다.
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

`MapDoor`·`MapCheckpoint`와 획득 지점 Prefab은 `MapObject`로 설정돼 있다.

## 5. 시작 맵 지정

Title 씬 `Managers`의 `AdventureRunManager`에서 `_startMapScene`에 Scene 이름, `_startEntryId`에 입장 id를 설정한다.

## 6. 배경

`Background` 아래 레이어마다 오브젝트 하나에 `MapParallaxLayer`를 두고, 원경 Sprite는 `Assets/Art/Map/FixedMap/Backgrounds/{지역}/`에서 고른다. 하늘은 `_factor`를 가장 크게, 가까운 숲이나 지붕은 작게 둔다. 값과 배치는 분위기가 같은 맵에서 가져온다.

| 배경 | 예시 맵 |
| --- | --- |
| 밝은 숲 / 어두운 숲 | F1 / F3 |
| 마을 저녁 / 해질녘 / 밤 | V1 / V3 / V6 |
| 성 저녁놀 / 성벽 밤 / 창밖 | C1 / C2 / C4 |

- 창밖만 보이는 실내는 `_factor`를 작게 둔다. 크게 두면 원경이 창틀 밖으로 밀려난다.
- 창이 없는 실내(F5, V2, V4, V7)는 원경 레이어를 두지 않는다.

## 7. 오브젝트 표시

2차 맵의 문은 그림 위에 `MapDoorway`를 둔다. 레버는 아래 [레버와 연동 대상](#레버와-연동-대상)을 따른다. 아래 표는 Prefab의 현재 표시다.

Prefab과 랜드마크의 표시는 자식 SpriteRenderer(`Visual`)가 맡고, 루트의 Collider·스크립트는 표시와 상관없이 그대로 둔다. Sprite는 PPU 32·Point·무압축으로 가져와 정수 배율로만 키운다.

| 대상 | Sprite | 배율 | 애니메이션 |
| --- | --- | --- | --- |
| `MapDoor` | 없음. 그림이 필요하면 `Visual`에 넣는다 | — | 없음 |
| `ShortcutDoor` | 없음. 맵에 놓은 문 그림을 쓴다 | — | 없음 |
| `MapCheckpoint` | 룬석 `Checkpoint_RuneStone`, 빛 `Checkpoint_RuneLight` | 1 | `Checkpoint_Rune` |
| `AbilityPickup` | 없음. `WindFeatherPickup`의 원본이며 그림과 Controller는 Variant에서 넣는다 | — | `Open` 트리거로 사라지는 상태가 있는 Controller |
| `HealthShardPickup` | 붉은 보석(`Village_HouseInReward`)과 오라(`HealthShard_Aura`) | 1 | `Village_Relic` Controller를 쓰고 보석 밑면이 루트 위치다. 바닥에서는 0.4 위에, 받침 위에서는 받침 높이에 둔다. 그리기 순서는 벽·가림막보다 뒤로 맞춘다 |
| `WeaponShardPickup` | 부러진 칼끝(`WeaponShard`)과 푸른 오라(`WeaponShard_Aura`) | 1 | `HealthShardPickup`과 같은 Controller와 높이를 쓴다. 맵에는 이 Prefab을 담은 `GuardedWeaponShard`를 둔다 |
| `GuideNPC` | 사제 `Priest_Idle_Sheet`. 발밑이 루트 위치이고 왼쪽을 본다. 오른쪽을 보게 하려면 배치에서 `Visual`의 Flip X를 끈다 | 1(PPU 32) | `Priest_Anim` |
| `Merchant`·`Gravekeeper` | `GuideNPC`의 Variant. 그림과 대사만 다르고, 맵 소품에 가려지지 않도록 그리기 순서가 10이다 | 1(PPU 32) | `Merchant_Anim`·`Gravekeeper_Anim` |

- 오브젝트 Sprite는 `Assets/Art/Map/FixedMap/Objects/Sprites/`에 둔다.
- 애니메이션은 `Assets/Art/Map/FixedMap/Objects/Animations/`의 클립과 Animator Controller다.
- `@tempAssets/7_UI`의 UI 팩 그림은 맵 오브젝트에 쓰지 않는다.

### 지키는 적이 있는 무기 조각

1. `GuardedWeaponShard`를 놓고 자식 `Pickup`의 `UpgradePickup._id`와 루트 `GuardDefeatRecord._id`를 정한다. 둘 다 저장 키이며 서로 달라야 한다.
2. `GuardDefeatRecord._guards`에 같은 맵의 지키는 적을 넣는다. 한 번 들어와서 모두 쓰러뜨려야 기록되고, 그 뒤에는 다시 싸우지 않아도 된다.
3. 카메라 시간은 루트의 `CameraFocusShot`에서 정한다. Prefab을 고치면 모든 맵에, 배치를 고치면 그 맵에만 적용된다. 빛이 퍼지는 시간과 소리는 `PickupSealReveal`에 있다. 잠긴 동안의 깜빡임은 자식 `Sealed`의 Animator, 상호작용했을 때의 문구는 `SealedPickupNotice`에 있다.
4. 연출 동안 Player는 움직일 수 없지만 피해는 받는다. 다른 적이나 함정이 닿는 곳에는 두지 않는다.

상호작용은 반경 2칸 안이면 지형에 막혀 있어도 대상을 찾지만, 땅을 딛고 있을 때만 작동한다. 숨은 보상은 아래층이나 벽 너머에 서 있는 Player에게서 2칸보다 멀리 둔다.

### 레버와 연동 대상

예시는 F4 목책 문(위로 이동)과 C3 도개교(회전)다.

- **레버:** 당기기 전 그림에 `Interact` 레이어 Trigger와 `Lever`를 붙이고 `_leverId`를 정한다. Id는 게임 전체에서 겹치지 않게 맵 이름으로 시작한다(예: `F4_PalisadeGate`). 당긴 뒤 그림은 꺼 둔다. Trigger는 손잡이 높이에 두어 아래 발판에서 당겨지지 않게 한다.
- **조건:** `Progress_{조건}` 오브젝트에 같은 Id의 `LeverPulledCondition`을 붙인다. 다른 맵의 레버도 같은 방법으로 확인한다.
- **켜고 끄기:** `ProgressStateObjects`의 만족 전에 당기기 전 그림과 막는 충돌을, 만족 후에 당긴 뒤 그림을 넣는다. 충돌은 그림과 따로 두며 당기는 순간 바뀐다.
- **움직임:** `ProgressMover`에 움직일 그림과 닫힌·열린 자세의 빈 오브젝트를 연결한다. 부모 기준 값을 쓰므로 빈 오브젝트는 대상과 같은 부모 아래에 둔다. 맵에 들어올 때는 움직임 없이 맞춘다.
- **소리:** `ProgressMover`가 있는 오브젝트에 `ProgressMoverSoundEmitter`를 붙이고 Cue를 연결한다. 나무 문은 `SFX_Gate`, 쇠창살은 `SFX_Portcullis`, 도개교는 `SFX_Drawbridge`다. 쿵 하고 멎는 순간이 움직이는 시간(문 0.9초, 다리 0.7초)에 맞춰져 있어 `Duration`을 바꾸면 소리도 다시 맞춘다. 레버의 `_pullSound`는 `SFX_Lever`를 쓴다. 한 장치에 `ProgressMover`가 여러 개면 하나에만 붙인다.
- **회전:** 회전축에 빈 오브젝트를 두고 그림을 그 자식으로 넣는다. 함께 움직이는 부품은 회전축의 자식으로 두고 `ProgressMover`를 하나 더 붙인다. 시간과 `Ease`는 같게 한다.
- **밧줄처럼 길이가 변하는 그림:** 움직이는 그림의 자식으로 두고 가장 긴 길이로 고정한 뒤 `SpriteMask`로 넘치는 부분을 가린다.

- **레버로 열리는 문:** 레버가 있는 쪽은 `MapDoorway`를 만족 후에 넣어 열린 뒤에만 켠다. 반대쪽은 `MapDoorway`에 `ConditionDoorLock`을 붙이고 조건, 안내 대사, 잠긴 소리(`SFX_Locked`)를 연결한 뒤 `MapDoor._lock`에 넣는다. 예시는 C3와 C1의 성문이다.
- **능력으로 열리는 문:** `Progress_{조건}`에 `AbilityUnlockedCondition`을 붙이고 문에는 `ConditionDoorLock`을 붙인다. 예시는 V2 뒷문이다. 맵을 바로 Play하면 모든 능력을 가진 채 시작하므로 열린 상태로 보인다.

### 부서지는 벽

예시는 F2와 V4의 숨은 방이다.

- 금 간 벽 그림과 숨은 방을 가리는 그림은 `State_Closed` 아래에, 방 안 그림은 늘 켜 두는 오브젝트에 둔다.
- `BreakableWall` Prefab을 막을 자리에 놓고 루트의 Scale로 크기를 맞춘다. 위치는 벽의 가운데다. 피격 범위와 막는 충돌, 파편 범위가 함께 커진다.
- 자식 `Body`의 `_id`를 맵 안에서 겹치지 않게 정한다. 루트의 `ProgressStateObjects` 만족 전 목록에 `State_Closed`를 더한다.
- 무너지는 그림과 작은 파편은 벽 그림마다 따로 있다. 마을 벽은 `BreakableWallFeedback`의 `Break Effect`를 `WallBreak_Village`로, 자식 `Debris`의 Material을 `WallChips_Village`로 바꾼다. 기본값은 숲 벽이다. 벽 그림이 새로 생기면 두 그림도 새로 만든다.

## 8. 검증

1. 작업 중인 맵 Scene을 열고 Play한다. Title을 거쳐 이 맵에서 Run이 바로 시작된다. 특정 입장 위치·체크포인트에서 시작하려면 Hierarchy에서 그 `MapEntryPoint` 오브젝트를 선택한 뒤 Play한다. 선택이 없으면 `MapRoot._entryPoints`의 첫 항목에서 시작한다. Build Settings에 없는 확인용 맵도 연 상태로 Play하고 같은 폴더의 맵끼리 오갈 수 있지만, 게임에서 쓰는 맵은 등록해야 문으로 이동하고 빌드에 포함된다. 저장하지 않은 변경은 Play 전에 저장 여부를 묻는다. 이 기능은 `Tools > Fixed Map > Play From Open Map`으로 끌 수 있다. 이렇게 시작하면 모든 능력이 해금되며, 해금 전 상태를 보려면 `Tools > Fixed Map > Start With All Abilities`를 끈다. 처음부터 확인하려면 Title 씬을 열고 Play한다.
2. Hierarchy에 Play 씬과 맵 Scene이 함께 로드되고 맵 Scene이 Active인지 확인한다.
3. Player가 입장 위치에 낙하 없이 서고 좌우 이동·점프가 되는지 확인한다.
4. 맵 양 끝으로 이동해 카메라가 경계 밖(빈 공간)을 비추지 않는지 확인한다.
5. 문 앞에서 `E`로 상호작용해 대상 맵의 입장 위치에 서는지, 돌아오는 문으로 복귀하는지 확인한다. 가장자리는 화면을 벗어난 뒤 이동하는지, 도착 직후 되돌아가지 않는지 양방향으로 확인한다. 가시는 양쪽에서 들어가 닿았을 때 지나온 쪽 복귀 지점에 서는지 확인한다.
6. 보스방이면 완전 진입 시 양 끝 장벽과 카메라 고정, 준비 중 Player 조작, 사망 시 해제를 확인한다. 처치 후 진행 변화(F6)나 엔딩 메시지와 Title 복귀(C5)를 확인하고, 다시 들어와 보스가 없는지 확인한다.
7. 걸으며 발걸음 소리가 바닥 그림과 맞는지, 바닥이 바뀐 다음 걸음부터 달라지는지 확인한다.
8. Console에 새 오류가 없는지 확인한다.
