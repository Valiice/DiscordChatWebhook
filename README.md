# Discord Chat Webhook

[![GitHub Downloads (all assets, all releases)](https://img.shields.io/github/downloads/Valiice/DiscordChatWebhook/total?style=flat-square&color=blue)](https://github.com/Valiice/DiscordChatWebhook/releases)
[![GitHub Release](https://img.shields.io/github/v/release/Valiice/DiscordChatWebhook?include_prereleases&style=flat-square&color=green)](https://github.com/Valiice/DiscordChatWebhook/releases/latest)
[![GitHub License](https://img.shields.io/github/license/Valiice/DiscordChatWebhook?style=flat-square&color=orange)](LICENSE)
[![GitHub Issues](https://img.shields.io/github/issues/Valiice/DiscordChatWebhook?style=flat-square)](https://github.com/Valiice/DiscordChatWebhook/issues)
[![Download Latest Zip](https://img.shields.io/badge/Download-Latest%20Zip-blue?style=flat-square)](https://github.com/Valiice/DiscordChatWebhook/releases/latest/download/DiscordChatWebhook.zip)
[![Discord](https://img.shields.io/badge/Discord-Join-5865F2?style=flat-square&logo=discord&logoColor=white)](https://discord.gg/bvsj3ZDWpF)

Sends your FFXIV chat to a Discord channel.

Pick the chat channels you care about and every message in them shows up in Discord, with the sender's name, world and Lodestone avatar. It can also post when your Duty Finder queue pops, so you can step away from the game and still see it on your phone.

## Installation

1. Add my custom plugin repository: [https://raw.githubusercontent.com/Valiice/DalamudPluginRepo/master/repo.json](https://github.com/Valiice/DalamudPluginRepo)
2. Search for **Discord Chat Webhook** in the Plugin Installer.
3. Install and Enable.

Not on the official repo. Alternatively, build with `dotnet build DiscordChatWebhook/DiscordChatWebhook.csproj -c Release` and load `DiscordChatWebhook/bin/Release/DiscordChatWebhook.dll` as a dev plugin.

## Creating a Discord webhook

A webhook is a link that lets the plugin post into one Discord channel. You need the Manage Webhooks permission in that server. Your own private server works fine.

1. In Discord, hover the channel that should receive the chat and click the gear icon (Edit Channel).
2. Open **Integrations**, then **Webhooks**, and click **New Webhook**.
3. Click **Copy Webhook URL**. The copied URL looks like `https://discord.com/api/webhooks/<id>/<token>`, where the id is a long number and the token a long string of letters and digits.

Keep the URL to yourself. Anyone who has it can post in that channel. If it gets out, delete the webhook in Discord and make a new one.

## Usage

1. Type `/dcw`.
2. Paste the webhook URL and press **Test**. A test message should appear in the Discord channel.
3. Tick the chat channels you want to relay.

The header shows whether it is relaying, paused, or missing a working webhook. The **?** button opens the webhook steps above.

## Settings

| Setting | Default | Does |
|---------|---------|------|
| Relay chat to Discord | On | Off stops everything without losing your settings. |
| Announce Duty Finder pops | On | Posts a message when your duty is ready. |
| Webhook URL | Empty | Where the messages go. |
| Mention on duty pop | Empty | Your Discord user ID. When set, Duty Finder pops ping you in Discord. To get it: Discord settings, Advanced, turn on Developer Mode, then right-click your name and Copy User ID. |
| Channels to relay | None | Say, Shout, Yell, Echo, Party, Cross-world Party, Alliance, Free Company, Tells in both directions, Novice Network, Linkshells 1 to 8 and Cross-world Linkshells 1 to 8. |

## What gets sent

- Only messages from the channels you ticked, and only while the plugin is enabled. Tells are included if you tick them.
- Each message goes to Discord through your webhook and nowhere else.
- To show an avatar, the plugin searches the Lodestone for the sender's name and world. The result is remembered for a day.

## Limitations

- Discord limits how fast a webhook can post. When chat is busy, several messages are grouped into one Discord post, and if more than 100 are waiting the oldest are dropped.
- It only works while the game is running and you are logged in.
- A character that the Lodestone search does not find gets a default avatar.
- If sending fails, you get one error in game chat and nothing more until it works again.

## Help and support

Questions, bug reports and ideas are welcome on Discord: [join Vali's Plugins](https://discord.gg/bvsj3ZDWpF).

The plugin is free and stays free. If you want to say thanks, you can [buy me a coffee on Ko-fi](https://ko-fi.com/valiice). A donation is only a thank-you and buys nothing extra.

## License & Copyright

Copyright © 2026 Valiice

Discord Chat Webhook is licensed under the GNU Affero General Public License v3.0; see [LICENSE](LICENSE) for details. You are free to use, modify, and redistribute the source code, provided derivative works keep the same license, credit this project with a link back to [https://github.com/Valiice/DiscordChatWebhook](https://github.com/Valiice/DiscordChatWebhook), and retain this copyright notice.
