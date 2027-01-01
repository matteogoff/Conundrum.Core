# Conundrum.Core

The cipher engine for **Conundrum**, a cipher-machine simulator. It provides .NET
implementations of classic ciphers (the Enigma machines, a Caesar cipher with a
fixed or a moving shift, and the Vigenère cipher with its relatives) behind a
common `ICipherMachine` contract. It also holds the storage-agnostic settings models used to persist and transfer machine
configurations.

The ASP.NET Core back end (`conundrum-ui-angular.Server`) uses this library to
serve the Angular front end. Core has no dependency on the web layer, has no
NuGet dependencies of its own, and can be referenced by any .NET 10 host.

> This is its own git repository. In the Conundrum workspace it is checked out
> at `Conundrum.Core/`, next to the server, which references these projects by
> relative path (`..\Conundrum.Core\...`).

## Solution layout

`Conundrum.Core.sln` has five class libraries and four xUnit test projects. All
target **.NET 10** with `ImplicitUsings` and `Nullable` enabled.

| Project | Folder | Purpose |
| --- | --- | --- |
| `Conundrum.Model` | `Conundrum.Model/` | Settings models and persistence interfaces. Base layer: no internal or package dependencies. |
| `Conundrum.Crypto` | `Conundrum.Crypto/` | The `ICipherMachine` contract, the `CipherBase` base class, `Alphabet`, the A–Z helpers the ciphers share, and `CipherAbout`, the sentence and paragraph each catalog says about its cipher. |
| `Conundrum.Caesar` | `Conundrum.Caesar/` | `CaesarMachine`, a Caesar cipher with a fixed or a moving shift, its presets (`CaesarCatalog`) and `CaesarSettingValidator`. |
| `Conundrum.Vigenere` | `Conundrum.Vigenere/` | `VigenereMachine`, its letter rules and key rules, the variants (`VigenereCatalog`) and `VigenereSettingValidator`. |
| `Conundrum.Enigma` | `Conundrum.Enigma/` | `EnigmaMachine`, its parts (`EntryWheel`, `Rotor`, `Reflector`, `PlugBoard`, `UhrPlugboard`, `UkwD`, the steppers), the model catalog (`Catalog/`), `EnigmaSettingUpgrader` and `EnigmaSettingValidator`. |
| `Conundrum.Caesar.Test.Unit` | `Tests/Conundrum.Caesar.Test.Unit/` | Tests for the Caesar machine, its vectors, presets and the validator. |
| `Conundrum.Vigenere.Test.Unit` | `Tests/Conundrum.Vigenere.Test.Unit/` | Tests for the Vigenère machine, its published vectors, the variants and the validator. |
| `Conundrum.Enigma.Test.Unit` | `Tests/Conundrum.Enigma.Test.Unit/` | Tests for the Enigma machine, its parts, settings round trips and the validator. |
| `Conundrum.Core.Tests.Integration` | `Tests/Conundrum.Core.Tests.Integration/` | Cross-project tests: settings → JSON → machine → encode/decode, mid-message resume, and the `Type` discriminator across ciphers. |

> The persisted type strings are `"Enigma"`, `"Caesar"` and `"Vigenere"`, the
> last with no accent.

`36-TheEnigmaMachine.pdf` in the repository root is background reading on how
the historical machine works.

## Architecture

### Dependency layering

```
Conundrum.Model   (no dependencies)
      ▲
Conundrum.Crypto  (-> Model)
      ▲
      ├── Conundrum.Caesar    (-> Crypto, Model)
      ├── Conundrum.Vigenere  (-> Crypto, Model)
      └── Conundrum.Enigma    (-> Crypto, Model)
```

Dependencies point inward toward `Model`. The cipher projects never reference
each other; they share only the `Crypto` contract.

### The cipher contract

Every machine derives from `CipherBase` and implements `ICipherMachine`
(namespace `Conundrum.Crypto`):

