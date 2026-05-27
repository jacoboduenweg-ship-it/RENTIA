using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class DatosLiquidar
    {
        public int numrecibo { get; set; }
        public string distribuidor { get; set; }
        public DateTime fechapago { get; set; }
        public string usuario { get; set; }
        public decimal limitecred { get; set; }
        public decimal dispcred { get; set; }
        public DateTime fechavenc { get; set; }
        public int pagare { get; set; }
        public int vale { get; set; }
        public decimal montovale { get; set; }
        public string cliente { get; set; }
        public int numpago { get; set; }
        public int quincenas { get; set; }
        public string desc16 { get; set; }
        public decimal cantdesc { get; set; }
        public decimal pago { get; set; }

        public decimal total { get; set; }

    }
}
