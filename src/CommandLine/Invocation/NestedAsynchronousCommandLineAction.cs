// -----------------------------------------------------------------------
// <copyright file="NestedAsynchronousCommandLineAction.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine.Invocation;

/// <summary>
/// A nested <see cref="AsynchronousCommandLineAction"/>.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="NestedAsynchronousCommandLineAction"/> class.
/// </remarks>
/// <param name="action">The <see cref="CommandLineAction"/>.</param>
public class NestedAsynchronousCommandLineAction(CommandLineAction? action) : AsynchronousCommandLineAction, INestedCommandLineAction
{
    private readonly Func<CommandLineAction, ParseResult, CancellationToken, Task>? beforeInvoke;
    private readonly Func<CommandLineAction, ParseResult, CancellationToken, Task>? afterInvoke;

    /// <summary>
    /// Initializes a new instance of the <see cref="NestedAsynchronousCommandLineAction"/> class.
    /// </summary>
    /// <param name="action">The <see cref="CommandLineAction"/>.</param>
    /// <param name="beforeInvoke">The action to call before invoking the nested action.</param>
    /// <param name="afterInvoke">The action to call after invoking the nested action.</param>
    public NestedAsynchronousCommandLineAction(CommandLineAction? action, Func<ParseResult, CancellationToken, Task> beforeInvoke, Func<ParseResult, CancellationToken, Task> afterInvoke)
        : this(action)
    {
        this.beforeInvoke = (_, parseResult, cancellationToken) => beforeInvoke(parseResult, cancellationToken);
        this.afterInvoke = (_, parseResult, cancellationToken) => afterInvoke(parseResult, cancellationToken);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NestedAsynchronousCommandLineAction"/> class.
    /// </summary>
    /// <param name="action">The <see cref="System.Action"/>.</param>
    /// <param name="beforeInvoke">The action to call before invoking the nested action.</param>
    /// <param name="afterInvoke">The action to call after invoking the nested action.</param>
    internal NestedAsynchronousCommandLineAction(CommandLineAction? action, Func<CommandLineAction, ParseResult, CancellationToken, Task> beforeInvoke, Func<CommandLineAction, ParseResult, CancellationToken, Task> afterInvoke)
        : this(action)
    {
        this.beforeInvoke = beforeInvoke;
        this.afterInvoke = afterInvoke;
    }

    /// <inheritdoc/>
    public CommandLineAction? Action => action;

    /// <inheritdoc/>
    public CommandLineAction? Nest(CommandLineAction? action) => this.Action is INestedCommandLineAction nested ? nested.Nest(action) : this.NestCore(action);

    /// <inheritdoc/>
    public override async Task<int> InvokeAsync(ParseResult parseResult, CancellationToken cancellationToken = default)
    {
        if (this.beforeInvoke is not null)
        {
            await this.beforeInvoke(this, parseResult, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            if (action is SynchronousCommandLineAction synchronous)
            {
                return synchronous.Invoke(parseResult);
            }

            if (action is AsynchronousCommandLineAction asynchronous)
            {
                return await asynchronous.InvokeAsync(parseResult, cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            if (this.afterInvoke is not null)
            {
                await this.afterInvoke(this, parseResult, cancellationToken).ConfigureAwait(false);
            }
        }

        return 0;
    }

    /// <summary>
    /// Wraps the synchronous action as an asynchronous function.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <returns>The function.</returns>
    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(action))]
    protected static Func<ParseResult, CancellationToken, Task>? Wrap(Action<ParseResult>? action)
    {
        if (action is null)
        {
            return null;
        }

        return (parseResult, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            action.Invoke(parseResult);
            return Task.CompletedTask;
        };
    }

    /// <summary>
    /// The overridable nest creation method.
    /// </summary>
    /// <param name="action">The action.</param>
    /// <returns>The return action.</returns>
    protected virtual CommandLineAction? NestCore(CommandLineAction? action)
    {
        if (action is SynchronousCommandLineAction synchronous)
        {
            return new NestedAsynchronousCommandLineAction(synchronous, this.beforeInvoke!, this.afterInvoke!);
        }

        if (action is AsynchronousCommandLineAction asynchronous)
        {
            return new NestedAsynchronousCommandLineAction(asynchronous, this.beforeInvoke!, this.afterInvoke!);
        }

        return action;
    }
}