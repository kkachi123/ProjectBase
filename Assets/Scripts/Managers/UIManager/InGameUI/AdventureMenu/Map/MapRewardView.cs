namespace ProjectRE
{
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>맵에서 얻는 조각이나 능력 하나. 얻었으면 원래 그림을, 아직이면 그림자를 보여 준다.</summary>
    public sealed class MapRewardView : MonoBehaviour
    {
        [SerializeField] private MapNodeView _map;
        [Tooltip("맵에 놓인 획득물(OneTimePickup)과 같은 Id입니다.")]
        [SerializeField] private string _id;
        [SerializeField] private Image _image;
        [SerializeField] private Sprite _collectedSprite;
        [SerializeField] private Sprite _missingSprite;

        public bool IsCollected { get; private set; }

        public void Show(WorldState world)
        {
            IsCollected = world.HasRecord(MapRecordKey.ForMapObject(_map.SceneName, _id));
            _image.sprite = IsCollected ? _collectedSprite : _missingSprite;
        }
    }
}
