<p align="center"><img src=".github/icon.png" width="96" alt="Vivarist"></p>

# Vivarist

Designs zero-player games around a theme, with optional fake-currency betting.

**Seal it. Watch it live.** Part of [LudoGrade](https://github.com/AntreasKouloumis/LudoGrade).

## What it does

- Takes a theme and designs a sealed world that runs itself: a fight, a race, a colony or a pure simulation.
- Writes the rules so every run replays from a seed, and checks them with thousands of simulated runs: win shares, how often the favourite loses, run length and lead changes.
- Checks that it is worth watching: readable state, visible stakes, upsets in a target band, run length that fits a stream, moments worth clipping.
- Adds an optional betting layer where nothing real goes in and nothing real comes out: currency earned only by watching, never bought, never cashed out, with bailouts.
- Hands the design to [WaterCrack](https://github.com/AntreasKouloumis/WaterCrack) for the incentive check.

## Install

**Agent skill.** In the open [Agent Skills](https://agentskills.io) format, so it runs in Claude Code, Codex, Cursor, GitHub Copilot and other agents that read SKILL.md files. Copy `skills/vivarist` into your agent's skills folder (for Claude Code: `.claude/skills/`), or:

```
npx skills add AntreasKouloumis/Vivarist
```

**Unity package (optional).** Seeded vivarium interface, headless runner, odds and fake-currency pools. In Unity, **Window > Package Manager > + > Install package from git URL...**:

```
https://github.com/AntreasKouloumis/Vivarist.git?path=/Packages/com.ludograde.vivarist
```

Requires Unity 6.0 or newer.

## Use

Give your agent a theme, or run `/vivarist` in Claude Code. You get the rules, the simulation results, the screen layout for readability and, if you want it, the betting rules.

## Sources

- [Wikipedia: Conway's Game of Life](https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life)
- [PC Gamer: Salty Bet (2013)](https://www.pcgamer.com/2013/08/25/salty-bet/)
- [Marbles on Stream on Steam](https://store.steampowered.com/app/1170970/Marbles_on_Stream/)
- [Johnson and Fort: Match Outcome Uncertainty and Sports Fan Demand (2022)](https://doaj.org/article/59640746c7354ca4a42bf29ffbeaf741)
- [Twitch: chat and IRC](https://dev.twitch.tv/docs/chat/irc/)
- [CMS: the Dutch and Belgian positions on loot boxes (2018)](https://cms.law/en/int/publication/loot-boxes-a-treasure-trove-of-gambling-regulatory-issues)

The betting guidance is design practice, not legal advice.

## Status

In development. Skill, references and package are in place; one vivarium tuned over 10,000 runs comes next.

## License

MIT. See [LICENSE](LICENSE).
