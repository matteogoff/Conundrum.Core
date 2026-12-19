using System.Text.Json;
using Conundrum.Model;
using Conundrum.Enigma.Catalog;

namespace Conundrum.Enigma.Test.Unit
{
    /// <summary>
    /// Tests for building an <see cref="EnigmaMachine"/> from an <see cref="EnigmaMachineSetting"/> and the
    /// build → GetSettings → persist → reload round trip.
    /// </summary>
    public class EnigmaMachineSettingsTests
    {
        private static EnigmaMachineSetting CreateSetting() => new()
        {
            Id = "665f1c2e9b1d4a3f2c8e7a10",
            Date = new DateOnly(2026, 1, 2),
            Name = "Enigma I",
            Summary = "Rotors I-II-III, reflector B",
            Model = EnigmaModels.EnigmaI,
            Rotors =
            {
                new RotorSetting { Name = "I", Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ", Notches = "Q", StartingPosition = 'A' },
                new RotorSetting { Name = "II", Map = "AJDKSIRUXBLHWTMCQGZNPYFVOE", Notches = "E", StartingPosition = 'B' },
                new RotorSetting { Name = "III", Map = "BDFHJLCPRTXVZNYEIWGAKMUSQO", Notches = "V", StartingPosition = 'C' },
            },
            Reflector = new ReflectorSetting { Name = "B", Map = "YRUHQSLDPXNGOKMIEBFZCWVJAT" },
            Plugboard = new PlugBoardSetting { Pairs = { "AB", "CD" } },
            BypassCharacters = { ' ', '.' },
        };

        private static string EncodeAll(EnigmaMachine machine, string message)
        {
            return new string(message.Select(machine.Encode).ToArray());
        }

        [Fact]
        public void EnigmaMachine_GetSettings_ShouldReturnInitalState()
        {
            // Arrange
            var setting = CreateSetting();
            var machine = new EnigmaMachine(setting);

            // Act
            var result = Assert.IsType<EnigmaMachineSetting>(machine.GetSettings());

            // Assert
            Assert.Equal(setting.Id, result.Id);
            Assert.Equal(setting.Date, result.Date);
            Assert.Equal(setting.Name, result.Name);
            Assert.Equal(setting.Summary, result.Summary);
            Assert.Equal(EnigmaMachineSetting.MachineType, result.Type);
            Assert.Equal(new[] { "A", "B", "C" }, result.Rotors.Select(r => r.StartingPosition.ToString()));
            Assert.Equal(new[] { "AB", "CD" }, result.Plugboard.Pairs);
            Assert.Equal(setting.BypassCharacters, result.BypassCharacters);
            Assert.Equal("B", result.Reflector.Name);
        }

        [Fact]
        public void EnigmaMachine_GetSettings_CanSerilaize()
        {
            // Arrange
            var original = new EnigmaMachine(CreateSetting());
            const string message = "HELLO WORLD.";

            // Act
            var json = JsonSerializer.Serialize((EnigmaMachineSetting)original.GetSettings());
            var reloaded = JsonSerializer.Deserialize<EnigmaMachineSetting>(json)!;
            var restored = new EnigmaMachine(reloaded);

            // Assert
            Assert.Equal(new[] { "AB", "CD" }, reloaded.Plugboard.Pairs);
            Assert.Equal(EncodeAll(original, message), EncodeAll(restored, message));
        }

        [Fact]
        public void EnigmaMachine_FromSetting_StartsAtStartingPositionWhenPositionIsNull()
        {
            // Arrange
            var setting = CreateSetting();

            // Act
            var machine = new EnigmaMachine(setting);

            // Assert
            Assert.Equal(new[] { 'A', 'B', 'C' }, machine.GetPositions().Values);
        }

        [Fact]
        public void EnigmaMachine_FromSetting_AppliesBypassCharacters()
        {
            // Arrange
            var machine = new EnigmaMachine(CreateSetting());

            // Act
            var result = EncodeAll(machine, "AB CD.");

            // Assert
            Assert.Equal(' ', result[2]);
            Assert.Equal('.', result[5]);
        }

        [Fact]
        public void EnigmaMachine_FromSetting_EncodeDecode_ShouldReturnOriginalMessage()
        {
            // Arrange
            var machine = new EnigmaMachine(CreateSetting());
            const string message = "ATTACK AT DAWN.";

            // Act
            var encoded = EncodeAll(machine, message);
            machine.Reset();
            var decoded = EncodeAll(machine, encoded);

            // Assert
            Assert.NotEqual(message, encoded);
            Assert.Equal(message, decoded);
        }

        [Fact]
        public void EnigmaMachine_FromSetting_RejectsWrongType()
        {
            // Arrange
            var setting = CreateSetting();
            setting.Type = "Caesar";

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new EnigmaMachine(setting));
        }

        [Fact]
        public void EnigmaMachine_Encode_RejectsCharacterOutsideAlphabet()
        {
            // Arrange
            var machine = new EnigmaMachine(CreateSetting());

            // Act & Assert
            Assert.Throws<ArgumentException>(() => machine.Encode('a'));
        }

        [Fact]
        public void EnigmaMachine_GetPositions_AllowsDuplicateRotorNames()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", name: "I"),
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", name: "I"),
            };
            var machine = new EnigmaMachine(rotors, new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT"), null);

            // Act
            var positions = machine.GetPositions();

            // Assert
            Assert.Equal(new[] { "0:I", "1:I" }, positions.Keys);
        }
    }
}
