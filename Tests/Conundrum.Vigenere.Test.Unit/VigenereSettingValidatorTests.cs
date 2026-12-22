using Conundrum.Model;

namespace Conundrum.Vigenere.Test.Unit
{
    public class VigenereSettingValidatorTests
    {
        private static VigenereMachineSetting Setting(string variant = VigenereVariants.Vigenere, string? key = "LEMON") => new()
        {
            Name = "Dawn",
            Variant = variant,
            Key = key!,
            BypassCharacters = { ' ', '-' },
        };

        private static void AssertOnlyError(string error, VigenereMachineSetting setting)
        {
            Assert.Equal(new[] { error }, VigenereSettingValidator.Validate(setting));
            Assert.Throws<ArgumentException>(() => new VigenereMachine(setting));
        }

        [Fact]
        public void EveryVariantWithItsExampleKey_IsValid()
        {
            // Act & Assert
            Assert.All(VigenereCatalog.Variants, v => Assert.Empty(VigenereSettingValidator.Validate(Setting(v.Id, v.ExampleKey))));
        }

        [Fact]
        public void Null_IsAnError()
        {
            // Act & Assert
            Assert.Equal(new[] { "Setting is required." }, VigenereSettingValidator.Validate(null));
            Assert.Throws<ArgumentNullException>(() => new VigenereMachine(null!));
        }

        [Theory]
        [InlineData("")]
        [InlineData("Porta")]
        [InlineData("vigenere")]
        public void UnknownVariant_IsAnError_AndCannotBuildAMachine(string variant)
        {
            // Act & Assert
            AssertOnlyError($"Unknown variant '{variant}'.", Setting(variant));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("ABCDEFGHIJKLMNOPQRSTUVWXYZABCDEFGHIJKLMNO")] // 41
        public void KeyOfTheWrongLength_IsAnError_AndCannotBuildAMachine(string? key)
        {
            // Act & Assert
            AssertOnlyError("Key must have 1 to 40 characters.", Setting(key: key));
        }

        [Fact]
        public void KeyOfTheGreatestLength_IsValid()
        {
            // Act & Assert
            Assert.Empty(VigenereSettingValidator.Validate(Setting(key: new string('K', 40))));
        }

        [Theory]
        [InlineData(VigenereVariants.Vigenere, "LEMON1", "Key must contain only A-Z.")]
        [InlineData(VigenereVariants.Vigenere, "lemon", "Key must contain only A-Z.")]
        [InlineData(VigenereVariants.Autokey, "QUEEN LY", "Key must contain only A-Z.")]
        [InlineData(VigenereVariants.Gronsfeld, "LEMON", "Key must contain only 0-9.")]
        public void KeyTheVariantDoesNotTake_IsAnError_AndCannotBuildAMachine(string variant, string key, string error)
        {
            // Act & Assert
            AssertOnlyError(error, Setting(variant, key));
        }

        [Fact]
        public void BypassedLetter_IsAnError_AndCannotBuildAMachine()
        {
            // Arrange
            var setting = Setting();
            setting.BypassCharacters.Add('X');

            // Act & Assert
            AssertOnlyError("Bypass characters must not be letters A-Z.", setting);
        }

        [Fact]
        public void WrongType_IsAnError_AndCannotBuildAMachine()
        {
            // Arrange
            var setting = Setting();
            setting.Type = CaesarMachineSetting.MachineType;

            // Act & Assert
            AssertOnlyError("Type must be 'Vigenere'.", setting);
        }

        [Fact]
        public void MissingName_IsAnError_ButStillBuildsAMachine()
        {
            // Arrange
            var setting = Setting();
            setting.Name = " ";

            // Act & Assert
            Assert.Equal(new[] { "Name is required." }, VigenereSettingValidator.Validate(setting));
            Assert.Equal("LEMON", new VigenereMachine(setting).UpcomingKey);
        }

        [Fact]
        public void Validate_ReportsEveryError()
        {
            // Arrange
            var setting = new VigenereMachineSetting { Type = "Other", BypassCharacters = { 'A' } };

            // Act & Assert: the type, name, variant, key and bypass characters are all wrong.
            Assert.Equal(5, VigenereSettingValidator.Validate(setting).Count);
        }

        [Fact]
        public void NullBypassCharacters_MeansNone()
        {
            // Arrange
            var setting = Setting();
            setting.BypassCharacters = null!;

            // Act & Assert
            Assert.Empty(VigenereSettingValidator.Validate(setting));
            Assert.Empty(new VigenereMachine(setting).ByPassCharacters);
        }
    }
}
