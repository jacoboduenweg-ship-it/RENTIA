using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class DatoPagosAbonos
    {
        public int pagare { get; set; }
        public string sucursal { get; set; }
        public string nombre { get; set; }
        public int recibo { get; set; }
        public decimal capital { get; set; }
        public decimal interes { get; set; }
        public decimal comision { get; set; }
        public decimal total { get; set; }
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public string totalgeneral { get; set; }
        public string totalcapital { get; set; }
        public string totalinteres { get; set; }
        public int numpagos { get; set; }

    }
}
