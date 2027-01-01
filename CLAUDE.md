# CLAUDE.md — Conundrum.Core

Guidance for working in the `Conundrum.Core` solution. [README.md](README.md)
covers the architecture and engine behaviour. This file covers the rules,
conventions, pitfalls, and how to add code without breaking the layering.

## What this is

`Conundrum.Core` is the cipher engine for the Conundrum simulator: classic
cipher machines (Enigma, Caesar, Vigenère) behind a shared `ICipherMachine` contract,
plus storage-agnostic `Conundrum.Model` settings used for persistence and API
transfer. `conundrum-ui-angular.Server` consumes it; Core must never depend on
the web layer.

**This is a separate git repo** nested in the Conundrum workspace (not a
submodule). Commit Core changes here, not in the parent repo. The server
references these projects by relative path (`..\Conundrum.Core\...`), so a
change to a public API here can break the server build (C-14). Its callers:

- `Ciphers/Enigma/`, `Ciphers/Caesar/` and `Ciphers/Vigenere/`: the setting
  mappers call the validators and `EnigmaSettingUpgrader`; the keys handlers
  build the machines and run them (`EncodeTraced`, `Encode`, `Decode`,
  `UpcomingKey`).
- `Models/EnigmaCatalogDto.cs`, `Models/CaesarCatalogDto.cs` and
  `Models/VigenereCatalogDto.cs`: read `EnigmaCatalog`, `CaesarCatalog` and
  `VigenereCatalog`.
- `Factory/EnigmaMachineFactory.cs`: the `OneRotor` and `ThreeRotor` presets.
- `Controllers/EncryptController.cs`: builds an `EnigmaMachine` itself.
- `Persistence/MongoMappings.cs`: the BSON class maps for every model type.
- `Ciphers/<Type>/<Type>ServiceCollectionExtensions.cs`: each catalog's
  `About.Summary`, for the type list.
- `Ciphers/<Type>/<Type>StarterSettings.cs`: `CaesarCatalog.Presets`,
  `VigenereCatalog.Variants` and `EnigmaSettingUpgrader.IsLegacy`.

## Project map

- **`Conundrum.Model/`** (`Conundrum.Model`): settings models. Base layer with
  no internal dependencies and **no package references**, so it stays
  storage-agnostic. Ids are `string?`; the server maps them to MongoDB
  `ObjectId`s with `BsonClassMap`. Don't add Mongo or Newtonsoft attributes
  here. BCL attributes such as `System.Text.Json.Serialization.JsonIgnore` are
  fine.
- **`Conundrum.Crypto/`** (`Conundrum.Crypto`): `ICipherMachine`,
  `CipherBase`, and `Alphabet`: the A–Z checks and conversions every cipher
  shares. Also `CipherAbout`, the sentence and the paragraph that each
  catalog's `About` tells a reader (D-11). References `Model`.
- **`Conundrum.Caesar/`** (`Conundrum.Caesar`): `CaesarMachine`,
  `CaesarSettingValidator` and `CaesarCatalog` (the presets and the affine
  alphabets). References `Crypto` and `Model`.
- **`Conundrum.Vigenere/`** (`Conundrum.Vigenere`): `VigenereMachine`, its parts
  (`LetterRules`, `KeyRules`), `VigenereCatalog` (the variants) and
  `VigenereSettingValidator`. References `Crypto` and `Model`.
- **`Conundrum.Enigma/`** (`Conundrum.Enigma`): `EnigmaMachine` and its
  parts (`EntryWheel`, `Rotor`, `Reflector`, `PlugBoard`, `UhrPlugboard`,
  `UkwD`, `LeverStepper`/`CogWheelStepper`), the model catalog in `Catalog/`
  (namespace `Conundrum.Enigma.Catalog`), `EnigmaSettingUpgrader` and
  `EnigmaSettingValidator`. References `Crypto` and `Model`.
- **`Tests/`**: one xUnit unit-test project per cipher (`*.Test.Unit`), plus
  `Conundrum.Core.Tests.Integration` for cross-project flows (Model → JSON →
  machine → encode/decode, the `Type` discriminator, mid-message resume).

## Architecture rules

The cross-layer rules `X-1` to `X-10` are in the workspace's root `CLAUDE.md`.
These add to them. The ids are stable: cite them, add new ones at the end, and
never renumber. `D-n` is a decision in the app repo's
`docs/architecture/decisions.md`.

