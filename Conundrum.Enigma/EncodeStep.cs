namespace Conundrum.Enigma
{
    /// <summary>
    /// The kind of part a signal passes through.
    /// </summary>
    public enum SignalPart
    {
        /// <summary>The plugboard, or the Enigma-Uhr in its place.</summary>
        Plugboard,

        /// <summary>The entry wheel.</summary>
        EntryWheel,

        /// <summary>A rotor or the M4's Greek wheel.</summary>
        Rotor,

        /// <summary>The reflector.</summary>
        Reflector,
    }

    /// <summary>
    /// One stage of the signal path: the letter (contact) the signal has reached after passing a part.
    /// </summary>
    /// <param name="Part">The kind of part.</param>
    /// <param name="Name">The part's name, such as <c>"II"</c> or <c>"B"</c>.</param>
    /// <param name="Slot">For a rotor, its index left to right; otherwise <see langword="null"/>.</param>
    /// <param name="Letter">The letter after the part.</param>
    /// <param name="Returning">Whether this is on the way back from the reflector.</param>
    public sealed record SignalStage(SignalPart Part, string Name, int? Slot, char Letter, bool Returning);

    /// <summary>
    /// The result of one key press, traced through the machine.
    /// </summary>
    /// <param name="Input">The key pressed.</param>
    /// <param name="Output">The lamp that lit.</param>
    /// <param name="Positions">The rotor window letters after the key press, left to right.</param>
    /// <param name="ReflectorPosition">The reflector's window letter for a settable reflector; otherwise <see langword="null"/>.</param>
    /// <param name="Stepping">What moved before the signal passed.</param>
    /// <param name="Path">Every stage of the signal, in order. Empty for a bypass character.</param>
    public sealed record EncodeStep(
        char Input,
        char Output,
        string Positions,
        char? ReflectorPosition,
        StepResult Stepping,
        IReadOnlyList<SignalStage> Path);
}
