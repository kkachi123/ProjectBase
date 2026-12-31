namespace ProjectRE.EditorTools
{
    using System.IO;
    using UnityEditor.SceneManagement;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    // Build Settings에 없는 맵 Scene을 에디터 Play에서 이름으로 로드할 수 있게 한다. 연 맵과 같은 폴더의 맵끼리는 서로 오갈 수 있다.
    // 디자인 확인용 맵을 빌드에 넣지 않고 걸어 다녀 보기 위한 용도이며, 나머지 Scene은 원래 방식으로 로드한다.
    public class UnlistedMapSceneLoader : SceneManagerAPI
    {
        private readonly string _folder;

        private UnlistedMapSceneLoader(string scenePath) => _folder = Path.GetDirectoryName(scenePath).Replace('\\', '/');

        public static void Enable(string scenePath) => overrideAPI = new UnlistedMapSceneLoader(scenePath);

        public static void Disable() => overrideAPI = null;

        protected override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
        {
            string scenePath = $"{_folder}/{sceneName}.unity";
            if (File.Exists(scenePath))
                return EditorSceneManager.LoadSceneAsyncInPlayMode(scenePath, parameters);

            return base.LoadSceneAsyncByNameOrIndex(sceneName, sceneBuildIndex, parameters, mustCompleteNextFrame);
        }
    }
}
