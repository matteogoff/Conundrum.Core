# CLAUDE.md — Conundrum.Core

Guidance for working in the `Conundrum.Core` solution. [README.md](README.md)
covers the architecture and engine behaviour. This file covers conventions,
pitfalls, and how to add code without breaking the layering.

## What this is

`Conundrum.Core` is the cipher engine for the Conundrum simulator: classic
cipher machines (Caesar, Enigma) behind a shared `ICipherMachine` contract,
plus storage-agnostic `Conundrum.Model` settings used for persistence and API
transfer. `conundrum-ui-angular.Server` consumes it; Core must never depend on
the web layer.

**This is a separate git repo** nested in the Conundrum workspace (not a
submodule). Commit Core changes here, not in the parent repo. The server
references these projects by relative path (`..\Conundrum.Core\...`), so a
change to a public API here can break the server build. Check its callers
before renaming or changing signatures:

- `Factory/EnigmaMachineFactory.cs`: the `OneRotor` and `ThreeRotor` presets.
- `Models/CipherSettingMapper.cs`: calls `EnigmaSettingValidator`.
- `Persistence/MongoMappings.cs`: the BSON class maps for every model type.

## Project map

- **`Conundrum.Model/`** (`Conundrum.Model`): settings models. Base layer with
  no internal dependencies and **no package references**, so it stays
  storage-agnostic. Ids are `string?`; the server maps them to MongoDB
  `ObjectId`s with `BsonClassMap`. Don't add Mongo or Newtonsoft attributes
  here. BCL attributes such as `System.Text.Json.Serialization.JsonIgnore` are
  fine.
- **`Conundrum.Crypto/`** (`Conundrum.Crypto`): `ICipherMachine` and
  `CipherBase`. References `Model`.
- **`Conundrum.Caesar/`** (`Conundrum.Caesar`): `CaesarMachine` and
  `CaesarSettingValidator`. References `Crypto` and `Model`.
- **`Conundrum.Enyigma/`** (`Conundrum.Enigma`): `EnigmaMachine` and its
  parts (`EntryWheel`, `Rotor`, `Reflector`, `PlugBoard`, `UhrPlugboard`,
  `UkwD`, `LeverStepper`/`CogWheelStepper`), the model catalog in `Catalog/`
  (namespace `Conundrum.Enigma.Catalog`), `EnigmaSettingUpgrader` and
  `EnigmaSettingValidator`. References `Crypto` and `Model`.
- **`Tests/`**: one xUnit unit-test project per cipher, plus
  `Conundrum.Core.Tests.Integration` for cross-project flows (Model → JSON →
  machine → encode/decode, the `Type` discriminator, mid-message resume).

## Naming traps

- The Enigma **folder** is `Conundrum.Enyigma` (a typo), but the **project,
  assembly and namespace** are `Conundrum.Enigma`. Use the folder spelling only
  in paths.
- The persisted type string `CaesarMachineSetting.MachineType` is `"Caesar"`.
  It is stored data, so never change it. (The identifiers were spelled
  `Ceasar` until 2026-12; they now match.)
- `Conundrum.Model.Rotor` (a persisted rotor document) and
  `Conundrum.Enigma.Rotor` (the engine part) share a name. In a file that
  imports both namespaces, qualify the type.
- `Conundrum.Crypto.csproj` sets `RootNamespace` to `conundrum_crypto`, but the
  code uses `namespace Conundrum.Crypto`. Files added from an IDE template get
  the wrong namespace, so fix them by hand.

## Layering rules (do not violate)

```
Model  ◄──  Crypto  ◄──  Caesar
                    ◄──  Enigma
```

- Dependencies point inward toward `Model`. `Model` references nothing.
- The cipher projects (`Caesar`, `Enigma`) never reference each other, only
  `Crypto` and `Model`.
- No web, server or storage concerns anywhere in this solution.

## Build & test

From the `Conundrum.Core` directory:

```bash
dotnet build Conundrum.Core.sln
dotnet test  Conundrum.Core.sln
```

- Every project targets **.NET 10** with `ImplicitUsings` and `Nullable` enabled.
  Don't add `using` lines that implicit usings already cover.
