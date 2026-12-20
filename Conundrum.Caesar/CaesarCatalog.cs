using Conundrum.Crypto;

namespace Conundrum.Caesar
{
    /// <summary>
    /// A ready-made alphabet and starting position. A setting copies the two values and doesn't record which preset
    /// they came from, so a preset has no id.
    /// </summary>
    /// <param name="Name">The display name.</param>
    /// <param name="Description">What it does.</param>
    /// <param name="Map">The value for <c>CaesarMachineSetting.Map</c>.</param>
    /// <param name="StartingPosition">The value for <c>CaesarMachineSetting.StartingPosition</c>.</param>
    public sealed record CaesarPreset(string Name, string Description, string Map, char StartingPosition);

    /// <summary>
    /// The Caesar's reference data.
    /// </summary>
    public static class CaesarCatalog
    {
        /// <summary>
        /// The ready-made alphabets. A new setting starts from the first.
        /// </summary>
        public static IReadOnlyList<CaesarPreset> Presets { get; } = Array.AsReadOnly(new CaesarPreset[]
        {
            new("Identity", "The plain alphabet. The first letter is shifted by 1, the next by 2, and so on.", Alphabet.Letters, 'A'),
            new("Trithemius", "The plain alphabet, but the first letter isn't shifted: the tabula recta of 1508.", Alphabet.Letters, 'Z'),
            new("Reversed", "The alphabet backwards.", "ZYXWVUTSRQPONMLKJIHGFEDCBA", 'A'),
        });
    }
}
