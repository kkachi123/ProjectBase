namespace ProjectRE
{
    using System;
    using System.Linq;
    using TMPro;
    using UnityEngine;

    /// <summary>월드 상태를 읽어 맵 칸, 길, 획득물, 현재 위치와 되살아나는 곳의 표시를 정한다.</summary>
    public sealed class MapScreen : UIScreen
    {
        [Serializable]
        private struct RewardGroup
        {
            public MapRewardView[] Rewards;
            public TextMeshProUGUI CountText;
        }

        [SerializeField] private MapNodeView[] _nodes;
        [SerializeField] private MapPathView[] _paths;
        [Tooltip("체력 조각, 무기 조각, 능력처럼 개수를 함께 세는 묶음입니다.")]
        [SerializeField] private RewardGroup[] _rewardGroups;
        [Tooltip("지금 있는 맵 칸의 자리로 옮깁니다.")]
        [SerializeField] private Transform _currentMark;
        [Tooltip("마지막 체크포인트가 있는 맵 칸의 자리로 옮깁니다.")]
        [SerializeField] private Transform _respawnMark;

        public override void OnEnter()
        {
            base.OnEnter();
            WorldState world = Managers.Instance.World;
            ShowMaps(world);
            ShowRewards(world);
        }

        private void ShowMaps(WorldState world)
        {
            string currentScene = Managers.Instance.MapScene.CurrentMap.gameObject.scene.name;
            _respawnMark.gameObject.SetActive(!string.IsNullOrEmpty(world.CheckpointScene));

            foreach (MapNodeView node in _nodes)
            {
                bool isCurrent = node.SceneName == currentScene;
                node.Show(world.HasRecord(MapRecordKey.ForVisit(node.SceneName)), isCurrent);
                if (isCurrent) _currentMark.position = node.transform.position;
                if (node.SceneName == world.CheckpointScene) _respawnMark.position = node.transform.position;
            }

            foreach (MapPathView path in _paths)
                path.Show();
        }

        private void ShowRewards(WorldState world)
        {
            foreach (RewardGroup group in _rewardGroups)
            {
                foreach (MapRewardView reward in group.Rewards)
                    reward.Show(world);

                group.CountText.text = $"{group.Rewards.Count(reward => reward.IsCollected)}/{group.Rewards.Length}";
            }
        }
    }
}
