// -----------------------------------------------------------------------
// <copyright file="INestedCommandLineAction.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine.Invocation;

/// <summary>
/// A nested <see cref="Action"/>.
/// </summary>
public interface INestedCommandLineAction
{
    /// <summary>
    /// Gets the action.
    /// </summary>
    CommandLineAction? Action { get; }

    /// <summary>
    /// Nests the command-line <paramref name="action"/>.
    /// </summary>
    /// <param name="action">The action to wrap.</param>
    /// <returns>Either the nested <paramref name="action"/>; or <paramref name="action"/> if it cannot be wrapped.</returns>
    CommandLineAction? Nest(CommandLineAction? action);
}