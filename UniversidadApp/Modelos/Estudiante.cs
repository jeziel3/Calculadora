using System;
using System.Collections.Generic;
using System.Text;

namespace UniversidadApp.Modelos
{
   
    public interface Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
    }

}
