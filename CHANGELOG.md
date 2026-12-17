# Changelog

## Unreleased

- Agent skill (SKILL.md): picks the shape, designs the sealed world's rules, runs the watchability check with seeded simulations, adds an optional betting layer, and hands off to WaterCrack.
- References: watchability (readable state, visible stakes, upset rate, run length, clip moments) and betting that stays a game, grounded in the Dutch and Belgian 2018 loot box positions.
- Unity runtime package: IVivarium, VivariumRandom, VivariumRunner, OddsTable, Wallets and BettingPool, with Edit Mode tests for determinism, the simulation report, odds and pool payouts.
- Claude Code plugin wrapper with the /vivarist command.
- Chat betting: ChatCommandParser, ChatBetDesk and an anonymous read-only TwitchChatReader, with tests for parsing, bet handling and Twitch IRC lines.
