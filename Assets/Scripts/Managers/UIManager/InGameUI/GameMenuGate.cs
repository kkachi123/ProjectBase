namespace ProjectRE
{
    using Cysharp.Threading.Tasks;

    /// <summary>게임 중 메뉴를 열 수 있는 때인지 확인하고, 여닫을 때 게임 시간과 Player 입력, HUD를 멈추거나 되돌린다.</summary>
    public static class GameMenuGate
    {
        /// <summary>열 수 있으면 게임을 멈추고 true. 다른 메뉴가 열려 있으면 입력이 막혀 있어 false다.</summary>
        public static bool TryOpen()
        {
            if (!CanOpen()) return false;

            Managers.Instance.Game.Pause();
            Managers.Instance.Player.Input.SetInputBlocked(true);
            Managers.Instance.UI.InGameUI.SetHUDActive(false);
            return true;
        }

        public static void Close()
        {
            Managers.Instance.Game.Resume();
            Managers.Instance.UI.InGameUI.SetHUDActive(true);
            UnblockInputNextFrame().Forget();
        }

        // 바로 풀면 메뉴를 닫은 Esc가 같은 프레임에 다른 메뉴를 연다.
        private static async UniTaskVoid UnblockInputNextFrame()
        {
            await UniTask.NextFrame();
            Managers.Instance.Player.Input.SetInputBlocked(false);
        }

        // 플레이 중이고 이동·사망 중이 아닐 때만 연다. 대화나 카메라 연출이 입력을 막은 동안 열면 재개할 때 그 입력까지 풀린다.
        private static bool CanOpen()
        {
            Managers managers = Managers.Instance;
            AdventureRunManager run = managers.AdventureRun;
            PlayerController player = managers.Player.CurrentPlayer;
            return run.State == AdventureRunManager.RunState.Playing
                && !run.IsTraveling
                && managers.Game.State == GameManager.GameState.Playing
                && player != null
                && !managers.Player.Input.IsInputBlocked
                && !player.Health.IsDead.Value;
        }
    }
}
