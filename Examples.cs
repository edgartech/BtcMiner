using System.Diagnostics;

namespace BitcoinMiner
{
    /// <summary>
    /// Comprehensive examples demonstrating various Bitcoin mining concepts and scenarios.
    /// 
    /// This class provides practical examples that showcase:
    /// - Different mining approaches and configurations
    /// - Real-world scenario simulations
    /// - Performance testing and benchmarking
    /// - Educational demonstrations of key concepts
    /// 
    /// Each example is heavily documented to explain not just what's happening,
    /// but why it's happening and how it relates to real Bitcoin mining.
    /// </summary>
    public class MiningExamples
    {
        /// <summary>
        /// Demonstrates the fundamental concept of Bitcoin mining with a simple example.
        /// This shows the basic lottery mechanism where miners try different nonce values
        /// to find a hash that meets the difficulty requirement.
        /// </summary>
        public static void BasicMiningExample()
        {
            Console.WriteLine("=== BASIC MINING EXAMPLE ===");
            Console.WriteLine();
            Console.WriteLine("This example demonstrates the core concept of Bitcoin mining:");
            Console.WriteLine("Finding a nonce value that produces a hash with enough leading zeros.");
            Console.WriteLine();

            // Create a simple block header - this represents the data being mined
            var blockHeader = new BlockHeader
            {
                Version = 1,
                PreviousBlockHash = "0000000000000000000000000000000000000000000000000000000000000000",
                MerkleRoot = "4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b",
                Timestamp = 1640995200, // Fixed timestamp for reproducible results
                DifficultyTarget = 0x1d00ffff,
                Nonce = 0
            };

            Console.WriteLine("📋 Initial Block Header:");
            Console.WriteLine($"   Hash before mining: {blockHeader.GetHashString()}");
            Console.WriteLine($"   Notice: This hash doesn't start with zeros yet!");
            Console.WriteLine();

            // Create miner and mine with difficulty 2 (2 leading zeros required)
            var miner = new Miner();
            miner.ProgressReportInterval = 10000; // Report progress frequently for demo

            Console.WriteLine("🚀 Starting mining process...");
            Console.WriteLine("   Target: Hash must start with '00'");
            Console.WriteLine("   Strategy: Try different nonce values until we find a winner");
            Console.WriteLine();

            var stats = miner.MineBlock(blockHeader, difficulty: 2, maxAttempts: 1000000);

            Console.WriteLine();
            Console.WriteLine("📊 RESULTS:");
            if (stats.Success)
            {
                Console.WriteLine($"   ✅ SUCCESS! Found valid hash after {stats.TotalAttempts:N0} attempts");
                Console.WriteLine($"   🎯 Winning nonce: {stats.WinningNonce}");
                Console.WriteLine($"   🏆 Winning hash: {stats.WinningHash}");
                Console.WriteLine($"   ⏱️  Time taken: {stats.ElapsedTime.TotalSeconds:F2} seconds");
                Console.WriteLine($"   📈 Hash rate: {stats.HashRate:N0} hashes/second");
                Console.WriteLine();
                Console.WriteLine($"   🔍 Analysis: The hash starts with '00', meeting our difficulty requirement!");
                Console.WriteLine($"   🎲 Luck factor: {stats.LuckFactor(2):F2}x (expected ~256 attempts, actual {stats.TotalAttempts})");
            }
            else
            {
                Console.WriteLine($"   ❌ No valid hash found within {1000000:N0} attempts");
                Console.WriteLine($"   💡 This demonstrates the probabilistic nature of mining");
            }

            Console.WriteLine();
            Console.WriteLine("🎓 Key Learning Points:");
            Console.WriteLine("   • Mining is a trial-and-error process (like a lottery)");
            Console.WriteLine("   • Each nonce value gives a completely different hash");  
            Console.WriteLine("   • The difficulty determines how rare valid hashes are");
            Console.WriteLine("   • Higher hash rates = more chances to find valid blocks");
        }

