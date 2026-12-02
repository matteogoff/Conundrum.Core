namespace Conundrum.Model
{
    [Serializable]
    public class CeasarMachineSetting : CipherSetting, IContainerCollection
    {
        /// <summary>
        /// The <see cref="CipherSetting.Type"/> value identifying Caesar settings.
        /// </summary>
        public const string MachineType = "Caesar";

        /// <summary>
        /// Initializes a new instance of the <see cref="CeasarMachineSetting"/> class with <see cref="CipherSetting.Type"/> set to <see cref="MachineType"/>.
        /// </summary>
        public CeasarMachineSetting()
        {
            this.Type = MachineType;
        }

        /// <summary>
        /// Gets or sets the mapping configuration for the Ceasar machine.
        /// </summary>
        public string Map { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the starting position of the Ceasar machine.
        /// </summary>
        public char StartingPosition { get; set; } = 'A';
    }
}
