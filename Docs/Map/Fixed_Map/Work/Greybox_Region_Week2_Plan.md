# 그레이박스 지역 계획 (2주 차)

## 목표

기획서 4절의 맵 6개를 그레이박스로 만들고 문으로 연결한다. 새 게임에서 시작해 Dash 획득, 갈림길 복귀, 지름길 개방, 보스 처치, 엔딩, Title 복귀까지 한 번에 통과할 수 있게 한다. 지름길 문·보스 처치·안내 NPC 대사는 월드 상태를 읽고 기록한다.

## 설계 결정

- 맵 오브젝트는 1주 차와 같이 월드 상태만 읽고 기록한다. 저장은 `SaveService`가 맡는다.
- 맵 기록 키 `맵 Scene 이름/고유 Id`는 `OneTimePickup`과 보스 기록이 함께 쓰므로 `MapRecordKey`로 모은다. 지름길 문은 두 맵의 문이 같은 상태를 봐야 하므로 맵에 묶이지 않는 `Shortcut/{Id}` 키를 쓴다.
- 문 잠금은 확장 지점으로 두고 `MapDoor`가 추상 `DoorLock`에 통과 여부를 묻는다. 지금 쓰이지 않는 `MapDoor._isLocked`·`SetLocked`는 `DoorLock`으로 대체한다.
- 보스를 처치하면 처치 기록과 함께 보스방 입장 위치를 체크포인트로 등록한다. 이어하기는 보스가 없는 보스방에서 시작한다.
- 엔딩은 기존 Run 종료 흐름(`EndRun` → 클리어 메시지 → Title)을 쓰고 메시지 문구만 엔딩용으로 바꾼다. 엔딩 화면은 3주 차 UI 재제작에서 만든다.
- Goal은 보스 처치로 대체하므로 맵에 배치하지 않는다.
- Dash 전용 길은 지형(점프로는 닿지 않고 Dash로 건너는 간격)으로 만든다. 간격은 Player 최대 점프 거리를 측정해 정한다(`dashDistance` 5).
- 기존 `Map_Start`·`Map_Second`는 이름을 바꿔 맵 1·2로 쓴다. 기존 저장의 체크포인트 맵 이름이 사라지므로 `WorldStateData.CurrentVersion`을 2로 올린다.
- 맵·오브젝트는 기본 2D 도형으로 만들고 교체 후보는 [기획서 6절](../../../GameDesign/Game_Design_Document.md#6-아트사운드)을 따른다.

## 변경 범위

### 맵

| 맵 Scene | 구성 |
| --- | --- |
| `Map_01_Hub` (기존 `Map_Start`) | 시작 위치 `Start`, 체크포인트, 안내 NPC, 맵 2 문, 지름길 문(이쪽은 잠김). 몬스터 없음 |
| `Map_02_Forest` (기존 `Map_Second`) | 지상 몬스터 2, 함정(가시·낙하 발판). 맵 1·3 문 |
| `Map_03_Crossroads` | 체크포인트, 지상 몬스터 1. 맵 2·4 문, Dash 간격 너머 맵 5 문. 간격 아래 구덩이는 가시와 복귀 계단 |
| `Map_04_Shrine` | 비행 몬스터 2, Dash 획득 지점(`Map_02`에서 이동), 어두운 배경색. 맵 3 문만 있음 |
| `Map_05_DashPass` | Dash로 통과하는 함정 구간(톱날·가시), 지상·비행 몬스터, 지름길 문(이쪽에서 열기), 보스방 앞 체크포인트, 맵 3·6 문 |
| `Map_06_BossRoom` | Demon Slime, 맵 5 문 |

- 맵마다 랜드마크 하나(색 구분 기둥·제단 등 기본 도형)를 둔다. 맵 크기는 가로 40~80칸, 이동 시간 기준 맵당 2~3분을 목표로 한다.
- Build Settings 등록, `Title.unity`의 `AdventureRunManager._startMapScene`을 `Map_01_Hub`로 변경한다.

### 코드

| 대상 | 종류 | 역할·변경 |
| --- | --- | --- |
| `MapRecordKey` | 신규, static | 맵 Scene 이름과 Id로 기록 키 생성. `OneTimePickup`이 사용하도록 수정 |
| `DoorLock` | 신규, 추상 MonoBehaviour | 문 통과 허용 여부(`TryPass`) 계약 |
| `MapDoor` | 수정 | `_isLocked` 제거, `DoorLock`이 있으면 통과 허용 시에만 이동 |
| `ShortcutDoorLock` | 신규, `DoorLock` 구현 | 여는 쪽은 처음 통과할 때 개방 기록, 잠긴 쪽은 기록이 없으면 안내 대사 재생 후 막음 |
| `ShortcutDoorIndicator` | 신규 | 개방 기록에 따라 문 표시 색 전환(`World.Changed` 구독) |
| `BossDefeatRecord` | 신규 | 보스 `Health` 사망 시 처치 기록과 보스방 체크포인트 등록. 이미 처치했으면 시작할 때 보스를 끈다 |
| `BossEndingTrigger` | 신규 | 보스 사망 후 지연 시간 뒤 `AdventureRun.EndRun()` 호출 |
| `DialogueSelector` | 신규, 추상 MonoBehaviour | 상황에 맞는 대사 데이터 선택 계약 |
| `AbilityDialogueSelector` | 신규, `DialogueSelector` 구현 | 능력 해금 여부에 따라 기본·해금 후 대사 선택 |
| `NPCDialogue` | 수정 | 고정 대사 대신 `DialogueSelector`가 고른 대사 재생 |
| `WorldStateData` | 수정 | `CurrentVersion` 2 |

### 에셋·오브젝트

| 대상 | 위치 |
| --- | --- |
| `ShortcutDoor.prefab` (MapDoor + `ShortcutDoorLock` + 표시) | `Assets/Prefabs/Map/FixedMap/` |
| `GuideNPC.prefab` (Square, Interact 레이어 Trigger) | `Assets/Prefabs/Map/FixedMap/` |
| 대사 에셋: NPC 기본·Dash 해금 후, 지름길 잠김 안내 | `Assets/Prefabs/@Data/Dialogue/` |
| `GameClear.asset` | 엔딩 문구로 수정 |
| 몬스터·함정·보스 | 기존 Prefab(`Goblin`, `Skeleton`, `FlyingEye`, `DemonSlime`, `Trap/*`, `FallingPlatform`)을 맵에 배치 |

## 핵심 단계

- [x] 1. 맵 골격과 연결: 맵 1·2 이름 변경, 맵 3~6 생성, 지형·입장 위치·문·체크포인트·랜드마크 배치, Build Settings와 시작 맵 변경, 데이터 버전 2. Player 점프 거리를 측정해 맵 3·5의 Dash 간격을 만들고 Dash 획득 지점을 맵 4로 옮긴다. 결과: 모든 문으로 6개 맵을 오가고, 간격은 Dash 없이는 건널 수 없다.
  - Player 이동 값(점프 임펄스 8, 중력 9.81, 공중 이동 4, Dash 5)으로 계산한 점프는 높이 약 3.3칸, 같은 높이 수평 약 6.5칸이다. Dash 간격은 9칸으로 만들었다. 맵 3은 높이 4의 두 발판(왼쪽 x 16~22, 오른쪽 x 32~41) 사이이고 오른쪽 발판 위에 맵 5 문이 있다. 오른쪽 발판은 바닥에서 점프로 오를 수 없다. 맵 5는 깊이 6의 구덩이 두 곳(x 15~23, 45~53)이며 왼쪽 벽의 2칸 계단으로만 빠져나온다.
  - 체크포인트 id는 `Hub`(맵 1)·`Crossroads`(맵 3)·`BossGate`(맵 5)다. 맵 1에는 지름길 문용 입장 위치 `FromDashPass`(x −7), 맵 5에는 `FromHub`(x 67)를 미리 두었다. 맵 5의 카메라 경계는 구덩이를 포함해 y −7부터다. 동굴 사당·보스방은 배경색을 어둡게 했다.
  - 정렬 레이어를 정리했다. `Landmark`(BG_Mid와 Ground 사이)·`MapObject`(Ground와 Monster 사이)를 추가하고 ID가 0으로 손상된 `Deco`·`FG`를 삭제했다. 지형은 `Ground`, 랜드마크는 `Landmark`, 문·체크포인트·획득 지점 Prefab은 `MapObject`를 쓴다. 맵별 렌더링에서 원경·중경·랜드마크·지형·맵 오브젝트·Player 순서로 그려지는 것을 확인했다. 규칙은 맵 Scene 제작 Guide 4절에 있다.
  - 맵은 Editor 스크립트로 생성했다. 타일을 바꾼 뒤 `TilemapCollider2D.ProcessTilemapChanges()`와 `CompositeCollider2D.GenerateGeometry()`를 호출하지 않으면 저장된 충돌 형상이 이전 지형으로 남는다.
  - 검증: 새 게임이 `Map_01_Hub` `Start`에서 시작했다. 문 10개를 모두 지나 대상 입장 위치(오차 0)에 섰고 카메라가 경계 안에 있었다. 맵 3의 왼쪽 발판 끝에서 점프만 하면 바닥으로 떨어졌고, 점프 0.4초 뒤 Dash하면 오른쪽 발판에 올라섰다. 오른쪽 발판 아래에서 점프하면 발판 밑면에 막혔다. 맵 5 구덩이 두 곳 모두 점프만 하면 바닥(y −6)으로 떨어졌고 왼쪽 계단으로 지면에 돌아왔으며, 점프 후 Dash로는 건넜다. 이른 Dash에서도 착지 여유는 발판 끝에서 약 0.8칸이다. Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 2. 지름길 문: `MapRecordKey`·`DoorLock`·`ShortcutDoorLock`·`ShortcutDoorIndicator`와 `MapDoor` 변경, 문 Prefab을 맵 1·5에 배치. 결과: 맵 1 쪽은 잠김 안내, 맵 5 쪽에서 열면 이후 양쪽에서 통과한다.
  - `MapDoor`는 Run이 있을 때 `_lock.TryPass()`를 확인한 뒤 이동한다. 여는 쪽은 상호작용 한 번에 개방을 기록하고 바로 통과한다. 잠긴 쪽 안내 대사는 재생할 때 대화창을 연결하고, 맵이 내려가면 해제한다.
  - `ShortcutDoor.prefab`은 `MapDoor`의 Variant이며 닫힘 색은 회청색, 열림 색은 문 원래 색이다. 맵 1 x −10(`Map_05_DashPass`/`FromHub`, 잠긴 쪽), 맵 5 x 70(`Map_01_Hub`/`FromDashPass`, 여는 쪽)에 두고 Id는 `HubDashPass`다. 안내 대사는 `@Data/Dialogue/ShortcutLocked.asset`("반대편에서 잠겨 있다.", 화자 없음)이다.
  - 대화창 폰트(`LiberationSans SDF`)에 한글이 없어 `Play.unity` 대화창의 이름·본문 텍스트를 `NotoSansKR-Regular SDF`로 바꿨다. Scene 저장 때 TMP 기본 필드가 함께 다시 기록됐다.
  - 검증: 맵 1 쪽 문은 이동하지 않고 안내 대사가 열렸으며(입력 차단, 한글 표시), 대사를 넘기면 닫혔고 기록은 남지 않았다. 맵 5 쪽 문으로 맵 1 `FromDashPass`(오차 0)에 도착했고 기록·저장 파일 갱신과 양쪽 문 열림 색 전환이 일어났다. 이후 맵 1 쪽 문으로 맵 5 `FromHub`에 도착했다. 사망 리스폰과 이어하기(메모리 상태를 비운 뒤)에도 열린 상태였고, 일반 문 이동도 그대로였다. 첫 실행은 Prefab의 대사 참조가 비어 대사가 열리지 않아 참조를 다시 연결한 뒤 통과했다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 3. 몬스터·함정 배치: 기획서 배치표대로 맵 2·3·5에 지상 몬스터, 4·5에 비행 몬스터, 2·5에 함정을 둔다. 결과: 맵 진입·리스폰 시 몬스터가 Player를 추적·공격하고 함정이 피해를 준다.
  - 몬스터는 `MapRoot/Monsters`, 함정은 `MapRoot/Traps`에 둔다. 맵 2: Goblin x 8·x 40(언덕 위), 두 구덩이 바닥 가시 4·5개, 둘째 구덩이 가운데 낙하 발판. 맵 3: Skeleton x 45. 맵 4: FlyingEye (15, 3)·(30, 5). 맵 5: Goblin x 38, FlyingEye (58, 4), Skeleton x 62, 두 구덩이 바닥 가시 7개씩, 톱날 x 30, 가시머리 (66, 6). 체크포인트·지름길 문 주변은 비웠다.
  - 함정 종류는 가시·낙하 발판·톱날·가시머리로 한정했다. `Spikes`·`Saw`·`SpikeHead`·`FallingPlatform` Prefab의 정렬 레이어를 `MapObject`로 바꿨다(다른 Scene 배치 없음). 몬스터·함정 수치는 기존 값이며 6단계 플레이 후 조정한다.
  - 비행 몬스터는 감지 반경(5)이 감지 원점(몬스터 위 1칸)에서 Player 몸통 중심까지라, 높이 4 이상에 두면 지면의 Player를 놓칠 수 있다. 맵 4의 첫 FlyingEye를 y 4에서 3으로 내렸다.
  - 검증: 맵 2~5에 들어가 각 몬스터 옆으로 Player를 옮기자 8마리 모두 추적·공격 상태로 바뀌고 1.5초 안에 Player 체력이 줄었다. 맵 2 몬스터를 처치하면 사라지고 맵을 다시 들어오면 2마리가 되살아났다. 사망 리스폰(체크포인트 없음 → `Map_01_Hub`) 후 새 Player도 추적·공격했다. 가시(맵 2·5 구덩이)·톱날·가시머리·낙하 발판(발판이 떨어지며 아래 가시에 착지)이 모두 피해를 줬고, 맵 5 가시 구덩이에서 계단으로 지면에 돌아왔다. 첫 실행에서 맵 4 첫 FlyingEye 미감지(위 내용), 톱날 옆 위치 오류, 무적 시간 중 사망 시도로 리스폰 미확인이 있었고, 수정 후 두 번째 실행에서 모두 통과했다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 4. 보스방과 엔딩: `BossDefeatRecord`·`BossEndingTrigger`, 맵 6에 Demon Slime 배치, 엔딩 문구 수정. 결과: 처치하면 기록·저장 후 엔딩 메시지와 Title 복귀, 보스전 사망은 맵 5 체크포인트로 복귀하고 보스가 초기화된다.
  - `BossDefeatRecord`는 보스 `Health`를 참조하며, 이미 처치했으면 `Awake`에서 보스를 끈다. 보스가 죽으면 `Map_06_BossRoom/DemonSlime`을 기록하고 `FromDashPass`를 체크포인트로 등록한다. `BossEndingTrigger`는 사망 애니메이션이 끝나 보스가 파괴된 뒤 1초 기다려 `EndRun()`을 호출하므로 기록·저장이 항상 먼저 끝난다.
  - Demon Slime은 `MapRoot/Boss` 아래 (20, 0)에 두고 전투 구역은 Prefab 기본값(12×6, x 14~26)이다. 두 컴포넌트는 `MapRoot/BossEncounter`에 있다. `GameClear.asset`은 화자 없이 "데몬 슬라임을 쓰러뜨렸다." / "숲에 고요가 돌아왔다." / "타이틀로 돌아갑니다."로 바꿨다.
  - 검증: 맵 5 체크포인트(`BossGate`)를 등록한 뒤 보스방 전투 구역에 들어가자 보스가 대기에서 공격으로 바뀌어 0.5초 만에 Player 체력이 10→8이 됐다. 보스 체력을 20까지 깎고 Player가 죽자 맵 5 체크포인트(x 78)로 복귀했고, 보스방 재입장 시 보스 체력은 30이었다. 처치하면 기록·체크포인트 등록·저장 후 보스가 사라지고 처치 3초 뒤 엔딩 메시지 세 줄이 순서대로 나온 다음 Title로 돌아갔다. 이어하기(메모리 상태를 비운 뒤)는 보스가 없는 보스방 `FromDashPass`에서 시작했고 엔딩은 다시 나오지 않았다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 5. 안내 NPC: `DialogueSelector`·`AbilityDialogueSelector`, `NPCDialogue` 수정, NPC Prefab과 대사 에셋을 맵 1에 배치. 결과: Dash 해금 전후 대사가 바뀐다.
  - `DialogueSelector`(추상)는 상황에 맞는 대사 데이터를 고르고, `AbilityDialogueSelector`는 월드 상태(`IAbilityQuery`)의 능력 해금 여부로 해금 전·후 대사를 고른다. `NPCDialogue`는 고정 대사 대신 선택기가 고른 대사를 재생한다. 새 조건(지름길 개방, 보스 처치 등)은 선택기 구현 클래스로 추가한다.
  - `GuideNPC.prefab`(`Prefabs/Map/FixedMap/`)은 `Interact` 레이어 Trigger 콜라이더, `NPCDialogue`, `AbilityDialogueSelector`(Dash)와 연두색 사각형 `Visual`(`MapObject` 정렬)로 구성했다. 대사는 `GuideNPC_Default`(목표·조작·사당 안내 3줄)와 `GuideNPC_DashUnlocked`(Dash 조작·지름길 안내 2줄), 화자는 "안내인"이다. `Map_01_Hub` x 10에 배치했다.
  - 검증: 새 게임에서 NPC와 떨어진 곳(x 5)에서는 상호작용 입력에도 대화가 열리지 않았다. NPC 앞(x 9)에서 실제 상호작용 입력 이벤트를 보내자 대화가 열리고 입력이 막혔으며, 기본 대사 3줄이 순서대로 나온 뒤 닫히고 입력이 풀렸다. Dash 해금 후에는 해금 후 대사 2줄이 나왔다. 대사의 모든 글자(화살표 포함)가 대화 폰트에 있었다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [ ] 6. 통과 확인: 새 게임부터 엔딩까지 한 번 플레이하고 소요 시간과 막히는 지점을 기록한다. 이어하기로 보스 처치 후 상태를 확인한다.
- [ ] 7. 문서: `Work/Result/`에 결과를 정리하고 이 계획을 삭제한다. 맵 Scene 제작 Guide(지름길 문·NPC·보스·몬스터 배치, Goal 제거), 고정 맵·진행 시스템 진행 현황, 마일스톤을 갱신한다.

## 검증 기준

Unity CLI Play 검증(`eval`, Input System 가상 입력, 위치 이동)으로 확인한다. 같은 항목은 최대 3회까지만 실행한다. 검증 중 만든 저장 파일은 삭제한다.

- 단계마다 컴파일 오류와 Console 오류가 없다.
- 새 게임이 `Map_01_Hub`의 `Start`에서 시작하고, 각 문이 대상 맵의 입장 위치로 이동한다. 카메라가 각 맵 경계 밖을 비추지 않는다.
- Dash 없이 맵 3·5의 간격을 건널 수 없고, Dash로는 건널 수 있다. 구덩이에 떨어지면 시작 쪽으로 돌아올 수 있다.
- 지름길 문: 맵 1 쪽은 개방 전 안내 대사가 나오고 이동하지 않는다. 맵 5 쪽에서 통과하면 기록·저장되고, 이후 맵 1 쪽에서도 통과한다. 리스폰·이어하기 후에도 열린 상태다.
- 몬스터는 맵 진입·문 이동·리스폰 후 현재 Player를 추적·공격하고, 처치하면 사라지며 맵을 다시 로드하면 되살아난다. 함정은 Player에게 피해를 준다.
- 보스: 처치하면 기록·체크포인트 등록·저장 후 엔딩 메시지와 Title 복귀가 일어난다. 이어하기는 보스가 없는 보스방에서 시작한다. 보스전 중 사망하면 맵 5 체크포인트로 복귀하고 보스방 재입장 시 보스가 처음 상태다.
- NPC 대사가 Dash 해금 전후로 다르다.
- 새 게임부터 엔딩까지 막힘 없이 통과한다.
