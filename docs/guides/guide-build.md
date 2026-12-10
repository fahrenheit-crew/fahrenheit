# Build and deployment guide
> [!IMPORTANT]
> Ensure the folder you cloned to does not contain special characters. This can cause build errors.

Fahrenheit is generally subdivided into two parts:
- The native (C++) components. These are the [Stage 0](https://github.com/fahrenheit-crew/fahrenheit/tree/main/src/stage0) and [Stage 1](https://github.com/fahrenheit-crew/fahrenheit/tree/main/src/stage1) loaders.
- The managed (.NET) components. These are the core library, SDK, runtime and tools, and any mods.

All systems can build the managed components. Windows systems can perform full builds.

## Managed component prerequisites
One of the following is required:
- A .NET IDE such as [JetBrains Rider](https://www.jetbrains.com/rider/) or [Visual Studio](https://visualstudio.microsoft.com/).
- The CLI [.NET SDK](https://dotnet.microsoft.com/en-us/download).

Additionally, you require a native compiler.
- On **Windows**, Visual Studio 2022 or later, including the `Desktop development with C++` workload with all default components.
- On **Linux**, Clang.

For precise instructions, see the "Prerequisites" section in the [.NET Native AOT deployment overview](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot#prerequisites).

## Managed component build
To build them all:
- With a .NET IDE, open `Fahrenheit.Managed.slnf`, and build it.
- With the .NET SDK, run `dotnet build -c {Debug|Release} .\Fahrenheit.Managed.slnf` in the folder you cloned Fahrenheit to.

> [!TIP]
> You can use a copy of the Stage 0 and Stage 1 loaders from the latest [release](https://github.com/fahrenheit-crew/fahrenheit/releases) on systems that cannot build them.

> [!TIP]
> The build targets your current platform. Linux hosts produce Linux builds, and Windows hosts produce Windows builds.

## Full build prerequisites
Requires Visual Studio 2026 on Windows (IDE or Build Tools only) with the following workloads:
- `Desktop development with C++`
- `.NET desktop development` (if performing a full build)

### Preparing Visual Studio
> [!IMPORTANT]
> Close Visual Studio if it is open before proceeding. 

After installing Visual Studio, two further things must be ensured. 

**First**, your Windows SDK must possess the Debugging Tools for Windows. To do so:
- In `System > Apps > Installed apps`, find the entry `Windows Software Development Kit - Windows {VERSION}`
- Select `Modify > Change`
- Ensure `Debugging Tools for Windows` is checked - **do not** change any other tick
- Click `Change`

**Second**, enable the `vcpkg` package manager by issuing `vcpkg integrate install` at a Developer PowerShell.

You may then restart Visual Studio and begin working with Fahrenheit.

## Full build
To build at a Developer PowerShell:
```
msbuild .\Fahrenheit.slnx /t:Restore /p:Configuration=Release
msbuild .\Fahrenheit.slnx /p:Configuration=Release
```
Alternatively, `Build Solution` in the IDE performs everything for you.

For a Debug build, change the `Configuration` parameter to `Debug`.

> [!TIP]
> You can also compile the native components _only_ by building `Fahrenheit.Native.slnf` instead.

## Deploying/installing and debugging a local build
To install/test your development build, in the folder in which you cloned Fahrenheit:
- Navigate to `artifacts\deploy`, then `dbg` or `rel` depending on build type (Debug or Release).
- Open a terminal in `bin`, then issue `.\fhstage0.exe {ABSOLUTE_PATH_TO_GAME_BINARY}`.
- Debugging can be performed from Visual Studio. Pass `--extdbg` and optionally `--wait` to Stage 0, attach to either `fhstage0.exe` or `FFX.exe`,
and make sure to enable [mixed-mode debugging](https://learn.microsoft.com/en-us/visualstudio/debugger/how-to-debug-managed-and-native-code?view=vs-2022).

To load mods:
- Create a `mods` directory under `dbg` or `rel` if it does not exist.
- Create an empty, extensionless file called `loadorder` in the `mods` directory.
- In that file, add the mod IDs of mods you wish to load, each on their own line.

> [!IMPORTANT]
> Remember that `deploy/**` is not cleaned up automatically on rebuild. You may have to clean it yourself depending on the circumstances. 

> [!TIP]
> A launch profile in Visual Studio can be used to speed this process up.
>
> Select `Fahrenheit.Stage0` as your startup project, then:
> - Click the arrow next to `Local Windows Debugger`.
> - Click `Fahrenheit.Stage0 Debug Properties`.
> - Make sure `All Configurations` is set under `Configuration`.
> - Set `Working Directory` to `$(_FhOutDirBin)`.
> - Set `Command Arguments` to the absolute path to the game binary, and optionally add `--extdbg` and `--wait`.
>
> You can now use the play button in Visual Studio to launch.
