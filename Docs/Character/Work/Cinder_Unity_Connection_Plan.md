# 잿불 악마 Unity 연결 계획

## 목표

잿불 악마(Cinder)를 독립된 보스로 만들어 보스방의 DemonSlime을 대신하게 한다. 완료하면 보스방에서 근거리 3콤보, 갈라지는 불덩이, 도약, 포효, 그로기, 사망이 새 그림과 맞는 판정으로 동작한다. 이 작업은 [캐릭터 교체 계획](Pixelcore_Character_Replacement_Plan.md)의 보스 연결 단계에 해당한다.

## 변경 범위

원본은 `E:\Unity\Project\PixelcoreWork\ProjectBase\Character\Cinder\out\`에 있다. 시트 규격은 그 상위 폴더의 `DECISIONS.md`, 장별 시간은 `out\`의 `timing.json`·`fireball.json`·`howlfire.json`을 따른다. 동작을 정한 이유는 [동작 제작 결과](Result/Cinder_Animation_Result.md)에 있다. 거리 단위는 Unity unit이며 1 unit은 32px이다.

### 에셋

모두 `Assets/Prefabs/Agent/Boss/Cinder/`에 두고 `Boss/DemonSlime/`의 파일은 수정하지 않는다. 불덩이를 만들기 전인 1~2단계에만 기존 검기 투사체를 임시로 참조하고, 3단계에서 연결을 끊는다.

```text
Assets/Prefabs/Agent/Boss/
├─ Cinder/
│  ├─ Cinder.prefab
│  ├─ Sprites/             동작 시트 13장(Move 제외), 포효 불길 2장
│  ├─ Animations/          대기, 그로기, 일어남, 사망 클립
│  │  └─ Combat/           공격, 도약, 포효 클립과 Animator Controller
│  ├─ Projectile/          갈라지는 불덩이, 어깨 화염탄
│  └─ ScriptableObjects/   능력치, 이동, 표시 정보, 공격, 후속 공격, 패턴
└─ DemonSlime/             교체가 확정될 때까지 그대로 둔다
```

| 에셋 | 만드는 방법 |
| --- | --- |
| `Cinder.prefab` | `DemonSlime.prefab`을 복사해 만든다. Variant로 만들지 않아 DemonSlime을 삭제해도 영향이 없다. 몸통 판정은 대기 자세에 맞춰 폭 3.2, 높이 4.4로 둔다. |
| 데이터 | DemonSlime의 ScriptableObject를 복사해 Cinder 이름으로 바꾸고 서로의 참조를 새 파일로 연결한다. 판정·패턴·표시 이름은 아래 기준으로 고친다. |
| 어깨 화염탄 | 기존 그림, 클립, Prefab, 데이터를 `Projectile/`에 복사한다. 그림과 동작은 같다. |
| 보스방 `Map_06_BossRoom.unity` | DemonSlime 인스턴스를 같은 위치의 `Cinder.prefab`으로 바꾼다. 보스의 `_arena`와 보스를 가리키는 참조 4개(체력 2, 교전 2)를 다시 연결한다. |

- 스프라이트는 32 PPU, Point 필터, 압축과 밉맵 없음, 발밑 피벗으로 자른다. 포효 불길은 폭이 3344px이므로 최대 크기를 4096으로 둔다.
- 복사, 자르기, 클립 생성은 Unity CLI로 처리하고 프로젝트에 가져오기 코드를 추가하지 않는다.
- 처치 기록은 보스방의 `BossDefeatRecord`가 보관하므로 Prefab을 바꿔도 기록 식별자를 유지한다. 표시 이름은 "잿불 악마"로 한다.
- `Boss/DemonSlime/` 에셋의 삭제는 새 보스를 확정한 뒤 사용자에게 확인한다.

### 코드

연결이 끝나면 DemonSlime 에셋을 삭제하고 스크립트는 Cinder와 이후 보스가 함께 쓴다. 그림을 가져오기 전에 특정 보스와 무기 이름을 공용 이름으로 정리한다.

**공용 이름 정리.** 파일과 클래스 이름을 함께 바꾸고 `.meta`를 유지해 DemonSlime의 Prefab·데이터 연결을 보존한다.

| 현재 | 변경 | 역할 |
| --- | --- | --- |
| `GroundedBossCleaveSO` | `GroundedBossStrikeSO` | 타격 프레임에 사각형 타격을 한 번 적용한다. 넉백 배율과 수평 밀기를 설정값으로 받아 포효도 처리한다. |
| `GroundedBossSwordWaveSO` | `GroundedBossProjectileAttackSO` | 경로를 경고하고 발사 프레임에 후속 공격을 실행한다. 타격 목록이 있으면 근접 타격도 한다. |
| `BossSwordWaveFollowUpSO` | `BossLaneProjectileFollowUpSO` | 세 높이 중 하나를 비우고 두 경로에 투사체를 생성한다. |
| `DemonSlimeAnimator` | `GroundedBossAnimator` | 전투 상태를 Animator 값으로 전달한다. |
| `DemonSlimeCombatSetup` | `GroundedBossCombatSetup` | 지상 보스의 전투 부품을 조립한다. |
| `DemonSlimeStateFactory`, `DemonSlimeStateData` | `GroundedBossStateFactory`, `GroundedBossStateData` | 대기·공격·그로기·사망 상태와 전이를 구성한다. |
| `DemonSlimeStaggerState` | `GroundedBossStaggerState` | 체력 조건에서 한 번 그로기를 유지한다. |
| `DemonSlimeIdleState` | `BossIdleState` | 다음 공격 조건을 기다린다. |

- 스크립트 폴더 `Boss/DemonSlime/`은 `Boss/Grounded/`로 바꾼다.
- `GroundedBossHowlingSO`는 DemonSlime의 포효가 쓰므로 남겨 두고 DemonSlime과 함께 삭제한다. Cinder의 포효는 `GroundedBossStrikeSO`를 쓴다.
- 검기와 데몬 슬라임을 가리키는 주석과 툴팁을 공용 표현으로 고친다.

**기능 추가.** 새 스크립트는 하나다. 근거리 콤보, 포효, 일어남은 데이터와 Animator로 만든다.

| 파일 | 역할과 변경 |
| --- | --- |
| `Assets/Scripts/Projectile/SplitProjectile2D.cs` (신규) | `AgentProjectile2D`를 상속한다. 손 위치에서 생성 위치까지 벌어지며 이동하고, 도착하면 판정을 켜고 직진한다. 손 위치와 갈라지는 시간은 Prefab에 둔다. |
| `AgentProjectile2D.cs` | 초기화(`Initialize`)와 이동(`Advance`)을 하위 클래스가 바꿀 수 있게 한다. 기존 투사체의 동작은 같다. |
| `GroundedBossLeapAttackSO.cs` | 착지할 때 공격 착지인지 이동 착지인지 알린다. 기본은 공격 착지다. |
| `GroundedBossBounceAttackSO.cs` | 시작 벽으로 가는 도약을 이동 착지로 지정한다. |
| `BossAttackContext.cs`, `GroundedBossAnimator.cs`, `GroundedBossCombatSetup.cs` | 착지 종류를 Animator 값으로 연결한다. |

- **던지기 데이터:** `GroundedBossProjectileAttackSO`의 타격 목록을 비워 근접 피해를 없앤다. `_impactSound`가 비어 있으면 오류가 나므로 던지는 소리를 넣는다.
- **두 갈래 경로 데이터:** `BossLaneProjectileFollowUpSO`의 발사 거리를 6.5로 둔다. 생성 위치가 불덩이의 직진 시작점이 된다.

### 문서

구조가 바뀐 단계에서 해당 문서를 함께 고치고 같은 커밋에 넣는다.

| 문서 | 고칠 내용 | 단계 |
| --- | --- | --- |
| [Agent FSM 구조](../../FSM/Architecture/Agent_FSM_Architecture.md) | 보스 클래스 그림·역할 표·소스 링크의 이름 | 0 |
| [공격 전략 구조](../../FSM/Architecture/Attack_Strategy_Architecture.md) | 근접·투사체·후속 공격의 이름 | 0 |
| 같은 문서 | 패턴과 거리, 불덩이 경로, 착지 구분, 포효 설명 | 2~5 |
| [투사체 풀링 구조](../../FSM/Architecture/Projectile_Pooling_Architecture.md) | 투사체 종류와 `SplitProjectile2D`의 관계 | 3 |
| [Combat Editor 구조](../../FSM/Architecture/Combat_Editor_Architecture.md) | 보스 편집 항목 수 | 2~5 |
| [사운드 구조](../../Sound/Architecture/Sound_Architecture.md) | 보스 공격 소리 항목 | 2~5 |
| [Agent 제작](../../FSM/ProjectSkill/FSM_Agent_Creation_Guide.md)·[State 확장](../../FSM/ProjectSkill/FSM_State_Extension_Guide.md) Guide | 보스 예시와 폴더 경로 | 0, 예시 Prefab은 7 |
| [월드 설계서](../../GameDesign/World_Design.md), 진행 현황 | 숲 보스 이름과 상태 | 7 |

포트폴리오·Log·결과 문서는 당시 클래스 이름을 유지하고, 파일을 가리키는 링크만 새 경로로 바꾼다.

### 공격별 기준

판정은 몸 중심에서 잰 거리다. 높이를 따로 적지 않은 공격은 기존 높이에서 시작해 실제 화면으로 조정한다. 피해량은 유지한다.

| 공격 | AttackType | 판정과 동작 |
| --- | ---: | --- |
| 스트레이트 | 1 | 앞 4.8, 높이 0.2~2.9. 몸에 겹쳐 있어도 맞도록 몸 중심에서 시작한다. |
| 반대 손 스트레이트 | 5 | 앞 5.5, 높이 0.2~2.9 |
| 내려찍기 | 6 | 앞 3.6, 높이 0~3. 피해는 스트레이트와 같은 2 |
| 도약, 연속 도약 | 2 | 용암이 퍼지는 앞 3.9, 뒤 3.4, 바닥에서 높이 2.1. 점프로 피할 수 있다. |
| 불덩이 던지기 | 3 | 근접 타격 없음. 투사체 피해 2, 속도 10 |
| 포효 | 4 | 앞뒤 4씩, 바닥에서 높이 2.1. 점프로 피할 수 있다. |

- **패턴:** A는 스트레이트, 반대 손 스트레이트, 내려찍기 순서다. B의 가운데 공격은 스트레이트로 한다. C는 불덩이 던지기 두 번, D는 연속 도약을 유지한다. 근거리 기준은 6에서 4.8로 줄인다.
- **불덩이:** 앞 3.8, 높이 3.5인 손 위치에서 보스 뒤에 그린다. 0.07초 뒤 갈라져 0.2초 동안 두 높이로 벌어지고 약 6.5 지점부터 직진한다. 벌어지는 동안은 판정이 없고, 경고는 판정이 있는 직진 구간에 표시한다. 벽이 가까우면 시작 위치와 벌어지는 끝 위치를 벽 앞으로 당긴다. 판정은 높이 1.4의 사각형으로 두어 경고 띠와 맞추고, 두 높이의 간격은 현재 검기 규칙을 따른다.
- **갈라짐과 포효 불길:** `Visual`의 자식 SpriteRenderer를 던지기·포효 클립에서 재생한다. 별도 스크립트는 없다. 포효 불길은 뒤쪽을 보스 뒤, 앞쪽을 보스 앞에 그린다. 다른 상태로 넘어가면 보이지 않아야 한다.
- **착지:** 연속 도약 전에 벽으로 이동하는 도약만 이동 착지를 쓴다. 이동 착지에는 피해, 용암, 화면 흔들림이 없다.
- **그로기:** 그로기 클립은 마지막 장에서 멈추고, 1초가 지나면 일어남을 거쳐 대기로 돌아간다. 일어남 0.46초는 다음 공격까지의 회복 0.8초 안에 끝난다.

### 이벤트

| 클립 | `OnAnimationOnFrame` | `OnAnimationEnd` |
| --- | ---: | --- |
| 스트레이트, 반대 손, 내려찍기, 던지기 | 0.91초 | 끝나기 0.01초 전 |
| 포효 | 0.99초. 불길은 0.91초에 시작하고 이때 앞뒤 3.3까지 퍼진다. | 끝나기 0.01초 전 |
| 도약 준비 | 0.28초 | 없음 |
| 공격 착지, 이동 착지 | 없음 | 0.49초 |
| 그로기, 사망 | 없음 | 끝나기 0.02초 전 |

불덩이 소멸 클립은 마지막에 `OnProjectileDeathFinished`를 호출한다.

## 핵심 단계

각 단계는 사용자가 보스방에서 확인하고 확정한 뒤 커밋한다.

- [x] **0. 공용 이름 정리.** 보스 스크립트의 이름과 폴더를 정리하고 `GroundedBossStrikeSO`에 넉백 설정을 더한다. 보스방의 DemonSlime이 정리 전과 같게 싸우는지 확인하고 구조 문서와 Guide의 이름을 맞춘다.
- [x] **1. Cinder Prefab과 보스방 배치.** 시트를 가져와 클립과 Controller를 만들고, 복사한 Prefab과 데이터에 연결해 보스방에 놓는다. 공격 구조는 기존과 같게 두고, 스트레이트 하나로 예고·판정·회복을 먼저 맞춘다.
- [x] **2. 근거리 3콤보.** 반대 손 스트레이트와 내려찍기를 추가하고 패턴 A·B, 공격별 판정, 근거리 기준을 바꾼다.
- [x] **3. 불덩이.** `SplitProjectile2D`와 투사체 Prefab을 만들고, 던지기와 후속 공격 데이터를 새 투사체에 연결한다.
- [x] **4. 도약.** 두 착지를 구분하고 도약 판정을 용암 범위에 맞춘다.
- [x] **5. 포효.** 앞뒤 불길을 붙이고 판정을 맞춘다.
- [x] **6. 그로기, 일어남, 사망.** 일어남 상태를 추가하고 그로기와 사망 흐름을 확인한다.
- [ ] **7. 전체 확인과 정리.** 보스방 전투를 처음부터 끝까지 확인한다. 사용자가 삭제를 승인하면 `Boss/DemonSlime/` 에셋과 `GroundedBossHowlingSO`를 지운다. 이 계획을 결과 문서로 정리하고 삭제한 뒤, [캐릭터 외형](../Character_Progress.md)·[FSM](../../FSM/FSM_Progress.md) 진행 현황과 남은 문서를 갱신한다. [보스 전투 연출 계획](../../FSM/Work/Boss_Battle_Presentation_Plan.md)의 검기 항목과 거리 기준은 새 공격에 맞춘다.

사망 후 잔해를 남기거나 서서히 없애는 표현은 보스 전투 연출 계획의 5단계에서 다룬다.

## 검증 기준

같은 검증은 처음 1회와 수정 후 재시도 2회까지 실행한다. 그래도 실패하면 멈추고 실패 내용과 선택지를 보고한다. Play를 시작하기 전에 저장되지 않은 Scene이 있는지 확인하고, 끝난 뒤 git 변경을 확인한다.

- 이름 정리 뒤 DemonSlime의 모든 공격, 그로기, 사망이 정리 전과 같고 Prefab·데이터에 누락된 스크립트가 없다. 현재 코드에 `DemonSlime`, `SwordWave`, `Cleave`가 들어간 클래스 이름이 남지 않는다.
- 잘린 장수, 피벗, 클립 길이, 이벤트 시점이 JSON과 위 표에 일치한다. 컴파일과 Console에 오류가 없고 누락된 참조가 없다. 3단계 이후 `Boss/Cinder/`의 에셋이 `Boss/DemonSlime/`을 참조하지 않는다.
- 좌우 어느 쪽을 봐도 발이 바닥에 닿고, 동작이 바뀔 때 몸이 튀지 않는다. 피격 점멸이 새 그림에 적용된다.
- 각 공격은 그림이 닿는 순간과 범위에서만 피해를 준다. 근거리 3콤보가 순서대로 이어지고 중단되면 남은 공격이 취소된다.
- 불덩이는 세 가지 빈 높이가 모두 나오고, 경고 구간과 실제 판정이 일치한다. 벽 근처에서 벽 밖에 생성되지 않으며 어깨 화염탄의 이동은 이전과 같다. 던지는 순간 가까이 있어도 근접 피해를 받지 않는다.
- 이동 착지는 피해를 주지 않는다. 포효는 점프로 피할 수 있고, 가까이 서 있으면 앞뒤 모두 맞는다.
- 던지기나 포효 도중 그로기·사망으로 넘어가도 불길, 경고, 판정이 남지 않는다. 그로기가 끝나면 일어남을 거쳐 전투가 이어진다.
- 구조 문서와 Guide의 클래스 이름·경로·동작이 현재 코드와 같고 `Tools/check_doc_links.py`에서 깨진 링크가 없다.
- 교전 시작부터 처치까지 체력 바, 처치 기록, 엔딩 흐름이 유지된다.
