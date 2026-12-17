// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit;

using UserInterfaces = Dictionary          <string, FhSettingsUi>;
using ModuleSettings = ConcurrentDictionary<Type,   FhSettingData>;

/// <summary>
///     Pairs a setting category with data
///     to control its persistence and rendering.
/// </summary>
internal sealed record FhSettingData(
    string             settings_path,
    FhSettingsCategory settings
) {
    /// <summary>
    ///     Marks that a <see cref="FhSettingReference{T}"/>
    ///     has taken over displaying the associated setting category.
    /// </summary>
    internal bool ref_active = false;
}

/// <summary>
///     Declares the settings provided by <typeparamref name="T"/>.
/// </summary>
/// <remarks>
///     Only one provider may exist for any given module. It must be instantiated in that module's constructor.
/// </remarks>
public abstract class FhSettingProvider<T> where T : FhModule {
    public FhSettingProvider() {
        FhInternal.Settings.register_provider<T>(this);
    }

    /// <summary>
    ///     Returns the settings the module wishes to expose through
    ///     the mod settings UI, in display order.
    /// </summary>
    internal protected abstract IEnumerable<FhSetting> get();
}

/// <summary>
///     Carries out setting-related operations.
/// </summary>
internal sealed class FhSettings {
    private readonly UserInterfaces _uis      = [];
    private readonly ModuleSettings _settings = [];

    /// <summary>Get the settings UI associated with the given ID.</summary>
    /// <param name="id">The ID of the desired UI.</param>
    /// <param name="ui">The UI with the given ID.</param>
    /// <returns>Whether the operation succeeded.</returns>
    internal bool get_ui(string id, [NotNullWhen(true)] out FhSettingsUi? ui) {
        return _uis.TryGetValue(id, out ui);
    }

    /// <summary>Register a new settings UI for selection by the user.</summary>
    /// <param name="ui">The new UI to register.</param>
    public void register_ui(FhSettingsUi ui) {
        if (FhEnvironment.get_execution_state() != FhExecState.INIT) {
            throw new InvalidOperationException("Tried to register settings UI outside of module initialization.");
        }

        _uis[ui.ModuleType] = ui;
    }

    /// <summary>
    ///     Registers a given module's settings for display.
    /// </summary>
    /// <param name="provider">The <see cref="FhSettingProvider{T}"/> for the module.</param>
    internal void register_provider<T>(FhSettingProvider<T> provider) where T : FhModule {
        if (FhEnvironment.get_execution_state() != FhExecState.CTOR) {
            throw new Exception($"{nameof(FhSettingProvider<>)} may only be instantiated in a module constructor.");
        }

        Type          module_type     = typeof(T);
        FhSettingData module_settings = new(
            settings_path: "", // We'll fill in the path in initialize(), when all module constructors have finished running.
            settings:      new FhSettingsCategory($"{module_type.FullName!}.settings", [ .. provider.get() ])
        );

        if (!_settings.TryAdd(module_type, module_settings)) {
            throw new Exception($"Only one {nameof(FhSettingProvider<T>)} can be registered for module {module_type}.");
        }
    }

    /// <summary>
    ///     Prepares settings for persistence.
    /// </summary>
    internal void initialize() {
        foreach (FhModuleContext module_context in FhApi.Mods.get_modules()) {
            Type module_type = module_context.Module.GetType();

            if (!_settings.TryGetValue(module_type, out FhSettingData? sd))
                continue;

            _settings[module_type] = sd with { settings_path = module_context.Paths.GlobalConfigPath };

            _settings[module_type].settings.init();

            if (_settings[module_type].settings.settings.Length == 0) {
                _settings.Remove(module_type, out _);
            }
        }

        load_all();
    }

    /// <summary>
    ///     Attempts to retrieve the settings of the given <paramref name="module"/>.
    /// </summary>
    internal bool try_get_settings(FhModule module, [NotNullWhen(true)] out FhSettingsCategory? settings) {
        settings = null;
        if (!_settings.TryGetValue(module.GetType(), out FhSettingData? sd) || sd.ref_active)
            return false;

        settings = sd.settings;
        return true;
    }

    /// <summary>
    ///     Transfers displaying the settings for <typeparamref name="T"/> to a <see cref="FhSettingReference{T}"/>.
    /// </summary>
    internal bool try_bind_reference<T>([NotNullWhen(true)] out FhSettingsCategory? settings) where T : FhModule {
        settings = null;
        if (!_settings.TryGetValue(typeof(T), out FhSettingData? sd))
            return false;

        settings = sd.settings;
        sd.ref_active = true;

        return true;
    }

