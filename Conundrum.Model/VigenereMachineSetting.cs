namespace Conundrum.Model
{
    /// <summary>
    /// A Vigenère key: which variant of the cipher, and the key word.
    /// </summary>
    [Serializable]
    public class VigenereMachineSetting : CipherSetting, IContainerCollection
    {
        /// <summary>
        /// The <see cref="CipherSetting.Type"/> value identifying Vigenère settings. It has no accent, and it is stored
        /// data, so it must never change.
        /// </summary>
        public const string MachineType = "Vigenere";

        /// <summary>
        /// Initializes a new instance of the <see cref="VigenereMachineSetting"/> class with <see cref="CipherSetting.Type"/> set to <see cref="MachineType"/>.
        /// </summary>
        public VigenereMachineSetting()
        {
            this.Type = MachineType;
        }

        /// <summary>
        /// Gets or sets the id of the variant in Core's catalog, such as <c>"Beaufort"</c>.
        /// </summary>
        public string Variant { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the key: letters A-Z, or digits for a variant that takes a number.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the alphabet the cipher counts along: the 26 letters, each once, in any order. Only a variant
        /// with a mixed alphabet has one; <see langword="null"/> for the rest, which count along A to Z. A setting stored
        /// before there was an alphabet has none, and means what it always did.
        /// </summary>
        public string? Alphabet { get; set; }

        /// <summary>
        /// Characters that pass through unchanged without using up a letter of the key.
        /// </summary>
        public List<char> BypassCharacters { get; set; } = new();
    }
}
