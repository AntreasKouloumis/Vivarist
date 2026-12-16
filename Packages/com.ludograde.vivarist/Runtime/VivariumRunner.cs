using System;
using System.Collections.Generic;

namespace LudoGrade.Vivarist
{
    public sealed class SimulationReport
    {
        public int Runs;
        public int Draws;
        public int CappedRuns;
        public double[] WinShare = Array.Empty<double>();
        public double MedianSteps;
        public double P10Steps;
        public double P90Steps;
        public double LeadChangesPerRun;

        /// <summary>Share of runs with a favourite in which the favourite did not win. NaN when no run had a favourite.</summary>
        public double UpsetRate = double.NaN;
    }

    /// <summary>Runs a vivarium headless over many seeds and summarises what viewers would see.</summary>
    public static class VivariumRunner
    {
        public static SimulationReport Run(IVivarium world, int runs, ulong firstSeed = 1, int maxSteps = 100_000)
        {
            if (world == null) throw new ArgumentNullException(nameof(world));
            if (runs <= 0) throw new ArgumentOutOfRangeException(nameof(runs));

            int[] wins = new int[world.EntrantCount];
            List<double> lengths = new(runs);
            long leadChanges = 0;
            int favouriteRuns = 0;
            int upsets = 0;
            SimulationReport report = new() { Runs = runs };

            for (int run = 0; run < runs; run++)
            {
                world.Reset(firstSeed + (ulong)run);
                int favourite = world.Favourite;
                int lastLeader = world.Leader;
                int steps = 0;

                while (steps < maxSteps && world.Step())
                {
                    steps++;
                    int leader = world.Leader;
                    if (leader >= 0 && lastLeader >= 0 && leader != lastLeader)
                        leadChanges++;
                    if (leader >= 0)
                        lastLeader = leader;
                }

                if (steps >= maxSteps)
                    report.CappedRuns++;

                lengths.Add(steps);
                int winner = world.Winner;
                if (winner >= 0 && winner < wins.Length)
                    wins[winner]++;
                else
                    report.Draws++;

                if (favourite >= 0)
                {
                    favouriteRuns++;
                    if (winner != favourite)
                        upsets++;
                }
            }

            report.WinShare = new double[wins.Length];
            for (int i = 0; i < wins.Length; i++)
                report.WinShare[i] = (double)wins[i] / runs;

            lengths.Sort();
            report.MedianSteps = Percentile(lengths, 0.5);
            report.P10Steps = Percentile(lengths, 0.1);
            report.P90Steps = Percentile(lengths, 0.9);
            report.LeadChangesPerRun = (double)leadChanges / runs;
            if (favouriteRuns > 0)
                report.UpsetRate = (double)upsets / favouriteRuns;

            return report;
        }

        private static double Percentile(List<double> sorted, double fraction)
        {
            if (sorted.Count == 0)
                return 0;

            int index = (int)Math.Ceiling(fraction * sorted.Count) - 1;
            return sorted[Math.Max(0, Math.Min(sorted.Count - 1, index))];
        }
    }
}
