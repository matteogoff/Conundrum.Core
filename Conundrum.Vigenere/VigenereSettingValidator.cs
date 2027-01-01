using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Vigenere
{
    /// <summary>
    /// Validates <see cref="VigenereMachineSetting"/> instances before they are used to build a machine or persisted.
    /// </summary>
    public static class VigenereSettingValidator
    {
        /// <summary>
        /// Validates a Vigenère machine setting.
        /// </summary>
        /// <param name="setting">The setting to validate.</param>
        /// <returns>A list of human-readable errors; empty when the setting is valid.</returns>
        public static IReadOnlyList<string> Validate(VigenereMachineSetting? setting)
        {
            var errors = new List<string>();
            if (setting == null)
            {
                errors.Add("Setting is required.");
                return errors;
            }

            if (setting.Type != VigenereMachineSetting.MachineType)
            {
                errors.Add($"Type must be '{VigenereMachineSetting.MachineType}'.");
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
        internal static List<string> ValidateMachine(VigenereMachineSetting setting)
        {
            var errors = new List<string>();
            var variant = VigenereCatalog.Find(setting.Variant);
            if (variant == null)
            {
                errors.Add($"Unknown variant '{setting.Variant}'.");
            }
            if (setting.Key is not { Length: >= 1 and <= VigenereCatalog.MaxKeyLength })
            {
                errors.Add($"Key must have 1 to {VigenereCatalog.MaxKeyLength} characters.");
            }
            else if (variant != null && !setting.Key.All(variant.KeyCharacters.Contains))
            {
                errors.Add($"Key must contain only {variant.KeyCharacters[0]}-{variant.KeyCharacters[^1]}.");
            }

            if (variant is { MixedAlphabet: true } && !Alphabet.IsPermutation(setting.Alphabet))
            {
                errors.Add("Alphabet must contain each letter A-Z exactly once.");
            }
            else if (variant is { MixedAlphabet: false } && !string.IsNullOrEmpty(setting.Alphabet))
            {
                errors.Add($"The {variant.Name} variant has no alphabet of its own.");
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
