namespace Assignment4_2;

static class Program
{
    /// <summary>
    /// The main entry point for the Mini Learning Management System.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}
