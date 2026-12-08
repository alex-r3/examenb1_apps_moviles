using Dapper;
using Microsoft.Data.Sqlite;

namespace examenb1_colta_jesus.Data
{
    public class FloricolaBDD
    {
        public SqliteConnection SqliteConnection { get; private set; }

        public FloricolaBDD(string nombreBdd = "floricola.db")
        {
            string rutaBdd = System.IO.Path
                                .Combine(Environment.GetFolderPath(
                                            Environment.SpecialFolder.LocalApplicationData),
                                            nombreBdd
                                );

            string cadenaConexion = $"Data Source={rutaBdd}";
            SqliteConnection = new SqliteConnection(cadenaConexion);
            SqliteConnection.Open();

            // Activar llaves foráneas en SQLite
            SqliteConnection.Execute("PRAGMA foreign_keys = ON;");

            CrearTablas();
            InsertarVariedadesIniciales();
        }

        private void CrearTablas()
        {
            string sqlVariedades = @"CREATE TABLE IF NOT EXISTS Variedades (
                                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        Nombre TEXT NOT NULL,
                                        Color TEXT NOT NULL,
                                        LongitudMinCm INTEGER NOT NULL,
                                        LongitudMaxCm INTEGER NOT NULL
                                    );";

            string sqlCajas = @"CREATE TABLE IF NOT EXISTS Cajas (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Cliente TEXT NOT NULL,
                                    TipoCaja TEXT NOT NULL,
                                    CodigoEtiqueta TEXT NOT NULL UNIQUE,
                                    Estado TEXT NOT NULL,
                                    FechaCierre TEXT NULL,
                                    MotivoReapertura TEXT NULL
                                );";

            string sqlBonches = @"CREATE TABLE IF NOT EXISTS Bonches (
                                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                      CajaId INTEGER NOT NULL,
                                      VariedadId INTEGER NOT NULL,
                                      Bloque TEXT NOT NULL,
                                      Cosechador TEXT NOT NULL,
                                      Tallos INTEGER NOT NULL,
                                      LongitudCm INTEGER NOT NULL,
                                      Rechazado INTEGER NOT NULL,
                                      CausaRechazo TEXT NULL,
                                      FOREIGN KEY (CajaId) REFERENCES Cajas(Id) ON DELETE CASCADE,
                                      FOREIGN KEY (VariedadId) REFERENCES Variedades(Id)
                                  );";

            SqliteConnection.Execute(sqlVariedades);
            SqliteConnection.Execute(sqlCajas);
            SqliteConnection.Execute(sqlBonches);
        }

        private void InsertarVariedadesIniciales()
        {
            int cantidad = SqliteConnection.ExecuteScalar<int>("SELECT COUNT(*) FROM Variedades;");
            if (cantidad == 0)
            {
                string sql = @"INSERT INTO Variedades (Nombre, Color, LongitudMinCm, LongitudMaxCm) VALUES
                               ('Freedom', 'Rojo', 50, 90),
                               ('Vendela', 'Crema', 40, 80),
                               ('Explorer', 'Rojo Intenso', 60, 100),
                               ('Mondial', 'Blanco', 50, 80),
                               ('Pink Floyd', 'Fucsia', 50, 90);";
                SqliteConnection.Execute(sql);
            }
        }

    }
}
