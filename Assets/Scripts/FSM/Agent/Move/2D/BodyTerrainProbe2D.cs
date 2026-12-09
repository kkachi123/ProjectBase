namespace ProjectRE
{
    using UnityEngine;

    /// <summary>몸통 Collider로 지형 레이어의 바닥 접촉과 진행 방향 벽까지의 거리를 검사한다.</summary>
    internal sealed class BodyTerrainProbe2D
    {
        private const float FloorNormalY = 0.5f;

        private readonly Collider2D _body;
        private readonly ContactFilter2D _terrainFilter;
        private readonly float _wallFacingDot;
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[8];
        private readonly ContactPoint2D[] _contacts = new ContactPoint2D[8];

        /// <param name="wallFacingDot">진행 방향과 접촉면 법선의 내적이 이 값보다 작으면 벽으로 본다.</param>
        public BodyTerrainProbe2D(Collider2D body, LayerMask terrainLayers, float wallFacingDot)
        {
            _body = body;
            _terrainFilter = new ContactFilter2D { useLayerMask = true, layerMask = terrainLayers };
            _wallFacingDot = wallFacingDot;
        }

        /// <summary>몸통의 지형 접촉 중 위쪽을 향하는 접촉면이 있으면 바닥에 닿은 것으로 판정한다.</summary>
        public bool HasFloorContact()
        {
            int count = _body.GetContacts(_terrainFilter, _contacts);
            for (int i = 0; i < count; i++)
            {
                if (_contacts[i].normal.y > FloorNormalY)
                    return true;
            }

            return false;
        }

        /// <summary>몸통을 direction으로 distance만큼 이동할 때 처음 막는 벽까지의 거리를 반환한다. 벽이 없으면 distance다.</summary>
        public float WallDistance(Vector2 direction, float distance)
        {
            int count = _body.Cast(direction, _terrainFilter, _hits, distance);
            float result = distance;
            for (int i = 0; i < count; i++)
            {
                if (Vector2.Dot(_hits[i].normal, direction) < _wallFacingDot)
                    result = Mathf.Min(result, _hits[i].distance);
            }

            return result;
        }
    }
}
