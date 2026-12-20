using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Caesar
{
    /// <summary>
    /// Validates <see cref="CaesarMachineSetting"/> instances before they are used to build a machine or persisted.
    /// </summary>
    public static class CaesarSettingValidator
    {
        /// <summary>
        /// Validates a Caesar machine setting.
        /// </summary>
        /// <param name="setting">The setting to validate.</param>
        /// <returns>A list of human-readable errors; empty when the setting is valid.</returns>
        public static IReadOnlyList<string> Validate(CaesarMachineSetting? setting)
        {
            var errors = new List<string>();
            if (setting == null)
            {
                errors.Add("Setting is required.");
                return errors;
            }

            if (setting.Type != CaesarMachineSetting.MachineType)
            {
                errors.Add($"Type must be '{CaesarMachineSetting.MachineType}'.");
            }
            if (string.IsNullOrWhiteSpace(setting.Name))
            {
                errors.Add("Name is required.");
            }

            errors.AddRange(ValidateMachine(setting));
            return errors;
        }

        /// <summary>
        /// Validates everything needed to build a machine, but not the name or type.
        /// </summary>
        internal static List<string> ValidateMachine(CaesarMachineSetting setting)
        {
            var errors = new List<string>();
            if (!Alphabet.IsPermutation(setting.Map))
            {
                errors.Add("Map must contain each letter A-Z exactly once.");
            }
            if (!Alphabet.IsLetter(setting.StartingPosition))
            {
                errors.Add("Starting position must be a letter A-Z.");
            }
            if (setting.Step is < 0 or >= Alphabet.Length)
            {
                errors.Add($"Step must be between 0 and {Alphabet.Length - 1}.");
            }

            // A bypassed letter would look the same as an encoded one, so the message could not be decoded.
            if (setting.BypassCharacters != null && setting.BypassCharacters.Any(Alphabet.IsLetter))
            {
                errors.Add("Bypass characters must not be letters A-Z.");
            }
            return errors;
        }
    }
}
