namespace ProjectRE
{
    using UnityEngine;

    internal sealed class DemonSlimeEncounter
    {
        private readonly Collider2D _body;
        private PlayerController _player;

        public Rect Arena { get; }
        public bool HasLivingPlayer => _player != null && _player.isActiveAndEnabled && !_player.Health.IsDead.Value;
        public bool HasPlayerInArena => HasLivingPlayer && Arena.Contains(_player.transform.position);
        public float PlayerX => _player.transform.position.x;

        public DemonSlimeEncounter(Rect arena, Collider2D body)
        {
            Arena = arena;
            _body = body;
        }

        public void BindPlayer(PlayerController player) => _player = player;

        public float ClampX(float x)
        {
            float halfWidth = _body.bounds.extents.x;
            return Mathf.Clamp(x, Arena.xMin + halfWidth, Arena.xMax - halfWidth);
        }
    }
}
