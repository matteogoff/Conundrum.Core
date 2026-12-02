using System;
using System.Collections.Generic;
using Conundrum.Ceasar;
using Conundrum.Model;
using Xunit;

namespace Conundrum.Ceasar.Test.Unit
{
    public class CeasarMachineTests
    {
        [Fact]
        public void Constructor_ShouldInitializePropertiesCorrectly()
        {
            // Arrange
            string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            char startingPosition = 'C';
            string name = "TestRotor";

            // Act
            var ceasarMachine = new CeasarMachine(key, startingPosition, name);

            // Assert
            Assert.Equal('C', ceasarMachine.Position);
            var settings = Assert.IsType<CeasarMachineSetting>(ceasarMachine.GetSettings());
            Assert.Equal('C', settings.StartingPosition);
            Assert.Equal(name, settings.Name);
            Assert.Equal(CeasarMachineSetting.MachineType, settings.Type);
        }

        [Fact]
        public void Encode_ShouldReturnCorrectlyEncodedCharacter()
        {
            // Arrange
            string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var ceasarMachine = new CeasarMachine(key, 'A');

            // Act
            char result = ceasarMachine.Encode('A');

            // Assert
            Assert.Equal('B', result);
        }

        [Fact]
        public void Rotate_ShouldUpdatePositionCorrectly()
        {
            // Arrange
            string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var ceasarMachine = new CeasarMachine(key, 'A');

            // Act
            ceasarMachine.Rotate();

            // Assert
            Assert.Equal('B', ceasarMachine.Position);
        }

        [Fact]
        public void Reset_ShouldRestoreStartingPosition()
        {
            // Arrange
            string key = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var ceasarMachine = new CeasarMachine(key, 'C');

            // Act
            ceasarMachine.Rotate();
            ceasarMachine.Reset();

            // Assert
            Assert.Equal('C', ceasarMachine.Position);
        }

        [Fact]
        public void Constructor_FromSetting_ShouldMatchKeyConstructor()
        {
            // Arrange
            var settings = new CeasarMachineSetting { Map = "ABCDEFGHIJKLMNOPQRSTUVWXYZ", StartingPosition = 'D', Name = "TestRotor" };
            var expected = new CeasarMachine(settings.Map, 'D', "TestRotor");

            // Act
            var ceasarMachine = new CeasarMachine(settings);

            // Assert
            Assert.Equal(expected.Encode('H'), ceasarMachine.Encode('H'));
        }

        [Fact]
        public void Encode_ShouldHonorBypassAndRejectUnknownCharacters()
        {
            // Arrange
            var ceasarMachine = new CeasarMachine("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            ceasarMachine.ByPassCharacters.Add(' ');

            // Act & Assert
            Assert.Equal(' ', ceasarMachine.Encode(' '));
            Assert.Throws<ArgumentException>(() => ceasarMachine.Encode('!'));
        }
    }
}