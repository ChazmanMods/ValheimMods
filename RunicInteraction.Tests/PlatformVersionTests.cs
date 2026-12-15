using System;
using RunicInteraction.Integration;
namespace RunicInteraction.Tests
{
    internal static class PlatformVersionTests
    {
        internal static void Register()
        {
            TestRunner.Run("future versions are diagnostic and never an allowlist", () => {
                foreach (string value in new[] { "1.0.15", "1.0.999", "2.0.0", "future-preview" }) {
                    FakeVersion.Value = value;
                    TestAssert.Equal(value, ValheimAccess.ReadGameVersion(typeof(FakeVersion)));
                }
            });
            TestRunner.Run("missing version metadata does not disable compatible APIs", () =>
                TestAssert.Equal("unknown", ValheimAccess.ReadGameVersion(typeof(object))));
            TestRunner.Run("installed API contracts still initialize", () =>
                TestAssert.True(ValheimAccess.Initialize(out string problem), problem));
        }
        private static class FakeVersion { internal static string Value; public static string CurrentVersion => Value; }
    }
}
