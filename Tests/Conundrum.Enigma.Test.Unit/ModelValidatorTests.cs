using Conundrum.Enigma.Catalog;
using Conundrum.Model;

namespace Conundrum.Enigma.Test.Unit
{
    /// <summary>
    /// Validator rules that depend on the machine model.
    /// </summary>
    public class ModelValidatorTests
    {
        private static EnigmaMachineSetting Setting(string model, string rotors, string reflector, string plugs = "")
        {
            return new EnigmaMachineSetting
            {
                Name = "Test",
                Model = model,
                Rotors = rotors.Split(' ').Select(n => new RotorSetting { Name = n }).ToList(),
                Reflector = new ReflectorSetting { Name = reflector },
                Plugboard = new PlugBoardSetting { Pairs = plugs.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList() },
            };
        }

        private static IReadOnlyList<string> Validate(EnigmaMachineSetting setting) => EnigmaSettingValidator.Validate(setting);

        [Fact]
        public void Validate_UnknownModel_ReturnsError()
        {
            // Arrange
            var setting = Setting("Enigma Z", "I II III", "B");

            // Act
            var errors = Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains("not a known Enigma model"));
        }

        [Theory]
        [InlineData(EnigmaModels.EnigmaI, "I II", "B", "exactly 3 rotors")]
        [InlineData(EnigmaModels.M4, "I II III", "B-thin", "Greek wheel")]
        [InlineData(EnigmaModels.EnigmaI, "I I III", "B", "used more than once")]
        [InlineData(EnigmaModels.EnigmaI, "I II VI", "B", "'VI' is not available")]
        [InlineData(EnigmaModels.M4, "I II III IV", "B-thin", "Greek wheel 'I'")]
        [InlineData(EnigmaModels.EnigmaI, "I II III", "B-thin", "Reflector 'B-thin' is not available")]
        [InlineData(EnigmaModels.M3, "I II III", "A", "Reflector 'A' is not available")]
        [InlineData(EnigmaModels.K, "I II III", "UKW", "no plugboard", "AB")]
        [InlineData(EnigmaModels.EnigmaI, "I II III", "B", "at most 13 pairs", "AB CD EF GH IJ KL MN OP QR ST UV WX YZ AC")]
        public void Validate_SettingThatDoesNotFitTheModel_ReturnsError(string model, string rotors, string reflector, string expected, string plugs = "")
        {
            // Arrange
            var setting = Setting(model, rotors, reflector, plugs);

            // Act
            var errors = Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains(expected));
        }

        [Fact]
        public void Validate_M4WithUkwD_NeedsThreeRotorsAndNoGreekWheel()
        {
            // Arrange
            var setting = Setting(EnigmaModels.M4, "I II III", "D");
            setting.Reflector.Pairs = "AV BO CT DM EZ FN GX HQ IS KR LU PW".Split(' ').ToList();

            // Act
            var errors = Validate(setting);

            // Assert
            Assert.Empty(errors);
        }

        [Theory]
        [InlineData("AV BO CT DM EZ FN GX HQ IS KR LU", "exactly 12")]
        [InlineData("AV BO CT DM EZ FN GX HQ IS KR LU PJ", "J or Y")]
        [InlineData("AV BO CT DM EZ FN GX HQ IS KR LU PA", "reuses")]
        public void Validate_BadUkwDPairs_ReturnsError(string pairs, string expected)
        {
            // Arrange
            var setting = Setting(EnigmaModels.EnigmaI, "I II III", "D");
            setting.Reflector.Pairs = pairs.Split(' ').ToList();

            // Act
            var errors = Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains(expected));
        }

        [Fact]
        public void Validate_MapThatDisagreesWithTheCatalog_ReturnsError()
        {
            // Arrange
            var setting = Setting(EnigmaModels.EnigmaI, "I II III", "B");
            setting.Rotors[0].Map = "AJDKSIRUXBLHWTMCQGZNPYFVOE";

            // Act
            var errors = Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains("does not match the wiring of rotor I"));
        }

        [Fact]
        public void Validate_PositionOnFixedReflector_ReturnsError()
        {
            // Arrange
            var setting = Setting(EnigmaModels.EnigmaI, "I II III", "B");
            setting.Reflector.StartingPosition = 'C';

            // Act
            var errors = Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains("cannot be set"));
        }

        [Fact]
        public void Validate_PositionOnSettableReflector_IsAllowed()
        {
            // Arrange
            var setting = Setting(EnigmaModels.K, "I II III", "UKW");
            setting.Reflector.StartingPosition = 'C';
            setting.Reflector.RingSetting = 4;

            // Act
            var errors = Validate(setting);

            // Assert
            Assert.Empty(errors);
        }

        [Theory]
        [InlineData(EnigmaModels.M3, 0, "AB CD EF GH IJ KL MN OP QR ST", "only be attached to an Enigma I")]
        [InlineData(EnigmaModels.EnigmaI, 40, "AB CD EF GH IJ KL MN OP QR ST", "between 0 and 39")]
        [InlineData(EnigmaModels.EnigmaI, 5, "AB CD EF", "exactly 10 plug pairs")]
        public void Validate_BadUhr_ReturnsError(string model, int position, string plugs, string expected)
        {
            // Arrange
            var setting = Setting(model, "I II III", "B", plugs);
            setting.Uhr = new UhrSetting { Position = position };

            // Act
            var errors = Validate(setting);

            // Assert
            Assert.Contains(errors, e => e.Contains(expected));
        }

        [Fact]
        public void Constructor_InvalidModelSetting_ThrowsWithTheValidatorErrors()
        {
            // Arrange
            var setting = Setting(EnigmaModels.EnigmaI, "I I III", "B");

            // Act
            var ex = Assert.Throws<ArgumentException>(() => new EnigmaMachine(setting));

            // Assert
            Assert.Contains("used more than once", ex.Message);
        }
    }
}
