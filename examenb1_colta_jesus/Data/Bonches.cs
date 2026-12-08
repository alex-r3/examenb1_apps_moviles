using Dapper;
using examenb1_colta_jesus.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace examenb1_colta_jesus.Data
{
    public class Bonches
    {
        private SqliteConnection SqliteConnection;

        public Bonches(SqliteConnection connection)
        {
            SqliteConnection = connection;
        }

        private void ValidarYPrepararBonche(Bonche bonche, bool esEdicion)
        {
            // 1. Verificar que la caja exista y no esté cerrada (Regla 5)
            Caja caja = SqliteConnection.QueryFirstOrDefault<Caja>(
                "SELECT * FROM Cajas WHERE Id = @Id;", new { Id = bonche.CajaId });

            if (caja == null)
                throw new Exception("La caja seleccionada no existe.");

            if (caja.Estado == "Cerrada")
                throw new Exception("La caja está CERRADA. Reábrala indicando el motivo antes de agregar o editar bonches.");

            // 2. Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(bonche.Bloque) || string.IsNullOrWhiteSpace(bonche.Cosechador))
                throw new Exception("El bloque y el cosechador son obligatorios.");

            if (bonche.Rechazado && string.IsNullOrWhiteSpace(bonche.CausaRechazo))
                throw new Exception("Debe indicar la causa del rechazo.");

            // 3. Validar longitud dentro del rango de la variedad (Regla 2)
            Variedad variedad = SqliteConnection.QueryFirstOrDefault<Variedad>(
                "SELECT * FROM Variedades WHERE Id = @Id;", new { Id = bonche.VariedadId });

            if (variedad == null)
                throw new Exception("Debe seleccionar una variedad válida.");

            if (bonche.LongitudCm < variedad.LongitudMinCm || bonche.LongitudCm > variedad.LongitudMaxCm)
                throw new Exception($"La longitud ({bonche.LongitudCm} cm) está fuera del rango permitido para {variedad.Nombre} ({variedad.LongitudMinCm}-{variedad.LongitudMaxCm} cm).");

            // 4. Calcular tallos automáticamente (Regla 3: 25 tallos, salvo >= 80 cm que son 20)
            bonche.Tallos = bonche.LongitudCm >= 80 ? 20 : 25;

            // 5. Validar límite de bonches no rechazados en la caja (Regla 1: QB=4, HB=8)
            if (!bonche.Rechazado)
            {
                string sqlConteo = esEdicion
                    ? "SELECT COUNT(*) FROM Bonches WHERE CajaId = @CajaId AND Rechazado = 0 AND Id != @Id;"
                    : "SELECT COUNT(*) FROM Bonches WHERE CajaId = @CajaId AND Rechazado = 0;";

                int bonchesActuales = SqliteConnection.ExecuteScalar<int>(sqlConteo, new { bonche.CajaId, bonche.Id });
                int maximoPermitido = caja.TipoCaja == "QB" ? 4 : 8;

                if (bonchesActuales >= maximoPermitido)
                    throw new Exception($"Una caja {caja.TipoCaja} admite máximo {maximoPermitido} bonches válidos.");
            }
        }

        public Bonche Insertar(Bonche bonche)
        {
            ValidarYPrepararBonche(bonche, esEdicion: false);

            string sql = @"INSERT INTO Bonches (CajaId, VariedadId, Bloque, Cosechador, Tallos, LongitudCm, Rechazado, CausaRechazo) 
                           VALUES (@CajaId, @VariedadId, @Bloque, @Cosechador, @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                           SELECT last_insert_rowid();";

            bonche.Id = SqliteConnection.ExecuteScalar<int>(sql, bonche);
            return bonche;
        }

        public List<Bonche> LeerPorCaja(int cajaId)
        {
            string sql = @"SELECT b.*, v.Nombre AS NombreVariedad 
                           FROM Bonches b
                           INNER JOIN Variedades v ON b.VariedadId = v.Id
                           WHERE b.CajaId = @CajaId
                           ORDER BY b.Id DESC;";
            return SqliteConnection.Query<Bonche>(sql, new { CajaId = cajaId }).AsList();
        }

        public Bonche LeerPorId(int id)
        {
            string sql = @"SELECT b.*, v.Nombre AS NombreVariedad 
                           FROM Bonches b
                           INNER JOIN Variedades v ON b.VariedadId = v.Id
                           WHERE b.Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Bonche>(sql, new { Id = id });
        }

        public bool Actualizar(Bonche bonche)
        {
            ValidarYPrepararBonche(bonche, esEdicion: true);

            string sql = @"UPDATE Bonches 
                           SET VariedadId = @VariedadId, 
                               Bloque = @Bloque, 
                               Cosechador = @Cosechador, 
                               Tallos = @Tallos, 
                               LongitudCm = @LongitudCm, 
                               Rechazado = @Rechazado, 
                               CausaRechazo = @CausaRechazo
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, bonche) > 0;
        }

        public bool Eliminar(int id)
        {
            Bonche bonche = LeerPorId(id);
            if (bonche != null)
            {
                Caja caja = SqliteConnection.QueryFirstOrDefault<Caja>(
                    "SELECT * FROM Cajas WHERE Id = @Id;", new { Id = bonche.CajaId });
                if (caja != null && caja.Estado == "Cerrada")
                    throw new Exception("No se pueden eliminar bonches de una caja cerrada.");
            }

            string sql = @"DELETE FROM Bonches WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }

        // Consulta para la pantalla 4: Reporte de rechazos
        public List<Bonche> LeerRechazados()
        {
            string sql = @"SELECT b.*, v.Nombre AS NombreVariedad 
                           FROM Bonches b
                           INNER JOIN Variedades v ON b.VariedadId = v.Id
                           WHERE b.Rechazado = 1
                           ORDER BY b.Id DESC;";
            return SqliteConnection.Query<Bonche>(sql).AsList();
        }
    }
}
