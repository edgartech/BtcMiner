using System.Diagnostics;

namespace BitcoinMiner
{
    /// <summary>
    /// Simulates Bitcoin network behavior including difficulty adjustments,
    /// hash rate changes, and block time consistency.
    /// 
    /// This demonstrates one of Bitcoin's most important features:
    /// the automatic difficulty adjustment that maintains ~10 minute
    /// block times despite massive changes in mining power.
    /// 
    /// Key concepts demonstrated:
    /// 1. Difficulty adjustment algorithm
    /// 2. Network hash rate fluctuations  
    /// 3. Block time consistency mechanisms
    /// 4. Economic incentives and miner behavior
    /// </summary>
    public class NetworkSimulator
    {
        /// <summary>
        /// Represents the state of the Bitcoin network at a point in time.
        /// </summary>
        public class NetworkState
        {
            public int BlockHeight { get; set; }
            public int CurrentDifficulty { get; set; }
            public double NetworkHashRate { get; set; }
            public TimeSpan AverageBlockTime { get; set; }
            public DateTime LastAdjustmentTime { get; set; }
            public List<TimeSpan> RecentBlockTimes { get; set; } = new List<TimeSpan>();
            public decimal BitcoinPrice { get; set; }
            public int ActiveMiners { get; set; }
        }

        /// <summary>
        /// Represents a network event that can affect mining.
        /// </summary>
        public class NetworkEvent
        {
            public int AtBlock { get; set; }
            public string EventType { get; set; } = "";
            public string Description { get; set; } = "";
            public double HashRateChange { get; set; } // Multiplier
            public decimal PriceChange { get; set; } // Multiplier
        }

        /// <summary>
        /// Configuration parameters for the network simulation.
        /// </summary>
        public class SimulationConfig
        {
            public int TotalBlocks { get; set; } = 50;
            public int DifficultyAdjustmentPeriod { get; set; } = 10; // Shortened for demo
            public TimeSpan TargetBlockTime { get; set; } = TimeSpan.FromMinutes(2); // Shortened for demo
            public double InitialDifficulty { get; set; } = 2.0;
            public double InitialHashRate { get; set; } = 100000.0; // H/s
            public decimal InitialBitcoinPrice { get; set; } = 25000m;
            public List<NetworkEvent> Events { get; set; } = new List<NetworkEvent>();
        }

