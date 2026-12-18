using System.Diagnostics;
using Conundrum.Crypto;
using Conundrum.Enigma.Catalog;
using Conundrum.Model;

namespace Conundrum.Enigma
{
    /// <summary>
    /// An Enigma machine assembled from parts: plugboard, entry wheel, rotors, reflector and a stepping rule.
    /// </summary>
    /// <remarks>
    /// <para>The signal path is: key → plugboard → entry wheel → rotors right to left → reflector → rotors left
    /// to right → entry wheel → plugboard → lamp. The wheels step before the signal passes.</para>
    /// <para>Rotors are held left to right (slow to fast). Every difference between models lives in the parts
    /// and in the <see cref="EnigmaCatalog"/>; this class has no model-specific code.</para>
    /// </remarks>
    public class EnigmaMachine : CipherBase, ICipherMachine
    {
        private readonly string _name;

        // The settings this machine was built from, if any; used to preserve identity fields in GetSettings.
        private readonly EnigmaMachineSetting? _source;

        private readonly string _model;
        private readonly IEntryWheel _entryWheel;
        private readonly List<Rotor> _rotors;
        private readonly IReflector _reflector;
        private readonly IPlugboard _plugboard;
        private readonly IStepper _stepper;
        private readonly int? _uhrPosition;

        /// <summary>
        /// Creates a custom machine from parts: an alphabetical entry wheel and lever stepping, with every rotor
        /// stepping.
        /// </summary>
        /// <param name="rotors">The rotors, <b>left to right</b>: the last one is the fast rotor.</param>
        /// <param name="reflector">The reflector.</param>
        /// <param name="plugboard">The plugboard, or <see langword="null"/> for none.</param>
        /// <param name="byPassCharacters">Characters that pass through unchanged.</param>
        public EnigmaMachine(List<Rotor> rotors, Reflector reflector, PlugBoard? plugboard, List<char>? byPassCharacters = null)
        {
            if (rotors == null || rotors.Count == 0)
            {
                throw new ArgumentNullException(nameof(rotors));
            }
            ArgumentNullException.ThrowIfNull(reflector);

            this._name = string.Empty;
            this._model = EnigmaModels.Custom;
            this._entryWheel = EntryWheel.Alphabetical;
            this._rotors = rotors;
            this._reflector = reflector;
            this._plugboard = plugboard ?? new PlugBoard();
            this._stepper = Steppers.Lever;
            if (byPassCharacters != null)
            {
                this.ByPassCharacters.AddRange(byPassCharacters);
            }
        }

        /// <summary>
        /// Builds a machine from persisted settings. A legacy setting (no model) is upgraded first; see
        /// <see cref="EnigmaSettingUpgrader"/>.
        /// </summary>
        /// <param name="settings">The settings.</param>
        /// <exception cref="ArgumentNullException">Thrown when the settings, rotors or reflector are missing.</exception>
        /// <exception cref="ArgumentException">Thrown when the type is wrong or the settings are invalid for the model.</exception>
        public EnigmaMachine(EnigmaMachineSetting settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }
            else if (settings.Rotors == null || settings.Rotors.Count == 0)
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

            var errors = EnigmaSettingValidator.ValidateMachine(settings);
            if (errors.Count > 0)
            {
                throw new ArgumentException(string.Join(" ", errors), nameof(settings));
            }

            var current = EnigmaSettingUpgrader.Upgrade(settings);
            this._source = settings;
            this._name = settings.Name;
            this._model = current.Model!;
            this._uhrPosition = current.Uhr?.Position;

            var definition = EnigmaCatalog.Find(current.Model);
            if (definition == null)
            {
                this._entryWheel = EntryWheel.Alphabetical;
                this._rotors = current.Rotors.Select(r => new Rotor(r)).ToList();
                this._reflector = new Reflector(current.Reflector);
                this._stepper = Steppers.Lever;
            }
            else
            {
                this._entryWheel = new EntryWheel(definition.EntryWheel);
                this._rotors = BuildRotors(definition, current);
                var reflector = definition.FindReflector(current.Reflector.Name)!;
                var map = reflector.Rewirable ? UkwD.Wiring(current.Reflector.Pairs) : reflector.Wiring;
                this._reflector = new Reflector(current.Reflector, map, definition.ReflectorSettable, definition.ReflectorDriven);
                this._stepper = Steppers.For(definition.Stepping);
            }

            this._plugboard = current.Uhr != null
                ? new UhrPlugboard(current.Plugboard?.Pairs ?? new List<string>(), current.Uhr.Position)
                : new PlugBoard(current.Plugboard);

            if (current.BypassCharacters != null)
            {
                this.ByPassCharacters.AddRange(current.BypassCharacters);
            }
        }

        /// <summary>
        /// Gets the model id, such as <see cref="EnigmaModels.EnigmaI"/> or <see cref="EnigmaModels.Custom"/>.
        /// </summary>
        public string Model => this._model;

        /// <summary>
        /// Gets the rotor window letters, left to right.
        /// </summary>
        public string Positions => new string(this._rotors.Select(r => r.Position).ToArray());

        /// <summary>
        /// Gets the reflector's window letter when it is settable; otherwise <see langword="null"/>.
        /// </summary>
        public char? ReflectorPosition => this._reflector.IsSettable ? this._reflector.Position : null;

        /// <summary>
        /// Encodes a single character. The machine is reciprocal: a reset machine decodes its own output.
        /// </summary>
        /// <param name="input">An upper-case letter A–Z, or a bypass character.</param>
        /// <returns>The lamp that lights, or the bypass character unchanged.</returns>
        /// <exception cref="ArgumentException">Thrown for any other character.</exception>
        public char Encode(char input)
        {
            return this.EncodeTraced(input).Output;
        }

