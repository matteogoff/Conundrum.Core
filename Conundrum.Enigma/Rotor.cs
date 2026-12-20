using System.Diagnostics;
using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Enigma
{
    /// <summary>
    /// A cipher rotor (Walze): a fixed wiring on a body that turns, with a lettered ring that can be set
    /// against the wiring.
    /// </summary>
    /// <remarks>
    /// <para>With window position <c>p</c> and ring setting <c>r</c> (both 0-based), the offset is
    /// <c>o = p − r</c>. A signal entering on contact <c>x</c> leaves on <c>W[x + o] − o</c> going forward and
    /// <c>W⁻¹[x + o] − o</c> coming back. The offset applies on entry <i>and</i> exit, on both passes.</para>
    /// <para>The rotor is at its turnover when one of its turnover letters shows in the window: the next key
    /// press then also steps the rotor to its left. On the Enigma D the notch is cut into the rotor body instead
    /// of the letter ring (<see cref="NotchOnBody"/>), so the turnover letter moves with the ring setting.</para>
    /// </remarks>
    public class Rotor
    {
        private readonly int[] _forward;
        private readonly int[] _inverse;
        private readonly char[] _rotorMap;
        private readonly char[] _notches;
        private readonly char _startingPosition;
        private readonly int _ringSetting;
        private readonly string _name;
        private int _position;

        #region cTor

        /// <summary>
        /// Creates a rotor.
        /// </summary>
        /// <param name="wiring">The wiring, a permutation of A–Z.</param>
        /// <param name="notches">The turnover letters (window letters), such as <c>"Q"</c> for rotor I.</param>
        /// <param name="startingPosition">The start position letter.</param>
        /// <param name="name">The rotor's name.</param>
        /// <param name="ringSetting">The ring setting, 0-based (0 is ring A).</param>
        /// <param name="steps">Whether the rotor is moved by the stepping mechanism. The M4's Greek wheel is not.</param>
        /// <param name="notchOnBody">Whether the notch is fixed to the rotor body (Enigma D) rather than the ring.</param>
        /// <exception cref="ArgumentException">Thrown when the wiring, notches, position or ring setting are malformed.</exception>
        public Rotor(string wiring, string notches, char startingPosition = 'A', string name = "Rotor",
            int ringSetting = 0, bool steps = true, bool notchOnBody = false)
            : this(wiring, notches, startingPosition, null, ringSetting, name, steps, notchOnBody)
        {
        }

        /// <summary>
        /// Creates a rotor from persisted settings, using the wiring and turnover letters in the setting.
        /// </summary>
        /// <param name="settings">The rotor settings. When <see cref="RotorSetting.Position"/> is <see langword="null"/>
        /// the rotor starts at <see cref="RotorSetting.StartingPosition"/>; otherwise it resumes at that position.</param>
        public Rotor(RotorSetting settings)
            : this(settings.Map, settings.Notches, settings.StartingPosition, settings.Position, settings.RingSetting,
                  settings.Name, steps: true, notchOnBody: false)
        {
        }

        /// <summary>
        /// Creates a rotor from persisted settings with the wiring and turnovers given by the catalog.
        /// </summary>
        internal Rotor(RotorSetting settings, string wiring, string notches, bool steps, bool notchOnBody)
            : this(wiring, notches, settings.StartingPosition, settings.Position, settings.RingSetting,
                  settings.Name, steps, notchOnBody)
        {
        }

        private Rotor(string wiring, string notches, char startingPosition, int? position, int ringSetting,
            string name, bool steps, bool notchOnBody)
        {
            var label = string.IsNullOrEmpty(name) ? "a rotor" : $"rotor {name}";
            (this._forward, this._inverse) = Wirings.Tables(wiring, label);
            if (notches == null || !notches.All(Alphabet.IsLetter))
            {
                throw new ArgumentException($"The turnover letters of {label} must be letters A-Z.");
            }
            if (!Alphabet.IsLetter(startingPosition))
            {
                throw new ArgumentException($"The starting position of {label} must be a letter A-Z.");
            }
            if (ringSetting is < 0 or >= Alphabet.Length)
            {
                throw new ArgumentException($"The ring setting of {label} must be between 0 and 25.");
            }
            if (position is < 0 or >= Alphabet.Length)
            {
                throw new ArgumentException($"The position of {label} must be between 0 and 25.");
            }

            this._rotorMap = wiring.ToCharArray();
            this._notches = notches.ToCharArray();
            this._startingPosition = startingPosition;
            this._position = position ?? Alphabet.Index(startingPosition);
            this._ringSetting = ringSetting;
            this._name = name ?? string.Empty;
            this.Steps = steps;
            this.NotchOnBody = notchOnBody;
        }

        #endregion cTor

        #region Properties

        /// <summary>
        /// Gets the turnover letters of the rotor.
        /// </summary>
        internal char[] Notches => this._notches;

        /// <summary>
        /// Gets the wiring of the rotor.
        /// </summary>
        internal string RotorSettings => new string(this._rotorMap);

        /// <summary>
        /// Gets the starting position of the rotor.
        /// </summary>
        internal char StartingPosition => this._startingPosition;

        /// <summary>
        /// Gets the letter currently showing in the window.
        /// </summary>
        internal char Position => Alphabet.Letter(this._position);

        /// <summary>
        /// Gets the ring setting, 0-based.
        /// </summary>
        public int RingSetting => this._ringSetting;

        /// <summary>
        /// Gets the name of the rotor.
        /// </summary>
        public string Name => this._name;

        /// <summary>
        /// Gets whether the stepping mechanism moves this rotor. The M4's Greek wheel never steps.
        /// </summary>
        public bool Steps { get; }

        /// <summary>
        /// Gets whether the turnover notch is fixed to the rotor body (Enigma D) instead of the letter ring.
        /// </summary>
        public bool NotchOnBody { get; }

        /// <summary>
        /// Gets whether the rotor is at a turnover, so the next key press also steps the rotor to its left.
        /// </summary>
        public bool AtTurnover
        {
            get
            {
                // On a body-mounted notch the turnover letters are those at ring A; the ring shifts them.
                char letter = this.NotchOnBody
                    ? Alphabet.Letter(this._position - this._ringSetting)
                    : this.Position;
                return Array.IndexOf(this._notches, letter) >= 0;
            }
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// Passes a signal through the rotor from right to left (towards the reflector).
        /// </summary>
        /// <param name="ch">The contact the signal enters on, as a letter A–Z.</param>
        /// <returns>The contact the signal leaves on.</returns>
        public char Forward(char ch)
        {
            int offset = this._position - this._ringSetting;
            char result = Alphabet.Letter(this._forward[Alphabet.Mod(Alphabet.Index(ch) + offset)] - offset);
            Debug.WriteLine($"Rotor: [{this._name}] forward encodes {ch} to {result} at position {this.Position}");
            return result;
        }

        /// <summary>
        /// Passes a signal through the rotor from left to right (back from the reflector).
        /// </summary>
        /// <param name="ch">The contact the signal enters on, as a letter A–Z.</param>
        /// <returns>The contact the signal leaves on.</returns>
        public char Backward(char ch)
        {
            int offset = this._position - this._ringSetting;
            char result = Alphabet.Letter(this._inverse[Alphabet.Mod(Alphabet.Index(ch) + offset)] - offset);
            Debug.WriteLine($"Rotor: [{this._name}] backward encodes {ch} to {result} at position {this.Position}");
            return result;
        }

        /// <summary>
        /// Moves the rotor on by one position.
        /// </summary>
        public void Step()
        {
            this._position = Alphabet.Mod(this._position + 1);
            Debug.WriteLine($"Rotor: [{this._name}] stepped to {this.Position}");
        }

        /// <summary>
        /// Lists the rotor's wiring against the letters currently in each position.
        /// </summary>
        /// <returns>One line per contact.</returns>
        public IEnumerable<string> ListRotors()
        {
            var rotors = new List<string>();
            for (int i = 0; i < Alphabet.Length; i++)
            {
                var log = $"Rotor: [{this._name}] list Map[{i}] = {this._rotorMap[i]}:{Alphabet.Letter(i + this._position)}";
                Debug.WriteLine(log);
                rotors.Add(log);
            }
            return rotors;
        }

        /// <summary>
        /// Returns a string representation of the rotor.
        /// </summary>
        /// <returns>The rotor's wiring against its current positions.</returns>
        public override string ToString()
        {
            return string.Join(Environment.NewLine, this.ListRotors());
        }

        /// <summary>
        /// Returns the rotor to its starting position.
        /// </summary>
        internal void Reset()
        {
            this._position = Alphabet.Index(this._startingPosition);
        }

        /// <summary>
        /// Retrieves the current settings of the rotor.
        /// </summary>
        /// <returns>A <see cref="RotorSetting"/> with the wiring, turnovers, ring and current position.</returns>
        public RotorSetting GetSettings()
        {
            return new RotorSetting
            {
                Name = this._name,
                StartingPosition = this._startingPosition,
                Position = this._position,
                RingSetting = this._ringSetting,
                Map = new string(this._rotorMap),
                Notches = new string(this._notches)
            };
        }

        #endregion Methods
    }
}
