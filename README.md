# Conundrum.Core

The cipher engine for **Conundrum**, a cipher-machine simulator. It provides .NET
implementations of classic encryption devices (a rotating Caesar cipher and a
simplified Enigma machine) behind a common `ICipherMachine` contract. It also
holds the storage-agnostic settings models used to persist and transfer machine
configurations.

The ASP.NET Core back end (`conundrum-ui-angular.Server`) uses this library to
serve the Angular front end. Core has no dependency on the web layer, has no
NuGet dependencies of its own, and can be referenced by any .NET 8 host.

> This is its own git repository. In the Conundrum workspace it is checked out
> at `Conundrum.Core/`, next to the server, which references these projects by
> relative path (`..\Conundrum.Core\...`).

## Solution layout

`Conundrum.Core.sln` has four class libraries and two xUnit test projects. All
target **.NET 8** with `ImplicitUsings` and `Nullable` enabled.

| Project | Folder | Purpose |
| --- | --- | --- |
| `Conundrum.Model` | `Conundrum.Model/` | Settings models and persistence interfaces. Base layer: no internal or package dependencies. |
| `Conundrum.Crypto` | `Conundrum.Crypto/` | The `ICipherMachine` contract and the `CipherBase` base class. |
| `Conundrum.Ceasar` | `Conundrum.Ceasar/` | `CeasarMachine`, a rotating Caesar-shift cipher. |
| `Conundrum.Enigma` | `Conundrum.Enyigma/` | `EnigmaMachine`, its parts (`Rotor`, `Reflector`, `PlugBoard`) and `EnigmaSettingValidator`. |
| `Conundrum.Ceasar.Test.Unit` | `Tests/Conundrum.Ceasar.Test.Unit/` | Tests for the Caesar machine. |
| `Conundrum.Enigma.Test.Unit` | `Tests/Conundrum.Enyigma.Tests.Unit/` | Tests for the Enigma machine, its parts, settings round trips and the validator. |
| `Conundrum.Core.Tests.Integration` | `Tests/Conundrum.Core.Tests.Integration/` | Cross-project tests: settings → JSON → machine → encode/decode, mid-message resume, and the `Type` discriminator across ciphers. |

> **Spelling:** the Enigma project's folder is `Conundrum.Enyigma`, but the
> project, assembly and namespace are `Conundrum.Enigma`. The Caesar project is
> spelled `Ceasar` throughout (folder, project, namespace, classes), while its
> persisted type string is `"Caesar"`.

`36-TheEnigmaMachine.pdf` in the repository root is background reading on how
the historical machine works.

## Architecture

### Dependency layering

