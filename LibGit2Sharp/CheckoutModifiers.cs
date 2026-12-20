using System;

namespace LibGit2Sharp
{
    /// <summary>
    /// Options controlling Checkout behavior.
    /// </summary>
    [Flags]
    public enum CheckoutModifiers
    {
        /// <summary>
        /// No checkout flags - use default behavior.
        /// </summary>
        None = 0,

        /// <summary>
        /// Proceed with checkout even if the index or the working tree differs from HEAD.
        /// This will throw away local changes.
        /// </summary>
        Force,

        /// <summary>
        /// Leave in-use directories in place when they cannot be removed after their contents are removed.
        /// This does not ignore failures to remove files.
        /// </summary>
        SkipLockedDirectories,
    }
}
