using System.Collections.Generic;
using NUnit.Framework;

namespace LudoGrade.Vivarist.Tests
{
    public sealed class VivaristTests
    {
        /// <summary>A tiny race: each tick every runner moves 0 to speed-1; the first to the finish wins.</summary>
        private sealed class Race : IVivarium
        {
            private readonly int[] _speeds;
            private readonly int _finish;
            private int[] _positions;
            private VivariumRandom _random;

            public Race(int finish, params int[] speeds)
            {
                _finish = finish;
                _speeds = speeds;
            }

            public int EntrantCount => _speeds.Length;
            public int Winner { get; private set; } = -1;
            public int Favourite { get; private set; } = -1;
            public List<int> Trace { get; } = new();

            public int Leader
            {
                get
                {
                    int best = -1;
                    for (int i = 0; i < _positions.Length; i++)
                        if (best < 0 || _positions[i] > _positions[best])
                            best = i;

                    return best;
                }
            }

            public void Reset(ulong seed)
            {
                _random = new VivariumRandom(seed);
                _positions = new int[_speeds.Length];
                Winner = -1;
                Trace.Clear();
                Favourite = 0;
                for (int i = 1; i < _speeds.Length; i++)
                    if (_speeds[i] > _speeds[Favourite])
                        Favourite = i;
            }

            public bool Step()
            {
                if (Winner >= 0)
                    return false;

                for (int i = 0; i < _positions.Length; i++)
                {
                    _positions[i] += _random.Range(0, _speeds[i]);
                    Trace.Add(_positions[i]);
                    if (_positions[i] >= _finish && Winner < 0)
                        Winner = i;
                }

                return Winner < 0;
            }
        }

        [Test]
        public void SameSeed_ReplaysTheSameRun()
        {
            Race a = new(100, 5, 6, 7);
            Race b = new(100, 5, 6, 7);
            a.Reset(123);
            b.Reset(123);
            while (a.Step()) { }
            while (b.Step()) { }

            CollectionAssert.AreEqual(a.Trace, b.Trace);
            Assert.AreEqual(a.Winner, b.Winner);
        }

        [Test]
        public void Runner_SharesAddUpAndTheFastestWinsMost()
        {
            SimulationReport report = VivariumRunner.Run(new Race(100, 6, 6, 9), 2000);

            double total = 0;
            foreach (double share in report.WinShare)
                total += share;

            Assert.AreEqual(1.0, total + (double)report.Draws / report.Runs, 1e-9);
            Assert.Greater(report.WinShare[2], report.WinShare[0]);
            Assert.Greater(report.UpsetRate, 0.0);
            Assert.Less(report.UpsetRate, 0.5);
            Assert.Greater(report.MedianSteps, 0);
            Assert.LessOrEqual(report.P10Steps, report.MedianSteps);
            Assert.LessOrEqual(report.MedianSteps, report.P90Steps);
        }

        [Test]
        public void EqualRunners_GiveUpsetsMostOfTheTime()
        {
            SimulationReport report = VivariumRunner.Run(new Race(100, 7, 7, 7, 7), 2000);

            Assert.Greater(report.UpsetRate, 0.6);
        }

        [Test]
        public void Odds_AreTheInverseOfTheShares_WithAFloor()
        {
            double[] odds = OddsTable.FromWinShares(new[] { 0.5, 0.25, 0.0 }, 0.01);

            CollectionAssert.AreEqual(new[] { 2.0, 4.0, 100.0 }, odds);
        }

        [Test]
        public void Pool_WinnersSplitTheLosingPoolByStake()
        {
            Wallets wallets = new(startingBalance: 100, bailout: 10);
            BettingPool pool = new(wallets);
            Assert.IsTrue(pool.Place("ana", 0, 30));
            Assert.IsTrue(pool.Place("ben", 0, 10));
            Assert.IsTrue(pool.Place("cy", 1, 80));

            Dictionary<string, long> payouts = pool.Resolve(0);

            Assert.AreEqual(30 + 60, payouts["ana"]);
            Assert.AreEqual(10 + 20, payouts["ben"]);
            Assert.AreEqual(0, payouts["cy"]);
            Assert.AreEqual(160, wallets.Balance("ana"));
            Assert.AreEqual(20, wallets.Balance("cy"));
        }

        [Test]
        public void Pool_NobodyBackedTheWinner_RefundsEveryone()
        {
            Wallets wallets = new(100);
            BettingPool pool = new(wallets);
            pool.Place("ana", 0, 50);
            pool.Place("ben", 1, 20);

            pool.Resolve(2);

            Assert.AreEqual(100, wallets.Balance("ana"));
            Assert.AreEqual(100, wallets.Balance("ben"));
        }

        [Test]
        public void Pool_RejectsOverspendingDoubleBetsAndLateBets()
        {
            Wallets wallets = new(100);
            BettingPool pool = new(wallets);

            Assert.IsFalse(pool.Place("ana", 0, 101));
            Assert.IsTrue(pool.Place("ana", 0, 100));
            Assert.IsFalse(pool.Place("ana", 1, 1));
            pool.Close();
            Assert.IsFalse(pool.Place("ben", 0, 10));
        }

        [Test]
        public void Bailout_TopsUpABrokeViewer()
        {
            Wallets wallets = new(startingBalance: 50, bailout: 10);
            BettingPool pool = new(wallets);
            pool.Place("ana", 1, 50);
            pool.Place("ben", 0, 5);
            pool.Resolve(0);

            Assert.AreEqual(10, wallets.Balance("ana"));
        }
    }
}