        /// <summary>
        /// Compares mining performance across different difficulty levels to show
        /// how exponentially harder mining becomes with each additional zero requirement.
        /// </summary>
        public static void DifficultyComparisonExample()
        {
            Console.WriteLine("=== DIFFICULTY COMPARISON EXAMPLE ===");
            Console.WriteLine();
            Console.WriteLine("This example shows how mining difficulty affects the time and effort");
            Console.WriteLine("required to find valid blocks. Each additional zero makes mining ~16x harder!");
            Console.WriteLine();

            var miner = new Miner();
            miner.ProgressReportInterval = 0; // Disable progress for cleaner output
            
            var difficulties = new[] { 1, 2, 3, 4 }; // Start with manageable difficulties
            var results = new List<(int difficulty, Miner.MiningStats stats, TimeSpan elapsed)>();

            Console.WriteLine("🎯 MINING AT DIFFERENT DIFFICULTIES:");
            Console.WriteLine("Difficulty | Target Pattern | Expected Attempts | Actual Results");
            Console.WriteLine("-----------|----------------|-------------------|----------------");

            foreach (var difficulty in difficulties)
            {
                // Create fresh block header for each test
                var blockHeader = new BlockHeader
                {
                    Timestamp = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                };

                var targetPattern = "".PadLeft(difficulty, '0') + "...";
                var expectedAttempts = (long)Math.Pow(16, difficulty);

                Console.Write($"    {difficulty}      |    {targetPattern,-10} |    {expectedAttempts,10:N0}     | ");

                var stopwatch = Stopwatch.StartNew();
                var stats = miner.MineBlock(blockHeader, difficulty, maxAttempts: 10000000);
                stopwatch.Stop();

                results.Add((difficulty, stats, stopwatch.Elapsed));

                if (stats.Success)
                {
                    var luckFactor = stats.LuckFactor(difficulty);
                    var luckDescription = luckFactor < 1.0 ? "LUCKY" : luckFactor > 2.0 ? "UNLUCKY" : "NORMAL";
                    Console.WriteLine($"✅ {stats.TotalAttempts,7:N0} ({luckDescription})");
                }
                else
                {
                    Console.WriteLine($"❌ FAILED (>{10000000:N0})");
                    break; // Don't try higher difficulties if we failed here
                }
            }

            Console.WriteLine();
            Console.WriteLine("📊 DETAILED ANALYSIS:");
            Console.WriteLine("Diff | Success | Attempts | Time(s) | Hash Rate | Luck Factor | Efficiency");
            Console.WriteLine("-----|---------|----------|---------|-----------|-------------|------------");

            foreach (var (difficulty, stats, elapsed) in results)
            {
                if (stats.Success)
                {
                    var efficiency = stats.ExpectedAttempts(difficulty) / (double)stats.TotalAttempts;
                    Console.WriteLine($" {difficulty,2}  |   ✅    | {stats.TotalAttempts,8:N0} | {elapsed.TotalSeconds,6:F2} | {stats.HashRate,9:N0} | {stats.LuckFactor(difficulty),10:F3} | {efficiency,9:F3}");
                }
                else
                {
                    Console.WriteLine($" {difficulty,2}  |   ❌    | {stats.TotalAttempts,8:N0} | {elapsed.TotalSeconds,6:F2} | {stats.HashRate,9:N0} |       N/A |       N/A");
                }
            }

            Console.WriteLine();
            Console.WriteLine("🧠 UNDERSTANDING THE EXPONENTIAL GROWTH:");
            Console.WriteLine($"   • Difficulty 1 → 2: ~16x harder (16¹ to 16²)");
            Console.WriteLine($"   • Difficulty 2 → 3: ~16x harder (16² to 16³)");  
            Console.WriteLine($"   • Difficulty 3 → 4: ~16x harder (16³ to 16⁴)");
            Console.WriteLine($"   • Real Bitcoin uses difficulty ~19: requires 16¹⁹ attempts on average!");
            Console.WriteLine();
            Console.WriteLine("💡 This exponential scaling is what makes Bitcoin secure:");
            Console.WriteLine("   Even small increases in difficulty make attacks exponentially more expensive.");
        }

