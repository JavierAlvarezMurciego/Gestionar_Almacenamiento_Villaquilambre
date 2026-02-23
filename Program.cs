using Gestionar_Almacen_Mejorado.Formularios;

namespace Gestionar_Almacen_Mejorado
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //iniciarSesion();
            Application.Run(new IniciarSesion());
            //Application.Run(new PantallaPrincipal());   
        }

        //public static void iniciarSesion()
        //{
        //    Application.Run(new IniciarSesion());
        //}
    }
}