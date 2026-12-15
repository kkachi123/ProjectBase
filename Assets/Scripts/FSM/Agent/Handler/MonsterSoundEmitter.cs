namespace ProjectRE
{
    using UniRx;
    using UnityEngine;

    /// <summary>몬스터·보스의 공격 시작·피격·사망을 효과음으로 연결한다. 공격음은 공격 SO, 피격·사망 Cue는 Prefab에서 지정한다.</summary>
    [RequireComponent(typeof(AgentController))]
    public class MonsterSoundEmitter : MonoBehaviour
    {
        [SerializeField] private SoundCue _hurt;
        [SerializeField] private SoundCue _death;

        private AgentController _controller;
        private IEnemyAttackEvents _attack;
        private SoundManager _sound;
        private readonly CompositeDisposable _subscriptions = new();

        private void Awake()
        {
            _controller = GetComponent<AgentController>();
            _attack = GetComponent<IEnemyAttackEvents>();
        }

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            // Managers 없이 실행한 Scene(InGame 등)에는 SoundManager가 없다.
            if (Managers.Instance == null) return;

            _sound = Managers.Instance.Sound;
            _attack.AttackBegan += OnAttackBegan;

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

            _attack.AttackBegan -= OnAttackBegan;
            _subscriptions.Dispose();
        }

        private void OnAttackBegan(EnemyAttackSO attack) => _sound.Play(attack.StartSound);
    }
}
