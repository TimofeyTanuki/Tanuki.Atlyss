using Steamworks;
using System.Collections.Generic;
using Tanuki.Atlyss.Network.Types.Packets;
using UnityEngine;

namespace Tanuki.Atlyss.Network.Services;

public sealed class WindowRateLimiter(float window, uint bandwidth) : API.Network.IRateLimiter
{
    private readonly Dictionary<ulong, RateLimitEntry> entries = [];

    private float nextRefresh = 0;

    public void Tick()
    {
        float time = Time.unscaledTime;

        if (nextRefresh > time)
            return;

        nextRefresh = time + window;
    }

    public bool AddBandwidth(CSteamID sender, uint usage)
    {
        if (!entries.TryGetValue(sender.m_SteamID, out RateLimitEntry rateLimitEntry))
        {
            rateLimitEntry = new() { NextRefresh = nextRefresh };
            entries.Add(sender.m_SteamID, rateLimitEntry);
        }
        else if (rateLimitEntry.NextRefresh < nextRefresh)
        {
            rateLimitEntry.Usage = 0;
            rateLimitEntry.NextRefresh = nextRefresh;
        }

        if (usage > uint.MaxValue - rateLimitEntry.Usage)
        {
            rateLimitEntry.Usage = uint.MaxValue;
            return false;
        }
        else
            rateLimitEntry.Usage += usage;

        return rateLimitEntry.Usage <= bandwidth;
    }

    public void Reset(ulong sender) => entries.Remove(sender);

    public void Reset() => entries.Clear();
}
