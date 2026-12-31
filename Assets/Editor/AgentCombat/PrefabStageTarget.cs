namespace ProjectRE.EditorTools
{
    using UnityEditor;
    using UnityEditor.SceneManagement;
    using UnityEngine;

    /// <summary>Prefab 파일의 캐릭터와 열린 Prefab 안의 캐릭터를 서로 바꿔 준다.</summary>
    internal static class PrefabStageTarget
    {
        /// <summary>대상이 지금 열린 Prefab의 파일이면 화면에 있는 캐릭터를, 아니면 대상을 그대로 돌려준다.</summary>
        public static AgentController ToOpened(AgentController target)
        {
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage == null || stage.assetPath != AssetDatabase.GetAssetPath(target)) return target;

            return stage.prefabContentsRoot.GetComponent<AgentController>();
        }

        /// <summary>대상이 닫히는 Prefab 안에 있으면 파일의 캐릭터를, 아니면 대상을 그대로 돌려준다.</summary>
        public static AgentController ToAsset(AgentController target, PrefabStage closingStage)
        {
            if (!closingStage.IsPartOfPrefabContents(target.gameObject)) return target;

            return AssetDatabase.LoadAssetAtPath<GameObject>(closingStage.assetPath).GetComponent<AgentController>();
        }
    }
}
