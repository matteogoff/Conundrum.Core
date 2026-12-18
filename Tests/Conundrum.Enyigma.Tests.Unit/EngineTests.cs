using System.Text.Json;
using Conundrum.Enigma.Catalog;
using Conundrum.Model;

namespace Conundrum.Enigma.Test.Unit
{
    /// <summary>
    /// Catalog integrity, the legacy upgrade, the signal trace and the settings round trip for catalog models.
    /// </summary>
    public class EngineTests
    {
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static IEnumerable<object[]> AllModels() => EnigmaCatalog.Models.Select(m => new object[] { m.Id });

        [Theory]
        [MemberData(nameof(AllModels))]
        public void Catalog_EveryWiringIsValid(string modelId)
        {
            // Arrange
            var model = EnigmaCatalog.Find(modelId)!;

            // Act & Assert
            Assert.Equal(Alphabet, new string(model.EntryWheel.OrderBy(c => c).ToArray()));
            foreach (var wheel in model.Rotors.Concat(model.GreekWheels))
            {
                Assert.Equal(Alphabet, new string(wheel.Wiring.OrderBy(c => c).ToArray()));
                Assert.All(wheel.Turnovers, c => Assert.InRange(c, 'A', 'Z'));
            }
            Assert.Equal(model.Rotors.Count, model.Rotors.Select(r => r.Name).Distinct().Count());
            foreach (var reflector in model.Reflectors.Where(r => !r.Rewirable))
            {
                for (int i = 0; i < 26; i++)
                {
                    int to = reflector.Wiring[i] - 'A';
                    Assert.NotEqual(i, to);
                    Assert.Equal(i, reflector.Wiring[to] - 'A');
                }
            }
        }

        [Fact]
        public void Catalog_IdsAreUnique_AndCustomIsNotACatalogModel()
        {
            // Act
            var ids = EnigmaCatalog.Models.Select(m => m.Id).ToList();

            // Assert
            Assert.Equal(ids.Count, ids.Distinct().Count());
            Assert.Null(EnigmaCatalog.Find(EnigmaModels.Custom));
        }

