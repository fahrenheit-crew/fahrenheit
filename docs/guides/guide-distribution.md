# Mod distribution guide
Briefly explains how to properly package a mod for use with Fahrenheit.

## Packaging SDK-based mods
If you are using the [template mod](https://github.com/fahrenheit-crew/fh-mods-template) build system:
- Navigate to `artifacts/deploy`, then `dbg` or `rel` depending on build type.
- Open the `mods` folder.
- You will see a subfolder whose name is equal to your mod ID.
- Create a ZIP archive of that subfolder.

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

Otherwise, you must create an equivalent structure manually.

> [!TIP]
> We strongly recommend you use the template mod's build system.
>
> You can do so by copying its `Directory.Build.props` and `Directory.Build.targets`
> files into the root of your repository.

## Packaging pure file-based mods
Create a folder whose name and capitalization are equal to your mod ID, then:
- Place your [manifest](../design/manifests.md) in this folder.
- Place the [`efl`](../design/mod-structure.md#efl) folder in this folder.

Create a ZIP archive of this folder.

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
