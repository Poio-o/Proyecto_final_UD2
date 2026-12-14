using Proyecto_final_UD2.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Text;

namespace Proyecto_final_UD2.Database
{
    internal class PlataformaDb
    {
        public static void Insertar(Plataforma plataforma)
        {
            string sql = "INSERT INTO Plataformas (Nombre, Fabricante) " +
                         "VALUES (@Nombre, @Fabricante)";

            Db.Ejecutar(sql,
                new SQLiteParameter("@Nombre", plataforma.Nombre),
                new SQLiteParameter("@Fabricante", plataforma.Fabricante));
        }

        public static void Actualizar(Plataforma plataforma)
        {
            string sql = "UPDATE Plataformas SET Nombre=@Nombre, " +
                         "Fabricante=@Fabricante WHERE Id=@Id";

            Db.Ejecutar(sql,
                new SQLiteParameter("@Nombre", plataforma.Nombre),
                new SQLiteParameter("@Fabricante", plataforma.Fabricante),
                new SQLiteParameter("@Id", plataforma.Id));
        }

        public static void Eliminar(int id)
        {
            string sql = "DELETE FROM Plataformas WHERE Id=@Id";

            Db.Ejecutar(sql,
                new SQLiteParameter("@Id", id));
        }

        public static List<Plataforma> ObtenerTodos()
        {
            DataTable tabla = Db.Consultar(
                "SELECT * FROM Plataformas ORDER BY Nombre");

            List<Plataforma> lista = new List<Plataforma>();

            foreach (DataRow fila in tabla.Rows)
                lista.Add(DesdeFila(fila));

            return lista;
        }

        private static Plataforma DesdeFila(DataRow fila)
        {
            return new Plataforma
            {
                Id = Convert.ToInt32(fila["Id"]),
                Nombre = fila["Nombre"].ToString(),
                Fabricante = fila["Fabricante"].ToString()
            };
        }
    }
}
