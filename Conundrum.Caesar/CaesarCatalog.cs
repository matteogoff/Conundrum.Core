using Conundrum.Crypto;

namespace Conundrum.Caesar
{
    /// <summary>
    /// A ready-made alphabet, starting position and step. A setting copies the values and doesn't record which preset
    /// they came from, so a preset has no id.
    /// </summary>
    /// <param name="Name">The display name.</param>
    /// <param name="Description">What it does.</param>
    /// <param name="Map">The value for <c>CaesarMachineSetting.Map</c>.</param>
    /// <param name="StartingPosition">The value for <c>CaesarMachineSetting.StartingPosition</c>.</param>
    /// <param name="Step">The value for <c>CaesarMachineSetting.Step</c>.</param>
    public sealed record CaesarPreset(string Name, string Description, string Map, char StartingPosition, int Step);

    /// <summary>
    /// The alphabet of an affine cipher, which turns the letter numbered <c>x</c> into <c>ax + b</c>. With a step of 0,
    /// this map gives <c>ax</c>. The shift comes before the map, so the starting position numbered <c>s</c> adds
    /// <c>as</c>: <c>5x + 8</c> is the map for 5 from M, because 5 × 12 is 8 modulo 26.
    /// </summary>
    /// <param name="Multiplier">The <c>a</c>.</param>
    /// <param name="Map">The value for <c>CaesarMachineSetting.Map</c>.</param>
    public sealed record CaesarMultiplier(int Multiplier, string Map);

    /// <summary>
    /// The Caesar's reference data.
    /// </summary>
    public static class CaesarCatalog
    {
        private const string Reversed = "ZYXWVUTSRQPONMLKJIHGFEDCBA";

        /// <summary>
        /// What to tell a reader about the cipher.
        /// </summary>
        public static CipherAbout About { get; } = new(
            "Moves every letter a fixed number of places along the alphabet.",
            "A Caesar cipher moves every letter the same number of places along the alphabet. Julius Caesar used a shift " +
            "of three when a letter had to stay secret. It is easy to break: there are only 25 shifts to try, and the most " +
            "common letter gives the shift away. A mixed alphabet, and a shift that moves with every letter, were early " +
            "attempts to fix that. This form offers both.");

        /// <summary>
        /// The ready-made ciphers. A new setting starts from the first.
        /// </summary>
        public static IReadOnlyList<CaesarPreset> Presets { get; } = Array.AsReadOnly(new CaesarPreset[]
        {
            new("Classic Caesar", "Every letter is shifted by 3, as Julius Caesar did.", Alphabet.Letters, 'D', 0),
            new("ROT13", "Every letter is shifted by 13, so encrypting twice gives the message back.", Alphabet.Letters, 'N', 0),
            new("Atbash", "The alphabet backwards: A becomes Z, and Z becomes A.", Reversed, 'A', 0),
            new("Keyword (KRYPTOS)", "A keyword first, then the rest of the alphabet. This one is on the Kryptos sculpture.", "KRYPTOSABCDEFGHIJLMNQUVWXZ", 'A', 0),
            new("Identity", "The plain alphabet. The first letter is shifted by 1, the next by 2, and so on.", Alphabet.Letters, 'A', 1),
            new("Trithemius", "The plain alphabet, but the first letter isn't shifted: the tabula recta of 1508.", Alphabet.Letters, 'Z', 1),
            new("Reversed", "The alphabet backwards, moving on by one before every letter.", Reversed, 'A', 1),
        });

        /// <summary>
        /// The affine alphabets, one for each multiplier that can be decoded: those that share no factor with 26.
        /// </summary>
        public static IReadOnlyList<CaesarMultiplier> Multipliers { get; } = Array.AsReadOnly(
            new[] { 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25 }
                .Select(a => new CaesarMultiplier(a, string.Concat(Enumerable.Range(0, Alphabet.Length).Select(x => Alphabet.Letter(a * x)))))
                .ToArray());
    }
}
