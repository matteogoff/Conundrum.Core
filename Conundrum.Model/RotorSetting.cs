namespace Conundrum.Model
{
    /// <summary>
    /// Represents the settings for a rotor in the Enigma machine.
    /// </summary>
    [Serializable]
    public class RotorSetting
    {
        /// <summary>
        ///  The name of the rotor, accessible publicly for identification purposes.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        // The starting position of the rotor, represented as a character.
        /// </summary>
        public char StartingPosition { get; set; } = 'A';

        /// <summary>
        /// The current (0-based) position of the rotor, or <c>null</c> to start at <see cref="StartingPosition"/>.
        /// </summary>
        public int? Position { get; set; }

        /// <summary>
        // The ring setting of the rotor, used to configure encryption behavior.
        /// </summary>
        public int RingSetting { get; set; }

        /// <summary>
        // The character mapping of the rotor, defining its substitution logic.
        /// </summary>
        public string Map { get; set; } = String.Empty;

        /// <summary>
        // The notches on the rotor, indicating positions where turnover occurs.
        /// </summary>
        public string Notches { get; set; } = String.Empty;
    }
}
