# Support and issue reporting guide

This guide elaborates on Fahrenheit's versioning, what you can expect support for, and how to report issues.

## Support
Fahrenheit only works with **genuine, original Steam copies** of the [Final Fantasy X/X-2 HD Remaster](https://store.steampowered.com/app/359870/).

We offer **no support**, and provide **no guarantee of functionality** for any other variants of this game.

> [!IMPORTANT]
> Fahrenheit does not check the game's version or provenance. However, it relies on the game binary's _exact_ layout.
>
> Thus, any modified binaries will naturally cause errors that we **cannot** and **will not** fix.

## Identifying Fahrenheit versions
Fahrenheit follows a modified [semantic versioning](https://semver.org/) scheme.

All publicly released Fahrenheit versions are labeled as follows:

`{GAME_VERSION}.{API_LEVEL}.{HOTFIX}`

The minor version (the "API level") **is not reset** when the game version changes.

> [!IMPORTANT]
> You can read this as follows:
> - A move of the major version means Square Enix updated the game. **All mods will break.**
> - A move of the minor version means we added a feature or changed API. **Some mods may break.**
> - A move of the patch version means we fixed a bug without other behavioral changes. **No mods will break.**
>
> In other words:
> - **Mods are never compatible between major versions**.
> - **Mods may be compatible between minor versions**.
> - **Mods are always compatible between hotfix versions**.

> [!IMPORTANT]
> The major versions/game versions are, in order:
> - `1`: October 1st, 2026 Steam update (manifest ID `1235377778411650212`)

Support is typically only provided for the latest Fahrenheit and game version. We do not backport fixes except in exceptional circumstances.

## For everyone
✔ **Always** specify the precise Fahrenheit version when reporting an issue.

✔ **Always** specify all mods and third-party tools you use when reporting an issue.

❌ **Never** report issues for customized game versions. We will not provide support.

❌ **Never** report issues for customized Fahrenheit versions. We will not provide support.

## For users
✔ **Always** carefully read the modder's instructions on which Fahrenheit version(s) is/are supported, and follow it precisely.

> [!TIP]
> Remember that you can have multiple installations of Fahrenheit on a system. They are all self-contained.
>
> Thus, you can always continue enjoying your existing setups while you wait for mods to be updated.

## For modders
✔ **Always** clearly inform users which Fahrenheit version(s) your mod supports.

✔ **Always** check the Fahrenheit release notes to determine whether any API changes affect your mod.

✔ **Always** reach out when you have issues updating your mod, concerns about API deprecation, or a feature request.

❌ **Never** distribute or rely on customized forks to get around API deprecation.

❌ **Never** rely on internal API or details. It is subject to change without notice.
