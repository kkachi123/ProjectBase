namespace ProjectRE
{
    using System;

    /// <summary>능력 해금·장비 획득 같은 진행 알림 문구를 화면 쪽에 전달한다.</summary>
    public class ProgressNotifications
    {
        public event Action<string> Posted;

        public void Post(string message) => Posted?.Invoke(message);
    }
}
