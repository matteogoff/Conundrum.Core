using System;
using Xunit;
using Conundrum.Enigma;
using Conundrum.Model;

namespace Conundrum.Enigma.Test.Unit
{
    public class RotorTests
    {


        [Fact]
        public void Rotor_Construtor_Success_01()
        {
            // Arrange
            const string ROTOR = "EKMFLGDQVZNTOWYHXUSPAIBRCJ";
            var rotor = new Rotor(ROTOR, "A");

            // Act
            var dump = rotor.ListRotors();

            // Assert
            Assert.Equal(ROTOR, rotor.RotorSettings);
            Assert.Equal(26, dump.Count());
            Assert.Equal('A', rotor.Notches[0]);
        }

        [Fact]
        public void Rotor_Construtor_Success_02()
        {
            // Arrange
            const string ROTOR = "EKMFLGDQVZNTOWYHXUSPAIBRCJ";
            var rotor = new Rotor(ROTOR, "AKQ", startingPosition: 'H', name: "Test");

            // Act
            var dump = rotor.ListRotors();

            // Assert
            Assert.Equal(ROTOR, rotor.RotorSettings);
            Assert.Equal(26, dump.Count());
            Assert.Equal('A', rotor.Notches[0]);
            Assert.Equal('K', rotor.Notches[1]);
            Assert.Equal('Q', rotor.Notches[2]);

            Assert.Equal('H', rotor.StartingPosition);

            Assert.Equal("Test", rotor.Name);
        }


        /// <summary>
        /// Test the Forward method of the Rotor class.
        /// </summary>
        [Fact]
        public void Forward_ShouldReturnCorrectCharacter()
        {
            // Arrange            "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A");

            // Act
            var result = rotor.Forward('A');

            // Assert
            Assert.Equal('E', result);
        }

        /// <summary>
        /// Test the Backward method of the Rotor class.
        /// </summary>
        [Fact]
        public void Backward_ShouldReturnCorrectCharacter()
        {
            // Arrange            "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A");

            // Act
            var result = rotor.Backward('E');

            // Assert
            Assert.Equal('A', result);
        }

        /// <summary>
        /// A rotor is at its turnover only while its turnover letter shows in the window.
        /// </summary>
        [Fact]
        public void AtTurnover_IsTrueOnlyAtTheTurnoverLetter()
        {
            // Arrange
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q");

            // Act
            var turnovers = new List<char>();
            for (int i = 0; i < 26; i++)
            {
                if (rotor.AtTurnover)
                {
                    turnovers.Add(rotor.Position);
                }
                rotor.Step();
            }

            // Assert
            Assert.Equal(new[] { 'Q' }, turnovers);
            Assert.Equal('A', rotor.Position);
        }

        /// <summary>
        /// On the Enigma D the notch is on the body, so the turnover letter moves with the ring.
        /// </summary>
        [Theory]
        [InlineData(0, 'Z')]
        [InlineData(1, 'A')]
        [InlineData(5, 'E')]
        public void AtTurnover_WithNotchOnBody_FollowsTheRing(int ring, char expected)
        {
            // Arrange
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Z", startingPosition: expected, ringSetting: ring, notchOnBody: true);

            // Act
            bool here = rotor.AtTurnover;
            rotor.Step();
            bool next = rotor.AtTurnover;

            // Assert
            Assert.True(here);
            Assert.False(next);
        }

        /// <summary>
        /// The ring setting shifts the wiring against the letters: ring B at position A is like ring A at position Z.
        /// </summary>
        [Fact]
        public void RingSetting_ShiftsWiringBothWays()
        {
            // Arrange
            var ringB = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", 'A', ringSetting: 1);
            var atZ = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", 'Z');

            // Act & Assert
            foreach (char c in "ABCDEFGHIJKLMNOPQRSTUVWXYZ")
            {
                Assert.Equal(atZ.Forward(c), ringB.Forward(c));
                Assert.Equal(c, ringB.Backward(ringB.Forward(c)));
            }
            Assert.Equal('K', ringB.Forward('A'));
        }

        [Fact]
        public void TestForwardEncoding()
        {
            // Arrange
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", 'A');

            // Act
            var result = rotor.Forward('A');

            // Assert
            Assert.Equal('E', result);
        }

        [Fact]
        public void TestBackwardEncoding()
        {
            // Arrange
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", 'A');

            // Act
            var result = rotor.Backward('E');

            // Assert
            Assert.Equal('A', result);
        }

