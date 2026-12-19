using Conundrum.Model;

namespace Conundrum.Enigma.Test.Unit
{
    public class EnigmaSettingValidatorTests
    {
        private static EnigmaMachineSetting CreateValidSetting() => new()
        {
            Name = "Valid",
            Rotors = { new RotorSetting { Name = "I", Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ", Notches = "Q" } },
            Reflector = new ReflectorSetting { Name = "B", Map = "YRUHQSLDPXNGOKMIEBFZCWVJAT" },
            Plugboard = new PlugBoardSetting { Pairs = { "AB" } },
        };

        [Fact]
        public void Validate_ValidSetting_ReturnsNoErrors()
        {
            // Arrange
            var setting = CreateValidSetting();

            // Act
            var errors = EnigmaSettingValidator.Validate(setting);

            // Assert
            Assert.Empty(errors);
        }

        [Fact]
        public void Validate_NoRotors_ReturnsError()
        {
            // Arrange
            var setting = CreateValidSetting();
            setting.Rotors.Clear();

            // Act
            var errors = EnigmaSettingValidator.Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains("rotor"));
        }

        [Theory]
        [InlineData("EKMFLGDQVZNTOWYHXUSPAIBRC")]  // 25 letters
        [InlineData("EEMFLGDQVZNTOWYHXUSPAIBRCJ")] // duplicate letter
        [InlineData("ekmflgdqvzntowyhxuspaibrcj")] // lowercase
        public void Validate_RotorMapNotPermutation_ReturnsError(string map)
        {
            // Arrange
            var setting = CreateValidSetting();
            setting.Rotors[0].Map = map;

            // Act
            var errors = EnigmaSettingValidator.Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.StartsWith("Rotor 1 map"));
        }

        [Fact]
        public void Validate_ReflectorNotInvolution_ReturnsError()
        {
            // Arrange
            var setting = CreateValidSetting();
            setting.Reflector.Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ"; // a permutation, but not paired

            // Act
            var errors = EnigmaSettingValidator.Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.StartsWith("Reflector must pair"));
        }

        [Theory]
        [InlineData("AA")]
        [InlineData("A")]
        [InlineData("A1")]
        public void Validate_InvalidPlugboardPair_ReturnsError(string pair)
        {
            // Arrange
            var setting = CreateValidSetting();
            setting.Plugboard.Pairs = new List<string> { pair };

            // Act
            var errors = EnigmaSettingValidator.Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.StartsWith("Plugboard pair"));
        }

        [Fact]
        public void Validate_OverlappingPlugboardPairs_ReturnsError()
        {
            // Arrange
            var setting = CreateValidSetting();
            setting.Plugboard.Pairs = new List<string> { "AB", "BC" };

            // Act
            var errors = EnigmaSettingValidator.Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains("reuses"));
        }

        [Fact]
        public void Validate_InvalidStartingPositionAndRingSetting_ReturnsErrors()
        {
            // Arrange
            var setting = CreateValidSetting();
            setting.Rotors[0].StartingPosition = '1';
            setting.Rotors[0].RingSetting = 26;

            // Act
            var errors = EnigmaSettingValidator.Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains("starting position"));
            Assert.Contains(errors, e => e.Contains("ring setting"));
        }
    }
}
