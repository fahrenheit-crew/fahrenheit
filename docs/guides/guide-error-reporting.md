# Error reporting guide
Fahrenheit handles crash detection and dump collection for users and modders through its Stage 0 launcher.

This guide explains how to collect error information and report errors.

## Reporting errors
Report errors in the [#mod-help](https://discord.com/channels/1328407223528853598/1579575945193332869) 
channel in the [Cid's Salvage Ship](https://discord.gg/AGx2grw9nD) Discord.

Read the [support and versioning guide](guide-support.md) to see whether things
are reasonably expected to work depending on your Fahrenheit version.

We prefer that you do not file GitHub issues in advance. We will file one if the issue merits it.

## For users
When your game crashes, Stage 0 will create a **crash log** and **crash dump.**

They contain information that developers and modders need to diagnose and fix issues.

| Error data         | Where can you find it?                                                           |
| ------------------ | -------------------------------------------------------------------------------- |
| Crash dump and log | The [`crash`](../design/install-structure.md#crash) folder of your installation. |
| Module logs        | The [`logs`](../design/install-structure.md#logs) folder of your installation.   |

> [!IMPORTANT]
> When you crash, Stage 0 attempts to retrieve symbols from the Microsoft and Proton symbol servers. 
>
> This can take up to 20-60 seconds, during which time it may look frozen. Allow it to finish.

> [!IMPORTANT]
> Crash logs and dumps **may contain personally identifiable information.**
>
> Only send them to trusted third parties over secure and private channels.

## Guidelines for users
✔ Specify the precise Fahrenheit version you are using.

✔ Specify all mods and third-party tools you use.

✔ Carefully follow the modder's instructions on which Fahrenheit versions are supported.

✔ Provide crash dumps and logs. **We cannot** address reports which do not include this information.

❌ **Do not** report errors with unofficial or customized versions of the game or Fahrenheit. We cannot and will not help you.

> [!TIP]
> You can have multiple installations of Fahrenheit on a system. They are all self-contained.
>
> Thus, you can always continue enjoying your existing setups while you wait for mods to be updated.

## For modders
You may request **crash logs**, **crash dumps**, and **per-module logs** from users to analyze errors.

Crash logs contain:
- An exception context, including all registers.
- A stack trace including managed and native frames.
- A list of all loaded modules at fault time.

> [!IMPORTANT]
> Dispose of crash logs and dumps as soon as is practical after diagnosing the issue.

## Stage 0 "external debugger" mode
Stage 0, for use in development and interoperability with certain software, has an `--extdbg` command-line switch.

This disables its integrated debugger and crash reporting tools. You **must not** use this switch in production.

> [!IMPORTANT]
> You **will not receive any assistance** with errors encountered while this switch is active.
> 
> This mode may be removed or altered in the future without warning.

## Guidelines for modders
✔ Clearly inform users which Fahrenheit version(s) your mod supports.

✔ Check the Fahrenheit release notes to determine whether any API changes affect your mod.

✔ Reach out when you have problems updating your mod, concerns about API deprecation, or a feature request.

❌ **Do not** install your own exception handlers (SEH/VEH), or devise separate or alternate error reporting systems.

❌ **Do not** use the `--extdbg` switch in production, or advise your users to use it.
