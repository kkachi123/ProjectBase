# 가시 피해 복귀 방식 교체 계획

## 목표

가시에 닿으면 피해 1을 받고, 마지막으로 지나온 복귀 지점으로 돌아간다. 무적 시간을 이용해 가시밭을 걸어서 통과할 수 없게 한다.

시기는 [2차 완성본 마일스톤](../../../GameDesign/Second_Build_Milestones.md) 2단계의 맵 가장자리 이동 다음이며, 5단계 레벨 제작 전에 마친다.

## 현재 동작

- `TrapContactDamage`는 Trigger에 **들어가는 순간** 한 번만 피해를 준다. 가시 안에 서 있으면 더 맞지 않는다.
- Player는 피해를 받은 뒤 0.5초 동안 무적이다(`PlayerStatData.hitInvulnerabilityDuration`, 판정은 `Health.TakeDamage`). 무적 중에 들어간 칸은 나갔다 다시 들어올 때까지 피해를 주지 않는다.
- 가시 Prefab(`Spikes`)은 한 칸 단위이고 `Map_02_Forest`에 9개, `Map_05_DashPass`에 14개 있다. 톱날·화염·스파이크 헤드·철구도 같은 `TrapContactDamage`를 쓴다.
- 숲·마을 디자인 확인용 맵의 가시는 그림만 있고 피해 판정이 없다.

## 변경 범위

| 클래스 | 역할 |
| --- | --- |
| `HazardReturnPoint`(신규, `Map/FixedMap/`) | Player가 지나가면 자신을 복귀 지점으로 알린다 |
| `ReturnHazard`(신규, `Trap/`) | Player가 닿으면 피해를 주고 복귀를 요청한다 |
| `HazardReturnFlow`(신규, `AdventureRunManager/`) | 정지·화면 가림 → Player·카메라 이동 → 해제 절차 |
| `AdventureRunManager` | 현재 복귀 지점을 들고 복귀 요청을 받아 절차를 실행한다 |
| `Spikes` Prefab | `TrapContactDamage`를 `ReturnHazard`로 바꾼다 |

- 화면 가림과 이동은 `ScreenTransition`, `PlayerSpawnManager.MoveCurrentPlayer`, `CameraManager.ResetCameraPosition`을 그대로 쓴다. 맵을 다시 로드하지 않으므로 적과 발판 상태는 유지된다.
- 맵에 들어오면 입장 위치가 첫 복귀 지점이 된다. 복귀 지점은 저장하지 않는다.
- 무적 중에 닿아도 피해 없이 복귀한다.
- 이 피해로 체력이 0이 되면 복귀하지 않고 기존 사망·체크포인트 리스폰을 따른다.
- 맵 이동·리스폰 중(`IsTraveling`)에는 복귀 요청을 받지 않는다.
- 가시덤불과 묘지 가시에만 적용한다. 톱날·화염·화살·스파이크 헤드·철구는 `TrapContactDamage`의 피해와 무적을 그대로 쓴다.
- `HazardReturnPoint`는 가시 구간 앞뒤의 안전한 땅에 직접 배치한다. 떨어지는 발판 위나 적 옆에는 두지 않는다.
- `TrapContactDamage`와 Player State는 수정하지 않는다.

## 핵심 단계

- [ ] `HazardReturnPoint`, `ReturnHazard`, `HazardReturnFlow`를 만들고 `AdventureRunManager`에 연결한다.
- [ ] `Spikes` Prefab을 바꾸고 `Map_02_Forest`, `Map_05_DashPass`에 복귀 지점을 둔다.
- [ ] 숲·마을 가시 그림(`Forest_Thorns*`, 묘지 가시)에 판정을 붙인 Prefab을 만든다.
- [ ] [맵 Scene 제작 Guide](../ProjectSkill/Fixed_Map_Scene_Creation_Guide.md)에 복귀 지점 배치 규칙을 적는다.

## 검증 기준

- 걷기·낙하·Dash 중 가시에 닿으면 체력이 1 줄고 마지막 복귀 지점에 선다. 이동 속도와 Dash가 남지 않는다.
- 적에게 맞은 직후 무적 상태로 닿아도 복귀한다.
- 체력 1에서 닿으면 체크포인트에서 리스폰한다.
- 맵에 들어온 직후 닿으면 입장 위치로 돌아간다.
- 복귀 뒤 떨어진 발판과 적의 상태가 유지되고, 카메라가 맵 경계 안에 있다.
- 톱날 등 다른 함정의 피해는 바뀌지 않는다.
