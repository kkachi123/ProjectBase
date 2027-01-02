namespace ProjectRE
{
    using UnityEngine;

    /// <summary>이 오브젝트와 자식 바닥이 어떤 바닥인지 지정한다.</summary>
    /// <remarks>맵 루트에 붙이면 맵의 기본 바닥이 되고, 더 가까운 부모에 붙은 지정이 우선한다. 한 덩어리로 합쳐진 바닥의 일부만 다르면 그 자리에 `GroundSurface` 레이어의 Trigger 구역을 둔다.</remarks>
    public sealed class GroundSurface : MonoBehaviour
    {
        [SerializeField] private GroundSoundSet _sounds;

        public GroundSoundSet Sounds => _sounds;
    }
}
