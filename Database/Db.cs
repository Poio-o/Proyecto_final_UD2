using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Text;

namespace Proyecto_final_UD2
{
    internal class Db
    {
        private const string cadenaConexion = "Data Source=videojuegos.db";

        public static SQLiteConnection Abrir()
        {
            SQLiteConnection con = new SQLiteConnection(cadenaConexion);
            con.Open();

            using (SQLiteCommand cmd = new SQLiteCommand(
                "PRAGMA foreign_keys = ON;", con))
            {
                cmd.ExecuteNonQuery();
            }

            return con;
        }

        public static void Inicializar()
        {
            using (SQLiteConnection con = Abrir())
            {
                string tablas = @"
                CREATE TABLE IF NOT EXISTS Plataformas (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Fabricante TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Videojuegos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Titulo TEXT NOT NULL,
                    Genero TEXT NOT NULL,
                    Nota REAL NOT NULL,
                    Completado INTEGER NOT NULL,
                    PlataformaId INTEGER NOT NULL,
                    FOREIGN KEY (PlataformaId)
                        REFERENCES Plataformas(Id)
                );";

                new SQLiteCommand(tablas, con).ExecuteNonQuery();
            }
        }

        public static int Ejecutar(string sql, params SQLiteParameter[] ps)
        {
            using (var con = Abrir())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        public static DataTable Consultar(string sql, params SQLiteParameter[] ps)
        {
            using (var con = Abrir())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);

                var da = new SQLiteDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);

                return tabla;
            }
        }
    }
}
