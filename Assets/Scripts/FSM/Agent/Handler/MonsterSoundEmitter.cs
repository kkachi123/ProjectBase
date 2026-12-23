namespace ProjectRE
{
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

        private void Awake()
        {
            _controller = GetComponent<AgentController>();
            _attack = GetComponent<IEnemyAttackEvents>();
        }

        // Health 초기화(AgentController.Awake)가 끝난 뒤 구독한다.
        private void Start()
        {
            // Managers 없이 실행한 Scene에는 SoundManager가 없다.
            if (Managers.Instance == null) return;

            _sound = Managers.Instance.Sound;
            _attack.AttackBegan += OnAttackBegan;
            _controller.Health.Damaged += OnDamaged;
            _controller.Health.Died += OnDied;
        }

        private void OnDestroy()
        {
            if (_sound == null) return;

            _attack.AttackBegan -= OnAttackBegan;
            _controller.Health.Damaged -= OnDamaged;
            _controller.Health.Died -= OnDied;
        }

        private void OnAttackBegan(EnemyAttackSO attack) => _sound.Play(attack.StartSound);
        private void OnDamaged() => _sound.Play(_hurt);
        private void OnDied() => _sound.Play(_death);
    }
}
