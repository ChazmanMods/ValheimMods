using System;
using BepInEx.Bootstrap;

namespace RunicSentinel.Runtime
{
    internal static class SentinelCommandProvider
    {
        internal const string Guid = "server_devcommands";
        internal const string Dependency = "JereKuusela-Server_devcommands-1.113.0";

        internal static bool Available(out string status)
        {
            if (!Chainloader.PluginInfos.TryGetValue(Guid, out var plugin) || plugin.Instance == null)
            { status = "Server Devcommands is missing. Install the Sentinel package dependencies and restart this profile."; return false; }
            if (plugin.Metadata.Version < new System.Version(1, 113))
            { status = "Server Devcommands 1.113.0 or newer is required. Update both server and administrator profiles."; return false; }
            status = "Server Devcommands " + plugin.Metadata.Version;
            return true;
        }
    }
}
