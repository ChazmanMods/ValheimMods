using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace RunicSentinel.Runtime
{
    internal static class SentinelCommandConsole
    {
        private static readonly FieldInfo Commands = AccessTools.Field(typeof(Terminal), "commands");
        private static readonly Queue<string> Lines = new Queue<string>();
        private static DateTime _captureUntil;
        private static ZNet _captureNetwork;
        private const int MaximumLines = 100;

        internal static IReadOnlyList<Terminal.ConsoleCommand> Catalog()
        {
            if (!(Commands?.GetValue(null) is Dictionary<string, Terminal.ConsoleCommand> commands))
                return Array.Empty<Terminal.ConsoleCommand>();
            return commands.Values.Where(value => value != null)
                .OrderBy(value => value.Command, StringComparer.OrdinalIgnoreCase).Take(2048).ToArray();
        }

        internal static string Output => string.Join("\n", Lines.ToArray());
        internal static void Reset()
        {
            Lines.Clear();
            _captureUntil = DateTime.MinValue;
            _captureNetwork = null;
        }
        internal static void Write(string message)
        {
            if (string.IsNullOrEmpty(message)) return;
            if (message.Length > 2048) message = message.Substring(0, 2048) + "…";
            Lines.Enqueue(message);
            while (Lines.Count > MaximumLines) Lines.Dequeue();
        }

        internal static void Execute(string command)
        {
            if (!SentinelCommandProvider.Available(out string status)) throw new InvalidOperationException(status);
            Console terminal = Console.instance;
            if (terminal == null || Player.m_localPlayer == null || ZNet.instance == null)
                throw new InvalidOperationException("Join a world with your administrator character before running commands.");
            string name = command.Split(' ')[0];
            if (!Catalog().Any(value => string.Equals(value.Command, name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Unknown command. Choose a command from the loaded command guide.");
            _captureNetwork = ZNet.instance;
            _captureUntil = DateTime.UtcNow.AddSeconds(30);
            Write("> " + command);
            // Preserve the provider's administrator, per-command and native achievement checks.
            terminal.TryRunCommand(command, false, false);
        }

        internal static void Observe(Terminal source, string text)
        {
            if (DateTime.UtcNow <= _captureUntil && ReferenceEquals(_captureNetwork, ZNet.instance) &&
                ReferenceEquals(source, Console.instance)) Write(text);
        }

        internal static string Guide(string command)
        {
            switch (command.ToLowerInvariant())
            {
                case "devcommands": return "Toggle developer commands. On a dedicated server the provider authenticates your account. Wait for its authorization response before running another command. If already enabled, this command disables them.";
                case "tp": return "Teleport another player: tp <player> <destination-player> or tp <player> <x,z,y>. Example: tp Bjorn Astrid. Use an exact player ID if names are ambiguous. Supplied by Server Devcommands.";
                case "spawn": return "Spawn near your administrator character: spawn <prefab> [amount] [level]. Example: spawn Wood 10. Use the command's completion list for exact prefab names. Quantity and level meaning depend on the object.";
                case "debugmode": return "Toggle debug mode for your administrator character. It is not a server-wide player permission. Flying and no-cost building have separate commands.";
                case "nocost": return "Toggle no-cost building for your administrator character. Place pieces using the normal hammer controls. Supplied by Server Devcommands.";
                case "server": return "Run a supported command on the dedicated server: server <command>. Example: server stopevent. Commands needing a local player must run on the administrator client instead. The provider checks server-side permissions.";
                case "confirmcheats": return "Valheim may require explicit cheat confirmation. Read the native console explanation before using this command; Sentinel does not bypass achievement confirmation.";
                default: return "The syntax and description above come from this installed command. Optional arguments are normally in brackets. Its provider controls execution context and permissions. Enter arguments in the console and click Run.";
            }
        }
    }

    [HarmonyPatch(typeof(Terminal), nameof(Terminal.AddString), new[] { typeof(string) })]
    internal static class SentinelCommandOutputPatch
    {
        private static void Postfix(Terminal __instance, string text) => SentinelCommandConsole.Observe(__instance, text);
    }
}