        /// <summary>
        /// Simulates the Bitcoin network with realistic difficulty adjustments
        /// and varying hash rates over time.
        /// </summary>
        /// <param name="config">Simulation configuration parameters</param>
        /// <returns>Final network state after simulation</returns>
        public NetworkState SimulateNetwork(SimulationConfig config)
        {
            Console.WriteLine("🌐 BITCOIN NETWORK SIMULATION");
            Console.WriteLine("=".PadLeft(60, '='));
            Console.WriteLine($"Simulating {config.TotalBlocks} blocks with dynamic difficulty adjustment");
            Console.WriteLine($"Target block time: {config.TargetBlockTime.TotalMinutes:F1} minutes");
            Console.WriteLine($"Difficulty adjustment every {config.DifficultyAdjustmentPeriod} blocks");
            Console.WriteLine();

            var network = new NetworkState
            {
                BlockHeight = 0,
                CurrentDifficulty = (int)config.InitialDifficulty,
                NetworkHashRate = config.InitialHashRate,
                LastAdjustmentTime = DateTime.UtcNow,
                BitcoinPrice = config.InitialBitcoinPrice,
                ActiveMiners = 10
            };

            var miner = new Miner();
            miner.ProgressReportInterval = 0; // Silent mining for simulation
            var blockTimes = new List<TimeSpan>();
            var difficultyHistory = new List<(int block, int difficulty, double hashRate)>();

            Console.WriteLine("📊 NETWORK EVOLUTION:");
            Console.WriteLine("Block | Difficulty | Hash Rate | Block Time | Event");
            Console.WriteLine("------|------------|-----------|------------|--------");

            for (int block = 1; block <= config.TotalBlocks; block++)
            {
                network.BlockHeight = block;

                // Check for network events
                var currentEvent = config.Events.FirstOrDefault(e => e.AtBlock == block);
                if (currentEvent != null)
                {
                    network.NetworkHashRate *= currentEvent.HashRateChange;
                    network.BitcoinPrice *= currentEvent.PriceChange;
                    
                    // Simulate miner behavior based on profitability
                    if (currentEvent.PriceChange > 1.2m) // Price increase
                    {
                        network.ActiveMiners = (int)(network.ActiveMiners * 1.5);
                        network.NetworkHashRate *= 1.3; // More miners join
                    }
                    else if (currentEvent.PriceChange < 0.8m) // Price decrease
                    {
                        network.ActiveMiners = (int)(network.ActiveMiners * 0.7);
                        network.NetworkHashRate *= 0.8; // Some miners leave
                    }
                }

                // Mine a block with current difficulty
                var blockHeader = new BlockHeader
                {
                    Timestamp = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                };

                var stopwatch = Stopwatch.StartNew();
                var stats = miner.MineBlock(blockHeader, network.CurrentDifficulty, maxAttempts: 10000000);
                stopwatch.Stop();

                var actualBlockTime = stopwatch.Elapsed;
                
                // Adjust block time based on network hash rate
                // Higher hash rate = faster blocks (before difficulty adjusts)
                var networkSpeedFactor = network.NetworkHashRate / config.InitialHashRate;
                var adjustedBlockTime = TimeSpan.FromMilliseconds(actualBlockTime.TotalMilliseconds / Math.Sqrt(networkSpeedFactor));
                
                blockTimes.Add(adjustedBlockTime);
                network.RecentBlockTimes.Add(adjustedBlockTime);

                // Keep only recent block times for averaging
                if (network.RecentBlockTimes.Count > config.DifficultyAdjustmentPeriod)
                    network.RecentBlockTimes.RemoveAt(0);

                // Display current block info
                var eventText = currentEvent?.EventType ?? "";
                Console.WriteLine($" {block,4} | {network.CurrentDifficulty,10} | {network.NetworkHashRate,9:N0} | " +
                                $"{adjustedBlockTime.TotalMinutes,8:F2}m | {eventText}");

                // Difficulty adjustment check
                if (block % config.DifficultyAdjustmentPeriod == 0 && block > 0)
                {
                    var averageBlockTime = TimeSpan.FromMilliseconds(
                        network.RecentBlockTimes.Average(t => t.TotalMilliseconds));
                    
                    network.AverageBlockTime = averageBlockTime;
                    
                    // Bitcoin's difficulty adjustment formula (simplified)
                    var targetTime = config.TargetBlockTime;
                    var timeRatio = targetTime.TotalMilliseconds / averageBlockTime.TotalMilliseconds;
                    var oldDifficulty = network.CurrentDifficulty;
                    
                    // Limit adjustment to prevent wild swings (like real Bitcoin)
                    timeRatio = Math.Max(0.25, Math.Min(4.0, timeRatio));
                    
                    if (timeRatio > 1.1) // Blocks too slow, increase difficulty
                    {
                        network.CurrentDifficulty = Math.Min(8, network.CurrentDifficulty + 1);
                    }
                    else if (timeRatio < 0.9) // Blocks too fast, decrease difficulty  
                    {
                        network.CurrentDifficulty = Math.Max(1, network.CurrentDifficulty - 1);
                    }

                    difficultyHistory.Add((block, network.CurrentDifficulty, network.NetworkHashRate));

                    Console.WriteLine($"      | 📈 DIFFICULTY ADJUSTMENT AT BLOCK {block}");
                    Console.WriteLine($"      | Average block time: {averageBlockTime.TotalMinutes:F2} minutes");
                    Console.WriteLine($"      | Target time: {targetTime.TotalMinutes:F2} minutes");
                    Console.WriteLine($"      | Adjustment ratio: {timeRatio:F2}x");
                    Console.WriteLine($"      | Difficulty: {oldDifficulty} → {network.CurrentDifficulty}");
                    Console.WriteLine($"      |");

                    network.LastAdjustmentTime = DateTime.UtcNow;
                }

                // Add small random delay to simulate real network timing
                Thread.Sleep(10);
            }

            Console.WriteLine();
            DisplayNetworkAnalysis(network, blockTimes, difficultyHistory, config);

            return network;
        }

