using System.Diagnostics;
using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Vigenere
{
    /// <summary>
    /// A Vigenère cipher, or one of its relatives: each letter of a key word changes one letter of the message.
    /// </summary>
    /// <remarks>
    /// The variants differ in two parts, the <see cref="ILetterRule"/> and the <see cref="IKeyRule"/>, which the catalog
    /// names. In general the cipher is not reciprocal. To read a message, <see cref="Decode"/> it with a machine that has
    /// the same key. A variant that is reciprocal says so in <see cref="VigenereVariantDefinition.Reciprocal"/>, and
    /// its <see cref="ICipherMachine.Encode"/> and <see cref="Decode"/> do the same.
    /// </remarks>
    public class VigenereMachine : CipherBase, ICipherMachine
    {
        // The settings this machine was built from; used to preserve the key and the identity fields in GetSettings.
        private readonly VigenereMachineSetting source;

        private readonly string key;

        // The letters in the order the cipher counts them: A to Z, or the setting's own alphabet.
        private readonly string letters;

        // The characters of a key in the order of their shifts.
        private readonly string keyCharacters;
        private readonly ILetterRule letterRule;
        private readonly IKeyRule keyRule;
        private readonly Queue<char> upcoming;

        /// <summary>
        /// Creates a Vigenère machine from persisted settings.
        /// </summary>
        /// <param name="settings">The Vigenère machine settings.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="settings"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown if the type is not <see cref="VigenereMachineSetting.MachineType"/>
        /// or the settings break a rule of <see cref="VigenereSettingValidator"/> (other than the name).</exception>
        public VigenereMachine(VigenereMachineSetting settings)
        {
            EnsureValid(settings);
            var variant = VigenereCatalog.Find(settings.Variant)!;

            this.source = settings;
            this.key = settings.Key;
            this.letters = variant.MixedAlphabet ? settings.Alphabet! : Alphabet.Letters;
            this.keyCharacters = variant.MixedAlphabet ? this.letters : variant.KeyCharacters;
            this.letterRule = LetterRules.For(variant.LetterRule);
            this.keyRule = KeyRules.For(variant.KeyRule);
            this.upcoming = new Queue<char>(settings.Key);
            if (settings.BypassCharacters != null)
            {
                this.ByPassCharacters.AddRange(settings.BypassCharacters);
            }
        }

        /// <summary>
        /// Gets the letters of the key in the order they will be used, as many as the key has. A machine whose setting has
        /// this as its key carries on from here.
        /// </summary>
        public string UpcomingKey => string.Concat(this.upcoming);

        /// <summary>
        /// Encodes a letter with the next letter of the key.
        /// </summary>
        /// <param name="input">A letter A–Z, or a bypass character.</param>
        /// <returns>The encoded letter, or the bypass character unchanged.</returns>
        /// <exception cref="ArgumentException">Thrown when the character is neither a letter nor a bypass character.</exception>
        public char Encode(char input)
        {
            if (this.IsBypassed(input))
            {
                return input;
            }

            char result = this.LetterAt(this.letterRule.Encode(this.letters.IndexOf(input), this.NextShift()));
            this.UseKeyLetter(plaintext: input);
            return result;
        }

        /// <summary>
        /// Decodes a letter with the next letter of the key: the inverse of <see cref="Encode"/> from the same place in the key.
        /// </summary>
        /// <param name="input">A letter A–Z, or a bypass character.</param>
        /// <returns>The decoded letter, or the bypass character unchanged.</returns>
        /// <exception cref="ArgumentException">Thrown when the character is neither a letter nor a bypass character.</exception>
        public char Decode(char input)
        {
            if (this.IsBypassed(input))
            {
                return input;
            }

            char result = this.LetterAt(this.letterRule.Decode(this.letters.IndexOf(input), this.NextShift()));
            this.UseKeyLetter(plaintext: result);
            return result;
        }

        /// <summary>
        /// Returns the machine to the start of its key.
        /// </summary>
        public void Reset()
        {
            Debug.WriteLine("Resetting Vigenère machine to the start of its key.");
            this.upcoming.Clear();
            foreach (char letter in this.key)
            {
                this.upcoming.Enqueue(letter);
            }
        }

        /// <summary>
        /// Returns the settings of the cipher machine, with the key it was given.
        /// </summary>
        /// <returns>A new setting. It keeps the id, date, summary, owner and revision of the setting the machine was
        /// built from, so it saves as an update.</returns>
        public ICipherSetting GetSettings()
        {
            return new VigenereMachineSetting
            {
                Id = this.source.Id,
                Date = this.source.Date,
                Name = this.source.Name,
                Summary = this.source.Summary,
                OwnerUserId = this.source.OwnerUserId,
                Revision = this.source.Revision,
                Variant = this.source.Variant,
                Key = this.key,
                Alphabet = this.source.Alphabet,
                BypassCharacters = new List<char>(this.ByPassCharacters),
            };
        }

        /// <summary>
        /// Returns the next letter of the key, under <c>"Vigenere"</c>. The whole state is <see cref="UpcomingKey"/>.
        /// </summary>
        public Dictionary<string, char> GetPositions() => new() { ["Vigenere"] = this.upcoming.Peek() };

        private bool IsBypassed(char input)
        {
            if (this.ByPassCharacters.Contains(input))
            {
                Debug.WriteLine($"Bypassing character {input}");
                return true;
            }
            if (!Alphabet.IsLetter(input))
            {
                throw new ArgumentException($"Character '{input}' is not a letter A-Z and is not a bypass character.", nameof(input));
            }
            return false;
        }

        private int NextShift() => this.keyCharacters.IndexOf(this.upcoming.Peek());

        private char LetterAt(int index) => this.letters[Alphabet.Mod(index)];

        private void UseKeyLetter(char plaintext) => this.upcoming.Enqueue(this.keyRule.Next(this.upcoming.Dequeue(), plaintext));

        private static void EnsureValid(VigenereMachineSetting settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            if (settings.Type != VigenereMachineSetting.MachineType)
            {
                throw new ArgumentException($"Settings type '{settings.Type}' is not '{VigenereMachineSetting.MachineType}'.", nameof(settings));
            }

            var errors = VigenereSettingValidator.ValidateMachine(settings);
            if (errors.Count > 0)
            {
                throw new ArgumentException(string.Join(" ", errors), nameof(settings));
            }
        }
    }
}
