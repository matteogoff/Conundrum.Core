using System.Text.Json.Serialization;

namespace Conundrum.Model
{
    /// <summary>
    /// Represents the settings for a plugboard.
    /// </summary>
    /// <remarks>The only persisted state is <see cref="Pairs"/>: each entry is a two-letter string such as
    /// <c>"AB"</c>, meaning A and B are swapped in both directions. This shape round-trips through JSON and
    /// BSON serializers without custom converters.</remarks>
    [Serializable]
    public class PlugBoardSetting
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PlugBoardSetting"/> class.
        /// </summary>
        public PlugBoardSetting() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlugBoardSetting"/> class with the specified character
        /// mappings.
        /// </summary>
        /// <remarks>Each key-value pair in the <paramref name="input"/> dictionary is added as a pair. If
        /// <paramref name="input"/> is <see langword="null"/>, no mappings are added.</remarks>
        /// <param name="input">A dictionary of character mappings. Each entry is treated as a bidirectional pair.</param>
        public PlugBoardSetting(Dictionary<char, char> input)
        {
            if (input != null)
            {
                foreach (var item in input)
                {
                    this.Add(item.Key, item.Value);
                }
            }
        }

        /// <summary>
        /// Gets or sets the plugboard pairs, each a two-character string (e.g. <c>"AB"</c>).
        /// </summary>
        public List<string> Pairs { get; set; } = new();

        /// <summary>
        /// Gets the character mapped to the specified key in the plugboard.
        /// </summary>
        /// <param name="key">The input character to look up in the plugboard mapping.</param>
        /// <returns>The character mapped to the specified key.</returns>
        /// <exception cref="KeyNotFoundException">Thrown if the specified <paramref name="key"/> does not exist in the plugboard mapping.</exception>
        public char this[char key]
        {
            get
            {
                if (this.ToMap().TryGetValue(key, out char value))
                {
                    return value;
                }
                throw new KeyNotFoundException($"The key '{key}' was not found in the plugboard mapping.");
            }
        }

        /// <summary>
        /// Determines whether the specified character is plugged on either side of a pair.
        /// </summary>
        /// <param name="key">The character to locate in the plugboard mapping.</param>
        /// <returns><see langword="true"/> if the character is part of a pair; otherwise, <see langword="false"/>.</returns>
        public bool ContainsKey(char key)
        {
            return this.Pairs.Any(p => p.Length == 2 && (p[0] == key || p[1] == key));
        }

        /// <summary>
        /// Adds a mapping between two characters to the plugboard.
        /// </summary>
        /// <remarks>This method establishes a bidirectional mapping between the two specified characters.
        /// Once mapped, neither character can be mapped again.</remarks>
        /// <param name="a">The first character to map.</param>
        /// <param name="b">The second character to map.</param>
        /// <exception cref="ArgumentException">Thrown if <paramref name="a"/> and <paramref name="b"/> are the same character, or if either character is
        /// already mapped.</exception>
        public void Add(char a, char b)
        {
            if (a == b)
            {
                throw new ArgumentException("Cannot map a character to itself.");
            }
            if (this.ContainsKey(a) || this.ContainsKey(b))
            {
                throw new ArgumentException("One of the characters is already mapped.");
            }
            this.Pairs.Add(new string(new[] { a, b }));
        }

        /// <summary>
        /// Builds the bidirectional character map described by <see cref="Pairs"/>.
        /// </summary>
        /// <returns>A map containing both <c>a → b</c> and <c>b → a</c> for every pair.</returns>
        /// <exception cref="ArgumentException">Thrown if a pair is not exactly two characters or a character is used twice.</exception>
        public IReadOnlyDictionary<char, char> ToMap()
        {
            var map = new Dictionary<char, char>();
            foreach (var pair in this.Pairs)
            {
                if (pair == null || pair.Length != 2 || pair[0] == pair[1])
                {
                    throw new ArgumentException($"Invalid plugboard pair '{pair}'.");
                }
                if (!map.TryAdd(pair[0], pair[1]) || !map.TryAdd(pair[1], pair[0]))
                {
                    throw new ArgumentException($"Plugboard pair '{pair}' reuses an already mapped character.");
                }
            }
            return map;
        }

        /// <summary>
        /// Gets the number of pairs in the plug board.
        /// </summary>
        [JsonIgnore]
        public int Count { get { return this.Pairs.Count; } }
    }
}
