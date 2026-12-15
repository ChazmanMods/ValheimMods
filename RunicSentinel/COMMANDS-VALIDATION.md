# F3 Commands development validation

This change is source-built, not a deployed or published release. Existing version numbers are
unchanged until release preparation. The Players/content-catalog mockup is independent of this code.

Automated coverage:
- Single-command UTF-8 grammar, payload limits, invalid encoding, control characters, and chains.
- No execution before authorization, denial, connection replacement, duplicate callbacks, and provider errors.
- Existing Sentinel administrator identity, revocation, ban, replay, and dedicated admission suites.
- Server-only assembly excludes the F3 GUI and the client console runner.

Live validation still required on a disposable dedicated test world:
1. Install these development builds and Server Devcommands 1.113.0+ in their correct profiles.
   Full Sentinel goes on the admin client; SentinelServer goes on the server; never both together.
2. Join as a native server administrator. Open F3 → Commands. Verify the provider initializes,
   the loaded command catalog appears, and text entry does not leak into player controls.
3. Toggle devcommands only if disabled; wait for provider authentication. Verify any native
   cheat confirmation appears in captured output and is not automatically accepted.
4. Execute a read-only command, then spawn Wood 1, toggle debugmode/nocost and turn both off.
   Verify actual game behavior and console output, including rejected arguments.
5. With a second test player, execute tp using exact supported identities and confirm the destination.
   Execute server stopevent and verify server-side routing and permission logging.
6. Deny an action in provider permissions; ensure Sentinel does not bypass the restriction.
   Test non-admin, banned, revoked, and signed-Sentinel-only users against both permission layers.
7. Disconnect during authorization; verify no command runs in a replacement world/connection.
8. Test missing/old provider errors on both sides. Sentinel admission must continue functioning.
9. Use a strict policy with provider optional on the admin client and absent on an ordinary client.
   Confirm both valid profiles can join without making devcommands a player requirement.

Submission is not completion. Native handlers return void; inspect their real console messages and
world effects. The F3 output window captures at most 100 messages of 2048 characters, for 30 seconds
after a command; other console messages in that window may also appear.
