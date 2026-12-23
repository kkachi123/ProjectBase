namespace ProjectRE
{
    using UnityEngine;

    /// <summary>진행 조건에 따라 맵 오브젝트를 켜고 끈다.</summary>
    public sealed class ProgressStateObjects : ProgressReaction
    {
        [Tooltip("조건을 만족하기 전에만 켜 둘 오브젝트입니다.")]
        [SerializeField] private GameObject[] _beforeMet;
        [Tooltip("조건을 만족한 뒤에만 켜 둘 오브젝트입니다.")]
        [SerializeField] private GameObject[] _afterMet;

        protected override void Apply(bool isMet)
        {
            foreach (GameObject target in _beforeMet) target.SetActive(!isMet);
            foreach (GameObject target in _afterMet) target.SetActive(isMet);
        }
    }
}
