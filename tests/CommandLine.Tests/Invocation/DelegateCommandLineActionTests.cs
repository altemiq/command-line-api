// -----------------------------------------------------------------------
// <copyright file="DelegateActionTests.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine.Invocation;


public class DelegateCommandLineActionTests
{
    [Test]
    [Arguments(Action.None)]
    [Arguments(Action.Synchronous)]
    [Arguments(Action.Asynchronous)]
    public async Task SynchronousDelegate(Action action)
    {
        Command command = new Command("command") { new Command("subcommand") }.SetAction(action);

        bool value = default;
        DelegateCommandLineAction.SetHandlers(command, _ => value = true);

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(value).IsTrue();
    }

    [Test]
    [Arguments(Action.None)]
    [Arguments(Action.Asynchronous)]
    public async Task AsynchronousDelegate(Action action)
    {
        Command command = new Command("command") { new Command("subcommand") }.SetAction(action);

        bool value = default;
        DelegateCommandLineAction.SetHandlers(command, (_, _) =>
        {
            value = true;
            return Task.CompletedTask;
        });

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(value).IsTrue();
    }

    [Test]
    [MatrixDataSource]
    public async Task BothDelegates(
        [Matrix(Action.None, Action.Synchronous, Action.Asynchronous)] Action action,
        [Matrix(true, false)] bool preferSynchronous)
    {
        Command command = new Command("command") { new Command("subcommand") }.SetAction(action);

        bool value = default;
        DelegateCommandLineAction.SetHandlers(command, _ => value = true, (_, _) =>
        {
            value = true;
            return Task.CompletedTask;
        }, preferSynchronous);

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(value).IsTrue();
    }
}

file static class CommandExtensions
{
    public static T SetAction<T>(this T command, Action action)
       where T : Command
    {
        switch (action)
        {
            case Action.Synchronous:
                command.SetAction(_ => { });
                return command;
            case Action.Asynchronous:
                command.SetAction((_, _) => Task.CompletedTask);
                return command;
            case Action.None:
            default:
                return command;
        }
    }
}