        /// <summary>
        /// Encodes a single character and reports what moved and the letter after every part of the signal path.
        /// </summary>
        /// <param name="input">An upper-case letter A–Z, or a bypass character.</param>
        /// <returns>The traced key press.</returns>
        /// <exception cref="ArgumentException">Thrown when the character is neither a letter A–Z nor a bypass character.</exception>
        public EncodeStep EncodeTraced(char input)
        {
            if (this.ByPassCharacters.Contains(input))
            {
                Debug.WriteLine($"Bypassing character {input}");
                return new EncodeStep(input, input, this.Positions, this.ReflectorPosition,
                    new StepResult(Array.Empty<int>(), false, false), Array.Empty<SignalStage>());
            }

            if (!Alphabet.IsLetter(input))
            {
                throw new ArgumentException($"Character '{input}' is not an uppercase letter A-Z or a bypass character.", nameof(input));
            }

            Debug.WriteLine($"EnigmaMachine beginning encoding {input}");
            var stepping = this.Rotate();
            var path = new List<SignalStage>(2 * this._rotors.Count + 5);

            char ch = this._plugboard.Forward(input);
            path.Add(new SignalStage(SignalPart.Plugboard, "Plugboard", null, ch, false));
            ch = this._entryWheel.In(ch);
            path.Add(new SignalStage(SignalPart.EntryWheel, "ETW", null, ch, false));

            for (int i = this._rotors.Count - 1; i >= 0; i--)
            {
                ch = this._rotors[i].Forward(ch);
                path.Add(new SignalStage(SignalPart.Rotor, this._rotors[i].Name, i, ch, false));
            }

            ch = this._reflector.Reflect(ch);
            path.Add(new SignalStage(SignalPart.Reflector, this._reflector.Name, null, ch, false));

            for (int i = 0; i < this._rotors.Count; i++)
            {
                ch = this._rotors[i].Backward(ch);
                path.Add(new SignalStage(SignalPart.Rotor, this._rotors[i].Name, i, ch, true));
            }

            ch = this._entryWheel.Out(ch);
            path.Add(new SignalStage(SignalPart.EntryWheel, "ETW", null, ch, true));
            ch = this._plugboard.Backward(ch);
            path.Add(new SignalStage(SignalPart.Plugboard, "Plugboard", null, ch, true));

            Debug.WriteLine($"EnigmaMachine completed encoding in {input} out {ch}");
            return new EncodeStep(input, ch, this.Positions, this.ReflectorPosition, stepping, path);
        }

        /// <summary>
        /// Steps the wheels as one key press would, without passing a signal.
        /// </summary>
        /// <returns>What moved.</returns>
        public StepResult Rotate()
        {
            return this._stepper.Advance(this._rotors, this._reflector);
        }

        /// <summary>
        /// Returns every rotor, and a driven reflector, to its starting position.
        /// </summary>
        public void Reset()
        {
            Debug.WriteLine("Resetting Enigma machine to default settings.");
            foreach (var rotor in this._rotors)
            {
                rotor.Reset();
            }
            this._reflector.Reset();
        }

        /// <summary>
        /// Gets the settings of the cipher machine.
        /// </summary>
        /// <returns>The current settings, in the current shape (model set, rotors left to right). Identity fields
        /// (Id, Date, Summary, OwnerUserId, Revision) are carried over from the settings the machine was built
        /// from, so the result can be persisted as an update.</returns>
        public ICipherSetting GetSettings()
        {
            return new EnigmaMachineSetting
            {
                Id = this._source?.Id,
                Date = this._source?.Date ?? default,
                Summary = this._source?.Summary,
                OwnerUserId = this._source?.OwnerUserId,
                Revision = this._source?.Revision ?? 1,
                Name = this._name,
                Model = this._model,
                Rotors = this._rotors.Select(r => r.GetSettings()).ToList(),
                Reflector = this._reflector.GetSettings(),
                Plugboard = this._plugboard.GetSettings(),
                Uhr = this._uhrPosition is int position ? new UhrSetting { Position = position } : null,
                BypassCharacters = new List<char>(this.ByPassCharacters),
            };
        }

        /// <summary>
        /// Lists the current positions of the wheels.
        /// </summary>
        /// <returns>Each rotor's window letter keyed by <c>"{index}:{name}"</c>, indexed left to right so rotors
        /// sharing a name stay distinct; plus <c>"Reflector:{name}"</c> for a settable reflector.</returns>
        public Dictionary<string, char> GetPositions()
        {
            var result = new Dictionary<string, char>();
            for (int i = 0; i < this._rotors.Count; i++)
            {
                var rotor = this._rotors[i];
                Debug.WriteLine($"Rotor {rotor.Name} is at position {rotor.Position}");
                result.Add($"{i}:{rotor.Name}", rotor.Position);
            }
            if (this._reflector.IsSettable)
            {
                result.Add($"Reflector:{this._reflector.Name}", this._reflector.Position);
            }
            return result;
        }

        private static List<Rotor> BuildRotors(EnigmaModelDefinition definition, EnigmaMachineSetting current)
        {
            bool hasGreek = current.Rotors.Count > definition.RotorSlots;
            var rotors = new List<Rotor>(current.Rotors.Count);
            for (int i = 0; i < current.Rotors.Count; i++)
            {
                var setting = current.Rotors[i];
                bool greek = hasGreek && i == 0;
                var wheel = greek ? definition.FindGreekWheel(setting.Name)! : definition.FindRotor(setting.Name)!;
                rotors.Add(new Rotor(setting, wheel.Wiring, wheel.Turnovers, steps: !greek, definition.NotchOnBody));
            }
            return rotors;
        }
    }
}
