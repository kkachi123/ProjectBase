# 사운드 Cue 점검 창 계획

## 목표

지금은 매칭표에서 클립 경로를 찾아 Project 창에서 하나씩 들어야 해서 Cue 확인과 후보 선택에 시간이 많이 든다. Editor 창 하나에서 모든 Cue의 현재 클립과 후보를 바로 듣고, 후보를 Cue에 넣거나 바꾸고, 확인 여부를 기록할 수 있게 한다. 후보·확인 기록은 Editor 전용 데이터가 원본이 되고, 사운드 매칭표 문서는 삭제한다.

## 변경 범위

`Assets/Editor/Sound/`에 둔다. 기존 `Agent Combat Editor`처럼 IMGUI `EditorWindow`이며 메뉴는 `Window/Custom/Sound Cue Auditor`다. 런타임 `SoundCue`·`SoundManager`는 바꾸지 않는다.

| 클래스 | 역할 |
| --- | --- |
| `EditorSoundPreview` | 숨긴 AudioSource 하나로 편집 모드에서 클립을 재생·정지한다. 음량을 받아 Cue 음량 그대로 들려준다. 창이 닫히거나 도메인이 다시 로드되면 AudioSource를 정리한다. |
| `SoundCueReview` | Editor 전용 SO(`Assets/Editor/Sound/SoundCueReview.asset`). Cue별 항목에 재생 시점·연결 위치 설명, 후보 클립 목록, 확인 여부, 메모를 담는다. |
| `SoundCueClipApplier` | 후보를 Cue 클립 목록에 추가하거나 목록 전체를 바꾸고, Cue 음량을 바꾼다(Undo 기록·저장). 새로 넣는 클립에 Import 규칙을 적용한다. |
| `SoundCueAuditorWindow` | 창 화면. 왼쪽은 `t:SoundCue` 에셋을 이름 접두어(`BGM_`·`SFX_`·`UI_`·`Goblin_` 등)별로 묶은 목록과 확인 표시, "미확인만" 필터. 오른쪽은 선택한 Cue의 설명, 현재 클립(▶·■·목록에서 빼기), 음량 슬라이더, "게임처럼 재생"(무작위 클립·Cue 음량), 후보(▶·■·추가·교체, 끌어 놓아 후보 등록), 확인 체크, 메모. |

- Import 규칙: Vorbis 품질 0.7, 배경음(`BGM_`)은 Streaming, 나머지는 Decompress On Load·Mono, 44.1kHz보다 높으면 44.1kHz로 낮춘다. 이미 규칙대로인 클립은 다시 Import하지 않는다.
- 매칭표의 연결 현황·후보·확인 표시는 `SoundCueReview`로 한 번 옮긴다. 후보 표의 선택 표시(`[x]`)는 후보 목록 맨 앞에 두고 메모에 "선택"으로 남긴다.
- 매칭표의 "연결하지 않은 재생 지점"은 [사운드 진행 현황](../Sound_Progress.md)의 추가 재생 지점 항목에 이미 있다.

## 핵심 단계

- [x] 1. 클래스 구현: 위 4개 클래스를 만든다. 결과: 컴파일 오류 0건, 메뉴에서 창이 열린다.
- [x] 2. 데이터 이전: 매칭표의 Cue 35개 설명·후보·확인·메모를 `SoundCueReview`에 옮긴다. 결과: 항목 35개, 후보 수와 확인 표시가 매칭표와 같다.
- [x] 3. 동작 확인: 재생·정지, 후보 추가·교체와 Undo, 음량 변경, Import 규칙 적용을 확인한 뒤 바꾼 Cue를 되돌린다. 결과: Cue와 클립 Import 설정이 시험 전과 같다.
- [x] 4. 문서 정리: 매칭표를 삭제하고 진행 현황·구조 문서·[피격 소리 분리 계획](Hurt_Sound_Split_Plan.md)·4주 차 계획의 매칭표 링크를 점검 창 기준으로 바꾼다.

## 검증 기준

- 창에서 Cue를 고르면 현재 클립과 후보가 보이고, ▶로 들은 소리의 크기가 Cue 음량을 따른다. ■ 또는 다른 클립 재생으로 이전 소리가 멈춘다.
- 후보 "추가"·"교체"가 Cue 클립 목록을 바꾸고 Ctrl+Z로 되돌아간다. 새 클립의 Import 설정이 규칙과 같다.
- 확인 체크·메모가 `SoundCueReview`에 저장되어 창을 다시 열어도 유지된다.
- Play 빌드 대상 Scene·Prefab이 `SoundCueReview`와 Editor 클래스를 참조하지 않는다.
- 창 화면 배치와 사용감은 사용자가 직접 열어 확인한다.
