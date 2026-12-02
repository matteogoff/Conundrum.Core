
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Enigma
{

    // Represents an Enigma machine, a cipher device used for encoding and decoding messages.
    public class EnigmaMachine : CipherBase, ICipherMachine
    {
        private readonly string _name;

        // The settings this machine was built from, if any; used to preserve identity fields in GetSettings.
        private readonly EnigmaMachineSetting? _source;

        // List of rotors used in the Enigma machine for encoding.
        private readonly List<Rotor> _rotors;

        // Reflector used to reverse the signal during encoding.
        private readonly Reflector _reflector;

        // Plugboard configuration for swapping characters before and after encoding.
        private readonly PlugBoard _plugboard;

        // Constructor to initialize the Enigma machine with rotors, reflector, and plugboard settings.
        public EnigmaMachine(List<Rotor> rotors, Reflector reflector, PlugBoard? plugboard, List<char>? byPassCharacters = null)
        {
            if(rotors == null || rotors.Count == 0)
            {
                throw new ArgumentNullException(nameof(rotors));
            }
            else if (reflector == null)
            {
                throw new ArgumentNullException(nameof(reflector));
            }

            _name = string.Empty;
            _rotors = rotors;
            _reflector = reflector;

            if (plugboard != null)
            {
                _plugboard = plugboard;
            }
            else
            {
                _plugboard = new PlugBoard();
            }
            if (byPassCharacters != null)
            {
                this.ByPassCharacters.AddRange(byPassCharacters);
            }
        }

        public EnigmaMachine(EnigmaMachineSetting settings)
        {
            if(settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }
            else if(settings.Rotors == null || settings.Rotors.Count == 0)
            {
                throw new ArgumentNullException(nameof(settings.Rotors));
            }
            else if (settings.Reflector == null)
            {
                throw new ArgumentNullException(nameof(settings.Reflector));
            }
            else if (settings.Type != EnigmaMachineSetting.MachineType)
            {
                throw new ArgumentException($"Expected setting type '{EnigmaMachineSetting.MachineType}' but was '{settings.Type}'.", nameof(settings));
            }

            this._source = settings;
            this._name = settings.Name;
            this._rotors = new List<Rotor>();
            foreach (var rotor in settings.Rotors)
            {
                this._rotors.Add(new Rotor(rotor));
            }

            this._reflector = new Reflector(settings.Reflector);

            this._plugboard = new PlugBoard(settings.Plugboard);

            if (settings.BypassCharacters != null)
            {
                this.ByPassCharacters.AddRange(settings.BypassCharacters);
            }
        }

        // Encodes a single character using the Enigma machine's configuration.
        public char Encode(char input)
        {
            if(this.ByPassCharacters.Contains(input))
            {
                Debug.WriteLine($"Bypassing character {input}");
                return input;
            }

            if (input < 'A' || input > 'Z')
            {
                throw new ArgumentException($"Character '{input}' is not an uppercase letter A-Z or a bypass character.", nameof(input));
            }

            Debug.WriteLine($"EnigmaMachine beginning encoding {input}");

            // Rotate the rotors before encoding.
            this.Rotate();

            // Pass the input character through the plugboard if configured.
            char ch = _plugboard.Map(input);

            // Forward pass through all rotors.
            foreach (var rotor in _rotors)
            {
                ch = rotor.Forward(ch);
            }

            // Reflect the character using the reflector.
            ch = _reflector.Reflect(ch);

            // Backward pass through all rotors in reverse order.
            for (int i = _rotors.Count - 1; i >= 0; i--)
            {
                ch = _rotors[i].Backward(ch);
            }

            // Pass the output character through the plugboard if configured.
            char result = _plugboard.Map(ch);

            Debug.WriteLine($"EnigmaMachine completed encoding in {input} out {result}");
            return result;
        }

        /// <summary>
        /// Rotates the rotors of the Enigma machine.
        /// Each rotor rotates one position, and if a rotor reaches its notch, the next rotor rotates.
        /// </summary>
        public void Rotate()
        {
            for (int i = 0; i < _rotors.Count; i++)
            {
                // Stop rotating if the current rotor does not reach its notch.
                if (!_rotors[i].Rotate())
                    break;
            }
        }

        /// <summary>
        /// Resets the Enigma machine to its default settings.
        /// This includes resetting all rotors to their original positions.
        /// </summary>
        public void Reset()
        {
            Debug.WriteLine("Resetting Enigma machine to default settings.");
            foreach (var rotor in _rotors)
            {
                rotor.Reset();
            }
        }

        /// <summary>
        /// Gets the settings of the cipher machine.
        /// </summary>
        /// <returns>A data model of the cipher machines current settings. Identity fields (Id, Date, Summary)
        /// are carried over from the settings the machine was built from, so the result can be persisted as an update.</returns>
        public ICipherSetting GetSettings()
        {
            var settings = new EnigmaMachineSetting
            {
                Id = this._source?.Id,
                Date = this._source?.Date ?? default,
                Summary = this._source?.Summary,
                Name = this._name,
                Rotors = this._rotors.Select(r => r.GetSettings()).ToList(),
                Reflector = this._reflector.GetSettings(),
                Plugboard = this._plugboard.GetSettings(),
                BypassCharacters = new List<char>(this.ByPassCharacters)
            };
            return settings;
        }

        /// <summary>
        /// Lists the current positions of the rotors.
        /// </summary>
        /// <returns>Each rotor's current position, keyed by <c>"{index}:{name}"</c> so rotors sharing a name stay distinct.</returns>
        public Dictionary<string, char> GetPositions()
        {
            Dictionary<string, char> result = new Dictionary<string, char>();
            for (int i = 0; i < _rotors.Count; i++)
            {
                var rotor = _rotors[i];
                Debug.WriteLine($"Rotor {rotor.Name} is at position {rotor.Position}");
                result.Add($"{i}:{rotor.Name}", rotor.Position);
            }

            return result;
        }

    }

}
