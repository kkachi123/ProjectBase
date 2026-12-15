# 교체와 마감 계획 (4주 차)

## 목표

그레이박스 지역의 지형·배경·오브젝트와 임시 사운드를 최종 에셋으로 바꾸고, 처음 하는 플레이어의 플레이테스트로 분량·밸런스·버그를 정리한다. 기간(2026-12-31 ~ 2027-01-09) 안에 처음부터 엔딩까지 통과하는 PC 빌드와 플레이 영상을 만든다.

## 현재 구조

- **지형:** 맵 6개는 셀 크기 1인 `Grid`의 `Ground` Tilemap 하나가 충돌과 표시를 함께 맡는다(충돌 타일 `SampleSolid`, 정렬 레이어 `Ground`). `Art/Map/FixedMap/Terrain/WOODS_Ground` RuleTile(karsiori WOODS, PPU 32, Point)은 만들어져 있지만 실제 Tilemap에서 검증하지 않았다. 경사 Sprite(`WOODS_29–44`)는 규칙에 없다.
- **픽셀 크기:** Player Sprite는 PPU 20(약 1.7×1.9 단위)이고 WOODS 타일은 PPU 32다.
- **배경:** 맵마다 `Background`의 `Far`·`Mid`(`MapParallaxLayer`)가 단색 Square다. 후보 에셋은 karsiori `Backgrounds`(배경·숲 4겹·수풀·덩굴)와 `Free Pixel Art Forest` 레이어다.
- **오브젝트:** 문·지름길 문·체크포인트·능력·장비 획득 지점·안내 NPC는 기본 도형이다. 프로젝트에 이 대상용 픽셀 Sprite는 없고, 아이콘 팩 `SkymonIconPackFree`(장비·능력 아이콘)만 있다.
- **사운드:** `SoundCue` 17개(효과음 12, 배경음 5)가 `Audio/Placeholder/`의 임시 클립을 쓴다. 프로젝트에 최종 사운드 소스는 없다. 연결하지 않은 재생 지점은 발걸음·착지, 몬스터·보스의 공격·피격·사망, 보스 등장, 함정, UI 취소다.
- **빌드:** Build Settings에 쓰지 않는 랜덤 맵 Scene `InGame`·`InGameChunk`가 들어 있다. 제품 이름 `ProjectBase`, 회사 `DefaultCompany`, Windows x64 Mono, 1920×1080 전체 창이다. `.gitignore`에 빌드 출력 폴더가 없다.
- **분량:** 3주 차 제작자 통과 시간은 약 5분이다(기획서 목표 15~20분).
- **SPUM:** 캐릭터 제작 툴 SPUM 1.8.9가 `@tempAssets/6_Tools/SPUM`에 있다. 캐릭터는 부위별 Transform 계층과 SpriteRenderer로 이뤄지고, 이미지·애니메이션을 `Resources`에서 불러온다(PPU 32, 기본 왼쪽 방향). 저장 경로 기본값 `Assets/SPUM/Resources/Units/`는 실제 폴더와 다르다. `Resources/Addons/`에 컨셉별 캐릭터 Prefab과 클립 묶음이 있다. 게임에는 Title 기사로만 쓴다.

## 설계 결정

