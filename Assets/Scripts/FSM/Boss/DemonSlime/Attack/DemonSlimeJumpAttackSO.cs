namespace ProjectRE
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Boss/Demon Slime/Jump Attack")]
    public sealed class DemonSlimeJumpAttackSO : DemonSlimeAttackSO
    {
        [SerializeField, Min(0f)] private float _jumpImpulse = 4f;
        [SerializeField, Min(0f)] private float _travelSpeed = 5.5f;
        [SerializeField, Min(0f)] private float _maxTravelDistance = 4.5f;
        [SerializeField, Min(0f)] private float _landingTimeout = 1.2f;

        private readonly RaycastHit2D[] _terrainHits = new RaycastHit2D[8];
        private readonly ContactPoint2D[] _terrainContacts = new ContactPoint2D[8];
        private float _goalX;
        private float _direction;
        private float _elapsed;
        private bool _launched;
        private bool _leftGround;
        private bool _wallBlocked;

        protected override void OnBegin(float targetX, float direction)
        {
            float originX = Context.Owner.position.x;
            _goalX = Context.ClampX(Mathf.Clamp(targetX, originX - _maxTravelDistance, originX + _maxTravelDistance));
            _direction = direction;
            _elapsed = 0f;
            _launched = false;
            _leftGround = false;
            _wallBlocked = false;
        }

        internal override void OnFrame(DemonSlimeAnimationCue cue)
        {
            if (cue != DemonSlimeAnimationCue.JumpLaunch || _launched || IsComplete)
                return;

            _launched = true;
            Context.Motor.Jump(_jumpImpulse);
            Context.Animator.SetJumpAirborne(true);
        }

        /// <summary>실제 접지 이탈과 하강 후 착지를 기준으로 타격.</summary>
        internal override void FixedExecute(float deltaTime)
        {
            if (!_launched || IsComplete)
                return;

            _elapsed += deltaTime;
            _leftGround |= !Context.Ground.IsGrounded;
            if (_leftGround && Context.Motor.VerticalVelocity <= 0f && HasFloorContact())
            {
                Finish(true);
                return;
            }

            if (_elapsed >= _landingTimeout)
            {
                Finish(false);
                return;
            }

            MoveTowardsGoal(deltaTime);
        }

        private bool HasFloorContact()
        {
            int count = Context.Body.GetContacts(Context.TerrainFilter, _terrainContacts);
            for (int i = 0; i < count; i++)
                if (_terrainContacts[i].normal.y > 0.5f)
                    return true;

            return false;
        }

        private void MoveTowardsGoal(float deltaTime)
        {
            Vector2 forward = Vector2.right * _direction;
            float remaining = Mathf.Max(0f, (_goalX - Context.Owner.position.x) * _direction);
            float stepDistance = Mathf.Min(remaining, _travelSpeed * deltaTime);
            if (!_wallBlocked && stepDistance > 0f)
                _wallBlocked = HasWallAhead(forward, stepDistance);

            float speed = _wallBlocked ? 0f : stepDistance / deltaTime;
            Context.Motor.Move(forward, speed);
        }

        /// <summary>몸통 경로에서 진행 방향에 맞서는 벽면 확인.</summary>
        private bool HasWallAhead(Vector2 forward, float distance)
        {
            int count = Context.Body.Cast(forward, Context.TerrainFilter, _terrainHits, distance);
            for (int i = 0; i < count; i++)
            {
                if (Vector2.Dot(_terrainHits[i].normal, forward) < -0.5f)
                    return true;
            }

            return false;
        }
    }
}
