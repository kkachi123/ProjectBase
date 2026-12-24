# 음악 선정 계획

## 목표

숲·마을·성의 탐색 배경음 3곡과 신규 보스 배경음 2곡을 정한다. Codex가 실제 음원을 분석해 원본 그대로 쓸 수 있는 곡을 Cue에 적용하고, 사용자가 `Sound Cue Auditor`에서 후보를 비교해 확정한다.

## 범위

- **분석 대상:** `Assets/@tempAssets/9_Sound/`의 WAV 5,027개. 이 중 20초 이상인 65개를 자세히 분석한다. 나머지는 대부분 짧은 효과음과 발소리다.
- **지금 쓰는 곡:** Title `Ancient Ruins (Calm) Full`, 숲 `Exploring Ambient Loop`, 사당 `Cathedral Long Loop`, 숲 보스 `Combat Loop`, 엔딩 `Music_Sad_Loss_Full_Cm_95`.

| 항목 | 용도 | 등록해 둔 참고 후보 |
| --- | --- | --- |
| `BGM_Forest` | 숲 탐색 | `Exploring Ambient Loop`(지금 곡), `Music_Fairy_Forest_Am_100` |
| `BGM_Village` | 마을 탐색 | `Village Green Loop`, `Bustling Town Long Loop`, `Peaceful_Sanctuary` |
| `BGM_Castle` | 성 탐색 | `City Walls (Exploring) Loop`, `Dungeon 1 Loop` |
| `BGM_HighPriest` | 대사제 보스전 | `Music_Truth_Decieved_Dm_100`, `Soundscape_Cursed_Tomb_Dark_Crypt_Ghosts_B_137` |
| `BGM_FallenKing` | 타락한 왕 보스전 | `Soundscape_Evil_Lurking_…_Fm_120`, `Music_Spark_of_Power_Am_100` |

**제약**

- 위 후보는 파일명으로 추린 참고 자료다. 직접 청취한 내용과 측정값을 우선하고, 청취할 수 없으면 파형 분석을 근거로 삼는다.
- 편집이 필요한 곡은 원본을 비교 후보로만 두고 이유를 적는다. 적용할 곡이 없으면 현재 Cue를 유지한다.
- `BGM_Forest`는 이미 숲 맵에 연결돼 있어, 곡을 바꾸면 게임에 바로 적용된다. 나머지 네 항목은 마일스톤 7단계에서 연결한다.
- 신규 보스 두 곡은 전투 박자가 약해 1순위 후보를 임시로 넣었다. 맞는 곡이 없으면 사용자가 새 곡을 준비한다. 검색어는 대사제 `dark cathedral choir ritual boss battle loop`, 타락한 왕 `fallen king epic orchestral final boss war drums loop`다.

## 핵심 단계