- **픽셀 크기:** 셀 크기 1과 WOODS PPU 32를 유지해 타일 1개를 1 단위로 쓴다. 캐릭터(PPU 20)와의 픽셀 밀도 차이는 허용하고, 충돌·이동 수치와 맵 배치는 바꾸지 않는다. Pixel Perfect Camera는 쓰지 않는다.
- **지형 표시 분리:** 충돌용 `Grid/Ground`는 그대로 두고 TilemapRenderer만 끈다. 표시용 `Grid/GroundArt` Tilemap(충돌 없음, 정렬 레이어 `Ground`)에 `Ground`와 같은 셀을 `WOODS_Ground`로 칠한다. 칠하기는 Unity CLI로 한 번 실행하고 코드는 남기지 않는다. 이후 지형을 고칠 때는 두 Tilemap을 함께 고친다.
- **배경:** karsiori 레이어를 `Far`·`Mid` 패럴랙스에 넣는다. 동굴 사당(4)·보스방(6)은 같은 에셋에 어두운 색(SpriteRenderer·Tilemap 색)을 입혀 구분한다.
- **오브젝트:** `@tempAssets`의 Castle·Cave 시트로 각 Prefab의 표시용 자식 SpriteRenderer와 맵 랜드마크를 바꾼다. 동작 오브젝트와 충돌 크기는 그대로 둔다. 애니메이션 시트가 있는 대상은 반복 클립을 Animator로 재생한다. 교체 예정인 `7_UI` 팩(`SkymonIconPackFree` 등)은 쓰지 않는다. 지름길 문은 잠김·열림을 색 대신 Sprite로 바꿔 보여 준다.
- **사운드:** 사용자가 `@tempAssets/9_Sound/`에 넣은 팩(Fantasy Music Suite, Ancient Game, Empire Game, Footsteps Pack Expanded)의 클립을 복사하지 않고 각 `SoundCue`가 직접 참조한다(아트 에셋과 같은 방식). 클립이 없는 Cue는 임시 클립을 유지하고 결과에 남긴다. 모든 Cue를 바꾸면 `Audio/Placeholder/`를 삭제한다. 연결하지 않은 재생 지점은 클립이 준비된 항목만 연결한다. 효과음은 거리와 상관없이 같은 크기로 나므로, SpikeHead는 화면에 보일 때만 소리를 낸다. 맞는 클립이 없는 톱날 회전음은 연결하지 않고, 지름길 문 열림음은 맵 다듬기 기간에 문 그래픽과 함께 넣는다.
- **진행 순서:** UI 디자인(4) → SPUM Player 교체(5) → 사운드 마무리(6) 순서로 한 단계씩 진행해, 두 작업이 `Title`·`Play` Scene을 동시에 수정하지 않게 한다.
- **UI:** uGUI 구조와 키보드 조작(첫 버튼 선택, 방향키·Enter, 확인 창 탐색 명시), `UIButtonSound`, `NotoSansKR-Regular SDF`는 유지한다. 화면 배치·외형 규칙은 [UI 화면 구조](../../UI/Architecture/UI_Architecture.md#외형-규칙)에 있다. 외형은 `7_UI`의 `Artsystack - Fantasy RPG GUI`, 아이콘은 `RPG Icons Pixel Art`를 쓴다. 픽셀 Sprite는 Point·무압축, 정수 배율로 쓴다.
- **SPUM:** Player·몬스터·보스·NPC를 SPUM 캐릭터로 바꾸는 작업은 [SPUM 캐릭터 교체 계획](../../Character/Work/SPUM_Character_Replacement_Plan.md)을 따른다. 4주 차에는 그 계획의 1·2단계(연결 방식 시험, Player 교체)를 하고, 몬스터·보스·NPC 교체는 빌드 뒤 다듬기 기간에 한다.
- **분량:** 처음 하는 플레이어 1명 이상의 통과 시간을 잰 뒤, 수치 조정·콘텐츠 추가·기획서 분량 수정 중 대응을 사용자가 정한다. 대응 작업은 정한 내용에 맞춰 이 계획에 추가한다.
- **빌드:** Build Settings에서 `InGame`·`InGameChunk`를 빼고(Scene과 코드는 보존), `Builds/Windows/`에 빌드하며 `Builds/`를 `.gitignore`에 넣는다.
- **우선순위:** 빌드와 처음부터 엔딩까지의 통과가 교체보다 먼저다. 기간 안에 교체를 다 못 하면 남은 대상은 그레이박스로 빌드하고 다듬기 기간으로 넘긴다.

## 변경 범위

### 코드

| 대상 | 종류 | 역할·변경 |
| --- | --- | --- |
| `PlayerSoundEmitter` | 수정 | 착지(낙하 → 지상 상태 진입), 지상 이동 중 일정 간격 발걸음 |
| `MonsterSoundEmitter` | 신규 | 몬스터·보스 공격(`AttackState` 계열 진입. FlyingEye에는 `AgentMeleeHitHandler2D`가 없다)·피격·사망 효과음. 종류별 Cue는 Prefab에서 지정 |
| `OneTimePickup` | 수정 | 닿으면 획득하던 방식을 상호작용(E) → 여는 애니메이션 → 지연 뒤 알림·사라짐으로 변경 |
| `CheckpointAnimatorIndicator` | 신규 | 현재 체크포인트 여부를 Animator 파라미터로 넘김. 색을 바꾸던 `CheckpointIndicator`를 대신하고 삭제 |
| `ShortcutDoorSpriteIndicator` | 신규 | 지름길 문 개방 여부에 따라 표시 Sprite 교체. 색을 바꾸던 `ShortcutDoorIndicator`를 대신하고 삭제 |
| `BossEngageSoundEmitter` | 신규 | 보스의 교전 시작(`BossEngagement`, Player의 전투 구역 진입)에 등장 효과음 1회 |
| `SpikeHeadTrap`·`FallingPlatform` | 수정 | 내리찍기를 마칠 때(화면에 보일 때만)·밟혀 무너지기 시작할 때 효과음 |
| `PauseController` | 수정 | `Esc`로 화면을 닫을 때 UI 취소 효과음. 취소·뒤로 버튼은 `UIButtonSound`의 결정 Cue를 `UI_Cancel`로 지정 |

### 에셋·Scene·설정

| 대상 | 내용 |
| --- | --- |
| 맵 Scene 6개 | `Grid/GroundArt` 추가, `Ground` 렌더러 끄기, 배경 레이어 교체, 맵 4·6 색 조정 |
| `WOODS_Ground` | 첫 맵에서 드러난 규칙 오류 보정 |
| 오브젝트 Prefab | `MapDoor`·`ShortcutDoor`·`MapCheckpoint`·`AbilityPickup`·`EquipmentPickup`·`GuideNPC`의 표시용 자식 Sprite·Animator |
| 오브젝트 아트 | `Art/Map/FixedMap/Objects/`의 Castle 오브젝트 Sprite와 반복 애니메이션 클립·Controller |
| 사운드 | `@tempAssets/9_Sound/` 클립의 Import 설정, `SoundCue` 클립 교체와 신규 Cue, `Audio/Placeholder/` 삭제 |
| 사운드 연결 | Player·몬스터·보스·함정 Prefab의 Cue, `Play`·`Title` Scene의 일시정지·취소 버튼 Cue |
| UI 화면 | `Title`·`Play` Scene의 Canvas와 UI Sprite, 보스 체력 바. 세부 내용은 [UI 디자인 수정 결과](../../UI/Work/Result/UI_Design_Revision_Result.md)에 있다 |
| SPUM Player | [SPUM 캐릭터 교체 계획](../../Character/Work/SPUM_Character_Replacement_Plan.md) 1·2단계의 시험 Scene, `Art/Character/`의 캐릭터·클립·Controller, Player Prefab의 표시 자식, `Title` Scene의 기사, SPUM Scene의 `SPUM_Manager` 저장 경로 값 |
| 빌드 설정 | Build Settings Scene 목록, PlayerSettings 제품·회사 이름, `.gitignore` |
| 문서 | 맵 Scene 제작 Guide(픽셀 크기, `GroundArt` 규칙), 분야 진행 현황, 결과 문서, 마일스톤 |

## 핵심 단계

- [x] 1. 첫 맵 교체와 기준 확정: 거점(1)에 `GroundArt`·`WOODS_Ground`와 배경을 적용하고 RuleTile 규칙을 보정한다. 결과: 거점의 지형 경계·모서리가 맞게 그려지고 충돌은 그대로이며, 사용자가 화면을 보고 픽셀 크기와 배경 구성을 확정한다.
  - 기존 `WOODS_Ground` 규칙(9개)은 Sprite 번호가 실제 그림과 맞지 않고 윗면 규칙이 없어, 상하좌우 네 이웃 조합 16개 규칙으로 다시 만들었다(Collider Type `None`). 규칙표는 [WOODS Ground RuleTile 규칙](../../BackGround/WOODS_Ground_RuleTile_Draft.md)에 있다. 경사·안쪽 모서리 타일은 쓰지 않는다.
  - `Map_01_Hub`: `Grid/GroundArt`에 `Ground`와 같은 205칸을 칠하고 `Ground` 렌더러를 껐다. `Background`의 단색 Square 32개를 지우고 karsiori 레이어 5개(하늘 1, 숲4 0.8, 숲3 0.65, 숲2·덩굴 0.5, 수풀 0.35)를 배율 4/3, Tiled 모드로 넣었다. 배경 PNG 7장의 Mesh Type을 `Full Rect`로 바꿨다. 큰 나무 랜드마크와 오브젝트는 3단계에서 다룬다. 구성 규칙은 맵 Scene 제작 Guide 3·6절에 적었다.
  - 검증: `GroundArt`와 `Ground`의 칸 불일치 0, `Ground` 칸 위치는 변경 전과 같았다. Play에서 바닥(y 0.86)·발판 두 곳(2.85, 4.85)에 착지했고, 체크포인트 등록, 지름길 문 잠김 대사, 문 이동(맵 2)이 동작했다. Console 오류 0건, 첫 실행에서 통과했다. 사용자의 저장 파일은 검증 전에 백업하고 검증 후 되돌렸다.
  - 2026-12-10 사용자가 화면을 보고 픽셀 크기(타일 PPU 32 유지, 캐릭터 PPU 20과의 밀도 차이 허용)와 배경 구성을 확정했다.
- [x] 2. 나머지 맵 교체: 맵 2~6에 1단계 방식을 적용하고 맵 4·6의 색을 조정한다. 결과: 6개 맵의 지형·배경이 교체되고 기존 경로를 그대로 통과한다.
  - 맵 2~6에 1단계와 같은 `GroundArt`(258·248·217·622·168칸)와 배경 레이어 5개를 적용했다. 배율은 모두 4/3이고, 경계 높이가 16인 맵 5는 배경이 세로로 카메라를 0.7(하늘 1) 따라간다. 동굴 사당(4)은 보라, 보스방(6)은 붉은 색을 배경·지형 색에 곱했다. 랜드마크(바위·표지판·기둥)는 3단계에서 다룬다.
  - 검증: 맵마다 `GroundArt`와 `Ground`의 칸이 같고 `Ground` 칸 위치는 변경 전과 같았다. Play에서 맵 2~6 입장 위치(y 0.86), 맵 2 구덩이(-1.14), 맵 3·4 발판(4.85, 5.86), 맵 5 두 구덩이 바닥(-5.14)과 계단(-3.14)에 착지했다. 맵 2 평지·언덕은 Goblin과 접촉해 움직이는 중에 기록돼 착지 값이 흔들렸다. 게임 Console 오류 0건이었다(Play 진입 중 CLI 재접속으로 Pipeline 서버 오류 2건이 남았다). 저장 파일은 백업 후 되돌렸다.
  - 2026-12-10 사용자가 화면을 보고 사당·보스방 색을 지금 값으로 확정했다.
- [x] 3. 오브젝트 교체: 준비된 Sprite로 문·체크포인트·획득 지점·NPC의 표시를 바꾼다. 결과: 대상이 그레이박스 도형 없이 보이고 상호작용 범위는 그대로다.
  - 문은 Castle 열린 아치, 지름길 문의 잠김은 쇠창살 아치(창살을 바닥까지 늘려 가공), 체크포인트는 Cave 분수 석상, 획득 지점은 Cave 보물상자(Dash 파랑, 무기 빨강, 방어구 금색), 안내 NPC는 `ArmoredWarrior`로 바꿨다. 분수·상자·NPC는 Animator로 움직인다.
  - 지름길 문은 `ShortcutDoorSpriteIndicator`가 잠김 Sprite와 원래 Sprite를 바꿔 보여 주고, `ShortcutDoorIndicator`는 삭제했다. 획득 지점은 루트 SpriteRenderer를 자식 `Visual`로 옮기고 루트 배율 0.6을 Collider 크기 0.6으로 옮겨 실제 판정 크기를 유지했다.
  - 랜드마크: 거점 큰 나무(Cave 나무 ×4), 맵 2 바위 더미(×2), 맵 4 룬 기둥(×1), 맵 5 돌 아치(×2), 맵 6 기둥(온전한 것·부서진 것 ×2)으로 바꿨다. 맵 4·6은 지형과 같은 색을 곱했다. 맵 3 표지판은 맞는 Sprite가 없어 그레이박스로 남겼다.
  - Castle 시트는 16px 타일 단위로만 잘려 있어, 쓸 오브젝트 7개를 `Art/Map/FixedMap/Objects/Sprites/`에 PNG로 잘라 넣었다(PPU 32, Point, 피벗 아래 가운데). Cave 시트 3장은 PPU 32·Point·무압축으로 바꿨다. 배치 규칙은 맵 Scene 제작 Guide 7절에 적었다.
  - 검증: Prefab의 실제 Collider 크기·위치와 스크립트 값, `Ground` 칸이 변경 전과 같았다. Play에서 분수·상자 3개·NPC의 Sprite가 시간에 따라 바뀌었고, 문 이동, 체크포인트 활성 색, 지름길 문 잠김 대사와 개방 뒤 열린 아치 표시, 무기·Dash 획득, NPC 대화가 동작했다. NPC 대화는 첫 실행에서 상호작용 범위 밖으로 이동시킨 검증 오류로 실패해 두 번째에 통과했다. 게임 Console 오류 0건이었다. 저장 파일은 백업 후 되돌렸다.
  - 사용자 확인 후 수정: 분수가 파란 물·빨간 물 프레임을 섞어 흐르던 것을 현재 체크포인트면 파란 물, 아니면 빨간 물로 나눴다(`CheckpointAnimatorIndicator`, `CheckpointIndicator` 삭제). 상자는 닿으면 얻던 방식을 `E` 상호작용으로 바꿔, 여는 2프레임을 재생하고 0.6초 뒤 알림과 함께 사라진다(`OneTimePickup` 수정, 상자 Controller 하나와 색별 Override Controller). 바닥에서 0.5칸 떠 있던 상자 3개는 루트를 지면 높이에 두는 규칙으로 바꿔 바닥에 놓았다.
  - 문(Castle 아치)과 랜드마크가 숲 환경과 어울리지 않는다는 사용자 의견이 있어, 맵 다듬기 기간에 맵 미술 방향을 정하며 함께 바꾼다.
  - 수정 검증: 상자는 닿아도 얻어지지 않고, `E`를 누르면 Collider가 꺼지고 여는 프레임이 나온 뒤 0.6초에 알림 1건과 함께 꺼졌다. 무기·방어구 장착, Dash 해금, 맵 재입장 시 상자 없음, 상자 바닥 = 지면 높이(2, 5, 1)를 확인했다. 체크포인트는 닿기 전 빨간 물, 닿은 뒤 파란 물이었고, 다른 체크포인트를 등록한 뒤 거점 체크포인트는 빨간 물로 돌아갔다. 첫 실행에서 통과했고 게임 Console 오류 0건이었다.
  - 상호작용 레이어 이름은 `LayerNames.Interact` 상수로 모아 `OneTimePickup`·`MapDoor`의 `Reset`이 함께 쓴다.
  - 2026-12-11 사용자가 화면을 보고 3단계를 확정했다. 문·랜드마크 교체는 맵 다듬기 기간으로 넘긴다.
- [x] 4. UI 디자인 수정: Title·HUD·일시정지·장비·대화·엔딩·로딩 화면의 배치와 외형을 바꾸고 보스 체력 바를 추가한다. 결과: 모든 화면이 기사 컨셉 외형으로 바뀌고 1920×1080·1280×720에서 겹치지 않는다. [UI 디자인 수정 결과](../../UI/Work/Result/UI_Design_Revision_Result.md)
- [x] 5. SPUM Player 교체: [SPUM 캐릭터 교체 계획](../../Character/Work/SPUM_Character_Replacement_Plan.md) 1·2단계를 진행한다. 결과: 게임 Player와 Title 기사가 SPUM 캐릭터이고, 이동·점프·Dash·콤보·피격·사망의 조작감·판정이 교체 전과 같다.
- [x] 6. 사운드 교체: 준비된 클립으로 Cue를 바꾸고 남은 재생 지점을 연결한다. 결과: 재생 지점마다 최종 클립이 나고, 모든 Cue를 바꿨으면 임시 클립 폴더가 삭제된다.
  - 기존 Cue 17개의 클립을 모두 바꾸고 `Assets/Audio/`(임시 클립 13개)를 삭제했다. 배경음은 Title `Ancient Ruins (Calm) Full`, 숲 `Exploring Ambient Loop`, 사당 `Cathedral Long Loop`, 보스 `Combat Loop`, 엔딩 Empire `Sad_Loss_Full`이다. 같은 종류 클립이 여러 개면 2~5개를 넣어 무작위로 재생한다.
  - 새 Cue 18개: 발걸음·착지, UI 취소, Goblin·Skeleton·FlyingEye 공격·피격·사망, 보스 공격·피격·사망·등장, SpikeHead 충돌, 떨어지는 발판 붕괴. Skeleton 피격·사망은 뼈 소리가 없어 물체가 부서지는 소리로 대신했다.
  - Cue 음량은 클립의 최대 50ms 구간 RMS(배경음은 전체 RMS)를 재서 배경음 -28dB, UI -20dB, 발걸음 -26dB, 나머지 -14dB에 맞춘 초기값이다(1 초과는 1). 쓰는 클립 67개만 Import를 Vorbis 0.7로 바꾸고, 배경음은 Streaming, 효과음은 Decompress On Load·Mono, Empire(96kHz)는 44.1kHz로 낮췄다.
  - 몬스터 공통 Prefab(`BasicMonster`·`BasicFlyingMonster`)과 `DemonSlime`에 `MonsterSoundEmitter`를 붙이고 종류별 Cue는 변형 Prefab에서 지정했다. `Play` Scene의 장비 화면 뒤로 버튼과 `PauseController`에 `UI_Cancel`을 지정했다.
  - 발걸음은 SPUM Player 달리기 클립(`MOVE`)의 두 발이 닿는 프레임(0·0.167초) Animation Event로 재생하고(`AnimationFootstepRelay`), 착지 후 0.15초는 내지 않는다. 효과음이 겹치면 쉬는 AudioSource를 먼저 써서, 발걸음이 이어져도 긴 효과음이 끊기지 않는다. `Title` 새 게임 확인 창 `Deny`는 4단계에서 `UI_Cancel`을 지정했다.
  - Cue 점검 창(`Window/Custom/Sound Cue Auditor`)을 만들어 매칭표를 대신했다. [사운드 클립 매칭 결과](../../Sound/Work/Result/Sound_Clip_Matching_Result.md)
  - 공격·발걸음의 상황별 클립 지정과 보스 타격음·투사체 소리를 더하고, Player 적중음을 지워 맞은 쪽 피격음만 남겼다. [결과](../../Sound/Work/Result/Sound_Clip_Matching_Result.md)
  - 검증: Cue 35개 모두 클립이 있고 임시 클립 참조가 없으며, 7개 Prefab의 Cue 참조가 모두 채워졌다. Play에서 맵별 배경음(거점·맵 2·5 숲, 4 사당, 6 보스), 발걸음(착지 직후에는 나지 않음)·착지·점프, 일시정지 열기·`Esc` 닫기, 발판 붕괴, SpikeHead 충돌, Goblin·Skeleton·FlyingEye·보스의 공격·피격·사망, 보스 등장(구역 진입 전에는 나지 않음)이 해당 Cue로 재생됐다. 첫 실행에서 통과했고 게임 Console 오류 0건이었다. 저장 파일은 백업 후 되돌렸다. 소리가 어울리는지와 음량 균형은 사용자가 듣고 확인한다.
- [ ] 7. 플레이테스트와 수정: 처음 하는 플레이어가 새 게임부터 엔딩까지 플레이하며 시간과 막힌 곳을 기록하고, 사용자가 분량 대응을 정한 뒤 밸런스·버그를 고친다. 결과: 분량 대응이 정해져 반영되고 알려진 진행 차단 버그가 없다.
- [x] 8. PC 빌드: 빌드 설정을 정리하고 Windows 빌드를 만든다. 결과: 빌드 실행 파일로 새 게임·이어하기·엔딩·종료가 동작한다.
  - 2026-12-15 사용자가 빌드로 플레이테스트하기로 해 7단계보다 먼저 진행했다.
  - Build Settings는 Title·Play·맵 6개이고, `.gitignore`의 Builds 절에 `/[Bb]uilds/`를 넣었다. Editor에서 `Builds/Windows/ProjectBase.exe`로 빌드했다(오류 0건).
  - 첫 빌드는 SPUM 스프라이트 편집기(Beta)의 `SPUM_SpriteEditManager.cs`가 Editor 전용 `using UnityEditor.U2D.Sprites`를 보호 없이 써서 실패했다. 사용자 승인으로 5번째 줄을 `#if UNITY_EDITOR && UNITY_2023_1_OR_NEWER`로 바꿨다. 이 파일은 git에서 무시되므로 SPUM을 다시 가져오면 같은 수정이 필요하다. 스크립트를 Editor 폴더로 옮기는 방식은 도구 Scene·Prefab의 컴포넌트가 끊겨 쓰지 않았다.
  - 빌드가 켠 Unity 서비스 연결과 남긴 Preloaded Assets 2개는 빌드 전 값으로 되돌렸다. URP·TMP 에셋의 형식 갱신은 유지했다.
  - 크기는 816MB이고 그중 약 580MB는 `@tempAssets` 안 `Resources` 폴더(SPUM Sprite, UI 팩, 조명 데모)의 에셋이다. 줄이는 작업은 다듬기 기간으로 넘긴다.
  - 검증: 빌드 실행 로그에 오류가 없고, 사용자가 빌드로 새 게임·이어하기·엔딩·Title 종료를 확인했다.
- [ ] 9. 플레이 영상: 사용자가 빌드로 처음부터 엔딩까지 녹화한다. 결과: 플레이 영상 파일이 나온다.
- [ ] 10. 문서: 결과 문서를 정리하고 이 계획을 삭제한다. 맵 Scene 제작 Guide, 분야 진행 현황, 마일스톤을 갱신한다.

## 검증 기준

Unity CLI Play 검증으로 확인하고, 같은 항목은 최대 3회까지 실행한다. 화면 모양은 사용자가 확인한다. 검증 중 만든 저장 파일은 삭제한다.

- 단계마다 컴파일 오류와 Console 오류가 없고 Missing Sprite·Missing Script가 없다.
- 지형: 맵마다 `GroundArt`의 칠한 셀이 `Ground`의 셀과 같고, `Ground`의 타일·충돌 형상은 교체 전과 같다. 각 맵의 문 사이와 획득 지점·체크포인트를 기존처럼 통과한다.
- 오브젝트: 교체한 Prefab의 Collider 크기와 상호작용 동작이 교체 전과 같다.
- 사운드: 각 Cue가 최종 클립을 참조하고(없으면 목록으로 남김), 새로 연결한 재생 지점에서 해당 Cue가 재생된다. 삭제 후 `Audio/Placeholder/`를 참조하는 에셋이 없다.
- UI: 모든 화면 요소가 1920×1080·1280×720에서 화면 안에 있고 겹치지 않으며, 방향키·Enter 조작과 기존 동작이 유지된다. 바꾼 화면은 사용자가 스크린샷으로 확인한다.
- SPUM: [SPUM 캐릭터 교체 계획](../../Character/Work/SPUM_Character_Replacement_Plan.md)의 검증 기준을 1·2단계 범위에서 통과한다.
- 빌드: Build Settings에 Title·Play·맵 6개만 있고 빌드가 오류 없이 끝난다. 빌드에서 저장·이어하기가 동작하고 Title 종료로 프로그램이 닫힌다.
- 처음부터 엔딩까지 빌드에서 막힘 없이 통과한다.

## 확인 사항

- 최종 사운드 클립과 오브젝트·NPC Sprite는 사용자가 준비한다. 각 단계 시작 전에 준비된 파일과 위치를 확인한다.
- UI 디자인의 미정 사항(지역 이름·상호작용 안내 추가 여부, Title 기사 자세)은 [UI 디자인 수정 결과](../../UI/Work/Result/UI_Design_Revision_Result.md)의 남은 작업에서 정한다.
- SPUM 교체의 미정 사항(FlyingEye·보스 처리, 장비 시스템 범위, Title 기사 Prefab 위치)은 [SPUM 캐릭터 교체 계획](../../Character/Work/SPUM_Character_Replacement_Plan.md)의 확인 사항에서 정한다.
- `Resources/` 폴더가 있는 `@tempAssets` 팩(Artsystack 약 279MB, SPUM, FunkyCode 데모)은 쓰지 않는 파일까지 빌드에 들어간다. 빌드에서 빼는 방법은 8단계 전에 정한다.
- 빌드 제품 이름(현재 `ProjectBase`, Title 표시는 4단계에서 임시 제목 `Find The Throne`으로 바꾼다)과 회사 이름은 8단계 전에 정한다.
