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
        Command command = new Command("command") { new Command("subcommand") };

        switch (action)
        {
            case Action.Synchronous:
                command.SetAction(_ => { });
                break;
            case Action.Asynchronous:
                command.SetAction((_, _) => Task.CompletedTask);
                break;
        }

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
        Command command = new("command") { new Command("subcommand") };
        bool after = false;
        bool before = false;

        switch (action)
        {
            case Action.Synchronous:
                command.SetAction(_ => { }, _ => before = true, _ => after = true);
                break;
            case Action.Asynchronous:
                command.SetAction((_, _) => Task.FromResult(0), (_, _) => Task.FromResult(before = true), (_, _) => Task.FromResult(after = true));
                break;
            case Action.None:
                command.Action = new NestedSynchronousCommandLineAction(null, _ => before = true, _ => after = true);
                break;
        }

        InstanceCommandLineAction.RegisterInstance(command, _ => new object());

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
        Command command = new Command("command") { new Command("subcommand") };
        bool after = false;
        bool before = false;

        switch (action)
        {
            case Action.Synchronous:
                command.SetAction(_ => { }, (_, _) => Task.FromResult(before = true), (_, _) => Task.FromResult(after = true));
                break;
            case Action.Asynchronous:
                command.SetAction((_, _) => Task.FromResult(0), (_, _) => Task.FromResult(before = true), (_, _) => Task.FromResult(after = true));
                break;
            case Action.None:
                command.Action = new NestedAsynchronousCommandLineAction(null, (_, _) => Task.FromResult(before = true), (_, _) => Task.FromResult(after = true));
                break;
        }

        InstanceCommandLineAction.RegisterInstance(command, _ => new object());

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

        switch (action)
        {
            case Action.Synchronous:
                command.SetAction(_ => { });
                break;
            case Action.Asynchronous:
                command.SetAction((_, _) => Task.FromResult(0));
                break;
        }

        _ = await command.Parse([]).InvokeAsync();

        _ = await Assert.That(InstanceCommandLineAction.GetInstance<object>(command)).IsNotNull();
    }
}
