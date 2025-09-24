using System.Security.Cryptography;
using System.Text;

namespace BitcoinMiner
{
    /// <summary>
    /// Represents a Bitcoin block header structure.
    /// 
    /// A Bitcoin block header contains all the metadata needed to validate a block
    /// and is exactly 80 bytes long. It includes:
    /// - Version: Protocol version (4 bytes)
    /// - Previous Block Hash: Hash of the previous block (32 bytes)
    /// - Merkle Root: Root of the Merkle tree of all transactions (32 bytes)
    /// - Timestamp: Block creation time (4 bytes)
    /// - Difficulty Target: Current network difficulty (4 bytes)
    /// - Nonce: The magic number that miners try to find (4 bytes)
    /// 
    /// The mining process involves repeatedly changing the nonce value and
    /// computing the SHA-256 hash of the block header until a hash is found
    /// that meets the current difficulty requirement (starts with enough zeros).
    /// </summary>
    public class BlockHeader
    {
        /// <summary>
        /// Protocol version number - indicates which block validation rules to use.
        /// Currently set to version 1 for simplicity.
        /// </summary>
        public uint Version { get; set; } = 1;

        /// <summary>
        /// Hash of the previous block in the blockchain.
        /// This creates the "chain" in blockchain - each block references the previous one.
        /// For our educational miner, we'll use a sample previous block hash.
        /// </summary>
        public string PreviousBlockHash { get; set; } = "0000000000000000000000000000000000000000000000000000000000000000";

        /// <summary>
        /// Merkle root of all transactions in this block.
        /// In real Bitcoin, this is computed from all transactions in the block.
        /// For our educational purposes, we'll use a sample transaction hash.
        /// 
        /// The Merkle root allows for efficient and secure verification that a transaction
        /// is included in a block without needing to download the entire block.
        /// </summary>
        public string MerkleRoot { get; set; } = "4a5e1e4baab89f3a32518a88c31bc87f618f76673e2cc77ab2127b7afdeda33b";

        /// <summary>
        /// Timestamp when this block was created (Unix timestamp).
        /// This helps maintain the ~10 minute average block time in Bitcoin.
        /// </summary>
        public uint Timestamp { get; set; } = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        /// <summary>
        /// The difficulty target for this block.
        /// This is a compact representation of the target hash value.
        /// 
        /// In real Bitcoin, this adjusts every 2016 blocks to maintain ~10 minute block times.
        /// Lower values = higher difficulty (more zeros required at start of hash).
        /// 
        /// We're using a simple representation here for educational purposes.
        /// The actual Bitcoin uses a more complex "bits" encoding.
        /// </summary>
        public uint DifficultyTarget { get; set; } = 0x1d00ffff; // This represents roughly 4 leading zeros

        /// <summary>
        /// The nonce (number used once) - this is what miners increment to find a valid hash.
        /// 
        /// This is the "lottery ticket" number. Miners start at 0 and increment this value,
        /// computing a new hash each time, until they find a hash that meets the difficulty.
        /// 
        /// The nonce is a 32-bit unsigned integer, so it can go from 0 to ~4.3 billion.
        /// If no valid hash is found after trying all nonce values, miners typically
        /// modify other parts of the block (like timestamp or transaction ordering).
        /// </summary>
        public uint Nonce { get; set; } = 0;

