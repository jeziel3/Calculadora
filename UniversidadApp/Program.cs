using System.Diagnostics.Metrics;
using UniversidadApp.Repositorio;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UniversidadApp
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
            

           IEstudianteRepositorio repositorio = new EstudianteRepositorio(DefaultConnectionString);
            Application.Run(new Form1(repositorio));


   

        }

        private const string DefaultConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
    }
}