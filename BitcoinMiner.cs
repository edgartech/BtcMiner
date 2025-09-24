using System.Diagnostics;

namespace BitcoinMiner
{
    /// <summary>
    /// A comprehensive Bitcoin mining implementation for educational purposes.
    /// 
    /// This class demonstrates the core concepts of Bitcoin mining:
    /// 1. Proof of Work: Finding a hash that meets a difficulty requirement
    /// 2. Nonce Iteration: Trying different nonce values until success
    /// 3. Hash Rate Calculation: Measuring mining performance
    /// 4. Mining Statistics: Tracking attempts, time, and success rates
    /// 
    /// Bitcoin mining is essentially a computational lottery where miners compete
    /// to find a hash that meets the current network difficulty. The miner who
    /// finds a valid hash first gets to add the block to the blockchain and
    /// receives the block reward plus transaction fees.
    /// 
    /// The security of Bitcoin comes from the immense computational work required
    /// to find valid hashes, making it extremely expensive to attack the network.
    /// </summary>
    public class Miner
    {
        /// <summary>
        /// Statistics tracking for mining operations.
        /// These help us understand mining performance and the probabilistic
        /// nature of the proof-of-work system.
        /// </summary>
        public class MiningStats
        {
            /// <summary>Total number of hash attempts made during mining</summary>
            public long TotalAttempts { get; set; }
            
            /// <summary>Time elapsed during mining operation</summary>
            public TimeSpan ElapsedTime { get; set; }
            
            /// <summary>Whether a valid block was found</summary>
            public bool Success { get; set; }
            
            /// <summary>The winning nonce value (if successful)</summary>
            public uint WinningNonce { get; set; }
            
            /// <summary>The final hash that met the difficulty</summary>
            public string WinningHash { get; set; } = "";
            
            /// <summary>
            /// Hash rate in hashes per second.
            /// This is a key metric in Bitcoin mining - higher hash rates
            /// mean more chances to find a valid block per unit time.
            /// </summary>
            public double HashRate => TotalAttempts / ElapsedTime.TotalSeconds;
            
            /// <summary>
            /// Expected number of attempts based on difficulty.
            /// For a difficulty requiring N leading zeros, the expected
            /// number of attempts is approximately 16^N (since each hex
            /// digit can be 0-F, and we need N zeros).
            /// </summary>
            public long ExpectedAttempts(int difficulty) => (long)Math.Pow(16, difficulty);
            
            /// <summary>
            /// Luck factor: how our actual attempts compared to expected.
            /// Values < 1.0 indicate good luck (found block faster than expected)
            /// Values > 1.0 indicate bad luck (took longer than expected)
            /// </summary>
            public double LuckFactor(int difficulty) => 
                (double)TotalAttempts / ExpectedAttempts(difficulty);
        }

        /// <summary>
        /// Event handler for mining progress updates.
        /// This allows external code to monitor mining progress in real-time.
        /// </summary>
        public event Action<long, double, string>? ProgressUpdate;

        /// <summary>
        /// How often to report progress (every N hash attempts).
        /// Set to 0 to disable progress reporting for maximum speed.
        /// </summary>
        public long ProgressReportInterval { get; set; } = 100000;

