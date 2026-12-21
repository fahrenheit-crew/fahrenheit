// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit;

/* [fkelava 28/09/26 21:16]
 * To maintain system invariants or permit simplifications in some cases
 * where the system is not correct by construction, we throw as early as practical.
 *
 * An example: we want events to be handled in load order, so we enforce their
 * registration in a module's init(), which executes in load order.
 */

/// <summary>
///     Represents the current phase of Fahrenheit's execution.
///     Used to internally enforce certain system invariants.
/// </summary>
internal enum FhExecState : uint {
    BOOT    = 0, // The load order and manifest are being read. Loading has not yet commenced.
    CTOR    = 1, // Module constructors are running.
    PREINIT = 2, // Module constructors have finished executing. The mod list is now locked, but initializers have not yet run.
    INIT    = 3, // Module initializers are running.
    EXEC    = 4, // Module initializers have finished running. The game is executing.
}

/// <summary>
///     Contains information and controls about the execution state
///     of the game and Fahrenheit alike.
/// </summary>
internal sealed class FhExecution {

    private static uint        _exec_lock;
    private static FhExecState _exec_state;

    /* [fkelava 28/09/26 23:12]
     * https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/variables#96-atomicity-of-variable-references
     * `FhExecState` is an enum with underlying type `uint`, so reads are atomic, but RMW cycles like increment are not. Lock accordingly.
     */

    /// <summary>
    ///     Gets Fahrenheit's current execution state.
    /// </summary>
    internal FhExecState get_state() => _exec_state;

    /// <summary>
    ///     Sets Fahrenheit's current execution state.
    /// </summary>
    /// <remarks>The state must only advance, one state at a time. Otherwise, this method throws.</remarks>
    internal void set_state(FhExecState state) {
        FhExecState previous = Interlocked.Exchange(ref _exec_state, state);

        if (state != (previous + 1)) {
            throw new Exception($"Invalid execution state change ({previous} to {state}). The only valid state change was to {previous + 1}.");
        }
    }

    /* [fkelava 04/10/26 14:42]
     * The execution lock is used while displaying the settings, to avoid the
     * game continuing to execute while the configuration is being changed.
     */

    /// <summary>
    ///     Returns whether the execution lock is asserted.
    /// </summary>
    /// <remarks>While it is, the game's main loop, FMVs, voice and SFX tracks are suspended.</remarks>
    internal bool lock_get() => _exec_lock != 0;

    /// <summary>
    ///     Asserts the execution lock, blocking the game from executing.
    /// </summary>
    /// <remarks>The call must be paired with a call to <see cref="lock_off"/>.</remarks>
    internal void lock_on() {
        if (Interlocked.Increment(ref _exec_lock) == 1) {
            uint ptr_fmv_mgr = FhCall.PhyFMVPlayerManager_GetInstance.fnptr!();
            FhCall.PhyFMVPlayerManager_pauseMovie.fnptr!(ptr_fmv_mgr);

            FhCall.iVoiceSetPaused.fnptr!(1);
            FhCall.iSfxPause      .fnptr!(1);
        }
    }

    /// <summary>
    ///     Releases the execution lock, unblocking the game to continue executing.
    /// </summary>
    /// <remarks>The call must be paired with a call to <see cref="lock_on"/>.</remarks>
    internal void lock_off() {
        if (uint.Max(0, Interlocked.Decrement(ref _exec_lock)) == 0) {
            uint ptr_fmv_mgr = FhCall.PhyFMVPlayerManager_GetInstance.fnptr!();
            FhCall.PhyFMVPlayerManager_pauseMovie.fnptr!(ptr_fmv_mgr);

            FhCall.iVoiceSetPaused.fnptr!(0);
            FhCall.iSfxPause      .fnptr!(0);
        }
    }

}
