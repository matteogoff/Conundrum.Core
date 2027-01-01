using Conundrum.Crypto;

namespace Conundrum.Vigenere
{
    /// <summary>
    /// How a letter of the key changes a letter of the message.
    /// </summary>
    public enum LetterRuleKind
    {
        /// <summary>The letter plus the key: Vigenère, Gronsfeld and Autokey.</summary>
        LetterPlusKey,

        /// <summary>The key minus the letter: Beaufort.</summary>
        KeyMinusLetter,

        /// <summary>The letter minus the key: Variant Beaufort.</summary>
        LetterMinusKey,

        /// <summary>The letter changes halves of the alphabet, and two key letters share each way of doing it: Porta.</summary>
        SwapHalves,
    }

    /// <summary>
    /// The sum a variant does on each letter. Letters and keys are numbers from 0; a result may be outside 0–25, and the
    /// machine wraps it.
    /// </summary>
    public interface ILetterRule
    {
        /// <summary>The kind this rule implements.</summary>
        LetterRuleKind Kind { get; }

        /// <summary>Encodes a letter.</summary>
        int Encode(int letter, int key);

        /// <summary>Decodes a letter: the inverse of <see cref="Encode"/> with the same key.</summary>
        int Decode(int letter, int key);
    }

    /// <summary>
    /// Finds the letter rule for a <see cref="LetterRuleKind"/>.
    /// </summary>
    public static class LetterRules
    {
        private static readonly ILetterRule[] All = { new LetterPlusKeyRule(), new KeyMinusLetterRule(), new LetterMinusKeyRule(), new SwapHalvesRule() };

        /// <summary>Returns the rule for a kind.</summary>
        public static ILetterRule For(LetterRuleKind kind) => All.FirstOrDefault(r => r.Kind == kind)
            ?? throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown letter rule.");
    }

    /// <summary>The letter plus the key.</summary>
    public sealed class LetterPlusKeyRule : ILetterRule
    {
        /// <inheritdoc />
        public LetterRuleKind Kind => LetterRuleKind.LetterPlusKey;

        /// <inheritdoc />
        public int Encode(int letter, int key) => letter + key;

        /// <inheritdoc />
        public int Decode(int letter, int key) => letter - key;
    }

    /// <summary>The key minus the letter. Doing it twice gives the letter back, so encoding and decoding are the same.</summary>
    public sealed class KeyMinusLetterRule : ILetterRule
    {
        /// <inheritdoc />
        public LetterRuleKind Kind => LetterRuleKind.KeyMinusLetter;

        /// <inheritdoc />
        public int Encode(int letter, int key) => key - letter;

        /// <inheritdoc />
        public int Decode(int letter, int key) => key - letter;
    }

    /// <summary>The letter minus the key: <see cref="LetterPlusKeyRule"/> run backwards.</summary>
    public sealed class LetterMinusKeyRule : ILetterRule
    {
        /// <inheritdoc />
        public LetterRuleKind Kind => LetterRuleKind.LetterMinusKey;

        /// <inheritdoc />
        public int Encode(int letter, int key) => letter - key;

        /// <inheritdoc />
        public int Decode(int letter, int key) => letter + key;
    }

    /// <summary>
    /// A letter of the first half of the alphabet becomes one of the second half, and the other way round. Two key
    /// letters share a shift, so there are 13 alphabets: the first pair turns the first letter into the fourteenth, the
    /// next pair into the fifteenth, and so on round the second half. Each alphabet is its own inverse, so encoding and
    /// decoding are the same.
    /// </summary>
    public sealed class SwapHalvesRule : ILetterRule
    {
        private const int Half = Alphabet.Length / 2;

        /// <inheritdoc />
        public LetterRuleKind Kind => LetterRuleKind.SwapHalves;

        /// <inheritdoc />
        public int Encode(int letter, int key)
        {
            int shift = key / 2;
            return letter < Half
                ? Half + ((letter + shift) % Half)
                : (letter - shift + Half) % Half;
        }

        /// <inheritdoc />
        public int Decode(int letter, int key) => this.Encode(letter, key);
    }
}