- [x] **1. 항목 등록:** 네 항목을 새로 만들고 다섯 항목에 설명과 참고 후보를 넣는다. `BGM_Forest`의 확인을 푼다.
- [x] **2. Codex 선택:** `Sound Cue Auditor` 창을 닫고 Codex에 [프롬프트](#codex-프롬프트)를 보낸다. 미확인 항목마다 적합한 원곡을 선택하거나 보류 이유를 남긴다. 비교할 곡이 여럿이면 후보에 추가하고 차이를 메모한다.
- [ ] **3. 사용자 확인:** 창에서 "미확인만"을 켜고 들어 본다. 마음에 들면 "확인"을 켜고, 아니면 다른 후보로 "교체"하거나 메모에 이유를 적는다.
- [ ] **4. 기록:** 저장된 선택을 읽어 [사운드 진행 현황](../Sound_Progress.md)과 [월드 설계서](../../GameDesign/World_Design.md#에셋-목록)를 갱신한다. 맞는 곡이 없는 용도는 새로 찾을 곡의 조건을 적는다.

## Codex 프롬프트

```text
2D 픽셀아트 액션 탐험 게임의 배경음을 고르는 작업이다. 음원을 분석해 Unity의 Sound Cue Auditor 기록에 곡을 직접 선택해 줘. 이 작업은 승인된 상태이니 계획 승인을 다시 묻지 말고 진행해 줘.

[대상] BGM_Forest, BGM_Village, BGM_Castle, BGM_HighPriest, BGM_FallenKing. 이 중 "확인"이 꺼진 항목만 고른다.
[음원] Assets/@tempAssets/9_Sound/ 아래의 WAV 전체

[분석 방식]
1. 네가 오디오를 직접 들을 수 있는지 먼저 밝혀 줘. 들을 수 없으면 들은 것처럼 쓰지 말고, 파형 측정과 파일 이름으로 골라 줘.
2. 모든 WAV의 길이를 확인하고, 20초 이상인 파일(65개 안팎)을 전부 비교해 줘. 물소리, 비, 기계 소리처럼 음악이 아닌 것은 빼 줘.
3. 남은 파일마다 평균 음량, 에너지 변화, 타격음의 빈도와 추정 BPM, 저음·중음·고음의 비율, 반복 이음매(끝과 처음의 차이, 앞뒤 무음)를 측정해 줘.
4. 등록된 후보와 파일명은 참고만 해 줘. 실제 청취 결과와 측정값을 우선해 반복할 때 이음매가 자연스러운지, 효과음이 묻힐 위험이 있는지 비교해 줘. BPM과 분위기 추정은 직접 들은 사실과 구분해 줘.

[게임]
- 어두운 중세 판타지다. 기사가 숲에서 출발해 사제들의 마을을 지나 무너진 왕의 성으로 간다.
- 한 지역에 12~15분쯤 머물러 탐색 곡은 여러 번 반복된다. 보스전은 3~4분이다.
- 칼 휘두르는 소리, 피격음, 발소리가 배경음 위에 겹친다.

[용도]
1. BGM_Forest: 밝은 입구에서 점점 어두워지는 숲. 신비롭고 차분하며 모험을 시작하는 느낌. 지금 곡이 가장 맞으면 그대로 두고 후보만 더해 줘.
2. BGM_Village: 저녁의 버려진 마을. 광장은 따뜻하고 조용하지만 외곽은 쓸쓸하다. 북적이는 활기찬 곡은 맞지 않는다.
3. BGM_Castle: 마지막 지역. 웅장하고 긴장감이 있지만 보스전보다는 약해야 한다.
4. BGM_HighPriest: 납골당에서 봉인을 푸는 타락한 대사제. 종교적이고 불길하며 전투의 긴박함이 있어야 한다.
5. BGM_FallenKing: 최종 보스. 왕좌 홀의 검 결투와 폭풍 속의 거인. 가장 무겁고 강렬해야 한다.
- Combat Loop는 첫 번째 보스전에서 쓰는 곡이다. 강도의 비교 기준으로만 쓰고 고르지 마.
- Title, 사당, 엔딩에서 쓰는 곡을 고르면 메모에 겹친다고 적어 줘.
- 숲 → 마을 → 대사제 → 성 → 타락한 왕 순서로 강도가 자연스럽게 올라가야 한다.

[선택과 후보 등록]
- 원본 그대로 쓸 수 있는 1순위만 Cue에 적용해 줘. 현재 클립이 가장 적합하거나 적용할 원본이 없으면 클립을 그대로 둬.
- 비교할 가치가 있는 원본은 기존 후보를 유지하면서 중복 없이 추가해 줘. 개수를 채우려고 부적합한 후보를 넣지 마.
- 모든 WAV는 그대로 둬. 자르기, 편집, 새 음원 생성은 보류해 줘. 편집이 필요한 원본은 비교 후보와 메모로만 남겨 줘.

[메모 규칙]
- 추천할 후보가 여럿이면 파일명으로 구분해 추천 순서와 차이를 짧게 적어 줘. 기존 후보 목록의 표시 순서에 의존하지 마.
- "[확인 필요]"에는 분위기나 반복 이음매처럼 판단이 어려운 부분과 직접 비교해 들을 지점을 적어 줘.
- "[편집 필요]"에는 원본 파일명과 그대로 쓸 수 없는 이유를 적어 줘. 자를 구간을 정할 필요는 없어.
- "[없음]"은 편집 후보까지 포함해 맞는 소리가 없을 때 써 줘. 이유와 새로 찾을 영어 검색어를 적어 줘.
- 기존 사용자 메모는 보존해 줘. 기록할 내용이 없으면 빈 문자열을 넣어 줘.

[Unity에 기록하는 방법]
- 이 프로젝트를 연 Unity Editor가 켜져 있다. Play 중이면 기록하지 말고 알려 줘.
- 기록 파일(.asset)을 글자로 직접 고치지 마. 아래 코드를 프로젝트 밖의 임시 .cs 파일로 저장하고, 프로젝트 폴더에서 실행해 줘.
  unity command script eval --file <임시 파일 경로> --timeout 30
- Choose 호출 예시는 실제 분석 결과와 Assets부터 시작하는 경로로 바꿔 줘. 세 번째 인자는 적용할 원본 경로이고, 기존 클립을 유지할 때는 null을 넣어 줘. 이후 경로는 비교 후보로만 추가돼.
- 한 번에 10개 이하씩 나눠 실행하고, 출력된 결과를 확인해 줘.
- 명령이 실패하면 다른 방법으로 우회하지 말고 멈춘 뒤 오류를 알려 줘.

using UnityEditor; using UnityEngine; using ProjectRE;
var review = AssetDatabase.LoadAssetAtPath<SoundCueReview>(SoundCueReview.AssetPath);
string log = "";
void Choose(string cueName, string memo, string selected, params string[] candidates)
{
    var cue = AssetDatabase.LoadAssetAtPath<SoundCue>("Assets/Prefabs/@Data/Sound/" + cueName + ".asset");
    if (!cue) throw new System.Exception("Cue 없음 " + cueName);
    var entry = review.GetOrAdd(cue);
    if (entry.Reviewed) { log += cueName + " 확인 완료, 건너뜀\n"; return; }
    AudioClip Load(string path) => AssetDatabase.LoadAssetAtPath<AudioClip>(path)
        ?? throw new System.Exception("파일 없음 " + path);
    var clips = System.Array.ConvertAll(candidates, Load);
    if (selected != null)
    {
        var chosen = Load(selected);
        SoundCueClipApplier.ReplaceClips(cue, chosen);
        if (!entry.Candidates.Contains(chosen)) entry.Candidates.Add(chosen);
    }
    foreach (var clip in clips)
        if (!entry.Candidates.Contains(clip)) entry.Candidates.Add(clip);
    if (!string.IsNullOrEmpty(memo) && !(entry.Memo ?? "").Contains(memo))
        entry.Memo = string.IsNullOrEmpty(entry.Memo) ? memo : entry.Memo + "\n" + memo;
    log += cueName + " → " + (selected ?? "기존 클립 유지") + " / 후보 " + entry.Candidates.Count + " / " + entry.Memo + "\n";
}

Choose("BGM_Village", "1순위 A는 음량 변화가 작고 2순위 B는 후반이 강함", "Assets/…/A.wav", "Assets/…/B.wav");
Choose("BGM_Castle", "[편집 필요] C.wav 끝의 무음으로 반복이 끊김", null, "Assets/…/C.wav");

EditorUtility.SetDirty(review);
AssetDatabase.SaveAssetIfDirty(review);
return log;

[하지 말 것]
- "확인" 체크는 켜지 마. 사용자가 들어 본 뒤 켠다.
- "확인"이 이미 켜진 항목, 재생 시점 설명, 음량은 바꾸지 마.
- Scene, Prefab, 코드, 문서는 고치지 마. 커밋도 하지 마.
- 선택한 음원의 .meta가 바뀌는 것은 정상이다. Import 규칙이 자동으로 적용된 것이니 되돌리지 마.
- 음원을 외부 서비스에 올리지 마. 새 패키지가 필요하면 설치하기 전에 물어봐 줘. 지금 Python에는 numpy와 matplotlib이 있다.

끝나면 항목별로 고른 곡과 이유, 메모를 남긴 항목만 한국어로 짧게 알려 줘. 임시 파일은 네가 만든 것만 지워 줘.
```

## 검증 기준

- 미확인 항목마다 원본 그대로 쓸 곡이 선택됐거나, 기존 클립을 유지하고 `[편집 필요]` 또는 `[없음]` 사유를 남겼다.
- 비교 후보가 여럿이면 메모에서 추천 순서와 차이를 알 수 있다. 편집이 필요한 곡을 새로 적용하거나 WAV를 수정·생성하지 않았다.
- Codex 작업 뒤에도 "확인"은 꺼져 있고, 이미 확인한 다른 항목은 바뀌지 않았다.
- 사용자가 고른 곡을 두 번 이상 반복해 들어도 이음매가 튀지 않는다.
- 보스 곡이 탐색 곡보다 긴장감이 높고, 최종 보스 곡이 가장 강하게 들린다.
