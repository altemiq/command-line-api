// -----------------------------------------------------------------------
// <copyright file="InstanceRegistry.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine.Invocation;

/// <summary>
/// A side table of instance registrations, keyed by command and instance type.
/// </summary>
/// <remarks>
/// This allows instance registration to be order-independent: registrations made
/// before or after a command's action is set are all honoured, because instance
/// retrieval consults this registry rather than relying solely on the action chain.
/// </remarks>
internal static class InstanceRegistry
{
    private static readonly Collections.Concurrent.ConcurrentDictionary<(Command, Type), Registration> Registrations = [];

    /// <summary>
    /// Gets the registration for the specified command and instance type, adding it if it does not already exist.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="instanceType">The type of the instance.</param>
    /// <returns>The registration.</returns>
    internal static Registration GetOrAdd(Command command, Type instanceType) => Registrations.GetOrAdd((command, instanceType), static _ => new Registration());

    /// <summary>
    /// Tries to get the registration for the specified command and instance type.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="instanceType">The type of the instance.</param>
    /// <param name="registration">The registration.</param>
    /// <returns>Whether the registration was found.</returns>
    internal static bool TryGet(Command command, Type instanceType, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Registration? registration)
    {
        registration = default;
        while (command is not null && !Registrations.TryGetValue((command, instanceType), out registration))
        {
            command = command.Parents.OfType<Command>().FirstOrDefault();
        }

        return registration is not null;
    }

    /// <summary>
    /// A registration of an instance factory and its associated hooks.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="Registration"/> class.
    /// </remarks>
    internal sealed class Registration
    {
        private readonly object gate = new();
        private Func<ParseResult?, object?>? factory;
        private object? instance;
        private bool instanceCreated;

        /// <summary>
        /// Sets the instance factory; the last registration wins.
        /// </summary>
        /// <param name="factory">The factory to create the instance.</param>
        internal void SetFactory(Func<ParseResult?, object?> factory)
        {
            lock (this.gate)
            {
                this.factory = factory;
                this.instance = null;
                this.instanceCreated = false;
            }
        }

        /// <summary>
        /// Sets the instance factory; the last registration wins.
        /// </summary>
        /// <typeparam name="TInstance">The type of instance.</typeparam>
        /// <param name="factory">The factory to create the instance.</param>
        internal void SetFactory<TInstance>(Func<ParseResult?, TInstance?> factory)
        {
            lock (this.gate)
            {
                this.factory = (parseResult) => factory(parseResult);
                this.instance = null;
                this.instanceCreated = false;
            }
        }

        /// <summary>
        /// Gets the instance, creating it once via the registered factory.
        /// </summary>
        /// <param name="parseResult">The parse result.</param>
        /// <returns>The instance.</returns>
        internal object? GetOrCreateInstance(ParseResult? parseResult)
        {
            lock (this.gate)
            {
                if (!this.instanceCreated)
                {
                    this.instanceCreated = true;
                    this.instance = this.factory?.Invoke(parseResult);
                }

                return this.instance;
            }
        }
    }
}