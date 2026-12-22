// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

using System.Collections;

namespace Fahrenheit;

public class FhRegistryKey {
    public readonly string id;

    private FhRegistryKey(string id) {
        this.id = id;
    }

    internal static FhRegistryKey from_raw(string id) {
        return new(id);
    }

    public static FhRegistryKey from_owned(FhModContext owner, string id) {
        return new($"{owner.Manifest.Id}.{id}");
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
    /// <param name="key">The registry key of the new element. Must be globally unique.</param>
    /// <param name="element">The element to register.</param>
    /// <returns>Whether the operation succeeded.</returns>
    /// <exception cref="Exception">When registration is attempted outside of module construction.</exception>
    public virtual bool register(FhRegistryKey key, T element) {
        if (FhInternal.Execution.get_state() != FhExecState.CTOR) {
            throw new Exception("You cannot register elements to registries outside of a module's constructor.");
        }

        FhInternal.Log.Info($"Registering '{key}' to {get_name()}...");

        if (!registry.TryAdd(key.ToString(), element)) {
            FhInternal.Log.Error($"{get_elem_name()} '{key}' already registered in {get_name()}.");
            return false;
        }

        RegistryEventArgs e = new() {
            key     = key,
            element = element,
        };

        PostAdd.invoke(e);

        FhInternal.Log.Info($"{get_name()}: Added '{key}'");

        return true;
    }

    /// <summary>Obtain an element from the registry.</summary>
    /// <param name="key">The registry key of the element.</param>
    /// <returns>The element registered under the given owner and ID.</returns>
    /// <exception cref="ArgumentException">If the requested element has not been registered.</exception>
    public virtual T get(FhRegistryKey key) {
        if (!registry.TryGetValue(key.ToString(), out T? result)) {
            throw new ArgumentException($"{get_elem_name()} '{key}' not found in {get_name()}.");
        }

        return result;
    }

    /// <summary>Attempt to obtain an element from the registry.</summary>
    /// <param name="key">The registry key of the element.</param>
    /// <param name="element">If found, the element registered under the given owner and ID.</param>
    /// <returns>Whether an element was found.</returns>
    public virtual bool try_get(FhRegistryKey key, [NotNullWhen(true)] out T? element) {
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
    public sealed override bool register(FhRegistryKey key, T element) {
        throw new NotSupportedException("Registering with a key is not supported for module registries.");
    }

    public sealed override T get(FhRegistryKey key) {
        throw new NotSupportedException("Retrieving elements with a key is not supported for module registries.");
    }

    public sealed override bool try_get(FhRegistryKey key, [NotNullWhen(true)] out T? element) {
        throw new NotSupportedException("Retrieving elements with a key is not supported for module registries.");
    }

    /// <summary>Register a new module to this registry.</summary>
    /// <param name="owner">The owner of the module.</param>
    /// <param name="module">The module to register.</param>
    /// <returns>Whether the operation succeeded.</returns>
    internal bool register(T module) {
        if (FhInternal.Execution.get_state() != FhExecState.CTOR) {
            throw new Exception("You cannot register elements to registries outside of a module's constructor.");
        }

        FhRegistryKey key = FhRegistryKey.from_raw(module.GetType().FullName!);

        FhInternal.Log.Info($"Registering '{key}' to {get_name()}...");

        if (!registry.TryAdd(key.ToString(), module)) {
            FhInternal.Log.Error($"{get_elem_name()} '{key}' already registered in {get_name()}.");
            return false;
        }

        RegistryEventArgs e = new() {
            key     = key,
            element = module,
        };

        PostAdd.invoke(e);

        FhInternal.Log.Info($"{get_name()}: Added '{key}'");

        return true;
    }

    internal T get(string type) {
        return registry[type];
    }

    internal bool try_get(string type, [NotNullWhen(true)] out T? module) {
        return registry.TryGetValue(type, out module);
    }

    internal ImmutableArray<string> get_all_types() {
        return [ .. registry.Keys ];
    }
}
