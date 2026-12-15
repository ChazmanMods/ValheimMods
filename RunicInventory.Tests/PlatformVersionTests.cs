using System;
using RunicInventory.Integration;
namespace RunicInventory.Tests
{
    internal static class PlatformVersionTests
    {
        internal static void Register()
        {
            TestRunner.Run("stack API probes both supported signatures and rejects incompatible APIs", () => {
                TestAssert.Equal(3, ValheimContracts.ResolveStackSearch(typeof(Three)).GetParameters().Length);
                TestAssert.Equal(4, ValheimContracts.ResolveStackSearch(typeof(Four)).GetParameters().Length);
                foreach (Type type in new[] { typeof(object), typeof(WrongReturn), typeof(WrongParameters) }) {
                    bool rejected = false;
                    try { ValheimContracts.ResolveStackSearch(type); } catch (MissingMethodException) { rejected = true; }
                    TestAssert.True(rejected, "Incompatible stack API must fail closed.");
                }
            });
            TestRunner.Run("future versions are diagnostic and never an allowlist", () => {
                foreach (string value in new[] { "1.0.15", "1.0.999", "2.0.0", "future-preview" }) {
                    FakeVersion.Value = value;
                    TestAssert.Equal(value, ValheimContracts.ReadGameVersion(typeof(FakeVersion)));
                }
            });
            TestRunner.Run("missing version metadata does not disable compatible APIs", () =>
                TestAssert.Equal("unknown", ValheimContracts.ReadGameVersion(typeof(object))));
            TestRunner.Run("installed API contracts still initialize", () =>
                TestAssert.True(ValheimContracts.Initialize(out string problem), problem));
        }
        private class Three { private ItemDrop.ItemData FindFreeStackItem(string n, int q, float w) => null; }
        private class Four { private ItemDrop.ItemData FindFreeStackItem(string n, int q, float w, bool c) => null; }
        private class WrongReturn { private bool FindFreeStackItem(string n, int q, float w) => false; }
        private class WrongParameters { private ItemDrop.ItemData FindFreeStackItem(string n, int q) => null; }
        private static class FakeVersion { internal static string Value; public static string CurrentVersion => Value; }
    }
}
