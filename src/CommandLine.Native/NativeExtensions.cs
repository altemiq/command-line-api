// -----------------------------------------------------------------------
// <copyright file="NativeExtensions.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace System.CommandLine;

/// <summary>
/// The native extensions.
/// </summary>
public static class NativeExtensions
{
    /// <summary>
    /// Resolves native assemblies for the command.
    /// </summary>
    /// <typeparam name="T">The type of command.</typeparam>
    /// <param name="rootCommand">The root command.</param>
    /// <returns>The input configuration.</returns>
    public static T ResolveNative<T>(this T rootCommand)
        where T : RootCommand
    {
        NativeAction.SetActions(rootCommand);
        return rootCommand;
    }

    private static class NativeAction
    {
        public static void SetActions(Command command)
        {
            command.Action = command.Action switch
            {
                Invocation.AsynchronousCommandLineAction asyncAction => new NativeNestedAsynchronousAction(asyncAction),
                Invocation.SynchronousCommandLineAction syncAction => new NativeNestedSynchronousAction(syncAction),
                null => new NativeSynchronousAction(),
                var a => a,
            };

            foreach (var subCommand in command.Subcommands)
            {
                SetActions(subCommand);
            }
        }

        private static void BeforeInvoke(ParseResult? parseResult) => BeforeInvoke();

        private static void BeforeInvoke()
        {
            if (Altemiq.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeNativeDirectory() is { } nativeDirectory)
            {
                Altemiq.Runtime.InteropServices.RuntimeEnvironment.AddDirectoryToPath(nativeDirectory);
            }

            Altemiq.Runtime.Resolve.RuntimeAssemblies();
        }

        private static void AfterInvoke(ParseResult? parseResult) => AfterInvoke();

        private static void AfterInvoke() => Altemiq.Runtime.Resolve.Remove();

        private sealed class NativeNestedAsynchronousAction(Invocation.CommandLineAction? actualAction) : Invocation.NestedAsynchronousCommandLineAction(actualAction, Wrap(BeforeInvoke), Wrap(AfterInvoke))
        {
            protected override Invocation.CommandLineAction? NestCore(Invocation.CommandLineAction? action) => new NativeNestedAsynchronousAction(action);
        }

        private sealed class NativeNestedSynchronousAction(Invocation.CommandLineAction? actualAction) : Invocation.NestedSynchronousCommandLineAction(actualAction, BeforeInvoke, AfterInvoke)
        {
            protected override Invocation.CommandLineAction? NestCore(Invocation.CommandLineAction? action) => new NativeNestedSynchronousAction(action);
        }

        private sealed class NativeSynchronousAction() : Invocation.NestedSynchronousCommandLineAction(null, BeforeInvoke, AfterInvoke)
        {
            protected override Invocation.CommandLineAction? NestCore(Invocation.CommandLineAction? action) => new NativeNestedSynchronousAction(action);
        }
    }
}