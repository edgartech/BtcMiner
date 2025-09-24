using System.Collections.Concurrent;
using System.Diagnostics;

namespace BitcoinMiner
{
    /// <summary>
    /// Simulates a Bitcoin mining pool where multiple miners work together
    /// to find blocks and share rewards based on their contribution.
    /// 
    /// This demonstrates several key concepts:
    /// 1. Parallel mining with work distribution
    /// 2. Share-based reward systems
    /// 3. Pool coordination and management
    /// 4. Collective vs individual mining strategies
    /// 
    /// In real Bitcoin mining, pools allow smaller miners to get steady
    /// payouts instead of the all-or-nothing individual mining approach.
    /// </summary>
    public class MiningPool
    {
        /// <summary>
        /// Represents a single miner in the mining pool.
        /// Each miner has their own hash rate and work assignment.
        /// </summary>
        public class PoolMiner
        {
            public string Name { get; set; } = "";
            public uint StartNonce { get; set; }
            public uint EndNonce { get; set; }
            public double HashRate { get; set; }
            public long SharesSubmitted { get; set; }
            public long ValidShares { get; set; }
            public bool FoundBlock { get; set; }
            public uint WinningNonce { get; set; }
            public string WinningHash { get; set; } = "";
            public TimeSpan MiningTime { get; set; }
        }

        /// <summary>
        /// Represents a work unit assigned to miners.
        /// This is a range of nonce values for a miner to test.
        /// </summary>
        public class WorkUnit
        {
            public uint StartNonce { get; set; }
            public uint EndNonce { get; set; }
            public BlockHeader BlockTemplate { get; set; } = new BlockHeader();
            public int Difficulty { get; set; }
            public DateTime AssignedTime { get; set; } = DateTime.UtcNow;
        }

        /// <summary>
        /// Pool statistics tracking performance and rewards.
        /// </summary>
        public class PoolStats
        {
            public int TotalMiners { get; set; }
            public double TotalHashRate { get; set; }
            public long TotalShares { get; set; }
            public long TotalAttempts { get; set; }
            public int BlocksFound { get; set; }
            public TimeSpan TotalMiningTime { get; set; }
            public List<PoolMiner> Miners { get; set; } = new List<PoolMiner>();
            public decimal TotalRewards { get; set; }
            public decimal PoolFee { get; set; } = 0.02m; // 2% pool fee
        }

        private readonly List<PoolMiner> miners = new List<PoolMiner>();
        private readonly object lockObject = new object();

        /// <summary>
        /// Creates a mining pool with the specified number of miners.
        /// Each miner is assigned a name and will get work units to process.
        /// </summary>
        /// <param name="minerCount">Number of miners in the pool</param>
        public MiningPool(int minerCount = 5)
        {
            for (int i = 0; i < minerCount; i++)
            {
                miners.Add(new PoolMiner
                {
                    Name = $"Miner-{(char)('A' + i)}"
                });
            }
        }

