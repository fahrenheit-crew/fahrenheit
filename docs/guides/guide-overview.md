# Feature overview guide
Fahrenheit is not just a loader, but a batteries-included framework for modding the games.

It extends or replaces several game systems. This is a quick overview of them.

## Integrated external file loader
Fahrenheit comes with an in-built external file loader.

It overrides [ffgriever's standalone External File Loader](https://www.nexusmods.com/finalfantasyxx2hdremaster/mods/150), and offers the following added features:
- You can load files from the currently inactive game. This means you can use FF X-2 assets in FF X, and vice versa.
- The path prefix is simplified from `../../..` to `/`.

By adding files to the [`efl`](../design/mod-structure.md#efl) folder of your project, they will automatically replace applicable game files.

Conflicts between data files are resolved in load order, just like conflicts between hooks.

> [!TIP]
> Mods in the old EFL format can usually be converted through the `Import Legacy EFL Mod` command in the mod manager.
>
> **We recommend modders also publish in Fahrenheit format.** See [Mod distribution](../design/mod-distribution.md) and [Manifests](../design/manifests.md).

## Mod settings
Fahrenheit has an integrated system for mod settings, letting users adjust functionality directly at runtime. See [Settings](../design/settings.md).

Out of the box, you can pick between two hand-crafted interfaces inspired by the games' default designs.

| ![Fahrenheit's FF X inspired setting system style.](../assets/preview-setting-x.jpg) | ![Fahrenheit's FF X-2 inspired setting system style.](../assets/preview-setting-x2.jpg) |
|-|-|

## Improved save system
Fahrenheit replaces the game's default save/load screen and system. It fixes a myriad bugs and adds new features:
- You can now have unlimited named sets of 100 saves each.
- You can now use the mouse to properly control the save/load interface.
- All save data attributes can now be used for display purposes instead of just the header.
- The party formations in both games now display correctly, including creatures in FF X-2 and Seymour in FF X.
- Character names in languages other than the active one now display properly.

Your saves will be stored under your Fahrenheit installation's `saves` folder for easy travel between systems.

As with settings, you can pick between two hand-crafted interfaces inspired by the games' default designs.

You can also devise your own customized save/load interfaces.

| ![Fahrenheit's default save/load system styles in FF X.](../assets/preview-save-x.png) | ![Fahrenheit's default save/load system styles in FF X-2.](../assets/preview-save-x2.png) |
|-|-|
