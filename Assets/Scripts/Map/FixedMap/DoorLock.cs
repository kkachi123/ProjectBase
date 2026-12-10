namespace ProjectRE
{
    using UnityEngine;

    /// <summary>문 통과 조건. `MapDoor`가 이동 전에 통과 여부를 묻는다.</summary>
    public abstract class DoorLock : MonoBehaviour
    {
        public abstract bool TryPass();
    }
}