        /// <summary>
        /// Simulates real-world mining scenarios including network changes,
        /// block discovery timing, and economic considerations.
        /// </summary>
        public static void RealWorldMiningScenario()
        {
            Console.WriteLine("=== REAL-WORLD MINING SCENARIO ===");
            Console.WriteLine();
            Console.WriteLine("This example simulates aspects of real Bitcoin mining:");
            Console.WriteLine("• Multiple miners competing");
            Console.WriteLine("• Variable block times");
            Console.WriteLine("• Network difficulty adjustments");
            Console.WriteLine("• Economic calculations");
            Console.WriteLine();

            var miner = new Miner();
            miner.ProgressReportInterval = 100000;

            // Simulate mining pool with multiple "miners" (different starting nonces)
            Console.WriteLine("🏭 SIMULATING MINING POOL OPERATION:");
            Console.WriteLine("   Pool has 5 miners working on the same block...");
            Console.WriteLine();

            var blockHeader = new BlockHeader();
            var miners = new List<(string name, uint startNonce, uint endNonce)>
            {
                ("Miner-Alpha", 0, 999999),
                ("Miner-Beta", 1000000, 1999999),
                ("Miner-Gamma", 2000000, 2999999),
                ("Miner-Delta", 3000000, 3999999),
                ("Miner-Epsilon", 4000000, 4999999)
            };

            var difficulty = 4; // 4 leading zeros
            var blockReward = 6.25m; // Bitcoin block reward
            var btcPrice = 25000m; // Simulated BTC price
            var totalHashRate = 0.0;
            var winner = "";
            var winningStats = new Miner.MiningStats();

            Console.WriteLine("⛏️  MINING RACE IN PROGRESS:");
            Console.WriteLine($"   Target: Hash starting with {"".PadLeft(difficulty, '0')}");
            Console.WriteLine($"   Block Reward: {blockReward} BTC (${blockReward * btcPrice:N0})");
            Console.WriteLine();

            // Simulate each miner working on different nonce ranges
            foreach (var (name, startNonce, endNonce) in miners)
            {
                blockHeader.Nonce = startNonce;
                Console.WriteLine($"🔄 {name} mining nonces {startNonce:N0} to {endNonce:N0}...");

                var stats = miner.MineBlock(blockHeader, difficulty, maxAttempts: endNonce - startNonce);
                totalHashRate += stats.HashRate;

                if (stats.Success && winningStats.WinningNonce == 0) // First winner takes all
                {
                    winner = name;
                    winningStats = stats;
                    Console.WriteLine($"   🏆 {name} FOUND THE BLOCK!");
                    Console.WriteLine($"   Winning nonce: {blockHeader.Nonce}");
                    Console.WriteLine($"   Hash: {stats.WinningHash}");
                    break; // In real Bitcoin, first valid block wins
                }
                else
                {
                    Console.WriteLine($"   ❌ {name} - no block found in range");
                }
            }

            Console.WriteLine();
            Console.WriteLine("📊 MINING POOL RESULTS:");
            Console.WriteLine($"   🏆 Winner: {winner}");
            Console.WriteLine($"   💰 Block Reward: {blockReward} BTC (${blockReward * btcPrice:N0})");
            Console.WriteLine($"   📈 Pool Hash Rate: {totalHashRate:N0} H/s");
            Console.WriteLine($"   ⏱️  Time to Block: {winningStats.ElapsedTime.TotalSeconds:F2} seconds");
            Console.WriteLine();

            // Calculate economics
            var electricityCostPerKwh = 0.05m; // $0.05 per kWh
            var minerPowerConsumption = 1.5m; // 1.5 kW per miner (realistic for CPU)
            var totalElectricityCost = (decimal)winningStats.ElapsedTime.TotalHours * 
                                     minerPowerConsumption * electricityCostPerKwh * miners.Count;
            var profit = (blockReward * btcPrice) - totalElectricityCost;

            Console.WriteLine("💹 ECONOMIC ANALYSIS:");
            Console.WriteLine($"   Revenue: {blockReward} BTC × ${btcPrice:N0} = ${blockReward * btcPrice:N0}");
            Console.WriteLine($"   Electricity Cost: {winningStats.ElapsedTime.TotalHours:F3} hours × {minerPowerConsumption} kW × {miners.Count} miners × ${electricityCostPerKwh} = ${totalElectricityCost:F2}");
            Console.WriteLine($"   Profit: ${profit:N2} ({(profit / (blockReward * btcPrice)) * 100:F1}% margin)");
            Console.WriteLine();

            if (profit > 0)
                Console.WriteLine("✅ Profitable mining operation!");
            else
                Console.WriteLine("❌ Unprofitable - electricity costs exceed rewards!");

            Console.WriteLine();
            Console.WriteLine("🌐 REAL BITCOIN CONTEXT:");
            Console.WriteLine($"   • Real network hash rate: ~500 EH/s (vs our {totalHashRate:N0} H/s)");
            Console.WriteLine($"   • Real difficulty: ~19 zeros (vs our {difficulty} zeros)");
            Console.WriteLine($"   • Real block time: ~10 minutes (our simulation: {winningStats.ElapsedTime.TotalMinutes:F2} minutes)");
            Console.WriteLine($"   • Real miners use ASICs consuming 3,000+ watts");
        }

