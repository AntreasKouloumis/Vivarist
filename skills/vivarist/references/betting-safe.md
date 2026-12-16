# Betting that stays a game

Vivarist can add a betting layer: viewers predict the outcome of a run with a currency that only exists inside the game. This file is the rule set that keeps it a game. It is design guidance, not legal advice; check with a lawyer before shipping a betting feature anywhere, and especially in the Netherlands and Belgium.

## Why the lines are drawn here

- **Netherlands:** under the Dutch Betting and Gaming Act, an activity is a game of chance if a prize can be won and players cannot influence who wins. In 2018 the Dutch Gaming Authority found that loot boxes whose contents are decided by chance and can be transferred count as games of chance, and it did not distinguish between transfer inside or outside the game.
- **Belgium:** the Belgian Gaming Act defines a game of chance by four elements: a game, a stake, a gain or loss, and an element of chance. The Belgian Gaming Commission's 2018 report on loot boxes read these broadly and went further than the Dutch authority.

The safe design removes the stake and the prize from the real world: nothing real goes in, nothing real comes out.

## The rules

1. **Earned, never bought.** The betting currency comes only from playing or watching: a starting balance, daily grants, rewards for correct predictions. No way to buy it, directly or through a bundle, pass or subscription.
2. **Never cashed out or traded.** It cannot be withdrawn, converted, gifted, sold or used for anything with real-world value. No trading between viewers.
3. **Bailout.** A viewer at zero gets a small grant so they can keep playing. Salty Bet gives broke players a few "pity" bucks; do the same.
4. **Cosmetic extras only.** Anything the currency unlocks is cosmetic (a badge, a colour, a title) and also cannot be traded or sold.
5. **Leaderboards are fine.** Ranking by balance or by accuracy adds stakes without value.
6. **No pressure loops.** No countdown offers, no near-miss effects on losing bets, no "double or nothing" prompts. The Dutch authority asked loot box makers to remove near-miss effects and rapid repeat opening; avoid the betting equivalents.
7. **Age.** If the audience may include minors, keep the betting layer off by default and opt-in.

## Payouts

Use a pool split (pari-mutuel), as Salty Bet does: winners share the losing side's pool in proportion to their stake. The game takes no cut, since there is no house. The package's `BettingPool` implements this, with a bailout.

## Check before shipping

- Search the design for every way currency enters and leaves. Each one must be on the list above.
- Confirm no purchase anywhere in the game grants betting currency or anything convertible into it.
- Write these rules into the design doc so they survive later monetisation decisions.

## Sources

- [CMS: Loot boxes, a treasure trove of gambling regulatory issues (2018), on the Dutch and Belgian positions](https://cms.law/en/int/publication/loot-boxes-a-treasure-trove-of-gambling-regulatory-issues)
- [Belgian Gaming Commission: Research Report on Loot Boxes (April 2018, English translation)](https://www.skadden.com/-/media/files/publications/2019/08/video-gaming-egaming-law-update/fn12_onderzoeksrapportlootboxenengelspublicatie.pdf?la=en)
- [PC Gamer: Salty Bet (2013), on fake money, pool payouts and pity bucks](https://www.pcgamer.com/2013/08/25/salty-bet/)
