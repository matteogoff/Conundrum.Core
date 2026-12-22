namespace Conundrum.Enigma.Catalog
{
    /// <summary>
    /// A rotor (or Greek wheel) in a model's rotor box.
    /// </summary>
    /// <param name="Name">The rotor's name, such as <c>"I"</c> or <c>"Beta"</c>.</param>
    /// <param name="Wiring">The wiring at ring A, position A.</param>
    /// <param name="Turnovers">The window letters at which the next key press steps the rotor to the left.
    /// Empty for a wheel that never steps.</param>
    public sealed record WheelDefinition(string Name, string Wiring, string Turnovers);

    /// <summary>
    /// A reflector a model can be fitted with.
    /// </summary>
    /// <param name="Name">The reflector's name, such as <c>"B"</c>, <c>"C-thin"</c>, <c>"D"</c> or <c>"UKW"</c>.</param>
    /// <param name="Wiring">The wiring at ring A, position A; empty for the rewirable UKW-D.</param>
    /// <param name="Rewirable">Whether the wiring is plugged from the key sheet (UKW-D).</param>
    public sealed record ReflectorDefinition(string Name, string Wiring, bool Rewirable = false);

    /// <summary>
    /// Everything that distinguishes one Enigma model from another: its parts, and which variant of each
    /// mechanism it uses. The machine itself contains no model-specific code.
    /// </summary>
    public sealed record EnigmaModelDefinition
    {
        /// <summary>The model id stored in <c>EnigmaMachineSetting.Model</c>.</summary>
        public required string Id { get; init; }

        /// <summary>The display name.</summary>
        public required string Name { get; init; }

        /// <summary>The family to list the model under, such as <c>"Navy"</c>.</summary>
        public required string Group { get; init; }

        /// <summary>One or two short sentences on when it was used and what sets it apart.</summary>
        public required string Note { get; init; }

        /// <summary>The entry wheel wiring (Crypto Museum form).</summary>
        public required string EntryWheel { get; init; }

        /// <summary>The stepping mechanism.</summary>
        public required StepperKind Stepping { get; init; }

        /// <summary>The number of rotor slots, not counting the M4's Greek wheel.</summary>
        public int RotorSlots { get; init; } = 3;

        /// <summary>The rotors in the model's rotor box.</summary>
        public required IReadOnlyList<WheelDefinition> Rotors { get; init; }

        /// <summary>The Greek wheels that fit the extra, non-stepping left slot (M4 only); empty otherwise.</summary>
        public IReadOnlyList<WheelDefinition> GreekWheels { get; init; } = Array.Empty<WheelDefinition>();

        /// <summary>The reflectors the model can be fitted with.</summary>
        public required IReadOnlyList<ReflectorDefinition> Reflectors { get; init; }

        /// <summary>Whether the reflector has a ring and can be set to any position.</summary>
        public bool ReflectorSettable { get; init; }

        /// <summary>Whether the stepping mechanism moves the reflector.</summary>
        public bool ReflectorDriven { get; init; }

        /// <summary>Whether the turnover notch is fixed to the rotor body rather than the ring (Enigma D).</summary>
        public bool NotchOnBody { get; init; }

        /// <summary>Whether the model has a plugboard.</summary>
        public bool HasPlugboard { get; init; }

        /// <summary>Whether an Enigma-Uhr can be attached to the plugboard.</summary>
        public bool UhrAllowed { get; init; }

        /// <summary>The most plugboard pairs allowed (0 when there is no plugboard).</summary>
        public int MaxPlugPairs => this.HasPlugboard ? 13 : 0;

        /// <summary>Finds a rotor in the rotor box by name.</summary>
        public WheelDefinition? FindRotor(string? name) => this.Rotors.FirstOrDefault(r => r.Name == name);

        /// <summary>Finds a Greek wheel by name.</summary>
        public WheelDefinition? FindGreekWheel(string? name) => this.GreekWheels.FirstOrDefault(r => r.Name == name);

        /// <summary>Finds a reflector by name.</summary>
        public ReflectorDefinition? FindReflector(string? name) => this.Reflectors.FirstOrDefault(r => r.Name == name);

        /// <summary>
        /// The number of wheels in <c>EnigmaMachineSetting.Rotors</c> for this model with the given reflector:
        /// the rotor slots, plus the Greek wheel unless the UKW-D has replaced it.
        /// </summary>
        public int WheelCount(string? reflectorName)
        {
            bool greek = this.GreekWheels.Count > 0 && this.FindReflector(reflectorName)?.Rewirable != true;
            return this.RotorSlots + (greek ? 1 : 0);
        }
    }
}
