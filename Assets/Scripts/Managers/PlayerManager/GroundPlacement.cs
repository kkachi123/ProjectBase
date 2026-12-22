namespace ProjectRE
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>몸통 Collider를 아래로 내려 바닥에 닿아 서는 위치를 계산한다.</summary>
    public class GroundPlacement
    {
        // 이보다 바닥이 멀면 떨어지며 도착하는 입장 위치로 보고 그대로 둔다.
        private const float MaxDrop = 1.5f;

        private readonly Collider2D _body;
        private readonly ContactFilter2D _groundFilter;
        private readonly List<RaycastHit2D> _hits = new();

        public GroundPlacement(Collider2D body)
        {
            _body = body;
            _groundFilter = new ContactFilter2D { useLayerMask = true, layerMask = LayerMask.GetMask(LayerNames.Ground) };
        }

        public Vector3 Resolve(Vector3 position)
        {
            int count = _body.Cast(position, 0f, Vector2.down, _groundFilter, _hits, MaxDrop);
            return count > 0 ? position + Vector3.down * _hits[0].distance : position;
        }
    }
}
