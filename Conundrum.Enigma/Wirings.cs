using Conundrum.Crypto;

namespace Conundrum.Enigma
{
    /// <summary>
    /// Helpers for the wirings inside the Enigma's wheels and reflectors.
    /// </summary>
    internal static class Wirings
    {
        /// <summary>Whether a permutation pairs letters with each other and leaves none on itself.</summary>
        internal static bool IsReflection(string map)
        {
            for (int i = 0; i < Alphabet.Length; i++)
            {
                int to = Alphabet.Index(map[i]);
                if (to == i || Alphabet.Index(map[to]) != i)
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
            if (!Alphabet.IsPermutation(wiring))
            {
                throw new ArgumentException($"The wiring of {partName} must contain each letter A-Z exactly once.");
            }

            var forward = new int[Alphabet.Length];
            var inverse = new int[Alphabet.Length];
            for (int i = 0; i < Alphabet.Length; i++)
            {
                forward[i] = Alphabet.Index(wiring[i]);
                inverse[forward[i]] = i;
            }
            return (forward, inverse);
        }
    }
}