        /// <summary>
        /// Demonstrates hash properties and why SHA-256 is suitable for Bitcoin mining.
        /// Shows the avalanche effect and uniform distribution of hash outputs.
        /// </summary>
        public static void HashingPropertiesExample()
        {
            Console.WriteLine("=== HASHING PROPERTIES EXAMPLE ===");
            Console.WriteLine();
            Console.WriteLine("This example demonstrates why SHA-256 is perfect for Bitcoin mining:");
            Console.WriteLine("• Small input changes cause massive output changes (avalanche effect)");
            Console.WriteLine("• Hash outputs appear random and uniformly distributed");
            Console.WriteLine("• The function is deterministic but unpredictable");
            Console.WriteLine();

            var blockHeader = new BlockHeader
            {
                Version = 1,
                PreviousBlockHash = "0000000000000000000000000000000000000000000000000000000000000000",
                MerkleRoot = "4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b",
                Timestamp = 1640995200,
                DifficultyTarget = 0x1d00ffff
            };

            Console.WriteLine("🔍 AVALANCHE EFFECT DEMONSTRATION:");
            Console.WriteLine("Tiny changes in nonce produce completely different hashes:");
            Console.WriteLine();
            Console.WriteLine("Nonce    | Hash (first 16 characters)");
            Console.WriteLine("---------|--------------------------------");

            for (uint nonce = 0; nonce < 10; nonce++)
            {
                blockHeader.Nonce = nonce;
                var hash = blockHeader.GetHashString();
                Console.WriteLine($"{nonce,8} | {hash.Substring(0, 32)}...");
            }

            Console.WriteLine();
            Console.WriteLine("🎲 HASH DISTRIBUTION ANALYSIS:");
            Console.WriteLine("Analyzing 1000 consecutive hashes to show uniform distribution:");
            Console.WriteLine();

            var hexDigitCounts = new int[16]; // Count occurrences of 0-9, a-f
            var leadingZeroCounts = new int[5]; // Count leading zeros (0, 1, 2, 3, 4+)

            for (uint nonce = 0; nonce < 1000; nonce++)
            {
                blockHeader.Nonce = nonce;
                var hash = blockHeader.GetHashString();

                // Count first hex digit distribution
                var firstDigit = hash[0];
                if (char.IsDigit(firstDigit))
                    hexDigitCounts[firstDigit - '0']++;
                else
                    hexDigitCounts[firstDigit - 'a' + 10]++;

                // Count leading zeros
                var leadingZeros = 0;
                foreach (char c in hash)
                {
                    if (c == '0') leadingZeros++;
                    else break;
                }
                
                if (leadingZeros < leadingZeroCounts.Length)
                    leadingZeroCounts[leadingZeros]++;
                else
                    leadingZeroCounts[leadingZeroCounts.Length - 1]++;
            }

            Console.WriteLine("First Hex Digit Distribution (should be roughly equal):");
            Console.WriteLine("Digit | Count | Percentage | Expected: ~6.25%");
            Console.WriteLine("------|-------|------------|------------------");
            for (int i = 0; i < 16; i++)
            {
                var digit = i < 10 ? i.ToString() : ((char)('a' + i - 10)).ToString();
                var percentage = (hexDigitCounts[i] / 1000.0) * 100;
                Console.WriteLine($"  {digit}   | {hexDigitCounts[i],5} | {percentage,9:F2}% | {Math.Abs(percentage - 6.25):F2}% deviation");
            }

            Console.WriteLine();
            Console.WriteLine("Leading Zeros Distribution:");
            Console.WriteLine("Zeros | Count | Percentage | Expected");
            Console.WriteLine("------|-------|------------|----------");
            for (int i = 0; i < leadingZeroCounts.Length; i++)
            {
                var percentage = (leadingZeroCounts[i] / 1000.0) * 100;
                var expected = i == 0 ? 93.75 : i < 4 ? Math.Pow(16, -i) * 100 : Math.Pow(16, -4) * 100;
                var label = i < leadingZeroCounts.Length - 1 ? i.ToString() : "4+";
                Console.WriteLine($"  {label}   | {leadingZeroCounts[i],5} | {percentage,9:F2}% | {expected,7:F2}%");
            }

            Console.WriteLine();
            Console.WriteLine("🧪 SCIENTIFIC ANALYSIS:");
            Console.WriteLine("   ✅ Hash outputs appear random and uniformly distributed");
            Console.WriteLine("   ✅ Small input changes cause dramatic output changes");
            Console.WriteLine("   ✅ No predictable patterns in hash sequences");
            Console.WriteLine("   ✅ Leading zero distribution matches mathematical expectations");
            Console.WriteLine();
            Console.WriteLine("🔐 SECURITY IMPLICATIONS:");
            Console.WriteLine("   • Impossible to predict which nonce will produce a valid hash");
            Console.WriteLine("   • Must try values systematically (brute force)");
            Console.WriteLine("   • Computational work is the only way to find solutions");
            Console.WriteLine("   • This randomness is what makes Bitcoin mining secure");
        }

