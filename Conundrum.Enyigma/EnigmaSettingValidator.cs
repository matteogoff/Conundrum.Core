using Conundrum.Model;

namespace Conundrum.Enigma
{
    /// <summary>
    /// Validates <see cref="EnigmaMachineSetting"/> instances before they are used to build a machine or persisted.
    /// </summary>
    public static class EnigmaSettingValidator
    {
        private const int AlphabetLength = 26;

        /// <summary>
        /// Validates an Enigma machine setting.
        /// </summary>
        /// <param name="setting">The setting to validate.</param>
        /// <returns>A list of human-readable errors; empty when the setting is valid.</returns>
        public static IReadOnlyList<string> Validate(EnigmaMachineSetting? setting)
        {
            var errors = new List<string>();
            if (setting == null)
            {
                errors.Add("Setting is required.");
                return errors;
            }

            if (setting.Type != EnigmaMachineSetting.MachineType)
            {
                errors.Add($"Type must be '{EnigmaMachineSetting.MachineType}'.");
            }
            if (string.IsNullOrWhiteSpace(setting.Name))
            {
                errors.Add("Name is required.");
            }

            ValidateRotors(setting.Rotors, errors);
            ValidateReflector(setting.Reflector, errors);
            ValidatePlugboard(setting.Plugboard, errors);

            return errors;
        }

        private static void ValidateRotors(List<RotorSetting>? rotors, List<string> errors)
        {
            if (rotors == null || rotors.Count == 0)
            {
                errors.Add("At least one rotor is required.");
                return;
            }

            for (int i = 0; i < rotors.Count; i++)
            {
                var rotor = rotors[i];
                var label = $"Rotor {i + 1}";
                if (rotor == null)
                {
                    errors.Add($"{label} is missing.");
                    continue;
                }
                if (!IsPermutation(rotor.Map))
                {
                    errors.Add($"{label} map must contain each letter A-Z exactly once.");
                }
                if (!IsLetter(rotor.StartingPosition))
                {
                    errors.Add($"{label} starting position must be a letter A-Z.");
                }
                if (rotor.Position is < 0 or >= AlphabetLength)
                {
                    errors.Add($"{label} position must be between 0 and {AlphabetLength - 1}.");
                }
                if (rotor.RingSetting is < 0 or >= AlphabetLength)
                {
                    errors.Add($"{label} ring setting must be between 0 and {AlphabetLength - 1}.");
                }
                if (rotor.Notches == null || !rotor.Notches.All(IsLetter))
                {
                    errors.Add($"{label} notches must be letters A-Z.");
                }
            }
        }

        private static void ValidateReflector(ReflectorSetting? reflector, List<string> errors)
        {
            if (reflector == null || !IsPermutation(reflector.Map))
            {
                errors.Add("Reflector map must contain each letter A-Z exactly once.");
                return;
            }

            for (int i = 0; i < AlphabetLength; i++)
            {
                char from = (char)('A' + i);
                char to = reflector.Map[i];
                if (to == from || reflector.Map[to - 'A'] != from)
                {
                    errors.Add("Reflector must pair letters with each other, and no letter may map to itself.");
                    return;
                }
            }
        }

        private static void ValidatePlugboard(PlugBoardSetting? plugboard, List<string> errors)
        {
            if (plugboard == null)
            {
                return;
            }

            var used = new HashSet<char>();
            foreach (var pair in plugboard.Pairs)
            {
                if (pair == null || pair.Length != 2 || !pair.All(IsLetter) || pair[0] == pair[1])
                {
                    errors.Add($"Plugboard pair '{pair}' must be two different letters A-Z.");
                }
                else if (!used.Add(pair[0]) || !used.Add(pair[1]))
                {
                    errors.Add($"Plugboard pair '{pair}' reuses a letter that is already plugged.");
                }
            }
        }

        private static bool IsLetter(char c) => c >= 'A' && c <= 'Z';

        private static bool IsPermutation(string? map)
        {
            return map != null
                && map.Length == AlphabetLength
                && map.All(IsLetter)
                && map.Distinct().Count() == AlphabetLength;
        }
    }
}
