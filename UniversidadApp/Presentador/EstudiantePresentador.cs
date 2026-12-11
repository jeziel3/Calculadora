using System;
using System.Collections.Generic;
using System.Text;
using UniversidadApp.Modelos;
using UniversidadApp.Repositorio;
using UniversidadApp.Vistas;

namespace UniversidadApp.Presentador
{

    public class EstudiantePresentador
    {
       
        private IEstudianteVista _vista;
        private IEstudianteRepositorio _repositorio;

        public EstudiantePresentador(IEstudianteVista vista, IEstudianteRepositorio repositorio)
        {
            _vista = vista ?? throw new ArgumentNullException(nameof(vista));
            //string conexion = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;";
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }



        public void CargarEstudiantes()

        {
            
            try
            {
                List<Estudiante> lista = _repositorio.ObtenerTodos();
                _vista.MostrarEstudiante(lista);
            }
            catch (Exception ex)
            {
                _vista.MostrarError("Ocurrio un error:" + ex.Message);
            }

        }


        public void guardarEstudiante()
        {






        }



    }
}