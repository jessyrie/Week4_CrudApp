namespace Week4_CrudApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Week4_CrudApp.Form1());

        }
    }
}