- CI: `.github/workflows/ci.yml` runs on every push and PR to `main` or `dev`:
  a `Lint` job (`dotnet format --verify-no-changes` + build with
  `-warnaserror`), a `Build` job for the solution, a matrix `test` job (one leg per test
  project, labelled "Unit tests (…)" / "Integration tests (…)") that uploads
  TRX + coverage artifacts, and a `CI passed` job that fans them in. `CI
  passed` is the only required status check, so add new test projects to the
  matrix, not to the ruleset.
- Branch rules: `main` is PR-only with `CI passed` required and no bypass;
  `dev` only blocks deletion and force-push. The JSON in `.github/rulesets/` is
  the source of truth; see its README to re-apply with `gh api`.
- Default branch is `main` (renamed from `master`). Work on `dev`, PR into
  `main`.
- `Tests/Conundrum.Enyigma.Tests.Unit/scenarios.json` isn't referenced by any
  test, and its plugboard shape (`Key`/`Value`) is out of date. Don't treat it
  as a fixture format.

## Engine behaviour to preserve

- **Machines are stateful.** `Encode` advances the rotors, so every machine
  needs a working `Reset()` that returns it to its starting positions.
- **Bypass characters** return unchanged *without* rotating. Any other
  character outside the alphabet throws `ArgumentException`: for Enigma that's
  anything outside `A`–`Z`; for Caesar, anything outside `A` up to the key's
  length.
- **Enigma is reciprocal.** A reset machine with the same configuration decodes
  its own output. This is the key invariant, and the server's encrypt API
  depends on it. **Caesar is not reciprocal.** It decodes with
  `CaesarMachine.Decode` from the same starting position, never by re-encoding.
