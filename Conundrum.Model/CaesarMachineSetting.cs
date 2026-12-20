namespace Conundrum.Model
{
    [Serializable]
    public class CaesarMachineSetting : CipherSetting, IContainerCollection
    {
        /// <summary>
        /// The <see cref="CipherSetting.Type"/> value identifying Caesar settings.
        /// </summary>
        public const string MachineType = "Caesar";

        /// <summary>
        /// The <see cref="Step"/> of a setting that doesn't give one. Settings from before there was a step moved on by
        /// one letter, so this must never change.
        /// </summary>
        public const int DefaultStep = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="CaesarMachineSetting"/> class with <see cref="CipherSetting.Type"/> set to <see cref="MachineType"/>.
        /// </summary>
        public CaesarMachineSetting()
        {
            this.Type = MachineType;
        }

        /// <summary>
        /// Gets or sets the mapping configuration for the Caesar machine.
        /// </summary>
        public string Map { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the starting position of the Caesar machine.
        /// </summary>
        public char StartingPosition { get; set; } = 'A';

        /// <summary>
        /// Gets or sets how many letters the position moves on before each letter, from 0 to 25. With 0 it stays at
        /// the starting position, which is the classic Caesar cipher.
        /// </summary>
        public int Step { get; set; } = DefaultStep;

        /// <summary>
        /// Characters that pass through unchanged without moving the position on.
        /// </summary>
        public List<char> BypassCharacters { get; set; } = new();
    }
}
