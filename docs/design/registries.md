> [!Note]
> This articles mentions features that are planned but not yet implemented.
>
> Please refer to the [Table of Registries](#table-of-registries) to learn which registries
> are implemented.

# Registries
Fahrenheit provides many registries that allow adding new objects to the game: items, shops, UIs, etc.

Registries are available through the `FhRegistries` static class, and are split
between `Common`, `FFX`, and `FFX2` for organization.

## Registry keys
To register or retrieve an element from a registry, you require a `FhRegistryKey`.

To obtain a `FhRegistryKey`, use `FhRegistryKey.from_owned<TOwner>(string id)`.
- The `TOwner` generic is the type of the module that owns the element.
- The `id` argument is the element's ID.

> [!Note]
> You do not need to register elements to the following registries.
> - `FhRegistries.Common.SaveUi`
> - `FhRegistries.Common.SettingsUi`
>
> Constructing the appropriate module type will automatically register it.

## Table of Registries
### `Common` Registries
| Registry Name | Elements         |
| ------------- | ---------------- |
| `SaveUi`      | Save / Load menu |
| `SettingsUi`  | Settings menu    |

### `FFX` Registries
No registries are currently implemented for Final Fantasy X.

### `FFX2` Registries
No registries are currently implemented for Final Fantasy X-2.
