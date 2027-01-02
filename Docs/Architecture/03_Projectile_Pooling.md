# 투사체 ObjectPool 구조와 사용법

[목차](README.md) · 이전: [02 공격 전략](02_Attack_Strategy.md) · 다음: [04 Combat Editor](04_Combat_Editor.md)

잿불 악마의 어깨 Fireball과 대사제의 성화 탄환은 씬과 탄환 Prefab을 기준으로 풀을 공유한다. 발사자는 준비와 발사 시점을 정하고, 풀은 탄환의 대여·반환과 씬 종료 시 정리를 담당한다.

잿불 악마가 던지는 불덩이와 왕의 검기, 일반 몬스터의 탄환(`AgentProjectile2D`)은 발사 때 `Instantiate()`, 소멸 모션 뒤 `Destroy()`한다. 어깨 Fireball은 착지 한 번에 여러 발을 준비해 순차 발사하므로 소멸한 인스턴스를 다음 발사에서 다시 쓴다. 도입 과정은 [보스 Controller 책임 분리·투사체 풀](../Portfolio/ProjectRE/Boss_Controller_Refactoring.md#3-어깨-탄환과-씬-단위-objectpool)에 있다.

## 규칙

- **풀은 씬과 탄환 Prefab 단위로 공유한다.** 발사자가 풀을 소유하지 않는다.
- **공용 투사체는 발사 후 동작만 맡는다.** 풀 반환과 준비탄 초기화는 `PooledProjectile2D`, 배치 좌표는 `BulletFormation2D`, 준비·발사 일정은 발사기가 맡는다.
- **미발사탄은 발사기가, 발사탄은 자신이 반환한다.**

## 클래스 관계

```mermaid
---
config:
    layout: grid
    look: classic
    class:
        hideEmptyMembersBox: false
    grid:
        columnGap: 110
        rowGap: 72
        placements:
            BossBulletAttackSO: { row: 1, column: 1 }
            PooledBulletEmitter2D: { row: 2, column: 1 }
            BulletFormation2D: { row: 1, column: 2 }
            SceneProjectilePool: { row: 3, column: 1 }
            ObjectPool: { row: 4, column: 1 }
            AgentProjectile2D: { row: 2, column: 2 }
            PooledProjectile2D: { row: 3, column: 2 }
---
classDiagram
    direction TB

    class BossBulletAttackSO {
        ~Execute(context, attackDirection)
    }

    class PooledBulletEmitter2D {
        -SceneProjectilePool _pool
        ~Begin(settings, count, repetitions, target)
        -CancelPrepared()
    }

    class BulletFormation2D {
        +GetSlot(index, count, arcHeight, radius, obstacles)
    }

    class SceneProjectilePool {
        ~GetOrCreate(scene, prefab)$
        ~Rent()
        ~Return(projectile)
    }

    class ObjectPool~PooledProjectile2D~ {
        +Get()
        +Release(projectile)
        +Dispose()
    }

    class AgentProjectile2D {
        +BeginDeath()
        +OnProjectileDeathFinished()
        #FinishProjectile()
    }

    class PooledProjectile2D {
        -SceneProjectilePool _pool
        ~PrepareHeld()
        #FinishProjectile()
    }

    BossBulletAttackSO --> PooledBulletEmitter2D : 발사 요청
    PooledBulletEmitter2D --> SceneProjectilePool : 조회·대여·취소
    PooledBulletEmitter2D --> BulletFormation2D : 배치 좌표
    PooledBulletEmitter2D --> PooledProjectile2D : 준비탄 초기화
    SceneProjectilePool *-- ObjectPool : 관리
    AgentProjectile2D <|-- PooledProjectile2D
    PooledProjectile2D --> SceneProjectilePool : 소멸 후 반환
    ObjectPool o-- PooledProjectile2D : 탄환 보관
```

| 구성 | 책임 |
| --- | --- |
| `BossBulletAttackSO` | 주 공격의 타격 직후 context의 보스 체력으로 체력 구간을 고르고 보스 루트의 발사기에 발사 수와 반복 수를 전달한다. 조준 대상은 보스와 Player가 모두 살아 있을 때만 제공한다. |
| `PooledBulletEmitter2D` | 준비 → 펼침 → 순차 발사 일정을 관리하고, 발사 순간 대상 위치를 조준한다. 조준 대상이 없어지면 남은 준비탄을 풀로 돌려보낸다. |
| `BulletFormation2D` | 배치 기준 Transform의 로컬 좌표로 두 기준점 사이 반원 위 출발·도착 위치를 계산하고, 지형에 묻히지 않게 제한한다. 벽 검사 반지름에는 기준과 Prefab 스케일을 반영한다. |
| `SceneProjectilePool` | `(Scene, PooledProjectile2D Prefab)` 키로 풀을 조회한다. `ObjectPool<PooledProjectile2D>`를 통해 인스턴스를 생성·대여·회수한다. |
| `AgentProjectile2D` | 발사 후 이동, 수명, 충돌과 피해를 처리한다. 방향을 받으면 설정한 속도로 직진하고, `ProjectileCurve`를 받으면 그 길과 시간을 따르며 진행 방향으로 돈다. 발사·충돌 때 `ProjectileDataSO`의 발사음·적중음을 재생한다. 소멸 모션이 끝나면 `FinishProjectile()`을 호출하며 기본 구현은 오브젝트를 파괴한다. |
| `PooledProjectile2D` | `PrepareHeld()`로 대여한 탄환을 활성화하고 비행 모션부터 다시 재생한다. `FinishProjectile()`을 재정의해 자신을 대여한 풀에 반환한다. |

**부채꼴 발사와 모이는 탄:** 준비탄을 보여 주지 않고 한 점에서 바로 쏘므로 `PooledBulletEmitter2D`를 거치지 않는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    BossVolleySO --> RadialProjectileLauncher2D : 발사 요청
    RadialProjectileLauncher2D --> SceneProjectilePool : 조회·대여
    RadialProjectileLauncher2D --> PooledProjectile2D : 배치·발사·소멸
    RadialProjectileLauncher2D --> Health : 쏜 보스의 사망 구독
```

| 구성 | 책임 |
| --- | --- |
| `RadialShotPattern` | 가운데 방향, 탄 사이 각도, 탄 수로 각 탄의 방향을 계산한다. 보는 쪽에 따라 좌우가 뒤집힌다. `AimedAt`은 가운데 방향만 바꾼 값을 돌려준다. |
| `ProjectileCurve` | 시작점, 목표, 옆으로 당기는 거리, 걸리는 시간으로 탄이 지날 위치와 각도를 계산한다. 목표를 지난 뒤에는 곧게 나아간다. |
| `RadialProjectileLauncher2D` | 탄을 풀에서 빌려 쏘는 자리에 놓고 발사한다. 부채꼴은 한꺼번에, 곡선은 한 발씩 받는다. 부채꼴의 발사음은 한 번만 낸다. 쏜 보스가 쓰러지면 날아가던 탄에 `BeginDeath()`를 불러 끈다. 풀로 돌아간 탄은 지켜보지 않는다. 보스의 부품이 아니라 공격 SO가 만들어 쓰는 일반 클래스다. |
| `ProjectileDirectionSprite` | 거인의 전기 구체에 붙는다. 켜질 때의 회전에서 방향을 읽어 맞는 그림을 고르고, 나머지 방향은 가로세로로 뒤집는다. 그림은 기울이지 않는다. 비행 그림만 맡고, 터지는 그림은 소멸 클립이 다른 렌더러로 재생한다. |

**불기둥:** 대사제의 바닥 성화와 내리꽂기가 쓴다. 날아가지 않고 제자리에서 타므로 탄환 풀과 따로 둔다. `FirePillarPool`은 공격 SO의 실행본이 불기둥 Prefab마다 하나씩 만들고, 기둥은 보스가 있는 씬에 두어 씬과 함께 사라진다.

| 구성 | 책임 |
| --- | --- |
| `FirePillarPool` | 요청한 자리에 기둥을 놓고 타고 있는 기둥을 기억한다. 공격이 도중에 끝나면 한꺼번에 끈다. |
| `FirePillarSpread` | 한 자리에서 시작해 전투 구역 양 끝까지 일정한 간격으로 차례로 불을 놓는다. 내리꽂기의 번지는 불이 쓴다. |
| `FirePillar2D` | Clip Event에 맞춰 판정 영역을 열고 닫는다. 솟는 순간 소리를 낸다. 다 꺼지면 풀에 알린다. |
| `DamageZone2D` | 열려 있는 동안 닿은 대상에게 피해와 넉백을 준다. 기본은 들어올 때 한 번이고, `Hits Repeatedly`를 켜면 안에 있는 동안 계속 맞힌다. 피해를 주면 `TargetHit`으로 대상을 알린다. 왕의 충격파도 쓴다. |
| `DamageZoneHitEffect` | `DamageZone2D`의 `TargetHit`을 받아 맞은 대상의 자식으로 이펙트를 붙인다. 이펙트는 재생이 끝나면 스스로 사라진다. 번지는 불에만 붙인다. |

**몬스터의 한 발:** 플라잉아이, 유령, 푸른 마법사, 버섯이 쓴다. 공격 SO가 위치와 방향을 정하고 `ProjectileLauncher2D`가 새로 만들어 쏜다. 한 번에 한 발뿐이라 풀을 쓰지 않는다.

```mermaid
---
config:
  class:
    hideEmptyMembersBox: true
---
classDiagram
    direction LR
    FlyingProjectileAttackSO --> ProjectileLauncher2D : 발사 요청
    GroundedMonsterProjectileAttackSO --> ProjectileLauncher2D : 발사 요청
    ProjectileLauncher2D --> AgentProjectile2D : 생성·방향·피해
```

보스의 검기와 전류는 탄환을 돌리지 않고 좌우로 뒤집으므로 이 클래스를 쓰지 않고 각 후속 공격 SO가 만든다.

**충격파:** 왕의 도약이 착지할 때 `GroundShockwave2D`를 둘만 만든다. 피해는 불기둥과 같은 `DamageZone2D`가 준다. 한 번에 두 개뿐이라 풀 없이 생성하고, 모션이 끝나면 스스로 제거한다.

**바닥 전류:** 거인의 주먹은 양옆으로 `AgentProjectile2D`를 하나씩 보낸다. 두 개뿐이라 풀을 쓰지 않는다. 보스가 쓰러지면 `BossFloorCurrentFollowUpSO`가 `BeginDeath()`를 불러 날아가던 전류를 끈다.

## 탄환 설정

`ProjectileDataSO`의 아래 두 항목은 기본으로 꺼져 있고 성화 탄환은 둘 다, 거인의 전기 구체는 `KeepsImpactUpright`만 켠다.

| 항목 | 켰을 때 |
| --- | --- |
| `PassesOneWayPlatforms` | 위에서만 밟히는 발판(Effector를 쓰는 충돌체)을 지나간다. 대사제 방의 관에 막히지 않게 한다. |
| `KeepsImpactUpright` | 부딪힌 뒤의 그림을 날아온 방향으로 돌리지 않는다. |

## 대여와 반환

아래는 어깨 Fireball의 흐름이다.

```mermaid
sequenceDiagram
    participant H as GroundedBossJumpAttackSO
    participant S as BossBulletAttackSO
    participant V as PooledBulletEmitter2D
    participant P as SceneProjectilePool
    participant F as PooledProjectile2D

    H->>S: 실제 착지 타격 후 ExecuteFollowUp()으로 실행
    S->>V: Begin(체력 구간별 발사 설정)
    V->>P: GetOrCreate(scene, prefab)
    V->>P: Rent()
    P-->>V: 물리가 꺼진 준비탄
    V->>F: Visual 아래에 배치하고 PrepareHeld()
    alt 발사기 비활성화, 보스 사망 또는 Player 사망
        V->>P: Return(미발사 탄환)
    else 발사
        V->>F: 풀 아래로 이동 후 Initialize()
        Note over F: 비행·충돌·수명 시작
        F->>P: 소멸 모션 종료 후 Return(this)
    end
    P->>F: 비활성화하고 풀 아래에 보관
```

- **씬과 Prefab 단위로 공유한다.** `GetOrCreate()`는 발사자의 `gameObject.scene`과 탄환 Prefab으로 정적 딕셔너리를 조회한다. 첫 사용 때만 같은 씬의 루트에 `Cinder_ShoulderFireball Pool`을 만든다. [풀 조회와 생성](../../Assets/Scripts/Projectile/SceneProjectilePool.cs#L15)
- **보스와 발사탄의 수명을 분리한다.** 준비탄은 두 발사 기준점이 달린 보스 `Visual` 아래에서 움직인다. 보스가 사망하거나 비활성화되면 아직 발사하지 않은 준비탄은 풀로 돌아간다. 발사한 탄환은 즉시 씬 풀 아래로 옮기므로 자기 수명에 따라 소멸한다. [준비 및 발사](../../Assets/Scripts/Projectile/PooledBulletEmitter2D.cs)
- **씬이 언로드되면 정리한다.** 풀의 `OnDestroy()`가 딕셔너리에서 키를 제거하고 `Dispose()`를 호출해 보관 중인 인스턴스를 정리한다. 풀 아래에서 비행하거나 소멸 중인 탄환은 씬 오브젝트로 함께 제거된다. Additive 로딩에서 활성 씬만 바꾸면 소유 씬의 풀은 유지된다. [풀 종료 처리](../../Assets/Scripts/Projectile/SceneProjectilePool.cs#L63)

## 사용법

1. **탄환 Prefab을 연결한다.** Rigidbody2D와 트리거 Collider2D를 가진 Prefab에 `PooledProjectile2D`를 붙이고 `ProjectileDataSO.Prefab`에 연결한다. 속도·비행 수명·장애물 레이어·발사음·적중음은 `ProjectileDataSO`에 설정한다. 소리 Cue가 비어 있으면 재생 때 오류가 난다. [Fireball Prefab](../../Assets/Prefabs/Agent/Boss/Cinder/Projectile/Cinder_ShoulderFireball.prefab) · [Fireball 설정 SO](../../Assets/Prefabs/Agent/Boss/Cinder/Projectile/Cinder_ShoulderFireballData.asset)
2. **Animator 종료 이벤트를 연결한다.** 어깨 탄환이 준비될 때 표시할 `Flight` State를 둔다. `IsDissolving`이 켜지면 소멸 모션으로 전환하고, 마지막 부분의 Animation Event에서 `OnProjectileDeathFinished()`를 호출한다. [Fireball Animator](../../Assets/Prefabs/Agent/Boss/Cinder/Projectile/Cinder_ShoulderFireball.controller) · [소멸 Clip](../../Assets/Prefabs/Agent/Boss/Cinder/Projectile/Cinder_ShoulderFireballImpact.anim)
3. **후속 공격과 발사 위치를 연결한다.** `BossBulletAttackSO`에 Fireball SO와 발사 설정을 넣고 주 공격 SO의 후속 슬롯에 할당한다. 보스 Prefab의 루트에 `PooledBulletEmitter2D`를 두고 배치 기준 Transform(`Visual`)과 두 발사 기준점을 연결한다. 점프 공격은 실제 착지 타격 직후 후속 전략을 실행하고, 발사기가 씬 풀에서 준비탄을 대여한다. [잿불 악마 Prefab](../../Assets/Prefabs/Agent/Boss/Cinder/Cinder.prefab) · [후속 전략 SO](../../Assets/Prefabs/Agent/Boss/Cinder/ScriptableObjects/FollowUpAttacks/CinderBulletAttack.asset)

## 확장

| 추가할 것 | 할 일 |
| --- | --- |
| 새 풀링 탄환 | `PooledProjectile2D`를 붙인 Prefab과 `ProjectileDataSO`를 만들고 사용법 1~2단계를 따른다. 풀은 첫 사용 때 자동으로 만들어진다. |
| 다른 보스의 탄환 후속 공격 | `BossBulletAttackSO` 에셋을 만들어 주 공격 SO의 후속 슬롯에 넣고, 보스 루트에 `PooledBulletEmitter2D`를 둔다. |
| 부채꼴로 쏘는 탄환 | `BossRadialVolleySO` 에셋에 탄환 설정 SO를 넣는다. 발사기를 Prefab에 붙이지 않는다. |
| 한 점에 모이는 탄환 | `BossConvergingVolleySO` 에셋에 탄환 설정 SO를 넣는다. 속도 대신 모이는 시간을 정한다. |
| 새 배치 모양 | `BulletFormation2D`의 좌표 계산만 바꾼다. 발사 일정은 고치지 않는다. |

[공용 투사체 소스](../../Assets/Scripts/Projectile/AgentProjectile2D.cs) · [풀 반환 소스](../../Assets/Scripts/Projectile/PooledProjectile2D.cs) · [공격 전략과 SO](02_Attack_Strategy.md)