        /// <summary>
        /// Displays comprehensive analysis of the network simulation results.
        /// </summary>
        private void DisplayNetworkAnalysis(NetworkState finalState, List<TimeSpan> blockTimes, 
                                          List<(int block, int difficulty, double hashRate)> difficultyHistory, 
                                          SimulationConfig config)
        {
            Console.WriteLine("📈 NETWORK SIMULATION ANALYSIS:");
            Console.WriteLine("─".PadLeft(60, '─'));

            var averageBlockTime = TimeSpan.FromMilliseconds(blockTimes.Average(t => t.TotalMilliseconds));
            var blockTimeVariance = blockTimes.Select(t => Math.Pow(t.TotalMinutes - averageBlockTime.TotalMinutes, 2)).Average();
            var blockTimeStdDev = Math.Sqrt(blockTimeVariance);

            Console.WriteLine($"Final Network State:");
            Console.WriteLine($"   Block Height: {finalState.BlockHeight}");
            Console.WriteLine($"   Final Difficulty: {finalState.CurrentDifficulty}");
            Console.WriteLine($"   Final Hash Rate: {finalState.NetworkHashRate:N0} H/s");
            Console.WriteLine($"   Active Miners: {finalState.ActiveMiners}");
            Console.WriteLine($"   Bitcoin Price: ${finalState.BitcoinPrice:N0}");
            Console.WriteLine();

            Console.WriteLine($"Block Time Statistics:");
            Console.WriteLine($"   Target: {config.TargetBlockTime.TotalMinutes:F2} minutes");
            Console.WriteLine($"   Actual Average: {averageBlockTime.TotalMinutes:F2} minutes");
            Console.WriteLine($"   Standard Deviation: {blockTimeStdDev:F2} minutes");
            Console.WriteLine($"   Fastest Block: {blockTimes.Min().TotalMinutes:F2} minutes");
            Console.WriteLine($"   Slowest Block: {blockTimes.Max().TotalMinutes:F2} minutes");
            Console.WriteLine();

            var targetDeviation = Math.Abs(averageBlockTime.TotalMinutes - config.TargetBlockTime.TotalMinutes);
            var deviationPercentage = (targetDeviation / config.TargetBlockTime.TotalMinutes) * 100;

            Console.WriteLine($"Difficulty Adjustment Performance:");
            Console.WriteLine($"   Target Deviation: {targetDeviation:F2} minutes ({deviationPercentage:F1}%)");
            
            if (deviationPercentage < 10)
                Console.WriteLine($"   ✅ Excellent - System maintained target block times");
            else if (deviationPercentage < 25)
                Console.WriteLine($"   🟡 Good - System adapted to hash rate changes");
            else
                Console.WriteLine($"   ❌ Poor - Significant deviation from target");

            Console.WriteLine();

            if (difficultyHistory.Count > 0)
            {
                Console.WriteLine($"Difficulty Adjustment History:");
                Console.WriteLine($"Block | Old Diff | New Diff | Hash Rate | Change");
                Console.WriteLine($"------|----------|----------|-----------|--------");
                
                int previousDifficulty = (int)config.InitialDifficulty;
                foreach (var (block, difficulty, hashRate) in difficultyHistory)
                {
                    var change = difficulty > previousDifficulty ? "↑ UP" : 
                               difficulty < previousDifficulty ? "↓ DOWN" : "→ SAME";
                    Console.WriteLine($" {block,4} | {previousDifficulty,8} | {difficulty,8} | {hashRate,9:N0} | {change}");
                    previousDifficulty = difficulty;
                }
            }

            Console.WriteLine();
            Console.WriteLine("🧠 NETWORK BEHAVIOR INSIGHTS:");
            Console.WriteLine();
            Console.WriteLine("✅ What the simulation demonstrates:");
            Console.WriteLine("   • Automatic difficulty adjustment maintains block times");
            Console.WriteLine("   • Network adapts to hash rate changes over time");
            Console.WriteLine("   • Economic incentives drive miner participation");
            Console.WriteLine("   • System self-regulates without central authority");
            Console.WriteLine();

            Console.WriteLine("🌐 Real Bitcoin Network Context:");
            Console.WriteLine("   • Adjustments happen every 2,016 blocks (~2 weeks)");
            Console.WriteLine("   • Target block time is exactly 10 minutes");
            Console.WriteLine("   • Hash rate has grown 10,000,000x since 2009");
            Console.WriteLine("   • Difficulty has adjusted hundreds of times");
            Console.WriteLine("   • System has maintained 10-minute average for 15+ years");
            Console.WriteLine();

            Console.WriteLine("📊 Why This Matters for Bitcoin Security:");
            Console.WriteLine("   • Predictable block times enable reliable transaction processing");
            Console.WriteLine("   • Difficulty adjustment prevents runaway hash rate effects");
            Console.WriteLine("   • Economic balance maintains network decentralization");
            Console.WriteLine("   • Automatic adjustment removes need for human intervention");
        }

