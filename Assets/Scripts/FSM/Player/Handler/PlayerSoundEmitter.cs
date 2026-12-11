namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>Player의 상태 진입·이동·공격·피격·사망을 효과음으로 연결한다.</summary>
    [RequireComponent(typeof(PlayerController), typeof(AgentMeleeHitHandler2D), typeof(Rigidbody2D))]
    public class PlayerSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _jump;
        [SerializeField] private SoundCue _land;
        [SerializeField] private SoundCue _footstep;
        [SerializeField] private SoundCue _dash;
        [SerializeField] private SoundCue _attackSwing;
        [SerializeField] private SoundCue _attackHit;
        [SerializeField] private SoundCue _damaged;
        [SerializeField] private SoundCue _death;
        [Tooltip("지상에서 움직이는 동안 발걸음 소리를 내는 간격(초)입니다.")]
        [SerializeField, Min(0.05f)] private float _footstepInterval = 0.32f;
        [Tooltip("이 속도보다 빠르게 수평 이동할 때만 발걸음 소리를 냅니다.")]
        [SerializeField, Min(0f)] private float _footstepMinSpeed = 0.5f;

        private PlayerController _controller;
        private AgentMeleeHitHandler2D _hitHandler;
        private Rigidbody2D _body;
        private SoundManager _sound;
        private readonly CompositeDisposable _subscriptions = new();
        private Type _currentState;
        private float _footstepTimer;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _hitHandler = GetComponent<AgentMeleeHitHandler2D>();
            _body = GetComponent<Rigidbody2D>();

            // Managers 없이 실행한 Scene(InGame 등)에는 SoundManager가 없다.
            if (Managers.Instance == null) return;

            // 첫 State 진입(PlayerController.Start)도 받도록 Awake에서 구독한다.
            _sound = Managers.Instance.Sound;
            _controller.StateChanged += OnStateChanged;
        }

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            if (_sound == null) return;

            _hitHandler.Performed += OnAttackPerformed;
            _hitHandler.HitLanded += OnAttackHitLanded;

            Health health = _controller.Health;
            health.CurrentHealth.Pairwise()
                .Where(change => change.Current < change.Previous && change.Current > 0f)
                .Subscribe(_ => _sound.Play(_damaged))
                .AddTo(_subscriptions);
            health.IsDead.Where(isDead => isDead)
                .Subscribe(_ => _sound.Play(_death))
                .AddTo(_subscriptions);
        }

        private void Update()
        {
            if (_sound == null || _currentState != typeof(GroundedState)) return;

            if (Mathf.Abs(_body.linearVelocity.x) < _footstepMinSpeed)
            {
                // 멈췄다가 다시 걸으면 첫 발걸음이 바로 나도록 한다.
                _footstepTimer = 0f;
                return;
            }

            _footstepTimer -= Time.deltaTime;
            if (_footstepTimer > 0f) return;

            _sound.Play(_footstep);
            _footstepTimer = _footstepInterval;
        }

        private void OnDestroy()
        {
            if (_sound == null) return;

            _controller.StateChanged -= OnStateChanged;
            _hitHandler.Performed -= OnAttackPerformed;
            _hitHandler.HitLanded -= OnAttackHitLanded;
            _subscriptions.Dispose();
        }

        private void OnStateChanged(Type stateType)
        {
            if (stateType == typeof(JumpState)) _sound.Play(_jump);
            else if (stateType == typeof(DashState)) _sound.Play(_dash);
            else if (stateType == typeof(GroundedState) && _currentState == typeof(FallState))
            {
                _sound.Play(_land);
                // 착지음과 첫 발걸음이 겹치지 않게 한 간격을 미룬다.
                _footstepTimer = _footstepInterval;
            }

            _currentState = stateType;
        }

        private void OnAttackPerformed() => _sound.Play(_attackSwing);

        private void OnAttackHitLanded() => _sound.Play(_attackHit);
    }
}
