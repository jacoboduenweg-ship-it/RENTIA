using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class DatosResumenDist
    {
        public DateTime fechaalta { get; set; }
        public string distribuidor { get; set; }
        public decimal creditolimit { get; set; }
        public decimal creditodisp { get; set; }
        public DateTime fecha { get; set; }
        public int totalvales { get; set; }
        public decimal montovales { get; set; }
        public int pagares { get; set; }
        public decimal montopagares { get; set; }
        public int numrecibos { get; set; }
        public string comisionporc { get; set; }
        public decimal montorecibos { get; set; }
        public decimal comision { get; set; }
        public decimal porcentaje { get; set; }
        public string totalrecibos { get; set; }
        public string totalmontorecibos { get; set; }
        public string totalcomision { get; set; }
        public string totalporcentaje { get; set; }

    }
}
