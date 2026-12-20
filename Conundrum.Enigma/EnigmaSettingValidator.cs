using Conundrum.Crypto;
using Conundrum.Enigma.Catalog;
using Conundrum.Model;

namespace Conundrum.Enigma
{
    /// <summary>
    /// Validates <see cref="EnigmaMachineSetting"/> instances before they are used to build a machine or persisted.
    /// </summary>
    /// <remarks>
    /// A setting for a catalog model must fit that model: the right number of rotors from its rotor box with no
    /// repeats, a reflector it can take, and a plugboard or Enigma-Uhr only where the model has one. A
    /// <see cref="EnigmaModels.Custom"/> or legacy setting carries its own wirings, which must be valid
    /// permutations.
    /// </remarks>
    public static class EnigmaSettingValidator
    {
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

            errors.AddRange(ValidateMachine(setting));
            return errors;
        }

        /// <summary>
        /// Validates everything needed to build a machine: the model and its parts, but not the name or type.
        /// </summary>
        internal static List<string> ValidateMachine(EnigmaMachineSetting setting)
        {
            var errors = new List<string>();
            if (EnigmaSettingUpgrader.IsLegacy(setting) || setting.Model == EnigmaModels.Custom)
            {
                ValidateCustom(setting, errors);
                return errors;
            }

            var model = EnigmaCatalog.Find(setting.Model);
            if (model == null)
            {
                errors.Add($"Model '{setting.Model}' is not a known Enigma model.");
                return errors;
            }

            ValidateCatalogRotors(model, setting, errors);
            ValidateCatalogReflector(model, setting.Reflector, errors);
            ValidatePlugboard(setting.Plugboard, model.MaxPlugPairs, model.HasPlugboard, errors);
            ValidateUhr(setting, model.UhrAllowed, errors);
            return errors;
        }

        private static void ValidateCustom(EnigmaMachineSetting setting, List<string> errors)
        {
            if (setting.Rotors == null || setting.Rotors.Count == 0)
            {
                errors.Add("At least one rotor is required.");
            }
            else
            {
                for (int i = 0; i < setting.Rotors.Count; i++)
                {
                    var rotor = setting.Rotors[i];
                    var label = $"Rotor {i + 1}";
                    if (rotor == null)
                    {
                        errors.Add($"{label} is missing.");
                        continue;
                    }
                    if (!Alphabet.IsPermutation(rotor.Map))
                    {
                        errors.Add($"{label} map must contain each letter A-Z exactly once.");
                    }
                    if (rotor.Notches == null || !rotor.Notches.All(Alphabet.IsLetter))
                    {
                        errors.Add($"{label} notches must be letters A-Z.");
                    }
                    ValidateWheelPosition(label, rotor, errors);
                }
            }

            var reflector = setting.Reflector;
            if (reflector == null || !Alphabet.IsPermutation(reflector.Map))
            {
                errors.Add("Reflector map must contain each letter A-Z exactly once.");
            }
            else if (!Wirings.IsReflection(reflector.Map))
            {
                errors.Add("Reflector must pair letters with each other, and no letter may map to itself.");
            }

            ValidatePlugboard(setting.Plugboard, 13, hasPlugboard: true, errors);
            ValidateUhr(setting, uhrAllowed: false, errors);
        }

        private static void ValidateCatalogRotors(EnigmaModelDefinition model, EnigmaMachineSetting setting, List<string> errors)
        {
            int expected = model.WheelCount(setting.Reflector?.Name);
            if (setting.Rotors == null || setting.Rotors.Count != expected)
            {
                errors.Add(expected > model.RotorSlots
                    ? $"{model.Name} needs a Greek wheel and {model.RotorSlots} rotors."
                    : $"{model.Name} needs exactly {expected} rotors.");
                return;
            }

            bool hasGreek = expected > model.RotorSlots;
            var used = new HashSet<string>();
            for (int i = 0; i < setting.Rotors.Count; i++)
            {
                var rotor = setting.Rotors[i];
                bool greek = hasGreek && i == 0;
                var label = greek ? "Greek wheel" : $"Rotor {i + 1}";
                if (rotor == null)
                {
                    errors.Add($"{label} is missing.");
                    continue;
                }

                var wheel = greek ? model.FindGreekWheel(rotor.Name) : model.FindRotor(rotor.Name);
                if (wheel == null)
                {
                    var choices = string.Join(", ", (greek ? model.GreekWheels : model.Rotors).Select(r => r.Name));
                    errors.Add($"{label} '{rotor.Name}' is not available on the {model.Name}; choose from {choices}.");
                }
                else
                {
                    if (!greek && !used.Add(wheel.Name))
                    {
                        errors.Add($"Rotor {wheel.Name} is used more than once.");
                    }
                    if (!string.IsNullOrEmpty(rotor.Map) && rotor.Map != wheel.Wiring)
                    {
                        errors.Add($"{label} map does not match the wiring of rotor {wheel.Name}.");
                    }
                    if (!string.IsNullOrEmpty(rotor.Notches) && rotor.Notches != wheel.Turnovers)
                    {
                        errors.Add($"{label} notches do not match the turnovers of rotor {wheel.Name}.");
                    }
                }
                ValidateWheelPosition(label, rotor, errors);
            }
        }

