# 캐릭터 외형 진행 현황

Player·몬스터·보스·NPC의 외형과 애니메이션, 장비 외형 반영의 개발·검증 상태를 정리한다. 외형은 직접 제작한 그림이나 픽셀 에셋을 기본으로 하고, SPUM은 [캐릭터 에셋 기준](../GameDesign/World_Design.md#캐릭터-에셋-기준)에 맞을 때만 쓴다. 동작(FSM)은 [FSM 진행 현황](../FSM/FSM_Progress.md), 장비 데이터·저장은 [진행 시스템 진행 현황](../Progression/Progression_Progress.md)을 따른다.

## 현재 상태

> 2026-12-12 SPUM으로 캐릭터를 바꾸는 계획을 세웠다. 2026-12-23 SPUM을 예외로만 쓰기로 해 남은 단계를 보류했다. [SPUM 캐릭터 교체 계획](Work/SPUM_Character_Replacement_Plan.md)
>
> 2026-12-13 SPUM 제작·클립 재사용·모션 편집 범위를 조사했다. 다른 체크아웃의 Knight 표시에는 SPUM 원본과 동일한 `.meta`가 필요하다. [SPUM 제작 범위 조사](Work/Result/SPUM_Capability_Review.md)

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| 연결 방식 | 완료 | 시험 Scene(`Assets/Scenes/Tests/SPUM_Player_Test.unity`)에서 SPUM 클립을 우리 Animator Controller에서 재생해 FSM 동작을 확인했다. 배율 1.6, 정렬은 기존 정렬 레이어의 Sorting Group으로 확정했다. |
| Player | 완료 | Player Prefab의 표시 자식이 SPUM 기사(`Knight`, Controller `Player_SPUM`)다. 콤보는 끝 동작 없이 약 0.9초, 공중 공격은 칼 3회전(`ATTACK_AIR`, 공중에서 1회)이고 Rigidbody2D 보간을 켰다. 기존 Hero 클립·Controller는 지웠다. |
| Player 새 외형 | 진행 중 | SPUM 기사를 대신할 Pixelcore 기사의 시트를 모두 만들었다. 대기·이동·점프·낙하·대시·지상 3타·공중 공격·피격·사망이 있다. Unity에는 시트·클립·Controller를 넣고 `Player.prefab`의 표시를 교체했으며, 이동 동작과 지상 3타까지 Play로 확인했다. 남은 단계는 [Player 교체 계획](Work/Pixelcore_Character_Replacement_Plan.md)에 있다. 원본과 규격은 `E:\Unity\Project\PixelcoreWork\ProjectBase\Character\Knight\`의 `DECISIONS.md`에 있다. |
| Title 기사 | 완료 | Player와 같은 `Knight` Prefab이 모닥불 옆에 앉아 쉰다(`Title_Knight` Controller, `sit_idle`). |
| Goblin·Skeleton | 미시작 | 단일 Sprite 애니메이션이다. 새 외형은 직접 제작과 픽셀 에셋을 먼저 검토한다. |
| FlyingEye | 보류 | 기존 Sprite로 둔다. 다른 교체를 마친 뒤 역할 교체·삭제 여부를 정한다. |
| 보스 | 완료 | 보스방의 보스가 잿불 악마(`Boss/Cinder/Cinder.prefab`)다. 근거리 3콤보, 갈라지는 불덩이, 도약, 포효, 그로기, 일어남, 사망을 새 그림과 판정으로 연결했다([연결 결과](Work/Result/Cinder_Unity_Connection_Result.md), [동작 제작 결과](Work/Result/Cinder_Animation_Result.md)). 전투 연출은 [보스 전투 연출 계획](../FSM/Work/Boss_Battle_Presentation_Plan.md)에서 다룬다. |
| 안내 NPC | 미시작 | Cave `ArmoredWarrior` Sprite 애니메이션이다. 새 외형은 직접 제작과 픽셀 에셋을 먼저 검토한다. |
| 장비 외형 | 미시작 | 장비는 수치와 아이콘만 있고 외형에는 반영되지 않는다. 표시 방식은 Player 새 외형을 연결한 뒤 정한다. |
| 무기 종류 | 미시작 | 검·창·도끼마다 공격 동작·범위를 다르게 한다. 장비 범위는 외형 반영과 무기 종류까지다. |
| 몬스터 변종 | 미시작 | 외형 일부·색·수치만 다른 정예 몬스터를 추가한다. |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분한다.

## 제작 규칙

- SPUM(`@tempAssets/6_Tools/SPUM`) 코드는 수정하지 않는다. 예외로 빌드 오류 때문에 스프라이트 편집기(Beta)의 `SPUM_SpriteEditManager.cs` 한 줄을 고쳤다([4주 차 결과](../GameDesign/Work/Result/Replacement_Polish_Week4_Result.md#검증-결과)).
- SPUM 캐릭터의 새 동작은 SPUM의 idle 클립을 복사해 부위 Transform 키를 조정해 만들고, SPUM `Resources/CustomAnimation/`에 둔다(작업 원본).
- 캐릭터 파일은 쓰는 대상을 기준으로 나눈다.
  - 한 캐릭터만 쓰는 그림·클립·Controller·투사체·데이터는 `Assets/Prefabs/Agent/` 아래 그 캐릭터 폴더의 `Sprites/`·`Animations/`·`Projectile/`·`ScriptableObjects/`에 둔다. 새 NPC는 `NPC/이름/`에 둔다.
  - 같은 종류가 함께 쓰는 파일은 상위 폴더에 둔다(예: `Monster/Grounded/Animations/`).
  - 맵과 UI처럼 여러 곳에서 쓰는 그림은 `Assets/Art/`에 둔다.
  - `Assets/Art/Character/`의 Player·Title용 SPUM 클립·Controller·`Knight` Prefab은 새 그림으로 교체할 때까지 그대로 둔다.
- SPUM 클립의 게임용 설정(Loop Time·판정 Event)은 복사본에만 한다. SPUM 원본 Sprite는 복사하지 않고 참조한다.

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 `Architecture/`에 구조 문서로 추가하고, 이 문서의 현재 상태 표에서 연결한다.
