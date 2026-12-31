namespace ProjectRE
{
    using UnityEngine;

    /// <summary>공격을 시작할 때 정한 방향의 부채꼴로 쏜다.</summary>
    [CreateAssetMenu(menuName = "Boss/Radial Volley")]
    public sealed class BossRadialVolleySO : BossVolleySO
    {
        [SerializeField] private RadialShotPattern _pattern = new(90f, 15f, 3);

        protected override void FireVolley(int volley) => Launcher.Launch(Muzzle, _pattern, volley, AttackDirection);
    }
}
