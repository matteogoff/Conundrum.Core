using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Conundrum.Model;

namespace Conundrum.Enigma
{
    /// <summary>
    /// Represents the plugboard of the Enigma machine.
    /// </summary>
    public class PlugBoard : IEnumerable<KeyValuePair<char, char>>
    {

        // Bidirectional map: every pair is stored as both a → b and b → a.
        private Dictionary<char, char> _map = new Dictionary<char, char>();

        /// <summary>
        /// Creates a new plugboard for the Enigma machine.
        /// </summary>
        public PlugBoard() { }

        /// <summary>
        /// Creates a new plugboard for the Enigma machine.
        /// </summary>
        /// <param name="settings">The plugboard pairs; <see langword="null"/> creates an empty plugboard.</param>
        /// <exception cref="ArgumentException">Thrown if a pair is malformed or reuses a character.</exception>
        public PlugBoard(PlugBoardSetting? settings)
        {
            if (settings == null)
            {
                return;
            }

            foreach (var pair in settings.Pairs)
            {
                if (pair == null || pair.Length != 2)
                {
                    throw new ArgumentException($"Invalid plugboard pair '{pair}'");
                }
                this.Add(pair[0], pair[1]);
            }
        }

        /// <summary>
        /// Creates a new plugboard for the Enigma machine using a dictionary of mappings.
        /// </summary>
        /// <param name="mappings">A dictionary containing character mappings.</param>
        /// <exception cref="ArgumentException"></exception>
        public PlugBoard(Dictionary<char, char> mappings)
        {
            if (mappings == null)
            {
                throw new ArgumentNullException(nameof(mappings));
            }

            foreach (var entry in mappings)
            {
                this.Add(entry.Key, entry.Value);
            }
        }


        /// <summary>
        /// Adds a new mapping to the plugboard.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <exception cref="ArgumentException"></exception>
        public void Add(char a, char b)
        {
            if (_map.ContainsKey(a) || _map.ContainsValue(a))
            {
                throw new ArgumentException($"Duplicate entry found for {a}");
            }
            else if (_map.ContainsKey(b) || _map.ContainsValue(b))
            {
                throw new ArgumentException($"Duplicate entry found for {b}");
            }
            else if (a == b)
            {
                throw new ArgumentException($"Entry cannot map to itself: {a}");
            }
            _map[a] = b;
            _map[b] = a;
        }

        /// <summary>
        /// Maps a character to its corresponding character in the plugboard.
        /// </summary>
        /// <param name="input">The character to check for a plug board setting</param>
        /// <returns>The orginal char or the mapped one if setting exists</returns>
        public char Map(char input)
        {
            // Check if the character is in the map
            if (_map.ContainsKey(input))
            {
                // Return the mapped character
                return _map[input];
            }
            else if(_map.ContainsValue(input))
            {
                // Find the key that maps to the character
                return _map.FirstOrDefault(x => x.Value == input).Key;
            }
            else
            {
                // If not in the map, return the character itself
                return input;
            }
        }

        /// <summary>
        /// Gets the plugboard settings, emitting each pair once.
        /// </summary>
        /// <returns>A <see cref="PlugBoardSetting"/> describing the configured pairs.</returns>
        public Model.PlugBoardSetting GetSettings()
        {
            var settings = new Model.PlugBoardSetting();
            foreach (var entry in _map.Where(e => e.Key < e.Value).OrderBy(e => e.Key))
            {
                settings.Add(entry.Key, entry.Value);
            }
            return settings;
        }

        public IEnumerator<KeyValuePair<char, char>> GetEnumerator()
        {
            return this._map.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

 
    }
}
