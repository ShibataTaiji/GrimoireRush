using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public static class ExCooldownSync
{
    public const string StartKey = "ExStart";
    public const string DurationKey = "ExDuration";

    public static void ReduceCooldown(float seconds)
    {
        Debug.Log(seconds + "秒短縮");

        var p = PhotonNetwork.LocalPlayer.CustomProperties;

        // まだ一度も使っていなければ何もしない
        if (!p.TryGetValue(StartKey, out object s)) return;

        // クールタイム中でなければ何もしない
        if (GetRemaining(PhotonNetwork.LocalPlayer) <= 0f) return;

        // 開始時刻を seconds 秒だけ過去にずらす（残り時間が seconds 秒減る）
        var props = new Hashtable
        {
            { StartKey, (double)s - seconds }
        };

        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
    }

    public static void NotifyUsed(float duration)
    {
        var props = new Hashtable
        {
            { StartKey, PhotonNetwork.Time },
            { DurationKey, duration }
        };

        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
    }

    public static float GetRemaining(Player player)
    {
        var p = player.CustomProperties;

        if (!p.TryGetValue(StartKey, out object s) || !p.TryGetValue(DurationKey, out object d))
        {
            return 0f;
        }

        return Mathf.Max(0f, (float)d - (float)(PhotonNetwork.Time - (double)s));
    }
}
