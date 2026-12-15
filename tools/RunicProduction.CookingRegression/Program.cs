using System;
using RunicProduction.Integration;

internal static class Program
{
    private static void Main()
    {
        var player = new Player();
        Player.Online = player;
        Player.m_localPlayer = player;
        var station = new CookingStation();
        CookingExperience.Register(player);
        CookingExperience.Register(player); // Reload/seed is idempotent.
        CookingExperience.Award(station, 42, 0.4f);
        CookingExperience.Award(station, 42, 0.6f);
        Check(player.Awards == 2 && player.Experience == 1f, "native loading + collection amounts");

        station.Owned = false;
        CookingExperience.Award(station, 42, 0.6f);
        Check(player.Awards == 2, "non-owner cannot award XP");
        station.Owned = true;
        foreach (float invalid in new[] { 0f, -1f, 1f, float.NaN, float.PositiveInfinity })
        {
            CookingExperience.Award(station, 42, invalid);
            player.View.Deliver(invalid);
        }
        Check(player.Awards == 2, "invalid native amounts rejected at both ends");
        CookingExperience.Award(station, 0, 0.6f);
        CookingExperience.Award(station, 43, 0.6f);
        Check(player.Awards == 2, "absent/offline principal gets no XP");
        station.m_skill = Skills.SkillType.None;
        CookingExperience.Award(station, 42, 0.6f);
        Check(player.Awards == 2, "station with no cooking skill gets no XP");
        station.m_skill = Skills.SkillType.Cooking;

        // Model a dedicated sender: no local character on the sending process.
        Player.m_localPlayer = null;
        player.View.Defer = true;
        CookingExperience.Award(station, 42, 0.6f);
        Check(player.Awards == 2 && player.View.Pending == 0.6f, "server routes award to player owner");
        Player.m_localPlayer = player;
        player.View.Deliver(player.View.Pending);
        Check(player.Awards == 3, "recipient applies remote award to their character");
        player.View.Owned = false;
        player.View.Deliver(0.6f);
        Check(player.Awards == 3, "remote replica does not change skills");
        player.View.Owned = true;
        ProductionConfig.Enabled.Value = false;
        player.View.Deliver(0.6f);
        Check(player.Awards == 3, "disabled mod rejects incoming XP");
        ProductionConfig.Enabled.Value = true;
        player.View.Throw = true;
        CookingExperience.Award(station, 42, 0.6f);
        Check(ProductionRuntime.Failures == 1, "RPC failure cannot escape into committed transfer");
        Console.WriteLine("PASS: 10 cooking experience regression scenarios");
    }

    private static void Check(bool value, string name)
    {
        if (!value) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }
}

namespace UnityEngine { }
public static class Skills { public enum SkillType { None, Cooking } }
public sealed class CookingStation
{
    public Skills.SkillType m_skill = Skills.SkillType.Cooking;
    public bool Owned = true;
}
public sealed class Player
{
    public static Player m_localPlayer, Online;
    public readonly ZNetView View = new ZNetView();
    public int Awards;
    public float Experience;
    public static Player GetPlayer(long id) => id == 42 ? Online : null;
    public T GetComponent<T>() where T : class => View as T;
    public void RaiseSkill(Skills.SkillType skill, float amount) { Awards++; Experience += amount; }
}
public sealed class ZNetView
{
    private Action<long, float> _handler;
    public bool Owned = true, Defer, Throw;
    public float Pending;
    public bool IsValid() => true;
    public bool IsOwner() => Owned;
    public void Unregister(string name) => _handler = null;
    public void Register<T>(string name, Action<long, T> handler) =>
        _handler = (sender, amount) => handler(sender, (T)(object)amount);
    public void InvokeRPC(string name, params object[] values)
    {
        if (Throw) throw new InvalidOperationException();
        Pending = (float)values[0];
        if (!Defer) Deliver(Pending);
    }
    public void Deliver(float amount) => _handler(99, amount);
}
namespace RunicProduction.Integration
{
    internal static class ValheimAccess
    {
        internal static bool IsNativeOwner(CookingStation station) => station.Owned;
    }
    internal static class ProductionRuntime
    {
        internal static int Failures;
        internal static void FailHook(string name, Exception exception) => Failures++;
    }
    internal static class ProductionConfig
    {
        internal sealed class Setting { public bool Value = true; }
        internal static Setting Enabled = new Setting();
    }
}
