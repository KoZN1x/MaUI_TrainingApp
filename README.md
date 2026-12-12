# MauiTrainApp

A strength-training log for Android and Windows. Plans are assembled from
exercises, a workout runs off a plan, weights and reps are edited while the set
is happening, and history and progress are derived from finished workouts.

The app is fully offline: data lives in SQLite inside the app's private
directory. There is no server and no sync.

## Features

**Today** — what to train now, a week strip with marks, a 30-day summary,
recent workouts.

**Plans** — exercises with sets, reps and weight. A plan can be bound to days
of the week; the app then suggests the nearest scheduled one instead of
whichever comes first. Exercise order is changed with arrows or by dragging.

**Workout** — stopwatch, set progress, accumulated volume. Weight and reps are
adjusted with step buttons or typed in, fractional values included. A set or an
exercise can be deleted, and an exercise can be added or reordered mid-workout
without touching the plan.

**History** — workouts by month, details of each, database export through the
system share sheet.

**Progress** — volume by week, muscle-group distribution, records, and an
exercise card with its trend and an estimated one-rep max.

**Localization** — the UI is available in Russian and English. The language is
chosen in Settings; "System" follows the device language.

## Running it

You need the .NET 10 SDK and the MAUI workload:

```
dotnet workload install maui
```

Windows:

```
dotnet build MauiTrainApp/MauiTrainApp.Client.csproj -f net10.0-windows10.0.19041.0
dotnet run --project MauiTrainApp/MauiTrainApp.Client.csproj -f net10.0-windows10.0.19041.0
```

Android — a signed APK:

```
dotnet publish MauiTrainApp/MauiTrainApp.Client.csproj -f net10.0-android -c Release
```

The file lands at `MauiTrainApp/bin/Release/net10.0-android/publish/com.companyname.mauitrainapp-Signed.apk`.
Install it over the previous version: the database survives because it sits in
the app's private directory and migrations run at startup. Uninstalling the app
takes the data with it.

Tests:

```
dotnet test MauiTrainApp.Tests/MauiTrainApp.Tests.csproj
```

## Layout

```
MauiTrainApp.Domain          entities, value objects, invariants, read models
MauiTrainApp.Core            CQRS plumbing and exception handling
MauiTrainApp.Application     commands and queries with their handlers
MauiTrainApp.Infrastructure  EF Core, SQLite, records, mappers, repositories
MauiTrainApp.Presentation    view models, formatting, localization, service contracts (no MAUI)
MauiTrainApp                 MAUI client: pages, converters, platform services, DI
MauiTrainApp.Tests           tests (258)
```

Dependencies point inward: Domain knows nobody, Application knows Domain and
Core, Infrastructure knows Domain, Presentation knows Domain, Core and
Application, the client knows all of them.

View models live outside the MAUI head so they can be tested against the real
CQRS pipeline and SQLite without a device.

## Decisions worth knowing before you edit

**The domain does not know about EF.** Entities (`Exercise`, `Workout`,
`TrainingPlan`) and database records (`ExerciseRecord`, `WorkoutRecord`) are
separate types with hand-written mappers between them. The cost is an explicit
record layer; the payoff is a domain that does not drag an ORM behind it.

**Aggregates are closed.** Collections are exposed only as
`IReadOnlyCollection` and are changed solely through aggregate methods that
hold the invariants. A broken invariant throws `InvariantException`.

**CQRS is hand-rolled, no MediatR.** Handlers are registered by type
(`AddCommand<TCommand, TResult, THandler>`) and dispatched through `ISender`
against a dictionary built at startup. "Forgot to register a handler" is a
compile error, not a runtime one.

Every command or query is a folder of three files: message, result, handler.
Handlers are `internal`.

**Reads and writes are separate.** `IWriteRepository<TEntity>` hands out
entities to mutate; `IReadRepository<TListItem, TDetails>` returns flat read
models for screens. `IQueryable` never leaks out.

**Errors are exceptions, not return codes.** `AppException` and its
descendants (`ValidationException`, `NotFoundException`, `InvariantException`).
`ExceptionHandlingSender` catches them at the boundary, logs, and translates
them into `ValidationException` for the client; `OperationCanceledException` is
rethrown untouched.

