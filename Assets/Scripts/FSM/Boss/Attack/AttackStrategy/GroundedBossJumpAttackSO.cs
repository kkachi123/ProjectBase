namespace ProjectRE
{
    using UnityEngine;

    /// <summary>도약 시 고정한 X 목표까지 이동하고 실제 바닥 접촉에서 착지 타격을 적용한다.</summary>
    [CreateAssetMenu(menuName = "Boss/Grounded/Jump Attack")]
    public sealed class GroundedBossJumpAttackSO : GroundedBossLeapAttackSO
    {
        // 이륙 순간의 Player 위치로 직접 도약한다.
        protected override void StartLeap() => Launch(Encounter.ClampX(Encounter.PlayerPosition.x), JumpImpulse);

        // 한 번의 착지로 타격과 후속 탄환을 실행한다.
        protected override void OnLanded() => StrikeOnLanding();
    }
}
