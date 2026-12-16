using System;
using System.Collections.Generic;

namespace LudoGrade.Vivarist
{
    /// <summary>
    /// Fair decimal odds from simulated win shares, for display. The currency is fake and never bought or cashed out, so
    /// there is no house edge. See betting-safe.md.
    /// </summary>
    public static class OddsTable
    {
        /// <summary>Decimal odds (1 / probability) per entrant, with a floor so rare winners do not show absurd odds.</summary>
        public static double[] FromWinShares(IReadOnlyList<double> winShares, double minimumProbability = 0.01)
        {
            double[] odds = new double[winShares.Count];
            for (int i = 0; i < winShares.Count; i++)
                odds[i] = Math.Round(1.0 / Math.Max(minimumProbability, winShares[i]), 2);

            return odds;
        }
    }

    /// <summary>
    /// Balances in a currency that only exists in the game: earned by watching and predicting, never bought, never cashed
    /// out, never traded. Anyone at zero gets a small bailout so they can keep playing.
    /// </summary>
    public sealed class Wallets
    {
        private readonly Dictionary<string, long> _balances = new();

        public Wallets(long startingBalance = 400, long bailout = 10)
        {
            StartingBalance = Math.Max(0, startingBalance);
            Bailout = Math.Max(0, bailout);
        }

        public long StartingBalance { get; }
        public long Bailout { get; }

        public long Balance(string viewer)
        {
            if (!_balances.TryGetValue(viewer, out long balance))
            {
                balance = StartingBalance;
                _balances[viewer] = balance;
            }

            return balance;
        }

        /// <summary>Tops a broke viewer up to the bailout amount. Returns the amount granted.</summary>
        public long ApplyBailout(string viewer)
        {
            long balance = Balance(viewer);
            if (balance >= Bailout)
                return 0;

            _balances[viewer] = Bailout;
            return Bailout - balance;
        }

        internal bool TryTake(string viewer, long amount)
        {
            long balance = Balance(viewer);
            if (amount <= 0 || amount > balance)
                return false;

            _balances[viewer] = balance - amount;
            return true;
        }

        internal void Give(string viewer, long amount) => _balances[viewer] = Balance(viewer) + Math.Max(0, amount);

        public IReadOnlyDictionary<string, long> All => _balances;
    }

    /// <summary>
    /// One betting window on one run, paid out as a pool split: winners share the losing pool in proportion to their stake,
    /// and get their stake back. If nobody backed the winner, every stake is refunded.
    /// </summary>
    public sealed class BettingPool
    {
        private readonly Wallets _wallets;
        private readonly Dictionary<string, (int side, long amount)> _bets = new();

        public BettingPool(Wallets wallets) => _wallets = wallets ?? throw new ArgumentNullException(nameof(wallets));

        public bool Open { get; private set; } = true;

        /// <summary>One bet per viewer per window. Returns false when closed, already bet, or not enough balance.</summary>
        public bool Place(string viewer, int side, long amount)
        {
            if (!Open || string.IsNullOrEmpty(viewer) || _bets.ContainsKey(viewer) || !_wallets.TryTake(viewer, amount))
                return false;

            _bets[viewer] = (side, amount);
            return true;
        }

        public void Close() => Open = false;

        public long PoolFor(int side)
        {
            long total = 0;
            foreach ((int side, long amount) bet in _bets.Values)
                if (bet.side == side)
                    total += bet.amount;

            return total;
        }

        /// <summary>Pays out and returns each viewer's payout (stake included). Applies bailouts afterwards.</summary>
        public Dictionary<string, long> Resolve(int winningSide)
        {
            Open = false;
            Dictionary<string, long> payouts = new();
            long winningPool = PoolFor(winningSide);
            long total = 0;
            foreach ((int side, long amount) bet in _bets.Values)
                total += bet.amount;

            long losingPool = total - winningPool;

            foreach (KeyValuePair<string, (int side, long amount)> entry in _bets)
            {
                long payout;
                if (winningPool == 0)
                    payout = entry.Value.amount;
                else if (entry.Value.side == winningSide)
                    payout = entry.Value.amount + (long)Math.Floor((double)losingPool * entry.Value.amount / winningPool);
                else
                    payout = 0;

                _wallets.Give(entry.Key, payout);
                payouts[entry.Key] = payout;
            }

            foreach (string viewer in _bets.Keys)
                _wallets.ApplyBailout(viewer);

            _bets.Clear();
            return payouts;
        }
    }
}
