# SastrugiUI sample applications

Reference apps that consume SastrugiUI from a **local NuGet feed** (not published to nuget.org).

## Prerequisites

- .NET 10 SDK
- Repository built at least once

## Pack local NuGet packages

From the repository root:

```bash
chmod +x scripts/pack-local.sh
./scripts/pack-local.sh
```

Packages are written to `artifacts/packages` at version **0.1.0-local**.  
The root `nuget.config` registers this folder as the `sastrugiui-local` source.

If you use `-p:UseSastrugiUIProjectReferences=false` and see missing types (e.g. `SastrugiSheetHost`), repack and clear the cached local package:

```bash
./scripts/pack-local.sh
rm -rf ~/.nuget/packages/sastrugiui
dotnet restore samples/ThemeBuilderApp/ThemeBuilderApp.csproj --force-evaluate -p:UseSastrugiUIProjectReferences=false
```

## Build samples

Inside the repository, samples use **project references** to SastrugiUI (via `SastrugiUI.SampleReferences.props`) so they always compile against the latest source — including new controls like `SastrugiSheetHost`.

To validate the **NuGet-only** workflow instead:

```bash
./scripts/pack-local.sh
dotnet build samples/ThemeBuilderApp/ThemeBuilderApp.csproj -p:UseSastrugiUIProjectReferences=false
```

## Build samples (all)

```bash
dotnet build samples/SettingsApp/SettingsApp.csproj
dotnet build samples/CrudListDetail/CrudListDetail.csproj
dotnet build samples/ThemeBuilderApp/ThemeBuilderApp.csproj
```

## Run

```bash
dotnet run --project samples/SettingsApp
dotnet run --project samples/CrudListDetail
dotnet run --project samples/ThemeBuilderApp
```

## Samples

| App | Demonstrates |
|-----|----------------|
| **SettingsApp** | `SastrugiNavigationView`, `SastrugiFormField`, validators, theme/density/accent, snackbar, JSON settings persistence |
| **CrudListDetail** | Master-detail layout, `SastrugiVirtualDataGrid`, `IVirtualGridDataSource` adapter, repository pattern, CRUD MVVM |
| **ThemeBuilderApp** | Live theme builder: variant, density, accent via `SastrugiTheme` APIs (no XAML copy) |

Both apps use:

- **MVVM** with `ViewModelBase`, `RelayCommand`, `AsyncRelayCommand`
- **Dependency injection** via `Microsoft.Extensions.DependencyInjection`
- **SOLID** — repository/store abstractions, facades (`ISnackbarNotifier`), composition roots
- **No underscore-prefixed** backing fields in sample code

`SampleInfrastructure` is a shared project reference (not a NuGet package) for MVVM primitives only.
