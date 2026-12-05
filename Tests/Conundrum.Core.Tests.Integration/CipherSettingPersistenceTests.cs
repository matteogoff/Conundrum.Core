using System.Text.Json;
using Conundrum.Ceasar;
using Conundrum.Crypto;
using Conundrum.Enigma;
using Conundrum.Model;

namespace Conundrum.Core.Tests.Integration
{
    /// <summary>
    /// Covers the persistence contract shared by every cipher: the <see cref="CipherSetting.Type"/> discriminator
    /// decides which machine a stored document rebuilds into, and each concrete setting must round-trip through
    /// JSON with no custom converters.
    /// </summary>
    public class CipherSettingPersistenceTests
    {
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private static string EncodeAll(ICipherMachine machine, string text)
        {
            return new string(text.Select(machine.Encode).ToArray());
        }

        /// <summary>
        /// Mirrors how a heterogeneous "Ciphers" collection is read back: peek at the base shape for the
        /// discriminator, then deserialize the concrete setting and build the matching machine.
        /// </summary>
        private static ICipherMachine BuildMachine(string json)
        {
            var header = JsonSerializer.Deserialize<CipherSetting>(json)!;
            return header.Type switch
            {
                EnigmaMachineSetting.MachineType => new EnigmaMachine(JsonSerializer.Deserialize<EnigmaMachineSetting>(json)!),
                CeasarMachineSetting.MachineType => new CeasarMachine(JsonSerializer.Deserialize<CeasarMachineSetting>(json)!),
                _ => throw new InvalidOperationException($"Unknown cipher type '{header.Type}'."),
            };
        }

        private static EnigmaMachineSetting CreateEnigmaSetting() => new()
        {
            Name = "Enigma I",
            Rotors =
            {
                new RotorSetting { Name = "I", Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ", Notches = "Q" },
                new RotorSetting { Name = "II", Map = "AJDKSIRUXBLHWTMCQGZNPYFVOE", Notches = "E" },
                new RotorSetting { Name = "III", Map = "BDFHJLCPRTXVZNYEIWGAKMUSQO", Notches = "V" },
            },
            Reflector = new ReflectorSetting { Name = "B", Map = "YRUHQSLDPXNGOKMIEBFZCWVJAT" },
        };

        private static CeasarMachineSetting CreateCaesarSetting() => new()
        {
            Name = "Shift",
            Map = Alphabet,
            StartingPosition = 'A',
        };

        [Fact]
        public void MixedCollection_RebuildsTheRightMachineForEachDocument()
        {
            // Arrange
            var documents = new[]
            {
                JsonSerializer.Serialize(CreateEnigmaSetting()),
                JsonSerializer.Serialize(CreateCaesarSetting()),
            };

            // Act
            var machines = documents.Select(BuildMachine).ToList();

            // Assert
            Assert.IsType<EnigmaMachine>(machines[0]);
            Assert.IsType<CeasarMachine>(machines[1]);
        }

        [Fact]
        public void Discriminator_IsSetByConstructor_AndSurvivesJson()
        {
            // Arrange
            var enigmaJson = JsonSerializer.Serialize(new EnigmaMachineSetting());
            var caesarJson = JsonSerializer.Serialize(new CeasarMachineSetting());

            // Act
            var enigma = JsonSerializer.Deserialize<CipherSetting>(enigmaJson)!;
            var caesar = JsonSerializer.Deserialize<CipherSetting>(caesarJson)!;

            // Assert
            Assert.Equal(EnigmaMachineSetting.MachineType, enigma.Type);
            Assert.Equal(CeasarMachineSetting.MachineType, caesar.Type);
        }

        [Fact]
        public void EnigmaMachine_RejectsDocumentStoredWithAnotherDiscriminator()
        {
            // Arrange
            var caesarJson = JsonSerializer.Serialize(CreateCaesarSetting());
            var enigmaSetting = JsonSerializer.Deserialize<EnigmaMachineSetting>(caesarJson)!;

            // Act & Assert: a Caesar document has no rotors and the wrong Type, so the constructor refuses it
            // (with ArgumentNullException for the missing rotors, an ArgumentException subtype).
            Assert.Equal(CeasarMachineSetting.MachineType, enigmaSetting.Type);
            Assert.ThrowsAny<ArgumentException>(() => new EnigmaMachine(enigmaSetting));
        }

        [Fact]
        public void CaesarSetting_RoundTrip_ProducesTheExpectedProgressiveShift()
        {
            // Arrange
            var json = JsonSerializer.Serialize(CreateCaesarSetting());
            var machine = BuildMachine(json);

            // Act
            var first = EncodeAll(machine, "HELLO");
            machine.Reset();
            var second = EncodeAll(machine, "HELLO");

            // Assert: the position advances before each letter, so the shift grows by one per character.
            Assert.Equal("IGOPT", first);
            Assert.Equal(first, second);
        }

        [Fact]
        public void CaesarSetting_GetSettings_RoundTripsThroughJsonUnchanged()
        {
            // Arrange
            var original = CreateCaesarSetting();
            var machine = new CeasarMachine(original);
            EncodeAll(machine, "HELLO");

            // Act
            var json = JsonSerializer.Serialize((CeasarMachineSetting)machine.GetSettings());
            var reloaded = JsonSerializer.Deserialize<CeasarMachineSetting>(json)!;

            // Assert
            Assert.Equal(original.Type, reloaded.Type);
            Assert.Equal(original.Name, reloaded.Name);
            Assert.Equal(original.Map, reloaded.Map);
            Assert.Equal(original.StartingPosition, reloaded.StartingPosition);
        }
    }
}
