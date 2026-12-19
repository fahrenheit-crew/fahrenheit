// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

using System.Collections;

namespace Fahrenheit;

internal record RegistryKey(FhModule owner, string id) {
    public override string ToString() => $"{owner.ModuleType}:{id}";
}

/// <summary>Represents a runtime-constant registry of values for Fahrenheit's use.</summary>
/// <typeparam name="T">The type of element to register.</typeparam>
public abstract class FhRegistry<T> : IEnumerable<T>
    where T : notnull {

    protected readonly OrderedDictionary<string, T> registry = [];

    protected abstract string get_name();     // => "Fahrenheit Registry"
    protected abstract string get_elem_name();// => "Element"

    /// <summary>Event arguments for <see cref="PostAdd"/>.</summary>
    internal ref struct RegistryEventArgs {
        /// <summary>The key of the added element.</summary>
        public RegistryKey key;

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
    public bool register(FhModule owner, string id, T element) {
        if (FhEnvironment.get_execution_state() != FhExecState.CTOR) {
            throw new Exception("You cannot register elements to registries outside of a module's constructor.");
        }

        RegistryKey key = new(owner, id);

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
    public virtual T get(FhModule owner, string id) {
        RegistryKey key = new(owner, id);

        if (!registry.TryGetValue(key.ToString(), out T? result)) {
            throw new ArgumentException($"{get_elem_name()} '{id}' not found in {get_name()}.");
        }

        return result;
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

public abstract class FhModuleRegistry<T> : FhRegistry<T> where T : FhModule {
    /// <summary>Register a new module to this registry.</summary>
    /// <param name="module">The module to register.</param>
    /// <returns>Whether the operation succeeded.</returns>
    public bool register(T module) {
        return register(module, "module", module);
    }

    public T get(string type_name) {
        if (!registry.TryGetValue($"{type_name}:module", out T? result)) {
            throw new ArgumentException($"{get_elem_name()} '{type_name}:module' not found in {get_name()}.");
        }

        return result;
    }

    internal ImmutableArray<string> get_all_types() {
        return [ .. registry.Keys ];
    }

    public override sealed T get(FhModule owner, string id) {
        return base.get(owner, "module");
    }
}