```
Model  ◄──  Crypto  ◄──  Caesar
                    ◄──  Vigenere
                    ◄──  Enigma
```

- **C-1 Inward layering.** Dependencies point toward `Model`, which references
  nothing and has no packages. The cipher projects reference only `Crypto` and
  `Model`, never each other. *Violation:* a `ProjectReference` between `Caesar`
  and `Enigma`; any `PackageReference` in `Conundrum.Model`; a helper copied
  from one cipher project to another instead of moved to `Crypto`.
- **C-2 No infrastructure.** No web, server, storage, DI or logging framework,
  and no I/O. Trace with `Debug.WriteLine`. *Violation:* an `ILogger`, a file
  or network call, or static mutable state in an engine project.
- **C-3 One machine contract.** Every machine derives from `CipherBase` and
  implements `ICipherMachine`. Bypass characters pass through without stepping;
  any other character outside the alphabet throws `ArgumentException`.
  *Violation:* a machine that silently drops or passes unknown characters; a
  `Reset()` that doesn't restore the start positions.
- **C-4 A setting is the machine, serialised.** Every machine has a constructor
  from its `*MachineSetting`, and a `GetSettings()` that survives build →
  serialise → rebuild with the same output and carries `Id`, `Date`, `Summary`,
  `OwnerUserId` and `Revision` over from the setting it was built from.
  *Violation:* a machine field that `GetSettings()` doesn't emit; identity
  fields dropped by a machine or an upgrader.
- **C-5 Type discriminator.** Each `*MachineSetting` sets `Type` from its
  `MachineType` constant, and its machine rejects a mismatched type. The string
  is stored data (X-8). *Violation:* a setting constructor that leaves `Type`
  unset; a changed constant.
- **C-6 Models are data.** An Enigma model is an `EnigmaCatalog` entry.
  `EnigmaMachine` has no model-specific code. *Violation:* `if (model == …)`
  or a model name anywhere in `EnigmaMachine`.
- **C-7 Parts behind interfaces.** Model differences live in the parts
  (`IEntryWheel`, `IStepper`, `IReflector`, `IPlugboard`). A new mechanism is a
  new part. *Violation:* a flag or branch inside an existing part to serve one
  model.
- **C-8 Upgrade old shapes, write only the current one.** A setting with no
  `Model` is legacy, and `EnigmaSettingUpgrader` converts it. *Violation:* code
  that writes a setting without `Model`, or reads rotor order without going
  through the upgrader.
- **C-9 Validate, then construct.** Each type has a validator whose public
  `Validate` returns readable errors. Its internal `ValidateMachine` is reused
  by the machine constructor, which throws one `ArgumentException`.
  *Violation:* a validator rule with no test; a constructor that accepts what
  the validator refuses.
- **C-10 Plain round-trip models.** `[Serializable]`, get/set properties,
  standard collections and string ids, so every shape round-trips through
  System.Text.Json and BSON with no custom converter. *Violation:* a custom
  collection type or a converter attribute in `Conundrum.Model`.
