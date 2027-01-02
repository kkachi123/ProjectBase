namespace ProjectRE
{
    /// <summary>화면에 알려 줄 조작의 종류. 에셋과 Scene에 번호로 저장되므로 새 종류는 끝에 더한다.</summary>
    public enum ControlAction
    {
        Move,
        Jump,
        Attack,
        Interact,
        Dash,
        AdventureMenu,
        MenuSelect,
        MenuConfirm,
        MenuBack,
        MenuPage,
    }
}
