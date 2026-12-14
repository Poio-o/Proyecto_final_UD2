using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_final_UD2.Models
{
    internal class Plataforma
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Fabricante { get; set; }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
