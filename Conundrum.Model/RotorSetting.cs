namespace Conundrum.Model
{
    /// <summary>
    /// Represents the settings for a rotor in the Enigma machine.
    /// </summary>
    [Serializable]
    public class RotorSetting
    {
        /// <summary>
        /// The name of the rotor, such as <c>"I"</c> or <c>"Beta"</c>. For a catalog model this names the rotor
        /// in the model's rotor box.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The start position of the rotor: the letter showing in the window (Grundstellung).
        /// </summary>
        public char StartingPosition { get; set; } = 'A';

        /// <summary>
        /// The current (0-based) position of the rotor, or <c>null</c> to start at <see cref="StartingPosition"/>.
        /// </summary>
        public int? Position { get; set; }

        /// <summary>
        /// The ring setting (Ringstellung), 0-based: 0 is ring A (01), 25 is ring Z (26).
        /// </summary>
        public int RingSetting { get; set; }

        /// <summary>
        /// The wiring as a 26-letter string (contact <c>'A' + i</c> on the right maps to <c>Map[i]</c> on the
        /// left, at ring A and position A). For a catalog model this may be left empty: the engine takes the
        /// wiring from the catalog.
        /// </summary>
        public string Map { get; set; } = String.Empty;

        /// <summary>
        /// The turnover letters: when one of these shows in the window, the next key press also steps the rotor
        /// to the left (for example <c>"Q"</c> for rotor I). For a catalog model this may be left empty.
        /// </summary>
        public string Notches { get; set; } = String.Empty;
    }
}
