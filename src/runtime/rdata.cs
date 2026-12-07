// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

namespace Fahrenheit.Runtime;

/* [fkelava 11/02/26 04:19]
 * In the more modern versions of the remaster, Square wisely normalized the stream prefix to `/`
 * instead of `../../..` - we apply the same fix to the Steam version.
 *
 * While we can intercept anything that even vaguely passes through a path normalizer (see `fileloader.cs`
 * for several examples where we add missing normalization), the game also has hardcoded constant strings
 * with `../../..` prefixes all over `.rdata` that it also never normalizes.
 *
 * We must rewrite them at boot. We temporarily change the memory protection mode for this.
 */

/// <summary>
///     Rewrites buggy constants at boot time to avoid various issues.
/// </summary>
[FhLoad(FhGameId.FFX | FhGameId.FFX2 | FhGameId.FFX2LM)]
public sealed class FhRdataFixModule : FhModule {

    public FhRdataFixModule() { }

    public override bool init(FhModContext mod_context, FileStream global_state_file) {
        return true;
    }

}
