using Conundrum.Model;

namespace Conundrum.Caesar.Test.Unit
{
    public class CaesarSettingValidatorTests
    {
        private const string MapError = "Map must contain each letter A-Z exactly once.";

        private static CaesarMachineSetting CreateSetting() => new()
        {
            Name = "Keyword",
            Map = "KRYPTOSABCDEFGHIJLMNQUVWXZ",
            StartingPosition = 'K',
            BypassCharacters = { ' ', '-' },
        };

        [Fact]
        public void Validate_ValidSetting_ReturnsNoErrors()
        {
            // Act & Assert
            Assert.Empty(CaesarSettingValidator.Validate(CreateSetting()));
        }

        [Fact]
        public void Validate_Null_IsAnError()
        {
            // Act & Assert
            Assert.Equal(new[] { "Setting is required." }, CaesarSettingValidator.Validate(null));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXY")]
        [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZA")]
        [InlineData("AACDEFGHIJKLMNOPQRSTUVWXYZ")]
        [InlineData("abcdefghijklmnopqrstuvwxyz")]
        [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXY1")]
        public void MapThatIsNotAPermutation_IsAnError_AndCannotBuildAMachine(string? map)
        {
            // Arrange
            var setting = CreateSetting();
            setting.Map = map!;

            // Act & Assert
            Assert.Equal(new[] { MapError }, CaesarSettingValidator.Validate(setting));
            Assert.Throws<ArgumentException>(() => new CaesarMachine(setting));
        }

        [Theory]
        [InlineData('a')]
        [InlineData('1')]
        [InlineData('[')]
        [InlineData('\0')]
        public void StartingPositionThatIsNotALetter_IsAnError_AndCannotBuildAMachine(char start)
        {
            // Arrange
            var setting = CreateSetting();
            setting.StartingPosition = start;

            // Act & Assert
            Assert.Equal(new[] { "Starting position must be a letter A-Z." }, CaesarSettingValidator.Validate(setting));
            Assert.Throws<ArgumentException>(() => new CaesarMachine(setting));
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(26)]
        public void StepOutsideTheAlphabet_IsAnError_AndCannotBuildAMachine(int step)
        {
            // Arrange
            var setting = CreateSetting();
            setting.Step = step;

            // Act & Assert
            Assert.Equal(new[] { "Step must be between 0 and 25." }, CaesarSettingValidator.Validate(setting));
            Assert.Throws<ArgumentException>(() => new CaesarMachine(setting));
        }

        [Fact]
        public void BypassedLetter_IsAnError_AndCannotBuildAMachine()
        {
            // Arrange
            var setting = CreateSetting();
            setting.BypassCharacters.Add('X');

            // Act & Assert
            Assert.Equal(new[] { "Bypass characters must not be letters A-Z." }, CaesarSettingValidator.Validate(setting));
            Assert.Throws<ArgumentException>(() => new CaesarMachine(setting));
        }

        [Fact]
        public void WrongType_IsAnError_AndCannotBuildAMachine()
        {
            // Arrange
            var setting = CreateSetting();
            setting.Type = EnigmaMachineSetting.MachineType;

            // Act & Assert
            Assert.Equal(new[] { "Type must be 'Caesar'." }, CaesarSettingValidator.Validate(setting));
            Assert.Throws<ArgumentException>(() => new CaesarMachine(setting));
        }

        [Fact]
        public void MissingName_IsAnError_ButStillBuildsAMachine()
        {
            // Arrange
            var setting = CreateSetting();
            setting.Name = " ";

            // Act & Assert
            Assert.Equal(new[] { "Name is required." }, CaesarSettingValidator.Validate(setting));
            Assert.Equal('K', new CaesarMachine(setting).Position);
        }

        [Fact]
        public void Validate_ReportsEveryError()
        {
            // Arrange
            var setting = new CaesarMachineSetting { StartingPosition = '?', Step = 26, BypassCharacters = { 'A' } };

            // Act & Assert: the name, map, starting position, step and bypass characters are all wrong.
            Assert.Equal(5, CaesarSettingValidator.Validate(setting).Count);
        }

        [Fact]
        public void NullBypassCharacters_MeansNone()
        {
            // Arrange
            var setting = CreateSetting();
            setting.BypassCharacters = null!;

            // Act & Assert
            Assert.Empty(CaesarSettingValidator.Validate(setting));
            Assert.Empty(new CaesarMachine(setting).ByPassCharacters);
        }
    }
}
