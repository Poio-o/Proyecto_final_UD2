using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_final_UD2.Models
{
    public class Videojuego
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public double Nota { get; set; }
        public bool Completado { get; set; }
        public int PlataformaId { get; set; }
        public string NombrePlataforma { get; set; }
    }
}