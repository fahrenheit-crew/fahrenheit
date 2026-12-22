// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

using System.Collections;

namespace Fahrenheit;

internal class FhRegistryKey {
    public readonly string id;

    private FhRegistryKey(string id) {
        this.id = id;
    }

    public static FhRegistryKey from_raw(string id) {
        return new(id);
    }

    public static FhRegistryKey from_owned<TOwner>(string id)
        where TOwner : FhModule {

        return new($"{typeof(TOwner).FullName!}.{id}");
    }

    public override string ToString() => id;
}

/// <summary>Represents a runtime-constant registry of values for Fahrenheit's use.</summary>
/// <typeparam name="T">The type of element to register.</typeparam>
public closed class FhRegistry<T> : IEnumerable<T>
    where T : notnull {

    protected readonly OrderedDictionary<string, T> registry = [];

    /// <summary>Get the registry's name for nicer error messages.</summary>
    protected abstract string get_name(); // => "Fahrenheit Registry"

    /// <summary>Get the name of an element of the registry for nicer error messages.</summary>
    protected abstract string get_elem_name(); // => "Element"

    /// <summary>Event arguments for <see cref="PostAdd"/>.</summary>
    internal ref struct RegistryEventArgs {
        /// <summary>The key of the added element.</summary>
        public FhRegistryKey key;

        /// <summary>The added element.</summary>
        public T element;
    }

    /// <summary>Raised after an element is added to the registry.</summary>
    internal static FhEvent<RegistryEventArgs> PostAdd = new();

    /// <summary>Register a new element to this registry.</summary>
    /// <param name="owner">The owner of the new element. Usually <c>this</c>.</param>
    /// <param name="id">The ID of the new element. Must be unique among elements owned by the same module.</param>
    /// <param name="element">The element to register.</param>
    /// <returns>Whether the operation succeeded.</returns>
    /// <exception cref="Exception">When registration is attempted outside of module construction.</exception>
    public virtual bool register<TOwner>(string id, T element)
        where TOwner : FhModule {

        if (FhEnvironment.get_execution_state() != FhExecState.CTOR) {
            throw new Exception("You cannot register elements to registries outside of a module's constructor.");
        }

        FhRegistryKey key = FhRegistryKey.from_owned<TOwner>(id);

        FhInternal.Log.Info($"Registering '{key}' to {get_name()}...");

        if (!registry.TryAdd(key.ToString(), element)) {
            FhInternal.Log.Error($"{get_elem_name()} '{key}' already registered in {get_name()}.");
            return false;
        }

        RegistryEventArgs e = new() {
            key = key,
            element = element,
        };

        PostAdd.invoke(e);

        FhInternal.Log.Info($"{get_name()}: Added '{key}'");

        return true;
    }

    /// <summary>Obtain an element from the registry.</summary>
    /// <param name="owner">The owner of the element.</param>
    /// <param name="id">The ID of the element.</param>
    /// <returns>The element registered under the given owner and ID.</returns>
    /// <exception cref="ArgumentException">If the requested element has not been registered.</exception>
    public virtual T get<TOwner>(string id)
        where TOwner : FhModule {

        FhRegistryKey key = FhRegistryKey.from_owned<TOwner>(id);

        if (!registry.TryGetValue(key.ToString(), out T? result)) {
            throw new ArgumentException($"{get_elem_name()} '{id}' not found in {get_name()}.");
        }

        return result;
    }

    /// <summary>Attempt to obtain an element from the registry.</summary>
    /// <param name="owner">The owner of the element</param>
    /// <param name="id">The ID of the element.</param>
    /// <param name="element">If found, the element registered under the given owner and ID.</param>
    /// <returns>Whether an element was found.</returns>
    public virtual bool try_get<TOwner>(string id, [NotNullWhen(true)] out T? element)
        where TOwner : FhModule {

        FhRegistryKey key = FhRegistryKey.from_owned<TOwner>(id);

        return registry.TryGetValue(key.ToString(), out element);
    }

    internal ImmutableArray<T> get_all() {
        return [ .. registry.Values ];
    }

    public IEnumerator<T> GetEnumerator() {
        return registry.Values.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() {
        return GetEnumerator();
    }
}

public closed class FhModuleRegistry<T> : FhRegistry<T> where T : FhModule {
    public sealed override bool register<TOwner>(string id, T element) {
        FhInternal.Log.Warning($"Tried to register a module with an id: '{typeof(TOwner).FullName!}.{id}'. Redirecting to not use the id.");
        return register(element);
    }

    public sealed override T get<TOwner>(string id) {
        FhInternal.Log.Warning($"Tried to get a module with an id: '{typeof(TOwner).FullName!}.{id}'. Redirecting to not use the id.");
        return get(typeof(TOwner).FullName!);
    }

    public sealed override bool try_get<TOwner>(string id, [NotNullWhen(true)] out T? module) {
        FhInternal.Log.Warning($"Tried to try_get a module with an id: '{typeof(TOwner).FullName!}.{id}'. Redirecting to not use the id.");
        return try_get(typeof(TOwner).FullName!, out module);
    }

    /// <summary>Register a new module to this registry.</summary>
    /// <param name="owner">The owner of the module.</param>
    /// <param name="module">The module to register.</param>
    /// <returns>Whether the operation succeeded.</returns>
    public bool register(T module) {
        if (FhEnvironment.get_execution_state() != FhExecState.CTOR) {
            throw new Exception("You cannot register elements to registries outside of a module's constructor.");
        }

        FhRegistryKey key = FhRegistryKey.from_raw(module.GetType().FullName!);

        FhInternal.Log.Info($"Registering '{key}' to {get_name()}...");

        if (!registry.TryAdd(key.ToString(), module)) {
            FhInternal.Log.Error($"{get_elem_name()} '{key}' already registered in {get_name()}.");
            return false;
        }

        RegistryEventArgs e = new() {
            key = key,
            element = module,
        };

        PostAdd.invoke(e);

        FhInternal.Log.Info($"{get_name()}: Added '{key}'");

        return true;
    }

    public T get(string type) {
        return registry[type];
    }

    public bool try_get(string type, [NotNullWhen(true)] out T? module) {
        return registry.TryGetValue(type, out module);
    }

    internal ImmutableArray<string> get_all_types() {
        return [ .. registry.Keys ];
    }
}