        private static void ValidateCatalogReflector(EnigmaModelDefinition model, ReflectorSetting? reflector, List<string> errors)
        {
            var definition = model.FindReflector(reflector?.Name);
            if (reflector == null || definition == null)
            {
                var choices = string.Join(", ", model.Reflectors.Select(r => r.Name));
                errors.Add($"Reflector '{reflector?.Name}' is not available on the {model.Name}; choose from {choices}.");
                return;
            }

            if (definition.Rewirable)
            {
                errors.AddRange(UkwD.Validate(reflector.Pairs));
            }
            else if (!string.IsNullOrEmpty(reflector.Map) && reflector.Map != definition.Wiring)
            {
                errors.Add($"Reflector map does not match the wiring of reflector {definition.Name}.");
            }

            if (model.ReflectorSettable)
            {
                if (!Alphabet.IsLetter(reflector.StartingPosition))
                {
                    errors.Add("Reflector starting position must be a letter A-Z.");
                }
                if (reflector.Position is < 0 or >= Alphabet.Length)
                {
                    errors.Add($"Reflector position must be between 0 and {Alphabet.Length - 1}.");
                }
                if (reflector.RingSetting is < 0 or >= Alphabet.Length)
                {
                    errors.Add($"Reflector ring setting must be between 0 and {Alphabet.Length - 1}.");
                }
            }
            else if (reflector.StartingPosition != 'A' || reflector.RingSetting != 0 || reflector.Position is not (null or 0))
            {
                errors.Add($"Reflector {definition.Name} cannot be set to a position or ring on the {model.Name}.");
            }
        }

        private static void ValidateWheelPosition(string label, RotorSetting rotor, List<string> errors)
        {
            if (!Alphabet.IsLetter(rotor.StartingPosition))
            {
                errors.Add($"{label} starting position must be a letter A-Z.");
            }
            if (rotor.Position is < 0 or >= Alphabet.Length)
            {
                errors.Add($"{label} position must be between 0 and {Alphabet.Length - 1}.");
            }
            if (rotor.RingSetting is < 0 or >= Alphabet.Length)
            {
                errors.Add($"{label} ring setting must be between 0 and {Alphabet.Length - 1}.");
            }
        }

        private static void ValidatePlugboard(PlugBoardSetting? plugboard, int maxPairs, bool hasPlugboard, List<string> errors)
        {
            if (plugboard == null || plugboard.Pairs == null || plugboard.Pairs.Count == 0)
            {
                return;
            }
            if (!hasPlugboard)
            {
                errors.Add("This model has no plugboard.");
                return;
            }
            if (plugboard.Pairs.Count > maxPairs)
            {
                errors.Add($"The plugboard takes at most {maxPairs} pairs.");
            }

            var used = new HashSet<char>();
            foreach (var pair in plugboard.Pairs)
            {
                if (pair == null || pair.Length != 2 || !pair.All(Alphabet.IsLetter) || pair[0] == pair[1])
                {
                    errors.Add($"Plugboard pair '{pair}' must be two different letters A-Z.");
                }
                else if (!used.Add(pair[0]) || !used.Add(pair[1]))
                {
                    errors.Add($"Plugboard pair '{pair}' reuses a letter that is already plugged.");
                }
            }
        }

        private static void ValidateUhr(EnigmaMachineSetting setting, bool uhrAllowed, List<string> errors)
        {
            if (setting.Uhr == null)
            {
                return;
            }
            if (!uhrAllowed)
            {
                errors.Add("The Enigma-Uhr can only be attached to an Enigma I.");
                return;
            }
            if (setting.Uhr.Position is < 0 or >= UhrPlugboard.PositionCount)
            {
                errors.Add($"Enigma-Uhr position must be between 0 and {UhrPlugboard.PositionCount - 1}.");
            }
            if ((setting.Plugboard?.Pairs?.Count ?? 0) != UhrPlugboard.CableCount)
            {
                errors.Add($"The Enigma-Uhr needs exactly {UhrPlugboard.CableCount} plug pairs.");
            }
        }
    }
}
