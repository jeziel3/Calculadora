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
        private EstudianteRepositorio _repositorio;
        public EstudiantePresentador(IEstudianteVista vista)
        {
            _vista = vista;
            _repositorio = new EstudianteRepositorio();
        }
    }

    public void CargarEstudiantes()
        {
            try
            {
                List<Estudiante> lista = _repositorio.ObtenerTodos();
                _vista.MostrarEstudiante(lista);
            }
            catch (Exception ex) {
                _vista.MostrarError("Ocurrio un error:" + ex.Message);
            }

        }

}
