using System;
using System.Collections.Generic;
using Conundrum.Model;
using Conundrum.Crypto;
using Conundrum.Enigma;
using Xunit;

namespace Conundrum.Enigma.Test.Unit
{
    public class EnigmaMachineTests
    {

        [Fact]
        public void OneRotor_Encode_ShouldReturnExpectedOutput()
        {
            // Arrange
            var rotors = new List<Rotor>
            {           // "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A")
            };
            // "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard(new Dictionary<char, char>
            {
                {'A', 'B'}
            });
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);

            // Act
            char result = enigmaMachine.Encode('A');

            // Assert: the rotor steps to B first; A -> plug B -> rotor L -> reflector G -> rotor O.
            Assert.Equal('O', result);
        }

        [Fact]
        public void OneRotor_Rotate_ShouldRotateRotorsCorrectly()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A", name:"I")
            };
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard();
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);

            // Act
            enigmaMachine.Rotate();

            // Assert: at position B the offset applies on entry and exit: W[A + 1] - 1 = K - 1 = J.
            Assert.Equal('B', rotors[0].Position);
            Assert.Equal('J', rotors[0].Forward('A'));
        }

        [Fact]
        public void TriRotor_Encode_ShouldReturnExpectedOutput()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A", name:"I"),
                new Rotor("AJDKSIRUXBLHWTMCQGZNPYFVOE", "A", name:"II"),
                new Rotor("BDFHJLCPRTXVZNYEIWGAKMUSQO", "A", name:"III")
            };
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard(new Dictionary<char, char>
            {
                {'A', 'B'}
            });
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);

            // Act
            char result = enigmaMachine.Encode('A');

            // Assert: every rotor is at its turnover (A), so all three step to B before the signal passes.
            Assert.Equal("BBB", enigmaMachine.Positions);
            Assert.Equal('H', result);
        }

        [Fact]
        public void TriRotor_Rotate_ShouldRotateRotorsCorrectly()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A", name:"I"),
                new Rotor("AJDKSIRUXBLHWTMCQGZNPYFVOE", "A", name:"II"),
                new Rotor("BDFHJLCPRTXVZNYEIWGAKMUSQO", "A", name:"III")
            };
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard();
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);

            // Act
            enigmaMachine.Rotate();

            // Assert: at position B the offset applies on entry and exit: W[A + 1] - 1 = K - 1 = J.
            Assert.Equal('B', rotors[0].Position);
            Assert.Equal('J', rotors[0].Forward('A'));
        }

        [Fact]
        public void CheckReset_EncodeEncode_ShouldReturnSameMessage()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A", name:"I")
            };
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard();
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);
            var message = "HELLO";

            // Act
            var encodedMessage = new string(message.Select(c => enigmaMachine.Encode(c)).ToArray());
            enigmaMachine.Reset();
            var encodedMessage2 = new string(message.Select(c => enigmaMachine.Encode(c)).ToArray());

            // Assert
            Assert.Equal(encodedMessage, encodedMessage2);
        }

        [Fact]
        public void CheckNoReset_EncodeEncode_ShouldNotReturnSameMessage()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A", name:"I")
            };
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard();
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);
            var message = "HELLO";

            // Act
            var encodedMessage = new string(message.Select(c => enigmaMachine.Encode(c)).ToArray());
            var encodedMessage2 = new string(message.Select(c => enigmaMachine.Encode(c)).ToArray());

            // Assert
            Assert.NotEqual(encodedMessage, encodedMessage2);
        }

        [Fact]
        public void OneRotor_EncodeDecode_ShouldReturnOriginalMessage()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A", name:"I")
            };
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard();
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);
            var message = "HELLO";

            // Act
            var encodedMessage = new string(message.Select(c => enigmaMachine.Encode(c)).ToArray());
            enigmaMachine.Reset();
            var decodedMessage = new string(encodedMessage.Select(c => enigmaMachine.Encode(c)).ToArray());

            // Assert
            Assert.Equal(message, decodedMessage);
        }

        [Fact]
        public void OneRotor_EncodeDecode_ShouldReturnAllCHaracters()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A", name:"I")
            };
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard();
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);
            var message = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            // Act
            var encodedMessage = new string(message.Select(c => enigmaMachine.Encode(c)).ToArray());
            enigmaMachine.Reset();
            var decodedMessage = new string(encodedMessage.Select(c => enigmaMachine.Encode(c)).ToArray());

            // Assert
            Assert.Equal(message, decodedMessage);
        }

        [Fact]
        public void TriRotor_EncodeDecode_ShouldReturnOriginalMessage()
        {
            // Arrange
            var rotors = new List<Rotor>
            {
                new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "A", name:"I"),
                new Rotor("AJDKSIRUXBLHWTMCQGZNPYFVOE", "A", name:"II"),
                new Rotor("BDFHJLCPRTXVZNYEIWGAKMUSQO", "A", name:"III")
            };
            var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT");
            var plugboard = new PlugBoard(new Dictionary<char, char>
                {
                    {'A', 'B'}
                }
            );
            var enigmaMachine = new EnigmaMachine(rotors, reflector, plugboard);
            var message = "HELLO";

            // Act
            var encodedMessage = new string(message.Select(c => enigmaMachine.Encode(c)).ToArray());
            enigmaMachine.Reset();
            var decodedMessage = new string(encodedMessage.Select(c => enigmaMachine.Encode(c)).ToArray());

            // Assert
            Assert.Equal(message, decodedMessage);
        }
    }
}