- **C-11 Accuracy is a test, not an opinion.** `HistoricalVectorTests` decrypts
  authentic messages and simulator outputs for every catalog model (sources:
  the app repo's `docs/ui/enigma-models-reference.md` §9). A change that breaks
  one is a bug in the change. *Violation:* a vector edited to match new output;
  an expected value produced by the machine under test.
- **C-12 Reciprocity is declared.** Enigma decodes its own output after
  `Reset()`, and the server's encrypt API depends on it. Caesar is not
  reciprocal: it decodes with `CaesarMachine.Decode` from the same starting
  position. *Violation:* Caesar decoded by re-encoding; a new cipher that
  doesn't say which it is.
- **C-13 Reference data lives here** (D-2). A type's wirings, alphabets and
  presets are catalog data in its Core project: sealed records with
  string-constant ids, and parts chosen by enum through stateless singletons
  (`Steppers.For`). `Custom` is deliberately not a catalog entry. *Violation:*
  a wiring or preset defined in the server or client.
- **C-14 The public surface is a contract.** The server calls the machines,
  `EncodeTraced` and its records, the validators, the catalog and the upgrader.
  *Violation:* a breaking change to one of them with no server change planned
  in the same piece of work.
- **C-15 Parts don't change after construction.** Wirings sit in `readonly`
  fields; positions are the only state that changes while a machine runs; and
  `GetSettings()` returns copies. *Violation:* a new public setter or mutator
  on a part; a returned collection that aliases a machine's own.

### Documented exceptions

- `PlugBoard` keeps a public `Add`, so it can change after construction
  (C-15). Don't call it on a machine that is in use.
- A few files still carry `using` lines that implicit usings cover
  (`CaesarMachine.cs`, `ICipherMachine.cs`, `ICipherSetting.cs`,
  `IContainerCollection.cs`). Don't add more.

### Planned direction

Not rules yet, so don't flag their absence. Do flag a change that makes them
harder, such as a new public way to construct a machine or a new member on
`ICipherMachine`.

- A machine factory as the only code that constructs a machine, with internal
  constructors.
- `ICipherMachine` split into smaller interfaces.
- An Application project that owns the ports, and `Conundrum.Model` renamed
  `Conundrum.Domain`.
- One shared contract test that every `ICipherMachine` passes (settings round
  trip with identity fields, `Reset()`, bypass characters).

## Naming traps

- The persisted type string `CaesarMachineSetting.MachineType` is `"Caesar"`.
  It is stored data, so never change it. (The identifiers were spelled
  `Ceasar` until 2026-12; they now match.)
- `"Vigenere"` has no accent wherever it is an identifier: the type string, the
  variant id and every class name. "Vigenère" is for display names and prose.
- `Vigenere` is both the type and its first variant (`VigenereVariants.Vigenere`).
- `Conundrum.Model.Rotor` (a persisted rotor document) and
  `Conundrum.Enigma.Rotor` (the engine part) share a name. In a file that
  imports both namespaces, qualify the type.
- `Conundrum.Crypto.csproj` sets `RootNamespace` to `conundrum_crypto`, but the
  code uses `namespace Conundrum.Crypto`. Files added from an IDE template get
  the wrong namespace, so fix them by hand.
- Unit-test projects end in `.Test.Unit`; the integration project is
  `Conundrum.Core.Tests.Integration`.

## Build & test

From the `Conundrum.Core` directory:

```bash
dotnet build Conundrum.Core.sln
dotnet test  Conundrum.Core.sln
dotnet format Conundrum.Core.sln --verify-no-changes   # what CI's Lint job runs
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
  `main`. The app repo's CI builds against `main` here, so merge a Core change
  before the app change that needs it.
- `Tests/Conundrum.Enigma.Test.Unit/scenarios.json` isn't referenced by any
  test, and its plugboard shape (`Key`/`Value`) is out of date. Don't treat it
  as a fixture format.

## Engine behaviour to preserve

- **Machines are stateful.** `Encode` advances the rotors, so every machine
  needs a working `Reset()` that returns it to its starting positions.
- **Bypass characters** return unchanged *without* rotating. For Enigma
  and Vigenère the alphabet is `A`–`Z`; for Caesar, `A` up to the key's length
  (C-3). On a Vigenère they don't use up a key letter.
- **A Caesar setting with no `Step` means 1** (`CaesarMachineSetting.DefaultStep`).
  Settings stored before there was a step rely on it.
- **A Vigenère variant is a catalog entry** that names a letter rule and a key
  rule. `VigenereMachine` has no code for any one variant, and a new mechanism is
  a new rule, as C-6 and C-7 ask of Enigma. Only Beaufort and Porta are
  reciprocal, so the catalog says it for each variant (C-12).
- **A Vigenère setting has an `Alphabet` only if its variant has a mixed one**
  (`VigenereVariantDefinition.MixedAlphabet`). Then the letter, the key letter and
  the result are all places in that alphabet. A setting with no alphabet counts
  along `A`–`Z`, as every setting stored before there was one does.
- **`VigenereMachine.UpcomingKey` is the whole state** and is always as long as
  the key. A machine whose `Key` is the upcoming key carries on from there; the
  server resumes a message that way. `GetSettings()` returns the original key.
- **Rotor order is left to right** (slow to fast; the M4's Greek wheel first)
  whenever `EnigmaMachineSetting.Model` is set. A setting with no `Model` is
  *legacy*: rotors right to left. `EnigmaSettingUpgrader` converts it to
  `Custom`, and the machine constructor does so automatically (C-8).
- **Stepping:** `RotorSetting.Notches` are *turnover* letters (window letters):
  a rotor at one steps its left neighbour on the next key press. The lever
  stepper double-steps the middle rotor; the cog-wheel stepper (Zählwerk G) is
  an odometer that also drives the reflector. Ring settings apply, and the
  offset `position − ring` applies on entry and exit of every wheel.
- **`GetPositions()`** keys: Enigma uses `"{index}:{name}"`, indexed left to
  right, so duplicate rotor names don't collide, plus `"Reflector:{name}"` for
  a settable reflector; Caesar uses `"Caesar"`, and Vigenère `"Vigenere"` for
  the next key letter.
- **`EnigmaMachine.GetSettings()`** always emits the current shape (`Model`
  set, rotors left to right) and each wheel's *current* `Position`, so the
  result saves as an update (C-4). `EnigmaSettingUpgrader` keeps the same
  identity fields.
- **`CipherSetting.Revision`** is the edit count the server uses for optimistic
  concurrency: it defaults to 1, and the persistence layer bumps it. The engine
  only carries it through.

## Model conventions

- Shapes follow C-10. For example, `PlugBoardSetting` persists only `Pairs`
  (`["AB","CD"]`), and its computed `Count` is `[JsonIgnore]`.
- `RotorSetting.Position` is nullable: `null` means "start at
  `StartingPosition`"; a value (0–25) resumes a saved mid-message state.
- Persisted documents implement `IContainerCollection` and expose a
  `CollectionName` (`"Ciphers"`, `"Rotors"` or `"Users"`).
- Adding or renaming a model property is a storage change (X-8). Update the
  server's `MongoMappings.cs`, its DTO and the type's mapper to match; the
  root guide lists every stop.

## Code conventions

- **XML doc comments** on public types and members. This codebase documents
  heavily, so match it.
- **Part constructors come in three tiers** (see `Rotor`, `Reflector`): a
  public one from the `Conundrum.Model` setting, an internal one that adds the
  catalog's wiring, and a private one that holds the checks.
- **Validate untrusted input** with the type's validator before constructing a
  machine (C-9). A machine built from a setting runs the same checks, except
  the name.
- `internal` members that tests need are exposed through
  `[assembly: InternalsVisibleTo("Conundrum.Enigma.Test.Unit")]` in
  `Conundrum.Enigma/AssemblyInfo.cs`.

## How to add code

### A new cipher machine

1. Create a class library next to the others (for example
   `Conundrum.Glyph/`): .NET 10, implicit usings and nullable enabled, with
   ProjectReferences to `Conundrum.Crypto` and `Conundrum.Model` only.
2. Derive the machine from `CipherBase` and implement `ICipherMachine`
   (`Encode`, `Reset`, `GetSettings`, `GetPositions`) to C-3. Say whether it is
   reciprocal, and give it a `Decode` if it isn't (C-12).
3. In `Conundrum.Model`, add a `[Serializable]` `*MachineSetting : CipherSetting`
   with a `MachineType` constant that its constructor assigns to `Type`. Give
   the machine a constructor that rebuilds it from that setting, and keep the
   build → `GetSettings()` → persist → reload round trip intact, identity
   fields included (C-4).
4. Add a validator that returns readable errors, like `EnigmaSettingValidator`
   (C-9), and any reference data as catalog records (C-13).
5. Add the project to the solution:
   `dotnet sln Conundrum.Core.sln add <path>`.
6. Add a `Tests/<Name>.Test.Unit/` xUnit project (copy an existing test
   `.csproj`), add it to the solution and to the CI matrix.
7. To expose the machine through the API, follow "A new cipher type" in the
   server's `CLAUDE.md`, then the client's.

### A new Enigma model

1. Add an `EnigmaModels` id and an `EnigmaModelDefinition` to
   `Catalog/EnigmaCatalog.cs`, with wirings checked against two sources.
2. If its mechanism is new (another stepping rule, entry wheel or reflector
   behaviour), add a part implementing the matching interface instead of
   branching in `EnigmaMachine` (C-6, C-7).
3. Add its vectors to `HistoricalVectorTests`; `EveryModel_DecodesItsOwnOutput`
   and `Catalog_EveryWiringIsValid` pick it up automatically.

### A new Enigma component or setting

- Put the component (a rotor, reflector or plugboard variant) in
  `Conundrum.Enigma/`. Give it a constructor that takes its `Conundrum.Model`
  setting and a `GetSettings()` that returns one.
- Add any new persisted shape to `Conundrum.Model` to C-10. Add validation
  rules for it to `EnigmaSettingValidator`.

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
  validator errors for each rule. Vigenère needs the same for every variant, with
  a published vector for each (`VigenereVectorTests`). Take expected texts from an independent
  implementation, not from the machine's own output.