        /// <summary>
        /// Creates a realistic simulation scenario with various network events.
        /// This demonstrates how Bitcoin responds to real-world events.
        /// </summary>
        /// <returns>Pre-configured simulation with realistic events</returns>
        public static SimulationConfig CreateRealisticScenario()
        {
            return new SimulationConfig
            {
                TotalBlocks = 60,
                DifficultyAdjustmentPeriod = 12,
                TargetBlockTime = TimeSpan.FromMinutes(2),
                InitialDifficulty = 2,
                InitialHashRate = 50000,
                InitialBitcoinPrice = 20000m,
                Events = new List<NetworkEvent>
                {
                    new NetworkEvent
                    {
                        AtBlock = 10,
                        EventType = "Bull Market",
                        Description = "Bitcoin price increases dramatically",
                        HashRateChange = 1.5,
                        PriceChange = 2.0m
                    },
                    new NetworkEvent
                    {
                        AtBlock = 25,
                        EventType = "Mining Boom",
                        Description = "New mining facilities come online",
                        HashRateChange = 2.5,
                        PriceChange = 1.0m
                    },
                    new NetworkEvent
                    {
                        AtBlock = 40,
                        EventType = "Market Crash",
                        Description = "Bitcoin price crashes, miners shut down",
                        HashRateChange = 0.4,
                        PriceChange = 0.3m
                    },
                    new NetworkEvent
                    {
                        AtBlock = 55,
                        EventType = "Recovery",
                        Description = "Market recovers, mining resumes",
                        HashRateChange = 1.8,
                        PriceChange = 1.5m
                    }
                }
            };
        }

        /// <summary>
        /// Runs a comprehensive network simulation demonstration.
        /// </summary>
        public static void RunNetworkDemo()
        {
            Console.Clear();
            Console.WriteLine("🌐 BITCOIN NETWORK SIMULATION DEMO");
            Console.WriteLine("=".PadLeft(60, '='));
            Console.WriteLine();
            Console.WriteLine("This simulation demonstrates Bitcoin's most important feature:");
            Console.WriteLine("the automatic difficulty adjustment that maintains consistent");
            Console.WriteLine("block times despite massive changes in mining power.");
            Console.WriteLine();
            Console.WriteLine("The simulation includes realistic events:");
            Console.WriteLine("• Market price changes affecting miner profitability");
            Console.WriteLine("• New mining hardware coming online");  
            Console.WriteLine("• Economic crashes causing miners to shut down");
            Console.WriteLine("• Network recovery and stabilization");
            Console.WriteLine();
            Console.WriteLine("Press any key to start the network simulation...");
            
            if (Console.IsInputRedirected || !Environment.UserInteractive)
            {
                Console.WriteLine("Running in non-interactive mode...");
            }
            else
            {
                Console.ReadKey();
            }

            Console.WriteLine();

            var simulator = new NetworkSimulator();
            var config = CreateRealisticScenario();
            var finalState = simulator.SimulateNetwork(config);

            Console.WriteLine();
            Console.WriteLine("🎓 EDUCATIONAL SUMMARY:");
            Console.WriteLine("This simulation shows why Bitcoin has remained stable");
            Console.WriteLine("for over 15 years despite massive growth in mining power.");
            Console.WriteLine("The automatic difficulty adjustment is one of Satoshi's");
            Console.WriteLine("most brilliant innovations - it makes Bitcoin truly");
            Console.WriteLine("autonomous and self-regulating.");

            if (!Console.IsInputRedirected && Environment.UserInteractive)
            {
                Console.WriteLine("\nPress any key to return to main menu...");
                Console.ReadKey();
            }
        }
    }
}
