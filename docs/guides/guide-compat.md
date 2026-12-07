# Compatibility guide
This page lists a number of commonly encountered issues when running Fahrenheit standalone, or with other tools.

## Windows systems
Do not run either the game or Fahrenheit as an administrator. This does not work and is **strictly unsupported**.

If you see a UAC icon (little blue shield) over your game executable:
- Right click it and go to `Properties > Compatibility`.
- Ensure `Run this program as an administrator` is **not checked**.

## Linux systems
`PROTON_USE_WINED3D=1` is not supported. Use DXVK instead.

`WINEDLLOVERRIDES="dbghelp=n,b"` is required for proper operation of the Stage 0 launcher.

## Other tools

### ffgriever's [External File Loader for FFX/FFX-2](https://www.nexusmods.com/finalfantasyxx2hdremaster/mods/150)
If Fahrenheit is in use, its integrated external file loader will override the ffgriever EFL.

Standalone EFL mods are trivially convertible to Fahrenheit format. We strongly recommend that you do so.

### [Untitled Project X](https://github.com/Kaldaien/UnX)
To the best of our knowledge, this mod is no longer supported by its creator.

We therefore do not offer support. Use mainline Special K instead, which we ensure compatibility with.

UnX has no functionality which is not replicable by a Fahrenheit mod.

### [Special K](https://github.com/SpecialKO/SpecialK)
You **must** pass `--extdbg` in the SK(IF) launch options when launching Fahrenheit.

If you do not, the game will deadlock on boot because both SK and Fahrenheit attempt to act as symbol and crash handlers.

### [RivaTuner Statistics Server](https://www.guru3d.com/download/rtss-rivatuner-statistics-server-download/)
You **must** enable 'Use Microsoft Detours API hooking' in `Setup > General > Compatibility properties`.

If you do not, Fahrenheit's user interface will not display, making you unable to save/load and interact with mods.

### [Malwarebytes Anti-Malware](https://www.malwarebytes.com/)
Malwarebytes' AMSI provider (`mbamsi32.dll`) may, in certain scenarios, bring the process down. This typically manifests as:
```
[!] SymUnloadModule64() failed with code 0x57.
```
The only currently known recourse is to disable it.
