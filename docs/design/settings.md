# Settings

Settings are configurable, persistent, strongly typed values a mod can refer to for configuration.

## Settings API
Settings derive from [`FhSetting<T>`](https://github.com/fahrenheit-crew/fahrenheit/blob/ee0d0f9dc3d8e4ca7315cec3ebc834445721ee05/src/core/settings.cs#L240), where `T` is the type of value they contain.

Fahrenheit offers several basic derivations out of the box.
| Type name                    | Primitive type            |
| ---------------------------- | ------------------------- |
| [`FhSettingToggle`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L409)           | `bool`                                       |
| [`FhSettingNumber`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L344)           | A numeric value                              |
| [`FhSettingEnumChoice<T>`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L426)    | A set of choices initialized at compile-time |
| [`FhSettingDynamicChoice<T>`](https://github.com/fahrenheit-crew/fahrenheit/blob/82dae6eab5d4fdbdc9542fbe997e912baf58776f/src/core/settings.cs#L479) | A set of choices initialized at runtime      |

## Setting providers
To use settings, create a class inheriting [`FhSettingProvider<T>`](https://github.com/fahrenheit-crew/fahrenheit/blob/ee0d0f9dc3d8e4ca7315cec3ebc834445721ee05/src/core/settings.cs#L29), where `T` is the type of your module. See [Modules](modules.md).

You may arrange this class as you deem fit and control the visibility of both it and its individual settings.

For example:
```cs
public class Settings : FhSettingProvider<MyModule> {
    public FhSettingToggle show_some_stuff = new("show_stuff", true);

    internal protected override IEnumerable<FhSetting> get() {
        return [ show_some_stuff ];
    }
}

[FhLoad(FhGameId.FFX)]
public sealed class MyModule : FhModule
// ...
```
There are three requirements for setting providers:
- `FhSettingProvider` **must** be derived by only one class for a given module.
- An instance of that class **must** be created in the module's constructor. See [Startup](startup.md).
- In the `get` method, it **must** return the settings it wishes to expose through the mod configuration UI, in display order.

## The mod configuration UI
At any point, the user may raise the mod configuration UI by pressing F7.

## Toggles (`FhSettingToggle`)

![Preview of a toggle in Fahrenheit's default FF X style.](../assets/setting-toggle-x.png)
![Preview of a toggle in Fahrenheit's default FF X-2 style.](../assets/setting-toggle-x2.png)

## Numeric inputs (`FhSettingNumber`)

![Preview of a numeric input in Fahrenheit's default FF X style.](../assets/setting-number-x.png)
![Preview of a numeric input in Fahrenheit's default FF X-2 style.](../assets/setting-number-x2.png)

## Static and dynamic choices (`FhSettingEnumChoice<T>`, `FhSettingDynamicChoice<T>`)

![Preview of a choice carousel in Fahrenheit's default FF X style.](../assets/setting-choice-x.png)
![Preview of a choice carousel in Fahrenheit's default FF X-2 style.](../assets/setting-choice-x2.png)
