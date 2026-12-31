namespace ProjectRE
{
    using System;
    using UniRx;
    using UnityEngine;

    /// <summary>처음 만난 보스를 카메라로 비추며 등장시키고, 만난 기록을 남긴다.</summary>
    [RequireComponent(typeof(CameraFocusShot))]
    public sealed class BossEntranceShot : MonoBehaviour
    {
        [SerializeField, Tooltip("만난 기록을 남길 보스입니다.")]
        private BossProfile _profile;

        [SerializeField, Min(0f), Tooltip("등장 모션을 시작한 뒤 이름과 체력을 보여 줄 때까지의 시간(초)입니다. 카메라가 비추는 시간보다 짧아야 합니다.")]
        private float _revealTime = 2.6f;

        [SerializeField, Min(0f), Tooltip("조작이 풀린 뒤 보스가 첫 행동을 할 때까지의 시간(초)입니다.")]
        private float _readyDelay = 0.5f;

        private string RecordKey => MapRecordKey.ForBossMeeting(_profile);

        internal bool IsFirstMeeting => !Managers.Instance.World.HasRecord(RecordKey);

        /// <summary>카메라가 도착하면 등장을 시작하고, 모습을 다 드러낸 때와 싸울 준비가 된 때를 알린다.</summary>
        internal void Play(Action onEntranceStarted, Action onRevealed, Action onReady)
        {
            Managers.Instance.World.AddRecord(RecordKey);
            GetComponent<CameraFocusShot>().Play(
                onArrived: () =>
                {
                    onEntranceStarted();
                    InvokeAfter(_revealTime, onRevealed);
                },
                onFinished: () => InvokeAfter(_readyDelay, onReady));
        }

        private void InvokeAfter(float seconds, Action action) =>
            Observable.Timer(TimeSpan.FromSeconds(seconds)).TakeUntilDisable(this).Subscribe(_ => action());
    }
}
