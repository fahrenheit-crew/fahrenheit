# Settings
Settings are configurable, persistent, strongly typed values a mod can refer to for configuration.

## For users
Raise the mod configuration UI by pressing `F7`.

Settings are saved when the UI closes. Their values are stored in the [config](install-structure.md#config) folder of your Fahrenheit installation.

## For modders
To use settings, create a class inheriting [`FhSettingProvider<T>`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L32), where `T` is the type of your module. See [Modules](modules.md).

You may arrange this class as you deem fit and control the visibility of both it and its individual settings.

For example:
```cs
public class Settings : FhSettingProvider<MyModule> {
    public FhSettingToggle show_some_stuff = new("show_stuff", true);

    internal protected override IEnumerable<FhSetting> get() {
        return [
            show_some_stuff
        ];
    }
}

[FhLoad(FhGameId.FFX)]
public sealed class MyModule : FhModule {
    private readonly Settings _settings = new();
// ...
```
There are three requirements for setting providers:
- `FhSettingProvider` **must** be derived by only one class for a given module.
- An instance of that class **must** be created in the module's constructor. See [Startup](startup.md).
- In the `get` method, it **must** return the settings it wishes to expose through the mod configuration UI, in display order.

## Settings API
Settings derive from [`FhSetting<T>`](https://github.com/fahrenheit-crew/fahrenheit/blob/ee0d0f9dc3d8e4ca7315cec3ebc834445721ee05/src/core/settings.cs#L240), where `T` is the type of value they contain.

Fahrenheit offers several basic derivations out of the box.
| Type name                                                                                                                                            | Primitive type                         |
| ---------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------- |
| [`FhSettingToggle`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L409)           | `bool`                                 |
| [`FhSettingNumber`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L344)           | A numeric value                        |
| [`FhSettingEnumChoice<T>`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L426)    | A set of choices known at compile-time |
| [`FhSettingDynamicChoice<T>`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L479) | A set of choices known at runtime      |

## Setting IDs
Each setting has an ID, which **must be globally unique**.

Each module's settings (the output of its `FhSettingProvider<T>`'s `get` method) are wrapped
in a category whose ID is equal to `{MODULE_FULL_TYPE_NAME}.settings`.

In the following example:
```cs
namespace MyMod;

public class Settings : FhSettingProvider<MyModule> {
    public FhSettingToggle show_some_stuff = new("show_stuff", true);

    internal protected override IEnumerable<FhSetting> get() {
        return [
            show_some_stuff
        ];
    }
}

[FhLoad(FhGameId.FFX)]
public sealed class MyModule : FhModule {
    private readonly Settings _settings = new();
// ...
```

The setting ID of `show_some_stuff` would be `MyMod.MyModule.settings.show_some_stuff`.

> [!IMPORTANT]
> The following localization entries are required to properly display your settings.
> - `{SETTING_ID}.name`
> - `{SETTING_ID}.desc`
>
> For choices, you additionally require:
> - `{SETTING_ID}.values.{VALUE}.name`
>
> See [Localization](localization.md#localization-folder).

## Categories (`FhSettingCategory`)
Categories serve to group related settings and give them an ID prefix.

![Preview of a category in Fahrenheit's default FF X style.](../assets/setting-category-x.png)
![Preview of a category in Fahrenheit's default FF X-2 style.](../assets/setting-category-x2.png)

| Name            | Purpose                                                              |
| --------------- | -------------------------------------------------------------------- |
| `id`            | The category's ID. Prepended to the IDs of all subordinate settings. |

## Toggles (`FhSettingToggle`)
![Preview of a toggle in Fahrenheit's default FF X style.](../assets/setting-toggle-x.png)
![Preview of a toggle in Fahrenheit's default FF X-2 style.](../assets/setting-toggle-x2.png)

### Parameters

| Name            | Purpose                                          |
| --------------- | ------------------------------------------------ |
| `def_value`     | The default value. Must be explicitly specified. |

## Numeric inputs (`FhSettingNumber`)
![Preview of a numeric input in Fahrenheit's default FF X style.](../assets/setting-number-x.png)
![Preview of a numeric input in Fahrenheit's default FF X-2 style.](../assets/setting-number-x2.png)

### Parameters

| Name            | Purpose                                                                                                    |
| --------------- | ---------------------------------------------------------------------------------------------------------- |
| `def_value`     | The default value. Must be explicitly specified.                                                           |
| `min`           | The minimum allowed value.                                                                                 |
| `max`           | The maximum allowed value.                                                                                 |
| `step`          | The amount the number changes by when pressing the left or right arrows.                                   |
| `integers_only` | Whether the setting should only step between integral values.                                              |
| `precision`     | The amount of decimal places that will be visible when rendering. Individual UIs may constrain this value. |

## Static and dynamic choices (`FhSettingEnumChoice<T>`, `FhSettingDynamicChoice<T>`)
Static choices are used to select from `Enum`s. Their choices are equal to the possible values of the enumeration.

Dynamic choices are initialized in the setting's `init` method.

![Preview of a choice carousel in Fahrenheit's default FF X style.](../assets/setting-choice-x.png)
![Preview of a choice carousel in Fahrenheit's default FF X-2 style.](../assets/setting-choice-x2.png)

### Parameters

| Name            | Purpose                                          |
| --------------- | ------------------------------------------------ |
| `def_value`     | The default value. Must be explicitly specified. |