| Member | Behaviour |
| --- | --- |
| `char Encode(char input)` | Encodes one character and advances the machine (rotation is a side effect). Characters in `ByPassCharacters` are returned unchanged without rotating. Any other character outside the machine's alphabet throws `ArgumentException`. |
| `void Reset()` | Returns every rotor to its starting position. |
| `ICipherSetting GetSettings()` | Captures the current configuration, including current rotor positions, as a settings model. |
| `Dictionary<string, char> GetPositions()` | The current position of each rotor. |
| `List<char> ByPassCharacters` | Characters to pass through untouched, such as spaces and punctuation. |

Machines are stateful. To encode a new message from the start, call `Reset()`
or build a fresh machine.

### The Enigma machine

The engine is historically accurate. Every model in the catalog reproduces
authentic wartime messages and established simulators' output; the test vectors
are in `Tests/Conundrum.Enigma.Test.Unit/HistoricalVectorTests.cs` and their
sources in the app repo's `docs/ui/enigma-models-reference.md`.

`EnigmaMachine` is assembled from parts and has no model-specific code. Each way
the models differ is a part behind a small interface:

| Part | Interface | Variants |
| --- | --- | --- |
| Entry wheel | `IEntryWheel` | alphabetical (I, M3, M4), keyboard order (commercial, Railway, G), Tirpitz (T) |
| Stepping | `IStepper` | `LeverStepper` with the middle-rotor double step; `CogWheelStepper` (Zählwerk G: odometer, drives the reflector) |
| Reflector | `IReflector` | fixed; settable with ring and position; driven (G); rewirable UKW-D (`UkwD` converts key-sheet pairs) |
| Plugboard | `IPlugboard` | `PlugBoard` (reciprocal cables, or none); `UhrPlugboard` (the 40-position Enigma-Uhr) |

`EnigmaCatalog` lists the models (`EnigmaModels`: `EnigmaI`, `M3`, `M4`, `D`,
`K`, `SwissK`, `Railway`, `RailwayBP`, `G31`, `G312`, `G260`, `T`) with their
rotor boxes, reflectors and which variant of each part they use. Each model
also has a `Group` and a `Note` for a list to show, and `EnigmaCatalog.About`
describes the machine, as `CaesarCatalog.About` and `VigenereCatalog.About`
describe theirs. A setting whose `Model` is `Custom` carries its own wirings
instead.

Each key press:

1. **Steps** the wheels before the signal passes. A rotor is *at its turnover*
   while one of its turnover letters (`RotorSetting.Notches`) shows in the
   window; the next key press then also steps the rotor to its left. With lever
   stepping a middle rotor at its turnover steps again together with the left
   rotor (ADU → ADV → AEW → BFX). The M4's Greek wheel never steps.
2. Passes the signal: plugboard → entry wheel → rotors right to left →
   reflector → rotors left to right → entry wheel → plugboard. Each rotor and
   settable reflector applies offset `position − ring` on entry *and* exit.

`EncodeTraced(char)` returns the same result as `Encode` plus what stepped (with
a double-step flag), the window letters after the key press, and the letter
after every stage of the signal path, for the UI's signal-path panel.

The reflector pairs letters with each other, so the machine is **reciprocal**: to
decode, feed the ciphertext through an identically configured machine that has
been reset to the same starting positions.

`Rotors` run **left to right** (slow to fast; on the M4 the Greek wheel first).
`GetPositions()` keys each rotor as `"{index}:{name}"`, indexed left to right,
such as `"0:I"`, so rotors that share a name stay distinct; a settable reflector
adds `"Reflector:{name}"`.

**Legacy settings.** A setting with no `Model` was written by the old,
simplified engine and stores its rotors right to left. `EnigmaSettingUpgrader`
turns it into a `Custom` setting with the rotors left to right, and
`new EnigmaMachine(setting)` does this automatically. Its ciphertext can differ
from what the old engine produced, because the old engine had no double step,
ignored ring settings, applied the rotor offset only on entry, and carried when
a rotor *arrived* at a notch letter.

