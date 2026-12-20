using System;
using System.Collections.Generic;
using Conundrum.Caesar;
using Conundrum.Model;
using Xunit;

namespace Conundrum.Caesar.Test.Unit
{
    public class CaesarMachineTests
    {
        [Fact]
        public void Constructor_ShouldInitializePropertiesCorrectly()
        {
            // Arrange
            string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            char startingPosition = 'C';
            string name = "TestRotor";

            // Act
            var caesarMachine = new CaesarMachine(key, startingPosition, name);

            // Assert
            Assert.Equal('C', caesarMachine.Position);
            var settings = Assert.IsType<CaesarMachineSetting>(caesarMachine.GetSettings());
            Assert.Equal('C', settings.StartingPosition);
            Assert.Equal(name, settings.Name);
            Assert.Equal(CaesarMachineSetting.MachineType, settings.Type);
        }

        [Fact]
        public void Encode_ShouldReturnCorrectlyEncodedCharacter()
        {
            // Arrange
            string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var caesarMachine = new CaesarMachine(key, 'A');

            // Act
            char result = caesarMachine.Encode('A');

            // Assert
            Assert.Equal('B', result);
        }

        [Fact]
        public void Rotate_ShouldUpdatePositionCorrectly()
        {
            // Arrange
            string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var caesarMachine = new CaesarMachine(key, 'A');

            // Act
            caesarMachine.Rotate();

            // Assert
            Assert.Equal('B', caesarMachine.Position);
        }

        [Fact]
        public void Reset_ShouldRestoreStartingPosition()
        {
            // Arrange
            string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var caesarMachine = new CaesarMachine(key, 'C');

            // Act
            caesarMachine.Rotate();
            caesarMachine.Reset();

            // Assert
            Assert.Equal('C', caesarMachine.Position);
        }

        [Fact]
        public void Constructor_FromSetting_ShouldMatchKeyConstructor()
        {
            // Arrange
            var settings = new CaesarMachineSetting { Map = "ABCDEFGHIJKLMNOPQRSTUVWXYZ", StartingPosition = 'D', Name = "TestRotor" };
            var expected = new CaesarMachine(settings.Map, 'D', "TestRotor");

            // Act
            var caesarMachine = new CaesarMachine(settings);

            // Assert
            Assert.Equal(expected.Encode('H'), caesarMachine.Encode('H'));
        }

        [Fact]
        public void Encode_ShouldHonorBypassAndRejectUnknownCharacters()
        {
            // Arrange
            var caesarMachine = new CaesarMachine("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            caesarMachine.ByPassCharacters.Add(' ');

            // Act & Assert
            Assert.Equal(' ', caesarMachine.Encode(' '));
            Assert.Throws<ArgumentException>(() => caesarMachine.Encode('!'));
        }

        [Fact]
        public void Decode_ShouldStepLikeEncode()
        {
            // Arrange
            var encoder = new CaesarMachine("KRYPTOSABCDEFGHIJLMNQUVWXZ", 'Y');
            var decoder = new CaesarMachine("KRYPTOSABCDEFGHIJLMNQUVWXZ", 'Y');

            foreach (var letter in "HELLO")
            {
                // Act
                var decoded = decoder.Decode(encoder.Encode(letter));

                // Assert
                Assert.Equal(letter, decoded);
                Assert.Equal(encoder.Position, decoder.Position);
            }
        }

        [Theory]
        [InlineData(' ')]
        [InlineData('!')]
        public void BypassAndRejectedCharacters_ShouldNotMoveThePosition(char input)
        {
            // Arrange
            var caesarMachine = new CaesarMachine(new CaesarMachineSetting { Map = "ABCDEFGHIJKLMNOPQRSTUVWXYZ", StartingPosition = 'C', BypassCharacters = { ' ' } });

            // Act
            if (input == ' ')
            {
                Assert.Equal(input, caesarMachine.Encode(input));
                Assert.Equal(input, caesarMachine.Decode(input));
            }
            else
            {
                Assert.Throws<ArgumentException>(() => caesarMachine.Encode(input));
                Assert.Throws<ArgumentException>(() => caesarMachine.Decode(input));
            }

            // Assert
            Assert.Equal('C', caesarMachine.Position);
        }

        [Fact]
        public void ShortKey_ShouldEncodeAndDecodeItsOwnAlphabet()
        {
            // Arrange: the alphabet is A-C, but the key's characters can be anything.
            var caesarMachine = new CaesarMachine("XYZ", 'B');

            // Act
            var encoded = string.Concat("ABCC".Select(caesarMachine.Encode));
            caesarMachine.Reset();
            var decoded = string.Concat(encoded.Select(caesarMachine.Decode));

            // Assert
            Assert.Equal("ZYXY", encoded);
            Assert.Equal("ABCC", decoded);
            Assert.Throws<ArgumentException>(() => caesarMachine.Decode('A'));
        }

        [Theory]
        [InlineData(0, 'C')]
        [InlineData(1, 'D')]
        [InlineData(25, 'B')]
        public void Encode_ShouldMoveThePositionByTheStep(int step, char expected)
        {
            // Arrange
            var caesarMachine = new CaesarMachine("ABCDEFGHIJKLMNOPQRSTUVWXYZ", 'C', step: step);

            // Act
            caesarMachine.Encode('A');

            // Assert
            Assert.Equal(expected, caesarMachine.Position);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(26)]
        public void Constructor_ShouldRejectAStepOutsideTheAlphabet(int step)
        {
            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new CaesarMachine("ABCDEFGHIJKLMNOPQRSTUVWXYZ", step: step));
        }

