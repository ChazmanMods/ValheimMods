using System;
using System.Collections.Generic;
using RunicProduction.Contracts;
using RunicProduction.Core;
using RunicProduction.Integration;

internal static class Program
{
    private static void Main()
    {
        var hive = new Beehive();
        var first = new ProductionEndpoint();
        var second = new ProductionEndpoint();
        ProductionRuntime.Destinations.Add(first);
        ProductionRuntime.Destinations.Add(second);
        Check(!ProductionRuntime.Harvest(hive), "empty hive creates no honey");
        hive.Data.Level = 4;
        first.Inventory.Capacity = second.Inventory.Capacity = 3;
        Check(!ProductionRuntime.Harvest(hive) && hive.Data.Level == 4 && first.Inventory.Count == 0,
            "full storage retains complete harvest");
        second.Inventory.Capacity = 10;
        Check(ProductionRuntime.Harvest(hive) && hive.Data.Level == 0 && second.Inventory.Count == 4,
            "tries next output chest and clears harvested honey");
        Check(!ProductionRuntime.Harvest(hive) && second.Inventory.Count == 4,
            "next scheduler tick cannot duplicate honey");
        hive.Data.Level = 2;
        Game.instance.Multiplier = 3;
        Check(ProductionRuntime.Harvest(hive) && second.Inventory.Count == 10 && hive.Data.Level == 0,
            "world scaling applies to each native honey unit");
        hive.Data.Level = 1;
        first.Inventory.Capacity = 10;
        ProductionRuntime.FailCommit = true;
        Check(!ProductionRuntime.Harvest(hive) && hive.Data.Level == 1 && first.Inventory.Count == 0,
            "failed publication restores hive and chest");
        ProductionRuntime.FailCommit = false;
        ProductionRuntime.Destinations.Clear();
        Check(!ProductionRuntime.Harvest(hive) && hive.Data.Level == 1,
            "unlinked or unauthorized destinations retain honey");
        Console.WriteLine("PASS: 7 beehive harvest scenarios (simulated native inventory)");
    }
    private static void Check(bool value, string name)
    {
        if (!value) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }
}

public sealed class ZDO
{
    public int Level;
    public int GetInt(int key) => Level;
    public void Set(int key, int value) => Level = value;
}
public static class ZDOVars { public const int s_level = 1; }
public sealed class ItemDrop
{
    public object m_itemData = new object();
    public object gameObject = new object();
}
public sealed class Beehive
{
    public ZDO Data = new ZDO();
    public ItemDrop m_honeyItem = new ItemDrop();
    public int m_maxHoney = 4;
}
public sealed class Game
{
    public static Game instance = new Game();
    public int Multiplier = 1;
    public int ScaleDrops(object item, int amount) => amount * Multiplier;
}
namespace RunicProduction.Contracts
{
    public enum ProductionLinkRole { Output }
    public enum ProductionStopCode { Ready }
}
namespace RunicProduction.Core
{
    public sealed class StockOutputDefinition
    {
        public readonly int Amount;
        public StockOutputDefinition(string prefab, int amount, int quality, int variant, long crafter, string name)
        { Amount = amount; }
    }
}
namespace RunicProduction.Integration
{
    internal sealed class Inventory { internal int Capacity = 10, Count; }
    internal sealed class ProductionEndpoint { internal Inventory Inventory = new Inventory(); }
    internal sealed class StockInventoryTransition { internal int Amount; }
    internal static class ExactStockInventoryMutation
    {
        internal static bool TryPrepareDestination(Inventory inventory, StockOutputDefinition output,
            out StockInventoryTransition transition, out string failure)
        {
            transition = new StockInventoryTransition { Amount = output.Amount };
            failure = "";
            return inventory.Count + output.Amount <= inventory.Capacity;
        }
    }
    internal static class ValheimAccess
    {
        internal static ZDO Zdo(Beehive hive) => hive.Data;
        internal static string PrefabName(object gameObject) => "Honey";
    }
    internal static partial class ProductionRuntime
    {
        internal static readonly List<ProductionEndpoint> Destinations = new List<ProductionEndpoint>();
        internal static bool FailCommit;
        internal static bool Harvest(Beehive hive) => RunBeehive(hive);
        private static IEnumerable<ProductionEndpoint> ResolveRoleEndpoints(Beehive hive, ProductionLinkRole role)
            => Destinations;
        private static void Stop(Beehive hive, ProductionStopCode code, string detail) { }
        private static bool ApplyDestinationFromStation(Beehive hive, ProductionEndpoint endpoint,
            StockInventoryTransition transition, Action mutate, Action restore,
            Func<bool> restored, Func<bool> matches)
        {
            endpoint.Inventory.Count += transition.Amount;
            mutate();
            if (!matches()) throw new Exception("Harvest did not consume the honey level");
            if (!FailCommit) return true;
            restore();
            endpoint.Inventory.Count -= transition.Amount;
            if (!restored()) throw new Exception("Harvest rollback did not restore the honey level");
            return false;
        }
    }
}
