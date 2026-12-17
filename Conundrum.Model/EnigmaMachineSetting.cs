namespace Conundrum.Model
{
    /// <summary>
    /// The persisted settings of an Enigma machine: the model, the wheels, the reflector, the plugboard and,
    /// optionally, an Enigma-Uhr.
    /// </summary>
    /// <remarks>
    /// <para><b>Rotor order.</b> When <see cref="Model"/> is set, <see cref="Rotors"/> runs <b>left to right</b>
    /// (slow to fast), the order of a key sheet; on the M4 the Greek wheel comes first. When <see cref="Model"/>
    /// is <see langword="null"/> the setting is in the <i>legacy</i> shape written before machine models existed:
    /// rotors run right to left (<c>Rotors[0]</c> is the fast rotor). The engine upgrades a legacy setting when
    /// it reads one, so new code should always set <see cref="Model"/>.</para>
    /// </remarks>
    [Serializable]
    public class EnigmaMachineSetting : CipherSetting, IContainerCollection
    {
        /// <summary>
        /// The <see cref="CipherSetting.Type"/> value identifying Enigma settings.
        /// </summary>
        public const string MachineType = "Enigma";

        /// <summary>
        /// Initializes a new instance of the <see cref="EnigmaMachineSetting"/> class with <see cref="CipherSetting.Type"/> set to <see cref="MachineType"/>.
        /// </summary>
        public EnigmaMachineSetting()
        {
            this.Type = MachineType;
        }

        /// <summary>
        /// The machine model id from the Enigma catalog (for example <c>"EnigmaI"</c>, <c>"M4"</c> or
        /// <c>"Custom"</c>), or <see langword="null"/> for a legacy setting whose rotors are stored right to left.
        /// </summary>
        public string? Model { get; set; }

        /// <summary>
        /// The rotors: left to right when <see cref="Model"/> is set, right to left for a legacy setting.
        /// </summary>
        public List<RotorSetting> Rotors { get; set; } = new();

        /// <summary>
        /// The reflector (Umkehrwalze).
        /// </summary>
        public ReflectorSetting Reflector { get; set; } = new();

        /// <summary>
        /// The plugboard pairs. With an <see cref="Uhr"/> attached, the order of the pairs, and of the letters
        /// in each pair, is the Uhr cabling (1a-1b … 10a-10b) and matters.
        /// </summary>
        public PlugBoardSetting Plugboard { get; set; } = new();

        /// <summary>
        /// The Enigma-Uhr attached to the plugboard, or <see langword="null"/> for none.
        /// </summary>
        public UhrSetting? Uhr { get; set; }

        /// <summary>
        /// Characters that pass through unchanged without stepping the rotors.
        /// </summary>
        public List<char> BypassCharacters { get; set; } = new();
    }
}
