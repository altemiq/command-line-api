// -----------------------------------------------------------------------
// <copyright file="InstanceCommandLineAction.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine.Invocation;

/// <summary>
/// The instance action.
/// </summary>
public static class InstanceCommandLineAction
{
    /// <summary>
    /// Registers the <typeparamref name="TInstance"/> factory.
    /// </summary>
    /// <typeparam name="TInstance">The type of instance.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="factory">The factory.</param>
    public static void RegisterInstance<TInstance>(Command command, Func<ParseResult?, TInstance?> factory) =>
        InstanceRegistry.GetOrAdd(command, typeof(TInstance)).SetFactory(factory);

    /// <summary>
    /// Gets the instance from the parse result.
    /// </summary>
    /// <typeparam name="TInstance">The type of instance.</typeparam>
    /// <param name="parseResult">The parse result.</param>
    /// <returns>The instance.</returns>
    public static TInstance? GetInstance<TInstance>(ParseResult parseResult)
    {
        if (InstanceRegistry.TryGet(parseResult.CommandResult.Command, typeof(TInstance), out var registration))
        {
            return (TInstance?)registration.GetOrCreateInstance(parseResult);
        }

        return default;
    }

    /// <summary>
    /// Gets the instance from the command.
    /// </summary>
    /// <typeparam name="TInstance">The type of instance.</typeparam>
    /// <param name="command">The command.</param>
    /// <returns>The instance.</returns>
    public static TInstance? GetInstance<TInstance>(Command command)
    {
        if (InstanceRegistry.TryGet(command, typeof(TInstance), out var registration))
        {
            return (TInstance?)registration.GetOrCreateInstance(default);
        }

        return default;
    }
}