    /// <summary>Reads out all settings from disk.</summary>
    internal void load_all() {
        foreach (FhSettingData sd in _settings.Values) {
            try {
                Utf8JsonReader reader = new(File.ReadAllBytes(sd.settings_path));

                reader.enter_json_object();
                sd.settings.load(reader);
            }
            catch (FileNotFoundException) { }
        }
    }

    /// <summary>Persists all settings to disk.</summary>
    internal void save_all() {
        JsonWriterOptions opts = new() {
            Indented   = true,
            IndentSize = 4,
        };

        foreach (FhSettingData sd in _settings.Values) {
            using FileStream file = File.Open(
                sd.settings_path,
                FileMode  .OpenOrCreate,
                FileAccess.ReadWrite,
                FileShare .None
            );

            using Utf8JsonWriter writer = new(file, opts);

            writer.WriteStartObject();
            sd.settings.save(writer);
            writer.WriteEndObject();

            // Truncate the file.
            file.SetLength(writer.BytesCommitted);
        }
    }
}

/// <summary>
///     A configurable value with a unique <paramref name="id"/>.
/// </summary>
/// <remarks>
///     Settings are automatically persisted to disk and exposed through the
///     mod settings UI when provided through an <see cref="FhSettingProvider{T}"/>.
/// </remarks>
public abstract class FhSetting(string id) {
    internal string id = id;

    /// <summary>
    ///     The setting's display name.
    /// </summary>
    /// <remarks>This must be provided in localization data with ID <c>{setting_id}.name</c>.</remarks>
    public string name => FhApi.Localization.localize($"{id}.name");

    /// <summary>
    ///     The setting's description.
    /// </summary>
    /// <remarks>This must be provided in localization data with ID <c>{setting_id}.desc</c>.</remarks>
    public string desc => FhApi.Localization.localize($"{id}.desc");

    internal FhSettingsCategory? parent;
    internal int                 index_in_parent;

    internal virtual void init() { }

    /// <summary>
    ///     Writes out the setting's value to disk through the provided <paramref name="writer"/>.
    /// </summary>
    internal abstract void save(Utf8JsonWriter writer);

    /// <summary>
    ///     Reads the setting's value from disk through the provided <paramref name="reader"/>.
    /// </summary>
    internal abstract void load(Utf8JsonReader reader);
}

/// <summary>
///     A configurable value of type <typeparamref name="T"/> with a unique <paramref name="id"/>.
/// </summary>
/// <remarks>
///     Settings are automatically persisted to disk and exposed through the
///     mod settings UI when provided through an <see cref="FhSettingProvider{T}"/>.
/// </remarks>
public abstract class FhSetting<T>(string id, T defval) : FhSetting(id) {

    public struct SetEventArgs {
        public readonly T old_value;

        public SetEventArgs(T old_value) {
            this.old_value = old_value;
        }
    }

    public readonly FhEvent<SetEventArgs> PostSet = new();

    protected bool disabled = false;

    protected readonly T default_value = defval;
    protected          T value         = defval;

    internal T dirty_value = defval;

    public T get() => value;

    internal virtual void set(T new_value) {
        SetEventArgs args = new(value);

        value = new_value;

        PostSet.invoke(args);
    }

    internal sealed override void save(Utf8JsonWriter writer) {
        writer.WritePropertyName(id);
        JsonSerializer.Serialize(writer, value, FhUtil.InternalJsonOpts);
    }

    internal override void load(Utf8JsonReader reader) {
        /* [fkelava 22/06/26 17:50]
         * A `Utf8JsonReader` is forward-only. Since `try_find_key_and_deserialize` will read
         * as far ahead as necessary to find the key, we need to copy the reader.
         *
         * The same is done by System.Text.Json when necessary. See dotnet/runtime,
         * Read<TValue>(ref Utf8JsonReader, JsonTypeInfo<TValue>) in JsonSerializer.Read.Utf8JsonReader.cs.
         */
        Utf8JsonReader copy = reader;
        if (!copy.try_find_key_and_deserialize(id, out T? loaded_value)) {
            FhInternal.Log.Warning($"failed to load setting {id}");
            return;
        }

        set(loaded_value);
    }
}

