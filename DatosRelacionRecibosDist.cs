using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class DatosRelacionRecibosDist
    {
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public string distribuidora { get; set; }
        public DateTime fecha { get; set; }
        public int recibo { get; set; }
        public string sucursal { get; set; }
        public string status { get; set; }
        public decimal capital { get; set; }
        public decimal interes { get; set; }
        public decimal comision { get; set; }
        public decimal intmora { get; set; }
        public decimal descuento { get; set; }
        public decimal porcentaje { get; set; }
        public decimal total { get; set; }
        public decimal totalcapital { get; set; }
        public decimal totalinteres { get; set; }
        public decimal totalcomision { get; set; }
        public decimal totalintmora { get; set; }
        public decimal totaldescuento { get; set; }
        public decimal totalgeneral { get; set; }


    }
}
