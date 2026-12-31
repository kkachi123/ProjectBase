namespace ProjectRE.EditorTools
{
    using UnityEditor;

    /// <summary>열린 맵을 바로 실행할 때 모든 능력을 해금한 상태로 시작할지 정한다.</summary>
    public static class EditorStartAbilities
    {
        private const string MenuPath = "Tools/Fixed Map/Start With All Abilities";
        private const string EnabledKey = "ProjectRE.FixedMap.StartWithAllAbilities";

        private static bool Enabled
        {
            get => EditorPrefs.GetBool(EnabledKey, true);
            set => EditorPrefs.SetBool(EnabledKey, value);
        }

        [MenuItem(MenuPath)]
        private static void Toggle() => Enabled = !Enabled;

        [MenuItem(MenuPath, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        public static void Apply(WorldState world)
        {
            if (!Enabled) return;

            foreach (string guid in AssetDatabase.FindAssets($"t:{nameof(AbilityDefinition)}"))
                world.UnlockAbility(AssetDatabase.LoadAssetAtPath<AbilityDefinition>(AssetDatabase.GUIDToAssetPath(guid)).Id);
        }
    }
}
