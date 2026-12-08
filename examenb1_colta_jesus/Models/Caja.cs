using System;
using System.Collections.Generic;
using System.Text;

namespace examenb1_colta_jesus.Models
{
    public class Caja
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public string TipoCaja { get; set; }       // "QB" o "HB"
        public string CodigoEtiqueta { get; set; }
        public string Estado { get; set; }         // "Armando" o "Cerrada"
        public DateTime? FechaCierre { get; set; }
        public string MotivoReapertura { get; set; } // Para cumplir la Regla #5


        public string TituloLista => $"{CodigoEtiqueta} - {Cliente}";
        public string DetalleLista => $"Tipo: {TipoCaja} | Estado: {Estado}";

    }
}
