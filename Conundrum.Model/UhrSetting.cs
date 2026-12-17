namespace Conundrum.Model
{
    /// <summary>
    /// The settings of an Enigma-Uhr (Steckeruhr), the switch box that replaces the plugboard cables.
    /// </summary>
    /// <remarks>The Uhr takes exactly ten cables, plugged in the order of the plugboard pairs
    /// (the first letter of each pair on the red "a" plug, the second on the white "b" plug).</remarks>
    [Serializable]
    public class UhrSetting
    {
        /// <summary>
        /// The dial position, 0–39. Position 0 behaves exactly like an ordinary plugboard.
        /// </summary>
        public int Position { get; set; }
    }
}
