# SPUM 캐릭터 교체 계획

> **보류(2026-12-23):** SPUM은 직접 제작하기 어렵고 맞는 에셋도 찾지 못한 대상에만 쓴다([캐릭터 에셋 기준](../../GameDesign/World_Design.md#캐릭터-에셋-기준)). 1·2단계는 완료했고 남은 단계는 그대로 진행하지 않는다. 예외로 SPUM을 쓸 대상이 생기면 아래 설계 결정을 따른다.

## 목표

SPUM을 쓰기로 정한 캐릭터를 기존 FSM과 판정에 맞게 연결한다.

## 현재 구조

- **Player:** 루트 아래 `Hero` 자식이 SpriteRenderer와 Animator(`Hero_Anim`, PPU 20)를 가진다. FSM은 `PlayerAnimationDataSO`의 파라미터(`IsHit`·`IsDeath`·`ComboTrigger`·`AttackType`·`MoveSpeed`·`IsGrounded`·`IsJump`·`IsFall`·`IsAttack`·`IsDash`)로 상태를 바꾼다. 클립은 대기, 걷기·방향 전환, 달리기, 점프 → 낙하 시작 → 낙하 반복(`Hero_jump`·`Hero_fall_start`·`Hero_fall_loop`), Dash, 3단 콤보와 끝 동작, 피격, 사망이다. 점프에서 낙하로 넘어가는 시점은 FSM이 수직 속도(0 이하)로 정한다.
- **공격 판정:** 클립 Event(`OnAnimationOnFrame`·`OnAnimationEnd`)를 Animator와 같은 오브젝트의 `AgentAnimationEventProxy`가 받아 `AgentController`에 넘긴다.
- **방향·피격:** 방향은 루트 scale x(±1)로 바꾼다. `AgentDamageFlash`는 SpriteRenderer 하나에만 동작한다.
- **몬스터·보스:** Goblin·Skeleton(지상), FlyingEye(비행), 잿불 악마(보스)가 각자 Sprite 애니메이션과 AnimationData SO를 쓴다.
- **장비:** `EquipmentDefinition`은 Id·슬롯·수치·아이콘만 가지고, `PlayerEquipmentApplier`가 수치를 반영한다. 월드 상태는 장착 장비 Id만 저장한다.
- **SPUM:** 캐릭터는 일반(`UnitType` `Unit`)과 말탄 캐릭터(`Horse`) 두 종류이고, 같은 종류끼리는 부위 계층이 같아 클립을 함께 쓸 수 있다. 일반은 `Root/BodySet/...`, 말탄 캐릭터는 `Pivot_Main/Pivot_Root/Pivot_Body/Acc/Root/BodySet/...` 경로라 두 종류의 클립은 서로 쓸 수 없고, 클립도 `0_Unit/1_Animation`과 `1_Horse/1_Animation`에 따로 있다. 사람형만 있고 PPU 32, 기본 왼쪽 방향이다. SPUM 자체 재생(`SPUM_Prefabs.PlayAnimation`)은 상태 칸 7개(`IDLE`~`OTHER`)와 이름 기반 트리거로 동작한다. `@tempAssets/**`는 git이 무시하므로 SPUM 폴더 안에 저장한 캐릭터는 git에 남지 않는다.
- **SPUM Addons(`Resources/Addons/`):**

| 묶음 | 내용 |
| --- | --- |
| 캐릭터 Prefab | `PaladinSet` 10(말탄 1), `Undead` 32, `MS_Orc` 36, `Elf` 20, `RetroHeroes` 30, `ChosunSet` 21(말탄 2), `ModernPackVer1` 200, `Legacy` 4(말탄 2) |
| 일반 클립 | `Legacy` 기본 14개(대기·이동·근접·활·마법 공격과 스킬·피격·사망·기절·앉기), `ModernPackVer1`(달리기·점프 2종·인사·앉기·잠자기), `Ver300`(창·도끼·단검 공격), `ChosunSet`(총) |
| 말탄 클립 | `Legacy/1_Horse` 12개(대기·걷기·달리기·근접·활·마법 공격·피격·사망·기절·기타 3) |
| 커스텀 | `Resources/CustomAnimation/`: 직접 만든 `JUMP`·`DASH`(0.417초)·`ATTACK1`(0.25초)·`ATTACK2`(올려베기, 0.25초)·`ATTACK3`(내려찍기, 0.4초)·`ATTACK_AIR`(칼 3회전, 0.6초)·`FALL`(JUMP 마지막 자세)·`DEATH`(`0_Die` 바닥 보정)과 `CustomSPUMController`(Title 기사가 사용) |

## 설계 결정

- **재생 방식:** SPUM 캐릭터의 `UnitRoot` Animator에 우리 Animator Controller를 넣고 SPUM 클립을 상태 클립으로 쓴다. 파라미터 이름을 각 Agent의 AnimationData SO와 같게 두어 FSM 코드는 바꾸지 않는다. `SPUM_Prefabs`는 SPUM 편집 화면용 데이터로만 남기고 게임 중에는 `PlayAnimation`을 쓰지 않는다.
- **클립 Event:** 판정 Event는 `Assets/Art/Character/Animations/`의 역할 폴더로 복사한 클립에 붙이고, `AgentAnimationEventProxy`는 `UnitRoot`에 둔다.
- **캐릭터 종류:** SPUM을 쓰는 대상은 일반 캐릭터(`Unit`)로 만든다. 말탄 캐릭터는 클립과 Controller를 따로 만들어야 하므로, 쓰게 되면 그 대상의 단계에서 별도 Controller를 추가한다.
- **공용 Controller:** 사람형 지상 몬스터는 Controller 하나를 함께 쓰고, 종류마다 다른 클립(공격 등)은 `AnimatorOverrideController`로 바꾼다.
- **Prefab 구성:** Agent Prefab의 표시 자식(Player는 `Hero`)을 SPUM 캐릭터 Prefab으로 바꾼다. 기본 왼쪽 방향은 표시 자식의 scale x를 뒤집어 오른쪽 기준으로 맞추고, 방향 전환은 기존 루트 scale을 그대로 쓴다. 정렬은 표시 자식의 Sorting Group(기존 정렬 레이어, Player는 `Player`·0)으로 하고, 크기는 표시 자식 배율 1.6(Player는 scale (-1.6, 1.6))으로 맞춘다. 발은 Collider 바닥, 몸 가운데는 Collider 가운데에 맞춘다. Collider·이동·공격 수치는 바꾸지 않는다.
- **폴더:** 커스텀 애니메이션은 SPUM `Resources/CustomAnimation/`에서 만들고 고친다(작업 원본). 게임에 쓸 때는 `Assets/Art/Character/Animations/`의 역할 폴더(`Player/`·`Monster/`·`Boss/`·`NPC/`·`Title/`)로 복사하고, Loop Time·판정 Event 같은 게임용 설정은 복사본에만 한다. 캐릭터 Prefab은 `Assets/Art/Character/Units/`, Controller는 `Assets/Art/Character/Controllers/`(역할 폴더 동일)에 둔다. SPUM Scene `SPUM_Manager`의 `unitPath`를 `Assets/Art/Character/Units/`로 바꾼다. Addons 캐릭터는 이 폴더로 복사해 쓰고, Sprite는 SPUM 원본을 참조한다.
- **점프·낙하 애니메이션:** SPUM Player는 공중 동작을 반복 없는 JUMP 클립 하나로 표현한다. FSM의 `JumpState`·`FallState`와 `IsJump`·`IsFall`은 그대로 둔다.
  - Animator에서 점프 → 낙하 전이를 두지 않는다. 정점에서 FSM이 `FallState`로 바뀌어도 JUMP를 이어서 재생하고, 착지(`IsGrounded`)·공격·Dash·피격으로만 빠져나간다.
  - JUMP는 Loop Time을 끄고 마지막 프레임을 상승·낙하 모두에 어울리는 공중 자세로 만든다. 긴 낙하는 마지막 프레임으로 멈춘 채 떨어진다(정점까지 약 0.82초, 평지 체공 약 1.6초).
  - 점프 없이 떨어지는 경우(발판에서 걸어 나감, 공중 공격·Dash 종료)는 낙하 상태가 같은 JUMP 클립을 뒷부분부터(전이 오프셋) 재생한다.
  - JUMP에는 종료 Event를 붙이지 않는다.
- **커스텀 애니메이션:** SPUM idle 클립을 복사해 부위 Transform 키를 동작에 맞게 조정한다. 공격 클립은 판정 프레임에 Event를 붙인다.
- **장비 외형(보류):** Player가 SPUM일 때만 쓸 수 있는 방식이다. `EquipmentDefinition`에 SPUM 부위 Sprite를 추가하고, Player 표시 쪽 컴포넌트가 장착 변경 때 SPUM 부위 Renderer의 Sprite를 바꾼다. 수치 반영(`PlayerEquipmentApplier`)과 외형 반영은 클래스를 나눈다.
- **장비 범위:** 장비는 외형 반영과 무기 종류별 공격까지 한다. 월드 상태의 저장 구조(장착 장비 Id)는 바꾸지 않는다.
- **보스:** 이 계획에서 다루지 않는다. 숲 보스는 SPUM 대신 Pixelcore로 만든 [잿불 악마](Result/Cinder_Unity_Connection_Result.md)로 교체했다.
- **일정:** 4주 차 5단계에서 1·2단계(연결 방식 시험, Player 교체)를 마쳤다. 3단계부터는 보류한다.
- **발걸음:** 4주 차 6단계의 발걸음 Event는 2단계를 마친 뒤 SPUM 달리기 클립에 단다.

## 변경 범위

| 대상 | 종류 | 내용 |
| --- | --- | --- |
| `AgentDamageFlash` | 수정 | Inspector의 SpriteRenderer 배열(붙일 때 `Reset`에서 자식으로 채움)의 각 원래 색을 기억해 함께 깜빡인다. 기존 Prefab 5개(Player·Goblin·Skeleton·FlyingEye·보스)의 배열을 연결한다 |
| `EquipmentDefinition` | 수정 | SPUM 부위 Sprite 목록 추가 |
| 장비 외형 컴포넌트 | 신규 | 장착 장비의 부위 Sprite를 SPUM 부위 Renderer에 적용 |
| `Assets/Art/Character/` | 신규 | 캐릭터 Prefab, 복사·커스텀 클립, 역할별 Controller와 Override |
| Agent Prefab | 수정 | Player와 SPUM을 쓰기로 정한 대상의 표시 자식 교체 |
| 보스 | 제외 | 잿불 악마로 교체했다 |
| `Title.unity` | 수정 | Title 기사를 `Art/Character/Units/`의 캐릭터로 교체, 자세 결정 반영 |
| SPUM Scene | 수정 | `SPUM_Manager.unitPath` |
| 시험 Scene | 신규 | `Assets/Scenes/Tests/SPUM_Player_Test.unity`(Build Settings에 넣지 않음) |

## 핵심 단계

각 단계는 시작 전에 만들거나 고칠 클래스·에셋·테스트 방법을 설명하고 승인받는다.

- [x] 1. 연결 방식 시험(4주 차 5단계): SPUM 캐릭터 Player 하나를 시험 Scene에서 기존 FSM으로 움직인다. 결과: 이동·점프·낙하·Dash·3단 콤보·피격·사망과 좌우 반전, 공격 판정 Event, 피격 깜빡임, 무기 부위 교체가 동작하고, 사용자가 채택과 기준값(배율·정렬·폴더)을 확정한다.
  - `unitPath`를 바꾸고, Title 기사 Prefab을 복사해 시험 캐릭터 `Art/Character/Units/Knight.prefab`을 만든다(Title은 2단계까지 원본을 쓴다).
  - 시험용 Controller는 `Hero_Anim`의 파라미터와 지상·공격·Dash·피격·사망 전이를 그대로 두고, 공중 동작만 점프·낙하 애니메이션 결정대로 바꾼다. 클립은 SPUM `CustomAnimation/`의 `JUMP`·`DASH`·`ATTACK1`·`ATTACK2`·`ATTACK3`(콤보 1~3타)을 `Animations/Player/`로 복사해 쓰고, 복사한 `JUMP`의 Loop Time은 끈다.
  - 콤보 2·3타(`ATTACK2`·`ATTACK3`)는 AI가 idle 복사 방식으로 부위 Transform 키를 넣고 프레임 캡처로 확인하며 만들었다. 2026-12-12 사용자가 동작을 임시 확정했고, Player에 적용한 뒤 실제 속도로 보고 다듬는다. 2단계 커스텀 애니메이션에도 같은 방식을 쓸 수 있다.
  - 판정 Event는 `Animations/Player/`의 복사본에 붙인다. `ATTACK1`~`3`에 `OnAnimationOnFrame(1~3)`을 한 번씩 둔다. 기존 3타는 판정 4회(합계 피해 4)지만 시험은 1회(피해 1)로 하고, 3타 피해는 2단계에서 정한다.
  - 콤보 끝 동작은 idle 자세 클립(`ATTACK1_End`~`3_End`)을 기존 끝 동작과 같은 길이(0.33·0.33·0.5초)로 만들고 끝에 `OnAnimationEnd`를 둬 콤보 입력 시간을 유지한다.
  - 대기·이동은 Legacy `0_idle`·`0_move`, 피격·사망은 Legacy `0_Damaged`·`0_Die`를 쓴다. 피격·사망은 마지막 프레임을 유지해 기존과 같은 0.5초·1.92초에 `OnAnimationEnd`를 둔다.
  - 시험 Player는 기존 Player Prefab의 Variant(`Assets/Scenes/Tests/SPUM/`)로 만들고, `Hero`를 끄고 `Knight`를 넣어 루트 컴포넌트의 Animator·Event 참조를 `UnitRoot`로 바꾼다. 기존 Player Prefab과 게임 Scene은 바꾸지 않는다(`AgentDamageFlash` 배열 연결 제외).
  - 시험 Scene은 Managers가 없어 사망 종료 뒤 `PlayerController.OnDeathFinished`의 Managers 참조 오류가 난다(기존 `InGame` 직접 실행과 같은 원인). 사망은 종료 Event 발생까지 확인한다.
  - 2026-12-12 시험: 이동·점프·발판 낙하·Dash·콤보 1→3타·공중 공격·피격·사망과 좌우 반전이 동작했고, 판정 Event는 타격마다 1회, 피격 시 부위 전체가 0.12초 깜빡였다. 무기 Sprite 교체는 `R_Weapon` 교체로 보였다. 배율 1.6은 기존 Hero(약 1.8 높이)보다 작은 약 1.2 높이이고, 사망 자세는 몸이 바닥선에 조금 걸친다. 같은 날 사용자가 방식 채택과 배율 1.6·정렬·폴더 기준을 확정했다.
- [x] 2. Player 교체(4주 차 5단계): 클립을 다듬고 공중 공격 모션을 만들고 Player Prefab의 `Hero`를 SPUM 캐릭터로 바꾼다. Title 기사도 같은 캐릭터로 바꾸고 자세를 정한다. 결과: 게임 Player가 SPUM 캐릭터이고 이동·점프·Dash·피격·사망과 충돌이 교체 전과 같으며, 공격은 아래 결정대로 동작한다.
  - 공격은 끝 동작 없이 `ATTACK` 클립만 쓴다. 콤보는 클립 90% 시점에 다음 타로 넘어가고, 클립 끝의 `OnAnimationEnd`로 공격 상태를 끝낸다. 콤보 입력은 공격 동작 중에만 받고, 1→3타 전체는 약 0.9초다(기존 약 2.17초). `ATTACKn_End` 클립과 끝 상태는 지운다.
  - 콤보 3타는 `ATTACK3`(내려찍기) 1회 판정으로 하고 피해를 2로 올린다(콤보 합계 5).
  - 공중 공격은 새 `ATTACK_AIR` 클립(오른팔 `P_RArm`을 3바퀴 돌려 칼이 도는 모션)으로 바꾸고, 회전마다 판정 Event를 둔다(3회, 각 피해 1). 원본은 SPUM `CustomAnimation/`에 만든다.
  - 사망은 `0_Die`를 복사한 `CustomAnimation/DEATH`에서 몸 높이를 올려 쓰러진 자세가 바닥에 맞게 한다.
  - Player Prefab은 `Hero`와 그 컴포넌트를 지우고 1단계 시험 Player와 같은 구성(`Knight`, 확정 배율·정렬, `UnitRoot`의 Animator·Event Proxy·깜빡임)으로 바꾼다. Collider와 수치는 바꾸지 않는다.
  - Title 기사는 원본을 `Art/Character/Units/Knight.prefab`으로 바꾸고 `ModernPackVer1` `sit_idle`로 모닥불 옆에 앉아 쉬게 한다.
  - 교체 확인 뒤 참조가 없는 기존 Hero 에셋(`Hero_Anim`·클립·Sprite)과 시험 Variant를 지운다. 시험 Scene은 Player Prefab으로 바꿔 애니메이션 다듬기용으로 둔다.
  - 2026-12-12 결과: Player Prefab을 바꾸고 Title·InGame을 Play했다. Title 기사가 앉아 쉬고, InGame에서 콤보 1→3타 판정이 타격마다 1회(장비 보너스 1 포함 피해 2·3·3), 공중 공격 판정이 회전마다 1회(3회), Goblin 공격에 피격 깜빡임·경직, 사망 뒤 체크포인트 부활이 동작했다. `Prefabs/Agent/Player/Animations/`(Hero 클립·Controller·백업 Controller)와 시험 Variant를 지웠다. Hero Sprite 원본 팩 `@tempAssets/2_Player/male_hero_free`는 git이 무시하는 폴더라 지우지 않았다.
  - 2026-12-12 사용자 확인 뒤 수정: 점프 없이 떨어질 때 JUMP가 처음(대기와 같은 자세)부터 재생돼 반복이 꺼진 클립에 시작 위치 설정이 적용되지 않음을 확인하고, JUMP 마지막 자세 한 장인 `FALL` 클립을 `Fall` 상태에 넣었다. 공중 공격은 공중에서 한 번만 쓰고 착지하면 다시 쓴다(`PlayerAttackSO.CanStart`). `DASH` 원본을 Dash 시간(거리 5 ÷ 속도 12 = 0.417초)으로 늘리고 복사본 반복을 껐다. 이동 중 얼굴 떨림은 보간 없는 Rigidbody(0.02초 단위 이동)와 매 프레임 따라가는 카메라의 차이로 캐릭터가 화면에서 앞뒤로 밀리는 현상이라(이동 1초 중 188/239프레임, 평균 3.5픽셀), Player Rigidbody2D 보간을 켜 0/511프레임으로 없앴다. 몬스터 Rigidbody 보간은 3단계에서 함께 본다.
- [ ] 3. 지상 몬스터 교체(보류. SPUM을 쓸 때만): 사람형 공용 Controller와 종류별 Override로 Goblin을 `MS_Orc`, Skeleton을 `Undead` 캐릭터로 바꾼다. 결과: 두 몬스터의 순찰·추적·공격·피격·사망이 교체 전과 같은 판정으로 동작한다.
- 4단계. 사람형 보스 교체: **하지 않는다.** 숲 보스를 잿불 악마로 교체해 제외했다([연결 결과](Result/Cinder_Unity_Connection_Result.md)).
- [ ] 5. 장비 외형 반영(보류. Player 새 외형을 연결한 뒤 방식을 다시 정한다): 무기·방어구 정의에 부위 Sprite를 넣고 장비 외형 컴포넌트를 Player에 붙인다. 결과: 장착하면 외형이 바뀌고 리스폰·이어하기 뒤에도 유지된다.
- [ ] 6. 무기 종류별 공격(보류. SPUM과 관계없이 필요한 기능이다): 검·창·도끼마다 Player 공격 SO와 클립을 둔다([Player 공격 확장 Guide](../../FSM/ProjectSkill/Player_Attack_Extension_Guide.md)). 결과: 장착 무기에 따라 공격 동작·범위가 바뀐다.
- [ ] 7. 몬스터 변종(보류. SPUM을 쓸 때만): 공용 Controller에 부위·색·수치만 다른 정예 몬스터를 만든다. 결과: 새 코드 없이 Prefab Variant와 데이터만으로 변종이 추가된다. 배치는 분량 대응과 함께 정한다.
- [ ] 8. NPC 교체(보류. SPUM을 쓸 때만): 안내 NPC를 SPUM 캐릭터로 바꾼다. 결과: NPC 대화·상호작용 범위가 교체 전과 같다.

## 검증 기준

- 단계마다 컴파일 오류·Console 오류가 없고 Missing Sprite·Missing Script가 없다. SPUM 폴더의 코드 변경이 없다(`git status`).
- 교체한 Agent의 Collider 크기·위치와 이동·공격 수치가 교체 전과 같고, 공격 판정 Event가 공격 동작의 맞는 프레임에서 한 번씩 발생한다.
- 좌우 이동에 맞춰 캐릭터가 바라보는 방향이 바뀌고, 피격 때 모든 부위가 깜빡인다.
- 점프 정점에서 JUMP가 처음부터 다시 재생되지 않는다. 발판에서 걸어 나가거나 공중 공격·Dash가 끝나면 낙하 자세로 보이고, 착지하면 지상 동작으로 돌아간다.
- 게임에 쓰는 캐릭터 Prefab·클립·Controller가 모두 `Assets/Art/Character/` 아래에 있고 git에 추적된다.
- 장비 외형: 장착·리스폰·이어하기 뒤 부위 Sprite가 장착 장비와 맞다.
- Play 테스트 전 `save.json`을 백업하고 끝난 뒤 원본과 같은지 확인한다. 생김새와 움직임은 사용자가 스크린샷으로 확인한다.

## 확인 사항

- **FlyingEye:** SPUM에 대신할 캐릭터가 없어 이 계획에서 다루지 않는다. 역할 교체·삭제는 [캐릭터 진행 현황](../Character_Progress.md)에서 정한다.
- **빌드 용량:** SPUM 전체가 `Resources/` 안이라 쓰지 않는 Addons까지 빌드에 들어간다. 4주 차 8단계 전에 정하는 `Resources` 팩 제외 방법에 SPUM을 포함한다.
