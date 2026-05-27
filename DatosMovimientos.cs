using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class DatosMovimientos
    {
        public int idmovimiento { get; set; }
        public string movtitulo { get; set; }
        public string movimiento { get; set; }
        public string usuario { get; set; }
        public string concepto { get; set; }
        public DateTime fecha { get; set; }
        public decimal cantidad { get; set; }

    }
}
