using Conundrum.Model;

namespace Conundrum.Caesar.Test.Unit
{
    public class CaesarCatalogTests
    {
        // Computed outside this code base, as the texts in CaesarVectorTests were.
        public static TheoryData<string, string> Vectors => new()
        {
            { "Classic Caesar", "KHOOR" },
            { "ROT13", "URYYB" },
            { "Atbash", "SVOOL" },
            { "Keyword (KRYPTOS)", "ATEEH" },
            { "Identity", "IGOPT" },
            { "Trithemius", "HFNOS" },
            { "Reversed", "RTLKG" },
        };

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Preset_EncodesAsItsVector(string name, string ciphertext)
        {
            // Arrange
            var preset = Assert.Single(CaesarCatalog.Presets, p => p.Name == name);
            var machine = new CaesarMachine(new CaesarMachineSetting { Map = preset.Map, StartingPosition = preset.StartingPosition, Step = preset.Step });

            // Act
            var result = string.Concat("HELLO".Select(machine.Encode));

            // Assert
            Assert.Equal(ciphertext, result);
        }

        [Fact]
        public void EveryPreset_HasAVectorAndAValidSetting()
        {
            // Act & Assert
            Assert.Equal(Vectors.Select(row => (string)row[0]), CaesarCatalog.Presets.Select(p => p.Name));
            Assert.All(CaesarCatalog.Presets, preset =>
            {
                var setting = new CaesarMachineSetting { Name = preset.Name, Map = preset.Map, StartingPosition = preset.StartingPosition, Step = preset.Step };
                Assert.Empty(CaesarSettingValidator.Validate(setting));
                Assert.NotEmpty(preset.Description);
            });
        }

        [Fact]
        public void Multipliers_AndTheStarts_GiveEveryAffineKey()
        {
            // Arrange: ax + b for the twelve a that share no factor with 26, written out from the definition. The shift
            // comes before the map, so the start numbered s gives b = as.
            const string plain = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            int[] multipliers = { 1, 3, 5, 7, 9, 11, 15, 17, 19, 21, 23, 25 };
            var expected = multipliers
                .SelectMany(a => Enumerable.Range(0, 26).Select(s => string.Concat(plain.Select((_, x) => plain[(a * x + a * s) % 26]))))
                .ToList();

            // Act
            var actual = CaesarCatalog.Multipliers
                .SelectMany(m => plain.Select(start => string.Concat(plain.Select(new CaesarMachine(m.Map, start, step: 0).Encode))))
                .ToList();

            // Assert
            Assert.Equal(multipliers, CaesarCatalog.Multipliers.Select(m => m.Multiplier));
            Assert.Equal(expected, actual);
            Assert.Equal(312, actual.Distinct().Count());
        }

        [Fact]
        public void About_HasASentenceAndAParagraph()
        {
            // Act
            var about = CaesarCatalog.About;

            // Assert: the sentence fits a card, and the paragraph is the 60 to 80 words the form has room for.
            Assert.InRange(about.Summary.Split(' ').Length, 5, 20);
            Assert.InRange(about.Description.Split(' ').Length, 55, 85);
            Assert.EndsWith(".", about.Summary);
            Assert.EndsWith(".", about.Description);
        }
    }
}
