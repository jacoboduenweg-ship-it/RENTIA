using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class Datoscapitalrestante
    {
        public string distribuidora { get; set; }
        public string cliente { get; set; }
        public DateTime fecha { get; set; }
        public DateTime fechahoy { get; set; }
        public int pagare { get; set; }
        public string vale { get; set; }
        public decimal prestado { get; set; }
        public decimal apagar { get; set; }
        public decimal capital { get; set; }
        public decimal capitalpagado { get; set; }
        public decimal capitalrestante { get; set; }
        public decimal interes { get; set; }
        public decimal interespagado { get; set; }
        public decimal interesrestante { get; set; }
        public string totalmonto { get; set; }
        public string totalpagar { get; set; }
        public string totalcappagado { get; set; }
        public string totalcaprest { get; set; }
        public string totalinteres { get; set; }
        public string totalintpagado { get; set; }
        public string totalintrest { get; set; }
        public int conteopagares { get; set; }
        public decimal comision { get; set; }
        public string totalcomision { get; set; }

    }
}
