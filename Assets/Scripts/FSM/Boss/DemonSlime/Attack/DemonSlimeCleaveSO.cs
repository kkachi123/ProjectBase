namespace ProjectRE
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Boss/Demon Slime/Cleave")]
    public sealed class DemonSlimeCleaveSO : DemonSlimeAttackSO
    {
        [SerializeField, Min(0f)] private float _pursuitDistance = 6f;
        [SerializeField, Min(0f)] private float _pursuitDuration = 2f;

        internal float PursuitDistance => _pursuitDistance;
        internal float PursuitDuration => _pursuitDuration;

        internal override void OnFrame(DemonSlimeAnimationCue cue)
        {
            if (cue == DemonSlimeAnimationCue.CleaveHit)
                Finish(true);
        }
    }
}
