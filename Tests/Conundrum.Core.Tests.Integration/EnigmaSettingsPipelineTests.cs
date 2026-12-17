using System.Text.Json;
using Conundrum.Crypto;
using Conundrum.Enigma;
using Conundrum.Enigma.Catalog;
using Conundrum.Model;

namespace Conundrum.Core.Tests.Integration
{
    /// <summary>
    /// Exercises the whole Enigma settings pipeline across <c>Conundrum.Model</c>, <c>Conundrum.Enigma</c> and
    /// System.Text.Json, the way the server uses it: validate → build → encode → <c>GetSettings()</c> → persist →
    /// reload → rebuild → decode.
    /// </summary>
    public class EnigmaSettingsPipelineTests
    {
        private const string Message = "ATTACK AT DAWN. HOLD THE LINE.";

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

        private static string EncodeAll(ICipherMachine machine, string text)
        {
            return new string(text.Select(machine.Encode).ToArray());
        }

        private static EnigmaMachineSetting RoundTrip(EnigmaMachineSetting setting)
        {
            var json = JsonSerializer.Serialize(setting);
            return JsonSerializer.Deserialize<EnigmaMachineSetting>(json)!;
        }

        [Fact]
        public void ValidSetting_SurvivesJsonRoundTrip_AndReceiverDecodesSendersCiphertext()
        {
            // Arrange
            var setting = CreateSetting();
            Assert.Empty(EnigmaSettingValidator.Validate(setting));
            var sender = new EnigmaMachine(setting);

            // Act
            var ciphertext = EncodeAll(sender, Message);
            var reloaded = RoundTrip(setting);
            var receiver = new EnigmaMachine(reloaded);
            var plaintext = EncodeAll(receiver, ciphertext);

            // Assert
            Assert.Empty(EnigmaSettingValidator.Validate(reloaded));
            Assert.NotEqual(Message, ciphertext);
            Assert.Equal(Message, plaintext);
        }

        [Fact]
        public void SavedMidMessageState_ResumesExactlyWhereTheSenderStopped()
        {
            // Arrange
            var expected = EncodeAll(new EnigmaMachine(CreateSetting()), Message);
            var half = Message.Length / 2;
            var first = new EnigmaMachine(CreateSetting());

            // Act
            var part1 = EncodeAll(first, Message[..half]);
            var saved = RoundTrip((EnigmaMachineSetting)first.GetSettings());
            var resumed = new EnigmaMachine(saved);
            var positionsAfterReload = resumed.GetPositions();
            var part2 = EncodeAll(resumed, Message[half..]);

            // Assert
            Assert.All(saved.Rotors, r => Assert.NotNull(r.Position));
            Assert.Equal(first.GetPositions(), positionsAfterReload);
            Assert.Equal(expected, part1 + part2);
        }

        [Fact]
        public void GetSettings_PreservesIdentityFields_ThroughSerializationAndRebuild()
        {
            // Arrange
            var original = CreateSetting();
            var machine = new EnigmaMachine(original);
            EncodeAll(machine, Message);

            // Act
            var reloaded = RoundTrip((EnigmaMachineSetting)machine.GetSettings());
            var rebuilt = (EnigmaMachineSetting)new EnigmaMachine(reloaded).GetSettings();

            // Assert
            Assert.Equal(original.Id, rebuilt.Id);
            Assert.Equal(original.Date, rebuilt.Date);
            Assert.Equal(original.Name, rebuilt.Name);
            Assert.Equal(original.Summary, rebuilt.Summary);
            Assert.Equal(EnigmaMachineSetting.MachineType, rebuilt.Type);
            Assert.Equal(original.Plugboard.Pairs, rebuilt.Plugboard.Pairs);
            Assert.Equal(original.BypassCharacters, rebuilt.BypassCharacters);
            Assert.Equal(original.Rotors.Select(r => r.Name), rebuilt.Rotors.Select(r => r.Name));
            Assert.Equal(original.Rotors.Select(r => r.StartingPosition), rebuilt.Rotors.Select(r => r.StartingPosition));
        }

        [Fact]
        public void ReloadedSettingWithSelfMappingReflector_IsRejectedByValidator()
        {
            // Arrange
            var setting = CreateSetting();
            setting.Reflector.Map = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            // Act
            var errors = EnigmaSettingValidator.Validate(RoundTrip(setting));

            // Assert
            Assert.Contains(errors, e => e.Contains("Reflector", StringComparison.Ordinal));
        }

        [Fact]
        public void ReloadedSettingWithReusedPlugboardLetter_IsRejectedByValidator()
        {
            // Arrange
            var setting = CreateSetting();
            setting.Plugboard.Pairs.Add("AE");

            // Act
            var errors = EnigmaSettingValidator.Validate(RoundTrip(setting));

            // Assert
            Assert.Contains(errors, e => e.Contains("Plugboard", StringComparison.Ordinal));
        }
    }
}
