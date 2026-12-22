namespace Conundrum.Crypto
{
    /// <summary>
    /// What to tell a reader about a cipher. It is reference data, as the cipher's alphabets and presets are, so each
    /// cipher's catalog holds one.
    /// </summary>
    /// <param name="Summary">One sentence, for a list of ciphers.</param>
    /// <param name="Description">A short paragraph: what the cipher does, who used it and why it fell.</param>
    public sealed record CipherAbout(string Summary, string Description);
}
