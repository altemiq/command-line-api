// -----------------------------------------------------------------------
// <copyright file="NestedSynchronousCommandLineAction.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine.Invocation;

/// <summary>
/// A nested <see cref="SynchronousCommandLineAction"/>.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="NestedSynchronousCommandLineAction"/> class.
/// </remarks>
/// <param name="action">The <see cref="System.Action"/>.</param>
public class NestedSynchronousCommandLineAction(CommandLineAction? action) : SynchronousCommandLineAction, INestedCommandLineAction
{
    private readonly Action<CommandLineAction?, ParseResult>? beforeInvoke;
    private readonly Action<CommandLineAction?, ParseResult>? afterInvoke;

    /// <summary>
    /// Initializes a new instance of the <see cref="NestedSynchronousCommandLineAction"/> class.
    /// </summary>
    /// <param name="action">The <see cref="System.Action"/>.</param>
    /// <param name="beforeInvoke">The action to call before invoking the nested action.</param>
    /// <param name="afterInvoke">The action to call after invoking the nested action.</param>
    public NestedSynchronousCommandLineAction(CommandLineAction? action, Action<ParseResult> beforeInvoke, Action<ParseResult> afterInvoke)
        : this(action)
    {
        this.beforeInvoke = (_, parseResult) => beforeInvoke(parseResult);
        this.afterInvoke = (_, parseResult) => afterInvoke(parseResult);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NestedSynchronousCommandLineAction"/> class.
    /// </summary>
    /// <param name="action">The <see cref="System.Action"/>.</param>
    /// <param name="beforeInvoke">The action to call before invoking the nested action.</param>
    /// <param name="afterInvoke">The action to call after invoking the nested action.</param>
    internal NestedSynchronousCommandLineAction(CommandLineAction? action, Action<CommandLineAction?, ParseResult> beforeInvoke, Action<CommandLineAction?, ParseResult> afterInvoke)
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
    public override int Invoke(ParseResult parseResult)
    {
        this.beforeInvoke?.Invoke(this, parseResult);
        try
        {
            if (action is SynchronousCommandLineAction synchronous)
            {
                return synchronous.Invoke(parseResult);
            }

            if (action is AsynchronousCommandLineAction)
            {
                throw new InvalidOperationException();
            }
        }
        finally
        {
            this.afterInvoke?.Invoke(this, parseResult);
        }

        return 0;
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
            return new NestedSynchronousCommandLineAction(synchronous, this.beforeInvoke!, this.afterInvoke!);
        }

        if (action is AsynchronousCommandLineAction asynchronous)
        {
            return new NestedAsynchronousCommandLineAction(asynchronous, Wrap(this.beforeInvoke)!, Wrap(this.afterInvoke)!);
        }

        return action;

        [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(action))]
        static Func<CommandLineAction, ParseResult, CancellationToken, Task>? Wrap(Action<CommandLineAction, ParseResult>? action)
        {
            if (action is null)
            {
                return null;
            }

            return (nestedAction, parseResult, cancellationToken) =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                action.Invoke(nestedAction, parseResult);
                return Task.CompletedTask;
            };
        }
    }
}