        /// <summary>
        /// Mines a block by finding a nonce that produces a hash meeting the difficulty requirement.
        /// 
        /// This is the core of Bitcoin mining. The algorithm is:
        /// 1. Start with nonce = 0
        /// 2. Compute hash of block header with current nonce
        /// 3. Check if hash meets difficulty (starts with enough zeros)
        /// 4. If yes: success! If no: increment nonce and try again
        /// 5. Repeat until success or all nonces exhausted
        /// 
        /// The difficulty determines how rare valid hashes are. Each additional
        /// zero in the requirement makes valid hashes 16 times rarer on average.
        /// 
        /// Real Bitcoin miners use specialized hardware (ASICs) to compute
        /// billions of hashes per second, but the fundamental algorithm is
        /// exactly the same as implemented here.
        /// </summary>
        /// <param name="blockHeader">The block header to mine</param>
        /// <param name="difficulty">Required number of leading zeros in hash</param>
        /// <param name="maxAttempts">Maximum nonce values to try (0 = try all)</param>
        /// <returns>Mining statistics including success/failure and performance metrics</returns>
        public MiningStats MineBlock(BlockHeader blockHeader, int difficulty, uint maxAttempts = 0)
        {
            // Validate inputs
            if (difficulty < 1)
                throw new ArgumentException("Difficulty must be at least 1", nameof(difficulty));
            
            if (difficulty > 16)
                throw new ArgumentException("Difficulty too high for practical mining", nameof(difficulty));

            var stats = new MiningStats();
            var stopwatch = Stopwatch.StartNew();
            
            Console.WriteLine($"🚀 Starting Bitcoin mining operation...");
            Console.WriteLine($"📊 Difficulty: {difficulty} leading zeros required");
            Console.WriteLine($"🎯 Target pattern: {"".PadLeft(difficulty, '0')}...");
            Console.WriteLine($"📈 Expected attempts: ~{stats.ExpectedAttempts(difficulty):N0}");
            Console.WriteLine($"⏱️  Progress will be reported every {ProgressReportInterval:N0} attempts");
            Console.WriteLine();

            // Reset nonce to start from beginning
            blockHeader.Nonce = 0;
            uint maxNonce = maxAttempts > 0 ? maxAttempts : uint.MaxValue;

            try
            {
                // Main mining loop - this is where the "lottery" happens
                for (uint nonce = 0; nonce <= maxNonce; nonce++)
                {
                    // Set the current nonce value in the block header
                    blockHeader.Nonce = nonce;
                    
                    // Increment our attempt counter
                    stats.TotalAttempts++;
                    
                    // Check if current hash meets the difficulty requirement
                    if (blockHeader.MeetsDifficulty(difficulty))
                    {
                        // 🎉 We found a winning hash!
                        stats.Success = true;
                        stats.WinningNonce = nonce;
                        stats.WinningHash = blockHeader.GetHashString();
                        break;
                    }
                    
                    // Report progress periodically to show we're working
                    if (ProgressReportInterval > 0 && 
                        stats.TotalAttempts % ProgressReportInterval == 0)
                    {
                        var currentHashRate = stats.TotalAttempts / stopwatch.Elapsed.TotalSeconds;
                        var currentHash = blockHeader.GetHashString();
                        
                        Console.WriteLine($"⛏️  Attempt {stats.TotalAttempts:N0} | " +
                                        $"Hash Rate: {currentHashRate:N0} H/s | " +
                                        $"Current Hash: {currentHash}");
                        
                        // Notify any subscribers about our progress
                        ProgressUpdate?.Invoke(stats.TotalAttempts, currentHashRate, currentHash);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Mining error: {ex.Message}");
                throw;
            }
            finally
            {
                stopwatch.Stop();
                stats.ElapsedTime = stopwatch.Elapsed;
            }

            return stats;
        }

        /// <summary>
        /// Runs a comprehensive mining demonstration with detailed explanations.
        /// 
        /// This method showcases various aspects of Bitcoin mining:
        /// - Different difficulty levels and their impact
        /// - Performance metrics and statistics
        /// - The probabilistic nature of proof-of-work
        /// - Real-world mining considerations
        /// </summary>
        public void RunMiningDemo()
        {
            Console.WriteLine("=".PadLeft(80, '='));
            Console.WriteLine("🏗️  EDUCATIONAL BITCOIN MINER - COMPREHENSIVE DEMONSTRATION");
            Console.WriteLine("=".PadLeft(80, '='));
            Console.WriteLine();
            
            Console.WriteLine("📚 UNDERSTANDING BITCOIN MINING");
            Console.WriteLine("Bitcoin mining is the process of adding new blocks to the blockchain.");
            Console.WriteLine("Miners compete to find a 'nonce' value that, when combined with the");
            Console.WriteLine("block data, produces a hash meeting the current difficulty requirement.");
            Console.WriteLine();
            
            Console.WriteLine("🔒 WHY THIS WORKS FOR SECURITY:");
            Console.WriteLine("• The hash function (SHA-256) is one-way - you can't reverse it");
            Console.WriteLine("• Finding a valid hash requires trying many random nonce values");
            Console.WriteLine("• The computational work required makes attacks extremely expensive");
            Console.WriteLine("• The network adjusts difficulty to maintain ~10 minute block times");
            Console.WriteLine();

            // Demonstrate mining at different difficulty levels
            var difficulties = new[] { 1, 2, 3, 4 }; // Start with easier difficulties for demo

            foreach (var difficulty in difficulties)
            {
                Console.WriteLine("─".PadLeft(80, '─'));
                Console.WriteLine($"🎯 MINING DEMONSTRATION - DIFFICULTY {difficulty}");
                Console.WriteLine("─".PadLeft(80, '─'));
                
                // Create a fresh block header for this demonstration
                var blockHeader = new BlockHeader
                {
                    Version = 1,
                    PreviousBlockHash = "0000000000000000000000000000000000000000000000000000000000000000",
                    MerkleRoot = "4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b",
                    Timestamp = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    DifficultyTarget = 0x1d00ffff
                };

                Console.WriteLine("📋 Block Header Details:");
                Console.WriteLine(blockHeader);
                Console.WriteLine();

                // Attempt to mine this block
                var stats = MineBlock(blockHeader, difficulty, maxAttempts: 10000000); // Limit attempts for demo

                // Display comprehensive results
                DisplayMiningResults(stats, difficulty);
                
                Console.WriteLine();
                
                // Don't attempt higher difficulties if we failed at current level
                if (!stats.Success)
                {
                    Console.WriteLine("⚠️  Stopping demo - higher difficulties would take too long!");
                    break;
                }
            }

            Console.WriteLine("=".PadLeft(80, '='));
            Console.WriteLine("🎓 EDUCATIONAL SUMMARY");
            Console.WriteLine("=".PadLeft(80, '='));
            Console.WriteLine();
            
            Console.WriteLine("Key takeaways from this Bitcoin mining demonstration:");
            Console.WriteLine();
            Console.WriteLine("1. 🎲 PROBABILISTIC NATURE:");
            Console.WriteLine("   Mining is like rolling dice - you might get lucky quickly");
            Console.WriteLine("   or it might take much longer than expected.");
            Console.WriteLine();
            
            Console.WriteLine("2. 📈 EXPONENTIAL DIFFICULTY:");
            Console.WriteLine("   Each additional zero requirement makes mining ~16x harder.");
            Console.WriteLine("   Real Bitcoin often requires 19+ leading zeros!");
            Console.WriteLine();
            
            Console.WriteLine("3. ⚡ PERFORMANCE MATTERS:");
            Console.WriteLine("   Higher hash rates = more chances to find blocks.");
            Console.WriteLine("   Real miners use specialized ASIC chips for speed.");
            Console.WriteLine();
            
            Console.WriteLine("4. 🌐 NETWORK EFFECTS:");
            Console.WriteLine("   Bitcoin adjusts difficulty every 2016 blocks (~2 weeks).");
            Console.WriteLine("   This maintains consistent block times as mining power changes.");
            Console.WriteLine();
            
            Console.WriteLine("5. 💰 ECONOMIC INCENTIVES:");
            Console.WriteLine("   Miners earn block rewards + transaction fees.");
            Console.WriteLine("   Mining costs (electricity, hardware) must be less than rewards.");
        }

        /// <summary>
        /// Displays comprehensive mining results with detailed analysis.
        /// This helps users understand what happened during the mining operation
        /// and provides insights into the proof-of-work process.
        /// </summary>
        /// <param name="stats">Mining statistics to display</param>
        /// <param name="difficulty">The difficulty level that was attempted</param>
        private void DisplayMiningResults(MiningStats stats, int difficulty)
        {
            Console.WriteLine("📊 MINING RESULTS:");
            Console.WriteLine($"   Success: {(stats.Success ? "✅ YES" : "❌ NO")}");
            Console.WriteLine($"   Attempts: {stats.TotalAttempts:N0}");
            Console.WriteLine($"   Time: {stats.ElapsedTime.TotalSeconds:F2} seconds");
            Console.WriteLine($"   Hash Rate: {stats.HashRate:N0} hashes/second");
            
            if (stats.Success)
            {
                Console.WriteLine($"   Winning Nonce: {stats.WinningNonce:N0}");
                Console.WriteLine($"   Winning Hash: {stats.WinningHash}");
                
                var expectedAttempts = stats.ExpectedAttempts(difficulty);
                var luckFactor = stats.LuckFactor(difficulty);
                
                Console.WriteLine($"   Expected Attempts: {expectedAttempts:N0}");
                Console.WriteLine($"   Luck Factor: {luckFactor:F2}x " +
                                $"{(luckFactor < 1.0 ? "(LUCKY! 🍀)" : 
                                   luckFactor > 2.0 ? "(UNLUCKY 😔)" : "(NORMAL)")}");
                
                // Explain the luck factor
                if (luckFactor < 0.5)
                    Console.WriteLine("   🍀 Exceptional luck! Found block much faster than expected.");
                else if (luckFactor < 1.0)
                    Console.WriteLine("   🙂 Good luck! Found block faster than average.");
                else if (luckFactor < 2.0)
                    Console.WriteLine("   😐 Normal luck - close to expected attempts.");
                else
                    Console.WriteLine("   😔 Bad luck - took much longer than expected.");
            }
            else
            {
                Console.WriteLine($"   ⚠️  No valid hash found within attempt limit.");
                Console.WriteLine($"   💡 Try increasing maxAttempts or reducing difficulty.");
            }
        }

        /// <summary>
        /// Simulates what real Bitcoin mining looks like by showing continuous mining
        /// attempts with realistic hash rates and timing.
        /// </summary>
        /// <param name="durationSeconds">How long to run the simulation</param>
        /// <param name="difficulty">Mining difficulty to simulate</param>
        public void SimulateRealMining(int durationSeconds = 60, int difficulty = 6)
        {
            Console.WriteLine("=".PadLeft(80, '='));
            Console.WriteLine("🌐 REAL BITCOIN MINING SIMULATION");
            Console.WriteLine("=".PadLeft(80, '='));
            Console.WriteLine();
            Console.WriteLine($"Simulating {durationSeconds} seconds of mining at difficulty {difficulty}");
            Console.WriteLine("This shows what actual Bitcoin miners experience:");
            Console.WriteLine("• Continuous hashing attempts");
            Console.WriteLine("• Performance monitoring");
            Console.WriteLine("• The reality that most attempts fail");
            Console.WriteLine();

            var blockHeader = new BlockHeader();
            var stopwatch = Stopwatch.StartNew();
            var totalAttempts = 0L;
            var blocksFound = 0;

            // Reduce progress reporting for more realistic feel
            ProgressReportInterval = 50000;

            while (stopwatch.Elapsed.TotalSeconds < durationSeconds)
            {
                // Try mining with a time limit to simulate realistic conditions
                var stats = MineBlock(blockHeader, difficulty, maxAttempts: 500000);
                totalAttempts += stats.TotalAttempts;

                if (stats.Success)
                {
                    blocksFound++;
                    Console.WriteLine($"🎉 BLOCK FOUND! Block #{blocksFound} after {stats.TotalAttempts:N0} attempts");
                    
                    // In real mining, we'd start on a new block
                    blockHeader = new BlockHeader
                    {
                        PreviousBlockHash = stats.WinningHash.PadLeft(64, '0'),
                        Timestamp = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                    };
                }
                else
                {
                    Console.WriteLine($"⛏️  Mining round complete. No block found in {stats.TotalAttempts:N0} attempts.");
                }

                // Brief pause to prevent overwhelming the console
                Thread.Sleep(100);
            }

            stopwatch.Stop();
            
            Console.WriteLine();
            Console.WriteLine("📈 SIMULATION SUMMARY:");
            Console.WriteLine($"   Duration: {stopwatch.Elapsed.TotalSeconds:F1} seconds");
            Console.WriteLine($"   Total Attempts: {totalAttempts:N0}");
            Console.WriteLine($"   Average Hash Rate: {totalAttempts / stopwatch.Elapsed.TotalSeconds:N0} H/s");
            Console.WriteLine($"   Blocks Found: {blocksFound}");
            Console.WriteLine($"   Success Rate: {(double)blocksFound / (totalAttempts / 1000000.0):F4} blocks per million attempts");
            
            if (blocksFound > 0)
            {
                Console.WriteLine($"   Average Time Per Block: {stopwatch.Elapsed.TotalSeconds / blocksFound:F1} seconds");
            }
            
            Console.WriteLine();
            Console.WriteLine("🔍 REAL-WORLD CONTEXT:");
            Console.WriteLine($"• Bitcoin network hash rate: ~500 EH/s (500,000,000,000,000,000,000 H/s)");
            Console.WriteLine($"• Your simulated rate: ~{totalAttempts / stopwatch.Elapsed.TotalSeconds:N0} H/s");
            Console.WriteLine($"• Network finds blocks every ~10 minutes with ~19 leading zeros");
            Console.WriteLine($"• This demo used only {difficulty} leading zeros for speed");
        }
    }
}
