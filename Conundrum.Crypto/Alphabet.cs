namespace Conundrum.Crypto
{
    /// <summary>
    /// The 26 letters that the cipher machines work on, and the checks and conversions they share.
    /// </summary>
    public static class Alphabet
    {
        /// <summary>The number of letters.</summary>
        public const int Length = 26;

        /// <summary>The letters A–Z in order.</summary>
        public const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        /// <summary>Wraps any integer onto 0–25.</summary>
        public static int Mod(int value) => ((value % Length) + Length) % Length;

        /// <summary>The letter for a 0-based index, which may be outside 0–25.</summary>
        public static char Letter(int index) => (char)('A' + Mod(index));

        /// <summary>The 0-based index of an upper-case letter. Check it with <see cref="IsLetter"/> first.</summary>
        public static int Index(char letter) => letter - 'A';

        /// <summary>Whether a character is an upper-case letter A–Z.</summary>
        public static bool IsLetter(char c) => c is >= 'A' and <= 'Z';

        /// <summary>Whether a string contains each letter A–Z exactly once.</summary>
        public static bool IsPermutation(string? map)
        {
            return map != null
                && map.Length == Length
                && map.All(IsLetter)
                && map.Distinct().Count() == Length;
        }
    }
}
