using Conundrum.Model;

namespace Conundrum.Vigenere.Test.Unit
{
    public class VigenereMachineTests
    {
        private static VigenereMachineSetting Setting(string variant = VigenereVariants.Vigenere, string key = "LEMON") => new()
        {
            Name = "Dawn",
            Variant = variant,
            Key = key,
            BypassCharacters = { ' ' },
        };

        [Fact]
        public void UpcomingKey_RepeatsTheKey()
        {
            // Arrange
            var machine = new VigenereMachine(Setting());
            Assert.Equal("LEMON", machine.UpcomingKey);

            // Act
            machine.Encode('A');
            machine.Encode('T');

            // Assert
            Assert.Equal("MONLE", machine.UpcomingKey);
            Assert.Equal('M', Assert.Contains("Vigenere", (IDictionary<string, char>)machine.GetPositions()));
        }

        [Fact]
        public void UpcomingKey_OfAutokey_TakesThePlaintextInBothDirections()
        {
            // Arrange
            var encoder = new VigenereMachine(Setting(VigenereVariants.Autokey, "KILT"));
            var decoder = new VigenereMachine(Setting(VigenereVariants.Autokey, "KILT"));

            // Act
            var ciphertext = string.Concat("MEE".Select(encoder.Encode));
            foreach (char letter in ciphertext)
            {
                decoder.Decode(letter);
            }

            // Assert
            Assert.Equal("TMEE", encoder.UpcomingKey);
            Assert.Equal("TMEE", decoder.UpcomingKey);
        }

        [Fact]
        public void BypassAndRejectedCharacters_DoNotUseUpTheKey()
        {
            // Arrange
            var machine = new VigenereMachine(Setting());

            // Act & Assert
            Assert.Equal(' ', machine.Encode(' '));
            Assert.Equal(' ', machine.Decode(' '));
            Assert.Throws<ArgumentException>(() => machine.Encode('!'));
            Assert.Throws<ArgumentException>(() => machine.Decode('a'));
            Assert.Equal("LEMON", machine.UpcomingKey);
        }

        [Theory]
        [InlineData(VigenereVariants.Vigenere)]
        [InlineData(VigenereVariants.Autokey)]
        public void Reset_GoesBackToTheStartOfTheKey(string variant)
        {
            // Arrange
            var machine = new VigenereMachine(Setting(variant));
            var first = string.Concat("ATTACKATDAWN".Select(machine.Encode));

            // Act
            machine.Reset();

            // Assert
            Assert.Equal("LEMON", machine.UpcomingKey);
            Assert.Equal(first, string.Concat("ATTACKATDAWN".Select(machine.Encode)));
        }

        [Fact]
        public void AMixedAlphabetOfAToZ_IsAVigenere()
        {
            // Arrange
            var plain = new VigenereMachine(Setting());
            var mixed = Setting(VigenereVariants.QuagmireIII);
            mixed.Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            // Act & Assert
            Assert.Equal(string.Concat("ATTACK AT DAWN".Select(plain.Encode)), string.Concat("ATTACK AT DAWN".Select(new VigenereMachine(mixed).Encode)));
        }

        [Fact]
        public void AMixedAlphabet_CountsTheLetterAndTheKeyAlongIt()
        {
            // Arrange: K is the first letter of this alphabet, so the key K shifts by nothing, and R by one.
            var setting = Setting(VigenereVariants.QuagmireIII, "KR");
            setting.Alphabet = "KRYPTOSABCDEFGHIJLMNQUVWXZ";
            var machine = new VigenereMachine(setting);

            // Act & Assert: the last letter goes round to the first.
            Assert.Equal("KYZK", string.Concat("KRZZ".Select(machine.Encode)));
        }

        [Fact]
        public void GetSettings_KeepsEveryFieldOfItsSetting()
        {
            // Arrange
            var source = new VigenereMachineSetting
            {
                Id = "665f1c2e9b1d4a3f2c8e7a10",
                Date = new DateOnly(2026, 12, 20),
                Name = "Dawn",
                Summary = "A summary",
                OwnerUserId = "owner-1",
                Revision = 4,
                Variant = VigenereVariants.QuagmireIII,
                Key = "PALIMPSEST",
                Alphabet = "KRYPTOSABCDEFGHIJLMNQUVWXZ",
                BypassCharacters = { ' ' },
            };
            var machine = new VigenereMachine(source);
            machine.Encode('A'); // what the machine does must not change what is saved

            // Act
            var settings = (VigenereMachineSetting)machine.GetSettings();

            // Assert
            Assert.Equivalent(source, settings, strict: true);
            Assert.NotSame(source, settings);
            settings.BypassCharacters.Add('-');
            Assert.Equal(new[] { ' ' }, machine.ByPassCharacters);

            // A field left at its default would pass even if the machine dropped it, so a new one must be set above.
            var blank = new VigenereMachineSetting();
            Assert.All(
                typeof(VigenereMachineSetting).GetProperties().Where(p => p.CanWrite && p.Name != nameof(VigenereMachineSetting.Type)),
                p => Assert.NotEqual(p.GetValue(blank), p.GetValue(source)));
        }
    }
}
