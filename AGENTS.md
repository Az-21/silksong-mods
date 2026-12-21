### C# Validation Loop

C# implementation changes MUST pass all of the following checks before completion:

- [ ] `dotnet jb cleanupcode SilksongMods.slnx` (run `dotnet tool restore` once per clone if `jb` is unavailable)
- [ ] `dotnet build SilksongMods.slnx -c Release` (pass `-p:DeployToGame=false` when avoiding deployment into the game's `BepInEx/plugins/` directory)
- [ ] `dotnet test --solution SilksongMods.slnx -c Release --no-build`

### Running Sentence

Never break a running sentence or paragraph into newlines to honor a line length limit. This is a global requirement for **EVERYTHING** including commit description, code comments, documentation, and even harness output.

### Code Grammar

- Use active voice.
- Be concise.
- Never leave a code comment which refers to a previous buggy state.

### Writing Guidelines

- All Markdown heading levels MUST use Title Case in Chicago/AP style. Headings MUST NOT contain ordering numbers.
- Authored documentation and comments SHOULD use ASCII characters for portable rendering and MUST NOT use the Unicode em dash. Sentences needing emphasis or interruption MUST use commas, colons, semicolons, parentheses, or be rewritten. Literal non-ASCII data MAY be retained when necessary to document or test its handling.
- Markdown sections MUST have a single blank line between blocks and MUST NOT contain trailing whitespace.

### Repository Architecture and Modding Constraints

- Game-side projects target `netstandard2.1` for Unity's Mono runtime with `ImplicitUsings` disabled. Test projects (`*.Tests`) target `net11.0` with `ImplicitUsings` enabled and MUST test pure logic only, free of Unity and game types.
- `TreatWarningsAsErrors`, `Nullable`, `Deterministic`, and central package management (`Directory.Packages.props`) are enabled solution-wide. Do not add inline package versions to `.csproj` files or suppress compiler warnings to bypass real issues.
- `Az21.Silksong.Shared` is merged and internalized into every mod DLL via ILRepack (`Internalize="true"`). Mod projects MUST NOT expose Shared types in their public API and MUST NOT rely on static state being shared across mods, because each mod carries its own copy.
- Each mod MUST use a unique Harmony ID (for example, `MyPluginInfo.PLUGIN_GUID`).
- Game-side code MUST stick to APIs available on `netstandard2.1`. Do not assume modern .NET APIs such as `ArgumentNullException.ThrowIfNull`, `record`, `record struct`, or `init` accessors work in game-side projects without checking target support (this repository does not define an `IsExternalInit` polyfill).
- New mod projects and sibling `.tests` projects MUST be registered in `SilksongMods.slnx`, and `Directory.Build.targets` excludes `**/*.Tests.cs` from game DLLs automatically.

### Reuse Order

When implementing behavior, prefer solutions in this order:

1. Standard library APIs available on the project's target framework.
2. Project's shared library/helpers.
3. New logic in the owning mod. Before keeping it mod-local, check whether it is generic and belongs in shared library instead.

### C# Style Guide

The following requirements apply to this repository. A MUST is mandatory. A SHOULD is the default and requires a concrete readability, maintenance, correctness, or performance justification when an exception is used.

#### Projects, Files, and Layout

- Colocated tests MUST live beside the file they test as `Foo.cs` and `Foo.Tests.cs`. Test classes belong in the sibling `.tests` project's compilation via its glob and access `internal` members through `InternalsVisibleTo` when needed.
- Source files SHOULD remain below 300 lines and have dedicated responsibilities so their purpose remains easy to review. The limit is a preference, not a hard rule. Test files are exempt.
- Each source file MUST contain one primary type named in PascalCase matching the file name. Extension method classes MUST be named `<Target>Extensions.cs`.
- Directory layout MUST mirror namespaces. Keep `Plugin.cs` focused on BepInEx lifecycle, configuration wiring, logging startup, and Harmony patch registration; move substantive logic into dedicated types and pure helpers.

#### Naming and Construction

- Code MUST use standard C# casing: PascalCase for namespaces, types, methods, properties, constants, and public fields; camelCase for locals and parameters; `_camelCase` for private instance fields; `I` prefix for interfaces; and `T` prefix for generic type parameters (`T`, `TValue`, `TResult`).
- Prefer normal constructors for straightforward valid construction, static `Create` or `From<Source>` factory methods for alternative or named construction paths, and `TryCreate` or `TryParse` (returning `bool` with an `out` parameter, or a result value) for fallible construction.
- Names MUST NOT use unfamiliar abbreviations or abbreviate by deleting letters. Common, recognizable abbreviations MAY be used when a reviewer can reasonably expect them to be understood.
- Generic type parameter names MUST be concise and meaningful (`T`, `TItem`, `TResult`) rather than cryptic single letters when more than one parameter exists.

#### Nullability, Immutability, and Ownership

- Nullable reference types MUST be honored strictly. Outside tests that explicitly exercise null handling, code MUST NOT silence warnings with the null-forgiving operator (`!`) unless the invariant is proved locally and explained in a comment; prefer pattern matching, guard clauses, or explicit checks.
- Types and fields SHOULD be immutable by default: prefer `readonly` fields, `readonly struct`, `get`-only properties, and read-only collection views (`IReadOnlyList<T>`, `IReadOnlyCollection<T>`, `IReadOnlyDictionary<TKey, TValue>`). In `net11.0` test projects, `record` and `record struct` are also encouraged.
- Internal mutable collections (arrays, `List<T>`, `Dictionary<TKey, TValue>`) MUST NOT be exposed directly from public or internal APIs when callers should not mutate them; expose read-only interfaces or return deliberate copies.
- Avoid unnecessary allocations and deep copies in Unity hot paths (`Update`, `FixedUpdate`, `LateUpdate`, and frequent Harmony hooks). Prefer `Span<T>`, `ReadOnlySpan<T>`, and value types where they stay clear and compile on `netstandard2.1`.
- Ownership of `IDisposable` resources, event subscriptions, coroutines, and Harmony patch instances MUST be paired with deterministic cleanup (such as `using` declarations, `OnDestroy`, or explicit unsubscription) so state never leaks across reloads or scene transitions.

#### Method Inputs and Outputs

- Reusable helpers that only iterate inputs SHOULD accept `IEnumerable<T>`, `IReadOnlyCollection<T>`, or `ReadOnlySpan<T>` rather than concrete `List<T>` or `T[]`. Concrete parameters are acceptable when the implementation needs mutation, random indexing without an interface, or application simplicity outweighs flexibility.
- Reusable library helpers SHOULD avoid materializing intermediate collections when callers can consume lazily, unless callers need ownership, indexing, or Unity hot-path allocation control makes a concrete buffer better.
- APIs SHOULD use an enum instead of a boolean parameter when the boolean's meaning is not obvious at call sites. A boolean MAY be used with clear named arguments (for example, `clamp: true`) when a dedicated enum adds unnecessary ceremony.
- Expected, recoverable failures MUST use `Try...` methods or an explicit result type rather than exceptions. Reserve exceptions for bugs, invalid caller arguments (`ArgumentException`, `ArgumentNullException`), or violated invariants. External I/O failures MUST NOT be treated as impossible invariants.
- Validate public API inputs early with explicit guard clauses and contextual error messages. Because `netstandard2.1` lacks `ArgumentNullException.ThrowIfNull`, write explicit `if (arg is null)` checks in game-side code.
- Use `bool` with `Try...` when a failure needs no explanation; use a dedicated result or error type when callers need structured context.

#### Types, Interfaces, and Design

- Strongly typed wrapper types (`readonly struct` in game-side code, `readonly record struct` in `net11.0` code) SHOULD be preferred over raw primitives (`int`, `float`, `string`) when values carry distinct semantics, units, invariants, or a risk of being mixed up.
- Named structs or classes SHOULD be preferred over multi-field tuples in public APIs and enduring contracts. Unambiguous local tuples are acceptable.
- Classes MUST be `sealed` by default unless explicitly designed for inheritance.
- Interfaces MUST express genuine polymorphism, dependency boundaries, or testing seams. Do NOT introduce single-implementation interfaces merely to organize code.
- Extension methods MUST reside in `static` `<Target>Extensions` classes inside the project that owns the concern, and extend foreign or BCL types only when the operation reads naturally at call sites.
- Value types and types intended for equality checks or dictionary keys MUST implement `IEquatable<T>` and override `Equals`, `GetHashCode`, and equality operators (`==`, `!=`) consistently. Types intended for ordering SHOULD implement `IComparable<T>`.
- Prefer ordinary classes, structs, generics, and composition over reflection, `dynamic`, expression trees, or code generation. When Unity or Harmony requires accessing non-public game members, keep reflection and patch glue thin and isolated from pure logic.
- Operator overloads MUST retain their mathematical or logical purpose and MUST NOT serve as unrelated syntax sugar.

#### Concurrency, Unity Lifecycle, and Patching

- Unity engine APIs and game objects MUST only be accessed from the Unity main thread. Do NOT call Unity APIs from background threads or `Task.Run` continuations.
- Asynchronous code (in tests or non-Unity background work) MUST use `async`/`await` and MUST NOT block synchronously with `.Result`, `.Wait()`, or `.GetAwaiter().GetResult()`.
- Code MUST NOT catch and swallow broad exceptions (`catch (Exception)`) just to hide failures or keep executing on corrupted state. Only catch exceptions you can genuinely recover from or log with context at a well-defined boundary (such as a BepInEx entry point or I/O call).
- Harmony patches (`Prefix`, `Postfix`, `Transpiler`) MUST stay minimal, defensive about game state, and isolated from pure logic. Extract non-trivial calculations and branching decisions into testable classes so they can be verified with TUnit.
- Static mutable state and side-effectful static constructors (`static MyType()`) SHOULD be avoided. Remember that each mod bundles its own internalized copy of `Az21.Silksong.Shared`.

#### Documentation, Comments, and Safety

- Public APIs MUST have `///` XML documentation comments explaining contracts, units, invariants, and edge cases without repeating the member name or teaching C# basics. Implementation comments and internal TODOs MUST use `//`.
- Public methods that intentionally throw on invalid input, rely on Unity lifecycle timing, require the main thread, or depend on patched game method signatures MUST document those constraints.
- `unsafe` code MUST NOT be written when equivalent safe C# (including `Span<T>` and `ReadOnlySpan<T>`) works. Any necessary `unsafe` block MUST be isolated behind a safe abstraction and separated from business logic, with a `// SAFETY:` comment explaining correctness and why safe code is insufficient. Performance justifications MUST include benchmarks.
- Do NOT use reflection, `AccessTools`, or Harmony internals to bypass contracts when a public game API, event, or BepInEx hook already solves the problem.

#### API Contracts and Implementation Clarity

- Properties MUST represent cheap, side-effect-free state access; use methods for expensive computation, I/O, mutation, or side effects. Boolean properties and fields SHOULD use `Is`, `Has`, or `Can` prefixes.
- A custom collection or wrapper exposing `Count` or `Length` SHOULD also expose `IsEmpty` when it clarifies checks at call sites.
- Pure methods whose ignored return value signals a bug SHOULD be documented clearly and named as queries (for example, `Compute...`, `Get...`, `Remap`, `Format...`) rather than imperative actions.
- `switch` statements and `switch` expressions on enums SHOULD handle all known values explicitly and handle unexpected future values loudly (for example, throwing `ArgumentOutOfRangeException` with the unexpected value) unless ignoring them is an intentional contract.
- Direct `foreach` or `for` loops SHOULD replace long or nested LINQ chains when clearer, and MUST be preferred in Unity hot paths where LINQ allocates enumerators and delegates.
- String concatenation involving more than two strings or literal templates SHOULD use string interpolation (`$"..."`) rather than chained `+` or repeated `string.Replace`. Avoid unnecessary string formatting in hot paths or unexecuted log branches.
- Assertions in tests MUST use TUnit (`[Test]`, `[Arguments(...)]`, `await Assert.That(...)`) and provide context when a bare assertion does not explain the violated contract. Keep test method naming consistent within each file (existing tests use concise descriptive snake_case, such as `Remap_maps_and_clamps` and `Falls_back_when_name_is_blank`).