        [Theory]
        [InlineData("", 'A')]
        [InlineData("ABCA", 'A')]
        [InlineData("ABC", 'D')]
        [InlineData("ABC", '@')]
        public void Constructor_ShouldRejectAKeyOrStartItCannotUse(string key, char startingPosition)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new CaesarMachine(key, startingPosition));
        }

        [Fact]
        public void GetSettings_ShouldCopyTheBypassCharacters()
        {
            // Arrange
            var caesarMachine = new CaesarMachine(new CaesarMachineSetting { Map = "ABCDEFGHIJKLMNOPQRSTUVWXYZ", BypassCharacters = { ' ', '-' } });

            // Act
            var settings = (CaesarMachineSetting)caesarMachine.GetSettings();
            settings.BypassCharacters.Add('.');

            // Assert
            Assert.Equal(new[] { ' ', '-', '.' }, settings.BypassCharacters);
            Assert.Equal(new[] { ' ', '-' }, caesarMachine.ByPassCharacters);
        }

        [Fact]
        public void GetSettings_ShouldKeepTheIdentityOfItsSetting()
        {
            // Arrange
            var source = new CaesarMachineSetting
            {
                Id = "665f1c2e9b1d4a3f2c8e7a10",
                Date = new DateOnly(2026, 12, 20),
                Name = "Keyword",
                Summary = "A summary",
                OwnerUserId = "owner-1",
                Revision = 4,
                Map = "KRYPTOSABCDEFGHIJLMNQUVWXZ",
                StartingPosition = 'K',
                Step = 3,
                BypassCharacters = { ' ' },
            };
            var caesarMachine = new CaesarMachine(source);
            caesarMachine.Encode('A'); // what the machine does must not change what is saved

            // Act
            var settings = (CaesarMachineSetting)caesarMachine.GetSettings();

            // Assert
            Assert.Equivalent(source, settings, strict: true);
            Assert.NotSame(source, settings);

            // A field left at its default would pass even if the machine dropped it, so a new one must be set above.
            var blank = new CaesarMachineSetting();
            Assert.All(
                typeof(CaesarMachineSetting).GetProperties().Where(p => p.CanWrite && p.Name != nameof(CaesarMachineSetting.Type)),
                p => Assert.NotEqual(p.GetValue(blank), p.GetValue(source)));
        }

        [Fact]
        public void GetSettings_WithoutASetting_ShouldHaveNoIdentity()
        {
            // Act
            var settings = (CaesarMachineSetting)new CaesarMachine("ABCDEFGHIJKLMNOPQRSTUVWXYZ").GetSettings();

            // Assert
            Assert.Null(settings.Id);
            Assert.Null(settings.OwnerUserId);
            Assert.Null(settings.Summary);
            Assert.Equal(1, settings.Revision);
        }
    }
}