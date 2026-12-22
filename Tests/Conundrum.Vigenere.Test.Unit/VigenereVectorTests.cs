using Conundrum.Model;

namespace Conundrum.Vigenere.Test.Unit
{
    /// <summary>
    /// Published plaintext/ciphertext pairs for every variant, checked in both directions.
    /// </summary>
    /// <remarks>
    /// Sources: the "attack at dawn" Vigenère and the Beaufort are the usual textbook examples; both Autokey pairs are in
    /// Wikipedia's "Autokey cipher"; the long Gronsfeld and the "C equals P minus K" Variant are the worked examples in
    /// the American Cryptogram Association's cipher sheets. The two marked below are our own. Every pair was also checked
    /// outside this code base, by looking each letter up in the tabula recta.
    /// </remarks>
    public class VigenereVectorTests
    {
        public static TheoryData<string, string, string, string, string> Vectors => new()
        {
            // Variant, key, bypass characters, plaintext, ciphertext
            { VigenereVariants.Vigenere, "LEMON", "", "ATTACKATDAWN", "LXFOPVEFRNHR" },
            { VigenereVariants.Gronsfeld, "9321492", "", "THISONEUSESTENOFTHETWENTYSIXVIGENEREALPHABETS", "CKKTSWGDVGTXNPXIVIICYNQVZWRZELIFRNTNDNQLJDNWU" },
            { VigenereVariants.Beaufort, "FORTIFICATION", "", "DEFENDTHEEASTWALLOFTHECASTLE", "CKMPVCPVWPIWUJOGIUAPVWRIWUUK" },
            { VigenereVariants.VariantBeaufort, "APPLE", "", "CEQUALSPMINUSK", "CPBJWLDABENFDZ" },
            { VigenereVariants.Autokey, "QUEENLY", "", "ATTACKATDAWN", "QNXEPVYTWTWP" },
            { VigenereVariants.Autokey, "KILT", "", "MEETATTHEFOUNTAIN", "WMPMMXXAEYHBRYOCA" },

            // Our own: bypass characters don't use up the key, which would turn the second word into other letters.
            { VigenereVariants.Vigenere, "LEMON", " -", "ATTACK AT-DAWN", "LXFOPV EF-RNHR" },
            { VigenereVariants.Autokey, "QUEENLY", " -", "ATTACK AT-DAWN", "QNXEPV YT-WTWP" },
        };

        private static VigenereMachine Build(string variant, string key, string bypass) => new(new VigenereMachineSetting
        {
            Name = "Vector",
            Variant = variant,
            Key = key,
            BypassCharacters = bypass.ToList(),
        });

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Encode_MatchesTheVector(string variant, string key, string bypass, string plaintext, string ciphertext)
        {
            // Arrange
            var machine = Build(variant, key, bypass);

            // Act & Assert
            Assert.Equal(ciphertext, string.Concat(plaintext.Select(machine.Encode)));
        }

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Decode_MatchesTheVector(string variant, string key, string bypass, string plaintext, string ciphertext)
        {
            // Arrange
            var machine = Build(variant, key, bypass);

            // Act & Assert
            Assert.Equal(plaintext, string.Concat(ciphertext.Select(machine.Decode)));
        }

        [Fact]
        public void EveryVariant_HasAVector()
        {
            // Act & Assert
            Assert.Equal(VigenereCatalog.Variants.Select(v => v.Id).Order(), Vectors.Select(v => (string)v[0]).Distinct().Order());
        }
    }
}