        /// <summary>
        /// Simulates pool mining with multiple miners working in parallel.
        /// This demonstrates how real mining pools coordinate work distribution
        /// and share discovery among participants.
        /// </summary>
        /// <param name="blockHeader">The block to mine</param>
        /// <param name="difficulty">Mining difficulty level</param>
        /// <param name="maxAttempts">Maximum attempts per miner</param>
        /// <returns>Complete pool mining statistics</returns>
        public PoolStats MineAsPool(BlockHeader blockHeader, int difficulty, uint maxAttempts = 1000000)
        {
            Console.WriteLine("🏭 MINING POOL SIMULATION STARTING");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine($"Pool Size: {miners.Count} miners");
            Console.WriteLine($"Target Difficulty: {difficulty} leading zeros");
            Console.WriteLine($"Work Distribution: {maxAttempts:N0} attempts per miner");
            Console.WriteLine();

            var stats = new PoolStats
            {
                TotalMiners = miners.Count
            };

            // Divide work among miners
            uint nonceRange = maxAttempts;
            var workUnits = new List<WorkUnit>();

            for (int i = 0; i < miners.Count; i++)
            {
                var startNonce = (uint)(i * nonceRange);
                var endNonce = (uint)((i + 1) * nonceRange - 1);
                
                miners[i].StartNonce = startNonce;
                miners[i].EndNonce = endNonce;
                
                workUnits.Add(new WorkUnit
                {
                    StartNonce = startNonce,
                    EndNonce = endNonce,
                    BlockTemplate = new BlockHeader
                    {
                        Version = blockHeader.Version,
                        PreviousBlockHash = blockHeader.PreviousBlockHash,
                        MerkleRoot = blockHeader.MerkleRoot,
                        Timestamp = blockHeader.Timestamp,
                        DifficultyTarget = blockHeader.DifficultyTarget,
                        Nonce = startNonce
                    },
                    Difficulty = difficulty
                });

                Console.WriteLine($"📋 {miners[i].Name}: Nonces {startNonce:N0} - {endNonce:N0}");
            }

            Console.WriteLine();
            Console.WriteLine("⛏️  MINING IN PROGRESS...");
            Console.WriteLine();

            // Start parallel mining
            var stopwatch = Stopwatch.StartNew();
            var foundSolution = false;
            var winnerMiner = "";

            // Use parallel processing to simulate multiple miners
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount
            };

            Parallel.For(0, miners.Count, parallelOptions, (i, loopState) =>
            {
                var miner = miners[i];
                var minerStopwatch = Stopwatch.StartNew();
                var localMiner = new Miner();
                localMiner.ProgressReportInterval = 0; // No progress reporting in parallel

                // Mine the assigned nonce range
                var workUnit = workUnits[i];
                var minerStats = localMiner.MineBlock(workUnit.BlockTemplate, difficulty, maxAttempts);
                
                minerStopwatch.Stop();

                // Update miner statistics
                lock (lockObject)
                {
                    miner.HashRate = minerStats.HashRate;
                    miner.SharesSubmitted = minerStats.TotalAttempts;
                    miner.ValidShares = minerStats.Success ? 1 : 0;
                    miner.MiningTime = minerStopwatch.Elapsed;

                    if (minerStats.Success && !foundSolution)
                    {
                        foundSolution = true;
                        winnerMiner = miner.Name;
                        miner.FoundBlock = true;
                        miner.WinningNonce = minerStats.WinningNonce;
                        miner.WinningHash = minerStats.WinningHash;
                        
                        Console.WriteLine($"🎉 {miner.Name} FOUND THE BLOCK!");
                        Console.WriteLine($"   Winning Nonce: {minerStats.WinningNonce:N0}");
                        Console.WriteLine($"   Hash: {minerStats.WinningHash}");
                        Console.WriteLine();
                        
                        // Signal other miners to stop
                        loopState.Stop();
                    }
                    else
                    {
                        Console.WriteLine($"❌ {miner.Name}: No block found in assigned range");
                    }
                }
            });

            stopwatch.Stop();

            // Calculate pool statistics
            stats.TotalHashRate = miners.Sum(m => m.HashRate);
            stats.TotalShares = miners.Sum(m => m.SharesSubmitted);
            stats.TotalAttempts = miners.Sum(m => m.SharesSubmitted);
            stats.BlocksFound = foundSolution ? 1 : 0;
            stats.TotalMiningTime = stopwatch.Elapsed;
            stats.Miners = new List<PoolMiner>(miners);

            // Calculate rewards (simulated)
            if (foundSolution)
            {
                var blockReward = 6.25m; // Current Bitcoin block reward
                var grossReward = blockReward;
                var poolFeeAmount = grossReward * stats.PoolFee;
                var netReward = grossReward - poolFeeAmount;

                stats.TotalRewards = grossReward;

                Console.WriteLine("💰 REWARD DISTRIBUTION:");
                Console.WriteLine($"   Block Reward: {blockReward} BTC");
                Console.WriteLine($"   Pool Fee ({stats.PoolFee:P1}): {poolFeeAmount} BTC");
                Console.WriteLine($"   Net Reward: {netReward} BTC");
                Console.WriteLine();

                // Distribute rewards based on shares (work contributed)
                foreach (var miner in miners)
                {
                    var sharePercentage = (decimal)miner.SharesSubmitted / stats.TotalShares;
                    var minerReward = netReward * sharePercentage;
                    
                    Console.WriteLine($"   {miner.Name}: {sharePercentage:P2} of work = {minerReward:F6} BTC");
                }
            }