        /// <summary>
        /// Converts the block header to its byte representation for hashing.
        /// 
        /// This method serializes all the block header fields into exactly 80 bytes
        /// in the specific order that Bitcoin requires:
        /// 1. Version (4 bytes, little-endian)
        /// 2. Previous Block Hash (32 bytes, reversed)
        /// 3. Merkle Root (32 bytes, reversed)
        /// 4. Timestamp (4 bytes, little-endian)
        /// 5. Difficulty Target (4 bytes, little-endian)
        /// 6. Nonce (4 bytes, little-endian)
        /// 
        /// Bitcoin uses little-endian byte ordering for integers and reverses
        /// hash byte order for historical reasons.
        /// </summary>
        /// <returns>80-byte array representing the block header</returns>
        public byte[] ToBytes()
        {
            var bytes = new List<byte>();

            // Add version (4 bytes, little-endian)
            bytes.AddRange(BitConverter.GetBytes(Version));

            // Add previous block hash (32 bytes)
            // Bitcoin stores hashes in reverse byte order
            var prevHashBytes = Convert.FromHexString(PreviousBlockHash);
            Array.Reverse(prevHashBytes);
            bytes.AddRange(prevHashBytes);

            // Add merkle root (32 bytes)
            // Also stored in reverse byte order
            var merkleBytes = Convert.FromHexString(MerkleRoot);
            Array.Reverse(merkleBytes);
            bytes.AddRange(merkleBytes);

            // Add timestamp (4 bytes, little-endian)
            bytes.AddRange(BitConverter.GetBytes(Timestamp));

            // Add difficulty target (4 bytes, little-endian)
            bytes.AddRange(BitConverter.GetBytes(DifficultyTarget));

            // Add nonce (4 bytes, little-endian)
            bytes.AddRange(BitConverter.GetBytes(Nonce));

            return bytes.ToArray();
        }

        /// <summary>
        /// Computes the SHA-256 hash of this block header.
        /// 
        /// Bitcoin uses double SHA-256 hashing for security:
        /// 1. First, compute SHA-256 of the block header bytes
        /// 2. Then, compute SHA-256 of that result
        /// 
        /// This double hashing provides additional security against certain
        /// cryptographic attacks and was chosen by Satoshi Nakamoto as an
        /// extra precaution.
        /// 
        /// The resulting hash is what miners compare against the difficulty target.
        /// </summary>
        /// <returns>32-byte hash of the block header</returns>
        public byte[] ComputeHash()
        {
            var headerBytes = ToBytes();
            
            // First SHA-256 pass
            var firstHash = SHA256.HashData(headerBytes);
            
            // Second SHA-256 pass (double SHA-256)
            var finalHash = SHA256.HashData(firstHash);
            
            return finalHash;
        }

        /// <summary>
        /// Gets the hash as a hexadecimal string for display purposes.
        /// The hash is displayed in reverse byte order to match Bitcoin convention.
        /// </summary>
        /// <returns>Hash as a hex string</returns>
        public string GetHashString()
        {
            var hash = ComputeHash();
            Array.Reverse(hash); // Bitcoin displays hashes in reverse order
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        /// <summary>
        /// Checks if the current hash meets the difficulty requirement.
        /// 
        /// In our simplified implementation, we check if the hash starts with
        /// a certain number of zero bits. Real Bitcoin uses a more sophisticated
        /// target comparison, but this demonstrates the core concept.
        /// 
        /// The difficulty determines how many leading zeros (or more precisely,
        /// how low the hash value must be) are required for a valid block.
        /// </summary>
        /// <param name="requiredZeros">Number of leading zero hex characters required</param>
        /// <returns>True if hash meets difficulty, false otherwise</returns>
        public bool MeetsDifficulty(int requiredZeros)
        {
            var hashString = GetHashString();
            
            // Check if hash starts with required number of zeros
            for (int i = 0; i < requiredZeros && i < hashString.Length; i++)
            {
                if (hashString[i] != '0')
                    return false;
            }
            
            return true;
        }

        /// <summary>
        /// Creates a string representation of the block header for debugging and display.
        /// </summary>
        /// <returns>Formatted string with all block header information</returns>
        public override string ToString()
        {
            return $"Block Header:\n" +
                   $"  Version: {Version}\n" +
                   $"  Previous Block Hash: {PreviousBlockHash}\n" +
                   $"  Merkle Root: {MerkleRoot}\n" +
                   $"  Timestamp: {Timestamp} ({DateTimeOffset.FromUnixTimeSeconds(Timestamp):yyyy-MM-dd HH:mm:ss} UTC)\n" +
                   $"  Difficulty Target: 0x{DifficultyTarget:x8}\n" +
                   $"  Nonce: {Nonce}\n" +
                   $"  Hash: {GetHashString()}";
        }
    }
}