        [Fact]
        public void Upgrade_LegacySetting_ReversesRotorsAndMarksCustom()
        {
            // Arrange: legacy settings list the fast rotor first.
            var legacy = new EnigmaMachineSetting
            {
                Name = "Legacy",
                Rotors =
                {
                    new RotorSetting { Name = "III", Map = "BDFHJLCPRTXVZNYEIWGAKMUSQO", Notches = "V", StartingPosition = 'C' },
                    new RotorSetting { Name = "II", Map = "AJDKSIRUXBLHWTMCQGZNPYFVOE", Notches = "E", StartingPosition = 'B' },
                    new RotorSetting { Name = "I", Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ", Notches = "Q", StartingPosition = 'A' },
                },
                Reflector = new ReflectorSetting { Name = "B", Map = "YRUHQSLDPXNGOKMIEBFZCWVJAT" },
            };

            // Act
            var upgraded = EnigmaSettingUpgrader.Upgrade(legacy);

            // Assert
            Assert.True(EnigmaSettingUpgrader.IsLegacy(legacy));
            Assert.Equal(EnigmaModels.Custom, upgraded.Model);
            Assert.Equal(new[] { "I", "II", "III" }, upgraded.Rotors.Select(r => r.Name));
            Assert.Equal(new[] { "III", "II", "I" }, legacy.Rotors.Select(r => r.Name));
            Assert.Same(upgraded, EnigmaSettingUpgrader.Upgrade(upgraded));
        }

        [Fact]
        public void Upgrade_And_GetSettings_KeepTheRevision()
        {
            // Arrange
            var legacy = new EnigmaMachineSetting
            {
                Name = "Legacy",
                Revision = 7,
                Rotors = { new RotorSetting { Name = "I", Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ", Notches = "Q" } },
                Reflector = new ReflectorSetting { Name = "B", Map = "YRUHQSLDPXNGOKMIEBFZCWVJAT" },
            };

            // Act
            var upgraded = EnigmaSettingUpgrader.Upgrade(legacy);
            var fromMachine = (EnigmaMachineSetting)new EnigmaMachine(legacy).GetSettings();

            // Assert
            Assert.Equal(7, upgraded.Revision);
            Assert.Equal(7, fromMachine.Revision);
            Assert.Equal(1, new EnigmaMachineSetting().Revision);
        }

        [Fact]
        public void UhrCodeTables_CoverTheAlphabetOncePerTable()
        {
            // Act
            var tens = string.Concat(UhrPlugboard.TensCode);
            var units = string.Concat(UhrPlugboard.UnitsCode);

            // Assert: four tens digits (0-3) and ten units digits, each letter in exactly one group.
            Assert.Equal(4, UhrPlugboard.TensCode.Count);
            Assert.Equal(10, UhrPlugboard.UnitsCode.Count);
            Assert.Equal(Alphabet, new string(tens.OrderBy(c => c).ToArray()));
            Assert.Equal(Alphabet, new string(units.OrderBy(c => c).ToArray()));
        }

        [Fact]
        public void LegacySetting_EncodesLikeTheSameEnigmaI()
        {
            // Arrange
            var legacy = new EnigmaMachineSetting
            {
                Name = "Legacy",
                Rotors =
                {
                    new RotorSetting { Name = "III", Map = "BDFHJLCPRTXVZNYEIWGAKMUSQO", Notches = "V", StartingPosition = 'U' },
                    new RotorSetting { Name = "II", Map = "AJDKSIRUXBLHWTMCQGZNPYFVOE", Notches = "E", StartingPosition = 'D' },
                    new RotorSetting { Name = "I", Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ", Notches = "Q", StartingPosition = 'A' },
                },
                Reflector = new ReflectorSetting { Name = "B", Map = "YRUHQSLDPXNGOKMIEBFZCWVJAT" },
                Plugboard = new PlugBoardSetting { Pairs = { "AB" } },
            };
            var enigmaI = HistoricalVectorTests.Build(EnigmaModels.EnigmaI, "I II III", "AAA", "ADU", "B", "AB");
            var machine = new EnigmaMachine(legacy);

            // Act
            var fromLegacy = HistoricalVectorTests.Run(machine, "HELLOWORLD");
            var fromModel = HistoricalVectorTests.Run(enigmaI, "HELLOWORLD");

            // Assert
            Assert.Equal(fromModel, fromLegacy);
            Assert.Equal(EnigmaModels.Custom, machine.Model);
            Assert.Equal(new[] { "0:I", "1:II", "2:III" }, machine.GetPositions().Keys);
        }

        [Fact]
        public void EncodeTraced_ReportsEveryStageOfTheSignalPath()
        {
            // Arrange
            var machine = HistoricalVectorTests.Build(EnigmaModels.EnigmaI, "I II III", "AAA", "AAA", "B", "AB");

            // Act
            var step = machine.EncodeTraced('B');

            // Assert
            Assert.Equal('B', step.Input);
            Assert.Equal("AAB", step.Positions);
            Assert.Null(step.ReflectorPosition);
            Assert.Equal(new[] { 2 }, step.Stepping.SteppedRotors);
            var parts = step.Path.Select(s => s.Part).ToArray();
            Assert.Equal(new[]
            {
                SignalPart.Plugboard, SignalPart.EntryWheel, SignalPart.Rotor, SignalPart.Rotor, SignalPart.Rotor,
                SignalPart.Reflector,
                SignalPart.Rotor, SignalPart.Rotor, SignalPart.Rotor, SignalPart.EntryWheel, SignalPart.Plugboard,
            }, parts);
            Assert.Equal('A', step.Path[0].Letter);
            Assert.Equal(new int?[] { 2, 1, 0 }, step.Path.Skip(2).Take(3).Select(s => s.Slot));
            Assert.Equal(step.Output, step.Path[^1].Letter);
            Assert.All(step.Path.Skip(6), s => Assert.True(s.Returning));
        }

        [Fact]
        public void EncodeTraced_BypassCharacter_DoesNotStep()
        {
            // Arrange
            var setting = SettingFor(EnigmaModels.EnigmaI);
            setting.BypassCharacters.Add(' ');
            var machine = new EnigmaMachine(setting);

            // Act
            var step = machine.EncodeTraced(' ');

            // Assert
            Assert.Equal(' ', step.Output);
            Assert.Empty(step.Path);
            Assert.Empty(step.Stepping.SteppedRotors);
            Assert.Equal("AAA", machine.Positions);
        }

        [Theory]
        [InlineData(EnigmaModels.M4)]
        [InlineData(EnigmaModels.K)]
        [InlineData(EnigmaModels.G312)]
        [InlineData(EnigmaModels.T)]
        public void GetSettings_MidMessage_RoundTripsThroughJson(string modelId)
        {
            // Arrange
            var original = new EnigmaMachine(SettingFor(modelId));
            HistoricalVectorTests.Run(original, new string('A', 700));

            // Act
            var json = JsonSerializer.Serialize((EnigmaMachineSetting)original.GetSettings());
            var reloaded = JsonSerializer.Deserialize<EnigmaMachineSetting>(json)!;
            var restored = new EnigmaMachine(reloaded);

            // Assert
            Assert.Equal(modelId, reloaded.Model);
            Assert.Equal(original.Positions, restored.Positions);
            Assert.Equal(original.ReflectorPosition, restored.ReflectorPosition);
            Assert.Equal(HistoricalVectorTests.Run(original, "CONUNDRUM"), HistoricalVectorTests.Run(restored, "CONUNDRUM"));
        }

        [Fact]
        public void GetSettings_UhrAndUkwD_RoundTripThroughJson()
        {
            // Arrange
            var setting = SettingFor(EnigmaModels.EnigmaI);
            setting.Reflector = new ReflectorSetting { Name = "D", Pairs = "AV BO CT DM EZ FN GX HQ IS KR LU PW".Split(' ').ToList() };
            setting.Plugboard.Pairs = "WX AD CN ET FL GI JV KZ PU QY".Split(' ').ToList();
            setting.Uhr = new UhrSetting { Position = 13 };
            var original = new EnigmaMachine(setting);

            // Act
            var json = JsonSerializer.Serialize((EnigmaMachineSetting)original.GetSettings());
            var reloaded = JsonSerializer.Deserialize<EnigmaMachineSetting>(json)!;
            var restored = new EnigmaMachine(reloaded);

            // Assert: the Uhr keeps the cabling order, which it depends on.
            Assert.Equal(setting.Plugboard.Pairs, reloaded.Plugboard.Pairs);
            Assert.Equal(13, reloaded.Uhr!.Position);
            Assert.Equal(setting.Reflector.Pairs, reloaded.Reflector.Pairs);
            Assert.Equal(HistoricalVectorTests.Run(original, "CONUNDRUM"), HistoricalVectorTests.Run(restored, "CONUNDRUM"));
        }

        [Fact]
        public void Reset_ReturnsADrivenReflectorToItsStart()
        {
            // Arrange
            var machine = new EnigmaMachine(SettingFor(EnigmaModels.G312));
            var first = HistoricalVectorTests.Run(machine, new string('A', 400));

            // Act
            machine.Reset();
            var second = HistoricalVectorTests.Run(machine, new string('A', 400));

            // Assert
            Assert.Equal(first, second);
            Assert.Equal('A', new EnigmaMachine(SettingFor(EnigmaModels.G312)).ReflectorPosition);
        }

        [Fact]
        public void GetPositions_IncludesASettableReflector()
        {
            // Arrange
            var machine = new EnigmaMachine(SettingFor(EnigmaModels.K));

            // Act
            var positions = machine.GetPositions();

            // Assert
            Assert.Equal(new[] { "0:I", "1:II", "2:III", "Reflector:UKW" }, positions.Keys);
        }

        private static EnigmaMachineSetting SettingFor(string modelId)
        {
            var model = EnigmaCatalog.Find(modelId)!;
            var setting = new EnigmaMachineSetting
            {
                Name = model.Name,
                Model = modelId,
                Reflector = new ReflectorSetting { Name = model.Reflectors.First(r => !r.Rewirable).Name },
            };
            foreach (var wheel in model.GreekWheels.Take(1).Concat(model.Rotors.Take(3)))
            {
                setting.Rotors.Add(new RotorSetting { Name = wheel.Name });
            }
            return setting;
        }
    }
}
