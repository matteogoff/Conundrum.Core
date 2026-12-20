using System.Diagnostics;
using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Enigma
{
    /// <summary>
    /// The reflector (Umkehrwalze, UKW): sends the signal back through the rotors.
    /// </summary>
    public interface IReflector
    {
        /// <summary>The reflector's name, such as <c>"B"</c> or <c>"UKW"</c>.</summary>
        string Name { get; }

        /// <summary>Whether the operator can set the reflector's position and ring.</summary>
        bool IsSettable { get; }

        /// <summary>Whether the stepping mechanism moves the reflector (Zählwerk G only).</summary>
        bool IsDriven { get; }

        /// <summary>The letter in the reflector's window. Always <c>'A'</c> for a fixed reflector.</summary>
        char Position { get; }

        /// <summary>Returns the contact a signal entering on <paramref name="ch"/> comes back on.</summary>
        char Reflect(char ch);

        /// <summary>Moves a driven reflector on by one position.</summary>
        void Step();

        /// <summary>Returns the reflector to its starting position.</summary>
        void Reset();

        /// <summary>Gets the reflector's settings, including its current position.</summary>
        ReflectorSetting GetSettings();
    }

    /// <summary>
    /// A reflector: fixed (I, M3, M4), settable by hand (commercial machines, Railway, T), driven by the rotors
    /// (Zählwerk G) or rewirable in the field (UKW-D, see <see cref="UkwD"/>).
    /// </summary>
    /// <remarks>Position and ring work as on a rotor: with offset <c>o = p − r</c>, contact <c>x</c> reflects to
    /// <c>W[x + o] − o</c>. A fixed reflector is a settable one stuck at position A, ring A.</remarks>
    public class Reflector : IReflector
    {
        private readonly string _name;
        private readonly char[] _map;
        private readonly int _ringSetting;
        private readonly char _startingPosition;
        private readonly List<string> _pairs;
        private int _position;

        /// <summary>
        /// Creates a fixed reflector.
        /// </summary>
        /// <param name="map">The wiring: a permutation of A–Z that pairs letters.</param>
        /// <param name="name">The reflector's name.</param>
        /// <exception cref="ArgumentException">Thrown when the wiring is not a reflection.</exception>
        public Reflector(string map, string name = "Reflector")
            : this(map, name, settable: false, driven: false, 'A', null, 0, null)
        {
        }

        /// <summary>
        /// Creates a fixed reflector from persisted settings.
        /// </summary>
        /// <param name="setting">The reflector settings; only <see cref="ReflectorSetting.Map"/> and
        /// <see cref="ReflectorSetting.Name"/> are used.</param>
        public Reflector(ReflectorSetting setting)
            : this(setting.Map, setting.Name)
        {
        }

        /// <summary>
        /// Creates a reflector from persisted settings with the wiring and behaviour given by the catalog.
        /// </summary>
        internal Reflector(ReflectorSetting setting, string map, bool settable, bool driven)
            : this(map, setting.Name, settable, driven, setting.StartingPosition, setting.Position,
                  setting.RingSetting, setting.Pairs)
        {
        }

        private Reflector(string map, string name, bool settable, bool driven, char startingPosition,
            int? position, int ringSetting, List<string>? pairs)
        {
            var label = string.IsNullOrEmpty(name) ? "the reflector" : $"reflector {name}";
            Wirings.Tables(map, label);
            if (!Wirings.IsReflection(map))
            {
                throw new ArgumentException($"The wiring of {label} must pair letters, with no letter on itself.");
            }
            if (settable)
            {
                if (!Alphabet.IsLetter(startingPosition))
                {
                    throw new ArgumentException($"The starting position of {label} must be a letter A-Z.");
                }
                if (ringSetting is < 0 or >= Alphabet.Length || position is < 0 or >= Alphabet.Length)
                {
                    throw new ArgumentException($"The ring setting and position of {label} must be between 0 and 25.");
                }
            }

            this._map = map.ToCharArray();
            this._name = name ?? string.Empty;
            this.IsSettable = settable;
            this.IsDriven = driven;
            this._startingPosition = settable ? startingPosition : 'A';
            this._position = settable ? position ?? Alphabet.Index(startingPosition) : 0;
            this._ringSetting = settable ? ringSetting : 0;
            this._pairs = pairs != null ? new List<string>(pairs) : new List<string>();
            Debug.WriteLine($"Reflector configured with {map}");
        }

        /// <inheritdoc />
        public string Name => this._name;

        /// <inheritdoc />
        public bool IsSettable { get; }

        /// <inheritdoc />
        public bool IsDriven { get; }

        /// <inheritdoc />
        public char Position => Alphabet.Letter(this._position);

        /// <inheritdoc />
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="ch"/> is not a letter A–Z.</exception>
        public char Reflect(char ch)
        {
            if (!Alphabet.IsLetter(ch))
            {
                throw new ArgumentOutOfRangeException(nameof(ch), $"'{ch}' is not a letter A-Z.");
            }
            int offset = this._position - this._ringSetting;
            char result = Alphabet.Letter(Alphabet.Index(this._map[Alphabet.Mod(Alphabet.Index(ch) + offset)]) - offset);
            Debug.WriteLine($"Reflector echos {ch} to {result}");
            return result;
        }

        /// <inheritdoc />
        public void Step()
        {
            if (this.IsDriven)
            {
                this._position = Alphabet.Mod(this._position + 1);
                Debug.WriteLine($"Reflector [{this._name}] stepped to {this.Position}");
            }
        }

        /// <inheritdoc />
        public void Reset()
        {
            this._position = Alphabet.Index(this._startingPosition);
        }

        /// <inheritdoc />
        public ReflectorSetting GetSettings()
        {
            return new ReflectorSetting
            {
                Map = new string(this._map),
                Name = this._name,
                StartingPosition = this._startingPosition,
                Position = this.IsSettable ? this._position : null,
                RingSetting = this._ringSetting,
                Pairs = new List<string>(this._pairs),
            };
        }
    }
}
