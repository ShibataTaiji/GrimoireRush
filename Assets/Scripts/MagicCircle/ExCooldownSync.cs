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
        Hashtable props;
        float t = 0;
        var p = PhotonNetwork.LocalPlayer.CustomProperties;

        if (!p.TryGetValue(StartKey, out object s)) return;

        if (GetRemaining(PhotonNetwork.LocalPlayer) <= 0f) return;

        while (t < seconds)
        {
            t += Time.deltaTime;

            props = new Hashtable
            {
                { StartKey, (double)s - t }
            };


            PhotonNetwork.LocalPlayer.SetCustomProperties(props);
        }

        props = new Hashtable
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
