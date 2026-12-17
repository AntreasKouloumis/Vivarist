# Vivarist for Unity

Runtime package for [Vivarist](https://github.com/AntreasKouloumis/Vivarist).

- `IVivarium`: implement your sealed world's rules once, with all randomness from a seed.
- `VivariumRunner`: runs it headless over many seeds and reports win shares, upset rate, run length and lead changes.
- `OddsTable`: fair decimal odds from the simulated shares.
- `Wallets` and `BettingPool`: a fake currency with bailouts and pool payouts. Never sell it or let it be cashed out; see betting-safe.md in the skill.
- `TwitchChatReader` and `ChatBetDesk`: chat betting with `!bet <entrant> <amount|all>` and `!balance`. The reader joins a channel anonymously over Twitch's secure WebSocket IRC endpoint, so it reads chat but cannot post; replies are shown in the game. Not available in WebGL builds.

Install from git: `https://github.com/AntreasKouloumis/Vivarist.git?path=/Packages/com.ludograde.vivarist`
