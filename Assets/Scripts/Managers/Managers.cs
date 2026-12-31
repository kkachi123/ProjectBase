namespace ProjectRE
{
    using System.IO;
    using UnityEngine;
    using UnityEngine.Serialization;

    public class Managers : MonoBehaviour
    {
        public static Managers Instance { get; private set; }

        [SerializeField] private UIManager _ui;
        [SerializeField] private GameManager _game;
        [FormerlySerializedAs("_flow")]
        [SerializeField] private SceneFlowManager _sceneFlow;
        [SerializeField] private MapSceneLoader _mapScene;
        [SerializeField] private CameraManager _camera;
        [SerializeField] private AdventureRunManager _adventureRun;
        [SerializeField] private SoundManager _sound;
        [SerializeField] private HitStopService _hitStop;

        public UIManager UI => _ui;
        public GameManager Game => _game;
        public SceneFlowManager SceneFlow => _sceneFlow;
        public MapSceneLoader MapScene => _mapScene;
        public CameraManager Camera => _camera;
        public AdventureRunManager AdventureRun => _adventureRun;
        public SoundManager Sound => _sound;
        public HitStopService HitStop => _hitStop;
        public PlayerManager Player { get; private set; }
        public WorldState World { get; private set; }
        public SaveService Save { get; private set; }
        public ProgressNotifications Notifications { get; private set; }
        public GameStartService GameStart { get; private set; }

        private const string SaveFileName = "save.json";

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Player = new PlayerManager();
            World = new WorldState();
            Save = new SaveService(World, new JsonFileSaveStorage(Path.Combine(Application.persistentDataPath, SaveFileName)));
            Notifications = new ProgressNotifications();
            GameStart = new GameStartService(World, Save, _sceneFlow);
        }
    }
}