/// <summary>An indented group of settings.</summary>
public sealed class FhSettingsCategory : FhSetting {
    internal FhSetting[] settings;
    internal bool        collapsed;

    public FhSettingsCategory(string id, FhSetting[] settings) : base(id) {
        this.settings = settings;
        update_ids(id);
    }

    /// <summary>Prepends the category's ID to all subordinate settings.</summary>
    private void update_ids(string new_prefix) {
        foreach (FhSetting setting in settings) {
            setting.id = $"{new_prefix}.{setting.id}";

            if (setting is FhSettingsCategory category)
                category.update_ids(new_prefix);
        }
    }

    private void update_parents() {
        for (int i = 0; i < settings.Length; i++) {
            settings[i].parent = this;
            settings[i].index_in_parent = i;
        }
    }

    internal override void init() {
        HashSet<string> seen_ids = [];

        foreach (FhSetting setting in settings) {
            if (!seen_ids.Add(setting.id)) {
                throw new Exception($"Setting with duplicate ID found: '{setting.id}'");
            }
        }

        List<FhSetting> non_empty_settings = [];

        foreach (FhSetting setting in settings) {
            setting.init();

            if (setting is not FhSettingsCategory { settings.Length: 0 }) {
                non_empty_settings.Add(setting);
            }
        }

        settings = [ .. non_empty_settings ];

        update_parents();
    }

    internal override void save(Utf8JsonWriter writer) {
        writer.WriteBoolean($"{id}.collapsed", collapsed);
        foreach (FhSetting setting in settings) {
            setting.save(writer);
        }
    }

    internal override void load(Utf8JsonReader reader) {
        Utf8JsonReader copy = reader;
        if (copy.try_find_key_and_deserialize($"{id}.collapsed", out bool is_collapsed)) {
            collapsed = is_collapsed;
        }

        foreach (FhSetting setting in settings) {
            setting.load(reader);
        }
    }
}

/// <summary>A numeric input.</summary>
public class FhSettingNumber : FhSetting<double> {
    public readonly double min;
    public readonly double max;
    public readonly double step;

    public readonly bool integers_only;
    public readonly int  precision;

    /// <summary>Create a new FhSettingNumber.</summary>
    /// <param name="id">The setting's identifier.</param>
    /// <param name="def_value">The default value of the setting.</param>
    /// <param name="min">The smallest accepted number. Defaults to 0.</param>
    /// <param name="max">The biggest accepted number. Defaults to 1.</param>
    /// <param name="step">The amount the arrows increase/decrease the value. Defaults to 1. Set to 0 to disable the arrows.</param>
    /// <param name="integers_only">Whether the setting should only accept integers. Defaults to false.</param>
    /// <param name="precision">How many decimal places should be shown when displaying the number. Defaults to 1. Forced to 0 when <paramref name="integers_only"/>. Cannot exceed 15.</param>
    public FhSettingNumber(
        string id,
        double def_value,
        double min           = 0.0,
        double max           = 1.0,
        double step          = 1.0,
        bool   integers_only = false,
        int    precision     = 1
    ) : base(id, def_value) {
        ArgumentOutOfRangeException.ThrowIfLessThan   (def_value, min);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(def_value, max);

        ArgumentOutOfRangeException.ThrowIfGreaterThan(step, max - min);

        ArgumentOutOfRangeException.ThrowIfLessThan   (precision,  0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(precision, 15);

        if (integers_only) {
            ArgumentOutOfRangeException.ThrowIfEqual(double.IsInteger(min),  false);
            ArgumentOutOfRangeException.ThrowIfEqual(double.IsInteger(max),  false);
            ArgumentOutOfRangeException.ThrowIfEqual(double.IsInteger(step), false);

            precision = 0;
        }

        this.min  = min;
        this.max  = max;
        this.step = step;

        this.integers_only = integers_only;
        this.precision     = precision;
    }

    internal override void set(double new_value) {
        SetEventArgs args = new(value);

        value = double.Clamp(new_value, min, max);

        if (integers_only) {
            value = double.Round(value);
        }

        PostSet.invoke(args);
    }
}

/// <summary>An ON/OFF toggle.</summary>
/// <param name="id">The setting's identifier.</param>
/// <param name="def_value">The default value of the setting.</param>
public class FhSettingToggle(string id, bool def_value) : FhSetting<bool>(id, def_value);

/// <summary>A carousel of options to choose from.</summary>
/// <typeparam name="T">The type of options to choose from.</typeparam>
public abstract class FhSettingChoice<T> : FhSetting<T> {
    protected FhSettingChoice(string id, T def_value) : base(id, def_value) { }