### The Caesar machine

`CaesarMachine` is a rotating substitution. Its key is a string of letters (the
alphabet is `A` up to the key's length). Each `Encode` moves the position on by
the machine's step and returns `key[(input + position) % length]`.

The **step** is 0 to 25. With 0 the shift stays at the starting position, which
gives the classic Caesar (start `D`), ROT13, Atbash, affine and keyword ciphers.
With 1, the default, the shift grows by one with every letter.

Unlike Enigma, it is **not** reciprocal: putting ciphertext back through
`Encode` does not recover the plaintext. `Decode` does: it steps the position the
same way and inverts the substitution, so it needs the starting position the
message was encoded from. `Decode` is on `CaesarMachine`, not `ICipherMachine`,
because a reciprocal machine has no separate direction. `GetPositions()` returns
a single entry keyed `"Caesar"`.

With the plain alphabet, start `Z` and step 1, the first shift is 0 and the
machine is the Trithemius cipher. It is one of the presets in
`CaesarCatalog.Presets`. `CaesarCatalog.Multipliers` has the twelve affine
alphabets.

### The Vigenère machine

`VigenereMachine` changes each letter of the message with one letter of a key.
In the basic cipher a key letter is a shift (`A` is 0, `B` is 1), so `LEMON`
shifts by 11, 4, 12, 14 and 13, and then starts again: `ATTACKATDAWN` becomes
`LXFOPVEFRNHR`.

The seven variants are entries in `VigenereCatalog`. Each names two parts and says
whether it has a mixed alphabet, and the machine has no code for any one variant:

| Variant | Letter rule (`ILetterRule`) | Key rule (`IKeyRule`) | Key | Alphabet | Reciprocal |
| --- | --- | --- | --- | --- | --- |
| `Vigenere` | letter + key | repeat | A–Z | A–Z | no |
| `Gronsfeld` | letter + key | repeat | 0–9 | A–Z | no |
| `Beaufort` | key − letter | repeat | A–Z | A–Z | yes |
| `VariantBeaufort` | letter − key | repeat | A–Z | A–Z | no |
| `Autokey` | letter + key | continue with the message | A–Z | A–Z | no |
| `Porta` | swap halves | repeat | A–Z | A–Z | yes |
| `QuagmireIII` | letter + key | repeat | A–Z | the setting's own | no |

**Porta** has 13 alphabets, each shared by two key letters (`A` and `B`, `C` and
`D`, and so on). Each turns a letter of `A`–`M` into one of `N`–`Z` and back, so
the same steps encode and decode. With the key `PORTA`,
`ENCIPHERMENTISRECIPROCAL` becomes `YGXRCOYJVRGMQJEYWQGEHWVU`.

**Quagmire III** is a Vigenère that counts along the setting's `Alphabet` instead
of `A`–`Z`: the letter, the key letter and the result are all places in it. The
first panel of the Kryptos sculpture is one, with the alphabet
`KRYPTOSABCDEFGHIJLMNQUVWXZ` and the key `PALIMPSEST`. A key letter shifts by
its place in the alphabet, so the alphabet's first letter shifts by nothing. The
American Cryptogram Association lets the key sit under any letter of the
plaintext alphabet; here it is always under the first.

The state is `UpcomingKey`: the key letters still to come, as many as the key
has. Each letter of the message takes the first one. The repeat rule then puts it
back at the end; the Autokey rule adds the plaintext letter instead. To carry on
mid-message, build a machine whose `Key` is the upcoming key.

`Decode` is the inverse of `Encode` from the same place in the key. `GetSettings()`
returns the key the machine was given, not the upcoming one, and `GetPositions()`
returns the next key letter under `"Vigenere"`.

### Settings and validation

The `Conundrum.Model` types are plain `[Serializable]` classes with get/set
properties. They round-trip through System.Text.Json and through BSON without
custom converters.

| Type | Contents |
| --- | --- |
| `ICipherSetting` / `CipherSetting` | `Id` (`string?`), `Name`, `Type`, `Date` (`DateOnly`), `Summary`. Collection `"Ciphers"`. |
| `EnigmaMachineSetting` | `Type = "Enigma"`, `Model` (catalog id, `"Custom"`, or `null` for legacy), `Rotors` (left to right), `Reflector`, `Plugboard`, `Uhr`, `BypassCharacters`. |
| `CaesarMachineSetting` | `Type = "Caesar"`, `Map` (the key), `StartingPosition`, `Step` (1 when a stored setting has none), `BypassCharacters`. |
| `VigenereMachineSetting` | `Type = "Vigenere"`, `Variant` (catalog id), `Key`, `Alphabet` (26 letters for a variant with a mixed alphabet, otherwise `null`), `BypassCharacters`. |
| `RotorSetting` | `Name`, `Map`, `Notches` (turnover letters), `StartingPosition`, `Position` (`int?`), `RingSetting` (0 = ring A). For a catalog model, `Map` and `Notches` may be empty: the catalog supplies them. |
| `ReflectorSetting` | `Name`, `Map`; for a settable reflector `StartingPosition`, `RingSetting`, `Position` (`int?`); for UKW-D the twelve key-sheet `Pairs`. |
| `UhrSetting` | `Position` (0–39). The plugboard's ten pairs, in order, are the Uhr cabling. |
| `PlugBoardSetting` | `Pairs`: two-letter strings such as `["AB", "CD"]`, each swapped both ways. Helpers: `Add`, `ContainsKey`, `ToMap()`, indexer. |
| `Rotor`, `User` | Stand-alone documents (collections `"Rotors"`, `"Users"`). |
| `IContainerCollection` | Exposes `CollectionName`, the document collection a model belongs to. |

`RotorSetting.Position` is `null` for "start at `StartingPosition`". A value
(0–25) resumes a saved mid-message state.

Machines can be rebuilt from their settings (`new EnigmaMachine(setting)`,
`new CaesarMachine(setting)`,
`new VigenereMachine(setting)`). This gives a full round trip: build, then
`GetSettings()`, then persist, reload and rebuild. `GetSettings()` carries `Id`,
`Date`, `Summary`, `OwnerUserId` and `Revision` over from the setting the machine
was built from, so the result can be saved as an update.

**Validate before you build** from untrusted input:
`EnigmaSettingValidator.Validate(setting)` returns a list of readable errors,
which is empty when the setting is valid. It checks:

- the type and name;
- for a catalog model: the right number of rotors (plus the M4's Greek wheel)
  from the model's rotor box with none repeated, a reflector the model takes,
  maps and turnovers that match the catalog if given, a reflector position
  only where it is settable, valid UKW-D pairs, a plugboard only where the
  model has one, and an Enigma-Uhr only on the Enigma I, with exactly ten pairs;
- for a custom or legacy setting: that every rotor and reflector map is a
  permutation of `A`–`Z` and the reflector pairs letters with none on itself;
- position, ring-setting and notch ranges;
- that plugboard pairs don't overlap, with at most 13.

`new EnigmaMachine(setting)` runs the same machine checks (everything but the
name) and throws `ArgumentException` with the errors.

`CaesarSettingValidator.Validate(setting)` does the same for Caesar settings. It
checks the type and name, that the map is a permutation of `A`–`Z`, that the
starting position is a letter `A`–`Z`, that the step is 0 to 25, and that no
bypass character is a letter `A`–`Z` (a bypassed letter would look like an encoded one, so the message could
not be decoded). `new CaesarMachine(setting)` throws on the same errors, again
except for the name.

`VigenereSettingValidator.Validate(setting)` checks the type and name, that the
variant is in the catalog, that the key has 1 to 40 characters and only those the
variant takes (letters, or digits for a Gronsfeld), that a variant with a mixed
alphabet has every letter once in its `Alphabet` and any other variant has no
alphabet, and the same rule for bypass characters. `new VigenereMachine(setting)` throws on the same errors, except for
the name.

### Persistence

Core stays storage-agnostic. Ids are plain strings, and there are no MongoDB or
Newtonsoft references. The server maps the models to MongoDB in its
`Persistence/MongoMappings.cs` (`BsonClassMap`, with `Type` as the
discriminator).

## Building and testing

From the `Conundrum.Core` directory:

```bash
dotnet build Conundrum.Core.sln
dotnet test  Conundrum.Core.sln
```

Tests use **xUnit**. The Enigma test project reaches `internal` members of
`Rotor` through `[assembly: InternalsVisibleTo("Conundrum.Enigma.Test.Unit")]`
in `Conundrum.Enigma/AssemblyInfo.cs`.

GitHub Actions (`.github/workflows/ci.yml`) lints and builds the solution and
runs the unit and integration test projects as separate jobs on every push and
pull request to `main` or `dev`. To lint locally, run
`dotnet format Conundrum.Core.sln --verify-no-changes`; leave the flag out to
fix what it finds. Test results (TRX + coverage) are uploaded as
artifacts. The **CI passed** job is the status check required to merge into
`main`; the branch rulesets live in [`.github/rulesets/`](.github/rulesets/).

## Usage

> `Conundrum.Enigma.Rotor` (the engine part) and `Conundrum.Model.Rotor` (a
> stored rotor document) share a name. If a file imports both namespaces, alias
> one: `using Rotor = Conundrum.Enigma.Rotor;`.

### Build a machine from components

```csharp
using Conundrum.Enigma;

// Rotors left to right: the last one is the fast rotor.
var rotors = new List<Rotor>
{
    new Rotor("EKMFLGDQVZNTOWYHXUSPAIBRCJ", "Q", startingPosition: 'A', name: "I"),
    new Rotor("AJDKSIRUXBLHWTMCQGZNPYFVOE", "E", startingPosition: 'A', name: "II"),
    new Rotor("BDFHJLCPRTXVZNYEIWGAKMUSQO", "V", startingPosition: 'A', name: "III"),
};
var reflector = new Reflector("YRUHQSLDPXNGOKMIEBFZCWVJAT", "B");
var plugboard = new PlugBoard(new Dictionary<char, char> { { 'A', 'B' } });

var machine = new EnigmaMachine(rotors, reflector, plugboard, byPassCharacters: new List<char> { ' ' });

string cipher = new string("HELLO WORLD".Select(machine.Encode).ToArray());
machine.Reset();
string plain = new string(cipher.Select(machine.Encode).ToArray());   // "HELLO WORLD"
```

### Build a machine from a setting

```csharp
using Conundrum.Enigma;
using Conundrum.Enigma.Catalog;
using Conundrum.Model;

// Operation Barbarossa, 7 July 1941: Enigma I, UKW B, rotors II-IV-V, rings 02 21 12.
var setting = new EnigmaMachineSetting
{
    Name = "Barbarossa",
    Model = EnigmaModels.EnigmaI,
    Rotors =
    {
        new RotorSetting { Name = "II", RingSetting = 1, StartingPosition = 'B' },
        new RotorSetting { Name = "IV", RingSetting = 20, StartingPosition = 'L' },
        new RotorSetting { Name = "V", RingSetting = 11, StartingPosition = 'A' },
    },
    Reflector = new ReflectorSetting { Name = "B" },
    Plugboard = new PlugBoardSetting { Pairs = { "AV", "BS", "CG", "DL", "FU", "HZ", "IN", "KM", "OW", "RX" } },
    BypassCharacters = { ' ' },
};

var errors = EnigmaSettingValidator.Validate(setting);
if (errors.Count > 0)
{
    throw new ArgumentException(string.Join(" ", errors));
}

var machine = new EnigmaMachine(setting);
var step = machine.EncodeTraced('E');                       // step.Output == 'A', step.Positions == "BLB"
var saved = (EnigmaMachineSetting)machine.GetSettings();   // persistable, including current positions
```
