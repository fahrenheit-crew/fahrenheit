# Error reporting guide

Fahrenheit handles crash detection and dump collection for users and modders through its "Stage 0" launcher.

## Stage 0 error reporting
When your game crashes, Stage 0 will display or create the following:
- An exception context, including all registers.
- A stack trace including managed and native frames.
- A core dump.

Combined with per-module logs, this information allows developers and modders to effectively assess and fix issues.

The core dump may be found in the [`crash`](../design/install-structure.md#crash) folder of your Fahrenheit installation.

The module logs may be found in the [`logs`](../design/install-structure.md#logs) folder of your Fahrenheit installation.

The stack trace and exception context will be printed to console.

## Stage 0 "external debugger" mode
Stage 0, for use in development and interoperability with certain software, features an `--extdbg` 
command-line switch which disables its integrated debugger and crash reporting facilities.

You **must not** use this switch in production.

Users and modders **will not receive any assistance** with issues encountered while this switch is active.

> [!IMPORTANT]
> This mode may be removed or altered in the future without advance warning.

## For users
When reporting an issue, you will be asked to submit the stack trace and core dump.

Please understand that **we cannot** address reports which do not include this information.

> [!IMPORTANT]
> The first time you crash, Stage 0 will have to retrieve symbols from the Microsoft and Proton
> symbol servers. This can take up to 15-20 seconds, during which time it may look frozen. Allow it to finish.

> [!IMPORTANT]
> Core dumps may contain personally identifiable information. Only send them to 
> trusted third parties over secure and private communication channels.

## For modders
You may request stack traces, core dumps, and per-module logs from users to assess issues.

You **must not**:
- Install your own exception handlers (SEH/VEH) into the process.
- Devise an separate or alternate error reporting system.
- Use the `--extdbg` switch in production, or advise your users to use it.

> [!IMPORTANT]
> Always exchange core dumps over a secure and private communication channel,
> as they may contain users' identifying information. Dispose of them as soon as practical.
