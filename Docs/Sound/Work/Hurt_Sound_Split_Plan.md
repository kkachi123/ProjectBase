# 피격 소리 분리 계획

## 목표

지금은 때린 쪽(Player)이 대상과 상관없이 같은 적중음(`SFX_AttackHit`)을 내고, 맞은 쪽은 목소리 위주의 피격음 하나만 낸다. 그래서 타격음이 대상 재질과 맞지 않고, Player가 맞을 때는 타격음이 없다. 때린 쪽은 휘두르기 소리만 내고, 맞은 쪽이 자기 재질의 **타격음**과 **피격 목소리**를 함께 내도록 바꾼다.

## 변경 범위

- `PlayerSoundEmitter`: 적중음(`_attackHit`, `HitLanded` 구독)을 지운다. 피격 Cue를 타격음 `_hurtImpact`와 목소리 `_hurtVoice`로 나눈다.
- `MonsterSoundEmitter`: 피격 Cue `_hurt`를 `_hurtImpact`와 `_hurtVoice`로 나눈다.
- Cue(`Assets/Prefabs/@Data/Sound/`): 아래 표처럼 바꾼다. 이름을 바꾸는 Cue는 에셋 이름만 바꿔 기존 참조를 유지한다.

| 대상 | 타격음 Cue | 목소리 Cue |
| --- | --- | --- |
| Player | `SFX_HurtImpact` 신규(갑옷·금속 타격 후보) | `SFX_Damaged` → `SFX_HurtVoice` |
| Goblin | `Goblin_HurtImpact` 신규(지금 `SFX_AttackHit`의 피·둔기 타격 클립) | `Goblin_Hurt` → `Goblin_HurtVoice` |
| Skeleton | `Skeleton_Hurt` → `Skeleton_HurtImpact` | 없음 |
| FlyingEye | `FlyingEye_HurtImpact` 신규(물컹한 피 소리 후보) | `FlyingEye_Hurt` → `FlyingEye_HurtVoice` |
| 보스(DemonSlime) | `Boss_Hurt` → `Boss_HurtImpact` | `Boss_HurtVoice` 신규(으르렁 후보) |

- `SFX_AttackHit`는 클립을 `Goblin_HurtImpact`로 옮긴 뒤 삭제한다. Cue는 41개에서 44개가 된다.
- 선행 작업: [사운드 Cue 점검 창](Sound_Cue_Auditor_Plan.md). 후보는 점검 창 데이터(`SoundCueReview`)에 넣는다.
- 문서: [사운드 구조](../Architecture/Sound_Architecture.md), [게임 기획서 사운드 목록](../../GameDesign/Game_Design_Document.md#사운드-목록)의 Player "적중" 항목.
- 재생 규칙:
  - 타격음은 체력이 줄 때마다 낸다. 사망하는 타격에도 낸다.
  - 목소리는 살아 있는 동안 맞을 때마다 낸다. 사망하는 타격에는 사망음만 낸다.
  - 목소리 Cue가 비어 있는 대상(Skeleton)은 타격음만 낸다.
- 휘두르기·몬스터 공격음(공격 시작 때)과 적중 히트 스톱(`PlayerHitFeedback`)은 바꾸지 않는다.

## 핵심 단계

- [ ] 1. Cue 재구성: 이름 변경·신규 Cue를 만들고, 신규 Cue에는 초기 클립을 넣는다. 점검 창 데이터에 새 Cue 항목을 만들고 기존 피격 후보를 타격음·목소리 Cue로 나눠 옮긴다. 결과: 사용자가 점검 창에서 후보를 듣고 고를 수 있다.
- [ ] 2. 코드 수정: 두 Emitter의 피격 재생을 타격음·목소리로 나누고 Player 적중음을 지운다. 결과: 컴파일 오류 0건.
- [ ] 3. Prefab 연결: Player, Goblin·Skeleton·FlyingEye 변형 Prefab, DemonSlime의 피격 Cue 칸을 표대로 채운다. 결과: 모든 Emitter의 Cue 칸이 표와 같다.
- [ ] 4. 클립 교체: 사용자가 고른 후보로 Cue를 바꾸고, 새 클립은 Import 규칙(Vorbis 0.7, 효과음 Decompress On Load·Mono, 44.1kHz 이하)과 Cue 음량(효과음 -14dB 기준)을 맞춘다. 결과: 고른 후보가 Cue에 들어 있고 점검 창에서 확인 표시가 된다.
- [ ] 5. 검증과 문서: Play로 확인하고 구조 문서·기획서·진행 현황을 고친다.

## 검증 기준

- Player가 Goblin·FlyingEye·보스를 때리면 타격마다 해당 대상의 타격음과 목소리가 나고, Skeleton은 타격음만 난다. `SFX_AttackHit`는 나지 않는다.
- 몬스터를 처치하는 타격에서는 타격음과 사망음이 나고 목소리는 나지 않는다.
- Player가 몬스터·함정에 맞으면 `SFX_HurtImpact`와 `SFX_HurtVoice`가 나고, 사망할 때는 타격음과 사망음이 난다.
- 적중 히트 스톱과 피격 화면 흔들림은 이전과 같다.
- Cue 44개 모두 클립이 있고, Emitter의 Cue 참조가 빠진 Prefab이 없다. 게임 Console 오류 0건.
