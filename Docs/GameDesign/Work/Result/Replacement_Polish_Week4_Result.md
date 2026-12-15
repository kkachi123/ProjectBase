# 교체와 마감 4주 차 결과

## 작업 의도

그레이박스 지역의 지형·배경·오브젝트·UI·Player 외형·임시 사운드를 최종 에셋으로 바꾸고, 처음부터 엔딩까지 통과하는 Windows 빌드와 1개월 빌드 기록 영상을 만들었다. 빌드와 엔딩 통과를 교체보다 먼저 두고, 기간 안에 못 한 교체와 세밀한 조정은 다듬기 기간으로 넘겼다. 다듬기 항목은 [기획서](../../Game_Design_Document.md#다듬기-기간으로-넘기는-항목)에 모았다.

## 작업 전후

변경 전 기준은 `5598c69f3`(3주 차 결과 문서화)다.

| 범위 | 변경 전 | 변경 후 |
| --- | --- | --- |
| 지형·배경 | 맵 6개의 `Ground` Tilemap이 충돌과 표시를 함께 맡고, 배경은 단색 Square였다. | 충돌용 `Ground`는 그대로 두고 렌더러만 끈 뒤, 같은 칸을 `WOODS_Ground` RuleTile로 칠한 표시용 `Grid/GroundArt`를 더했다. 배경은 karsiori 숲 레이어 5개 패럴랙스이고, 사당(4)은 보라·보스방(6)은 붉은 색을 곱했다. RuleTile은 네 이웃 조합 16개 규칙으로 다시 만들었다. [WOODS 규칙](../../../BackGround/WOODS_Ground_RuleTile_Draft.md) |
| 오브젝트 | 문·지름길 문·체크포인트·획득 지점·NPC가 기본 도형이었고, 획득 지점은 닿으면 얻었다. | Castle·Cave Sprite와 Animator로 바꿨다. 지름길 문은 Sprite(`ShortcutDoorSpriteIndicator`), 체크포인트는 물 색 애니메이션(`CheckpointAnimatorIndicator`)으로 상태를 보이고, 상자는 `E`로 열면 0.6초 뒤 얻는다. 상호작용 범위와 Collider 크기는 그대로다. |
| UI | 3주 차 기본 버튼과 화면 배치였다. | 모든 화면을 기사 컨셉 외형으로 바꾸고 보스 체력 바를 추가했다. [UI 디자인 수정 결과](../../../UI/Work/Result/UI_Design_Revision_Result.md) |
| Player 외형 | 그레이박스 Sprite였다. | SPUM 기사 캐릭터로 바꾸고 조작감·판정은 유지했다. Title 기사도 SPUM이다. [SPUM 캐릭터 교체 계획](../../../Character/Work/SPUM_Character_Replacement_Plan.md) 1·2단계 |
| 사운드 | `SoundCue` 17개가 임시 생성음을 썼고, 몬스터·보스·함정·발걸음·착지·UI 취소는 연결되지 않았다. | Cue 50개가 최종 클립을 쓰고 `Assets/Audio/` 임시 클립을 삭제했다. 몬스터·보스·함정·발걸음·착지·UI 취소를 연결했고, Cue 점검 창으로 클립을 골랐다. [사운드 클립 매칭 결과](../../../Sound/Work/Result/Sound_Clip_Matching_Result.md) |
| 빌드 | Build Settings에 쓰지 않는 랜덤 맵 Scene 2개가 있었고, 빌드 출력 폴더 규칙이 없었다. | Title·Play·맵 6개만 남기고 `Builds/Windows/ProjectBase.exe`로 빌드했다. `.gitignore`에 `/[Bb]uilds/`를 넣었다. |

### 구성

| 구성 | 위치 | 책임 |
| --- | --- | --- |
| `Grid/GroundArt` | 맵 Scene 6개 | 표시용 지형. `Ground`와 같은 칸을 칠하며 지형을 고칠 때 두 Tilemap을 함께 고친다. [맵 Scene 제작 Guide](../../../Map/Fixed_Map/ProjectSkill/Fixed_Map_Scene_Creation_Guide.md) |
| `ShortcutDoorSpriteIndicator` | `Map/FixedMap` | 지름길 문 개방 여부에 따라 잠김 Sprite와 원래 Sprite를 바꾼다 |
| `CheckpointAnimatorIndicator` | `Map/FixedMap` | 현재 체크포인트 여부를 Animator 파라미터로 넘긴다 |
| `OneTimePickup` | `Progression/Pickup` | `E` 상호작용 → 여는 애니메이션 → 지연 뒤 알림·사라짐 |
| `MonsterSoundEmitter`·`BossEngageSoundEmitter` | `FSM/Agent/Handler`·`FSM/Boss/Controller` | 몬스터·보스의 공격·피격·사망, 보스 등장 효과음 |
| `AnimationFootstepRelay` | `FSM/Agent/Handler` | 달리기 클립의 발 닿는 프레임 Event를 발걸음 소리로 전달 |

## 개선 효과

- **1개월 목표를 마쳤다.** 최종 외형으로 처음부터 엔딩까지 통과하는 Windows 빌드와 기록 영상이 있다.
- **충돌과 표시가 분리됐다.** 지형 그림을 바꿔도 충돌 형상과 이동 수치가 바뀌지 않아, 다듬기 기간의 맵 미술 교체도 표시만 다루면 된다.
- **오브젝트 상태를 색 대신 그림으로 보인다.** 체크포인트·지름길 문 상태가 최종 Sprite에서도 구분된다.
- **소리 교체가 에셋 작업으로 끝났다.** 3주 차 Cue 구조 덕분에 클립 교체와 Cue 추가로 대부분을 처리했다.

## 검증 결과

단계마다 Unity CLI Play와 Prefab·Scene 점검으로 확인했다. 컴파일·게임 Console 오류는 0건이었고, 검증 전 저장 파일을 백업해 검증 후 되돌렸다.

| 범위 | 관찰한 결과 |
| --- | --- |
| **지형** | 맵마다 `GroundArt`와 `Ground`의 칸 불일치 0, `Ground` 칸 위치는 변경 전과 같았다. 맵 1~6의 입장 위치·발판·구덩이에 착지했다. 사용자가 화면을 보고 픽셀 크기와 배경·색을 확정했다. |
| **오브젝트** | Collider 크기·위치가 변경 전과 같았다. 문 이동, 체크포인트 물 색 전환, 지름길 문 잠김 대사와 개방 표시, 상자 `E` 열기와 0.6초 뒤 획득, 재입장 시 상자 없음, NPC 대화가 동작했다. |
| **UI·SPUM** | 각 결과 문서의 검증을 따른다. [UI](../../../UI/Work/Result/UI_Design_Revision_Result.md) · [SPUM](../../../Character/Work/SPUM_Character_Replacement_Plan.md) |
| **사운드** | 모든 Cue에 클립이 있고 임시 클립 참조가 없었다. 맵별 배경음과 각 재생 지점의 Cue가 재생됐다. [사운드](../../../Sound/Work/Result/Sound_Clip_Matching_Result.md) |
| **빌드** | 빌드 오류 0건, 실행 로그 오류 0건. 사용자가 빌드로 새 게임·이어하기·엔딩·Title 종료를 확인했다. |
| **통과 플레이** | 사용자가 빌드로 새 게임부터 엔딩까지 진행 차단 없이 통과하고 `Recordings/1차완성본.mp4`(약 95MB, git 대상 아님)로 녹화했다. 처음 하는 플레이어의 시간 측정은 하지 않기로 했다. |

진행 중 정한 것과 고친 문제는 다음과 같다.

- 계획과 달리 PC 빌드를 플레이테스트보다 먼저 했다. 사용자가 빌드로 테스트하기로 했다.
- 첫 빌드가 SPUM 스프라이트 편집기(Beta)의 `SPUM_SpriteEditManager.cs`에서 Editor 전용 `using UnityEditor.U2D.Sprites`를 보호 없이 써서 실패했다. 사용자 승인으로 5번째 줄을 `#if UNITY_EDITOR && UNITY_2023_1_OR_NEWER`로 바꿨다. 이 파일은 git에서 무시되므로 SPUM을 다시 가져오면 같은 수정이 필요하다. 스크립트를 Editor 폴더로 옮기는 방식은 도구 Scene·Prefab의 컴포넌트가 끊겨 쓰지 않았다.
- 빌드가 켠 Unity 서비스 연결과 남긴 Preloaded Assets 2개는 빌드 전 값으로 되돌렸다. URP·TMP 에셋의 형식 갱신은 유지했다.
- 맵 5 보스방 문에 겹쳐 오른쪽 벽에 잘려 보이던 돌 아치 랜드마크를 삭제해 다른 문과 같은 모습으로 맞췄다.
- 상자 3개가 바닥에서 0.5칸 떠 있어, 루트를 지면 높이에 두는 규칙으로 바꿨다.

## 남은 작업

다듬기 기간 항목은 [기획서](../../Game_Design_Document.md#다듬기-기간으로-넘기는-항목)에 모았다. 이번 작업에서 넘긴 항목은 다음과 같다.

- **밸런스·분량:** 세밀한 난이도 조정과 분량 대응(목표 15~20분, 제작자 통과 약 5분).
- **맵 미술:** 문(Castle 아치)·랜드마크가 숲 환경과 어울리지 않아 맵 미술 방향을 정하며 바꾼다. 맵 3 표지판은 맞는 Sprite가 없어 그레이박스다.
- **빌드:** 크기 816MB 중 약 580MB가 `@tempAssets` 안 `Resources` 폴더의 미사용 에셋이다. 제품 이름(`ProjectBase`, Title 표시는 `Find The Throne`)과 회사 이름(`DefaultCompany`)은 정하지 않았다. 회사·제품 이름을 바꾸면 저장 파일 경로도 바뀐다.
- **옵션 창:** 음량·해상도 조절과 설정 저장. Alt+Enter로 전체 화면에서 창 모드로 돌아오면 전체 화면 크기가 남는다.
- **보스 첫 점프 공격:** 빌드에서 처음 한 번 프레임 드랍이 있다. 사용자 판단으로 조사하지 않았다.
- **SPUM 교체:** 몬스터·보스·NPC 교체와 장비 외형은 [SPUM 캐릭터 교체 계획](../../../Character/Work/SPUM_Character_Replacement_Plan.md) 3단계부터 진행한다.
- **최종 소개 영상:** 다듬기 뒤 다시 녹화한다.
