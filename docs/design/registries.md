> [!Note]
> This articles mentions features that are planned but not yet implemented.\
> While the base registry types are fully implemented, their usage is limited.\
> Please refer to the [Table of Registries](#table-of-registries) to learn which registries
> are implemented.

# Registries
Fahrenheit provides many registries for various things: items, shops, UIs, etc.\
Registries are available through the `FhRegistries` static class, and are split
between `Common`, `FFX`, and `FFX-2` for organization.

## Registry keys
To register or retrieve an element from a registry, you require a `FhRegistryKey`.\
To obtain a `FhRegistryKey`, use `FhRegistryKey.from_owned(FhModContext owner, string id)`.\
The `owner` argument indicates the mod that owns the ID. The `id` argument is the element's ID.

> [!Note]
> You do not need to register elements to the following registries.\
> They will be automatically registered when the relevant modules are constructed.
> - `FhRegistries.Common.SaveUi`
> - `FhRegistries.Common.SettingsUi`

## Table of Registries
### Common Registries
| Registry Name | Elements |
| -------------| ---------------- |
| SaveUi| Save / Load menu |
| SettingsUi | Settings menu |

### FFX Registries
No registries are currently implemented for Final Fantasy X.

### FFX-2 Registries
No registries are currently implemented for Final Fantasy X-2.