    public abstract ReadOnlySpan<T> get_choice_values();

    public virtual string get_choice_name(T choice) => $"{id}.values.{choice}.name";
    public virtual string get_choice_desc(T choice) => $"{id}.values.{choice}.desc";
}

public abstract class FhSettingEnumChoice(string id, long def_value) : FhSettingChoice<long>(id, def_value);

/// <summary>A carousel of enum members to choose from.</summary>
/// <typeparam name="T">The enum to select a member of.</typeparam>
public sealed class FhSettingEnumChoice<T> : FhSettingEnumChoice
    where T : struct, Enum {

    private static long[] _vals;

    static FhSettingEnumChoice() {
        T[] values = Enum.GetValues<T>();

        _vals = new long[values.Length];

        for (int i = 0; i < values.Length; i++) {
            _vals[i] = Convert.ToInt64(values[i]);
        }
    }

    public FhSettingEnumChoice(string id, T def_value) : base(id, Convert.ToInt64(def_value)) {
        // This will be unnecessary once we can constrain T to be 'closed'
        ArgumentOutOfRangeException.ThrowIfEqual(
            Enum.IsDefined(def_value),
            false,
            nameof(def_value)
        );
    }

    public override ReadOnlySpan<long> get_choice_values() => _vals;

    public new T get() {
        return (T)Enum.ToObject(typeof(T), base.get());
    }

    internal override void set(long new_value) {
        SetEventArgs args = new(value);

        // This will be unnecessary once we can constrain T to be 'closed'

        object new_enum_val = Convert.ChangeType(new_value, Enum.GetUnderlyingType(typeof(T)));

        if (!Enum.IsDefined(typeof(T), new_enum_val)) {
            FhInternal.Log.Error($"Value '{new_value}' rejected as invalid for setting '{id}'. Valid values:");

            foreach (T valid_value in Enum.GetValues<T>()) {
                FhInternal.Log.Error($"  {valid_value}");
            }

            throw new ArgumentOutOfRangeException();
        }

        value = new_value;

        PostSet.invoke(args);
    }
}

public abstract class FhSettingDynamicChoice(string id, object def_value) : FhSettingChoice<object>(id, def_value) {
    internal List<object> choices = [];

    public sealed override ReadOnlySpan<object> get_choice_values() => CollectionsMarshal.AsSpan(choices);

    internal sealed override void set(object new_value) {
        SetEventArgs args = new(value);

        if (!choices.Contains(new_value)) {
            FhInternal.Log.Error($"Value '{new_value}' rejected as invalid for setting '{id}'. Valid values:");

            foreach (object valid_value in choices) {
                FhInternal.Log.Error($"  {valid_value}");
            }

            return;
        }

        value = new_value;

        PostSet.invoke(args);
    }

    internal override void init() {
        choices = [ .. init_choices() ];

        if (choices.Count == 0) {
            throw new ArgumentException($"Dynamic choice setting '{id}' has no valid options.");
        }

        if (!choices.Contains(default_value)) {
            //TODO: Also modify the `default_value`.
            set(choices[0]);
        }
    }

    protected abstract IReadOnlyList<object> init_choices();
}

/// <summary>A carousel of options to choose from. The possible options are initialized after the module construction.</summary>
/// <param name="id">The setting's identifier.</param>
/// <param name="def_value">The default value of the setting.</param>
public abstract class FhSettingDynamicChoice<T>(string id, T def_value) : FhSettingDynamicChoice(id, def_value)
    where T : notnull {

    /*
     * The underlying type of an `FhSettingDynamicChoice` is `object`, which is constrained to `T` here.
     * Loading an `object` returns a `JsonElement`, which will never match the choice's `T`.
     * Hence, we must load a value of type `T` ourselves.
     */
    internal sealed override void load(Utf8JsonReader reader) {
        Utf8JsonReader copy = reader;
        if (!copy.try_find_key_and_deserialize(id, out T? loaded_value)) {
            FhInternal.Log.Warning($"failed to load setting {id}");
            return;
        }

        set(loaded_value);
    }

    public new T get() {
        return (T)base.get();
    }
}