        [Fact]
        public void TestRotation()
        {
            // Arrange
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", 'A');

            // Act
            rotor.Step();

            // Assert
            Assert.Equal('B', rotor.Position);
            Assert.Equal('J', rotor.Forward('A'));
        }

        [Fact]
        public void TestListRotors()
        {
            // Arrange
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", startingPosition: 'A', name: "II");

            // Act
            var result = rotor.ListRotors();

            // Assert
            Assert.NotEmpty(result);
            Assert.Contains("Rotor: [II] list Map[0] = E:A", result);

            rotor.Step();

            result = rotor.ListRotors();
            Assert.Contains("Rotor: [II] list Map[0] = E:B", result);


        }



        [Fact]
        public void TestListRotorsWithStart()
        {
            // Arra"ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", startingPosition: 'P', name: "II");

            // Act
            var result = rotor.ListRotors();

            // Assert
            Assert.NotEmpty(result);
            Assert.Contains("Rotor: [II] list Map[0] = E:P", result);

            rotor.Step();

            result = rotor.ListRotors();
            Assert.Contains("Rotor: [II] list Map[0] = E:Q", result);


        }

        //Create a test for the Reset method
        [Fact]
        public void TestResetRotor01()
        {
            // Arra"ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", startingPosition: 'P', name: "II");

            char msg1 = rotor.Forward('A');

            rotor.Step(); rotor.Step(); rotor.Step();
            char msg2 = rotor.Forward('A');
            Assert.NotEqual(msg1, msg2);

            rotor.Reset();

            char msg3 = rotor.Forward('A');

            Assert.Equal(msg1, msg3);
            Assert.NotEqual(msg2, msg3);
            Assert.Equal('P', rotor.StartingPosition);
            Assert.Equal('P', rotor.Position);

        }

        //Create a test for the Reset method with a different starting position
        [Fact]
        public void TestResetRotor02()
        {
            // Arra"ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            var rotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Z", startingPosition: 'K', name: "II");

            char msg1 = rotor.Forward('A');

            rotor.Step(); rotor.Step(); rotor.Step();
            char msg2 = rotor.Forward('A');
            Assert.NotEqual(msg1, msg2);

            rotor.Reset();

            char msg3 = rotor.Forward('A');

            Assert.Equal(msg1, msg3);
            Assert.NotEqual(msg2, msg3);
            Assert.Equal('K', rotor.StartingPosition);
            Assert.Equal('K', rotor.Position);
        }


        /// <summary>
        /// Test the persistence of rotor settings.
        /// </summary>
        [Fact]
        public void TestRotorSettingsPersistence()
        {
            // Arrange
            var originalRotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", startingPosition: 'A', name: "II");
            string message = "HELLO";
            string encodedMessage = "";

            var startingSettings = originalRotor.GetSettings();
            // Act
            foreach (char c in message)
            {
                encodedMessage += originalRotor.Forward(c);
                originalRotor.Step();
            }

            var savedSettings = originalRotor.GetSettings();
            var newRotor = new Rotor(savedSettings);

            encodedMessage = "";
            string reEncodedMessage = "";
            foreach (char c in message)
            {
                encodedMessage += originalRotor.Forward(c);
                originalRotor.Step();
                reEncodedMessage += newRotor.Forward(c);
                newRotor.Step();
            }

            // Assert
            Assert.Equal(encodedMessage, reEncodedMessage);
        }

        [Fact]
        public void TestRotorSettingsPersistenceWithNotche()
        {
            // Arrange                 "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            var originalRotor = new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "N", startingPosition: 'G', name: "II", ringSetting: 3);
            foreach (char c in "ICANSEE")
            {
                originalRotor.Forward(c);
                originalRotor.Step();
            }

            // Act
            var newRotor = new Rotor(originalRotor.GetSettings());

            // Assert
            Assert.Equal('N', newRotor.Position);
            Assert.Equal(3, newRotor.RingSetting);
            Assert.True(originalRotor.AtTurnover);
            Assert.True(newRotor.AtTurnover);
            Assert.Equal(originalRotor.Forward('H'), newRotor.Forward('H'));
        }

        [Fact]
        public void Rotor_FromSettingWithoutPosition_ShouldStartAtStartingPosition()
        {
            // Arrange
            var settings = new RotorSetting { Name = "I", Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ", Notches = "Q", StartingPosition = 'C' };

            // Act
            var rotor = new Rotor(settings);

            // Assert
            Assert.Equal('C', rotor.Position);
            Assert.Equal('C', rotor.StartingPosition);
        }
    }
}
