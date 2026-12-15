using System;
using System.Collections.Generic;
using RunicProduction.Integration;

static class Program
{
    static int passed;
    static void Check(bool result) { if (!result) throw new Exception("Assertion failed"); }
    static void Run(string name, Action test) { test(); passed++; Console.WriteLine("PASS " + name); }
    static void Main()
    {
        Run("Installed-format adapter distinguishes string and integer contracts", () => {
            Check(FermenterContentStorage.ResolveUsesHash(typeof(Fermenter)));
            Check(!FermenterContentStorage.ResolveUsesHash(typeof(LegacyFermenter)));
            try { FermenterContentStorage.ResolveUsesHash(typeof(object)); }
            catch (MissingMethodException) { return; }
            throw new Exception("Unknown contract accepted");
        });
        Run("Filled batch is visible to native integer reader and mod", () => {
            var zdo = new ZDO();
            FermenterContentStorage.Write(zdo, "MeadBaseHealthMinor");
            Check(zdo.GetInt(ZDOVars.s_content, 0) == "MeadBaseHealthMinor".GetStableHashCode());
            Check(FermenterContentStorage.Read(zdo) == "MeadBaseHealthMinor");
        });
        Run("Native manual fill is visible to automation", () => {
            var zdo = new ZDO(); zdo.Set(ZDOVars.s_content, "MeadBaseHealthMinor".GetStableHashCode());
            Check(FermenterContentStorage.Read(zdo) == "MeadBaseHealthMinor");
        });
        Run("Complete empty refill and rollback preserve native state", () => {
            var zdo = new ZDO();
            for (int i = 0; i < 3; i++) {
                FermenterContentStorage.Write(zdo, "MeadBaseHealthMinor");
                FermenterContentStorage.Write(zdo, string.Empty);
                Check(zdo.GetInt(ZDOVars.s_content, 0) == 0);
                Check(FermenterContentStorage.Read(zdo) == string.Empty);
                FermenterContentStorage.Write(zdo, "MeadBaseHealthMinor");
                Check(FermenterContentStorage.Read(zdo) == "MeadBaseHealthMinor");
            }
        });
        Run("Unresolved occupied hash fails instead of becoming empty", () => {
            var zdo = new ZDO(); zdo.Set(ZDOVars.s_content, 123);
            try { FermenterContentStorage.Read(zdo); }
            catch (InvalidOperationException) { return; }
            throw new Exception("Unknown occupied slot accepted");
        });
        Run("Stranded legacy content blocks further consumption pending recovery", () => {
            var zdo = new ZDO(); zdo.Set(ZDOVars.s_content, "MeadBaseHealthMinor");
            try { FermenterContentStorage.Read(zdo); }
            catch (InvalidOperationException) { return; }
            throw new Exception("Stranded base silently discarded");
        });
        Console.WriteLine($"PASS: {passed} fermenter storage regressions");
    }
}
class Fermenter { private int GetContent() => 0; }
class LegacyFermenter { private string GetContent() => ""; }
static class ZDOVars { public const int s_content = 1; }
class ZDO
{
    readonly Dictionary<int, int> ints = new();
    readonly Dictionary<int, string> strings = new();
    public int GetInt(int key, int fallback) => ints.TryGetValue(key, out int value) ? value : fallback;
    public string GetString(int key, string fallback) => strings.TryGetValue(key, out string value) ? value : fallback;
    public void Set(int key, int value) => ints[key] = value;
    public void Set(int key, string value) => strings[key] = value;
}
class ZNetScene : UnityEngine.Object
{
    public static ZNetScene instance = new();
    public UnityEngine.GameObject GetPrefab(int hash) => hash == "MeadBaseHealthMinor".GetStableHashCode()
        ? new UnityEngine.GameObject { name = "MeadBaseHealthMinor" } : null;
}
static class Hashing
{
    public static int GetStableHashCode(this string value)
    {
        unchecked {
            int hash1 = 5381, hash2 = hash1;
            for (int i = 0; i < value.Length; i += 2) {
                hash1 = ((hash1 << 5) + hash1) ^ value[i];
                if (i == value.Length - 1) break;
                hash2 = ((hash2 << 5) + hash2) ^ value[i + 1];
            }
            return hash1 + hash2 * 1566083941;
        }
    }
}
namespace UnityEngine
{
    public class Object { public static implicit operator bool(Object value) => value != null; }
    public class GameObject : Object { public string name; }
}
