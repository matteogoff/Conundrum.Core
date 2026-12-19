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
    }
}