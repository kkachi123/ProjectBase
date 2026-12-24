# 효과음 선정·연결 계획

## 목표

- **빈 소리 채우기:** 임시 소리를 쓰거나 소리가 없는 기믹·함정·적에 맞는 효과음을 넣는다.
- **바닥별 발걸음:** 모든 맵에서 풀 밟는 소리가 나는 문제를 고쳐, 밟은 바닥에 맞는 발걸음과 착지음을 낸다.

Codex가 실제 음원을 분석해 원본 그대로 쓸 수 있는 효과음만 Cue에 적용한다. 비교할 후보는 `Sound Cue Auditor`에 추가하고 차이를 메모한다. 편집이 필요한 원본은 후보로만 남긴다. 사용자가 들어 보고 "확인"을 켜서 확정한다.

효과음은 1단계를 모두 확인한 뒤 2단계를 등록한다. "미확인만"에 함께 보이는 음악은 [음악 선정 계획](Music_Selection_Plan.md)에서 다룬다.

## 1단계 항목

효과음 33개를 등록했다. 항목의 재생 시점 설명을 기준으로 소리를 고른다. 파일명으로 추린 기존 후보는 참고용이다.

| 구분 | 항목 | 지금 소리 | 연결할 곳 |
| --- | --- | --- | --- |
| 레버 | `SFX_Lever` | `SFX_Door` | F4·C3 Scene의 `Lever` `_pullSound` |
| 문·도개교 | `SFX_Gate`, `SFX_Drawbridge` | 없음 | 재생 지점 추가 |
| 금 간 벽 | `SFX_WallCrack`, `SFX_WallBreak` | `Boss_SwordWave_Hit`, `Trap_PlatformCrumble` | `BreakableWall` Prefab |
| 벽 붙기 | `SFX_WallSlide` | `SFX_Land` | `PlayerSoundEmitter`의 `_wallSlide` |
| 획득 | `SFX_HealthShard`, `SFX_AbilityPickup` | `SFX_Pickup`(상자 여는 소리) | 체력 조각과 능력 획득물 Prefab의 `_pickupSound` |
| 잠긴 문 | `SFX_Locked` | 없음 | 재생 지점 추가 |
| 보스전 | `SFX_BossBarrier`, `Boss_Stagger` | 없음 | 재생 지점 추가. 그로기는 [보스전 연출 계획](../../FSM/Work/Boss_Battle_Presentation_Plan.md)에서 연결한다 |
| 함정 | `Trap_ArrowLaunch`, `Trap_ArrowHit`, `Trap_FireJet`, `Trap_SpikeHeadSlam` | 없음 | 재생 지점 추가 |
| 발걸음·착지 | 흙·돌·나무마다 `SFX_Footstep_*_1·2`, `SFX_Land_*` | 풀 소리 | [바닥별 발걸음 구성](#바닥별-발걸음-구성) |
| 신규 적 | `Mushroom_*`, `Ghost_*`, `BlueMage_*`, `SkeletonKnight_*`의 `Hurt`·`Death` | 없음 | 적을 만들 때 `MonsterSoundEmitter` |
| 대화 | `UI_Dialogue` | 없음 | 재생 지점 추가 |

- 문과 도개교 소리는 레버를 당겨 움직일 때만 낸다. 이미 열린 맵에 들어올 때는 내지 않는다.
- 벽 점프는 `SFX_Jump`, 무기 조각은 `SFX_Pickup`을 그대로 쓴다.

## 2단계 항목

동작이 없는 신규 적의 공격과 신규 보스의 소리 24개다. **미리 골라 두는 것이며 나중에 바뀔 수 있다.** 공격 종류와 타격 시점이 정해지면 마일스톤 5~6단계에서 다시 확인하고, 항목을 늘리거나 줄인다. 등록할 때 재생 시점 설명 앞에 "[변경 가능]"을 붙인다.

| 대상 | 항목 | 참고 후보 |
| --- | --- | --- |
| Mushroom | `Mushroom_Attack` | `Suction_Bubble_Poof_Pop_UI_8`, `Fast_Whoosh_Hit_1` |
| 유령 | `Ghost_Attack` | `Dark_Magic_Whoosh_Spell`, `Horror_Spell_Cast_1_Scary` |
| 파란 마법사 | `BlueMage_Cast`, `BlueMage_Projectile_Hit` | `Fantasy_Spell_Cast_3`, `Fantasy_Cast_Spell_Whoosh_1` / `Magic_Spell_Cast_Hit_1`, `Magic_Fire_Hit_1` |
| Skeleton 기사 | `SkeletonKnight_Attack` | `Sword_Weapon_Swing_Ring_4`, `Weapon_Whoosh_Swing_Passby_Sword_Arrow_8_Deep_Slow` |
| 대사제 등장·피격·사망 | `HighPriest_Engage`, `HighPriest_Hurt`, `HighPriest_Death` | `Tribal_Voice_Alert_1` / `Creature_Groan_3` / `Black_Magic_Burn_1` |
| 대사제 패턴 | `HighPriest_HolyFire_Launch`, `HighPriest_HolyFire_Hit`, `HighPriest_FirePillar`, `HighPriest_Teleport`, `HighPriest_Slam` | `Magic_FireBall_Cast` / `Fire_Bomb_Hit_3` / `Fire_Strike_Spell_1` / `Dark_Magic_Transition_1` / `Bell_Spell_Shun_Lee_Attack` |
| 왕 등장·피격·쓰러짐 | `FallenKing_Engage`, `FallenKing_Hurt`, `FallenKing_Death` | `Sword_Unsheathe` / `Metal_Game_Sword_Impact_Armour_Accent` / `Monster_Voice_Death_Grunt` |
| 왕 패턴 | `FallenKing_Slash`, `FallenKing_Charge`, `FallenKing_Leap`, `FallenKing_Slam` | `Sword_Attack_1` / `Weapon_Whoosh_…_4_Deep` / `Weapon_Whoosh_…_5_Deep` / `Slam_Element` |
| 페이즈 전환 | `FallenKing_PhaseChange`(홀이 무너짐) | `Settlement_Alert_Disaster_Earthquake_…` |
| 거인 등장·피격·사망 | `FallenGiant_Engage`, `FallenGiant_Hurt`, `FallenGiant_Death` | `Monster_Voice_Roar` / `Monster_Voice_Hit_3` / `Monster_Voice_Death_2_Grunt` |

왕의 검기는 지금 보스가 쓰지 않는 `Boss_SwordWave_Launch`, `Boss_SwordWave_Hit`를 다시 쓴다. 거인의 공격 소리는 패턴을 정한 뒤 추가한다.

## 바닥별 발걸음 구성

### 바닥 종류

| 바닥 | 쓰는 곳 | 발걸음 후보 |
| --- | --- | --- |
| 풀(기본값) | 숲 야외 | 지금 소리(`GrassSteps01`, `GrassSteps04`) |
| 흙 | V1, V3, V6의 땅 | `Footsteps Pack Expanded`의 `EarthGroundSteps` |
| 돌 | F5 사당, V2 예배당, V5 종탑, V7 납골당, 성 전체, V6 석조 무덤 위 | `Footsteps Pack Expanded`의 `ConcreteSingelSteps` |
| 나무 | V4 빈집, FT 나무 위 길, F3 가지, F4 망루, V1 통로, V3 지붕, V5 발판, C3 도개교, 떨어지는 통나무·널빤지 | 한 걸음짜리 원본을 찾는다. `Empire_Game_Footsteps_Single_Wood…` 등 연속 녹음은 `[편집 필요]`로 표시한다 |

흙·돌·나무마다 `SFX_Footstep_{바닥}_1·2`와 `SFX_Land_{바닥}`을 정한다. 흙과 돌의 착지음은 `Loops/EarthGround`, `Loops/Concrete`의 `…Jump` 파일도 비교한다. 맵별 배정은 실제 화면의 바닥 그림을 보고 확정한다. 나무 발걸음에는 연속 녹음을 임시로 넣었으므로 게임에 연결하기 전에 한 걸음짜리 소리로 바꾼다.

### 구조

| 구분 | 대상 | 역할·변경 |
| --- | --- | --- |
| 추가 | `GroundSoundSet`(SO) | 바닥 한 종류의 발걸음 Cue(발 번호 순서)와 착지 Cue를 담는다 |
| 추가 | `GroundSurface` | 붙은 오브젝트와 그 자식 바닥이 쓸 `GroundSoundSet`을 알려 준다 |
| 수정 | `GroundDetector` | 지금 밟은 바닥의 Collider를 공개한다. 접지 판정은 그대로다 |
| 수정 | `PlayerSoundEmitter` | `_footsteps`와 `_land` 대신 밟은 바닥의 `GroundSoundSet`에서 소리를 고른다 |

- **찾는 방법:** 발이 닿거나 착지할 때 밟은 Collider에서 부모 쪽으로 올라가며 가장 가까운 `GroundSurface`를 쓴다.
- **맵 기본값:** 맵 하나에 바닥이 대부분 한 종류이므로 `MapRoot`에 하나만 붙인다. 다른 바닥에만 따로 붙이면 그쪽이 먼저 적용된다.
- **지정이 없는 곳:** Player Prefab에 넣은 풀 소리를 쓴다. 숲 야외와 보류 중인 랜덤 맵이 해당한다.
- **확장:** 새 바닥은 `GroundSoundSet` 에셋을 추가해 붙인다. 코드는 고치지 않는다.

## 핵심 단계

1~5단계는 지금 할 수 있고, 6~7단계는 마일스톤 7단계에서 한다.

- [x] **1. 1단계 등록:** 효과음 33개를 만들고 설명과 참고 후보를 넣는다.
- [x] **2. Codex 선택(1단계):** `Sound Cue Auditor` 창을 닫고 Codex에 [프롬프트](#codex-프롬프트)를 보낸다. 미확인 효과음 목록과 개수를 알리고, 원본을 선택하거나 보류 이유를 남긴다.
- [ ] **3. 사용자 확인(1단계):** 창에서 "미확인만"을 켜고 들어 본다. 마음에 들면 "확인"을 켜고, 아니면 다른 후보로 "교체"하거나 메모에 이유를 적는다.
- [ ] **4. 2단계 등록:** 24개를 만들고 "[변경 가능]" 설명과 참고 후보를 넣는다.
- [ ] **5. 2단계 선택과 확인:** 같은 프롬프트를 다시 보내고, 같은 방법으로 확인한다.
- [ ] **6. 바닥별 발걸음:** 구조를 만들고 바닥 네 종류의 에셋을 맵에 배정한다. 배치가 끝나는 마일스톤 5단계 뒤에 해서 맵을 두 번 고치지 않는다.
- [ ] **7. 연결:** Prefab과 Scene의 Cue를 바꾸고, 소리가 없던 곳에 재생 지점을 추가한다. 신규 적과 보스는 만들 때 연결하고 소리를 다시 확인한다.

## Codex 프롬프트

1단계와 2단계에 같은 프롬프트를 쓴다. 확인이 꺼진 항목만 고르므로 이번 단계의 항목만 대상이 된다.

```text
2D 픽셀아트 액션 탐험 게임의 효과음을 고르는 작업이다. 음원을 분석해 Unity의 Sound Cue Auditor 기록에 소리를 직접 선택해 줘. 이 작업은 승인된 상태이니 계획 승인을 다시 묻지 말고 진행해 줘.

[대상] Assets/Editor/Sound/SoundCueReview.asset에서 "확인"(Reviewed)이 꺼진 항목 전부. 이름이 BGM_으로 시작하는 항목은 뺀다. 고르기 전에 대상 목록과 개수를 먼저 알려 줘.
[음원] Assets/@tempAssets/9_Sound/ 아래의 WAV 전체
[참고] Docs/Sound/Work/Sound_Effect_Plan.md

[분석 방식]
1. 네가 오디오를 직접 들을 수 있는지 먼저 밝혀 줘. 들을 수 없으면 들은 것처럼 쓰지 말고, 파형 측정과 파일 이름으로 골라 줘.
2. 전체 WAV는 5,027개 안팎이다. 파일마다 길이, 최대 음량, 평균 음량, 앞쪽 무음, 타격이 시작되는 시각, 저음·중음·고음의 비율을 측정해 줘. 오래 걸리면 폴더별로 나눠 줘.
3. 항목의 재생 시점 설명(Description)에 맞춰 전체 WAV에서 후보를 추려 줘. 실제 청취 결과와 측정한 타격 시점, 음량, 주파수 분포, 잔향 길이를 우선해 줘. 파일명과 기존 후보는 참고만 해 줘.
4. 측정 수치만으로 재질이나 느낌을 단정하지 마. 확신이 없으면 메모에 "[확인 필요]"를 남겨 줘.

[게임]
- 어두운 중세 판타지다. 은빛 판금 갑옷을 입은 기사가 숲, 버려진 마을, 무너진 성을 탐험한다.
- 배경음과 전투 소리가 함께 나므로 짧고 시작이 분명한 소리가 좋다. 앞쪽 무음은 0.05초 이하가 좋다.
- 현대적인 기계음과 전자음은 맞지 않는다. 사람 목소리는 적과 보스에만 쓴다.

[길이와 느낌]
- 레버 1.5초 이하 / 문 3초 이하 / 도개교는 쇠사슬과 바닥에 닿는 묵직한 소리
- 벽 타격 1초 이하, 세 번 연달아 들어도 거슬리지 않게 / 벽 부서짐은 타격보다 크고 묵직하게 2.5초 이하
- 벽 붙기 0.7초 이하, 자주 나므로 작고 부드럽게
- 체력 조각과 능력 획득은 밝고 신비롭게. 능력 획득이 더 특별하게 들려야 한다. 상자 여는 소리는 맞지 않는다
- 함정 1초 안팎. 화살 발사와 부딪힘이 구분되게
- 피격 0.7초 이하, 자주 나므로 가볍게 / 사망 2초 이하, 피격보다 분명하게 / 대화 넘김 0.5초 이하, 작게
- 설명이 "[변경 가능]"으로 시작하는 항목은 동작이 아직 없다. 우선 고르되 메모는 필요할 때만 남겨 줘

[발걸음과 착지음]
- 비교 기준은 지금 쓰는 풀 소리다. SFX_Footstep_1(왼발), SFX_Footstep_2(오른발), SFX_Land(착지)와 음량·길이를 비슷하게 맞춰 줘.
- 달릴 때 약 0.17초마다 한 걸음씩 나므로 길고 울리는 소리는 피하고, 왼발과 오른발은 조금 다르게 들리는 짝으로 골라 줘.
- 흙은 SingleSteps/EarthgroundSteps, 돌은 SingleSteps/ConcreteSteps, 착지음은 Loops/EarthGround와 Loops/Concrete의 Jump 파일도 비교해 줘. 착지음은 발걸음보다 묵직해야 한다.
- 나무도 한 걸음씩 재생할 수 있는 원본을 찾아 줘. 여러 걸음이 이어지는 녹음이나 도약과 착지가 함께 든 파일은 통째로 적용하지 말고 후보와 "[편집 필요]" 메모만 남겨 줘.

[선택과 후보 등록]
- 원본 그대로 쓸 수 있는 1순위만 Cue에 적용해 줘. 현재 클립이 가장 적합하거나 적용할 원본이 없으면 클립을 그대로 둬.
- 비교할 가치가 있는 원본은 기존 후보를 유지하면서 중복 없이 추가해 줘. 개수를 채우려고 부적합한 후보를 넣지 마.
- 모든 WAV는 그대로 둬. 자르기, 편집, 새 음원 생성은 보류해 줘. 편집이 필요한 원본은 비교 후보와 메모로만 남겨 줘.

[메모 규칙]
- 추천할 후보가 여럿이면 파일명으로 구분해 추천 순서와 차이를 짧게 적어 줘. 기존 후보 목록의 표시 순서에 의존하지 마.
- "[확인 필요]"에는 재질이나 타격감처럼 판단이 어려운 부분과 직접 비교해 들을 지점을 적어 줘.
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

Choose("SFX_Lever", "1순위 A는 시작이 빠르고 2순위 B는 잔향이 김", "Assets/…/A.wav", "Assets/…/B.wav");
Choose("SFX_Footstep_Wood_1", "[편집 필요] C.wav 여러 걸음이 이어짐", null, "Assets/…/C.wav");
Choose("SFX_Gate", "[없음] 이유와 검색어", null);

EditorUtility.SetDirty(review);
AssetDatabase.SaveAssetIfDirty(review);
return log;

[하지 말 것]
- "확인" 체크는 켜지 마. 사용자가 들어 본 뒤 켠다.
- "확인"이 이미 켜진 항목, 재생 시점 설명, 음량은 바꾸지 마.
- Scene, Prefab, 코드, 문서는 고치지 마. 커밋도 하지 마.
- 선택한 음원의 .meta가 바뀌는 것은 정상이다. Import 규칙이 자동으로 적용된 것이니 되돌리지 마.
- 음원을 외부 서비스에 올리지 마. 새 패키지가 필요하면 설치하기 전에 물어봐 줘. 지금 Python에는 numpy와 matplotlib이 있다.

끝나면 고른 항목 수와, 메모를 남긴 항목의 이름과 이유만 한국어로 짧게 알려 줘. 임시 파일은 네가 만든 것만 지워 줘.
```

## 검증 기준

**음원 선정 후**

- 대상마다 원본 그대로 쓸 소리를 선택했거나, 기존 클립을 유지하고 `[편집 필요]` 또는 `[없음]` 사유를 남겼다.
- 비교 후보가 여럿이면 메모에서 추천 순서와 차이를 알 수 있다. 연속 발걸음 등 편집이 필요한 소리를 새로 적용하거나 WAV를 수정·생성하지 않았다.
- Codex 작업 뒤에도 "확인"은 꺼져 있고, 이미 확인한 항목은 바뀌지 않았다.

**사용자 확정 및 게임 연결 후**

- 풀·흙·돌·나무 바닥에서 걸을 때와 착지할 때 각각 맞는 소리가 난다.
- 돌바닥에서 나무 발판으로 점프 없이 걸어가도 다음 걸음부터 소리가 바뀐다.
- 맵을 옮겨도 이전 맵의 발걸음이 남지 않는다.
- 레버를 당기면 레버 소리와 문·도개교 소리가 나고, 열린 맵에 다시 들어오면 나지 않는다.
- 모든 새 Cue에 클립이 있고, 사용자가 점검 창에서 확인 표시를 남겼다.
- 점프, 공격, 콤보, 벽 붙기 동작은 이전과 같고 Console에 오류가 없다.
