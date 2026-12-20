using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Enigma
{
    /// <summary>
    /// The Enigma-Uhr (Steckeruhr): a 40-position switch box that replaces the ten plugboard cables of an
    /// Enigma I. At position 0 it behaves like ordinary cables; at most other positions it is not reciprocal.
    /// </summary>
    /// <remarks>
    /// Pairs are cabled in order: pair <c>k</c> puts its first letter on red plug <c>k</c>a and its second on
    /// white plug <c>k</c>b. The wiring tables come from de.wikipedia "Enigma-Uhr" and agree with the Palloks,
    /// rmsk2 and meinEnigma simulators; see <c>docs/ui/enigma-models-reference.md</c> §3.
    /// </remarks>
    public sealed class UhrPlugboard : IPlugboard
    {
        /// <summary>The number of cables the Uhr takes.</summary>
        public const int CableCount = 10;

        /// <summary>The number of dial positions.</summary>
        public const int PositionCount = 40;

        /// <summary>
        /// The lid table for the first and second letters of the position code: group <c>d</c> holds the letters
        /// that stand for tens digit <c>d</c> (A–F = 0, G–M = 1, N–S = 2, T–Z = 3).
        /// </summary>
        /// <remarks>From 2 Nov 1944 the position was sent as four letters: two for the tens digit, then two for
        /// the units digit, each letter chosen freely from its group (28 → for example <c>NSUW</c>).</remarks>
        public static readonly IReadOnlyList<string> TensCode = new[] { "ABCDEF", "GHIJKLM", "NOPQRS", "TUVWXYZ" };

        /// <summary>
        /// The lid table for the third and fourth letters of the position code: group <c>d</c> holds the letters
        /// that stand for units digit <c>d</c>.
        /// </summary>
        public static readonly IReadOnlyList<string> UnitsCode = new[] { "ABC", "DE", "FGH", "IJ", "KLM", "NO", "PQR", "ST", "UVW", "XYZ" };

        // The b-plug number (1-10) whose thick pin sits at white contact 4j.
        private static readonly int[] WhiteAt = { 7, 1, 8, 6, 2, 9, 5, 3, 10, 4 };

        // The scrambler disc: red contact reached from white contact w.
        private static readonly int[] WhiteToRed =
        {
            26, 11, 24, 21, 2, 31, 0, 25, 30, 39, 28, 13, 22, 35, 20, 37, 6, 23, 4, 33,
            34, 19, 32, 9, 18, 7, 16, 17, 10, 3, 8, 1, 38, 27, 36, 29, 14, 15, 12, 5,
        };

        // The inverse of WhiteToRed.
        private static readonly int[] RedToWhite =
        {
            6, 31, 4, 29, 18, 39, 16, 25, 30, 23, 28, 1, 38, 11, 36, 37, 26, 27, 24, 21,
            14, 3, 12, 17, 2, 7, 0, 33, 10, 35, 8, 5, 22, 19, 20, 13, 34, 15, 32, 9,
        };

        private readonly List<string> _pairs;
        private readonly char[] _forward = new char[Alphabet.Length];
        private readonly char[] _backward = new char[Alphabet.Length];

        /// <summary>
        /// Creates an Uhr cabled to the given pairs and set to a dial position.
        /// </summary>
        /// <param name="pairs">Exactly ten two-letter pairs, in cabling order.</param>
        /// <param name="position">The dial position, 0–39.</param>
        /// <exception cref="ArgumentException">Thrown when the pairs or position are invalid.</exception>
        public UhrPlugboard(IReadOnlyList<string> pairs, int position)
        {
            if (pairs == null || pairs.Count != CableCount)
            {
                throw new ArgumentException($"The Enigma-Uhr needs exactly {CableCount} plug pairs.", nameof(pairs));
            }
            if (position is < 0 or >= PositionCount)
            {
                throw new ArgumentException($"The Enigma-Uhr position must be between 0 and {PositionCount - 1}.", nameof(position));
            }

            var used = new HashSet<char>();
            foreach (var pair in pairs)
            {
                if (pair == null || pair.Length != 2 || !pair.All(Alphabet.IsLetter) || !used.Add(pair[0]) || !used.Add(pair[1]))
                {
                    throw new ArgumentException($"Invalid Enigma-Uhr plug pair '{pair}'.", nameof(pairs));
                }
            }

            this._pairs = new List<string>(pairs);
            this.Position = position;

            for (int i = 0; i < Alphabet.Length; i++)
            {
                this._forward[i] = Alphabet.Letter(i);
            }
            for (int k = 1; k <= CableCount; k++)
            {
                // Plug ka: enters the red ring on its thick pin, crosses the disc, leaves a white thin pin.
                int w = Mod40(RedToWhite[Mod40(4 * (k - 1) + position)] - position);
                this._forward[Alphabet.Index(this.LetterOnA(k))] = this.LetterOnB(WhiteAt[(w - 2) / 4]);

                // Plug kb: enters the white ring on its thick pin, crosses the disc, leaves a red thin pin.
                int s = 4 * Array.IndexOf(WhiteAt, k);
                int r = Mod40(WhiteToRed[Mod40(s + position)] - position);
                this._forward[Alphabet.Index(this.LetterOnB(k))] = this.LetterOnA((r - 2) / 4 + 1);
            }
            for (int i = 0; i < Alphabet.Length; i++)
            {
                this._backward[Alphabet.Index(this._forward[i])] = Alphabet.Letter(i);
            }
        }

        /// <summary>
        /// Gets the dial position, 0–39.
        /// </summary>
        public int Position { get; }

        /// <inheritdoc />
        public char Forward(char key) => this._forward[Alphabet.Index(key)];

        /// <inheritdoc />
        public char Backward(char letter) => this._backward[Alphabet.Index(letter)];

        /// <inheritdoc />
        /// <remarks>The pairs keep their cabling order, which the Uhr depends on.</remarks>
        public PlugBoardSetting GetSettings()
        {
            return new PlugBoardSetting { Pairs = new List<string>(this._pairs) };
        }

        private char LetterOnA(int plug) => this._pairs[plug - 1][0];

        private char LetterOnB(int plug) => this._pairs[plug - 1][1];

        private static int Mod40(int value) => ((value % PositionCount) + PositionCount) % PositionCount;
    }
}
