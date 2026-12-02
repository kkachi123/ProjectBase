namespace ProjectRE
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Boss/Demon Slime/Cleave")]
    public sealed class DemonSlimeCleaveSO : DemonSlimeAttackSO
    {
        internal override void OnFrame(DemonSlimeAnimationCue cue)
        {
            if (cue == DemonSlimeAnimationCue.CleaveHit)
                Finish(true);
        }
    }
}