```
Conundrum.Model   (no dependencies)
      ▲
Conundrum.Crypto  (-> Model)
      ▲
      ├── Conundrum.Ceasar  (-> Crypto, Model)
      └── Conundrum.Enigma  (-> Crypto, Model)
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

`EnigmaMachine.Encode` accepts `A`–`Z` and bypass characters. Each letter goes
through:

1. **Rotate** the rotor stack. `rotors[0]` steps on every key press. When a
   rotor steps onto one of its notch letters, the next rotor steps too.
2. **Plugboard** swap (`PlugBoard.Map`).
3. **Forward** pass through the rotors, `rotors[0]` first.
4. **Reflector** (`Reflector.Reflect`).
5. **Backward** pass through the rotors in reverse order.
6. **Plugboard** swap again.

The reflector pairs letters with each other, so the machine is **reciprocal**: to
decode, feed the ciphertext through an identically configured machine that has
been reset to the same starting positions.

This is a simplified Enigma model, so its output does not match a historical
machine with the same settings. In particular:

- `RingSetting` is stored and validated, but the engine ignores it
  (`Rotor.GetSettings()` always emits `0`).
- There is no double-stepping, and a rotor carries when it *arrives* at a notch
  letter.
- The rotor offset is applied only on the way into each rotor.

`GetPositions()` keys each rotor as `"{index}:{name}"`, such as `"0:I"`, so
rotors that share a name stay distinct.

### The Caesar machine

`CeasarMachine` is a rotating substitution. Its key is a string of letters (the
alphabet is `A` up to the key's length). Each `Encode` steps the position by one
and returns `key[(input + position) % length]`.

Unlike Enigma, it is **not** reciprocal: putting ciphertext back through the
machine does not recover the plaintext, and Core has no decode operation for it
yet. `GetPositions()` returns a single entry keyed `"Ceasar"`.

### Settings and validation

The `Conundrum.Model` types are plain `[Serializable]` classes with get/set
properties. They round-trip through System.Text.Json and through BSON without
custom converters.

| Type | Contents |
| --- | --- |
| `ICipherSetting` / `CipherSetting` | `Id` (`string?`), `Name`, `Type`, `Date` (`DateOnly`), `Summary`. Collection `"Ciphers"`. |
| `EnigmaMachineSetting` | `Type = "Enigma"`, `Rotors`, `Reflector`, `Plugboard`, `BypassCharacters`. |
| `CeasarMachineSetting` | `Type = "Caesar"`, `Map` (the key), `StartingPosition`. |
| `RotorSetting` | `Name`, `Map`, `Notches`, `StartingPosition`, `Position` (`int?`), `RingSetting`. |
| `ReflectorSetting` | `Name`, `Map`. |
| `PlugBoardSetting` | `Pairs`: two-letter strings such as `["AB", "CD"]`, each swapped both ways. Helpers: `Add`, `ContainsKey`, `ToMap()`, indexer. |
| `Rotor`, `User` | Stand-alone documents (collections `"Rotors"`, `"Users"`). |
| `IContainerCollection` | Exposes `CollectionName`, the document collection a model belongs to. |

`RotorSetting.Position` is `null` for "start at `StartingPosition`". A value
(0–25) resumes a saved mid-message state.

Machines can be rebuilt from their settings (`new EnigmaMachine(setting)`,
`new CeasarMachine(setting)`). This gives a full round trip: build, then
`GetSettings()`, then persist, reload and rebuild. `EnigmaMachine.GetSettings()`
carries `Id`, `Date` and `Summary` over from the setting it was built from, so
the result can be saved as an update.

**Validate before you build** from untrusted input:
`EnigmaSettingValidator.Validate(setting)` returns a list of readable errors,
which is empty when the setting is valid. It checks:

- the type and name;
- that every rotor and reflector map is a permutation of `A`–`Z`;
- that the reflector pairs letters with no letter mapped to itself;
- position, ring-setting and notch ranges;
- that plugboard pairs don't overlap.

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
in `Conundrum.Enyigma/AssemblyInfo.cs`.

GitHub Actions (`.github/workflows/ci.yml`) builds the solution and runs the
unit and integration test projects as separate jobs on every push and pull
request to `main` or `dev`. Test results (TRX + coverage) are uploaded as
artifacts. The **CI passed** job is the status check required to merge into
`main`; the branch rulesets live in [`.github/rulesets/`](.github/rulesets/).

## Usage

> `Conundrum.Enigma.Rotor` (the engine part) and `Conundrum.Model.Rotor` (a
> stored rotor document) share a name. If a file imports both namespaces, alias
> one: `using Rotor = Conundrum.Enigma.Rotor;`.

### Build a machine from components

```csharp
using Conundrum.Enigma;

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
using Conundrum.Model;

var setting = new EnigmaMachineSetting
{
    Name = "Example",
    Rotors = { new RotorSetting { Name = "I", Map = "EKMFLGDQVZNTOWYHXUSPAIBRCJ", Notches = "Q" } },
    Reflector = new ReflectorSetting { Name = "B", Map = "YRUHQSLDPXNGOKMIEBFZCWVJAT" },
    Plugboard = new PlugBoardSetting { Pairs = { "AB", "CD" } },
    BypassCharacters = { ' ' },
};

var errors = EnigmaSettingValidator.Validate(setting);
if (errors.Count > 0)
{
    throw new ArgumentException(string.Join(" ", errors));
}

var machine = new EnigmaMachine(setting);
var saved = (EnigmaMachineSetting)machine.GetSettings();   // persistable, including current positions
```
