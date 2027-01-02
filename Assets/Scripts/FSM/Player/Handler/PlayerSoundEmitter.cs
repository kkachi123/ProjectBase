namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>Player의 상태 진입·이동·공격·적중·피격·사망을 효과음으로 연결한다.</summary>
    [RequireComponent(typeof(PlayerController), typeof(AgentAttackBox2D), typeof(Rigidbody2D))]
    [RequireComponent(typeof(PlayerGroundSurface))]
    public class PlayerSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _jump;
        [SerializeField] private SoundCue _dash;
        [SerializeField] private SoundCue _wallSlide;
        [SerializeField] private SoundCue _attackSwing;
        [Tooltip("공격이 대상에게 피해를 줬을 때 맞은 쪽의 피격음과 함께 냅니다. 여럿이 맞아도 한 번만 냅니다.")]
        [SerializeField] private SoundCue _hitImpact;
        [SerializeField] private SoundCue _damaged;
        [SerializeField] private SoundCue _death;
        [Tooltip("이동 클립의 발 닿는 프레임 Event를 전달하는 표시 자식의 중계 컴포넌트입니다.")]
        [SerializeField] private AnimationFootstepRelay _footstepRelay;
        [Tooltip("착지 후 이 시간(초) 동안은 발걸음 소리를 내지 않아 착지음과 겹치지 않게 합니다.")]
        [SerializeField, Min(0f)] private float _landFootstepBlock = 0.15f;
        [Tooltip("이 속도보다 빠르게 수평 이동할 때만 발걸음 소리를 냅니다.")]
        [SerializeField, Min(0f)] private float _footstepMinSpeed = 0.5f;

        private PlayerController _controller;
        private AgentAttackBox2D _attackBox;
        private Rigidbody2D _body;
        private PlayerGroundSurface _surface;
        private SoundManager _sound;
        private Dictionary<Type, SoundCue> _enterCues;
        private Type _currentState;
        private float _landedTime = float.NegativeInfinity;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _attackBox = GetComponent<AgentAttackBox2D>();
            _body = GetComponent<Rigidbody2D>();
            _surface = GetComponent<PlayerGroundSurface>();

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
            _attackBox.Performed += OnAttackPerformed;
            _attackBox.HitLanded += OnHitLanded;
            _footstepRelay.Stepped += OnFootstep;
            _controller.Health.Damaged += OnDamaged;
            _controller.Health.Died += OnDied;
        }

        private void OnDestroy()
        {
            _controller.StateChanged -= OnStateChanged;
            _attackBox.Performed -= OnAttackPerformed;
            _attackBox.HitLanded -= OnHitLanded;
            _footstepRelay.Stepped -= OnFootstep;
            _controller.Health.Damaged -= OnDamaged;
            _controller.Health.Died -= OnDied;
        }

        private void OnStateChanged(Type stateType)
        {
            if (_enterCues.TryGetValue(stateType, out SoundCue cue)) _sound.Play(cue);

            bool wasDescending = _currentState == typeof(FallState) || _currentState == typeof(WallSlideState);
            if (stateType == typeof(GroundedState) && wasDescending)
            {
                _sound.Play(_surface.Sounds.Land);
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

            _sound.Play(_surface.Sounds.Footsteps[foot]);
        }

        private void OnAttackPerformed() => _sound.Play(_attackSwing);
        private void OnHitLanded() => _sound.Play(_hitImpact);
        private void OnDamaged() => _sound.Play(_damaged);
        private void OnDied() => _sound.Play(_death);
    }
}
