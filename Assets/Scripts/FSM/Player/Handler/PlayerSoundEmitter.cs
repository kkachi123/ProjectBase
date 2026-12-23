namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UniRx;
    using UnityEngine;

    /// <summary>Player의 상태 진입·이동·공격·피격·사망을 효과음으로 연결한다.</summary>
    [RequireComponent(typeof(PlayerController), typeof(AgentMeleeHitHandler2D), typeof(Rigidbody2D))]
    public class PlayerSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _jump;
        [SerializeField] private SoundCue _land;
        [Tooltip("발 번호(이동 클립 Event의 정수 인자) 순서의 발걸음 Cue입니다.")]
        [SerializeField] private SoundCue[] _footsteps;
        [SerializeField] private SoundCue _dash;
        [SerializeField] private SoundCue _wallSlide;
        [SerializeField] private SoundCue _attackSwing;
        [SerializeField] private SoundCue _damaged;
        [SerializeField] private SoundCue _death;
        [Tooltip("이동 클립의 발 닿는 프레임 Event를 전달하는 표시 자식의 중계 컴포넌트입니다.")]
        [SerializeField] private AnimationFootstepRelay _footstepRelay;
        [Tooltip("착지 후 이 시간(초) 동안은 발걸음 소리를 내지 않아 착지음과 겹치지 않게 합니다.")]
        [SerializeField, Min(0f)] private float _landFootstepBlock = 0.15f;
        [Tooltip("이 속도보다 빠르게 수평 이동할 때만 발걸음 소리를 냅니다.")]
        [SerializeField, Min(0f)] private float _footstepMinSpeed = 0.5f;

        private PlayerController _controller;
        private AgentMeleeHitHandler2D _hitHandler;
        private Rigidbody2D _body;
        private SoundManager _sound;
        private readonly CompositeDisposable _subscriptions = new();
        private Dictionary<Type, SoundCue> _enterCues;
        private Type _currentState;
        private float _landedTime = float.NegativeInfinity;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _hitHandler = GetComponent<AgentMeleeHitHandler2D>();
            _body = GetComponent<Rigidbody2D>();

            // Managers 없이 실행한 Scene에는 SoundManager가 없다.
            if (Managers.Instance == null) return;

            // 첫 State 진입(PlayerController.Start)도 받도록 Awake에서 구독한다.
            _sound = Managers.Instance.Sound;
            _enterCues = new Dictionary<Type, SoundCue>
            {
                [typeof(JumpState)] = _jump,
                [typeof(WallJumpState)] = _jump,
                [typeof(WallSlideState)] = _wallSlide,
                [typeof(DashState)] = _dash,
            };
            _controller.StateChanged += OnStateChanged;
        }

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            if (_sound == null) return;

            _hitHandler.Performed += OnAttackPerformed;
            _footstepRelay.Stepped += OnFootstep;

            Health health = _controller.Health;
            health.CurrentHealth.Pairwise()
                .Where(change => change.Current < change.Previous)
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
            _footstepRelay.Stepped -= OnFootstep;
            _subscriptions.Dispose();
        }

        private void OnStateChanged(Type stateType)
        {
            if (_enterCues.TryGetValue(stateType, out SoundCue cue)) _sound.Play(cue);

            bool wasDescending = _currentState == typeof(FallState) || _currentState == typeof(WallSlideState);
            if (stateType == typeof(GroundedState) && wasDescending)
            {
                _sound.Play(_land);
                _landedTime = Time.time;
            }

            _currentState = stateType;
        }

        // 대기·이동 Blend Tree에서는 멈춰 있어도 이동 클립 Event가 올 수 있어 속도로 거른다.
        private void OnFootstep(int foot)
        {
            if (_currentState != typeof(GroundedState)) return;
            if (Mathf.Abs(_body.linearVelocity.x) < _footstepMinSpeed) return;
            if (Time.time - _landedTime < _landFootstepBlock) return;

            _sound.Play(_footsteps[foot]);
        }

        private void OnAttackPerformed() => _sound.Play(_attackSwing);
    }
}
