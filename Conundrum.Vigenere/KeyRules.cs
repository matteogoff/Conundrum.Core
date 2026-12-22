namespace Conundrum.Vigenere
{
    /// <summary>
    /// Where the key comes from once every letter of the key word has been used.
    /// </summary>
    public enum KeyRuleKind
    {
        /// <summary>The key word starts again.</summary>
        Repeat,

        /// <summary>The plaintext of the message follows the key word: Autokey.</summary>
        ContinueWithMessage,
    }

    /// <summary>
    /// Chooses the letter that joins the end of the upcoming key when a letter at its front has been used.
    /// </summary>
    public interface IKeyRule
    {
        /// <summary>The kind this rule implements.</summary>
        KeyRuleKind Kind { get; }

        /// <summary>The next letter for the end of the upcoming key.</summary>
        /// <param name="used">The letter of the key that was just used.</param>
        /// <param name="plaintext">The plaintext letter it was used on, whether the machine is encoding or decoding.</param>
        char Next(char used, char plaintext);
    }

    /// <summary>
    /// Finds the key rule for a <see cref="KeyRuleKind"/>.
    /// </summary>
    public static class KeyRules
    {
        private static readonly IKeyRule[] All = { new RepeatKeyRule(), new ContinueWithMessageRule() };

        /// <summary>Returns the rule for a kind.</summary>
        public static IKeyRule For(KeyRuleKind kind) => All.FirstOrDefault(r => r.Kind == kind)
            ?? throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown key rule.");
    }

    /// <summary>Puts the used letter back at the end, so the key word goes round.</summary>
    public sealed class RepeatKeyRule : IKeyRule
    {
        /// <inheritdoc />
        public KeyRuleKind Kind => KeyRuleKind.Repeat;

        /// <inheritdoc />
        public char Next(char used, char plaintext) => used;
    }

    /// <summary>Adds the plaintext letter instead, so the key never repeats.</summary>
    public sealed class ContinueWithMessageRule : IKeyRule
    {
        /// <inheritdoc />
        public KeyRuleKind Kind => KeyRuleKind.ContinueWithMessage;

        /// <inheritdoc />
        public char Next(char used, char plaintext) => plaintext;
    }
}
