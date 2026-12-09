# 진행 시스템 계획 (1주 차)

## 목표

해금 능력, 1회성 기록(문 개방·획득 지점·보스 처치), 마지막 체크포인트를 Player·맵과 분리된 월드 상태에 보관하고 JSON 파일로 자동 저장한다. Title에서 새 게임·이어하기를 고를 수 있고, 체크포인트는 체력을 회복하며, Dash는 획득 지점에 닿아야 쓸 수 있다. 이 작업 전에 `AdventureRunManager`를 역할별 클래스로 나눈다.

## 설계 결정

- 저장 시점은 월드 상태 변경 시점과 같다. `SaveService`가 `WorldState`의 변경 알림을 구독해 저장하므로 맵 오브젝트는 저장을 알지 않는다.
- 확장 지점은 추상 타입으로 둔다. 저장 방식은 `ISaveStorage`, 능력 조건은 전이 규칙 데코레이터와 `IAbilityQuery`, 1회성 획득은 `OneTimePickup` 추상 클래스다. 새 종류는 구현 클래스 추가로 확장한다.
- 기존 `DashTransition`은 수정하지 않고 `AbilityGatedTransition`으로 감싼다. Player State는 바뀌지 않는다.
- 저장 파일 읽기 실패·버전 불일치만 예외 상황으로 처리한다(저장 없음). 항상 연결되는 참조나 일부러 만들지 않으면 생기지 않는 상태는 확인하지 않는다.
- 1회성 기록 키는 `맵 Scene 이름/고유 Id` 문자열이다. `JsonUtility` 직렬화를 위해 저장 데이터는 문자열 목록으로 둔다.
- 에디터에서 맵 Scene을 바로 Play하면 빈 월드 상태로 시작하고 저장하지 않는다. 이어하기 저장 파일은 바뀌지 않는다.
- `Managers`가 없는 씬(`InGame.unity` 등)에서 생성된 Player는 모든 능력을 해금된 것으로 처리한다.
- 능력 획득 안내는 3주 차 HUD 알림에서 추가한다. 기존 `ItemPickup`·`PlayerEquipment`·인벤토리는 3주 차 장비 작업에서 정리한다.
- 새로 만드는 오브젝트·UI는 기본 에셋(Square, 기본 uGUI)으로 만들고 교체 후보는 [기획서 6절](../../GameDesign/Game_Design_Document.md#6-아트사운드)을 따른다.

## 변경 범위

### Run 역할 분리

`AdventureRunManager`의 공개 API(`StartRun`, `TravelTo`, `EndRun`, `FailRun`, `SetStartMap`, `ClearRun`, `State`, `IsTraveling`)는 유지하고, 절차는 아래 클래스로 옮긴다. 확장 예정이 없는 절차라 추상화하지 않는다.

| 대상 | 종류 | 역할 |
| --- | --- | --- |
| `AdventureRunManager` | 수정 | Run 상태와 시작·종료·실패 분기 조정. 코루틴 실행 주체 |
| `MapEntryService` | 신규, C# | 맵 Scene 교체, 입장 위치 확인, 카메라 경계 설정. 성공 위치 또는 실패 사유를 결과로 반환(`_mapError` 필드 대체) |
| `RunPlayerSpawner` | 신규, C# | `PlayerSpawnManager`로 Player 생성, Play 씬 이동, 초기화 완료 확인, 등록·카메라 연결 |
| `MapTravelFlow` | 신규, C# | 문 이동 절차: 전환 연출, 맵 교체, Player 이동, 실패 시 복구 판단 |
| `RespawnFlow` | 신규, C# | 사망 복귀 절차: 전환 연출, Player 제거, 체크포인트 맵 재로드, Player 재생성 |
| `ScreenTransition` | 신규, C# | 페이드·일시정지 시작과 재개·페이드 해제 공용 처리(이동·리스폰 중복 제거) |

- 조명 준비는 `Managers.Lighting` 참조만 사용하고 `FindFirstObjectByType` 대체 탐색을 제거한다.

### 월드 상태·저장

| 대상 | 종류 | 역할·변경 |
| --- | --- | --- |
| `WorldStateData` | 신규, 직렬화 데이터 | 저장 값 묶음: 데이터 버전, 능력 Id 목록, 기록 키 목록, 체크포인트 맵·입장 Id |
| `WorldState` | 신규, C# | 월드 상태 보관·조회와 변경 알림. `IAbilityQuery` 구현 |
| `ISaveStorage` | 신규, interface | 저장 데이터 읽기·쓰기·존재 확인·삭제 계약 |
| `JsonFileSaveStorage` | 신규, `ISaveStorage` 구현 | `persistentDataPath`의 JSON 파일 1개 읽기·쓰기 |
| `SaveService` | 신규, C# | 변경 시 저장(비활성 가능), 불러오기. 파일을 읽지 못하거나 데이터 버전이 다르면 저장 없음으로 처리 |
| `Managers` | 수정 | `World`, `Save`를 `Awake`에서 생성해 공개 |
| `FixedMapPlayModeStarter` | 수정 | 에디터 바로 Play 시 빈 월드 상태와 저장 비활성 적용 |

### 체크포인트

| 대상 | 종류 | 역할·변경 |
| --- | --- | --- |
| `AdventureRunManager` | 수정 | 체크포인트 보관(`CheckpointScene`·`SetCheckpoint`)을 제거하고 `WorldState`에서 읽는다. 체크포인트가 있으면 그 위치에서 Run을 시작한다. |
| `Health` | 수정 | `RestoreFull()` 추가 |
| `MapCheckpoint` | 수정 | 체크포인트 활성화만 담당: 닿을 때마다 체력 회복, 다른 체크포인트면 월드 상태에 등록 |
| `CheckpointIndicator` | 신규 | 현재 체크포인트 여부에 따른 표시 색. `MapCheckpoint`의 표시 처리를 분리 |

### 새 게임·이어하기

| 대상 | 종류 | 역할·변경 |
| --- | --- | --- |
| `GameStartService` | 신규, C# | 새 게임은 월드 상태 초기화, 이어하기는 저장 불러오기 후 게임 시작 요청 |
| `TitleScreen` | 수정 | 이어하기 버튼(저장 있을 때만 활성), 저장이 있을 때 새 게임 덮어쓰기 확인 |

### Dash 해금

| 대상 | 종류 | 역할·변경 |
| --- | --- | --- |
| `AbilityDefinition` | 신규, ScriptableObject | 능력 Id·표시 이름 |
| `IAbilityQuery` | 신규, interface | 능력 해금 여부 조회 계약 |
| `AllAbilitiesUnlocked` | 신규, `IAbilityQuery` 구현 | `Managers`가 없을 때 모든 능력 허용 |
| `AbilityGatedTransition` | 신규, 전이 데코레이터 | 감싼 전이 규칙에 해금 조건 추가 |
| `PlayerStateFactory`·`PlayerSetup` | 수정 | Dash 전이 3곳을 `AbilityGatedTransition`으로 감싸고 `IAbilityQuery`를 전달 |
| `OneTimePickup` | 신규, 추상 MonoBehaviour | 기록 키 확인, 이미 얻었으면 숨김, Player가 닿으면 기록 후 구현 클래스의 획득 처리 호출 |
| `AbilityPickup` | 신규, `OneTimePickup` 구현 | 획득 시 능력 해금 |

### 에셋·오브젝트

| 대상 | 위치 |
| --- | --- |
| `AbilityPickup.prefab` (Square, 색 구분) | `Assets/Prefabs/Map/FixedMap/` |
| `Dash.asset` | `Assets/Prefabs/@Data/Ability/` |
| Dash 획득 지점 1개 | `Map_Second` (2주 차에 맵 4로 이동) |
| 이어하기 버튼, 덮어쓰기 확인창 | `Title.unity` |
| `MapCheckpoint.prefab` | `CheckpointIndicator` 추가 |

## 핵심 단계

- [x] 1. Run 역할 분리: `MapEntryService`·`RunPlayerSpawner`·`MapTravelFlow`·`RespawnFlow`·`ScreenTransition`으로 절차를 옮겼다. 조명 준비는 `Managers.Lighting`만 사용한다. Run 절차의 방어 코드와 실패 복구 경로를 제거하고, 입장 id 누락만 `MapRoot.GetEntryPosition` 오류 로그로 남겼다. Play에서 시작, 문 왕복 4회, 사망 리스폰, 클리어 후 Title 복귀를 각 1회 실행으로 확인했고 Console 오류는 없었다. 구조는 [고정 맵 Scene 로드 구조](../../Map/Fixed_Map/Architecture/Fixed_Map_Scene_Loading_Architecture.md)에 반영했다.
- [x] 2. 월드 상태와 저장: `WorldStateData`·`WorldState`·`ISaveStorage`·`JsonFileSaveStorage`·`SaveService`를 만들고 `Managers`·에디터 실행 보조에 연결한다. 결과: 상태 변경 시 저장 파일이 갱신되고, 에디터 바로 Play는 저장하지 않는다.
  - 스크립트는 `Assets/Scripts/Progression/World`·`Save`에 두고, 저장 파일은 `persistentDataPath/save.json`이다. `IAbilityQuery` 구현은 인터페이스를 만드는 5단계에서 연결한다.
  - `WorldState.Apply`(불러오기)는 변경 알림을 보내지 않고, `Reset`(새 게임)은 알림을 보내 빈 상태로 저장을 덮어쓴다. 같은 값으로 바꾸면 알림·저장이 없다. 체크포인트가 없는 저장을 불러오면 맵 이름이 빈 문자열이 된다.
  - 검증: Title Run에서 능력 해금·기록 추가·체크포인트 등록마다 저장 파일이 갱신됐고, 새 `WorldState`에 불러와 같은 값을 얻었다. 버전 0 파일과 깨진 JSON은 저장 없음으로 처리됐다. `Map_Start`를 바로 Play하면 저장이 꺼진 빈 상태로 시작했고, 상태를 바꿔도 저장 파일이 생기지 않았다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 3. 체크포인트: 보관 위치를 `WorldState`로 옮기고 `Health.RestoreFull`, `MapCheckpoint` 역할 축소, `CheckpointIndicator` 분리를 적용한다. 결과: 닿으면 회복·등록되고 리스폰이 기존처럼 동작한다.
  - 리스폰은 월드 상태의 체크포인트를 쓰고, 없으면 Run 시작 맵·입장 id를 쓴다. `RestoreFull`은 사망 상태를 되살리지 않는다. 이동 중 기록 무시 조건은 없앴다(리스폰·이어하기로 체크포인트 위에 생성돼도 같은 값이라 저장하지 않는다).
  - `CheckpointIndicator`는 `World.Changed`를 구독해 다른 체크포인트가 켜지면 원래 색으로 돌아간다. `MapCheckpoint.prefab` 루트에 추가했고 Scene은 바꾸지 않았다.
  - 4단계 전까지는 월드 상태가 Title 복귀 후에도 남아, 같은 Play 안의 두 번째 Run이 이전 체크포인트로 리스폰한다.
  - 검증: 체크포인트 없이 사망하면 `Map_Start`에서 리스폰했다. `Map_Second` 체크포인트에 닿으면 체력 7→10, 체크포인트 등록, 저장 파일 갱신, 표시 색 전환이 일어났다. 사망 후 같은 체크포인트 위치(오차 0)에서 리스폰했고, 다시 로드된 맵에서도 활성 색이었다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 4. 새 게임·이어하기: `GameStartService`, Title 버튼·확인창, 체크포인트 기준 Run 시작을 연결한다. 결과: 이어하기가 저장된 체크포인트에서 시작한다.
  - `GameStartService`는 `Managers.GameStart`로 공개한다. 확인창은 재사용 가능한 `ConfirmPopup`(확인 시 받은 동작 실행)으로 만들었다. Run 시작과 리스폰은 `AdventureRunManager.ResolveStartPoint`로 같은 위치 규칙을 쓴다.
  - Title: 이어하기(Resume 이미지)를 `Buttons` 맨 위에 두고 저장이 없으면 숨긴다. 기존 버튼이 Sprite Swap이라 비활성 모양이 없기 때문이다. 4개 버튼이 화면에 들어오도록 간격 20, `Buttons` y 60으로 바꿨다. 확인창 `NewGameConfirm`은 반투명 배경·기본 패널·NotoSansKR 문구·Accept/Deny 버튼이다. 새 게임 버튼은 기존 `OnClickStartButton` 연결을 유지한다.
  - 새 게임은 저장을 빈 상태로 덮어쓰므로 시작 직후부터 이어하기가 보인다. 3단계의 이전 Run 체크포인트 리스폰 문제도 새 게임 초기화로 해결됐다.
  - 검증: 저장이 없으면 이어하기가 숨겨지고 새 게임이 확인창 없이 `Map_Start`에서 시작했다. 체크포인트·Dash 기록 후 이어하기는 `Map_Second` 체크포인트 위치(오차 0)에서 Dash 해금 상태로 시작했다. 저장이 있을 때 새 게임은 확인창을 띄우고, Deny는 창만 닫고 Accept는 상태와 저장을 비운 채 `Map_Start`에서 시작했으며 이후 사망도 `Map_Start`로 리스폰했다. 버전 0 저장이면 이어하기가 숨겨졌다. 버튼은 Canvas 안(y -502..110)에 들어오고 로고(아래 끝 132)와 겹치지 않는다. 컴파일·Console 오류 0건, 검증 후 저장 파일은 삭제했다.
- [x] 5. Dash 해금: 능력 관련 클래스와 Dash 에셋·획득 지점을 만든다. 결과: 획득 전 Dash 입력은 무시되고 획득 후 동작한다.
  - `AbilityGatedTransition`은 잠긴 동안에도 감싼 전이를 평가해 입력 요청을 소비한다. 잠긴 상태의 입력이 해금 직후 실행되지 않게 하기 위해서다. `WorldState`가 `IAbilityQuery`를 구현하고, `PlayerSetup._dashAbility`에 `Dash.asset`을 연결했다.
  - 획득 지점과 체크포인트가 함께 쓰는 현재 Player 판정은 `TestPlayerManager.IsCurrentPlayer(Collider2D)`로 모았다. 획득 지점 `DashPickup`은 `Map_Second`의 `FromStart` 입장 위치 오른쪽 3칸(-5, 1)에 두었다.
  - 새 능력은 `AbilityDefinition` 에셋, 획득 지점 배치, Player 조립의 전이 감싸기로 추가한다. 능력 획득 HUD 알림에는 해금된 능력을 전달하는 이벤트가 필요하며 3주 차 알림 작업에서 추가한다.
  - 검증: 새 게임에서 Dash 입력은 전이하지 않았다. 획득 지점에 닿으면 해금·기록·저장되고 지점이 사라졌으며, 잠긴 상태에서 넣은 입력은 해금 뒤 실행되지 않았다. 이후 Dash가 동작했고 사망 리스폰과 맵 재입장 후에도 지점은 다시 나타나지 않았다. 이어하기(메모리 상태를 비운 뒤 저장 불러오기)에서도 해금이 유지됐다. `Map_Second` 바로 Play는 저장이 꺼진 잠긴 상태로 시작했고 획득해도 저장 파일이 생기지 않았다. `InGame`은 `AllAbilitiesUnlocked`로 공중 Dash가 동작했다. 컴파일 오류 0건이고 Console 오류는 `InGame` 직접 실행의 기존 `InGameUI.Awake`·`PlayerController.OnDeathFinished` 오류뿐이었다. 검증 후 저장 파일은 삭제했다.
- [ ] 6. 문서: `Work/Result/`에 결과를 정리하고 `Architecture/`에 월드 상태·저장·능력 해금 구조 문서를 추가한 뒤 이 계획을 삭제한다. 진행 현황·마일스톤·고정 맵·FSM 문서를 갱신한다.

## 검증 기준

Unity CLI Play 검증(`eval`과 Input System 가상 입력)으로 확인한다. 같은 항목은 최대 3회까지만 실행하고, 실패하면 멈추고 결과를 보고한다. 검증 중 `persistentDataPath`의 저장 파일을 만들고 지운다.

- 단계마다 컴파일 오류와 Console 오류가 없다.
- Run 분리 후 Title 시작, 문 왕복, 없는 Scene·입장 Id 실패 처리, Goal 종료, 사망 리스폰이 분리 전과 같이 동작한다.
- 새 게임에서 Dash 입력이 무시되고, 획득 지점에 닿은 뒤 Dash가 동작하며 획득 지점은 다시 나타나지 않는다.
- 체크포인트에 닿으면 체력이 최대가 되고 저장 파일이 생성·갱신된다.
- 사망 후 리스폰해도 Dash 해금과 체크포인트가 유지된다.
- Title에서 이어하기를 고르면 저장된 체크포인트 맵·위치에서 해금 상태가 유지된 채 시작한다.
- 저장이 있을 때 새 게임을 확인하면 해금과 체크포인트가 초기화된다.
- 데이터 버전이 다른 저장 파일은 저장 없음으로 처리돼 이어하기가 비활성된다.
- 에디터에서 맵 Scene을 바로 Play하면 Dash가 잠긴 빈 상태로 시작하고 저장 파일이 바뀌지 않는다.
- `InGame.unity`에서 Player가 Dash를 쓸 수 있다.
