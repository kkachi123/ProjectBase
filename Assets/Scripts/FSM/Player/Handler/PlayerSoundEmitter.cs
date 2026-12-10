namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>Player의 상태 진입·공격·피격·사망을 효과음으로 연결한다.</summary>
    [RequireComponent(typeof(PlayerController), typeof(AgentMeleeHitHandler2D))]
    public class PlayerSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _jump;
        [SerializeField] private SoundCue _dash;
        [SerializeField] private SoundCue _attackSwing;
        [SerializeField] private SoundCue _attackHit;
        [SerializeField] private SoundCue _damaged;
        [SerializeField] private SoundCue _death;

        private PlayerController _controller;
        private AgentMeleeHitHandler2D _hitHandler;
        private SoundManager _sound;
        private readonly CompositeDisposable _subscriptions = new();

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _hitHandler = GetComponent<AgentMeleeHitHandler2D>();
        }

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            // Managers 없이 실행한 Scene(InGame 등)에는 SoundManager가 없다.
            if (Managers.Instance == null) return;

            _sound = Managers.Instance.Sound;
            _controller.StateChanged += OnStateChanged;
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
        }

        private void OnAttackPerformed() => _sound.Play(_attackSwing);

        private void OnAttackHitLanded() => _sound.Play(_attackHit);
    }
}
