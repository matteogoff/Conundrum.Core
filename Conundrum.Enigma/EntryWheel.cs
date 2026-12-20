using Conundrum.Crypto;

namespace Conundrum.Enigma
{
    /// <summary>
    /// The entry wheel (Eintrittswalze, ETW): how the keyboard and lamps connect to the rotor contacts.
    /// </summary>
    public interface IEntryWheel
    {
        /// <summary>The wiring in Crypto Museum form: the key wired to contact A, B, C… in order.</summary>
        string Wiring { get; }

        /// <summary>The contact (as a letter A–Z) that a key from the keyboard side reaches.</summary>
        char In(char key);

        /// <summary>The key (lamp) that a contact on the rotor side lights.</summary>
        char Out(char contact);
    }

    /// <summary>
    /// An entry wheel defined by its wiring. The military machines are wired alphabetically, the commercial
    /// line in keyboard order (QWERTZ), and the Enigma T has its own order.
    /// </summary>
    public sealed class EntryWheel : IEntryWheel
    {
        /// <summary>Alphabetical wiring, used by the Enigma I, M3 and M4.</summary>
        public const string AlphabeticalWiring = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        /// <summary>Keyboard-order wiring, used by the commercial machines, the Railway Enigma and the Zählwerk G.</summary>
        public const string KeyboardWiring = "QWERTZUIOASDFGHJKPYXCVBNML";

        /// <summary>The Enigma T (Tirpitz) wiring.</summary>
        public const string TirpitzWiring = "KZROUQHYAIGBLWVSTDXFPNMCJE";

        /// <summary>The alphabetical entry wheel.</summary>
        public static readonly EntryWheel Alphabetical = new(AlphabeticalWiring);

        // keyToContact[key] = contact; Wiring[contact] = key.
        private readonly int[] _keyToContact;

        /// <summary>
        /// Creates an entry wheel.
        /// </summary>
        /// <param name="wiring">The key wired to contact A, B, C… in order (Crypto Museum form).</param>
        /// <exception cref="ArgumentException">Thrown when the wiring is not a permutation of A–Z.</exception>
        public EntryWheel(string wiring)
        {
            var (_, inverse) = Wirings.Tables(wiring, "the entry wheel");
            this.Wiring = wiring;
            this._keyToContact = inverse;
        }

        /// <inheritdoc />
        public string Wiring { get; }

        /// <inheritdoc />
        public char In(char key) => Alphabet.Letter(this._keyToContact[Alphabet.Index(key)]);

        /// <inheritdoc />
        public char Out(char contact) => this.Wiring[Alphabet.Index(contact)];
    }
}
