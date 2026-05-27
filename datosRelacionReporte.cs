using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class datosRelacionReporte
    {
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public DateTime fecha { get; set; }
        public int numrecibo { get; set; }
        public int numdist { get; set; }
        public decimal interes { get; set; }
        public decimal capital { get; set; }
        public decimal totalintcap { get; set; }
        public string totalint { get; set; }
        public string totalcap { get; set; }
        public string totalgeneral { get; set; }
        public string numrenglones { get; set; }
        public string status { get; set; }
        public string sucursal { get; set; }
    }
}
