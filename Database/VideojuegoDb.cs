using Proyecto_final_UD2.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Text;

namespace Proyecto_final_UD2.Database
{
    internal class VideojuegoDb
    {
        public static void Insertar(Videojuego videojuego)
        {
            string sql = @"INSERT INTO Videojuegos
                (Titulo, Genero, Nota, Completado, PlataformaId)
                VALUES
                (@Titulo, @Genero, @Nota, @Completado, @PlataformaId)";

            Db.Ejecutar(sql,
                new SQLiteParameter("@Titulo", videojuego.Titulo),
                new SQLiteParameter("@Genero", videojuego.Genero),
                new SQLiteParameter("@Nota", videojuego.Nota),
                new SQLiteParameter("@Completado", videojuego.Completado ? 1 : 0),
                new SQLiteParameter("@PlataformaId", videojuego.PlataformaId));
        }

        public static void Actualizar(Videojuego videojuego)
        {
            string sql = @"UPDATE Videojuegos SET
                Titulo=@Titulo,
                Genero=@Genero,
                Nota=@Nota,
                Completado=@Completado,
                PlataformaId=@PlataformaId
                WHERE Id=@Id";

            Db.Ejecutar(sql,
                new SQLiteParameter("@Titulo", videojuego.Titulo),
                new SQLiteParameter("@Genero", videojuego.Genero),
                new SQLiteParameter("@Nota", videojuego.Nota),
                new SQLiteParameter("@Completado", videojuego.Completado ? 1 : 0),
                new SQLiteParameter("@PlataformaId", videojuego.PlataformaId),
                new SQLiteParameter("@Id", videojuego.Id));
        }

        public static void Eliminar(int id)
        {
            string sql = "DELETE FROM Videojuegos WHERE Id=@Id";

            Db.Ejecutar(sql,
                new SQLiteParameter("@Id", id));
        }

        public static List<Videojuego> ObtenerTodos()
        {
            string sql = @"SELECT Videojuegos.*, Plataformas.Nombre AS NombrePlataforma
                FROM Videojuegos
                INNER JOIN Plataformas
                ON Videojuegos.PlataformaId = Plataformas.Id
                ORDER BY Videojuegos.Titulo";

            DataTable tabla = Db.Consultar(sql);

            List<Videojuego> lista = new List<Videojuego>();

            foreach (DataRow fila in tabla.Rows)
                lista.Add(DesdeFila(fila));

            return lista;
        }

        public static List<Videojuego> ObtenerPorPlataforma(int idPlataforma)
        {
            string sql = @"SELECT Videojuegos.*, Plataformas.Nombre AS NombrePlataforma
                FROM Videojuegos
                INNER JOIN Plataformas
                ON Videojuegos.PlataformaId = Plataformas.Id
                WHERE Videojuegos.PlataformaId = @Id
                ORDER BY Videojuegos.Titulo";

            DataTable tabla = Db.Consultar(sql,
                new SQLiteParameter("@Id", idPlataforma));

            List<Videojuego> lista = new List<Videojuego>();

            foreach (DataRow fila in tabla.Rows)
                lista.Add(DesdeFila(fila));

            return lista;
        }

        private static Videojuego DesdeFila(DataRow fila)
        {
            return new Videojuego
            {
                Id = Convert.ToInt32(fila["Id"]),
                Titulo = fila["Titulo"].ToString(),
                Genero = fila["Genero"].ToString(),
                Nota = Convert.ToDouble(fila["Nota"]),
                Completado = Convert.ToInt32(fila["Completado"]) == 1,
                PlataformaId = Convert.ToInt32(fila["PlataformaId"]),
                NombrePlataforma = fila["NombrePlataforma"].ToString()
            };
        }
    }
}