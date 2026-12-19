using System;
using System.Collections.Generic;
using Conundrum.Enigma;
using Conundrum.Model;
using Xunit;


namespace Conundrum.Enigma.Test.Unit
{
    public class PlugBoardTests
    {
        [Fact]
        public void PlugBoard_ShouldReturnCorrectMapping()
        {
            // Arrange
            var dic = new Dictionary<char, char>
            {
                {'A', 'B'}
            };
            var plugBoard = new PlugBoard(dic);
            // Act
            var result = plugBoard.Map('A');
            // Assert
            Assert.Equal('B', result);
        }

        [Fact]
        public void PlugBoard_ShouldReturnSameCharacterIfNotMapped()
        {
            // Arrange
            var dic = new Dictionary<char, char>
            {
                {'A', 'B'}
            };
            var plugBoard = new PlugBoard(dic);
            // Act
            var result = plugBoard.Map('C');
            // Assert
            Assert.Equal('C', result);
        }


        [Fact]
        public void PlugBoard_ShouldReturnCorrectSetting()
        {
            // Arrange
            var dic = new Dictionary<char, char>
            {
                {'A', 'B'}
            };
            var setting = new PlugBoardSetting(dic);
            var plugBoard = new PlugBoard(setting);
            // Act
            var result = plugBoard.Map('A');
            // Assert
            Assert.Equal('B', result);
        }

        [Fact]
        public void PlugBoard_ShouldReturnCorrectSettingWithEmptyMap()
        {
            // Arrange
            var dic = new Dictionary<char, char>();
            var setting = new PlugBoardSetting(dic);
            var plugBoard = new PlugBoard(setting);
            // Act
            var result = plugBoard.Map('A');
            // Assert
            Assert.Equal('A', result);
        }

        [Fact]
        public void PlugBoard_ShouldThrowExceptionForDuplicateEntry()
        {
            // Arrange
            var dic = new Dictionary<char, char>
            {
                {'A', 'B'},
                {'B', 'C'}
            };
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new PlugBoard(dic));
        }

        [Fact]
        public void PlugBoard_ShouldThrowExceptionForSelfMapping()
        {
            // Arrange
            var dic = new Dictionary<char, char>
            {
                {'A', 'A'}
            };
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new PlugBoard(dic));
        }

        [Fact]
        public void PlugBoard_GetSettings_ShouldEmitEachPairOnce()
        {
            // Arrange
            var plugBoard = new PlugBoard(new Dictionary<char, char>
            {
                {'C', 'D'},
                {'A', 'B'}
            });

            // Act
            var result = plugBoard.GetSettings();

            // Assert
            Assert.Equal(new[] { "AB", "CD" }, result.Pairs);
        }

        [Fact]
        public void PlugBoard_GetSettings_RoundTrip_ShouldPreserveMapping()
        {
            // Arrange
            var original = new PlugBoard(new Dictionary<char, char> { { 'A', 'Z' }, { 'Q', 'M' } });

            // Act
            var restored = new PlugBoard(original.GetSettings());

            // Assert
            foreach (char c in "AZQMX")
            {
                Assert.Equal(original.Map(c), restored.Map(c));
            }
        }

        [Fact]
        public void PlugBoard_NullSetting_ShouldBeEmpty()
        {
            // Arrange
            var plugBoard = new PlugBoard((PlugBoardSetting?)null);

            // Act
            var result = plugBoard.Map('A');

            // Assert
            Assert.Equal('A', result);
        }

        [Fact]
        public void PlugBoardSetting_ToMap_ShouldBeBidirectional()
        {
            // Arrange
            var setting = new PlugBoardSetting { Pairs = { "AB" } };

            // Act
            var map = setting.ToMap();

            // Assert
            Assert.Equal('B', map['A']);
            Assert.Equal('A', map['B']);
            Assert.True(setting.ContainsKey('B'));
        }
    }
}
