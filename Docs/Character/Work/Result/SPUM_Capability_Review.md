# SPUM 캐릭터 제작·모션 편집 조사

2026-12-13 · 패키지 소스, Prefab·Controller·AnimationClip의 직렬화 데이터, Git 추적 상태를 대조했다.

## 제작 가능 범위

| 작업 | 확인한 가능 범위 | 제한과 적용 기준 |
| --- | --- | --- |
| 캐릭터 생성·저장 | `SPUM_Scene`에서 일반 `Unit`과 `Horse`를 고르고 부위·색·마스크를 조합한다. `IPrefabFileHandler`가 선택한 계층과 SPUM 기본 Animator를 담은 `.prefab`을 저장한다. 현재 Scene의 `unitPath`는 `Assets/Art/Character/Units/`다. | 저장 직후 SPUM 목록에는 추가되지만, 다시 불러오는 경로는 `Resources.LoadAll<SPUM_Prefabs>`다. `Resources` 밖의 `Units/`는 다음 세션의 목록에 자동 등록되지 않는다. 게임용 Prefab의 후속 부위 편집은 Project에서 Prefab을 직접 연다. |
| Addon 활용 | `Resources/Addons/*/Index.json`을 읽어 부위와 클립을 등록한다. `MS_Orc` 36개, `Undead` 32개를 포함해 `PaladinSet`, `Elf`, `RetroHeroes`, `ChosunSet`, `ModernPackVer1`, `Legacy` 등에 캐릭터 Prefab이 있다. `Ver121`은 부위, `Ver300`은 부위와 클립을 제공한다. | 기존 Addon Prefab을 복제하거나 등록된 부위를 조합할 수 있다. 새 Addon을 등록하려면 인덱스와 Sprite 부위 매칭이 필요하다. `REGENERATE DATA & LOAD PACKAGES`는 `Assets/SPUM/Resources/Addons`를 고정 경로로 사용해 현재 설치 위치에서 그대로 실행할 수 없다. |
| 부위 교체 | `SPUM_MatchingList`가 부위, 세부 유형, 방향, 구조를 Renderer와 매칭한다. Prefab에서는 `R_Weapon` 같은 슬롯의 Sprite와 색을 교체할 수 있다. | 여러 Renderer를 쓰는 방어구·장식은 앞뒤 레이어, 피벗, 정렬, 마스크를 함께 확인한다. 장착 이벤트에 따른 외형 변경은 별도의 게임 연결 작업이다. |
| 내보내기 | 편집 가능한 결과는 `.prefab`이다. `SPUM/Export Assets with Dependencies`는 선택 에셋과 의존성을 `.unitypackage`로 내보내며, Beta Sheet Exporter는 재생 프레임을 PNG 시트나 GIF로 출력하는 경로가 있다. | 시트·GIF는 래스터 결과라 부위 Transform 키와 게임용 Event를 보관하지 않는다. Beta Sprite Editor는 Sprite 피벗 편집용이다. |
| 기존 클립 재사용 | Legacy는 일반 14개·말탄 12개다. Modern은 이동·달리기·점프·인사·앉기·잠자기, Ver300은 창·도끼·짧은 검, Chosun은 총 모션을 제공한다. Knight 및 `MS_Orc`·`Undead` 표본 각각 1개에서 일반 `idle`·`move`·근접 공격·피격·사망·`sit_idle` 총 6종의 키 경로가 모두 존재한다. | Animator 기준 경로가 일반 `Root/BodySet/...`와 말탄 `Pivot_Main/Pivot_Root/Pivot_Body/Acc/Root/BodySet/...`로 다르다. Horse에는 전용 클립을 쓴다. 경로가 맞아도 새 무기의 길이·피벗·타격 자세와 키가 제어하는 부위 표시를 확인한다. |
| 커스텀 모션 | SPUM 재생 도구는 클립 선택·슬롯 매핑·미리보기를 맡는다. 새 동작은 기존 `idle`이나 유사 클립을 `Resources/CustomAnimation/`에 복사하고 Unity Animation 창 또는 Editor API에서 부위의 위치·회전·스케일 키를 편집한다. | 게임에는 `Animations/<역할>/`의 복사본을 연결하고 Loop Time과 Animation Event를 복사본에 설정한다. 이미 다듬은 게임용 클립은 원본과 곡선을 비교한 뒤 편집 기준을 정한다. Player의 몸통 이동과 발 디딤은 `UnitRoot` 아래 시각 부위에서 만든다. |

