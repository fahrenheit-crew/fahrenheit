# Mod distribution guide
Briefly explains how to properly package a mod for use with Fahrenheit.

## Packaging SDK-based mods
The intended structure is:
```
{MOD_ID}.zip
└─ {MOD_ID}
    ├─ `lang`      (if applicable)
    ├─ `efl`       (if applicable)
    ├─ `resources` (if applicable)
    ├─ {MOD_ID}.manifest.json
    ├─ {MOD_ID}.deps.json
    ├─ {MOD_ID}.runtimeconfig.json
    ├─ {MOD_ID}.dll
    └─ {MOD_ID}.pdb
```

If you are using the [template mod](https://github.com/fahrenheit-crew/fh-mods-template) build system:
- Navigate to `artifacts/deploy`, then `dbg` or `rel` depending on build type.
- Open the `mods` folder.
- You will see a subfolder whose name is equal to your mod ID.
- Create a ZIP archive of that subfolder.

Otherwise, you must create an equivalent structure manually.

> [!TIP]
> We strongly recommend you use the template mod's build system.
>
> You can do so by copying its `Directory.Build.props` and `Directory.Build.targets`
> files into the root of your repository.

> [!IMPORTANT]
> **Do not** distribute Fahrenheit itself or any Fahrenheit DLL with your mod.
>
> This is not only unsupported, but will break the user's setup.

## Packaging pure file-based mods
The intended structure is:
```
{MOD_ID}.zip
└─ {MOD_ID}
    ├── `efl`
    │   ├─ `x`
    │   │   └─ (...)
    │   └─ `x2`
    │       └─ (...)
    └─ {MOD_ID}.manifest.json
```

Create a folder whose name and capitalization are equal to your mod ID, then:
- Place your manifest in it. See [Manifests](../design/manifests.md).
- Place the [`efl`](../design/mod-structure.md#efl) folder in it.
- Create a ZIP archive of it.
