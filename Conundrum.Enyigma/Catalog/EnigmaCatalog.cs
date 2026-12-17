namespace Conundrum.Enigma.Catalog
{
    /// <summary>
    /// The model ids stored in <c>EnigmaMachineSetting.Model</c>.
    /// </summary>
    public static class EnigmaModels
    {
        /// <summary>A free-form machine: any number of rotors with wirings given in the setting.</summary>
        public const string Custom = "Custom";

        /// <summary>Enigma I (Army and Air Force).</summary>
        public const string EnigmaI = "EnigmaI";

        /// <summary>Enigma M3 (Navy).</summary>
        public const string M3 = "M3";

        /// <summary>Enigma M4 (U-boats), with the Greek wheel and thin reflectors.</summary>
        public const string M4 = "M4";

        /// <summary>Enigma D (commercial, 1926).</summary>
        public const string D = "D";

        /// <summary>Enigma K (commercial, 1927).</summary>
        public const string K = "K";

        /// <summary>Swiss-K (Swiss Air Force wiring).</summary>
        public const string SwissK = "SwissK";

        /// <summary>Railway Enigma, physical K438 wiring.</summary>
        public const string Railway = "Railway";

        /// <summary>Railway Enigma, Bletchley Park's reconstructed wiring.</summary>
        public const string RailwayBP = "RailwayBP";

        /// <summary>Zählwerk Enigma A28 / G31 with commercial wiring.</summary>
        public const string G31 = "G31";

        /// <summary>Abwehr Enigma G-312.</summary>
        public const string G312 = "G312";

        /// <summary>Abwehr Enigma G-260.</summary>
        public const string G260 = "G260";

        /// <summary>Enigma T (Tirpitz).</summary>
        public const string T = "T";
    }

    /// <summary>
    /// Every supported Enigma model with its parts. The wirings, turnovers and mechanisms come from
    /// <c>docs/ui/enigma-models-reference.md</c>, where each was checked against at least two sources.
    /// </summary>
    public static class EnigmaCatalog
    {
        private const string CommercialI = "LPGSZMHAEOQKVXRFYBUTNICJDW";
        private const string CommercialII = "SLVGBTFXJQOHEWIRZYAMKPCNDU";
        private const string CommercialIII = "CJGDPSHKTURAWZXFMYNQOBVLIE";
        private const string CommercialUkw = "IMETCGFRAYSQBZXWLHKDVUPOJN";

        // Zählwerk G turnovers, the same on every G whatever its wiring.
        private const string GTurnoversI = "SUVWZABCEFGIKLOPQ";
        private const string GTurnoversII = "STVYZACDFGHKMNQ";
        private const string GTurnoversIII = "UWXAEFHKMNR";

        private static readonly WheelDefinition[] MilitaryRotors =
        {
            new("I", "EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q"),
            new("II", "AJDKSIRUXBLHWTMCQGZNPYFVOE", "E"),
            new("III", "BDFHJLCPRTXVZNYEIWGAKMUSQO", "V"),
            new("IV", "ESOVPZJAYQUIRHXLNFTGKDCMWB", "J"),
            new("V", "VZBRGITYUPSDNHLXAWMJQOFECK", "Z"),
            new("VI", "JPGVOUMFYQBENHZRDKASXLICTW", "ZM"),
            new("VII", "NZJHGRCXMYSWBOUFAIVLPEKQDT", "ZM"),
            new("VIII", "FKQHTLXOCBJSPDZRAMEWNIUYGV", "ZM"),
        };

        private static readonly ReflectorDefinition UkwA = new("A", "EJMZALYXVBWFCRQUONTSPIKHGD");
        private static readonly ReflectorDefinition UkwB = new("B", "YRUHQSLDPXNGOKMIEBFZCWVJAT");
        private static readonly ReflectorDefinition UkwC = new("C", "FVPJIAOYEDRZXWGCTKUQSBNMHL");
        private static readonly ReflectorDefinition UkwBThin = new("B-thin", "ENKQAUYWJICOPBLMDXZVFTHRGS");
        private static readonly ReflectorDefinition UkwCThin = new("C-thin", "RDOBJNTKVEHMLFCWZAXGYIPSUQ");
        private static readonly ReflectorDefinition UkwDora = new("D", string.Empty, Rewirable: true);

        private static readonly EnigmaModelDefinition[] AllModels =
        {
            new()
            {
                Id = EnigmaModels.EnigmaI,
                Name = "Enigma I",
                EntryWheel = EntryWheel.AlphabeticalWiring,
                Stepping = StepperKind.Lever,
                Rotors = MilitaryRotors.Take(5).ToArray(),
                Reflectors = new[] { UkwA, UkwB, UkwC, UkwDora },
                HasPlugboard = true,
                UhrAllowed = true,
            },
            new()
            {
                Id = EnigmaModels.M3,
                Name = "Enigma M3",
                EntryWheel = EntryWheel.AlphabeticalWiring,
                Stepping = StepperKind.Lever,
                Rotors = MilitaryRotors,
                Reflectors = new[] { UkwB, UkwC, UkwDora },
                HasPlugboard = true,
            },
            new()
            {
                Id = EnigmaModels.M4,
                Name = "Enigma M4",
                EntryWheel = EntryWheel.AlphabeticalWiring,
                Stepping = StepperKind.Lever,
                Rotors = MilitaryRotors,
                GreekWheels = new WheelDefinition[]
                {
                    new("Beta", "LEYJVCNIXWPBQMDRTAKZGFUHOS", string.Empty),
                    new("Gamma", "FSOKANUERHMBTIYCWLQPZXVGJD", string.Empty),
                },
                Reflectors = new[] { UkwBThin, UkwCThin, UkwDora },
                HasPlugboard = true,
            },
            new()
            {
                Id = EnigmaModels.D,
                Name = "Enigma D",
                EntryWheel = EntryWheel.KeyboardWiring,
                Stepping = StepperKind.Lever,
                // The notch is on the body: turnover Z at ring A, moving with the ring.
                Rotors = new WheelDefinition[]
                {
                    new("I", CommercialI, "Z"),
                    new("II", CommercialII, "Z"),
                    new("III", CommercialIII, "Z"),
                },
                Reflectors = new[] { new ReflectorDefinition("UKW", CommercialUkw) },
                ReflectorSettable = true,
                NotchOnBody = true,
            },
            new()
            {
                Id = EnigmaModels.K,
                Name = "Enigma K",
                EntryWheel = EntryWheel.KeyboardWiring,
                Stepping = StepperKind.Lever,
                Rotors = new WheelDefinition[]
                {
                    new("I", CommercialI, "Y"),
                    new("II", CommercialII, "E"),
                    new("III", CommercialIII, "N"),
                },
                Reflectors = new[] { new ReflectorDefinition("UKW", CommercialUkw) },
                ReflectorSettable = true,
            },
            new()
            {
                Id = EnigmaModels.SwissK,
                Name = "Swiss-K",
                EntryWheel = EntryWheel.KeyboardWiring,
                Stepping = StepperKind.Lever,
                Rotors = new WheelDefinition[]
                {
                    new("I", "PEZUOHXSCVFMTBGLRINQJWAYDK", "Y"),
                    new("II", "ZOUESYDKFWPCIQXHMVBLGNJRAT", "E"),
                    new("III", "EHRVXGAOBQUSIMZFLYNWKTPDJC", "N"),
                },
                Reflectors = new[] { new ReflectorDefinition("UKW", CommercialUkw) },
                ReflectorSettable = true,
            },
            new()
            {
                Id = EnigmaModels.Railway,
                Name = "Railway Enigma",
                EntryWheel = EntryWheel.KeyboardWiring,
                Stepping = StepperKind.Lever,
                Rotors = new WheelDefinition[]
                {
                    new("I", "EVLPKUDJHTGSZFRABWYICOXNMQ", "Y"),
                    new("II", "HXMQKGJTSCZFLBERNAWYIDOVPU", "E"),
                    new("III", "JHDBSKYPZNMVXURECLIGQOAWTF", "N"),
                },
                Reflectors = new[] { new ReflectorDefinition("UKW", "DNSAJQIPGEXRWBVHFLCZYOMKUT") },
                ReflectorSettable = true,
            },
            new()
            {
                Id = EnigmaModels.RailwayBP,
                Name = "Railway Enigma (Bletchley Park wiring)",
                EntryWheel = EntryWheel.KeyboardWiring,
                Stepping = StepperKind.Lever,
                Rotors = new WheelDefinition[]
                {
                    new("I", "JGDQOXUSCAMIFRVTPNEWKBLZYH", "N"),
                    new("II", "NTZPSFBOKMWRCJDIVLAEYUXHGQ", "E"),
                    new("III", "JVIUBHTCDYAKEQZPOSGXNRMWFL", "Y"),
                },
                Reflectors = new[] { new ReflectorDefinition("UKW", "QYHOGNECVPUZTFDJAXWMKISRBL") },
                ReflectorSettable = true,
            },
            ZaehlwerkG(EnigmaModels.G31, "Zählwerk Enigma A28 / G31", CommercialI, CommercialII, CommercialIII, CommercialUkw),
            ZaehlwerkG(EnigmaModels.G312, "Abwehr Enigma G-312",
                "DMTWSILRUYQNKFEJCAZBPGXOHV", "HQZGPJTMOBLNCIFDYAWVEUSRKX", "UQNTLSZFMREHDPXKIBVYGJCWOA",
                "RULQMZJSYGOCETKWDAHNBXPVIF"),
            ZaehlwerkG(EnigmaModels.G260, "Abwehr Enigma G-260",
                "RCSPBLKQAUMHWYTIFZVGOJNEXD", "WCMIBVPJXAROSGNDLZKEYHUFQT", "FVDHZELSQMAXOKYIWPGCBUJTNR",
                CommercialUkw),
            new()
            {
                Id = EnigmaModels.T,
                Name = "Enigma T (Tirpitz)",
                EntryWheel = EntryWheel.TirpitzWiring,
                Stepping = StepperKind.Lever,
                Rotors = new WheelDefinition[]
                {
                    new("I", "KPTYUELOCVGRFQDANJMBSWHZXI", "WZEKQ"),
                    new("II", "UPHZLWEQMTDJXCAKSOIGVBYFNR", "WZFLR"),
                    new("III", "QUDLYRFEKONVZAXWHMGPJBSICT", "WZEKQ"),
                    new("IV", "CIWTBKXNRESPFLYDAGVHQUOJZM", "WZFLR"),
                    new("V", "UAXGISNJBVERDYLFZWTPCKOHMQ", "YCFKR"),
                    new("VI", "XFUZGALVHCNYSEWQTDMRBKPIOJ", "XEIMQ"),
                    new("VII", "BJVFTXPLNAYOZIKWGDQERUCHSM", "YCFKR"),
                    new("VIII", "YMTPNZHWKODAJXELUQVGCBISFR", "XEIMQ"),
                },
                Reflectors = new[] { new ReflectorDefinition("UKW", "GEKPBTAUMOCNILJDXZYFHWVQSR") },
                ReflectorSettable = true,
            },
        };

        /// <summary>
        /// Every catalog model, in display order.
        /// </summary>
        public static IReadOnlyList<EnigmaModelDefinition> Models => AllModels;

        /// <summary>
        /// Finds a model by id.
        /// </summary>
        /// <param name="id">The model id, such as <see cref="EnigmaModels.M4"/>.</param>
        /// <returns>The model, or <see langword="null"/> when there is no such model (including <see cref="EnigmaModels.Custom"/>).</returns>
        public static EnigmaModelDefinition? Find(string? id) => AllModels.FirstOrDefault(m => m.Id == id);

        private static EnigmaModelDefinition ZaehlwerkG(string id, string name, string rotorI, string rotorII,
            string rotorIII, string ukw)
        {
            return new EnigmaModelDefinition
            {
                Id = id,
                Name = name,
                EntryWheel = EntryWheel.KeyboardWiring,
                Stepping = StepperKind.CogWheel,
                Rotors = new WheelDefinition[]
                {
                    new("I", rotorI, GTurnoversI),
                    new("II", rotorII, GTurnoversII),
                    new("III", rotorIII, GTurnoversIII),
                },
                Reflectors = new[] { new ReflectorDefinition("UKW", ukw) },
                ReflectorSettable = true,
                ReflectorDriven = true,
            };
        }
    }
}
