using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Caesar
{
    /// <summary>
    /// A Caesar cipher: a substitution whose shift moves on by a fixed step before every letter. A step of 0 is the
    /// classic cipher, whose shift stays where it is.
    /// </summary>
    /// <remarks>
    /// The cipher is not reciprocal. To read a message, <see cref="Decode"/> it with a machine set to the starting
    /// position it was encoded from.
    /// </remarks>
    public class CaesarMachine : CipherBase, ICipherMachine
    {
        // The settings this machine was built from, if any; used to preserve identity fields in GetSettings.
        private readonly CaesarMachineSetting? source;

        private readonly char[] keyMap;
        private readonly int length;
        private readonly int step;
        private int position;
        private char startingPosition;
        private readonly string name;

        /// <summary>
        /// Creates a Caesar machine from a key.
        /// </summary>
        /// <param name="key">The substitution alphabet. The machine takes the letters from <c>A</c> up to the key's length.</param>
        /// <param name="startingPosition">The letter the shift starts from; <c>A</c> is no shift.</param>
        /// <param name="name">The name of the machine.</param>
        /// <param name="step">How many letters the position moves on before each letter, from 0 to 25.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="key"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown if the key is empty or repeats a character (it could not be
        /// decoded), or the starting position is outside the alphabet.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the step is outside 0–25.</exception>
        public CaesarMachine(string key, char startingPosition = 'A', string name = "Rotor", int step = CaesarMachineSetting.DefaultStep)
        {
            ArgumentException.ThrowIfNullOrEmpty(key);
            if (key.Distinct().Count() != key.Length)
            {
                throw new ArgumentException("The key must not repeat a character.", nameof(key));
            }
            if (startingPosition < 'A' || startingPosition - 'A' >= key.Length)
            {
                throw new ArgumentException($"Starting position '{startingPosition}' is outside the key alphabet.", nameof(startingPosition));
            }
            ArgumentOutOfRangeException.ThrowIfNegative(step);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(step, Alphabet.Length);

            this.keyMap = key.ToCharArray();
            this.length = key.Length;
            this.startingPosition = startingPosition;
            this.position = startingPosition - 'A';
            this.name = name;
            this.step = step;
        }

        /// <summary>
        /// Creates a Caesar machine from persisted settings.
        /// </summary>
        /// <param name="settings">The Caesar machine settings.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="settings"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown if the type is not <see cref="CaesarMachineSetting.MachineType"/>
        /// or the settings break a rule of <see cref="CaesarSettingValidator"/> (other than the name).</exception>
        public CaesarMachine(CaesarMachineSetting settings)
            : this(EnsureValid(settings).Map, settings.StartingPosition, settings.Name, settings.Step)
        {
            this.source = settings;
            if (settings.BypassCharacters != null)
            {
                this.ByPassCharacters.AddRange(settings.BypassCharacters);
            }
        }

        #region Properties

        /// <summary>
        /// Gets the current position of the cipher machine.
        /// </summary>
        public char Position
        {
            get => (char)(this.position + 'A');
        }

        #endregion Properties

        /// <summary>
        /// Moves the position on by the step, then encodes a letter.
        /// </summary>
        /// <param name="input">A letter of the alphabet, or a bypass character.</param>
        /// <returns>The encoded letter, or the bypass character unchanged.</returns>
        /// <exception cref="ArgumentException">Thrown when the character is neither in the alphabet nor a bypass character.</exception>
        public char Encode(char input)
        {
            if (this.ByPassCharacters.Contains(input))
            {
                Debug.WriteLine($"Bypassing character {input}");
                return input;
            }

            int inputIndex = input - 'A'; // Convert input character to its index in the alphabet
            if (inputIndex < 0 || inputIndex >= this.length)
            {
                throw new ArgumentException($"Character '{input}' is outside the key alphabet and is not a bypass character.", nameof(input));
            }

            Debug.WriteLine($"CaesarMachine beginning encoding {input}");

            // Rotate the rotors before encoding
            this.Rotate();

            // Encode the character
            int encodedIndex = (inputIndex + this.position) % this.length; // Apply the Caesar cipher shift
            char result = this.keyMap[encodedIndex]; // Map the result back to a character using the keyMap

            Debug.WriteLine($"CaesarMachine completed encoding in {input} out {result}");
            return result;
        }

        /// <summary>
        /// Moves the position on by the step, then decodes a letter: the inverse of <see cref="Encode"/> from the same position.
        /// </summary>
        /// <param name="input">A character of the key, or a bypass character.</param>
        /// <returns>The decoded letter, or the bypass character unchanged.</returns>
        /// <exception cref="ArgumentException">Thrown when the character is neither in the key nor a bypass character.</exception>
        public char Decode(char input)
        {
            if (this.ByPassCharacters.Contains(input))
            {
                Debug.WriteLine($"Bypassing character {input}");
                return input;
            }

            int encodedIndex = Array.IndexOf(this.keyMap, input);
            if (encodedIndex < 0)
            {
                throw new ArgumentException($"Character '{input}' is not in the key and is not a bypass character.", nameof(input));
            }

            Debug.WriteLine($"CaesarMachine beginning decoding {input}");

            // The position moves on before each letter, exactly as it does when encoding
            this.Rotate();

            // Undo the shift that Encode applied; adding the length keeps the index from going negative
            int inputIndex = (encodedIndex - this.position + this.length) % this.length;
            char result = (char)('A' + inputIndex);

            Debug.WriteLine($"CaesarMachine completed decoding in {input} out {result}");
            return result;
        }

        /// <summary>
        /// Moves the position on by the step.
        /// </summary>
        public void Rotate()
        {
            this.position = (this.position + this.step) % this.length;
        }

        /// <summary>
        /// Returns the machine to its starting position.
        /// </summary>
        public void Reset()
        {
            Debug.WriteLine("Resetting Caesar machine to its starting position.");
            this.position = this.startingPosition - 'A';
        }

        /// <summary>
        /// Returns the settings of the cipher machine, with the starting position it was given.
        /// </summary>
        /// <returns>A new setting. It keeps the id, date, summary, owner and revision of the setting the machine was
        /// built from, so it saves as an update.</returns>
        public ICipherSetting GetSettings()
        {
            return new CaesarMachineSetting
            {
                Id = this.source?.Id,
                Date = this.source?.Date ?? default,
                Summary = this.source?.Summary,
                OwnerUserId = this.source?.OwnerUserId,
                Revision = this.source?.Revision ?? 1,
                Map = new string(this.keyMap),
                Type = CaesarMachineSetting.MachineType,
                StartingPosition = this.startingPosition,
                Step = this.step,
                Name = this.name,
                BypassCharacters = new List<char>(this.ByPassCharacters)
            };
        }

        /// <summary>
        /// Lists the current positions of the rotors.
        /// </summary>
        /// <returns>A list of characters where each entry is a Rotors current position.</returns>
        public Dictionary<string, char> GetPositions()
        {
            Dictionary<string, char> result = new Dictionary<string, char>();

            Debug.WriteLine($"Caesar cipher is at position {this.Position}");
            result.Add("Caesar", this.Position);


            return result;
        }

        private static CaesarMachineSetting EnsureValid(CaesarMachineSetting settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            if (settings.Type != CaesarMachineSetting.MachineType)
            {
                throw new ArgumentException($"Settings type '{settings.Type}' is not '{CaesarMachineSetting.MachineType}'.", nameof(settings));
            }

            var errors = CaesarSettingValidator.ValidateMachine(settings);
            if (errors.Count > 0)
            {
                throw new ArgumentException(string.Join(" ", errors), nameof(settings));
            }
            return settings;
        }
    }


}
