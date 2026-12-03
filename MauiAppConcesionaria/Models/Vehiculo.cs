using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppConcesionaria.Models
{
    //Detalle
    public class Vehiculo
    {
        public int Id { get; set; }
        public int MarcaId { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }
        public string Color { get; set; }
        public double Precio { get; set; }
        public double Kilometraje { get; set; }

        //Texto para lista de maestro
        public string Resumen => $"{Modelo} {Anio} - {Color} - ${Precio:N2}";


    }
}
