# SchlagkampIT.Extensions (SchlagkampIT-Extensions-CSharp)

[NuGet Package](https://www.nuget.org/packages/SchlagkampIT.Extensions/)

Lightweight collection of helpful .NET utilities and extension helpers maintained by SchlagkampIT. This solution provides reusable helpers for common OS, IIS, Windows Service, firewall, scheduler and I/O tasks that are handy when building tooling, installers or small system utilities.

## What this is

- A single Visual Studio/.NET solution containing a class library `SchlagkampIT.Extensions`.
- Target framework: .NET 8.0 (see `SchlagkampIT.Extensions/SchlagkampIT.Extensions.csproj`).
- Purpose: provide small, focused helpers (IIS, Windows Service, Firewall, Scheduler, Process, IO, shortcuts, security, and data utilities) that can be referenced from your projects.

## Contents / notable classes

Files live in the `SchlagkampIT.Extensions` folder. Notable helpers include (each implemented as a small static-helper or extension class):

- `IISHelper.cs` — helpers for working with IIS (requires `Microsoft.Web.Administration`).
- `WindowsServiceHelper.cs` / `InstallUtilHelper.cs` — helpers to install/manage Windows Services.
- `FirewallHelper.cs` — helpers for firewall rules and management.
- `SchedulerHelper.cs` — helpers for Task Scheduler integration (uses the `TaskScheduler` package).
- `ProcessHelper.cs`, `IO.cs`, `ShortcutHelper.cs` — common OS/IO utilities.
- `DataReaderExtensions.cs`, `DataTable.cs`, `DataTypes.cs` — small helpers for data handling.
- `VersionHelper.cs`, `CompilationDate.cs` — assembly/version utilities.

Explore the source files under `SchlagkampIT.Extensions` for exact APIs and examples.

## Requirements

- .NET SDK 8.0 or later (the project targets `net8.0`).
- Windows when using OS-specific helpers (IIS, Windows Service, Firewall, Task Scheduler).

Third-party package references (declared in the project):

- `Microsoft.Web.Administration` (IIS automation)
- `System.ServiceProcess.ServiceController` (service controller support)
- `TaskScheduler` (Task Scheduler helpers)

## Quick start

Clone the repository and build the solution:

```powershell
git clone https://github.com/derlateinprofi/SchlagkampIT-Extensions-CSharp.git
cd SchlagkampIT-Extensions-CSharp
dotnet build ./SchlagkampIT.Extensions.sln -c Release
```

Add the project as a reference to your application, or pack it as a NuGet package:

Project reference (from your application's folder):

```xml
<!-- In your .csproj add: -->
<ItemGroup>
  <ProjectReference Include="..\SchlagkampIT.Extensions\SchlagkampIT.Extensions.csproj" />
</ItemGroup>
```

Pack as a NuGet (optional):

```powershell
dotnet pack -c Release -o ./nupkg
```

Then add the produced nupkg to your local feed or publish to NuGet.org (if you choose to publish, update package metadata first).

## Usage

1. Add a project or assembly reference to `SchlagkampIT.Extensions`.
2. Import the namespace in your code:

  ```csharp
using SchlagkampIT.Extensions;

// Then call the helper you need. See the source files for exact method names and signatures.
  ```

Because the library contains many small helpers, consult the source files for concrete examples and signatures.

## Enabling logging

The library uses a small logging wrapper `Log` (see `SchlagkampIT.Extensions/Log.cs`). By default the library uses a no-op logger so nothing is written. To enable logging in your application or tests, configure a real `ILoggerFactory` and register it with `Log.ConfigureLoggerFactory(...)` early in your process.

Console app example:

```csharp
using Microsoft.Extensions.Logging;

var factory = LoggerFactory.Create(builder => builder.AddSimpleConsole());
SchlagkampIT.Extensions.Log.ConfigureLoggerFactory(factory);

// now any library logging will be forwarded to the configured factory
```

ASP.NET Core example (Program.cs):

```csharp
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);
// the DI logging factory is available via builder.Logging or builder.Services
SchlagkampIT.Extensions.Log.ConfigureLoggerFactory(builder.Services.BuildServiceProvider().GetService<ILoggerFactory>()!);

var app = builder.Build();
```

Unit test example (xUnit):

```csharp
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

// provide a simple test logger, or keep the default no-op logger
var factory = LoggerFactory.Create(b => b.AddFilter(level => level >= LogLevel.Debug).AddConsole());
SchlagkampIT.Extensions.Log.ConfigureLoggerFactory(factory);
```

If you prefer dependency injection per-class, you can still create typed loggers via `Log.CreateLogger<T>()`.

## Contributing

Contributions, bug reports and pull requests are welcome. A suggested workflow:

1. Fork the repository.
2. Create a feature branch.
3. Add tests or small examples for new helpers when applicable.
4. Open a pull request with a clear description of the change.

Please follow the existing coding style and keep changes focused and well-documented.

## License

This project includes a `LICENSE` file at the repository root. The repository is distributed under the terms contained there.

## Notes / Next steps

- Consider adding XML documentation comments to public helpers and generating API docs.
- Add small usage examples or unit tests for the most-used helpers to make onboarding easier.
- Optionally publish the library to NuGet with proper package metadata if you want wide consumption.

---
