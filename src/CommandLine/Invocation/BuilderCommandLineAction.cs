// -----------------------------------------------------------------------
// <copyright file="BuilderCommandLineAction.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine.Invocation;

/// <summary>
/// The builder action.
/// </summary>
public static class BuilderCommandLineAction
{
    private static readonly Collections.Concurrent.ConcurrentDictionary<(Command, Type, Type), Configurer> Configures = [];

    /// <summary>
    /// Sets the actions.
    /// </summary>
    /// <typeparam name="TBuilder">The type of builder.</typeparam>
    /// <typeparam name="TInstance">The type of instance.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="createInstance">The instance.</param>
    /// <param name="configure">The action to configure the builder.</param>
    public static void SetActions<TBuilder, TInstance>(Command command, Func<TBuilder, TInstance> createInstance, Action<ParseResult?, TBuilder> configure)
        where TBuilder : new() => SetActions(command, static _ => new TBuilder(), createInstance, configure);

    /// <summary>
    /// Sets the actions.
    /// </summary>
    /// <typeparam name="TBuilder">The type of builder.</typeparam>
    /// <typeparam name="TInstance">The type of instance.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="createBuilder">The function to create the builder.</param>
    /// <param name="buildInstance">The build the instance.</param>
    /// <param name="configure">The action to configure the builder.</param>
    public static void SetActions<TBuilder, TInstance>(Command command, Func<ParseResult?, TBuilder> createBuilder, Func<TBuilder, TInstance> buildInstance, Action<ParseResult?, TBuilder> configure) => SetActions(command, createBuilder, buildInstance, configure, create => InstanceCommandLineAction.RegisterInstance(command, create));

    /// <summary>
    /// Sets the actions.
    /// </summary>
    /// <typeparam name="TBuilder">The type of builder.</typeparam>
    /// <typeparam name="TInstance">The type of instance.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="createBuilder">The function to create the builder.</param>
    /// <param name="buildInstance">The build the instance.</param>
    /// <param name="configure">The action to configure the builder.</param>
    /// <param name="beforeInvoke">The action to call before invoking the nested action.</param>
    /// <param name="afterInvoke">The action to call after invoking the nested action.</param>
    public static void SetActions<TBuilder, TInstance>(Command command, Func<ParseResult?, TBuilder> createBuilder, Func<TBuilder, TInstance> buildInstance, Action<ParseResult?, TBuilder> configure, Action<ParseResult, TInstance> beforeInvoke, Action<ParseResult, TInstance> afterInvoke) => SetActions(command, createBuilder, buildInstance, configure, create =>
    {
        InstanceCommandLineAction.RegisterInstance(command, create);
        SetActions(command, beforeInvoke, afterInvoke);

        static void SetActions(Command command, Action<ParseResult, TInstance> beforeInvoke, Action<ParseResult, TInstance> afterInvoke)
        {
            command.Action = new NestedSynchronousCommandLineAction(command.Action, CreateAction(beforeInvoke), CreateAction(afterInvoke));

            foreach (var subCommand in command.Children.OfType<Command>())
            {
                SetActions(subCommand, beforeInvoke, afterInvoke);
            }

            static Action<ParseResult> CreateAction(Action<ParseResult, TInstance> action)
            {
                return (parseResult) => InvokeAction(parseResult, action);

                static void InvokeAction(ParseResult parseResult, Action<ParseResult, TInstance> action)
                {
                    action(parseResult, InstanceCommandLineAction.GetInstance<TInstance>(parseResult)!);
                }
            }
        }
    });

