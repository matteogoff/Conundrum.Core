using Conundrum.Crypto;
using Conundrum.Model;

namespace Conundrum.Vigenere.Test.Unit
{
    public class VigenereCatalogTests
    {
        // Long enough for every key to run out.
        private const string Message = Alphabet.Letters + "THEQUICKBROWNFOXJUMPSOVERTHELAZYDOG";

        public static TheoryData<string> Ids => new(VigenereCatalog.Variants.Select(v => v.Id));

        private static VigenereMachine Build(string variant, string? key = null) => new(new VigenereMachineSetting
        {
            Variant = variant,
            Key = key ?? VigenereCatalog.Find(variant)!.ExampleKey,
        });

        private static string Encode(VigenereMachine machine, string text) => string.Concat(text.Select(machine.Encode));

        private static string Decode(VigenereMachine machine, string text) => string.Concat(text.Select(machine.Decode));

        [Fact]
        public void Ids_AreTheStoredOnes()
        {
            // Act & Assert: these are in saved settings, so a change here loses them.
            Assert.Equal(new[] { "Vigenere", "Gronsfeld", "Beaufort", "VariantBeaufort", "Autokey" }, VigenereCatalog.Variants.Select(v => v.Id));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("beaufort")]
        [InlineData("Porta")]
        public void Find_AnUnknownId_IsNull(string? id)
        {
            // Act & Assert
            Assert.Null(VigenereCatalog.Find(id));
        }

        [Theory]
        [MemberData(nameof(Ids))]
        public void EveryVariant_DecodesItsOwnOutput_WithKeysOfEveryLength(string id)
        {
            var variant = VigenereCatalog.Find(id)!;
            foreach (int length in Enumerable.Range(1, VigenereCatalog.MaxKeyLength))
            {
                // Arrange: every character a key may have turns up.
                var key = string.Concat(Enumerable.Range(0, length).Select(i => variant.KeyCharacters[^(1 + (i % variant.KeyCharacters.Length))]));

                // Act
                var ciphertext = Encode(Build(id, key), Message);

                // Assert
                Assert.Equal(Message, Decode(Build(id, key), ciphertext));
            }
        }

        [Theory]
        [MemberData(nameof(Ids))]
        public void Reciprocal_IsWhatTheVariantDoes(string id)
        {
            // Act
            var twice = Encode(Build(id), Encode(Build(id), Message));

            // Assert
            Assert.Equal(VigenereCatalog.Find(id)!.Reciprocal, twice == Message);
        }

        [Theory]
        [MemberData(nameof(Ids))]
        public void UpcomingKey_CarriesTheMessageOn_FromEveryLetter(string id)
        {
            // Arrange
            var ciphertext = Encode(Build(id), Message);
            foreach (int split in Enumerable.Range(0, Message.Length))
            {
                var encoder = Build(id);
                var decoder = Build(id);
                var start = Encode(encoder, Message[..split]);
                var back = Decode(decoder, ciphertext[..split]);

                // Act: a new machine with the rest of the key, as the server builds for each request
                var rest = Encode(Build(id, encoder.UpcomingKey), Message[split..]);
                var restBack = Decode(Build(id, decoder.UpcomingKey), ciphertext[split..]);

                // Assert
                Assert.Equal(ciphertext, start + rest);
                Assert.Equal(Message, back + restBack);
            }
        }

        [Fact]
        public void AVariantWhoseKeyContinuesWithTheMessage_TakesLetters()
        {
            // Act & Assert: a letter of the message has to be a valid letter of the key.
            Assert.All(
                VigenereCatalog.Variants.Where(v => v.KeyRule == KeyRuleKind.ContinueWithMessage),
                v => Assert.Equal(Alphabet.Letters, v.KeyCharacters));
        }

        [Fact]
        public void Rules_CoverEveryKind_AndRefuseAnUnknownOne()
        {
            // Act & Assert
            Assert.All(Enum.GetValues<LetterRuleKind>(), kind => Assert.Equal(kind, LetterRules.For(kind).Kind));
            Assert.All(Enum.GetValues<KeyRuleKind>(), kind => Assert.Equal(kind, KeyRules.For(kind).Kind));
            Assert.Throws<ArgumentOutOfRangeException>(() => LetterRules.For((LetterRuleKind)99));
            Assert.Throws<ArgumentOutOfRangeException>(() => KeyRules.For((KeyRuleKind)99));
        }

        [Fact]
        public void About_HasASentenceAndAParagraph()
        {
            // Act
            var about = VigenereCatalog.About;

            // Assert: the sentence fits a card, and the paragraph is the 60 to 80 words the form has room for.
            Assert.InRange(about.Summary.Split(' ').Length, 5, 20);
            Assert.InRange(about.Description.Split(' ').Length, 55, 85);
            Assert.EndsWith(".", about.Summary);
            Assert.EndsWith(".", about.Description);
        }
    }
}
