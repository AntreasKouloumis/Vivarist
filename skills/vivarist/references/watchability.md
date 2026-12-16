# Watchability

A zero-player game is a show: nobody plays, everybody watches. These checks decide whether a sealed world is worth watching. The classic zero-player games set the frame: Conway's Game of Life, where a few rules on a grid produce patterns nobody scripted, and Progress Quest, a parody RPG that plays itself and that Anthony Pecorella credits with starting the idle genre. Spectator streams added the stakes: Salty Bet runs endless AI fights between user-made fighters and lets viewers bet free fake money on them; Marbles on Stream lets Twitch viewers enter a named marble into a physics race by typing a chat command.

## readable-state: can a newcomer tell what is happening?

- **Check:** a viewer who joins mid-run can tell, within about ten seconds, who the sides are, who is ahead and what would change that. Names, colours, health bars, a leader board, a progress bar for a race.
- **Fail sign:** the state lives in numbers only the simulation sees, or in so many units that nothing stands out.

## visible-stakes: what can still happen?

- **Check:** the screen shows what is at stake right now: the gap to the leader, the last survivor, the next hazard. Viewers should be able to say "if this happens, X wins".
- **Fail sign:** the outcome is decided early and the rest is a slow wind-down.

## upset-rate: does the favourite sometimes lose?

- **Check:** simulate many seeded runs. Find the favourite before each run (from the setup the viewers see, for example ratings or odds) and measure how often it loses. Target a band set with the user; 20% to 40% is a reasonable starting point to test.
- **Why:** sports economics has long held, since Simon Rottenberg in 1956, that fans want uncertain outcomes; the evidence on how much is mixed, so treat the band as a tuning target and check it with real viewers.
- **Fail signs:** upsets below the band (betting is solved, watching is pointless) or far above it (results feel random and the setup stops mattering).

## run-length: does it fit the stream?

- **Check:** a run is long enough to bet on and react to, short enough to keep the loop going. AI fight and marble streams use runs of a few minutes, with a betting window before each.
- **Fail sign:** a high variance in run length; viewers cannot plan around a run that may take one minute or twenty.

## clip-moments: what gets shared?

- **Check:** the rules make dramatic moments possible and the camera catches them: last-second overtakes, comebacks from near zero, a weak entrant winning. Count them per run in simulation (lead changes, comebacks above a threshold).
- **Fail sign:** runs that are fair and close but never surprising on screen.

## Sources

- [Wikipedia: Conway's Game of Life](https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life)
- [Wikipedia: Incremental game (Progress Quest and Pecorella)](https://www.wikipedia.org/wiki/Idle_game)
- [PC Gamer: Salty Bet, a pop culture royal rumble we can't stop watching (2013)](https://www.pcgamer.com/salty-bet-1/)
- [Marbles on Stream on Steam](https://store.steampowered.com/app/1170970/Marbles_on_Stream/)
- [Johnson and Fort: Match Outcome Uncertainty and Sports Fan Demand, an agnostic review (2022)](https://doaj.org/article/59640746c7354ca4a42bf29ffbeaf741)
