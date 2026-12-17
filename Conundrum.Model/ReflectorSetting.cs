namespace Conundrum.Model
{
    /// <summary>
    /// Represents the settings for a reflector (Umkehrwalze).
    /// </summary>
    /// <remarks>
    /// Fixed reflectors use only <see cref="Name"/> and <see cref="Map"/>. Settable reflectors (the commercial
    /// machines, Enigma T and the Zählwerk G) also use <see cref="StartingPosition"/>, <see cref="RingSetting"/>
    /// and <see cref="Position"/>, exactly like a rotor. The rewirable UKW-D uses <see cref="Pairs"/>.
    /// </remarks>
    [Serializable]
    public class ReflectorSetting
    {
        /// <summary>
        /// Gets or sets the wiring as a 26-letter string: the letter at index <c>i</c> is where contact
        /// <c>'A' + i</c> is connected (at ring A, position A). For a catalog model this may be left empty: the
        /// engine takes the wiring from the catalog.
        /// </summary>
        public string Map { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the reflector, such as <c>"B"</c>, <c>"C-thin"</c> or <c>"UKW"</c>.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the start position of a settable reflector, as a letter. Ignored by fixed reflectors.
        /// </summary>
        public char StartingPosition { get; set; } = 'A';

        /// <summary>
        /// Gets or sets the current (0-based) position of a settable reflector, or <see langword="null"/> to
        /// start at <see cref="StartingPosition"/>. Only the Zählwerk G moves its reflector while typing.
        /// </summary>
        public int? Position { get; set; }

        /// <summary>
        /// Gets or sets the ring setting (0-based, A = 0) of a settable reflector.
        /// </summary>
        public int RingSetting { get; set; }

        /// <summary>
        /// Gets or sets the twelve UKW-D plug pairs in German (key sheet) notation, such as <c>"AV"</c>.
        /// The fixed J-Y pair is implied. Empty for every other reflector.
        /// </summary>
        public List<string> Pairs { get; set; } = new();
    }
}
