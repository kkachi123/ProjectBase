namespace ProjectRE
{
    using UnityEngine;

    // 맵 Scene에서 Player가 들어설 위치. 위치는 발이 닿는 지면 위로 둔다.
    public class MapEntryPoint : MonoBehaviour
    {
        [SerializeField] private string _id = "Start";

        public string Id => _id;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.3f);
        }
    }
}
