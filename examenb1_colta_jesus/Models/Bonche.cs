using System;
using System.Collections.Generic;
using System.Text;

namespace examenb1_colta_jesus.Models
{
    public class Bonche
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public int VariedadId { get; set; }
        public string Bloque { get; set; }
        public string Cosechador { get; set; }
        public int Tallos { get; set; }
        public int LongitudCm { get; set; }
        public bool Rechazado { get; set; }
        public string CausaRechazo { get; set; }

        
        // Propiedad auxiliar para mostrar el nombre de la variedad al hacer JOIN en las consultas
        public string NombreVariedad { get; set; }
        public string TituloLista => Rechazado
            ? $"{NombreVariedad} [RECHAZADO: {CausaRechazo}]"
            : $"{NombreVariedad} ({LongitudCm} cm - {Tallos} tallos)";

        public string DetalleLista => $"Caja #{CajaId} | Bloque: {Bloque} | Cosechador: {Cosechador}";

    }
}
