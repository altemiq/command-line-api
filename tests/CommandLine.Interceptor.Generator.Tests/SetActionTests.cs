namespace System.CommandLine.Interceptor.Generator;

public class SetActionTests
{
    [Test]
    public async Task SetAction_ShouldBeIntercepted()
    {
        await Task.Delay(1);
        // Arrange
        var command = new RootCommand();
        var executed = false;

        // Act
        command.SetAction((ParseResult result) =>
        {
            executed = true;
        });

        var exitCode = command.Parse([]).Invoke();

        // Assert
        await Assert.That(exitCode).IsEqualTo(0);
        await Assert.That(executed).IsTrue();
    }

    [Test]
    public async Task SetAction_FuncOverloads_ShouldBeIntercepted()
    {
        var command = new RootCommand();
        var executed = false;

        command.SetAction((ParseResult result) =>
        {
            executed = true;
            return 0;
        });

        var exitCode = command.Parse([]).Invoke();

        await Assert.That(exitCode).IsEqualTo(0);
        await Assert.That(executed).IsTrue();
    }

    [Test]
    public async Task SetAction_AsyncOverloads_ShouldBeIntercepted()
    {
        var command = new RootCommand();
        var executed = false;

        command.SetAction(async (ParseResult result) =>
        {
            executed = true;
            await Task.Delay(1);
        });

        var exitCode = command.Parse([]).Invoke();

        await Assert.That(exitCode).IsEqualTo(0);
        await Assert.That(executed).IsTrue();
    }

    [Test]
    public async Task SetAction_AsyncCancelOverloads_ShouldBeIntercepted()
    {
        var command = new RootCommand();
        var executed = false;

        command.SetAction(async (ParseResult result, CancellationToken cancellationToken) =>
        {
            executed = true;
            await Task.Delay(1, cancellationToken);
        });

        var exitCode = command.Parse([]).Invoke();

        await Assert.That(exitCode).IsEqualTo(0);
        await Assert.That(executed).IsTrue();
    }

    [Test]
    public async Task SetAction_AsyncTaskIntOverloads_ShouldBeIntercepted()
    {
        var command = new RootCommand();
        var executed = false;

        command.SetAction(async (ParseResult result) =>
        {
            executed = true;
            await Task.Delay(1);
            return 0;
        });

        var exitCode = command.Parse([]).Invoke();

        await Assert.That(exitCode).IsEqualTo(0);
        await Assert.That(executed).IsTrue();
    }

    [Test]
    public async Task SetAction_AsyncCancelTaskIntOverloads_ShouldBeIntercepted()
    {
        var command = new RootCommand();
        var executed = false;

        command.SetAction(async (ParseResult result, CancellationToken cancellationToken) =>
        {
            executed = true;
            await Task.Delay(1, cancellationToken);
            return 0;
        });

        var exitCode = command.Parse([]).Invoke();

        await Assert.That(exitCode).IsEqualTo(0);
        await Assert.That(executed).IsTrue();
    }
}
