using Conundrum.Model;

namespace Conundrum.Caesar.Test.Unit
{
    /// <summary>
    /// Fixed plaintext/ciphertext pairs for the Caesar, with a fixed and a moving shift, checked in both directions.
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
        private const string TimesFive = "AFKPUZEJOTYDINSXCHMRWBGLQV";

        public static TheoryData<string, char, int, string, string, string> Vectors => new()
        {
            // Map, start, step, bypass characters, plaintext, ciphertext
            { Plain, 'A', 1, "", "HELLO", "IGOPT" },
            { Plain, 'Z', 1, "", "HELLO", "HFNOS" },
            { Plain, 'Z', 1, "", "ATTACKATDAWN", "AUVDGPGALJGY" },
            { Plain, 'Z', 1, "", Plain, "ACEGIKMOQSUWYACEGIKMOQSUWY" },
            { Plain, 'A', 1, "", "AAAAAAAAAAAAAAAAAAAAAAAAAAA", "BCDEFGHIJKLMNOPQRSTUVWXYZAB" },
            { Reversed, 'A', 1, "", "HELLO", "RTLKG" },
            { Keyword, 'A', 1, "", "ATTACKATDAWN", "RUVTAJARFDAZ" },
            { Keyword, 'X', 1, "", "THEQUICKBROWNFOX", "LSTLVESIAXVOWJKD" },
            { Mixed, 'M', 1, "", "THEQUICKBROWNFOX", "DIPDTEILBWTAOGHJ" },
            { Plain, 'A', 1, " -", "HELLO WORLD-X", "IGOPT CVZUN-I" },

            // A step of 0 keeps the shift where it starts: the classic Caesar, ROT13, Atbash, a keyword and 5x + 8.
            { Plain, 'D', 0, "", "ATTACKATDAWN", "DWWDFNDWGDZQ" },
            { Plain, 'N', 0, "", "ATTACKATDAWN", "NGGNPXNGQNJA" },
            { Reversed, 'A', 0, "", "ATTACKATDAWN", "ZGGZXPZGWZDM" },
            { Keyword, 'A', 0, "", "ATTACKATDAWN", "KNNKYDKNPKVG" },
            { TimesFive, 'M', 0, "", "AFFINECIPHER", "IHHWVCSWFRCP" },

            // Other steps, wrapping past Z.
            { Plain, 'A', 3, "", "AAAAAAAAAA", "DGJMPSVYBE" },
            { Keyword, 'X', 3, "", "THEQUICKBROWNFOX", "NDDZSWQOZMMPWMTJ" },
            { Plain, 'A', 25, "", "HELLO", "GCIHJ" },
        };

        private static CaesarMachine Build(string map, char start, int step, string bypass) => new(new CaesarMachineSetting
        {
            Name = "Vector",
            Map = map,
            StartingPosition = start,
            Step = step,
            BypassCharacters = bypass.ToList(),
        });

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Encode_MatchesTheVector(string map, char start, int step, string bypass, string plaintext, string ciphertext)
        {
            // Arrange
            var machine = Build(map, start, step, bypass);

            // Act
            var result = string.Concat(plaintext.Select(machine.Encode));

            // Assert
            Assert.Equal(ciphertext, result);
        }

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Decode_MatchesTheVector(string map, char start, int step, string bypass, string plaintext, string ciphertext)
        {
            // Arrange
            var machine = Build(map, start, step, bypass);

            // Act
            var result = string.Concat(ciphertext.Select(machine.Decode));

            // Assert
            Assert.Equal(plaintext, result);
        }

        [Theory]
        [InlineData(Plain)]
        [InlineData(Keyword)]
        [InlineData(Mixed)]
        public void Decode_RecoversTheMessage_FromEveryStartWithEveryStep(string map)
        {
            foreach (var (start, step) in Plain.SelectMany(start => Enumerable.Range(0, 26).Select(step => (start, step))))
            {
                // Arrange: long enough for the position to wrap past Z.
                var plaintext = Plain + Reversed;
                var machine = Build(map, start, step, "");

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
