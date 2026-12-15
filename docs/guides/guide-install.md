# Installation guide
Fahrenheit is known to run at least on Windows and Linux systems.

## Prerequisites
On Windows systems, you require:
- The [.NET 11 runtime](https://dotnet.microsoft.com/en-us/download/dotnet/11.0), in both **x86** and **x64** versions.
- The [latest supported Visual C++ Redistributable](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist?view=msvc-170#latest-supported-redistributable-version), in both **x86** and **x64** versions.

On Linux systems, you require:
- The [.NET 11 runtime](https://dotnet.microsoft.com/en-us/download/dotnet/11.0), **x64** version.
- Proton and Protontricks. **Use Protontricks to install the prerequisites for Windows systems into the game's Proton prefix.**

## Installing
Extract the contents of a [release](https://github.com/fahrenheit-crew/fahrenheit/releases) into a new folder somewhere on your disk.

## Updating
Delete the `bin` folder from your current installation, then extract the contents of a release into it.

## Running
**Read the [compatibility guide](guide-compat.md) before running.**

Run the launcher (`fhstart`). Press the `Play` button for the desired game.

To launch manually, run `fhstage0.exe` with the full path to the game binary as the argument.
- On Linux, use Proton to do the same.
- For Last Mission, `.\fhstage0.exe {PATH_TO_FFX-2.exe} FFX2_LASTMISSION`.

> [!TIP]
> For faster launching, create a shortcut or add Fahrenheit as a non-Steam game.

## Uninstalling
Just delete the folder you extracted the release to.

> [!IMPORTANT]
> Remember that your configuration, save games and mod state are saved under that folder!
>
> Make a backup of `config`, `saves` and `state` before deleting if you want to reinstall.
