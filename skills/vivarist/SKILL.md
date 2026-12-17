---
name: vivarist
description: Designs a zero-player game around a chosen theme, a sealed world that runs itself (a fight, a race, a colony or a pure simulation), checks that it is worth watching with seeded simulations, and optionally adds a fake-currency betting layer that stays a game. Use when the user wants a zero-player game, a self-running simulation to watch or stream, an autobattler for spectators, or a Salty Bet or marble race style stream game.
---

# Vivarist

Design a sealed world that plays itself and is worth watching: clear rules, entrants with a chance, moments that surprise. Prove it with thousands of seeded runs before anyone builds the art. If the user wants betting, add a layer where nothing real goes in and nothing real comes out. Then hand the design to WaterCrack.

## What you need

- **A theme.** What the world is about: crabs racing on a beach, wizards duelling, a fungus colony spreading. If the user gives only a mood, offer three themes and pick the one they like.
- **The format.** A fight, a race, a colony or a pure simulation. Default to a short run (a few minutes) if the user plans to stream.
- **Betting or not.** Off unless the user asks.

## Step 1: Pick the shape

Choose the format from the theme and name the outcome viewers care about: a winner, a survivor, a finishing order, a final population. Every rule later serves that outcome.

## Step 2: Design the sealed world's rules

Write the rules as a short list a programmer could implement:

1. **Entrants:** who or what competes, and how they differ (stats, traits, starting positions). Differences must be visible on screen.
2. **Each step:** what happens every tick or turn, in order.
3. **Randomness:** where chance enters, and how much. All of it comes from one seeded generator, so a seed replays a run exactly.
4. **Interactions:** how entrants affect each other and the world. Interactions are where emergence comes from; aim for a few rules that combine, as in Conway's Game of Life, rather than many special cases.
5. **End:** what ends a run, with a hard cap on length.

## Step 3: Run the watchability check

Use [references/watchability.md](references/watchability.md). Simulate at least 1,000 seeded runs (10,000 before release) with the package's `VivariumRunner`, or step through the rules by hand for a first pass, and report:

- the win share per entrant type, and the upset rate (how often the pre-run favourite loses) against the target band agreed with the user;
- the run length: the median and the spread;
- clip moments per run (lead changes, comebacks);
- readable state and visible stakes, as a short judgement on the screen design.

Tune and run again until the upset rate is in the band and no entrant type wins far more than its share.

## Step 4: Add the betting layer, if wanted

Follow [references/betting-safe.md](references/betting-safe.md) without exceptions: currency earned only by playing or watching, never bought, never cashed out or traded, a bailout at zero, cosmetic extras only, no pressure loops. Use pool payouts (the package's `BettingPool`), and set the odds shown to viewers from the simulated win shares (`OddsTable`). For a stream, viewers bet from Twitch chat with `!bet <entrant> <amount|all>` and `!balance`: `TwitchChatReader` reads the channel anonymously (read-only, no token) and `ChatBetDesk` places the bets and returns the reply to show on screen. Tell the user plainly that this is design guidance and not legal advice, and that they should check with a lawyer before shipping it, especially in the Netherlands and Belgium.

## Step 5: Hand off

1. Write the design doc: theme, format, rules, the simulation results with the numbers, the screen layout for readability, and the betting rules if any.
2. Offer Unity scaffolding with the Vivarist package (`https://github.com/AntreasKouloumis/Vivarist.git?path=/Packages/com.ludograde.vivarist`, after asking): an `IVivarium` implementation of the rules, the `VivariumRunner` for headless simulation, `OddsTable` and `BettingPool`, plus `TwitchChatReader` and `ChatBetDesk` for chat betting on a stream.
3. If the WaterCrack skill is installed, hand it the design with the intended behaviours (watch to the end, bet on reasoned picks, come back for the next run) for the incentive check, including whether the betting layer rewards anything but watching.

## Limits

- Simulation shows balance and variance, not whether it is fun to watch. Show it to real viewers and measure watch time.
- The betting rules are design guidance, not legal advice.
