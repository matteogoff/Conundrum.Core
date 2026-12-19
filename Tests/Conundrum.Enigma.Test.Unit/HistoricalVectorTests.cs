using Conundrum.Enigma.Catalog;
using Conundrum.Model;

namespace Conundrum.Enigma.Test.Unit
{
    /// <summary>
    /// Known-good messages for every catalog model, from docs/ui/enigma-models-reference.md §9.
    /// Tier A: authentic messages or published decrypts. Tier B: established simulators. Tier C: regression values.
    /// </summary>
    public class HistoricalVectorTests
    {
        private const string A1Plain = "DASOBERKOMMANDODERWEHRMAQTGIBTBEKANNTXAACHENXAACHENXISTGERETTETXDURQGEBUENDELTENEINSATZDERHILFSKRAEFTEKONNTEDIEBEDROHUNGABGEWENDETUNDDIERETTUNGDERSTADTGEGENXEINSXAQTXNULLXNULLXUHRSIQERGESTELLTWERDENX";
        private const string A1Cipher = "LJPQHSVDWCLYXZQFXHIUVWDJOBJNZXRCWEOTVNJCIONTFQNSXWISXKHJDAGDJVAKUKVMJAJHSZQQJHZOIAVZOWMSCKASRDNXKKSRFHCXCMPJGXYIJCCKISYYSHETXVVOVDQLZYTNJXNUWKZRXUJFXMBDIBRVMJKRHTCUJQPTEEIYNYNJBEAQJCLMUODFWMARQCFOBWN";
        private const string A1Plugs = "AD CN ET FL GI JV KZ PU QY WX";
        private const string B4Plain = "BOOTKLARXBEIJSCHNOORJETWAZWOSIBENXNOVXSECHSNULCBMXPROVIANTBISZWONULXDEZXBENOETIGEGLAESERYNOCHVIERKLARXSTEHEMARQUBRUNOBRUNOZWOFUNFXLAGEWIEJSCHAEFERJXNNNWWWFUNFYEINSFUNFMBSTEIGENDYGUTESICHTVVVJRASCH";
        private static readonly string A26 = new('A', 26);

        // --- Enigma I, M3, M4 -------------------------------------------------------------------------------

