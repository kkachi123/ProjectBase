namespace ProjectRE
{
    using UnityEngine;

    /// <summary>바닥을 찍은 순간부터 보스 뒤쪽 끝에서 Player 쪽 끝까지 차례로 불기둥을 세운다.</summary>
    [CreateAssetMenu(menuName = "Boss/Pillar Row")]
    public sealed class BossPillarRowSO : BossAttackSO
    {
        [SerializeField, Min(0.5f), Tooltip("기둥 자리 사이의 거리입니다. 전투 구역 양 끝에 맞춰 조금 넓어질 수 있습니다.")]
        private float _spacing = 2f;
        [SerializeField, Min(2), Tooltip("이 수마다 한 자리를 비웁니다. 비우는 자리는 공격할 때마다 달라집니다.")]
        private int _gapEvery = 4;
        [SerializeField, Min(0f), Tooltip("다음 자리로 넘어가는 시간(초)입니다.")]
        private float _interval = 0.13f;

        [Header("불기둥")]
        [SerializeField] private FirePillar2D _pillar;
        [SerializeField, Min(0f)] private float _damage = 2f;
        [SerializeField] private LayerMask _targetMask;
        [SerializeField, Tooltip("지팡이로 바닥을 찍는 순간 재생합니다. 기둥이 솟는 소리는 불기둥 Prefab이 냅니다.")]
        private SoundCue _stompSound;

        private BossEncounter _encounter;
        private BossWarpMotor2D _motor;
        private FirePillarPool _pillars;
        private bool _isSweeping;
        private int _slot;
        private int _lastSlot;
        private int _gapOffset;
        private float _nextAt;

        private protected override void OnInitialize(BossAttackContext context)
        {
            _encounter = context.Encounter;
            _motor = context.Owner.GetComponent<BossWarpMotor2D>();
            _pillars = new FirePillarPool(context.Owner.gameObject.scene, _pillar, _damage, _targetMask);
        }

        protected override void OnBegin(float direction)
        {
            _isSweeping = false;
            _motor.Face(direction);
        }

        // 지팡이가 바닥에 닿았다.
        public override void OnFrame(int parameter)
        {
            _isSweeping = true;
            _slot = 0;
            _lastSlot = Mathf.FloorToInt((_encounter.MaxX - _encounter.MinX) / _spacing);
            _gapOffset = Random.Range(0, _gapEvery);
            _nextAt = Time.time;
            Managers.Instance.Sound.Play(_stompSound);
        }

        // 모션이 끝나도 마지막 기둥이 꺼질 때까지 공격을 이어 간다.
        public override void FixedExecute(float deltaTime)
        {
            if (!_isSweeping)
                return;

            if (_slot <= _lastSlot)
            {
                if (Time.time >= _nextAt)
                    AdvanceSlot();
            }
            else if (!_pillars.HasBurning)
                TryComplete();
        }

        // 도중에 끝난 공격의 기둥을 남기지 않는다.
        public override void End()
        {
            _isSweeping = false;
            _pillars.ExtinguishAll();
        }

        // 빈 자리도 같은 박자로 지나간다.
        private void AdvanceSlot()
        {
            if ((_slot + _gapOffset) % _gapEvery != 0)
            {
                float progress = (float)_slot / _lastSlot;
                float x = AttackDirection > 0f
                    ? Mathf.Lerp(_encounter.MinX, _encounter.MaxX, progress)
                    : Mathf.Lerp(_encounter.MaxX, _encounter.MinX, progress);
                _pillars.Ignite(new Vector2(x, _motor.FloorY));
            }

            _slot++;
            _nextAt += _interval;
        }
    }
}
