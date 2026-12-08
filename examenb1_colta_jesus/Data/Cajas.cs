using Dapper;
using examenb1_colta_jesus.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace examenb1_colta_jesus.Data
{
    public class Cajas
    {
        private SqliteConnection SqliteConnection;

        public Cajas(SqliteConnection connection)
        {
            SqliteConnection = connection;
        }

        public Caja Insertar(Caja caja)
        {
            if (string.IsNullOrWhiteSpace(caja.Cliente) || string.IsNullOrWhiteSpace(caja.CodigoEtiqueta))
                throw new Exception("El cliente y el código de etiqueta son obligatorios.");

            if (caja.TipoCaja != "QB" && caja.TipoCaja != "HB")
                throw new Exception("El tipo de caja debe ser QB o HB.");

            caja.Estado = "Armando";
            caja.FechaCierre = null;

            string sql = @"INSERT INTO Cajas (Cliente, TipoCaja, CodigoEtiqueta, Estado, FechaCierre, MotivoReapertura) 
                           VALUES (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado, @FechaCierre, @MotivoReapertura);
                           SELECT last_insert_rowid();";

            caja.Id = SqliteConnection.ExecuteScalar<int>(sql, caja);
            return caja;
        }

        public List<Caja> Leer()
        {
            string sql = @"SELECT * FROM Cajas ORDER BY Id DESC;";
            return SqliteConnection.Query<Caja>(sql).AsList();
        }

        public Caja LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Cajas WHERE Id = @Id;";
            return SqliteConnection.QueryFirstOrDefault<Caja>(sql, new { Id = id });
        }

        public bool Actualizar(Caja caja)
        {
            // Regla 5: Una caja cerrada no puede editarse
            Caja actual = LeerPorId(caja.Id);
            if (actual != null && actual.Estado == "Cerrada")
                throw new Exception("No se puede editar una caja cerrada. Primero debe reabrirla.");

            string sql = @"UPDATE Cajas 
                           SET Cliente = @Cliente, 
                               TipoCaja = @TipoCaja, 
                               CodigoEtiqueta = @CodigoEtiqueta
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, caja) > 0;
        }

        public bool Eliminar(int id)
        {
            Caja actual = LeerPorId(id);
            if (actual != null && actual.Estado == "Cerrada")
                throw new Exception("No se puede eliminar una caja cerrada.");

            string sql = @"DELETE FROM Cajas WHERE Id = @Id;";
            return SqliteConnection.Execute(sql, new { Id = id }) > 0;
        }

        // REGLA 6: Cerrar caja (no vacía ni solo con bonches rechazados)
        public bool CerrarCaja(int cajaId)
        {
            Caja caja = LeerPorId(cajaId);
            if (caja == null)
                throw new Exception("La caja no existe.");

            int bonchesValidos = SqliteConnection.ExecuteScalar<int>(
                "SELECT COUNT(*) FROM Bonches WHERE CajaId = @CajaId AND Rechazado = 0;",
                new { CajaId = cajaId });

            if (bonchesValidos == 0)
                throw new Exception("No se puede cerrar una caja vacía o que contenga únicamente bonches rechazados.");

            string sql = @"UPDATE Cajas 
                           SET Estado = 'Cerrada', 
                               FechaCierre = @FechaCierre 
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, new { FechaCierre = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Id = cajaId }) > 0;
        }

        // REGLA 5: Reabrir caja indicando obligatoriamente el motivo
        public bool ReabrirCaja(int cajaId, string motivo)
        {
            if (string.IsNullOrWhiteSpace(motivo))
                throw new Exception("Debe indicar obligatoriamente el motivo para reabrir la caja.");

            string sql = @"UPDATE Cajas 
                           SET Estado = 'Armando', 
                               FechaCierre = NULL, 
                               MotivoReapertura = @Motivo 
                           WHERE Id = @Id;";

            return SqliteConnection.Execute(sql, new { Motivo = motivo.Trim(), Id = cajaId }) > 0;
        }

        // REGLA 4: Resumen en tiempo real de la caja
        public (int TotalBonchesValidos, int TotalTallos, int VariedadesDistintas) ObtenerResumen(int cajaId)
        {
            string sql = @"SELECT 
                            COUNT(*) AS TotalBonches,
                            COALESCE(SUM(Tallos), 0) AS TotalTallos,
                            COUNT(DISTINCT VariedadId) AS VariedadesDistintas
                           FROM Bonches 
                           WHERE CajaId = @CajaId AND Rechazado = 0;";

            var res = SqliteConnection.QueryFirst(sql, new { CajaId = cajaId });
            return ((int)res.TotalBonches, (int)res.TotalTallos, (int)res.VariedadesDistintas);
        }
    }
}