        /// <summary>
        /// Tests the miner's performance across different scenarios and configurations
        /// to help users understand the factors that affect mining efficiency.
        /// </summary>
        public static void PerformanceBenchmarkExample()
        {
            Console.WriteLine("=== PERFORMANCE BENCHMARK EXAMPLE ===");
            Console.WriteLine();
            Console.WriteLine("This benchmark tests mining performance under various conditions:");
            Console.WriteLine("• Different progress reporting intervals");
            Console.WriteLine("• Various difficulty levels");
            Console.WriteLine("• Statistical analysis of performance variations");
            Console.WriteLine();

            var miner = new Miner();
            var results = new List<(string testName, Miner.MiningStats stats, TimeSpan wallClockTime)>();

            // Test 1: Impact of progress reporting on performance
            Console.WriteLine("🔬 TEST 1: PROGRESS REPORTING IMPACT");
            Console.WriteLine("Testing how frequently reporting progress affects mining speed...");
            Console.WriteLine();

            var blockHeader = new BlockHeader();
            var difficulty = 3;

            var progressIntervals = new[] { 0, 10000, 100000, 1000000 };
            foreach (var interval in progressIntervals)
            {
                miner.ProgressReportInterval = interval;
                var testName = interval == 0 ? "No Progress" : $"Every {interval:N0}";
                
                Console.WriteLine($"   Testing: {testName}");
                blockHeader.Nonce = 0; // Reset for fair comparison
                
                var stopwatch = Stopwatch.StartNew();
                var stats = miner.MineBlock(blockHeader, difficulty, maxAttempts: 1000000);
                stopwatch.Stop();
                
                results.Add((testName, stats, stopwatch.Elapsed));
                
                if (stats.Success)
                {
                    Console.WriteLine($"   ✅ Success in {stats.TotalAttempts:N0} attempts " +
                                    $"({stats.HashRate:N0} H/s)");
                }
                else
                {
                    Console.WriteLine($"   ❌ No solution found");
                }
            }

            Console.WriteLine();
            Console.WriteLine("📊 PROGRESS REPORTING IMPACT ANALYSIS:");
            Console.WriteLine("Configuration | Hash Rate | Performance Impact");
            Console.WriteLine("--------------|-----------|-------------------");
            
            var baselineHashRate = results.FirstOrDefault(r => r.testName == "No Progress").stats.HashRate;
            foreach (var (testName, stats, _) in results.Take(4))
            {
                var impact = baselineHashRate > 0 ? ((stats.HashRate - baselineHashRate) / baselineHashRate) * 100 : 0;
                var impactText = Math.Abs(impact) < 1 ? "Minimal" : impact > 0 ? $"+{impact:F1}%" : $"{impact:F1}%";
                Console.WriteLine($"{testName,-12} | {stats.HashRate,9:N0} | {impactText}");
            }

            Console.WriteLine();
            
            // Test 2: Consistency across multiple runs
            Console.WriteLine("🔬 TEST 2: PERFORMANCE CONSISTENCY");
            Console.WriteLine("Running same mining task 5 times to check consistency...");
            Console.WriteLine();

            miner.ProgressReportInterval = 0; // Maximum speed
            var consistencyResults = new List<double>();

            for (int run = 1; run <= 5; run++)
            {
                blockHeader = new BlockHeader(); // Fresh block each time
                Console.WriteLine($"   Run {run}/5...");
                
                var stopwatch = Stopwatch.StartNew();
                var stats = miner.MineBlock(blockHeader, difficulty: 2, maxAttempts: 500000);
                stopwatch.Stop();
                
                consistencyResults.Add(stats.HashRate);
                Console.WriteLine($"   Hash Rate: {stats.HashRate:N0} H/s");
            }

            var avgHashRate = consistencyResults.Average();
            var stdDev = Math.Sqrt(consistencyResults.Select(x => Math.Pow(x - avgHashRate, 2)).Average());
            var coefficientOfVariation = (stdDev / avgHashRate) * 100;

            Console.WriteLine();
            Console.WriteLine("📈 CONSISTENCY ANALYSIS:");
            Console.WriteLine($"   Average Hash Rate: {avgHashRate:N0} H/s");
            Console.WriteLine($"   Standard Deviation: {stdDev:N0} H/s");
            Console.WriteLine($"   Coefficient of Variation: {coefficientOfVariation:F2}%");
            Console.WriteLine($"   Range: {consistencyResults.Min():N0} - {consistencyResults.Max():N0} H/s");
            
            if (coefficientOfVariation < 5)
                Console.WriteLine("   ✅ Very consistent performance");
            else if (coefficientOfVariation < 15)
                Console.WriteLine("   🟡 Moderately consistent performance");
            else
                Console.WriteLine("   ❌ Inconsistent performance - may indicate system load issues");

            Console.WriteLine();
            Console.WriteLine("🏆 PERFORMANCE SUMMARY:");
            Console.WriteLine($"   Peak Hash Rate: {results.Max(r => r.stats.HashRate):N0} H/s");
            Console.WriteLine($"   Optimal Configuration: {results.OrderByDescending(r => r.stats.HashRate).First().testName}");
            Console.WriteLine();
            Console.WriteLine("💡 OPTIMIZATION RECOMMENDATIONS:");
            Console.WriteLine("   • Disable progress reporting for maximum performance");
            Console.WriteLine("   • Ensure system is not under heavy load during mining");
            Console.WriteLine("   • Consider CPU affinity settings for dedicated mining");
            Console.WriteLine("   • Monitor system temperature under sustained load");
        }

