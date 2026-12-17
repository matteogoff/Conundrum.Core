namespace Conundrum.Enigma
{
    /// <summary>
    /// Helpers for the 26-letter alphabet shared by every Enigma part.
    /// </summary>
    internal static class Alphabet
    {
        /// <summary>The number of letters, contacts and positions on every Enigma wheel.</summary>
        internal const int Length = 26;

        /// <summary>The letters A–Z in order.</summary>
        internal const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        /// <summary>Wraps any integer onto 0–25.</summary>
        internal static int Mod(int value) => ((value % Length) + Length) % Length;

        /// <summary>The letter for a 0-based index.</summary>
        internal static char Letter(int index) => (char)('A' + Mod(index));

        /// <summary>The 0-based index of an upper-case letter.</summary>
        internal static int Index(char letter) => letter - 'A';

        /// <summary>Whether a character is an upper-case letter A–Z.</summary>
        internal static bool IsLetter(char c) => c >= 'A' && c <= 'Z';

        /// <summary>Whether a string contains each letter A–Z exactly once.</summary>
        internal static bool IsPermutation(string? map)
        {
            return map != null
                && map.Length == Length
                && map.All(IsLetter)
                && map.Distinct().Count() == Length;
        }

        /// <summary>Whether a permutation pairs letters with each other and leaves none on itself.</summary>
        internal static bool IsReflection(string map)
        {
            for (int i = 0; i < Length; i++)
            {
                int to = Index(map[i]);
                if (to == i || Index(map[to]) != i)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Converts a wiring string into forward and inverse index tables.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the wiring is not a permutation of A–Z.</exception>
        internal static (int[] Forward, int[] Inverse) Tables(string wiring, string partName)
        {
            if (!IsPermutation(wiring))
            {
                throw new ArgumentException($"The wiring of {partName} must contain each letter A-Z exactly once.");
            }

            var forward = new int[Length];
            var inverse = new int[Length];
            for (int i = 0; i < Length; i++)
            {
                forward[i] = Index(wiring[i]);
                inverse[forward[i]] = i;
            }
            return (forward, inverse);
        }
    }
}
