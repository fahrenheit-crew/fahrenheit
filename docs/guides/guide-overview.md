# Feature overview guide
This guide is a quick overview of the user-facing features that come included with Fahrenheit.

## Integrated external file loader
Fahrenheit comes with an external file loader in-box.

It overrides [ffgriever's standalone External File Loader](https://www.nexusmods.com/finalfantasyxx2hdremaster/mods/150), and offers the following added features:
- You can load files from the currently inactive game. This means you can use FF X-2 assets in FF X, and vice versa.
- The path prefix is simplified from `../../..` to `/`.

By adding files to the [`efl`](../design/mod-structure.md#efl) folder of your project, they will automatically replace applicable game files.

> [!TIP]
> Mods in the old EFL format can usually be converted through the `Import Mod` command in the mod manager.
>
> We, however, recommend modders also publish in Fahrenheit format. This entails simply writing a manifest. See [Manifests](../design/manifests.md).

## Mod settings
Fahrenheit has an integrated system for mod settings, letting users adjust functionality directly at runtime.

See [Settings](../design/settings.md).

Out of the box, you can pick between two hand-crafted interfaces inspired by the games' default designs.

{IMAGE_X_HERE}
{IMAGE_X2_HERE}

## Improved save system
Fahrenheit replaces the game's default save/load screen and system with an improved, customizable version.

- You can now have unlimited named sets of 100 saves each.
- You can now use the mouse to properly control the save/load interface.
- Creatures in the party formation in FF X-2 now have their icons displayed.

As with settings, you can pick between two hand-crafted interfaces inspired by the games' default designs.

You can also devise your own customized save/load interfaces.

{IMAGE_X_HERE}
{IMAGE_X2_HERE}