## 교체 계획과 현재 에셋 대조

| 대상 | 확인 결과 |
| --- | --- |
| Player | 현재 `Player.prefab`은 `Knight`를 표시 자식으로 쓰고, `UnitRoot` Animator에 `Player_SPUM`을 지정한다. 표시 배율은 X `-1.6`, Y `1.6`이고 Sorting Group을 사용한다. 계획의 초기 `Hero` 구조는 교체 전 기록이다. `SPUM_Player_Test.unity`의 인스턴스는 현재 `Player.prefab`을 참조한다. |
| Player 재생·이벤트 | `Player_SPUM`은 `IsGrounded`, `IsJump`, `IsFall`, `IsAttack`, `AttackType`, `ComboTrigger`, `IsHit`, `IsDeath`, `MoveSpeed`, `IsDash`를 사용한다. `Jump`는 `JUMP`, `Fall`은 별도 `FALL`을 재생한다. Animator와 같은 `UnitRoot`의 `AgentAnimationEventProxy`가 Event를 `AgentController`로 전달한다. `AgentDamageFlash`는 같은 오브젝트에 있고 부위 Renderer 배열이 연결돼 있다. |
| Title | `Title.unity`는 같은 `Knight`를 참조하고 `UnitRoot`에 `Title_Knight`를 지정한다. Controller는 `Animations/Title/SIT_IDLE.anim`을 반복 재생한다. Knight 원본 Prefab에 남은 기본 Controller는 SPUM의 `SPUMController`다. |
| Monster | `Goblin`과 `Skeleton`은 `BasicMonster` Variant다. 현재 `Visual`은 단일 SpriteRenderer 계열이고, 두 종의 Override Controller는 같은 `BasicMonster_Anim`을 기반으로 한다. SPUM 지상 몬스터는 기존 상태·파라미터 계약과 Override 구조를 재사용할 수 있다. Goblin은 모션값 1, Skeleton은 1·2를 사용한다. FlyingEye는 기존 비행 에셋을 사용한다. |
| Boss·NPC | DemonSlime `Visual`에는 `DemonSlime_Anim`과 전용 전투 클립이 연결돼 있다. `GuideNPC/Visual`은 `GuideNpc_Idle`과 ArmoredWarrior Sprite를 쓴다. NPC는 대기 클립 교체부터 가능하며, 사람형 보스의 전투 클립은 패턴 명세가 있어야 정할 수 있다. |

### Knight 콤보 기준

`074839e6e`는 `Animations/Player/ATTACK1.anim`과 `ATTACK2.anim`의 몸통 이동과 발 디딤, 연결 자세를 다듬은 사례다. 두 게임용 클립의 곡선은 현재 `CustomAnimation` 동명 원본과 다르다. 후속 편집에서는 게임용 곡선을 작업 원본에 먼저 반영하고 게임용 Event는 복사본에서 유지한다.

| 클립 | 현재 타격 Event | 종료 Event | 연결 포즈 비교 |
| --- | --- | --- | --- |
| `ATTACK1` | 0.125초, 인자 `1` | 0.25초 | 약 0.225초의 포즈 → `ATTACK2` 첫 포즈 |
| `ATTACK2` | 0.100초, 인자 `2` | 0.25초 | 약 0.225초의 포즈 → `ATTACK3` 첫 포즈 |
| `ATTACK3` | 0.233초, 인자 `3` | 0.40초 | 마지막 타의 종료·복귀 자세 |
| `ATTACK_AIR` | 0.09·0.24·0.39초, 모두 인자 `1` | 0.60초 | 회전마다 타격 포즈와 Event 비교 |

0.225초는 클립 길이 0.25초와 Controller의 Exit Time `0.9`로 계산한 비교 시작점이다. 두 콤보 전이의 Duration과 Offset은 `0`이다. 편집 후에는 실제 Animator에서 전이 직전·직후의 정규화 시간과 몸통·팔·지지발 포즈를 확인하고, 연계와 단타 각각에서 종료 Event가 어떻게 처리되는지 확인한다.

## 다른 체크아웃에서의 참조

