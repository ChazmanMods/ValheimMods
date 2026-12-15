# GitHub alerts in Discord

Get a message in the relevant mod's channel when someone opens or reopens an issue or adds a comment. Each alert links to the exact GitHub issue or comment. The title, event type, mod and GitHub username appear in Discord. The workflow omits comment bodies, logs and attachments, disables mentions, and ignores pull request conversations and GitHub Bot accounts. It also forwards questions and feature requests so an unlabeled bug is never excluded by a label filter.

**Activation** · The [workflow](../.github/workflows/discord-issues.yml) and [bug form](../.github/ISSUE_TEMPLATE/bug.yml) become available after review and merge to `main`. The workflow restricts execution to that branch in ChazmanMods/ValheimMods. GitHub Actions must be enabled. It does not send historical messages or mirror Discord comments back to GitHub.

## Get the first alert

1. In Chazman’s Mods, choose a standard text channel for unclassified reports, such as **#github-triage**. Restrict it to maintainers if desired. Use a channel where you have Manage Webhooks permission.
2. In **Edit Channel → Integrations → Webhooks**, create a webhook named **GitHub Issues**, confirm the destination channel, save and copy the URL. Server Settings → Integrations → Webhooks also works.
3. Open [Actions secrets for ValheimMods](https://github.com/ChazmanMods/ValheimMods/settings/secrets/actions). Choose **New repository secret**. Name it **DISCORD_FALLBACK** and paste the entire URL into **Secret**. Keep the URL exactly as copied. Do not add `/github` or query parameters. This workflow sends a Discord message directly. A separate GitHub repository webhook is unnecessary and could duplicate alerts.
4. Repeat with a new webhook in each mod's text channel. Start with Storage, BuildCamera, WaterGardens, Portals, Production, Inventory and CharacterVault. Copy the matching **secret name** from the table. The actual channel name can be whatever you already use. A channel can receive multiple mod routes by assigning the same webhook to several secrets.
5. After merge, open [Actions → Discord issue alerts](https://github.com/ChazmanMods/ValheimMods/actions/workflows/discord-issues.yml), choose **Run workflow**, select **main**, then **Fallback**. Confirm the test message lands in the intended channel. Repeat for each configured mod and verify the destination. A warning about fallback means the specific channel still needs attention.
6. In Discord, right-click each channel and select **Notification Settings → All Messages**. Check that the channel and server are unmuted, and enable desktop or mobile notifications as needed. Confirm the next real report appears once and its next comment opens at the correct permalink.

**Keep webhook URLs private.** Anyone with one can post to its channel. Never put them in an issue, repository file, chat or screenshot. If exposed, delete the affected webhook in Discord, create a replacement, update its GitHub secret and retest. Use ordinary text channels here. Forum channels need thread handling that this workflow does not implement.

## Route table

| Report | Suggested channel | GitHub Actions secret |
| --- | --- | --- |
| Unknown, multiple or unconfigured | #github-triage | `DISCORD_FALLBACK` |
| RunicAgriculture | #runic-agriculture | `DISCORD_RUNICAGRICULTURE` |
| RunicAwareness | #runic-awareness | `DISCORD_RUNICAWARENESS` |
| RunicBuildCamera | #runic-build-camera | `DISCORD_RUNICBUILDCAMERA` |
| RunicCharacterVault | #runic-character-vault | `DISCORD_RUNICCHARACTERVAULT` |
| RunicClock | #runic-clock | `DISCORD_RUNICCLOCK` |
| RunicCrafting | #runic-crafting | `DISCORD_RUNICCRAFTING` |
| RunicDisplayStands | #runic-display-stands | `DISCORD_RUNICDISPLAYSTANDS` |
| RunicExploration | #runic-exploration | `DISCORD_RUNICEXPLORATION` |
| RunicInteraction | #runic-interaction | `DISCORD_RUNICINTERACTION` |
| RunicInventory | #runic-inventory | `DISCORD_RUNICINVENTORY` |
| RunicModClientSuite | #runic-mod-client-suite | `DISCORD_RUNICMODCLIENTSUITE` |
| RunicModServerSuite | #runic-mod-server-suite | `DISCORD_RUNICMODSERVERSUITE` |
| RunicModSuite | #runic-mod-suite | `DISCORD_RUNICMODSUITE` |
| RunicPortals | #runic-portals | `DISCORD_RUNICPORTALS` |
| RunicPrecisionBuildTool | #runic-precision-build-tool | `DISCORD_RUNICPRECISIONBUILDTOOL` |
| RunicProduction | #runic-production | `DISCORD_RUNICPRODUCTION` |
| RunicSafety | #runic-safety | `DISCORD_RUNICSAFETY` |
| RunicSentinel | #runic-sentinel | `DISCORD_RUNICSENTINEL` |
| RunicSentinelClient | #runic-sentinel-client | `DISCORD_RUNICSENTINELCLIENT` |
| RunicSentinelServer | #runic-sentinel-server | `DISCORD_RUNICSENTINELSERVER` |
| RunicSigns | #runic-signs | `DISCORD_RUNICSIGNS` |
| RunicStorage | #runic-storage | `DISCORD_RUNICSTORAGE` |
| RunicVelocity | #runic-velocity | `DISCORD_RUNICVELOCITY` |
| RunicWorldEngine | #runic-world-engine | `DISCORD_RUNICWORLDENGINE` |
| ArcaneDecor_WaterGardens | #water-gardens | `DISCORD_WATERGARDENS` |
| ArcaneDecor_WaterGardens_KoiFish | #water-gardens-koi-fish | `DISCORD_WATERGARDENSKOIFISH` |
| ArcaneNaturalWaters | #arcane-natural-waters | `DISCORD_ARCANENATURALWATERS` |

## How a report gets routed

- A single exact mod label, for example `mod:RunicStorage`, overrides the form. Multiple mod labels go to fallback. Labels are optional. Changing a label affects the next comment or reopening and does not resend previous alerts.
- The new form asks for the main affected mod. **Other or multiple** goes to fallback.
- Eleven older issues have explicit mappings. For instance, comments on #2 go to Production even though the title omits the mod. #8 and #10 go to WaterGardens, #9 goes to Storage and #4 through #7 go to Portals.
- Otherwise the workflow recognizes a single package name in the title, including forms like `Runic Build Camera` or `Water Garden`. Use full package names in free-form reports. Other and ambiguous titles go to fallback. Comment text never changes the route.
- A missing, invalid or rejected mod webhook triggers a fallback attempt. A short Discord rate limit gets one retry. An uncertain network result fails the run to avoid a second delivery. Check the channel before rerunning a failed job. Review failed runs under [Actions](https://github.com/ChazmanMods/ValheimMods/actions). An alert in the wrong channel usually means a secret points to the wrong webhook.

The workflow reads GitHub's event JSON as data. It has no repository token permissions, checks out no code and makes requests only to Discord. Run `python tools/discord/test_alerts.py` with Python 3.10+ and PyYAML 6 for local tests with simulated HTTP responses. The [test results](VALIDATION.md) distinguish offline checks from actual delivery.

[Discord webhook setup](https://support.discord.com/hc/en-us/articles/228383668-Intro-to-Webhooks) · [Discord webhook API](https://docs.discord.com/developers/resources/webhook) · [GitHub Actions events](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows) · [GitHub secret management](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets)
