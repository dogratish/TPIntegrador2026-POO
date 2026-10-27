namespace Integrador2026
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Login()); // el Login es el primer formulario que se ejecuta
        }
    }
}
