namespace ProjectRE
{
    using UnityEngine;

    public enum AttackBoxOffsetMode
    {
        MirrorHorizontal,
        RotateWithAttackDirection
    }

    public static class AttackBoxGeometry2D
    {
        /// <summary>사각형 판정과 편집에 사용할 중심·기준축·각도 계산.</summary>
        public static (Vector2 Center, Vector2 OffsetX, Vector2 OffsetY, float Angle) GetPose(
            Vector2 origin, Vector2 offset, Vector2 direction, AttackBoxOffsetMode mode)
        {
            Vector2 axisX = direction.x > 0f ? Vector2.right : Vector2.left;
            Vector2 axisY = Vector2.up;
            float angle = 0f;

            if (mode == AttackBoxOffsetMode.RotateWithAttackDirection)
            {
                angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                axisX = Quaternion.Euler(0f, 0f, angle) * Vector3.right;
                axisY = Vector2.Perpendicular(axisX);
            }

            Vector2 center = origin + axisX * offset.x + axisY * offset.y;
            return (center, axisX, axisY, angle);
        }
    }
}
