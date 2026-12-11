using System;
using System.Collections.Generic;
using System.Text;
using UniversidadApp.Modelos;

namespace UniversidadApp.Vistas
{
    

    public interface IEstudianteVista



    {

        void MostrarEstudiante(List<Estudiante> estudiantes);
        void MostrarError(string mensaje);
    }
    
}