- **Historical accuracy is tested.** `HistoricalVectorTests` decrypts
  authentic messages and simulator outputs for every catalog model (sources:
  the app repo's `docs/ui/enigma-models-reference.md` §9). Any change that
  breaks one is a bug in the change, not in the vector.
- **No model-specific code in `EnigmaMachine`.** Model differences live in the
  catalog data and in the parts (`IEntryWheel`, `IStepper`, `IReflector`,
  `IPlugboard`). A new model is a catalog entry, plus a new part only if its
  mechanism is new.
- **Rotor order is left to right** (slow to fast; the M4's Greek wheel first)
  whenever `EnigmaMachineSetting.Model` is set. A setting with no `Model` is
  *legacy*: rotors right to left. `EnigmaSettingUpgrader` converts it to
  `Custom`, and the machine constructor does so automatically. Never write a
  new setting without `Model`.
- **Stepping:** `RotorSetting.Notches` are *turnover* letters (window letters):
  a rotor at one steps its left neighbour on the next key press. The lever
  stepper double-steps the middle rotor; the cog-wheel stepper (Zählwerk G) is
  an odometer that also drives the reflector. Ring settings apply, and the
  offset `position − ring` applies on entry and exit of every wheel.
- **`GetPositions()`** keys: Enigma uses `"{index}:{name}"`, indexed left to
  right, so duplicate rotor names don't collide, plus `"Reflector:{name}"` for
  a settable reflector; Caesar uses `"Caesar"`.
- **`EnigmaMachine.GetSettings()`** carries `Id`, `Date`, `Summary`,
  `OwnerUserId` and `Revision` over from the setting it was built from (so the
  result saves as an update), always emits the current shape (`Model` set,
  rotors left to right), and emits each wheel's *current* `Position`.
  `EnigmaSettingUpgrader` keeps the same identity fields.
- **`CipherSetting.Revision`** is the edit count the server uses for optimistic
  concurrency: it defaults to 1, and the persistence layer bumps it. The engine
  only carries it through.

## Model conventions

- **`[Serializable]`** on every `Conundrum.Model` type.
- Shapes must round-trip through System.Text.Json **and** BSON with no custom
  converters. That means plain get/set properties and standard collections, no
  custom `IEnumerable` types. For example, `PlugBoardSetting` persists only
  `Pairs` (`["AB","CD"]`), and its computed `Count` is `[JsonIgnore]`.
- Every `*MachineSetting` sets `Type` in its constructor from its
  `MachineType` constant (`"Enigma"` or `"Caesar"`). That string is the
  persistence discriminator, and `new EnigmaMachine(setting)` rejects a
  mismatched type.
- `RotorSetting.Position` is nullable: `null` means "start at
  `StartingPosition`"; a value (0–25) resumes a saved mid-message state.
- Persisted documents implement `IContainerCollection` and expose a
  `CollectionName` (`"Ciphers"`, `"Rotors"` or `"Users"`).
- Adding or renaming a model property is a storage change. Update the server's
  `MongoMappings.cs`, its DTOs and `CipherSettingMapper` to match.

## Code conventions

- **XML doc comments** on public types and members. This codebase documents
  heavily, so match it.
- **`Debug.WriteLine`** for trace output in the encode and rotate paths (see
  `Rotor` and `EnigmaMachine`). There is no logging framework, and none should
  be added.
- **Validate untrusted input** with `EnigmaSettingValidator.Validate` or
  `CaesarSettingValidator.Validate` (they return readable errors) before
  constructing a machine. A machine built from a setting runs the same checks,
  except the name, and throws `ArgumentException`.
- `internal` members that tests need are exposed through
  `[assembly: InternalsVisibleTo("Conundrum.Enigma.Test.Unit")]` in
  `Conundrum.Enyigma/AssemblyInfo.cs`.

## How to add code

### A new cipher machine

1. Create a class library next to the others (for example
   `Conundrum.Vigenere/`): .NET 10, implicit usings and nullable enabled, with
   ProjectReferences to `Conundrum.Crypto` and `Conundrum.Model` only.
2. Derive the machine from `CipherBase` and implement `ICipherMachine`
   (`Encode`, `Reset`, `GetSettings`, `GetPositions`). Honour
   `ByPassCharacters`, and throw `ArgumentException` for other characters
   outside the alphabet.
3. In `Conundrum.Model`, add a `[Serializable]` `*MachineSetting : CipherSetting`
   with a `MachineType` constant that its constructor assigns to `Type`. Give
   the machine a constructor that rebuilds it from that setting, and keep the
   build → `GetSettings()` → persist → reload round trip intact.
4. If the setting comes from users, add a validator that returns readable
   errors, like `EnigmaSettingValidator`.
5. Add the project to the solution:
   `dotnet sln Conundrum.Core.sln add <path>`.
6. Add a `Tests/<Name>.Test.Unit/` xUnit project (copy an existing test
   `.csproj`) and add it to the solution.
7. To expose the machine through the API, make these server changes:
   - Reference the project in `conundrum-ui-angular.Server.csproj`.
   - Register a BSON class map with its discriminator in `MongoMappings.cs`.
   - Extend the DTO, the mapper and the factory.

### A new Enigma model

1. Add an `EnigmaModels` id and an `EnigmaModelDefinition` to
   `Catalog/EnigmaCatalog.cs`, with wirings checked against two sources.
2. If its mechanism is new (another stepping rule, entry wheel or reflector
   behaviour), add a part implementing the matching interface instead of
   branching in `EnigmaMachine`.
3. Add its vectors to `HistoricalVectorTests`; `EveryModel_DecodesItsOwnOutput`
   and `Catalog_EveryWiringIsValid` pick it up automatically.

### A new Enigma component or setting

- Put the component (a rotor, reflector or plugboard variant) in
  `Conundrum.Enyigma/`. Give it a constructor that takes its `Conundrum.Model`
  setting and a `GetSettings()` that returns one.
- Add any new persisted shape to `Conundrum.Model` as a `[Serializable]` class
  that follows the round-trip rules above. Add validation rules for it to
  `EnigmaSettingValidator`.

### Tests

- xUnit `[Fact]`/`[Theory]`, with `// Arrange`, `// Act` and `// Assert`
  comment markers, matching the existing tests.
- Cover these for Enigma:
  - encode/decode symmetry with a reset machine;
  - rotor turnover at notches;
  - the settings round trip (build → `GetSettings()` → serialize → rebuild
    gives the same output);
  - validator errors for each rule.
- For Caesar, cover the fixed vectors in both directions (`CaesarVectorTests`),
  encode → `Decode` from the same start, `Reset()`, the settings round trip, and
  validator errors for each rule. Take expected texts from an independent
  implementation, not from the machine's own output.
