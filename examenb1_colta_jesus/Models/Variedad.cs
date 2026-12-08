using System;
using System.Collections.Generic;
using System.Text;

namespace examenb1_colta_jesus.Models
{
    public class Variedad
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Color { get; set; }
        public int LongitudMinCm { get; set; }
        public int LongitudMaxCm { get; set; }

        // Propiedad auxiliar para mostrar bonito en el Picker de la interfaz
        public string NombreCompleto => $"{Nombre} - {Color} ({LongitudMinCm}-{LongitudMaxCm} cm)";
    }
}
