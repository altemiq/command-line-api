// -----------------------------------------------------------------------
// <copyright file="CommandExtensions.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine;

/// <summary>
/// Extension methods for setting the action invoked by a <see cref="Command"/>, with optional hooks.
/// </summary>
/// <remarks>
/// <para>
/// These mirror the <see cref="Command"/> action overloads, adding optional hooks invoked immediately before
/// and after the action, so hooks can be added without needing to know about the nested action types.
/// </para>
/// <para>
/// When either hook is supplied the command's action is wrapped, so hooks layer: the wrapped action runs
/// inside any hooks already present on the command.
/// </para>
/// </remarks>
public static class CommandExtensions
{
    /// <content><see cref="Command"/> extensions.</content>
    /// <param name="command">The command.</param>
    extension(Command command)
    {
        /// <summary>
        /// Sets a synchronous action, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        public void SetAction(Action<ParseResult> action, Action<ParseResult>? beforeInvoke = null, Action<ParseResult>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedSynchronousCommandLineAction(command.Action, beforeInvoke ?? NoOp, afterInvoke ?? NoOp);
            }
        }

        /// <summary>
        /// Sets a synchronous action, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        public void SetAction(Action<ParseResult> action, Func<ParseResult, CancellationToken, Task>? beforeInvoke = null, Func<ParseResult, CancellationToken, Task>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, beforeInvoke ?? NoOp, afterInvoke ?? NoOp);
            }
        }

        /// <summary>
        /// Sets a synchronous action returning an exit code, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke, returning the exit code.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        public void SetAction(Func<ParseResult, int> action, Action<ParseResult>? beforeInvoke = null, Action<ParseResult>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedSynchronousCommandLineAction(command.Action, beforeInvoke ?? NoOp, afterInvoke ?? NoOp);
            }
        }

        /// <summary>
        /// Sets a synchronous action returning an exit code, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke, returning the exit code.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        public void SetAction(Func<ParseResult, int> action, Func<ParseResult, CancellationToken, Task>? beforeInvoke = null, Func<ParseResult, CancellationToken, Task>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, beforeInvoke ?? NoOp, afterInvoke ?? NoOp);
            }
        }

        /// <summary>
        /// Sets an asynchronous action, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        public void SetAction(Func<ParseResult, CancellationToken, Task> action, Action<ParseResult>? beforeInvoke = null, Action<ParseResult>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, Wrap(beforeInvoke) ?? NoOp, Wrap(afterInvoke) ?? NoOp);
            }
        }

        /// <summary>
        /// Sets an asynchronous action, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        public void SetAction(Func<ParseResult, CancellationToken, Task> action, Func<ParseResult, CancellationToken, Task>? beforeInvoke = null, Func<ParseResult, CancellationToken, Task>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, beforeInvoke ?? NoOp, afterInvoke ?? NoOp);
            }
        }

        /// <summary>
        /// Sets an asynchronous action, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public void SetAction(Func<ParseResult, Task> action, Action<ParseResult>? beforeInvoke = null, Action<ParseResult>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, Wrap(beforeInvoke) ?? NoOp, Wrap(afterInvoke) ?? NoOp);
            }
        }

        /// <summary>
        /// Sets an asynchronous action, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public void SetAction(Func<ParseResult, Task> action, Func<ParseResult, CancellationToken, Task>? beforeInvoke = null, Func<ParseResult, CancellationToken, Task>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, beforeInvoke ?? NoOp, afterInvoke ?? NoOp);
            }
        }

        /// <summary>
        /// Sets an asynchronous action returning an exit code, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke, returning the exit code.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public void SetAction(Func<ParseResult, Task<int>> action, Action<ParseResult>? beforeInvoke = null, Action<ParseResult>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, Wrap(beforeInvoke) ?? NoOp, Wrap(afterInvoke) ?? NoOp);
            }
        }

        /// <summary>
        /// Sets an asynchronous action returning an exit code, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke, returning the exit code.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public void SetAction(Func<ParseResult, Task<int>> action, Func<ParseResult, CancellationToken, Task>? beforeInvoke = null, Func<ParseResult, CancellationToken, Task>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, beforeInvoke ?? NoOp, afterInvoke ?? NoOp);
            }
        }

        /// <summary>
        /// Sets an asynchronous action returning an exit code, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke, returning the exit code.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        public void SetAction(Func<ParseResult, CancellationToken, Task<int>> action, Action<ParseResult>? beforeInvoke = null, Action<ParseResult>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, Wrap(beforeInvoke) ?? NoOp, Wrap(afterInvoke) ?? NoOp);
            }
        }

        /// <summary>
        /// Sets an asynchronous action returning an exit code, with optional hooks.
        /// </summary>
        /// <param name="action">The action to invoke, returning the exit code.</param>
        /// <param name="beforeInvoke">An optional hook invoked before the action.</param>
        /// <param name="afterInvoke">An optional hook invoked after the action.</param>
        /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
        public void SetAction(Func<ParseResult, CancellationToken, Task<int>> action, Func<ParseResult, CancellationToken, Task>? beforeInvoke = null, Func<ParseResult, CancellationToken, Task>? afterInvoke = null)
        {
            command.SetAction(action);
            if (beforeInvoke is not null || afterInvoke is not null)
            {
                command.Action = new Invocation.NestedAsynchronousCommandLineAction(command.Action, beforeInvoke ?? NoOp, afterInvoke ?? NoOp);
            }
        }
    }

    private static Func<ParseResult, CancellationToken, Task>? Wrap(Action<ParseResult>? action)
    {
        if (action is null)
        {
            return null;
        }

        return (parseResult, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            action(parseResult);
            return Task.CompletedTask;
        };
    }

#pragma warning disable S1172, SA1313
    private static void NoOp(ParseResult _)
    {
        // Intentionally empty; this is a no-op hook.
    }

    private static Task NoOp(ParseResult _, CancellationToken __) => Task.CompletedTask;
#pragma warning restore S1172, SA1313
}