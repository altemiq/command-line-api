// -----------------------------------------------------------------------
// <copyright file="SetActionExtensionsTests.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine;

public class CommandExtensionsTests
{
    [Test]
    public async Task SynchronousActionWithHooks()
    {
        Command command = new("command");
        List<string> calls = [];

        command.SetAction(_ => calls.Add("action"), _ => calls.Add("before"), _ => calls.Add("after"));

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(string.Join(",", calls)).IsEqualTo("before,action,after");
    }

    [Test]
    public async Task SynchronousExitCodePropagatesThroughHooks()
    {
        Command command = new("command");

        command.SetAction(_ => 42, _ => { }, _ => { });

        var exitCode = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(exitCode).IsEqualTo(42);
    }

    [Test]
    public async Task AsynchronousActionWithHooks()
    {
        Command command = new("command");
        List<string> calls = [];

        command.SetAction(
            async (_, _) =>
            {
                await Task.CompletedTask;
                calls.Add("action");
            },
            (_, _) =>
            {
                calls.Add("before");
                return Task.CompletedTask;
            },
            (_, _) =>
            {
                calls.Add("after");
                return Task.CompletedTask;
            });

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(string.Join(",", calls)).IsEqualTo("before,action,after");
    }

    [Test]
    public async Task AsynchronousExitCodePropagatesThroughHooks()
    {
        Command command = new("command");

        Func<ParseResult, CancellationToken, Task<int>> action = async (_, _) =>
        {
            await Task.CompletedTask;
            return 42;
        };

        command.SetAction(action, (_, _) => Task.CompletedTask, (_, _) => Task.CompletedTask);

        var exitCode = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(exitCode).IsEqualTo(42);
    }

    [Test]
    public async Task HiddenAsynchronousShapesWithHooks()
    {
        Command command = new("command");
        List<string> calls = [];

        async Task Fire(ParseResult _)
        {
            await Task.CompletedTask;
            calls.Add("action");
        }
        async Task<int> WithExitCode(ParseResult _)
        {
            await Task.CompletedTask;
            calls.Add("exit");
            return 7;
        }

        command.SetAction(Fire, (_, _) => Task.CompletedTask, (_, _) => Task.CompletedTask);

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(string.Join(",", calls)).IsEqualTo("action");

        calls.Clear();

        command.SetAction(WithExitCode, (_, _) => Task.CompletedTask, (_, _) => Task.CompletedTask);

        var exitCode = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(exitCode).IsEqualTo(7);
        _ = await Assert.That(string.Join(",", calls)).IsEqualTo("exit");
    }

    [Test]
    public async Task OptionalHooks()
    {
        Command command = new("command");
        List<string> calls = [];

        command.SetAction(_ => calls.Add("action"), _ => calls.Add("before"));

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(string.Join(",", calls)).IsEqualTo("before,action");
    }

    [Test]
    public async Task HooksSurviveLaterSetAction()
    {
        Command command = new("command");
        List<string> calls = [];

        command.SetAction(_ => calls.Add("first"), _ => calls.Add("before"), _ => calls.Add("after"));

        // A later plain SetAction must not lose the hooks (the interceptor heals the clobber).
        command.SetAction(_ => calls.Add("second"));

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(string.Join(",", calls)).IsEqualTo("before,second,after");
    }
}
