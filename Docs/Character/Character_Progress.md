# 캐릭터 외형 진행 현황

Player·몬스터·보스·NPC의 외형과 애니메이션의 개발·검증 상태를 정리한다. 외형은 직접 제작한 그림이나 픽셀 에셋을 기본으로 하고, SPUM은 [캐릭터 에셋 기준](../GameDesign/World_Design.md#캐릭터-에셋-기준)에 맞을 때만 쓴다. 동작(FSM)은 [FSM 진행 현황](../FSM/FSM_Progress.md), 장비 데이터·저장은 [진행 시스템 진행 현황](../Progression/Progression_Progress.md)을 따른다.

## 현재 상태

> 2026-12-23 SPUM 기사와 기존 보스를 Pixelcore로 직접 만든 캐릭터로 모두 바꿨다. SPUM 교체 계획은 취소했다. [교체 과정](../GameDesign/Second_Build_Milestones.md#캐릭터-외형-교체-12-22--12-23)
>
> 2026-12-13 SPUM 제작·클립 재사용·모션 편집 범위를 조사했다. 다른 체크아웃의 Knight 표시에는 SPUM 원본과 동일한 `.meta`가 필요하다. [SPUM 제작 범위 조사](Work/Result/SPUM_Capability_Review.md)

| 대상 | 상태 | 현재 구성·다음 작업 |
| --- | --- | --- |
| Player | 완료 | Pixelcore로 직접 만든 기사다. `Player.prefab`의 `Visual` 자식이 `Knight_Anim` Controller로 표시한다. 공격별 판정과 가져오기 기준은 [교체 결과](Work/Result/Knight_Player_Replacement_Result.md)에 있다. |
| Title 기사 | 완료 | Player와 같은 Pixelcore 기사가 모닥불 옆에 앉아 쉰다. `Title.unity`의 `Knight` 오브젝트가 `Knight_Title` Controller로 `Knight_Sit` 클립(8장, 2.4초)을 반복한다. 자세와 규격은 `PixelcoreWork`의 `Knight/DECISIONS.md`에 있다. |
| Goblin·Skeleton | 보류 | 기존 Sprite 애니메이션을 그대로 쓴다. |
| FlyingEye | 보류 | 기존 Sprite로 둔다. 다른 교체를 마친 뒤 역할 교체·삭제 여부를 정한다. |
| 보스 | 완료 | 보스방의 보스가 잿불 악마(`Boss/Cinder/Cinder.prefab`)다. 근거리 3콤보, 갈라지는 불덩이, 도약, 포효, 그로기, 일어남, 사망을 새 그림과 판정으로 연결했다([연결 결과](Work/Result/Cinder_Unity_Connection_Result.md), [동작 제작 결과](Work/Result/Cinder_Animation_Result.md)). 전투 연출은 [보스 전투 연출 계획](../FSM/Work/Boss_Battle_Presentation_Plan.md)에서 다룬다. |
| 신규 보스 | 진행 중 | 타락한 대사제, 타락한 왕, 거인의 외형, 동작, 이펙트를 Pixelcore로 확정했다. 원본은 `PixelcoreWork`의 `HighPriest`, `FallenKing_Image`, `FallenGiant`에 있다. Unity 연결과 Prefab 제작이 남았고 대사제부터 한다. 실제 Play에서 피할 틈을 확인해야 한다. [디자인 결과](Work/Result/New_Boss_Design_Result.md) · [대사제 연결 계획](../FSM/Work/High_Priest_Connection_Plan.md) |
| 안내 NPC | 완료 | Pixelcore로 직접 만든 사제다. 몸은 Player처럼 비스듬한 정면이다. `GuideNPC.prefab`의 `Visual`이 `Priest_Anim` Controller로 `Priest_Idle` 클립(8장, 2.4초)을 반복한다. 원본은 오른쪽을 보고 Prefab에서 좌우를 뒤집어 왼쪽을 본다. 에셋은 `NPC/Priest/`에 있고, 규격은 `PixelcoreWork`의 `Priest/DECISIONS.md`에 있다. V1·V2 배치는 마일스톤 5단계에서 한다. |
| 신규 일반 적 | 진행 중 | 유령, 파란 마법사, 흑기사는 Pixelcore로 외형과 모든 동작, 투사체 그림을 확정했다. 원본은 `PixelcoreWork`의 `Ghost`, `BlueWizard`, `BlackKnight`에 있다. 유령과 파란 마법사는 Unity에 적용했다. 흑기사는 Unity 연결과 Prefab 제작이 남았다. Mushroom은 가진 픽셀 에셋을 쓰며 아직 가져오지 않았다. [제작 계획](Work/Enemy_And_NPC_Asset_Plan.md) |
| 장비 외형 | 제외 | 직접 만든 캐릭터는 몸 전체를 한 장으로 그린 시트라 투구나 무기만 바꿔 끼울 수 없다. 무기 조각은 공격력만 올린다. |
| 무기 종류별 공격 | 제외 | 장비 외형과 같은 이유로 무기마다 공격 동작을 바꾸지 않는다. Player는 기사의 검 공격만 쓴다. |
| 몬스터 변종 | 보류 | 색·수치 등이 다른 정예 몬스터다. 기존 몬스터의 외형을 정한 뒤 다시 검토한다. |

상태는 **미시작·진행 중·구현 완료/검증 필요·완료·보류·제외**를 사용한다. 구현·연결 확인과 실제 Play 검증은 구분한다.

## 제작 규칙

- SPUM(`@tempAssets/6_Tools/SPUM`) 코드는 수정하지 않는다. 예외로 빌드 오류 때문에 스프라이트 편집기(Beta)의 `SPUM_SpriteEditManager.cs` 한 줄을 고쳤다([4주 차 결과](../GameDesign/Work/Result/Replacement_Polish_Week4_Result.md#검증-결과)).
- SPUM 캐릭터의 새 동작은 SPUM의 idle 클립을 복사해 부위 Transform 키를 조정해 만들고, SPUM `Resources/CustomAnimation/`에 둔다(작업 원본).
- 캐릭터 파일은 쓰는 대상을 기준으로 나눈다.
  - 한 캐릭터만 쓰는 그림·클립·Controller·투사체·데이터는 `Assets/Prefabs/Agent/` 아래 그 캐릭터 폴더의 `Sprites/`·`Animations/`·`Projectile/`·`ScriptableObjects/`에 둔다. 새 NPC는 `NPC/이름/`에 둔다.
  - 같은 종류가 함께 쓰는 파일은 상위 폴더에 둔다(예: `Monster/Grounded/Animations/`).
  - 맵과 UI처럼 여러 곳에서 쓰는 그림은 `Assets/Art/`에 둔다.
- SPUM 클립의 게임용 설정(Loop Time·판정 Event)은 복사본에만 한다. SPUM 원본 Sprite는 복사하지 않고 참조한다.

## 문서 운영

- 작업 계획은 `Work/`에 두고 진행에 맞춰 단계를 체크한다.
- 계획을 마치면 `Work/Result/`에 결과(목적, 변경 전후 구조, 효과, 검증)를 정리하고 계획 문서는 삭제한다.
- 구현으로 생긴 구조는 `Architecture/`에 구조 문서로 추가하고, 이 문서의 현재 상태 표에서 연결한다.