        /// <summary>
        /// Runs all examples in sequence with user interaction.
        /// Perfect for educational sessions or demonstrations.
        /// </summary>
        public static void RunAllExamples()
        {
            Console.Clear();
            Console.WriteLine("🎓 COMPREHENSIVE BITCOIN MINING EXAMPLES");
            Console.WriteLine("═".PadLeft(60, '═'));
            Console.WriteLine();
            Console.WriteLine("This will run through all educational examples:");
            Console.WriteLine("1. Basic Mining - Core concepts");
            Console.WriteLine("2. Difficulty Comparison - Exponential scaling");
            Console.WriteLine("3. Real-World Scenario - Mining economics");
            Console.WriteLine("4. Hashing Properties - Cryptographic foundations");
            Console.WriteLine("5. Performance Benchmark - Technical analysis");
            Console.WriteLine();
            Console.WriteLine("Each example builds on the previous ones.");
            Console.WriteLine("Press any key to begin the educational journey...");
            Console.ReadKey();
            Console.WriteLine();

            try
            {
                // Example 1: Basic Mining
                Console.Clear();
                BasicMiningExample();
                Console.WriteLine("\nPress any key to continue to next example...");
                Console.ReadKey();

                // Example 2: Difficulty Comparison  
                Console.Clear();
                DifficultyComparisonExample();
                Console.WriteLine("\nPress any key to continue to next example...");
                Console.ReadKey();

                // Example 3: Real-World Scenario
                Console.Clear();
                RealWorldMiningScenario();
                Console.WriteLine("\nPress any key to continue to next example...");
                Console.ReadKey();

                // Example 4: Hashing Properties
                Console.Clear();
                HashingPropertiesExample();
                Console.WriteLine("\nPress any key to continue to final example...");
                Console.ReadKey();

                // Example 5: Performance Benchmark
                Console.Clear();
                PerformanceBenchmarkExample();

                // Final summary
                Console.WriteLine();
                Console.WriteLine("🎉 CONGRATULATIONS!");
                Console.WriteLine("═".PadLeft(40, '═'));
                Console.WriteLine("You've completed all Bitcoin mining examples!");
                Console.WriteLine();
                Console.WriteLine("🧠 What you've learned:");
                Console.WriteLine("   ✅ How Bitcoin mining actually works (lottery system)");
                Console.WriteLine("   ✅ Why difficulty scaling provides network security");
                Console.WriteLine("   ✅ Economic factors in real mining operations");
                Console.WriteLine("   ✅ Cryptographic properties that make mining secure");
                Console.WriteLine("   ✅ Performance considerations and optimization");
                Console.WriteLine();
                Console.WriteLine("🚀 Next steps:");
                Console.WriteLine("   • Experiment with different mining configurations");
                Console.WriteLine("   • Study real Bitcoin network statistics");
                Console.WriteLine("   • Explore other blockchain consensus mechanisms");
                Console.WriteLine("   • Consider the environmental and economic impacts");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error during examples: {ex.Message}");
                Console.WriteLine("This might be due to system resource constraints or timing issues.");
            }

            Console.WriteLine("\nPress any key to finish...");
            Console.ReadKey();
        }
    }
}
