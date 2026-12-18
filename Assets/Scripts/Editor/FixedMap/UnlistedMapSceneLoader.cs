namespace ProjectRE.EditorTools
{
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Build Settings에 없는 맵 Scene 하나를 에디터 Play에서 이름으로 로드할 수 있게 한다.
// 디자인 확인용 맵을 빌드에 넣지 않고 걸어 다녀 보기 위한 용도이며, 나머지 Scene은 원래 방식으로 로드한다.
public class UnlistedMapSceneLoader : SceneManagerAPI
{
    private readonly string _scenePath;
    private readonly string _sceneName;

    private UnlistedMapSceneLoader(string scenePath)
    {
        _scenePath = scenePath;
        _sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
    }

    public static void Enable(string scenePath) => overrideAPI = new UnlistedMapSceneLoader(scenePath);

    public static void Disable() => overrideAPI = null;

    protected override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
    {
        if (sceneName == _sceneName)
            return EditorSceneManager.LoadSceneAsyncInPlayMode(_scenePath, parameters);

        return base.LoadSceneAsyncByNameOrIndex(sceneName, sceneBuildIndex, parameters, mustCompleteNextFrame);
    }
}
}
