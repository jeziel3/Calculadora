using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using Microsoft.Data.SqlClient;
using UniversidadApp.Modelos;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace UniversidadApp.Repositorio
{
    public class EstudianteRepositorio : IEstudianteRepositorio
    {
        private readonly string _connString;
        public EstudianteRepositorio(string connString)
        {
            if (string.IsNullOrWhiteSpace(connString))
            {
                throw new ArgumentException("La cadena de conexión no puede estar vacía.");
            }
            _connString = connString;
        }



        public List<Estudiante> ObtenerTodos()
        {
            List<Estudiante> lista = new List<Estudiante>();

            using (SqlConnection conexion = new SqlConnection(_connString))
            {
                string query = "SELECT Id, Nombre, Apellido, Correo FROM Estudiante";
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    conexion.Open();

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        while (reader.Read())

                            lista.Add(new Estudiante
                            {
                                Id = (int)reader["Id"],
                                Nombre = reader["Nombre"].ToString(),
                                Apellido = reader["Apellido"].ToString(),
                                Correo = reader["Correo"].ToString()
                            });
                    }
                }

            }
            return lista;
        }


        public List<Estudiante> BuscarPorNombre(string filtro)
        {
            // Aquí implementarás la búsqueda por nombre.
            throw new NotImplementedException();
        }

        public int Insertar(Estudiante estudiante)
        {
            // Aquí implementarás la inserción.
            throw new NotImplementedException();
        }


    }
}

//Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = master; Integrated Security = True; Connect Timeout = 30; Encrypt = True; Trust Server Certificate=False; Application Intent = ReadWrite; Multi Subnet Failover=False; Command Timeout = 30