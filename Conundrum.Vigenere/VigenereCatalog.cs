using Conundrum.Crypto;

namespace Conundrum.Vigenere
{
    /// <summary>
    /// The variant ids stored in <c>VigenereMachineSetting.Variant</c>.
    /// </summary>
    public static class VigenereVariants
    {
        /// <summary>The cipher as it is usually taught: the letter plus the key.</summary>
        public const string Vigenere = "Vigenere";

        /// <summary>A Vigenère whose key is a number.</summary>
        public const string Gronsfeld = "Gronsfeld";

        /// <summary>The key minus the letter, which decodes itself.</summary>
        public const string Beaufort = "Beaufort";

        /// <summary>The letter minus the key.</summary>
        public const string VariantBeaufort = "VariantBeaufort";

        /// <summary>A Vigenère whose key carries on with the message.</summary>
        public const string Autokey = "Autokey";

        /// <summary>Thirteen alphabets, each shared by two key letters, which decodes itself.</summary>
        public const string Porta = "Porta";

        /// <summary>A Vigenère that counts along a mixed alphabet.</summary>
        public const string QuagmireIII = "QuagmireIII";
    }

    /// <summary>
    /// Everything that distinguishes one variant from another. The machine itself has no code for any of them.
    /// </summary>
    /// <param name="Id">The value for <c>VigenereMachineSetting.Variant</c>.</param>
    /// <param name="Name">The display name.</param>
    /// <param name="Description">What it does.</param>
    /// <param name="LetterRule">How the key changes a letter.</param>
    /// <param name="KeyRule">Where the key comes from after the key word.</param>
    /// <param name="KeyCharacters">The characters a key may have, in order: the first one shifts by 0. With a mixed
    /// alphabet a key letter shifts by its place in that alphabet instead.</param>
    /// <param name="ExampleKey">A key to start a new setting from.</param>
    /// <param name="Reciprocal">Whether encoding a message twice gives it back, so that the direction makes no difference.</param>
    /// <param name="ExampleAlphabet">An alphabet to start a new setting from, for a variant that counts along the
    /// setting's own alphabet; <see langword="null"/> for one that counts along A to Z.</param>
    public sealed record VigenereVariantDefinition(
        string Id,
        string Name,
        string Description,
        LetterRuleKind LetterRule,
        KeyRuleKind KeyRule,
        string KeyCharacters,
        string ExampleKey,
        bool Reciprocal,
        string? ExampleAlphabet = null)
    {
        /// <summary>
        /// Whether the variant counts along the alphabet in <c>VigenereMachineSetting.Alphabet</c>, for the letters of
        /// the message and of the key alike. A setting of any other variant has no alphabet.
        /// </summary>
        public bool MixedAlphabet => this.ExampleAlphabet != null;
    }

    /// <summary>
    /// The variants of the Vigenère cipher.
    /// </summary>
    public static class VigenereCatalog
    {
        /// <summary>
        /// The most characters a key may have. The upcoming key is as long as the key, and a client keeps a copy of it
        /// for each letter that can be undone.
        /// </summary>
        public const int MaxKeyLength = 40;

        /// <summary>
        /// What to tell a reader about the cipher.
        /// </summary>
        public static CipherAbout About { get; } = new(
            "A key word changes the shift with every letter.",
            "A Vigenère cipher is a Caesar cipher whose shift changes with every letter. Each letter of a key word is one " +
            "shift, and the word repeats. Giovan Battista Bellaso described it in 1553, and it was later credited to " +
            "Blaise de Vigenère. For three centuries nobody published a way to break it. In 1863 Friedrich Kasiski " +
            "showed that repeats in the ciphertext give away the length of the key.");

        /// <summary>
        /// Every variant, in display order. A new setting starts from the first.
        /// </summary>
        public static IReadOnlyList<VigenereVariantDefinition> Variants { get; } = Array.AsReadOnly(new VigenereVariantDefinition[]
        {
            new(VigenereVariants.Vigenere, "Vigenère", "Each letter of the key shifts one letter of the message, then the key starts again.",
                LetterRuleKind.LetterPlusKey, KeyRuleKind.Repeat, Alphabet.Letters, "LEMON", Reciprocal: false),
            new(VigenereVariants.Gronsfeld, "Gronsfeld", "A Vigenère whose key is a number: each digit is a shift from 0 to 9.",
                LetterRuleKind.LetterPlusKey, KeyRuleKind.Repeat, "0123456789", "31415", Reciprocal: false),
            new(VigenereVariants.Beaufort, "Beaufort", "Subtracts each letter from the key. The same steps encrypt and decrypt.",
                LetterRuleKind.KeyMinusLetter, KeyRuleKind.Repeat, Alphabet.Letters, "FORTIFICATION", Reciprocal: true),
            new(VigenereVariants.VariantBeaufort, "Variant Beaufort", "Subtracts the key from each letter: a Vigenère run backwards.",
                LetterRuleKind.LetterMinusKey, KeyRuleKind.Repeat, Alphabet.Letters, "APPLE", Reciprocal: false),
            new(VigenereVariants.Autokey, "Autokey", "After the key, the message itself is the key, so the key never repeats.",
                LetterRuleKind.LetterPlusKey, KeyRuleKind.ContinueWithMessage, Alphabet.Letters, "QUEENLY", Reciprocal: false),
            new(VigenereVariants.Porta, "Porta", "Each pair of key letters swaps the two halves of the alphabet a different way. The same steps encrypt and decrypt.",
                LetterRuleKind.SwapHalves, KeyRuleKind.Repeat, Alphabet.Letters, "PORTA", Reciprocal: true),
            new(VigenereVariants.QuagmireIII, "Quagmire III", "A Vigenère that counts along a mixed alphabet instead of A to Z. The Kryptos sculpture uses this one.",
                LetterRuleKind.LetterPlusKey, KeyRuleKind.Repeat, Alphabet.Letters, "PALIMPSEST", Reciprocal: false,
                ExampleAlphabet: "KRYPTOSABCDEFGHIJLMNQUVWXZ"),
        });

        /// <summary>
        /// Finds a variant by id.
        /// </summary>
        /// <param name="id">The variant id, such as <see cref="VigenereVariants.Beaufort"/>.</param>
        /// <returns>The variant, or <see langword="null"/> when there is none with that id.</returns>
        public static VigenereVariantDefinition? Find(string? id) => Variants.FirstOrDefault(v => v.Id == id);
    }
}
