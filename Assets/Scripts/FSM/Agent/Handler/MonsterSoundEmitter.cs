namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>몬스터·보스의 공격 상태 진입·피격·사망을 효과음으로 연결한다. 종류별 Cue는 Prefab에서 지정한다.</summary>
    [RequireComponent(typeof(AgentController))]
    public class MonsterSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _attack;
        [SerializeField] private SoundCue _hurt;
        [SerializeField] private SoundCue _death;

        private AgentController _controller;
        private SoundManager _sound;
        private readonly CompositeDisposable _subscriptions = new();

        private void Awake() => _controller = GetComponent<AgentController>();

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            // Managers 없이 실행한 Scene(InGame 등)에는 SoundManager가 없다.
            if (Managers.Instance == null) return;

            _sound = Managers.Instance.Sound;
            _controller.StateChanged += OnStateChanged;

            Health health = _controller.Health;
            health.CurrentHealth.Pairwise()
                .Where(change => change.Current < change.Previous && change.Current > 0f)
                .Subscribe(_ => _sound.Play(_hurt))
                .AddTo(_subscriptions);
            health.IsDead.Where(isDead => isDead)
                .Subscribe(_ => _sound.Play(_death))
                .AddTo(_subscriptions);
        }

        private void OnDestroy()
        {
            if (_sound == null) return;

            _controller.StateChanged -= OnStateChanged;
            _subscriptions.Dispose();
        }

        // 모든 Agent의 공격 State는 AttackState를 상속한다.
        private void OnStateChanged(Type stateType)
        {
            if (typeof(AttackState).IsAssignableFrom(stateType)) _sound.Play(_attack);
        }
    }
}