    /// <summary>
    /// Sets the actions.
    /// </summary>
    /// <typeparam name="TBuilder">The type of builder.</typeparam>
    /// <typeparam name="TInstance">The type of instance.</typeparam>
    /// <param name="command">The command.</param>
    /// <param name="createBuilder">The function to create the builder.</param>
    /// <param name="buildInstance">The build the instance.</param>
    /// <param name="configure">The action to configure the builder.</param>
    /// <param name="beforeInvoke">The action to call before invoking the nested action.</param>
    /// <param name="afterInvoke">The action to call after invoking the nested action.</param>
    public static void SetActions<TBuilder, TInstance>(Command command, Func<ParseResult?, TBuilder> createBuilder, Func<TBuilder, TInstance> buildInstance, Action<ParseResult?, TBuilder> configure, Func<ParseResult, TInstance, CancellationToken, Task> beforeInvoke, Func<ParseResult, TInstance, CancellationToken, Task> afterInvoke) => SetActions(command, createBuilder, buildInstance, configure, create =>
    {
        InstanceCommandLineAction.RegisterInstance(command, create);
        SetActions(command, beforeInvoke, afterInvoke);

        static void SetActions(Command command, Func<ParseResult, TInstance, CancellationToken, Task> beforeInvoke, Func<ParseResult, TInstance, CancellationToken, Task> afterInvoke)
        {
            command.Action = new NestedAsynchronousCommandLineAction(command.Action, CreateAction(beforeInvoke), CreateAction(afterInvoke));

            foreach (var subCommand in command.Children.OfType<Command>())
            {
                SetActions(subCommand, beforeInvoke, afterInvoke);
            }

            static Func<ParseResult, CancellationToken, Task> CreateAction(Func<ParseResult, TInstance, CancellationToken, Task> func)
            {
                return (parseResult, cancellationToken) => InvokeAction(parseResult, cancellationToken, func);

                static Task InvokeAction(ParseResult parseResult, CancellationToken cancellationToken, Func<ParseResult, TInstance, CancellationToken, Task> func)
                {
                    return func(parseResult, InstanceCommandLineAction.GetInstance<TInstance>(parseResult)!, cancellationToken);
                }
            }
        }
    });

    private static void SetActions<TBuilder, TInstance>(Command command, Func<ParseResult?, TBuilder> createBuilder, Func<TBuilder, TInstance> buildInstance, Action<ParseResult?, TBuilder> configure, Action<Func<ParseResult?, TInstance>> setAction)
    {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_0_OR_GREATER || NET472_OR_GREATER
        _ = Configures.AddOrUpdate(
            (command, typeof(TBuilder), typeof(TInstance)),
            static (key, state) =>
            {
                var configurer = new Configurer();
                configurer.Add(state.Configure);
                state.SetAction(parseResult => Create(parseResult, key.Item1, state.CreateBuilder, state.BuildInstance));
                return configurer;
            },
            static (_, configurer, state) =>
            {
                configurer.Add(state.Configure);
                return configurer;
            },
            (CreateBuilder: createBuilder, BuildInstance: buildInstance, Configure: configure, SetAction: setAction));
#else
        _ = Configures.AddOrUpdate(
            (command, typeof(TBuilder), typeof(TInstance)),
            key =>
            {
                var configurer = new Configurer();
                configurer.Add(configure);
                setAction(parseResult => Create(parseResult, key.Item1, createBuilder, buildInstance));
                return configurer;
            },
            (_, configurer) =>
            {
                configurer.Add(configure);
                return configurer;
            });
#endif

        static TInstance Create(ParseResult? parseResult, Command command, Func<ParseResult?, TBuilder> createBuilder, Func<TBuilder, TInstance> buildInstance)
        {
            var builder = createBuilder(parseResult);
            if (Configures.TryGetValue((command, typeof(TBuilder), typeof(TInstance)), out var configurer))
            {
                configurer.Configure(parseResult, builder);
            }

            return buildInstance(builder);
        }
    }

    private sealed class Configurer
    {
        private readonly List<Action<ParseResult?, object?>> actions = [];

        public void Add<T>(Action<ParseResult?, T> action) => this.actions.Add((parseResult, obj) =>
        {
            if (obj is T t)
            {
                action(parseResult, t);
            }
        });

        public void Configure(ParseResult? parseResult, object? obj)
        {
            foreach (var action in this.actions)
            {
                action(parseResult, obj);
            }
        }
    }
}