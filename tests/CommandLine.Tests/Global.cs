namespace System.CommandLine;

public class Global
{
    [Before(Assembly)]
    public static void CheckHome(AssemblyHookContext _)
    {
        if (Environment.GetEnvironmentVariable("HOME") is null)
        {
            Environment.SetEnvironmentVariable("HOME", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), EnvironmentVariableTarget.Process);
        }
    }
}
