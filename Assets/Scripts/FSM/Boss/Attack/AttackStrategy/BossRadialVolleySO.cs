namespace ProjectRE
{
    using UnityEngine;

    /// <summary>정한 각도나 쏘는 순간의 Player를 가운데로 삼아 부채꼴로 쏜다.</summary>
    [CreateAssetMenu(menuName = "Boss/Radial Volley")]
    public sealed class BossRadialVolleySO : BossVolleySO
    {
        [SerializeField] private RadialShotPattern _pattern = new(90f, 15f, 3);

        [SerializeField, Tooltip("켜면 가운데 방향 대신 쏘는 순간의 Player를 겨눕니다.")]
        private bool _aimsAtPlayer;

        protected override void FireVolley(int volley)
        {
            RadialShotPattern pattern = _pattern;
            if (_aimsAtPlayer)
            {
                Vector2 player = FacePlayer();
                pattern = _pattern.AimedAt(player - Muzzle, AttackDirection);
            }

            Launcher.Launch(Muzzle, pattern, volley, AttackDirection);
        }
    }
}
