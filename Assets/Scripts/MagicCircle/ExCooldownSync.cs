using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public static class ExCooldownSync
{
    public const string StartKey = "ExStart";
    public const string DurationKey = "ExDuration";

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
