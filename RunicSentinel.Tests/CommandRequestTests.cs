using System;
using System.Collections.Generic;
using System.Text;
using RunicSentinel.Core;

namespace RunicSentinel.Tests
{
    internal static partial class Program
    {
        private static void CommandPayloadBounds()
        {
            foreach (string valid in new[] { "tp Bjorn Astrid", "server stopevent", "spawn Wood 10", "nocost", "debugmode" })
            {
                True(SentinelCommandRequest.TryDecode(SentinelCommandRequest.Encode(valid), out string result));
                Equal(valid, result);
            }
            foreach (string invalid in new[] { "", "  ", "spawn Wood\nshutdown", "god; shutdown", "god\r", "god\0", "god\u2028shutdown", new string('x', 1025), new string('é', 513), "\ud800" })
                False(SentinelCommandRequest.TryNormalize(invalid, out _));
            False(SentinelCommandRequest.TryDecode(new byte[] { 0xc3, 0x28 }, out _));
            False(SentinelCommandRequest.TryDecode(null, out _));
            True(SentinelCommandRequest.TryNormalize("  spawn Wood 10  ", out string trimmed));
            Equal("spawn Wood 10", trimmed);
        }

        private static void CommandDispatchRequiresFreshAuthorization()
        {
            Action<bool, string> approval = null;
            var executions = new List<string>();
            var results = new List<bool>();
            bool connection = true;
            SentinelCommandRequest.Dispatch("spawn Wood 10", (_, callback) => approval = callback,
                () => connection, executions.Add, (ok, _) => results.Add(ok));
            Equal(0, executions.Count);
            approval(false, "revoked");
            approval(true, "late duplicate");
            Equal(0, executions.Count);
            Equal(1, results.Count);
            False(results[0]);

            results.Clear();
            SentinelCommandRequest.Dispatch("tp Bjorn Astrid", (_, callback) => approval = callback,
                () => connection, executions.Add, (ok, _) => results.Add(ok));
            connection = false;
            approval(true, "ok");
            Equal(0, executions.Count);
            False(results[0]);

            connection = true;
            results.Clear();
            SentinelCommandRequest.Dispatch("nocost", (_, callback) => approval = callback,
                () => connection, executions.Add, (ok, _) => results.Add(ok));
            approval(true, "ok");
            approval(true, "duplicate");
            Equal(1, executions.Count);
            Equal("nocost", executions[0]);
            Equal(1, results.Count);
            True(results[0]);

            bool authCalled = false;
            SentinelCommandRequest.Dispatch("god;shutdown", (_, callback) => authCalled = true,
                () => true, executions.Add, (ok, _) => False(ok));
            False(authCalled);
            SentinelCommandRequest.Dispatch("nocost", (_, callback) => callback(true, "ok"),
                () => true, _ => throw new InvalidOperationException("provider unavailable"),
                (ok, reason) => { False(ok); Equal("provider unavailable", reason); });
        }
    }
}
