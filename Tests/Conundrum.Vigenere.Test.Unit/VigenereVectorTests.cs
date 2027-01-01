using Conundrum.Model;

namespace Conundrum.Vigenere.Test.Unit
{
    /// <summary>
    /// Published plaintext/ciphertext pairs for every variant, checked in both directions.
    /// </summary>
    /// <remarks>
    /// Sources: the "attack at dawn" Vigenère and the Beaufort are the usual textbook examples; both Autokey pairs are in
    /// Wikipedia's "Autokey cipher"; the long Gronsfeld, the "C equals P minus K" Variant, the "encipherment is
    /// reciprocal" Porta and the "same keyed alphabet" Quagmire III are the worked examples in the American Cryptogram
    /// Association's cipher sheets; the second Porta is from Practical Cryptography, which uses the same table; the
    /// Kryptos panel is as the CIA and Wikipedia print it. Those marked below are our own. Every pair was also checked
    /// outside this code base, by looking each letter up in its table.
    /// </remarks>
    public class VigenereVectorTests
    {
        private const string Kryptos = "KRYPTOSABCDEFGHIJLMNQUVWXZ";

        public static TheoryData<string, string, string?, string, string, string> Vectors => new()
        {
            // Variant, key, alphabet, bypass characters, plaintext, ciphertext
            { VigenereVariants.Vigenere, "LEMON", null, "", "ATTACKATDAWN", "LXFOPVEFRNHR" },
            { VigenereVariants.Gronsfeld, "9321492", null, "", "THISONEUSESTENOFTHETWENTYSIXVIGENEREALPHABETS", "CKKTSWGDVGTXNPXIVIICYNQVZWRZELIFRNTNDNQLJDNWU" },
            { VigenereVariants.Beaufort, "FORTIFICATION", null, "", "DEFENDTHEEASTWALLOFTHECASTLE", "CKMPVCPVWPIWUJOGIUAPVWRIWUUK" },
            { VigenereVariants.VariantBeaufort, "APPLE", null, "", "CEQUALSPMINUSK", "CPBJWLDABENFDZ" },
            { VigenereVariants.Autokey, "QUEENLY", null, "", "ATTACKATDAWN", "QNXEPVYTWTWP" },
            { VigenereVariants.Autokey, "KILT", null, "", "MEETATTHEFOUNTAIN", "WMPMMXXAEYHBRYOCA" },

            { VigenereVariants.Porta, "PORTA", null, "", "ENCIPHERMENTISRECIPROCAL", "YGXRCOYJVRGMQJEYWQGEHWVU" },
            { VigenereVariants.Porta, "FORTIFICATION", null, "", "DEFENDTHEEASTWALLOFTHECASTLE", "SYNNJSCVRNRLAHUTUKUCVRYRLANY" },
            {
                VigenereVariants.QuagmireIII, "HIGHWAY", "AUTOMBILECDFGHJKNPQRSVWXYZ", "",
                "THESAMEKEYEDALPHABETISUSEDFORPLAINANDCIPHERALPHABETS",
                "KRSLWMITJDVIABMRGQMTMLLIVIFUIXRHTNYONVRHHIIIRMCAOVEI"
            },

            // The first panel of the Kryptos sculpture, with the sculptor's misspelling of "illusion".
            {
                VigenereVariants.QuagmireIII, "PALIMPSEST", Kryptos, "",
                "BETWEENSUBTLESHADINGANDTHEABSENCEOFLIGHTLIESTHENUANCEOFIQLUSION",
                "EMUFPHZLRFAXYUSDJKZLDKRNSHGNFIVJYQTQUXQBQVYUVLLTREVJYQTMKYRDMFD"
            },

            // Our own: bypass characters don't use up the key, which would turn the second word into other letters.
            { VigenereVariants.Vigenere, "LEMON", null, " -", "ATTACK AT-DAWN", "LXFOPV EF-RNHR" },
            { VigenereVariants.Autokey, "QUEENLY", null, " -", "ATTACK AT-DAWN", "QNXEPV YT-WTWP" },

            // Our own: the examples on the docs site's Vigenère page, which gives every variant the same message.
            { VigenereVariants.Porta, "LEMON", null, "", "HELLOWORLD", "ZTRSIEMLSW" },
            { VigenereVariants.QuagmireIII, "LEMON", Kryptos, "", "HELLOWORLD", "OVCVXHJNVP" },
        };

        private static VigenereMachine Build(string variant, string key, string? alphabet, string bypass) => new(new VigenereMachineSetting
        {
            Name = "Vector",
            Variant = variant,
            Key = key,
            Alphabet = alphabet,
            BypassCharacters = bypass.ToList(),
        });

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Encode_MatchesTheVector(string variant, string key, string? alphabet, string bypass, string plaintext, string ciphertext)
        {
            // Arrange
            var machine = Build(variant, key, alphabet, bypass);

            // Act & Assert
            Assert.Equal(ciphertext, string.Concat(plaintext.Select(machine.Encode)));
        }

        [Theory]
        [MemberData(nameof(Vectors))]
        public void Decode_MatchesTheVector(string variant, string key, string? alphabet, string bypass, string plaintext, string ciphertext)
        {
            // Arrange
            var machine = Build(variant, key, alphabet, bypass);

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