            Console.WriteLine();
            DisplayPoolResults(stats);

            return stats;
        }

        /// <summary>
        /// Displays comprehensive pool mining results and analysis.
        /// </summary>
        private void DisplayPoolResults(PoolStats stats)
        {
            Console.WriteLine("📊 POOL MINING RESULTS:");
            Console.WriteLine("─".PadLeft(50, '─'));
            Console.WriteLine($"Total Miners: {stats.TotalMiners}");
            Console.WriteLine($"Combined Hash Rate: {stats.TotalHashRate:N0} H/s");
            Console.WriteLine($"Total Attempts: {stats.TotalAttempts:N0}");
            Console.WriteLine($"Mining Duration: {stats.TotalMiningTime.TotalSeconds:F2} seconds");
            Console.WriteLine($"Blocks Found: {stats.BlocksFound}");
            Console.WriteLine();

            Console.WriteLine("👥 INDIVIDUAL MINER PERFORMANCE:");
            Console.WriteLine("Miner    | Hash Rate | Attempts | Success | Efficiency");
            Console.WriteLine("---------|-----------|----------|---------|------------");

            foreach (var miner in stats.Miners)
            {
                var efficiency = stats.TotalHashRate > 0 ? (miner.HashRate / stats.TotalHashRate) * 100 : 0;
                var success = miner.FoundBlock ? "✅ BLOCK" : "❌ None";
                
                Console.WriteLine($"{miner.Name,-8} | {miner.HashRate,9:N0} | {miner.SharesSubmitted,8:N0} | {success,-7} | {efficiency,9:F2}%");
            }

            Console.WriteLine();
            Console.WriteLine("🎯 POOL vs INDIVIDUAL ANALYSIS:");
            
            if (stats.BlocksFound > 0)
            {
                Console.WriteLine("✅ POOL ADVANTAGES DEMONSTRATED:");
                Console.WriteLine("   • Consistent payouts based on work contributed");
                Console.WriteLine("   • Reduced variance compared to solo mining");
                Console.WriteLine("   • All miners earn rewards, not just the lucky winner");
                Console.WriteLine("   • Professional management and optimization");
            }
            else
            {
                Console.WriteLine("❌ NO BLOCK FOUND:");
                Console.WriteLine("   • In real pools, miners still earn from other successful rounds");
                Console.WriteLine("   • Pool provides steady income vs. lottery-style solo mining");
                Console.WriteLine("   • Risk is distributed across many miners");
            }

            Console.WriteLine();
            Console.WriteLine("🌐 REAL-WORLD CONTEXT:");
            Console.WriteLine($"   • Major Bitcoin pools control 10-20% of network hash rate");
            Console.WriteLine($"   • Pool fees typically range from 1-4%");
            Console.WriteLine($"   • Thousands of miners participate in major pools");
            Console.WriteLine($"   • Payout methods: PPS, PPLNS, FPPS, etc.");
            Console.WriteLine($"   • Our simulation shows the core cooperative concept");
        }

