// -----------------------------------------------------------------------
// <copyright file="InstanceActionTests.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine.Invocation;

public class InstanceCommandLineActionTests
{
    [Test]
    [Arguments(Action.None)]
    [Arguments(Action.Synchronous)]
    [Arguments(Action.Asynchronous)]
    public async Task Instance(Action action)
    {
        Command command = new Command("command") { new Command("subcommand") }.SetAction(action);

        InstanceCommandLineAction.RegisterInstance(command, _ => new object());

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(InstanceCommandLineAction.GetInstance<object>(command)).IsNotNull();
    }

    [Test]
    [Arguments(Action.None)]
    [Arguments(Action.Synchronous)]
    [Arguments(Action.Asynchronous)]
    public async Task InstanceWithSynchronousBeforeAfter(Action action)
    {
        Command command = new Command("command") { new Command("subcommand") }.SetAction(action);
        bool after = false;
        bool before = false;

        InstanceCommandLineAction.RegisterInstance(command, _ => new object());
        command.Action = new NestedSynchronousCommandLineAction(command.Action, (_, _) => before = true, (_, _) => after = true);

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(InstanceCommandLineAction.GetInstance<object>(command)).IsNotNull();
        _ = await Assert.That(before).IsTrue();
        _ = await Assert.That(after).IsTrue();
    }

    [Test]
    [Arguments(Action.None)]
    [Arguments(Action.Synchronous)]
    [Arguments(Action.Asynchronous)]
    public async Task InstanceWithAsynchronousBeforeAfter(Action action)
    {
        Command command = new Command("command") { new Command("subcommand") }.SetAction(action);
        bool after = false;
        bool before = false;

        InstanceCommandLineAction.RegisterInstance(command, _ => new object());
        command.Action = new NestedAsynchronousCommandLineAction(command.Action, (_, _, _) => Task.FromResult(before = true), (_, _, _) => Task.FromResult(after = true));

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(InstanceCommandLineAction.GetInstance<object>(command)).IsNotNull();
        _ = await Assert.That(before).IsTrue();
        _ = await Assert.That(after).IsTrue();
    }

    [Test]
    public async Task LastRegisteredFactoryWins()
    {
        Command command = new("command");

        InstanceCommandLineAction.RegisterInstance(command, _ => "first");
        InstanceCommandLineAction.RegisterInstance(command, _ => "last");

        _ = await Assert.That(InstanceCommandLineAction.GetInstance<string>(command)).IsEqualTo("last");

        // Re-registering after the instance has been created must also take effect.
        InstanceCommandLineAction.RegisterInstance(command, _ => "replaced");

        _ = await Assert.That(InstanceCommandLineAction.GetInstance<string>(command)).IsEqualTo("replaced");
    }

    [Test]
    [Arguments(Action.Synchronous)]
    [Arguments(Action.Asynchronous)]
    public async Task InstanceWhenActionIsSetAfterwards(Action action)
    {
        Command command = new("command") { new Command("subcommand") };

        InstanceCommandLineAction.RegisterInstance(command, _ => new object());

        // Clobbers the action set by SetActions; the instance must still be retrievable.
        command.SetAction(action);

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(InstanceCommandLineAction.GetInstance<object>(command)).IsNotNull();
    }

    [Test]
    [Arguments(Action.Synchronous)]
    [Arguments(Action.Asynchronous)]
    public async Task InstanceWithHooksWhenActionIsSetAfterwards(Action action)
    {
        Command command = new("command") { new Command("subcommand") };
        bool after = false;
        bool before = false;

        InstanceCommandLineAction.RegisterInstance(command, _ => new object());
        command.Action = new NestedSynchronousCommandLineAction(command.Action, (_, _) => before = true, (_, _) => after = true);

        // Clobbers the action set by SetActions; retrieving the instance heals the wrapper chain.
        switch (action)
        {
            case Action.Synchronous:
                command.SetAction(parseResult => _ = InstanceCommandLineAction.GetInstance<object>(parseResult));
                break;
            case Action.Asynchronous:
                command.SetAction((_, _) =>
                {
                    _ = InstanceCommandLineAction.GetInstance<object>(command);
                    return Task.CompletedTask;
                });
                break;
        }

        _ = await command.Parse([]).InvokeAsync();
        _ = await Assert.That(before).IsTrue();
        _ = await Assert.That(after).IsTrue();
    }
}
