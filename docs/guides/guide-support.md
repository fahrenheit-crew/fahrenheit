# Support and versioning guide
This guide elaborates on Fahrenheit's versioning, and what you can expect support for.

## Supported game versions
Fahrenheit only works with **genuine, original Steam and GOG copies** of the [Final Fantasy X/X-2 HD Remaster](https://store.steampowered.com/app/359870/).

We offer **no support**, and provide **no guarantee of functionality** for any other variants of this game.

> [!IMPORTANT]
> Fahrenheit does not check the game's version or provenance. However, it relies on the game binary's _exact_ layout.
>
> Thus, any modified binaries will naturally cause errors that we **cannot** and **will not** fix.

## Fahrenheit versioning and support
Fahrenheit follows a modified [semantic versioning](https://semver.org/) scheme as follows:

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

The following table shows the supported game versions for each version of Fahrenheit.

| Fahrenheit version | Steam                                             | GOG                          |
| ------------------ | ------------------------------------------------- | ---------------------------- |
| <= `1.0.0-alpha11` | Mar 27, 2019 (manifest  ID `553332685512943283`)  | Unsupported                  |
| `1.x`              | Oct 1, 2026 (manifest  ID `1235377778411650212`)  | Dec 11, 2026 (`1.0 GOG v1`)  |

Support is typically only provided for the latest Fahrenheit and game version. We do not backport fixes except in exceptional circumstances.