Player·Title의 게임용 Controller가 사용하는 `.anim`과 `.meta`는 Git에 추적되며, 그 클립에는 Sprite 참조를 바꾸는 오브젝트 키가 없다. 별도로 `Knight.prefab`이 참조하는 SPUM 에셋 GUID 32개는 현재 작업 폴더의 파일에 대응한다. Sprite, Material, SPUM 스크립트, 기본 Controller, 프리뷰 클립이 포함된다. Git에는 SPUM 폴더의 `.meta`만 추적되며 이 에셋들의 본체는 모두 추적 범위 밖이다. 따라서 Git만 받은 체크아웃에서는 게임용 클립을 받아도 Knight의 SPUM 참조를 해석할 수 없다. 로컬 `SPUM_Scene`의 `unitPath` 설정과 `CustomAnimation` 작업 원본도 Git만으로 복원할 수 없다.

## 제작·연결 계획 제안

| 순서 | 목표와 변경 범위 | 검증 기준 |
| --- | --- | --- |
| 1. SPUM 의존성 복원 | 팀이 사용하는 SPUM 배포 원본과 Addon 버전을 확정한다. 기존 Sprite 직접 참조 규칙에 맞춰 동일 `.meta`를 가진 원본을 다른 체크아웃에 복원하는 방법을 우선 검토한다. | 별도 체크아웃에서 Knight와 새 캐릭터의 에셋 GUID·Sprite 서브에셋·클립을 Unity에서 해석하고 Missing Sprite·Script·Motion이 없는지 확인한다. |
| 2. 지상 Monster 1종부터 연결 | 지정된 `MS_Orc` 또는 `Undead` 외형을 `Units/`에 둔다. 기존 `BasicMonster_Anim`의 상태·파라미터를 기반으로 `Controllers/Monster/`에 공용 SPUM Controller와 종별 Override를 둔다. `Animations/Monster/`에 기본 동작과 종별 공격 복사본을 두고, 대상 Variant의 `Visual`·Animator·Event Proxy·깜빡임 Renderer를 연결한다. `AgentAnimationEventProxy`는 Event 전달, `AgentDamageFlash`는 부위 깜빡임을 맡는다. | 기존 공격 모션값과 Event 인자 `0`을 대조한다. Patrol·Chase·공격·피격·사망을 Play에서 확인하고 좌우 표시, 바닥선, 타격 횟수·종료, Console을 비교한다. 첫 종 검증 뒤 두 번째 종에 공용 구조를 적용한다. |
| 3. Player 모션 또는 NPC 외형 | Player는 지정된 클립만 편집하고 게임용 Event와 `Player_SPUM` 전이를 대조한다. NPC는 승인된 외형과 대기 클립을 `Units/`, `Controllers/NPC/`, `Animations/NPC/`에 배치하고 `GuideNPC`의 표시 자식을 연결한다. 두 작업은 대상 지정 후 각각 진행할 수 있다. | Player는 `SPUM_Player_Test.unity`에서 Unity CLI `eval`과 가상 입력으로 좌·우 타격, 콤보 전환, 종료와 해당 모션의 중단을 확인한다. NPC는 배치된 맵에서 발 위치, 대화 진입·종료와 상호작용 범위를 확인한다. |
| 4. Boss·장비 외형 | 사람형 보스의 외형·패턴·사용 클립을 먼저 정한다. 장비는 대상 슬롯과 교체할 Renderer를 확정한 뒤 `EquipmentDefinition`은 슬롯별 Sprite 데이터를 제공하고, 전용 컴포넌트는 장착 변경을 외형에 적용하는 방안을 검토한다. | 보스의 교전·체력 바·처치 기록·엔딩과 장비 장착·리스폰·이어하기를 각각 확인한다. |

다음 단계의 결정 항목은 제작 대상과 외형 레퍼런스, SPUM 원본 복원 경로다. 모션과 Prefab 연결부터 검토한다. 기존 FSM·이동·충돌·피해 계약으로 요구 동작을 만들기 어려우면 영향 범위와 에셋만으로 가능한 대안을 제시해 별도 승인을 받는다.

## 검증 범위

- **확인함** · SPUM 저장·로드·출력 코드, Addon 구성, 표본 클립 경로, Player·Title·Monster·Boss·NPC 에셋의 직렬화된 연결, Knight의 Git 의존성, 콤보 Event와 전이 설정.
- **미확인** · 이번 조사에서 Unity Play·포즈 샘플링, 새 체크아웃에서의 임포트, 실제 Prefab 재저장·내보내기, Beta PNG·GIF 출력은 실행하지 않았다. `074839e6e`의 Play 확인 기록은 해당 커밋의 검증이다.
