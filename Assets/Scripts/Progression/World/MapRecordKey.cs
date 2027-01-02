namespace ProjectRE
{
    using UnityEngine;

    /// <summary>월드 상태 기록 키. 맵에 속한 대상은 `맵 Scene 이름/Id`, 지름길은 두 맵이 공유하는 `Shortcut/Id`, 보스 처치와 만남, 레버는 다른 맵에서도 볼 수 있게 `Boss/Id`, `BossMet/Id`, `Lever/Id`, 맵 방문은 `Visit/맵 Scene 이름`을 쓴다.</summary>
    public static class MapRecordKey
    {
        public static string ForMapObject(Component owner, string id) => ForMapObject(owner.gameObject.scene.name, id);
        public static string ForMapObject(string sceneName, string id) => $"{sceneName}/{id}";

        public static string ForShortcut(string id) => $"Shortcut/{id}";
        public static string ForBoss(BossProfile boss) => $"Boss/{boss.Id}";
        public static string ForBossMeeting(BossProfile boss) => $"BossMet/{boss.Id}";
        public static string ForLever(string id) => $"Lever/{id}";
        public static string ForVisit(string sceneName) => $"Visit/{sceneName}";
    }
}
