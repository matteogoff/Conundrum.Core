using Conundrum.Crypto;

namespace Conundrum.Enigma
{
    /// <summary>
    /// The rewirable reflector UKW-D ("Dora"): twelve plug pairs set from the key sheet, plus one pair that is
    /// soldered in place.
    /// </summary>
    /// <remarks>
    /// Key sheets give the pairs in German (GAF) notation, whose letters run the other way round the wheel and
    /// leave out J and Y (the fixed pair). The engine wires the reflector in Bletchley Park notation, which uses
    /// the same convention as every other wheel. See <c>docs/ui/enigma-models-reference.md</c> §2.
    /// </remarks>
    public static class UkwD
    {
        /// <summary>The number of plug pairs set from the key sheet.</summary>
        public const int PairCount = 12;

        /// <summary>The fixed pair in German notation.</summary>
        public const string FixedPair = "JY";

        /// <summary>
        /// For German letters A–Z in order, the Bletchley Park letter of the same contact.
        /// </summary>
        public const string GermanToBletchley = "AZYXWVUTSORQPNMLKJIHGFEDBC";

        /// <summary>
        /// Builds the reflector wiring for a UKW-D plugged with the given pairs.
        /// </summary>
        /// <param name="germanPairs">The twelve pairs from the key sheet, in German notation, without J or Y.</param>
        /// <returns>The wiring as a 26-letter reflector map.</returns>
        /// <exception cref="ArgumentException">Thrown when the pairs are not twelve disjoint pairs avoiding J and Y.</exception>
        public static string Wiring(IReadOnlyList<string> germanPairs)
        {
            var errors = Validate(germanPairs);
            if (errors.Count > 0)
            {
                throw new ArgumentException(string.Join(" ", errors), nameof(germanPairs));
            }

            var map = new char[Alphabet.Length];
            foreach (var pair in germanPairs.Append(FixedPair))
            {
                char a = GermanToBletchley[Alphabet.Index(pair[0])];
                char b = GermanToBletchley[Alphabet.Index(pair[1])];
                map[Alphabet.Index(a)] = b;
                map[Alphabet.Index(b)] = a;
            }
            return new string(map);
        }

        /// <summary>
        /// Checks UKW-D plug pairs.
        /// </summary>
        /// <param name="germanPairs">The pairs in German notation.</param>
        /// <returns>Readable errors; empty when the pairs are valid.</returns>
        public static IReadOnlyList<string> Validate(IReadOnlyList<string>? germanPairs)
        {
            var errors = new List<string>();
            if (germanPairs == null || germanPairs.Count != PairCount)
            {
                errors.Add($"UKW-D needs exactly {PairCount} plug pairs.");
                return errors;
            }

            var used = new HashSet<char>();
            foreach (var pair in germanPairs)
            {
                if (pair == null || pair.Length != 2 || !pair.All(Alphabet.IsLetter) || pair[0] == pair[1])
                {
                    errors.Add($"UKW-D pair '{pair}' must be two different letters A-Z.");
                }
                else if (pair.Any(FixedPair.Contains))
                {
                    errors.Add($"UKW-D pair '{pair}' uses J or Y, which are permanently wired together.");
                }
                else if (!used.Add(pair[0]) || !used.Add(pair[1]))
                {
                    errors.Add($"UKW-D pair '{pair}' reuses a letter that is already plugged.");
                }
            }
            return errors;
        }
    }
}
