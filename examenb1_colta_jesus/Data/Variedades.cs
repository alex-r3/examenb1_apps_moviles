using Dapper;
using examenb1_colta_jesus.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace examenb1_colta_jesus.Data
{
    public class Variedades
    {
        private SqliteConnection SqliteConnection;

        public Variedades(SqliteConnection connection)
        {
            SqliteConnection = connection;
        }

        public List<Variedad> Leer()
        {
            string sql = @"SELECT * FROM Variedades ORDER BY Nombre;";
            return SqliteConnection.Query<Variedad>(sql).AsList();
        }

        public Variedad LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Variedades WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Variedad>(sql, new { Id = id });
        }
    }
}
