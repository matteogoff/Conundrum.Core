using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Ceasar
{
    public class CeasarMachine : CipherBase, ICipherMachine
    {
        private readonly char[] keyMap;
        private readonly int length;
        private int position;
        private char startingPosition;
        private readonly string name;

        public CeasarMachine(string key, char startingPosition = 'A', string name = "Rotor")
        {
            this.keyMap = key.ToCharArray();
            this.length = key.Length;
            this.startingPosition = startingPosition;
            this.position = startingPosition - 'A';
            this.name = name;
        }

        /// <summary>
        /// Creates a Caesar machine from persisted settings.
        /// </summary>
        /// <param name="settings">The Caesar machine settings.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="settings"/> is <see langword="null"/>.</exception>
        public CeasarMachine(CeasarMachineSetting settings)
            : this((settings ?? throw new ArgumentNullException(nameof(settings))).Map, settings.StartingPosition, settings.Name)
        {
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

            Debug.WriteLine($"CeasarMachine beginning encoding {input}");

            // Rotate the rotors before encoding
            this.Rotate();

            // Encode the character
            int encodedIndex = (inputIndex + this.position) % this.length; // Apply the Caesar cipher shift
            char result = this.keyMap[encodedIndex]; // Map the result back to a character using the keyMap

            Debug.WriteLine($"CeasarMachine completed encoding in {input} out {result}");
            return result;
        }

        /// <summary>
        /// Rotates the position of the character in the key string
        /// </summary>
        public void Rotate()
        {
            this.position = (this.position + 1) % this.length;
        }

        /// <summary>
        /// Resets the Enigma machine to its default settings.
        /// </summary>
        public void Reset()
        {
            Debug.WriteLine("Resetting Enigma machine to default settings.");
            this.position = this.startingPosition - 'A';
        }

        /// <summary>
        /// Returns the settings of the cipher machine.
        /// </summary>
        public ICipherSetting GetSettings()
        {
            // Assuming a basic implementation for demonstration purposes.
            return new CeasarMachineSetting
            {
                Map = new string(this.keyMap),
                Type = CeasarMachineSetting.MachineType,
                StartingPosition = this.startingPosition,
                Name = this.name
            };
        }
        /// <summary>
        /// Lists the current positions of the rotors.
        /// </summary>
        /// <returns>A list of characters where each entry is a Rotors current position.</returns>
        public Dictionary<string, char> GetPositions()
        {
            Dictionary<string, char> result = new Dictionary<string, char>();

            Debug.WriteLine($"Ceasar cipher is at position {this.Position}");
            result.Add("Ceasar", this.Position);
            

            return result;
        }
    }


}
