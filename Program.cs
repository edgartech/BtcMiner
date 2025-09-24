using System;

namespace BitcoinMiner
{
    /// <summary>
    /// Main program entry point for the Educational Bitcoin Miner.
    /// 
    /// This program demonstrates the fundamental concepts of Bitcoin mining
    /// through a fully functional implementation that showcases:
    /// 
    /// 1. How Bitcoin blocks are structured
    /// 2. How proof-of-work mining actually works
    /// 3. The role of difficulty in network security
    /// 4. Performance considerations in real mining
    /// 5. The probabilistic nature of finding valid blocks
    /// 
    /// The implementation is designed for education and uses simplified
    /// difficulty calculations for demonstration purposes, but the core
    /// mining algorithm is identical to what real Bitcoin miners use.
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Check if running in test mode or interactive mode
                if (args.Length > 0 && args[0].ToLower() == "test")
                {
                    RunTestMode();
                    return;
                }

                // Check if console input is available
                if (!Console.IsInputRedirected && Environment.UserInteractive)
                {
                    // Display welcome message and educational context
                    DisplayWelcomeMessage();
                    
                    // Create our miner instance
                    var miner = new Miner();
                    
                    // Show the main menu and handle user choices
                    ShowMainMenu(miner);
                }
                else
                {
                    // Run in non-interactive mode
                    Console.WriteLine("🏗️  Educational Bitcoin Miner - Non-Interactive Mode");
                    Console.WriteLine("Run with argument 'test' to see a demonstration, or run interactively from a terminal.");
                    RunTestMode();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Fatal error: {ex.Message}");
                if (Environment.UserInteractive && !Console.IsInputRedirected)
                {
                    Console.WriteLine("Press any key to exit...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Runs a quick test demonstration without user interaction.
        /// Perfect for automated testing or non-interactive environments.
        /// </summary>
        static void RunTestMode()
        {
            Console.WriteLine("=".PadLeft(60, '='));
            Console.WriteLine("🧪 BITCOIN MINER TEST MODE");
            Console.WriteLine("=".PadLeft(60, '='));
            Console.WriteLine();
            Console.WriteLine("Running automated tests to verify the miner works correctly...");
            Console.WriteLine();

            try
            {
                var miner = new Miner();
                miner.ProgressReportInterval = 0; // Disable progress for cleaner output

                // Test 1: Basic mining functionality
                Console.WriteLine("📝 Test 1: Basic Mining Functionality");
                var blockHeader = new BlockHeader();
                var stats = miner.MineBlock(blockHeader, difficulty: 2, maxAttempts: 1000000);
                
                if (stats.Success)
                {
                    Console.WriteLine($"   ✅ SUCCESS: Found valid hash after {stats.TotalAttempts:N0} attempts");
                    Console.WriteLine($"   🏆 Winning hash: {stats.WinningHash}");
                    Console.WriteLine($"   📈 Hash rate: {stats.HashRate:N0} H/s");
                }
                else
                {
                    Console.WriteLine($"   ❌ FAILED: No valid hash found in {stats.TotalAttempts:N0} attempts");
                }

                // Test 2: Hash verification
                Console.WriteLine();
                Console.WriteLine("📝 Test 2: Hash Verification");
                blockHeader.Nonce = 0;
                var hash1 = blockHeader.GetHashString();
                blockHeader.Nonce = 1;
                var hash2 = blockHeader.GetHashString();
                
                if (hash1 != hash2)
                {
                    Console.WriteLine("   ✅ SUCCESS: Different nonces produce different hashes");
                    Console.WriteLine($"   Nonce 0 hash: {hash1.Substring(0, 16)}...");
                    Console.WriteLine($"   Nonce 1 hash: {hash2.Substring(0, 16)}...");
                }
                else
                {
                    Console.WriteLine("   ❌ FAILED: Same hash for different nonces");
                }

                // Test 3: Difficulty validation
                Console.WriteLine();
                Console.WriteLine("📝 Test 3: Difficulty Validation");
                var testDifficulties = new[] { 1, 2, 3 };
                foreach (var difficulty in testDifficulties)
                {
                    blockHeader.Nonce = 0;
                    var quickStats = miner.MineBlock(blockHeader, difficulty, maxAttempts: 100000);
                    var result = quickStats.Success ? "✅ FOUND" : "❌ NOT FOUND";
                    Console.WriteLine($"   Difficulty {difficulty}: {result} (in {quickStats.TotalAttempts:N0} attempts)");
                }

                Console.WriteLine();
                // Test 4: Mining Pool Test
                Console.WriteLine();
                Console.WriteLine("📝 Test 4: Mining Pool Functionality");
                var pool = new MiningPool(3);
                var poolBlockHeader = new BlockHeader();
                var poolStats = pool.MineAsPool(poolBlockHeader, 2, maxAttempts: 500000);
                
                if (poolStats.BlocksFound > 0)
                {
                    Console.WriteLine("   ✅ SUCCESS: Pool mining functionality works");
                    Console.WriteLine($"   🏆 Pool found block with {poolStats.TotalMiners} miners");
                }
                else
                {
                    Console.WriteLine("   ⚠️  Pool test: No block found (normal for testing)");
                }

                Console.WriteLine();
                Console.WriteLine("🎉 ALL TESTS COMPLETED");
                Console.WriteLine();
                Console.WriteLine("✅ Core Features Tested:");
                Console.WriteLine("   • Basic mining algorithm");
                Console.WriteLine("   • Hash verification");
                Console.WriteLine("   • Difficulty validation");
                Console.WriteLine("   • Mining pool coordination");
                Console.WriteLine();
                Console.WriteLine("🚀 Additional Features Available:");
                Console.WriteLine("   • Network difficulty simulation");
                Console.WriteLine("   • Multi-round pool mining");
                Console.WriteLine("   • Performance benchmarking");
                Console.WriteLine("   • Educational demonstrations");
                Console.WriteLine();
                Console.WriteLine("To run the interactive version:");
                Console.WriteLine("   • Open a terminal/command prompt");
                Console.WriteLine("   • Navigate to the project directory");  
                Console.WriteLine("   • Run: dotnet run");
                Console.WriteLine("   • Follow the interactive menu");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Test failed with error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Displays the welcome message and educational context for the Bitcoin miner.
        /// </summary>
        static void DisplayWelcomeMessage()
        {
            Console.Clear();
            Console.WriteLine("┌" + "─".PadLeft(78, '─') + "┐");
            Console.WriteLine("│" + " ".PadLeft(78, ' ') + "│");
            Console.WriteLine("│" + "🏗️  EDUCATIONAL BITCOIN MINER".PadLeft(49, ' ').PadRight(78, ' ') + "│");
            Console.WriteLine("│" + " ".PadLeft(78, ' ') + "│");
            Console.WriteLine("│" + "A comprehensive implementation for learning how Bitcoin mining works".PadLeft(57, ' ').PadRight(78, ' ') + "│");
            Console.WriteLine("│" + " ".PadLeft(78, ' ') + "│");
            Console.WriteLine("└" + "─".PadLeft(78, '─') + "┘");
            Console.WriteLine();
            
            Console.WriteLine("🎓 WHAT YOU'LL LEARN:");
            Console.WriteLine("  • How Bitcoin's proof-of-work system secures the network");
            Console.WriteLine("  • Why mining requires computational work (the 'lottery' system)");
            Console.WriteLine("  • How difficulty adjustments maintain consistent block times");
            Console.WriteLine("  • The role of SHA-256 hashing in blockchain security");
            Console.WriteLine("  • Performance considerations in real-world mining operations");
            Console.WriteLine();
            
            Console.WriteLine("⚠️  EDUCATIONAL PURPOSE ONLY:");
            Console.WriteLine("  This miner is designed for learning, not actual Bitcoin mining.");
            Console.WriteLine("  Real Bitcoin mining requires specialized hardware (ASICs) and");
            Console.WriteLine("  operates at difficulty levels far beyond what a CPU can handle.");
            Console.WriteLine();
            
            Console.WriteLine("🔬 TECHNICAL ACCURACY:");
            Console.WriteLine("  The core mining algorithm, block structure, and hashing process");
            Console.WriteLine("  are identical to real Bitcoin. Only the difficulty calculations");
            Console.WriteLine("  are simplified to make demonstrations feasible on regular hardware.");
            Console.WriteLine();
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        /// <summary>
        /// Shows the main menu and handles user interactions.
        /// </summary>
        /// <param name="miner">The miner instance to use for operations</param>
        static void ShowMainMenu(Miner miner)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=".PadLeft(60, '='));
                Console.WriteLine("🏗️  BITCOIN MINER - MAIN MENU");
                Console.WriteLine("=".PadLeft(60, '='));
                Console.WriteLine();
                Console.WriteLine("Choose an option:");
                Console.WriteLine();
                Console.WriteLine("1. 🎯 Quick Mining Demo (Recommended for beginners)");
                Console.WriteLine("2. ⚙️  Custom Mining Session");
                Console.WriteLine("3. 🌐 Real Mining Simulation");
                Console.WriteLine("4. 📚 Educational Deep Dive");
                Console.WriteLine("5. 🔍 Block Header Analysis");
                Console.WriteLine("6. 📊 Mining Performance Test");
                Console.WriteLine("7. 🏭 Mining Pool Simulation");
                Console.WriteLine("8. 🌐 Network Difficulty Simulation");
                Console.WriteLine("9. 🔬 Hardware-Level Simulation");
                Console.WriteLine("10. 📊 Technology Comparison");
                Console.WriteLine("11. 🎓 Run All Examples");
                Console.WriteLine("12. ❌ Exit");
                Console.WriteLine();
                Console.Write("Enter your choice (1-12): ");

                var choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        RunQuickDemo(miner);
                        break;
                    case "2":
                        RunCustomMining(miner);
                        break;
                    case "3":
                        RunRealMiningSimulation(miner);
                        break;
                    case "4":
                        RunEducationalDeepDive(miner);
                        break;
                    case "5":
                        AnalyzeBlockHeader();
                        break;
                    case "6":
                        RunPerformanceTest(miner);
                        break;
                    case "7":
                        RunMiningPoolSimulation();
                        break;
                    case "8":
                        RunNetworkSimulation();
                        break;
                    case "9":
                        RunHardwareSimulation();
                        break;
                    case "10":
                        RunTechnologyComparison();
                        break;
                    case "11":
                        RunAllExamples();
                        break;
                    case "12":
                        Console.WriteLine("\n👋 Thanks for learning about Bitcoin mining!");
                        Console.WriteLine("Remember: This was educational - real mining is much more complex!");
                        return;
                    default:
                        Console.WriteLine("\n❌ Invalid choice. Please try again.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        /// <summary>
        /// Runs a quick mining demonstration perfect for beginners.
        /// </summary>
        static void RunQuickDemo(Miner miner)
        {
            Console.Clear();
            Console.WriteLine("🎯 QUICK MINING DEMO");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine();
            Console.WriteLine("This demo will mine a block with difficulty 2 (2 leading zeros required).");
            Console.WriteLine("Watch how the miner tries different nonce values to find a valid hash!");
            Console.WriteLine();
            Console.WriteLine("Press any key to start mining...");
            Console.ReadKey();
            Console.WriteLine();

            var blockHeader = new BlockHeader();
            var stats = miner.MineBlock(blockHeader, difficulty: 2, maxAttempts: 1000000);

            Console.WriteLine();
            if (stats.Success)
            {
                Console.WriteLine("🎉 SUCCESS! Here's what happened:");
                Console.WriteLine($"   • Tried {stats.TotalAttempts:N0} different nonce values");
                Console.WriteLine($"   • Found winning nonce: {stats.WinningNonce}");
                Console.WriteLine($"   • Winning hash: {stats.WinningHash}");
                Console.WriteLine($"   • Time taken: {stats.ElapsedTime.TotalSeconds:F2} seconds");
                Console.WriteLine($"   • Hash rate: {stats.HashRate:N0} hashes/second");
                Console.WriteLine();
                Console.WriteLine("Notice how the hash starts with '00' - that's the difficulty requirement!");
            }
            else
            {
                Console.WriteLine("😔 No valid hash found within the attempt limit.");
                Console.WriteLine("In real Bitcoin, miners would continue indefinitely or try modifying other block data.");
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        /// <summary>
        /// Allows users to customize mining parameters for their own experiments.
        /// </summary>
        static void RunCustomMining(Miner miner)
        {
            Console.Clear();
            Console.WriteLine("⚙️  CUSTOM MINING SESSION");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine();

            // Get difficulty from user
            Console.Write("Enter difficulty (1-8, higher = much harder): ");
            if (!int.TryParse(Console.ReadLine(), out int difficulty) || difficulty < 1 || difficulty > 8)
            {
                Console.WriteLine("❌ Invalid difficulty. Using default difficulty 3.");
                difficulty = 3;
            }

            // Get max attempts from user
            Console.Write("Enter max attempts (0 = unlimited, recommended: 10000000): ");
            if (!uint.TryParse(Console.ReadLine(), out uint maxAttempts))
            {
                Console.WriteLine("❌ Invalid input. Using default 10,000,000 attempts.");
                maxAttempts = 10000000;
            }

            Console.WriteLine();
            Console.WriteLine($"🎯 Mining with difficulty {difficulty} (up to {maxAttempts:N0} attempts)");
            Console.WriteLine("Press any key to start...");
            Console.ReadKey();
            Console.WriteLine();

            var blockHeader = new BlockHeader();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var stats = miner.MineBlock(blockHeader, difficulty, maxAttempts);
            stopwatch.Stop();

            Console.WriteLine();
            Console.WriteLine("📊 FINAL RESULTS:");
            Console.WriteLine($"   Success: {(stats.Success ? "✅" : "❌")}");
            Console.WriteLine($"   Attempts: {stats.TotalAttempts:N0}");
            Console.WriteLine($"   Time: {stats.ElapsedTime.TotalSeconds:F2} seconds");
            Console.WriteLine($"   Hash Rate: {stats.HashRate:N0} H/s");

            if (stats.Success)
            {
                Console.WriteLine($"   Winning Hash: {stats.WinningHash}");
                Console.WriteLine($"   Luck Factor: {stats.LuckFactor(difficulty):F2}x");
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        /// <summary>
        /// Runs a simulation that shows what real Bitcoin mining looks like.
        /// </summary>
        static void RunRealMiningSimulation(Miner miner)
        {
            Console.Clear();
            Console.WriteLine("🌐 REAL MINING SIMULATION");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine();
            Console.WriteLine("This simulation shows what real Bitcoin mining looks like:");
            Console.WriteLine("• Continuous mining attempts");
            Console.WriteLine("• Multiple blocks potentially found");
            Console.WriteLine("• Realistic performance metrics");
            Console.WriteLine();
            Console.WriteLine("How long should the simulation run?");
            Console.Write("Enter duration in seconds (30-300 recommended): ");
            
            if (!int.TryParse(Console.ReadLine(), out int duration) || duration < 10 || duration > 600)
            {
                Console.WriteLine("❌ Invalid duration. Using 60 seconds.");
                duration = 60;
            }

            Console.WriteLine();
            Console.WriteLine($"🚀 Starting {duration}-second mining simulation...");
            Console.WriteLine("Press any key to begin...");
            Console.ReadKey();
            Console.WriteLine();

            miner.SimulateRealMining(duration, difficulty: 4);

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        /// <summary>
        /// Runs the comprehensive educational demonstration with detailed explanations.
        /// </summary>
        static void RunEducationalDeepDive(Miner miner)
        {
            Console.Clear();
            Console.WriteLine("📚 EDUCATIONAL DEEP DIVE");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine();
            Console.WriteLine("This comprehensive demo covers:");
            Console.WriteLine("• Block structure and components");
            Console.WriteLine("• Mining at multiple difficulty levels");
            Console.WriteLine("• Statistical analysis of results");
            Console.WriteLine("• Real-world Bitcoin context");
            Console.WriteLine();
            Console.WriteLine("⚠️  This demo may take several minutes to complete.");
            Console.WriteLine("Press any key to start the deep dive...");
            Console.ReadKey();
            Console.WriteLine();

            miner.RunMiningDemo();

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        /// <summary>
        /// Analyzes and explains Bitcoin block header structure in detail.
        /// </summary>
        static void AnalyzeBlockHeader()
        {
            Console.Clear();
            Console.WriteLine("🔍 BLOCK HEADER ANALYSIS");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine();

            var blockHeader = new BlockHeader();
            
            Console.WriteLine("📋 COMPLETE BLOCK HEADER BREAKDOWN:");
            Console.WriteLine(blockHeader);
            Console.WriteLine();

            Console.WriteLine("🔬 TECHNICAL DETAILS:");
            Console.WriteLine();
            
            Console.WriteLine("📦 BYTE STRUCTURE (Total: 80 bytes):");
            var bytes = blockHeader.ToBytes();
            Console.WriteLine($"   Total size: {bytes.Length} bytes");
            Console.WriteLine($"   Version: 4 bytes (little-endian)");
            Console.WriteLine($"   Previous Hash: 32 bytes (reversed)");
            Console.WriteLine($"   Merkle Root: 32 bytes (reversed)");
            Console.WriteLine($"   Timestamp: 4 bytes (little-endian)");
            Console.WriteLine($"   Difficulty: 4 bytes (little-endian)");
            Console.WriteLine($"   Nonce: 4 bytes (little-endian)");
            Console.WriteLine();

            Console.WriteLine("🔐 HASH COMPUTATION:");
            Console.WriteLine("   Bitcoin uses double SHA-256 hashing:");
            Console.WriteLine("   1. SHA-256(block_header_bytes) → intermediate_hash");
            Console.WriteLine("   2. SHA-256(intermediate_hash) → final_block_hash");
            Console.WriteLine();
            Console.WriteLine($"   Current hash: {blockHeader.GetHashString()}");
            Console.WriteLine();

            Console.WriteLine("⚡ RAW BYTE DATA (first 40 bytes):");
            for (int i = 0; i < Math.Min(40, bytes.Length); i += 8)
            {
                var hexBytes = string.Join(" ", 
                    bytes.Skip(i).Take(8).Select(b => b.ToString("x2")));
                Console.WriteLine($"   Bytes {i,2}-{Math.Min(i + 7, bytes.Length - 1),2}: {hexBytes}");
            }
            
            Console.WriteLine("   ... (remaining bytes omitted for brevity)");
            Console.WriteLine();

            Console.WriteLine("🎯 MINING TARGET:");
            Console.WriteLine("   Miners must find a nonce value such that:");
            Console.WriteLine("   SHA-256(SHA-256(block_header)) < difficulty_target");
            Console.WriteLine();
            Console.WriteLine("   This is why mining is called 'proof of work' - it proves");
            Console.WriteLine("   that computational work was done to find the valid nonce.");

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        /// <summary>
        /// Tests mining performance at different difficulty levels.
        /// </summary>
        static void RunPerformanceTest(Miner miner)
        {
            Console.Clear();
            Console.WriteLine("📊 MINING PERFORMANCE TEST");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine();
            Console.WriteLine("This test measures your computer's mining performance");
            Console.WriteLine("across different difficulty levels.");
            Console.WriteLine();
            Console.WriteLine("Press any key to start performance testing...");
            Console.ReadKey();
            Console.WriteLine();

            var difficulties = new[] { 1, 2, 3, 4 };
            var results = new List<(int difficulty, Miner.MiningStats stats)>();

            foreach (var difficulty in difficulties)
            {
                Console.WriteLine($"🔄 Testing difficulty {difficulty}...");
                
                var blockHeader = new BlockHeader();
                var stats = miner.MineBlock(blockHeader, difficulty, maxAttempts: 5000000);
                results.Add((difficulty, stats));

                if (!stats.Success)
                {
                    Console.WriteLine($"   ⚠️  No solution found within attempt limit");
                    break;
                }
                
                Console.WriteLine($"   ✅ Success in {stats.TotalAttempts:N0} attempts " +
                                $"({stats.ElapsedTime.TotalSeconds:F2}s)");
                Console.WriteLine();
            }

            Console.WriteLine("📈 PERFORMANCE SUMMARY:");
            Console.WriteLine("─".PadLeft(50, '─'));
            Console.WriteLine("Diff | Success | Attempts | Time(s) | Hash Rate | Luck");
            Console.WriteLine("─".PadLeft(50, '─'));

            foreach (var (difficulty, stats) in results)
            {
                Console.WriteLine($" {difficulty,2}  |   {(stats.Success ? "✅" : "❌")}   | " +
                                $"{stats.TotalAttempts,8:N0} | {stats.ElapsedTime.TotalSeconds,6:F2} | " +
                                $"{stats.HashRate,8:N0} | {(stats.Success ? stats.LuckFactor(difficulty).ToString("F2") + "x" : "N/A"),6}");
            }
            Console.WriteLine("─".PadLeft(50, '─'));
            Console.WriteLine();

            if (results.Count > 1)
            {
                var avgHashRate = results.Where(r => r.stats.Success).Average(r => r.stats.HashRate);
                Console.WriteLine($"🏆 Average Hash Rate: {avgHashRate:N0} hashes/second");
                Console.WriteLine();
                Console.WriteLine("💡 PERFORMANCE INSIGHTS:");
                
                if (avgHashRate < 100000)
                    Console.WriteLine("   Your CPU provides modest mining performance.");
                else if (avgHashRate < 1000000)
                    Console.WriteLine("   Your CPU shows good mining performance!");
                else
                    Console.WriteLine("   Your CPU demonstrates excellent mining performance!");
                
                Console.WriteLine($"   Real Bitcoin miners use ASICs achieving 100+ TH/s");
                Console.WriteLine($"   (That's 100,000,000,000,000+ H/s - billions of times faster!)");
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        /// <summary>
        /// Runs a comprehensive mining pool simulation showing cooperative mining.
        /// </summary>
        static void RunMiningPoolSimulation()
        {
            Console.Clear();
            Console.WriteLine("🏭 MINING POOL SIMULATION");
            Console.WriteLine("=".PadLeft(50, '='));
            Console.WriteLine();
            Console.WriteLine("This simulation demonstrates how Bitcoin mining pools work:");
            Console.WriteLine("• Multiple miners working together on the same block");
            Console.WriteLine("• Work distribution and coordination");
            Console.WriteLine("• Reward sharing based on contribution");
            Console.WriteLine("• Advantages over solo mining");
            Console.WriteLine();

            Console.Write("Choose simulation type (1=Single Round, 2=Multiple Rounds): ");
            var choice = Console.ReadLine();

            Console.WriteLine();

            var pool = new MiningPool(minerCount: 5);

            if (choice == "2")
            {
                pool.SimulateMultipleRounds(rounds: 3, difficulty: 3);
            }
            else
            {
                var blockHeader = new BlockHeader();
                pool.MineAsPool(blockHeader, difficulty: 3, maxAttempts: 1000000);
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }

        /// <summary>
        /// Runs the Bitcoin network difficulty adjustment simulation.
        /// </summary>
        static void RunNetworkSimulation()
        {
            NetworkSimulator.RunNetworkDemo();
        }

        /// <summary>
        /// Runs the hardware-level simulation showing transistor activity.
        /// </summary>
        static void RunHardwareSimulation()
        {
            HardwareSimulator.RunHardwareSimulation();
        }

        /// <summary>
        /// Runs technology comparison across different mining hardware generations.
        /// </summary>
        static void RunTechnologyComparison()
        {
            HardwareSimulator.CompareTechnologyGenerations();
        }

        /// <summary>
        /// Runs all available examples in a comprehensive demonstration.
        /// </summary>
        static void RunAllExamples()
        {
            MiningExamples.RunAllExamples();
        }
    }
}
