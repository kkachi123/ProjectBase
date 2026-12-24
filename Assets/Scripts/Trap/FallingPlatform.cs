namespace ProjectRE
{
    using System;
    using UnityEngine;

    /// <summary>Player가 밟으면 예고 후 낙하하고 시작 위치가 비었을 때 복구한다. 보이고 들리는 연출은 이벤트를 받는 쪽이 맡는다.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class FallingPlatform : MonoBehaviour
    {
        private enum Phase { Ready, Warning, Falling, WaitingToRestore }

        [SerializeField, Min(0f)] private float warningDuration = 0.5f;
        [SerializeField, Min(0.1f)] private float fallAcceleration = 15f;
        [SerializeField, Min(0.01f)] private float maxFallSpeed = 12f;
        [SerializeField, Min(0.1f)] private float fallDistance = 4f;
        [SerializeField, Min(0f)] private float restoreDelay = 3f;
        [SerializeField] private LayerMask playerLayers;
        [SerializeField] private LayerMask groundLayers;

        private readonly RaycastHit2D[] groundHits = new RaycastHit2D[4];
        private readonly Collider2D[] occupants = new Collider2D[8];
        private Rigidbody2D body;
        private BoxCollider2D platform;
        private Vector2 origin;
        private ContactFilter2D groundFilter;
        private ContactFilter2D playerFilter;
        private Phase phase;
        private float remaining;
        private float currentFallSpeed;

        public float WarningDuration => warningDuration;

        /// <summary>밟혀서 예고가 시작될 때 알린다.</summary>
        public event Action WarningStarted;
        /// <summary>떨어지기 시작할 때 알린다.</summary>
        public event Action FallStarted;
        /// <summary>다 떨어져 밟을 수 없게 될 때 알린다.</summary>
        public event Action Vanished;
        /// <summary>시작 위치로 돌아와 다시 밟을 수 있을 때 알린다.</summary>
        public event Action Restored;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            platform = GetComponent<BoxCollider2D>();
            origin = transform.position;
            groundFilter = new ContactFilter2D { useLayerMask = true, layerMask = groundLayers, useTriggers = false };
            playerFilter = new ContactFilter2D { useLayerMask = true, layerMask = playerLayers, useTriggers = false };
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (phase != Phase.Ready || collision.collider.GetComponentInParent<PlayerController>() == null) return;
            if (collision.collider.bounds.min.y < platform.bounds.max.y - 0.1f) return;
            phase = Phase.Warning;
            remaining = warningDuration;
            WarningStarted?.Invoke();
        }

        private void FixedUpdate()
        {
            switch (phase)
            {
                case Phase.Warning:
                    remaining -= Time.fixedDeltaTime;
                    if (remaining <= 0f) StartFall();
                    break;
                case Phase.Falling:
                    Fall();
                    break;
                case Phase.WaitingToRestore:
                    remaining -= Time.fixedDeltaTime;
                    if (remaining <= 0f && OriginIsFree()) Restore();
                    break;
            }
        }

        private void StartFall()
        {
            currentFallSpeed = 0f;
            phase = Phase.Falling;
            FallStarted?.Invoke();
        }

        private void Fall()
        {
            const float skin = 0.02f;
            currentFallSpeed = Mathf.Min(currentFallSpeed + fallAcceleration * Time.fixedDeltaTime, maxFallSpeed);
            float distance = Mathf.Min(currentFallSpeed * Time.fixedDeltaTime, fallDistance - (origin.y - body.position.y));
            if (distance <= 0f) { Hide(); return; }
            int count = platform.Cast(Vector2.down, groundFilter, groundHits, distance + skin);
            float move = count > 0 ? Mathf.Max(0f, groundHits[0].distance - skin) : distance;
            body.MovePosition(body.position + Vector2.down * move);
            if (count > 0 || origin.y - body.position.y + move >= fallDistance) Hide();
        }

        private void Hide()
        {
            platform.enabled = false;
            remaining = restoreDelay;
            phase = Phase.WaitingToRestore;
            Vanished?.Invoke();
        }

        private bool OriginIsFree()
        {
            Vector2 center = origin + Vector2.Scale(platform.offset, transform.lossyScale);
            Vector2 size = Vector2.Scale(platform.size, transform.lossyScale);
            int count = Physics2D.OverlapBox(center, size, 0f, playerFilter, occupants);
            for (int i = 0; i < count; i++)
                if (occupants[i].GetComponentInParent<PlayerController>() != null) return false;
            return true;
        }

        private void Restore()
        {
            body.position = origin;
            platform.enabled = true;
            phase = Phase.Ready;
            Restored?.Invoke();
        }
    }
}
