using System.Text.Json;
using Conundrum.Caesar;
using Conundrum.Crypto;
using Conundrum.Enigma;
using Conundrum.Model;
using Conundrum.Vigenere;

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
                CaesarMachineSetting.MachineType => new CaesarMachine(JsonSerializer.Deserialize<CaesarMachineSetting>(json)!),
                VigenereMachineSetting.MachineType => new VigenereMachine(JsonSerializer.Deserialize<VigenereMachineSetting>(json)!),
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

        private static CaesarMachineSetting CreateCaesarSetting() => new()
        {
            Name = "Shift",
            Map = Alphabet,
            StartingPosition = 'A',
            BypassCharacters = { ' ' },
        };

        private static VigenereMachineSetting CreateVigenereSetting() => new()
        {
            Name = "Queenly",
            Variant = VigenereVariants.Autokey,
            Key = "QUEENLY",
            BypassCharacters = { ' ' },
        };

        [Fact]
        public void MixedCollection_RebuildsTheRightMachineForEachDocument()
        {
            // Arrange
            var documents = new[]
            {
                JsonSerializer.Serialize(CreateEnigmaSetting()),
                JsonSerializer.Serialize(CreateCaesarSetting()),
                JsonSerializer.Serialize(CreateVigenereSetting()),
            };

            // Act
            var machines = documents.Select(BuildMachine).ToList();

            // Assert
            Assert.IsType<EnigmaMachine>(machines[0]);
            Assert.IsType<CaesarMachine>(machines[1]);
            Assert.IsType<VigenereMachine>(machines[2]);
        }

        [Fact]
        public void Discriminator_IsSetByConstructor_AndSurvivesJson()
        {
            // Arrange
            var enigmaJson = JsonSerializer.Serialize(new EnigmaMachineSetting());
            var caesarJson = JsonSerializer.Serialize(new CaesarMachineSetting());
            var vigenereJson = JsonSerializer.Serialize(new VigenereMachineSetting());

            // Act
            var enigma = JsonSerializer.Deserialize<CipherSetting>(enigmaJson)!;
            var caesar = JsonSerializer.Deserialize<CipherSetting>(caesarJson)!;
            var vigenere = JsonSerializer.Deserialize<CipherSetting>(vigenereJson)!;

            // Assert
            Assert.Equal(EnigmaMachineSetting.MachineType, enigma.Type);
            Assert.Equal(CaesarMachineSetting.MachineType, caesar.Type);
            Assert.Equal(VigenereMachineSetting.MachineType, vigenere.Type);
        }

        [Fact]
        public void EnigmaMachine_RejectsDocumentStoredWithAnotherDiscriminator()
        {
            // Arrange
            var caesarJson = JsonSerializer.Serialize(CreateCaesarSetting());
            var enigmaSetting = JsonSerializer.Deserialize<EnigmaMachineSetting>(caesarJson)!;

            // Act & Assert: a Caesar document has no rotors and the wrong Type, so the constructor refuses it
            // (with ArgumentNullException for the missing rotors, an ArgumentException subtype).
            Assert.Equal(CaesarMachineSetting.MachineType, enigmaSetting.Type);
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
        public void CaesarSetting_ReloadedMachine_DecodesTheMessage()
        {
            // Arrange
            var json = JsonSerializer.Serialize(CreateCaesarSetting());
            var ciphertext = EncodeAll(BuildMachine(json), "HELLO WORLD");

            // Act
            var reloaded = (CaesarMachine)BuildMachine(json);
            var plaintext = string.Concat(ciphertext.Select(reloaded.Decode));

            // Assert
            Assert.Equal("IGOPT CVZUN", ciphertext);
            Assert.Equal("HELLO WORLD", plaintext);
        }

        [Fact]
        public void CaesarSetting_StoredBeforeBypassCharactersAndSteps_StillLoads()
        {
            // Arrange
            var json = $$"""{ "Type": "Caesar", "Name": "Old", "Map": "{{Alphabet}}", "StartingPosition": "A" }""";

            // Act
            var machine = BuildMachine(json);

            // Assert
            Assert.Empty(machine.ByPassCharacters);
            Assert.Equal("IGOPT", EncodeAll(machine, "HELLO"));
        }

        [Fact]
        public void CaesarSetting_GetSettings_RoundTripsThroughJsonUnchanged()
        {
            // Arrange
            var original = CreateCaesarSetting();
            original.Step = 3;
            var machine = new CaesarMachine(original);
            EncodeAll(machine, "HELLO");

            // Act
            var json = JsonSerializer.Serialize((CaesarMachineSetting)machine.GetSettings());
            var reloaded = JsonSerializer.Deserialize<CaesarMachineSetting>(json)!;

            // Assert
            Assert.Equal(original.Type, reloaded.Type);
            Assert.Equal(original.Name, reloaded.Name);
            Assert.Equal(original.Map, reloaded.Map);
            Assert.Equal(original.StartingPosition, reloaded.StartingPosition);
            Assert.Equal(original.Step, reloaded.Step);
            Assert.Equal(original.BypassCharacters, reloaded.BypassCharacters);
        }

        [Fact]
        public void VigenereSetting_StoredHalfwayThroughTheMessage_ReadsTheRest()
        {
            // Arrange
            var json = JsonSerializer.Serialize(CreateVigenereSetting());
            var ciphertext = EncodeAll(BuildMachine(json), "ATTACK AT DAWN");
            var reader = (VigenereMachine)BuildMachine(json);
            var start = string.Concat(ciphertext[..7].Select(reader.Decode));

            // Act
            var halfway = JsonSerializer.Deserialize<VigenereMachineSetting>(JsonSerializer.Serialize((VigenereMachineSetting)reader.GetSettings()))!;
            halfway.Key = reader.UpcomingKey;
            var rest = string.Concat(ciphertext[7..].Select(new VigenereMachine(halfway).Decode));

            // Assert
            Assert.Equal("QNXEPV YT WTWP", ciphertext);
            Assert.Equal("ATTACK ", start);
            Assert.Equal("AT DAWN", rest);
        }
    }
}
