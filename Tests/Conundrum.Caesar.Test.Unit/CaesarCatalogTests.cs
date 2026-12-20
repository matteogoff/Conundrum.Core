using Conundrum.Model;

namespace Conundrum.Caesar.Test.Unit
{
    public class CaesarCatalogTests
    {
        // The expected texts are the ones in CaesarVectorTests, which were computed outside this code base.
        [Theory]
        [InlineData("Identity", "IGOPT")]
        [InlineData("Trithemius", "HFNOS")]
        [InlineData("Reversed", "RTLKG")]
        public void Preset_EncodesAsItsVector(string name, string ciphertext)
        {
            // Arrange
            var preset = Assert.Single(CaesarCatalog.Presets, p => p.Name == name);
            var machine = new CaesarMachine(new CaesarMachineSetting { Map = preset.Map, StartingPosition = preset.StartingPosition });

            // Act
            var result = string.Concat("HELLO".Select(machine.Encode));

            // Assert
            Assert.Equal(ciphertext, result);
        }

        [Fact]
        public void EveryPreset_IsAValidSetting_WithANameOfItsOwn()
        {
            // Act & Assert
            Assert.All(CaesarCatalog.Presets, preset =>
            {
                var setting = new CaesarMachineSetting { Name = preset.Name, Map = preset.Map, StartingPosition = preset.StartingPosition };
                Assert.Empty(CaesarSettingValidator.Validate(setting));
                Assert.NotEmpty(preset.Description);
            });
            Assert.Distinct(CaesarCatalog.Presets.Select(p => p.Name));
        }
    }
}