        [Theory]
        [InlineData("AAA", "BDZGO")]
        [InlineData("BBB", "EWTYX")]
        public void EnigmaI_RotorsIToIII_ReflectorB(string rings, string expected)
        {
            // Arrange
            var machine = Build(EnigmaModels.EnigmaI, "I II III", rings, "AAA", "B");

            // Act
            var result = Run(machine, "AAAAA");

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void EnigmaI_MiddleRotorDoubleSteps()
        {
            // Arrange
            var machine = Build(EnigmaModels.EnigmaI, "I II III", "AAA", "ADU", "B");

            // Act
            var positions = Enumerable.Range(0, 3).Select(_ => machine.EncodeTraced('A').Positions).ToArray();

            // Assert
            Assert.Equal(new[] { "ADV", "AEW", "BFX" }, positions);
        }

        [Fact]
        public void EnigmaI_1930Manual()
        {
            // Arrange: the example key from the 1930 operating instructions.
            var machine = Build(EnigmaModels.EnigmaI, "II I III", "XMV", "ABL", "A", "AM FI NV PS TU WZ");

            // Act
            var result = Run(machine, "GCDSEAHUGWTQGRKVLFGXUCALXVYMIGMMNMFDXTGNVHVRMMEVOUYFZSLRHDRRXFJWCFHUHMUNZEFRDISIKBGPMYVXUZ");

            // Assert
            Assert.Equal("FEINDLIQEINFANTERIEKOLONNEBEOBAQTETXANFANGSUEDAUSGANGBAERWALDEXENDEDREIKMOSTWAERTSNEUSTADT", result);
        }

        [Fact]
        public void EnigmaI_A1_OberkommandoDerWehrmacht()
        {
            // Arrange
            var machine = Build(EnigmaModels.EnigmaI, "I IV III", "PZH", "RTZ", "B", A1Plugs);

            // Act
            var result = Run(machine, A1Cipher);

            // Assert
            Assert.Equal(A1Plain, result);
        }

        [Fact]
        public void EnigmaI_A2_Barbarossa()
        {
            // Arrange
            const string plugs = "AV BS CG DL FU HZ IN KM OW RX";

            // Act: decrypt each indicator at the Grundstellung, then the message at the message key.
            var key1 = Run(Build(EnigmaModels.EnigmaI, "II IV V", "BUL", "WXC", "B", plugs), "KCH");
            var part1 = Run(Build(EnigmaModels.EnigmaI, "II IV V", "BUL", key1, "B", plugs),
                "EDPUDNRGYSZRCXNUYTPOMRMBOFKTBZREZKMLXLVEFGUEYSIOZVEQMIKUBPMMYLKLTTDEISMDICAGYKUACTCDOMOHWXMUUIAUBSTSLRNBZSZWNRFXWFYSSXJZVIJHIDISHPRKLKAYUPADTXQSPINQMATLPIFSVKDASCTACDPBOPVHJK");
            var key2 = Run(Build(EnigmaModels.EnigmaI, "II IV V", "BUL", "CRS", "B", plugs), "YPJ");
            var part2 = Run(Build(EnigmaModels.EnigmaI, "II IV V", "BUL", key2, "B", plugs),
                "SFBWDNJUSEGQOBHKRTAREEZMWKPPRBXOHDROEQGBBGTQVPGVKBVVGBIMHUSZYDAJQIROAXSSSNREHYGGRPISEZBOVMQIEMMZCYSGQDGRERVBILEKXYQIRGIRQNRDNVRXCYYTNJR");

            // Assert
            Assert.Equal("BLA", key1);
            Assert.Equal("AUFKLXABTEILUNGXVONXKURTINOWAXKURTINOWAXNORDWESTLXSEBEZXSEBEZXUAFFLIEGERSTRASZERIQTUNGXDUBROWKIXDUBROWKIXOPOTSCHKAXOPOTSCHKAXUMXEINSAQTDREINULLXUHRANGETRETENXANGRIFFXINFXRGTX", part1);
            Assert.Equal("LSD", key2);
            Assert.Equal("DREIGEHTLANGSAMABERSIQERVORWAERTSXEINSSIEBENNULLSEQSXUHRXROEMXEINSXINFRGTXDREIXAUFFLIEGERSTRASZEMITANFANGXEINSSEQSXKMXKMXOSTWXKAMENECXK", part2);
        }

        [Fact]
        public void M3_A7_DoubleStepEdgeCase()
        {
            // Arrange
            var machine = Build(EnigmaModels.M3, "I II III", "AAA", "MEU", "B");

            // Act
            var result = Run(machine, "AAAAA");

            // Assert
            Assert.Equal("GDXTZ", result);
        }

        [Fact]
        public void M4_ThinBWithBetaAtA_MatchesM3WithB()
        {
            // Arrange
            var machine = Build(EnigmaModels.M4, "Beta I II III", "AAAA", "AAAA", "B-thin");

            // Act
            var result = Run(machine, "AAAAA");

            // Assert
            Assert.Equal("BDZGO", result);
        }

        [Fact]
        public void M4_A3_U264()
        {
            // Arrange
            var machine = Build(EnigmaModels.M4, "Beta II IV I", "AAAV", "VJNA", "B-thin", "AT BL DF GJ HM NW OP QY RZ VX");

            // Act
            var result = Run(machine, "NCZWVUSXPNYMINHZXMQXSFWXWLKJAHSHNMCOCCAKUQPMKCSMHKSEINJUSBLKIOSXCKUBHMLLXCSJUSRRDVKOHULXWCCBGVLIYXEOAHXRHKKFVDREWEZLXOBAFGYUJQUKGRTVUKAMEURBVEKSUHHVOYHABCJWMAKLFKLMYFVNRIZRVVRTKOFDANJMOLBGFFLEOPRGTFLVRHOWOPBEKVWMUQFMPWPARMFHAGKXIIBG");

            // Assert
            Assert.Equal("VONVONJLOOKSJHFFTTTEINSEINSDREIZWOYYQNNSNEUNINHALTXXBEIANGRIFFUNTERWASSERGEDRUECKTYWABOSXLETZTERGEGNERSTANDNULACHTDREINULUHRMARQUANTONJOTANEUNACHTSEYHSDREIYZWOZWONULGRADYACHTSMYSTOSSENACHXEKNSVIERMBFAELLTYNNNNNNOOOVIERYSICHTEINSNULL", result);
        }

        [Fact]
        public void M4_A4_U623()
        {
            // Arrange
            var machine = Build(EnigmaModels.M4, "Beta II IV I", "AANV", "MCSF", "B-thin", "AT CL DH EP FG IO JN KQ MU RX");

            // Act
            var result = Run(machine, "TMKFNWZXFFIIYXUTIHWMDHXIFZEQVKDVMQSWBQNDYOZFTIWMJHXHYRPACZUGRREMVPANWXGTKTHNRLVHKZPGMNMVSECVCKHOINPLHHPVPXKMBHOKCCPDPEVXVVHOZZQBIYIEOUSEZNHJKWHYDAGTXDJDJKJPKCSDSUZTQCXJDVLPAMGQKKSHPHVKSVPCBUWZFIZPFUUP");

            // Assert
            Assert.Equal("VVVJSCHREEDERJAUFGELEITKURSFUENFFUENFGRADNICHTSGEFUNDENYMARSCAIEREBEFOHLENESQUADRATXSTANRORTMARQUANTONJOTADREINEUNNEUNFUENFXSSSOOOVIERYSEEDREMYEINSNULYYEINSNULBEDECKTYZWOACHTMBSTEIGTYNBBELSICHTEINSSMT", result);
        }

        // --- UKW-D and Enigma-Uhr ---------------------------------------------------------------------------

        [Theory]
        [InlineData("AV BO CT DM EZ FN GX HQ IS KR LU PW", "FOWULAQYSRTEZVBXGJIKDNCPHM")]
        [InlineData("HL KN FM EI AC BG DS OW PZ QX RU TV", "YOLKMHJFXGDCERBVTNWQZPSIAU")]
        [InlineData("AG IR BH CS DZ EW FK LX MP OU NT QV", "UOXQWKMNYSFPGHBLDVJZARECIT")]
        public void UkwD_GermanPairs_GiveBletchleyWiring(string germanPairs, string expected)
        {
            // Act
            var wiring = UkwD.Wiring(germanPairs.Split(' '));

            // Assert
            Assert.Equal(expected, wiring);
        }

        [Fact]
        public void EnigmaI_UkwD_A5_GafMessage1945()
        {
            // Arrange
            const string plugs = "AJ CP DO FU GI MX QZ RW SV TY";
            const string ukwD = "AV BO CT DM EZ FN GX HQ IS KR LU PW";

            // Act
            var key = Run(Build(EnigmaModels.EnigmaI, "I II V", "PLX", "HUW", "D", plugs, ukwD: ukwD), "XNG");
            var result = Run(Build(EnigmaModels.EnigmaI, "I II V", "PLX", key, "D", plugs, ukwD: ukwD),
                "DKRKICUZAFMNSDCAWXVJDVZNHDMOZNNWRJCKKJQOELWIKXDUUFRCEGNOUNNQCIIZXFUTNFBTNWIGOECKCMYUCKTTYBZMDTUWCNWHOXOFXERVQWJUCVYPQACQEBMXENOQKFLWRWRLGKXZBPYWRGQVYGWJDGAQXKVCMQQJJPVSLGWFZJZHHWQGYFCQQRMVRRQQIDQQVVIWLJLBHLHHDIOFWUYJJQGXBWPZ");

            // Assert
            Assert.Equal("REJ", key);
            Assert.Equal("ZWEITENSJAGDEINSATZDOPPELPKQJABOJAGDIMERWEITERTENGESQWADERUNTETBRINGBNGSRAUMXARIUNDTIEFFLIEGERBEKAEMPFUNGXJAGDVORSTOSZXALARMSTARTXPLATZBEZIEHUNGSWMISEBEGLEITSQUTZXWETTERERKUNDUNGXDRITTENSAUFKLAERUNGSEINSATZXLUFTBILDERKUNDUNG", result);
        }

        [Fact]
        public void EnigmaI_UkwD_KeySheet2744_Days1To9()
        {
            // Arrange
            var machine = Build(EnigmaModels.EnigmaI, "I II III", "AAA", "AAA", "D", ukwD: "HL KN FM EI AC BG DS OW PZ QX RU TV");

            // Act
            var result = Run(machine, A26);

            // Assert
            Assert.Equal("KSOENINENXGWTYSFYXPOUJCELQ", result);
        }

        [Fact]
        public void Uhr_Position27_ForwardMap()
        {
            // Arrange
            var uhr = new UhrPlugboard(A1Plugs.Split(' '), 27);

            // Act
            var map = string.Join(" ", "ACDEFGIJKLNPQTUVWXYZ".Select(c => $"{c}>{uhr.Forward(c)}"));

            // Assert
            Assert.Equal("A>D C>N D>F E>I F>Y G>Z I>K J>L K>V L>J N>Q P>U Q>X T>E U>A V>G W>T X>C Y>W Z>P", map);
        }

        [Fact]
        public void EnigmaI_Uhr_B1_HutSix()
        {
            // Arrange
            var machine = Build(EnigmaModels.EnigmaI, "I IV III", "PZH", "RTZ", "B", A1Plugs, uhr: 27);

            // Act
            var result = Run(machine, A1Plain);

            // Assert
            Assert.Equal("UKPFHALLQCDNBFFCGHUDLQUKRBPYIYRDLWYALYKCVOSSFFXSYJBHBGHDXAWUKJADKELPTYKLGFXQAHXMMFPIOQNJSGAUFOXZGGOMJFRYHQPCCDIVYICGVYXDSHVOSUJNUUAAHOBHKFXZKKSPOZKJYJBAHRSUEBRTHACDKQGGXQSXQZBQYWAFSTPMWRUJFFBRKBJFVYY", result);
        }

        [Fact]
        public void EnigmaI_UhrAtZero_IsAnOrdinaryPlugboard()
        {
            // Arrange
            var machine = Build(EnigmaModels.EnigmaI, "I IV III", "PZH", "RTZ", "B", A1Plugs, uhr: 0);

            // Act
            var result = Run(machine, A1Cipher);

            // Assert
            Assert.Equal(A1Plain, result);
        }

        [Theory]
        [InlineData(0, "MDVFGJLPRKLPXLUSDMGILOLMJX")]
        [InlineData(4, "RGTFDKSHPMRWGNJODZIRIPCHKO")]
        [InlineData(13, "NDBJWQWXINORDGCFBIMYOBSBXG")]
        public void EnigmaI_Uhr_RegressionValues(int position, string expected)
        {
            // Arrange
            var machine = Build(EnigmaModels.EnigmaI, "I II III", "AAA", "AAA", "B", A1Plugs, uhr: position);

            // Act
            var result = Run(machine, A26);

            // Assert
            Assert.Equal(expected, result);
        }

        // --- Commercial line, Zählwerk G and Enigma T -------------------------------------------------------

        [Theory]
        [InlineData(EnigmaModels.K, "III II I", "AQL", "BCD", 'G', 'D', "NADDREPXCOCFQVKVTIBMZABNHQYAPPVLSYVCGQTURZFRIUHZWCFTCRGTYPGQBEPKVVALRNSMDNRPAHUKGEHPPXGIHUPHTOVPGLOGCEKLYBJARHZCFYHXHGKJFXNMGOGTIKWNFZJWJTUUKDPTZQZFHHQJYKUMYWWFEIJUNWKDMQPHZCIKWDEDAGCSFMSDZZEQPOGZ")]
        [InlineData(EnigmaModels.SwissK, "I III II", "AFA", "MTI", 'G', 'Y', "CPYXOEJAYSKRQNDSTLIKEHSOLEQGLWPVJAHTLTKSIAHVDGKTBCUNXNNIHFKLEDHXAFMCPXKYPMDUXAJRVSRQZLYIPDKDZRKTSEZPOIVYPPJTNUDPKKKUZOPLPVETSPBFXHNHLGVWHBZPNMOHMSBBYFHMLEBYEMBTDJOPEEUGINRTVNSHWUOFJZCNEEXOYOVCSQQM")]
        [InlineData(EnigmaModels.RailwayBP, "II III I", "VRP", "HVU", 'J', 'P', "CNCNOZBGCJTQMPWEXDTMLKPXFABYIBLBPMXBEWROKDPQKXGQOGOQJPOGXOXSONYKAYOEPKJQMSOFSEVECVJMLUBSAEGLJAADPEUWVFBBGYOPRSXRVHXLUUVZIYDNSKDLCMOMFKNCHLNHBQTVPFRFQRGDMVQFHBZSGAXLWTJYZOJVASQWGHHMRTQAEOUXGLWHUQRC")]
        [InlineData(EnigmaModels.T, "V VII II", "VYO", "HYY", 'N', 'A', "IPPPBCNKHDXEZBEKZHJWZAYSDJLDLQJWMEYTHEAUPQAIXPXUHQDORZUUYEPPXNUYOVSKMRDCZUOUSGXOPLFKIWIWVCXWPQXGTFQPNZAFPXFETAOBMMAEEMJCSKAXJZDVJBEUZYBCNPJINXTAPGQISCQTHHWZFKRFLDDBLQNPGYRXOBDJCBREUTEUFMXFEKWLCGQM")]
        [InlineData(EnigmaModels.G31, "II III I", "GRQ", "CEU", 'N', 'A', "CSSFSPFIGPNCZHLOZNBOCKYQJYRMLHULCFYAMSJXHIBGSWGIBYXGCQBMMSSVCUJKXSVVVBHROTJEPLXLQSSMBUSNEOMGEFFAPTJBUTARIWBOLSTIOWIJGXPSUSOSFUGVBSQIQQCOLIHQWRKGTGHKQKYRONECHQTIPQCIGENRVNKNAJXBZWSSJGEPIAUSPIIWJXFB")]
        [InlineData(EnigmaModels.G312, "II III I", "GRQ", "CEU", 'N', 'A', "UTXPNHNADEFFWWBLVWBHZNSZDEOCTEYOKZMVIIAATYNODEFUYSSLWKEPQRAVNBEPUHYSPAEVHXQKYDOBQQQSDBRIIEIQXHSMMCHLSIGANNGERDGGWGAYRATNDQOEZWMBIFPSNKIHKOBBUOKEFUBFIVLKYZYVHLKWCMBMZGLDUGWNOVDCBAKZZLKRDQXFZWDMZIXT")]
        [InlineData(EnigmaModels.G260, "II III I", "GRQ", "CEU", 'N', 'A', "PLIREQOOVLKOEJFJDLRXHUWLBSJBZSRZULKUSOZVZXMPICDCFMQJWUNFUARHIJQLLIZGHOQSGCVARZVWGXZNTNIWJWCUZSHTFCQJFNLXYVHEQSMIJWSKPGZDYBUCKINHOHAVZLQEGUGMIVQEMNHZWULPAFQRYMPPYIRAXQXPWVDXTMFSWBDOOSLTISEJRNXUHPKQ")]
        public void B4_CryptiiSuite(string model, string rotors, string start, string rings, char ukwPosition, char ukwRing, string expected)
        {
            // Arrange
            var machine = Build(model, rotors, rings, start, "UKW", ukwPosition: ukwPosition, ukwRing: ukwRing);

            // Act
            var result = Run(machine, B4Plain);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void G312_B2_DrivenReflector()
        {
            // Arrange
            var machine = Build(EnigmaModels.G312, "III II I", "AAA", "AAA", "UKW");

            // Act
            var first = machine.EncodeTraced('A');
            var result = first.Output + Run(machine, new string('A', 64));

            // Assert
            Assert.Equal('B', first.ReflectorPosition);
            Assert.Equal("BBB", first.Positions);
            Assert.True(first.Stepping.ReflectorStepped);
            Assert.Equal("GJUIYCMDGUVTTFFQPZMXKVCTZUSOBZLDZUMHQMJXWTZWMQNNUWIDYEQPGVFZETOLB", result);
        }

        [Fact]
        public void RailwayBP_B3()
        {
            // Arrange
            var machine = Build(EnigmaModels.RailwayBP, "I II III", "AAA", "AAA", "UKW");

            // Act
            var result = Run(machine, new string('A', 106));

            // Assert
            Assert.Equal("ZBIJBJETELLSDIDQBYOCXEOHNGDSXNWLIFUUVDQLZSYRBTBWLWLXPGUJBHURBIKGTKDZTGTEXJXHULFKIUQNJBEQGCCRYITOMEYIRCKUJI", result);
        }

        [Fact]
        public void T_A6_Tirpitz()
        {
            // Arrange
            var machine = Build(EnigmaModels.T, "VII VIII V", "QRB", "CFM", "UKW", ukwPosition: 'A', ukwRing: 'K');

            // Act
            var steps = "RHMBWNBZGMMNKPERUFVNYJFKYQG".Select(machine.EncodeTraced).ToList();

            // Assert
            Assert.Equal("ANXROMMELXSPRUCHNUMMERXEINS", new string(steps.Select(s => s.Output).ToArray()));
            var positions = steps.Select(s => s.Positions).ToList();
            int i = positions.IndexOf("CHC");
            Assert.True(i >= 0, "The message should pass through CHC.");
            Assert.Equal(new[] { "CID", "DJE" }, positions.Skip(i + 1).Take(2));
            Assert.True(steps[i + 2].Stepping.DoubleStep);
        }

        [Theory]
        [InlineData(EnigmaModels.K, "AAA", "HWQIOLSOTRDXCMEFSQBMCJGLEI")]
        [InlineData(EnigmaModels.D, "AAA", "HWQIOLSOTRDXCMJGPBGWNHHKDI")]
        [InlineData(EnigmaModels.D, "BBB", "ZHWQIOLSOTRDXCMJGPBGWNHHKD")]
        [InlineData(EnigmaModels.SwissK, "AAA", "YLYMIRTSWJYUVXYFXXMDGUNWKQ")]
        [InlineData(EnigmaModels.RailwayBP, "AAA", "ZBIJBJETELLSDIDQBYOCXEOHNG")]
        [InlineData(EnigmaModels.Railway, "AAA", "LFRPSDBYEHJYYDBOOXZOFLWVWL")]
        [InlineData(EnigmaModels.T, "AAA", "FWRYLQCQGZRGSVNOZEPVLYXPXQ")]
        [InlineData(EnigmaModels.G312, "AAA", "EBTMYLCEYWKWNJBXEREEHFWZDK")]
        [InlineData(EnigmaModels.G260, "AAA", "FLXGEJVNVMGSEYWQMQGXYBWEKH")]
        public void TierC_RotorsIToIII(string model, string rings, string expected)
        {
            // Arrange
            var machine = Build(model, "I II III", rings, "AAA", "UKW");

            // Act
            var result = Run(machine, A26);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void K_TierC_ReferenceText()
        {
            // Arrange
            var machine = Build(EnigmaModels.K, "I II III", "AAA", "AAA", "UKW");

            // Act
            var result = Run(machine, "ENIGMAREFERENCETESTVECTOR");

            // Assert
            Assert.Equal("JKKONLQBCPBOKKALPUUBUDSFK", result);
        }

        [Fact]
        public void Railway_PhysicalAndBletchleyWirings_AreEquivalent()
        {
            // Arrange
            const string text = "ENIGMAREICHSBAHNTESTNACHRICHTX";
            var bp = Build(EnigmaModels.RailwayBP, "I II III", "AAA", "AAA", "UKW");
            var physical = Build(EnigmaModels.Railway, "III II I", "GGS", "AAA", "UKW", ukwPosition: 'I');

            // Act
            var fromBp = Run(bp, text);
            var fromPhysical = Run(physical, text);

            // Assert
            Assert.Equal("XYAPQJLNPDEASIQDUVCHPETADEGTJV", fromBp);
            Assert.Equal(fromBp, fromPhysical);
        }

        // --- Every model is reciprocal ----------------------------------------------------------------------

        public static IEnumerable<object[]> AllModels() => EnigmaCatalog.Models.Select(m => new object[] { m.Id });

        [Theory]
        [MemberData(nameof(AllModels))]
        public void EveryModel_DecodesItsOwnOutput(string modelId)
        {
            // Arrange
            var model = EnigmaCatalog.Find(modelId)!;
            var names = model.GreekWheels.Take(1).Concat(model.Rotors.Take(3)).Select(r => r.Name);
            var reflector = model.Reflectors.First(r => !r.Rewirable).Name;
            var plugs = model.HasPlugboard ? "AB CD" : "";
            var machine = Build(modelId, string.Join(' ', names), "", "", reflector, plugs);
            var message = B4Plain;

            // Act
            var encoded = Run(machine, message);
            machine.Reset();
            var decoded = Run(machine, encoded);

            // Assert
            Assert.Equal(message, decoded);
            Assert.All(message.Zip(encoded), p => Assert.NotEqual(p.First, p.Second));
        }

        // --- Helpers ----------------------------------------------------------------------------------------

        /// <summary>Builds a catalog machine. Rings and start are letters, left to right; empty means all A.</summary>
        internal static EnigmaMachine Build(string model, string rotors, string rings, string start, string reflector,
            string plugs = "", string? ukwD = null, int? uhr = null, char ukwPosition = 'A', char ukwRing = 'A')
        {
            var names = rotors.Split(' ');
            var setting = new EnigmaMachineSetting
            {
                Name = "Vector",
                Model = model,
                Reflector = new ReflectorSetting
                {
                    Name = reflector,
                    StartingPosition = EnigmaCatalog.Find(model)!.ReflectorSettable ? ukwPosition : 'A',
                    RingSetting = EnigmaCatalog.Find(model)!.ReflectorSettable ? ukwRing - 'A' : 0,
                    Pairs = ukwD?.Split(' ').ToList() ?? new List<string>(),
                },
                Plugboard = new PlugBoardSetting { Pairs = plugs.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList() },
                Uhr = uhr is int position ? new UhrSetting { Position = position } : null,
            };
            for (int i = 0; i < names.Length; i++)
            {
                setting.Rotors.Add(new RotorSetting
                {
                    Name = names[i],
                    RingSetting = rings.Length > i ? rings[i] - 'A' : 0,
                    StartingPosition = start.Length > i ? start[i] : 'A',
                });
            }

            var errors = EnigmaSettingValidator.Validate(setting);
            Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
            return new EnigmaMachine(setting);
        }

        internal static string Run(EnigmaMachine machine, string text) => new(text.Select(machine.Encode).ToArray());
    }
}
