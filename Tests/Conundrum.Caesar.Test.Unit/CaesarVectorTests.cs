using Conundrum.Model;

namespace Conundrum.Caesar.Test.Unit
{
    /// <summary>
    /// Fixed plaintext/ciphertext pairs for the progressive Caesar, checked in both directions.
    /// </summary>
    /// <remarks>
    /// The expected texts were computed outside this code base, by turning the whole substitution row one place per
    /// letter and looking the letter up. With the plain alphabet and start Z the first shift is 0, which makes the
    /// machine the Trithemius cipher (tabula recta, 1508).
    /// </remarks>
    public class CaesarVectorTests
    {
        private const string Plain = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Reversed = "ZYXWVUTSRQPONMLKJIHGFEDCBA";
        private const string Keyword = "KRYPTOSABCDEFGHIJLMNQUVWXZ";
        private const string Mixed = "EKMFLGDQVZNTOWYHXUSPAIBRCJ";

        public static TheoryData<string, char, string, string, string> Vectors => new()
        {
            // Map, start, bypass characters, plaintext, ciphertext
            { Plain, 'A', "", "HELLO", "IGOPT" },
            { Plain, 'Z', "", "HELLO", "HFNOS" },
            { Plain, 'Z', "", "ATTACKATDAWN", "AUVDGPGALJGY" },
            { Plain, 'Z', "", Plain, "ACEGIKMOQSUWYACEGIKMOQSUWY" },
            { Plain, 'A', "", "AAAAAAAAAAAAAAAAAAAAAAAAAAA", "BCDEFGHIJKLMNOPQRSTUVWXYZAB" },
            { Reversed, 'A', "", "HELLO", "RTLKG" },
            { Keyword, 'A', "", "ATTACKATDAWN", "RUVTAJARFDAZ" },
            { Keyword, 'X', "", "THEQUICKBROWNFOX", "LSTLVESIAXVOWJKD" },
            { Mixed, 'M', "", "THEQUICKBROWNFOX", "DIPDTEILBWTAOGHJ" },
            { Plain, 'A', " -", "HELLO WORLD-X", "IGOPT CVZUN-I" },
        };

        private static CaesarMachine Build(string map, char start, string bypass) => new(new CaesarMachineSetting
        {
            Name = "Vector",
            Map = map,
            StartingPosition = start,
            BypassCharacters = bypass.ToList(),
        });

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Encode_MatchesTheVector(string map, char start, string bypass, string plaintext, string ciphertext)
        {
            // Arrange
            var machine = Build(map, start, bypass);

            // Act
            var result = string.Concat(plaintext.Select(machine.Encode));

            // Assert
            Assert.Equal(ciphertext, result);
        }

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Decode_MatchesTheVector(string map, char start, string bypass, string plaintext, string ciphertext)
        {
            // Arrange
            var machine = Build(map, start, bypass);

            // Act
            var result = string.Concat(ciphertext.Select(machine.Decode));

            // Assert
            Assert.Equal(plaintext, result);
        }

        [Theory]
        [InlineData(Plain)]
        [InlineData(Keyword)]
        [InlineData(Mixed)]
        public void Decode_RecoversTheMessage_FromEveryStart(string map)
        {
            foreach (var start in Plain)
            {
                // Arrange: long enough for the position to wrap past Z.
                var plaintext = Plain + Reversed;
                var machine = Build(map, start, "");

                // Act
                var ciphertext = string.Concat(plaintext.Select(machine.Encode));
                machine.Reset();
                var decoded = string.Concat(ciphertext.Select(machine.Decode));

                // Assert
                Assert.Equal(plaintext, decoded);
            }
        }
    }
}