**MVVM via CommunityToolkit.Mvvm.** `[ObservableProperty]` goes **on fields**,
not on partial properties — otherwise MVVMTK0041. Commands use `[RelayCommand]`.

## SQLite and EF pitfalls

Learned the hard way; each of these fails silently:

- **SQLite cannot `ORDER BY` a `DateTimeOffset`.** Sort by dates in memory,
  after materializing.
- **`SelectMany` over a JSON column does not translate.** `WorkingSet` is
  stored through a JSON converter, so flatten the collection after
  `ToListAsync`.
- **Child order is not guaranteed without an explicit field.** `ExerciseSet`
  carries `Position`; aggregate mappers write it as the index and read back
  with `OrderBy`. Without it, exercise order drifts apart between screens.
- **Migrations stay additive.** `CreateIndex` / `AddColumn` / `CreateTable`
  only — no `DropColumn`, no renames. The database lives on a user's phone and
  there is nothing to roll it back from.

## MAUI pitfalls

- **`TapGestureRecognizer` never fires on an element with no background.**
  Put the gesture on a `Border` with a real `BackgroundColor`, or taps fall
  through.
- **`RefreshView` invokes its own `Command` when `IsRefreshing` is set to
  `true` from code.** That is why the base view model keeps `IsBusy` and
  `IsRefreshing` as separate properties and only ever clears `IsRefreshing`.
- **`SwipeView` does not respond to a mouse drag.** The gesture is invisible
  and does not work on desktop at all — deletion lives on visible buttons
  instead.
- **`Keyboard.Numeric` on Android blocks the decimal separator.** Hence
  `NumericEntry` plus `DecimalNumberKeyListener`, which accepts both `.` and
  `,`.

## Tests

258 tests, mostly integration: a real provider is built over SQLite and
commands and queries run through `ISender`. There are almost no mocks —
behaviour is checked across the public boundary rather than by asserting calls.

Test classes run **sequentially**. Each holds its own database file, but
`SqliteConnection.ClearAllPools()` in teardown is process-wide, so running
classes in parallel makes them knock each other over. Disabled through
`xunit.runner.json`.

## Performance notes

- Reads and writes run off the UI thread.
- View-model operations are queued in order through a per-view-model gate:
  taps are never dropped and a write is never cancelled halfway.
- Tabs reload only after a change or a day rollover; pull-to-refresh always
  reloads.
- Aggregates are written through tracked entities, so only changed rows are
  written.
- The `DbContext` is pooled.
- Progress reads the history once.
- On Android the History and Exercises lists are a native `RecyclerView`
  (`CardList`, `Platforms/Android/Handlers/CardListHandler.cs`) with rows built
  from plain Android views. A MAUI `CollectionView` row costs 1–4 ms to bind and
  a lot of garbage, which made fast flings stutter; a native row binds in about
  0.5 ms. Other platforms keep a `CollectionView` with the same look.
- Cards and chips paint a native rounded background instead of using a
  `Border`, which on Android clips its content with a GPU stencil every frame.
- Android Release builds use full AOT, not profiled AOT.
- The Mono GC nursery is 32 MB on Android (`Platforms/Android/environment.txt`).
  Each .NET collection also forces a Java GC through the GC bridge and freezes
  the UI for several frames, so collections should be rare.
- The workout timer derives elapsed time from `StartedAt`, so it survives
  sleep.

## Known gaps

- No transaction boundary: every repository call does its own
  `SaveChangesAsync`. That is enough because no command writes more than once;
  only the seeder does, and it wraps its work in one transaction.
- No concurrency control — irrelevant on a single device, needed the moment
  there is sync.
- The stored JSON shape of `WorkingSets` is pinned by a test, so a change fails
  loudly instead of breaking rows silently.
- Export only; there is no import.
- Signed with a debug key, package id straight from the template.

## Versions

The Android version lives in `MauiTrainApp/MauiTrainApp.Client.csproj`:
`ApplicationVersion` is the Android version code and goes up with every
release; `ApplicationDisplayVersion` is what the user sees.

| Version | Code | What changed |
|---|---|---|
| 1.2 | 3 | Deleting and reordering exercises in a workout, reordering in plans, drag and drop |
| 1.1 | 2 | Typed numeric input, weekday plan scheduling, database export, Progress tab, AOT |
| 1.0 | 1 | First build: plans, workout, history, progress |