        /// <summary>
        /// Simulates a mining pool over multiple rounds to show consistency.
        /// This demonstrates why miners prefer pools over solo mining.
        /// </summary>
        /// <param name="rounds">Number of mining rounds to simulate</param>
        /// <param name="difficulty">Mining difficulty for each round</param>
        /// <returns>Aggregate statistics across all rounds</returns>
        public PoolStats SimulateMultipleRounds(int rounds = 5, int difficulty = 3)
        {
            Console.WriteLine("🔄 MULTI-ROUND POOL SIMULATION");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine($"Simulating {rounds} mining rounds at difficulty {difficulty}");
            Console.WriteLine("This shows the steady income advantage of pool mining.");
            Console.WriteLine();

            var aggregateStats = new PoolStats
            {
                TotalMiners = miners.Count,
                Miners = miners.Select(m => new PoolMiner { Name = m.Name }).ToList()
            };

            var roundResults = new List<(int round, bool success, string winner, double hashRate, long attempts)>();

            for (int round = 1; round <= rounds; round++)
            {
                Console.WriteLine($"🎯 ROUND {round}/{rounds}:");
                
                var blockHeader = new BlockHeader
                {
                    Timestamp = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    // Vary the merkle root slightly to simulate different transaction sets
                    MerkleRoot = $"4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afded{round:x4}"
                };

                var roundStats = MineAsPool(blockHeader, difficulty, maxAttempts: 500000);
                
                // Accumulate statistics
                aggregateStats.TotalHashRate += roundStats.TotalHashRate;
                aggregateStats.TotalAttempts += roundStats.TotalAttempts;
                aggregateStats.BlocksFound += roundStats.BlocksFound;
                aggregateStats.TotalMiningTime += roundStats.TotalMiningTime;
                aggregateStats.TotalRewards += roundStats.TotalRewards;

                var winner = roundStats.Miners.FirstOrDefault(m => m.FoundBlock)?.Name ?? "None";
                roundResults.Add((round, roundStats.BlocksFound > 0, winner, roundStats.TotalHashRate, roundStats.TotalAttempts));

                // Accumulate individual miner stats
                for (int i = 0; i < miners.Count; i++)
                {
                    aggregateStats.Miners[i].SharesSubmitted += roundStats.Miners[i].SharesSubmitted;
                    aggregateStats.Miners[i].ValidShares += roundStats.Miners[i].ValidShares;
                    if (roundStats.Miners[i].FoundBlock)
                    {
                        aggregateStats.Miners[i].FoundBlock = true;
                    }
                }

                Console.WriteLine($"Round {round} Result: {(roundStats.BlocksFound > 0 ? $"✅ Block found by {winner}" : "❌ No block")}");
                Console.WriteLine();
            }

            // Display aggregate results
            Console.WriteLine("🏆 AGGREGATE POOL PERFORMANCE:");
            Console.WriteLine("─".PadLeft(50, '─'));
            Console.WriteLine($"Total Rounds: {rounds}");
            Console.WriteLine($"Blocks Found: {aggregateStats.BlocksFound}");
            Console.WriteLine($"Success Rate: {(double)aggregateStats.BlocksFound / rounds:P1}");
            Console.WriteLine($"Average Hash Rate: {aggregateStats.TotalHashRate / rounds:N0} H/s");
            Console.WriteLine($"Total Rewards: {aggregateStats.TotalRewards} BTC");
            Console.WriteLine();

            Console.WriteLine("📈 ROUND-BY-ROUND BREAKDOWN:");
            Console.WriteLine("Round | Result | Winner    | Hash Rate | Attempts");
            Console.WriteLine("------|--------|-----------|-----------|---------");
            
            foreach (var (round, success, winner, hashRate, attempts) in roundResults)
            {
                var result = success ? "✅ BLOCK" : "❌ MISS";
                Console.WriteLine($"  {round,2}  | {result,-6} | {winner,-9} | {hashRate,9:N0} | {attempts,8:N0}");
            }

            Console.WriteLine();
            Console.WriteLine("💡 POOL MINING INSIGHTS:");
            
            if (aggregateStats.BlocksFound > 0)
            {
                Console.WriteLine("✅ Pool mining provides:");
                Console.WriteLine("   • Predictable income even with varying individual luck");
                Console.WriteLine("   • Risk distribution across multiple participants");
                Console.WriteLine("   • Professional mining infrastructure and management");
                Console.WriteLine($"   • In {rounds} rounds, pool found {aggregateStats.BlocksFound} blocks");
            }
            
            Console.WriteLine($"   • Individual miners would have {(100.0 / miners.Count):F1}% chance each round");
            Console.WriteLine($"   • Pool approach provides steadier, more predictable returns");
            Console.WriteLine($"   • Real Bitcoin pools have thousands of participants");

            return aggregateStats;
        }
    }
}
