namespace Conundrum.Model
{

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

        // Simplified collection initialization (IDE0028)
        public List<RotorSetting> Rotors { get; set; } = new();

        // Simplified 'new' expression (IDE0090)
        public ReflectorSetting Reflector { get; set; } = new();

        // Simplified 'new' expression (IDE0090)
        public PlugBoardSetting Plugboard { get; set; } = new();


        public List<char> BypassCharacters { get; set; } = new();


    }
}
