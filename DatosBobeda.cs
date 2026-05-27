using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{


    public class DatosBobeda
    {

        
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public DateTime fechapagoingreso { get; set; }
        public string conceptoingreso { get; set; }
        public string usuarioingreso { get; set; }
        public decimal cantidadingreso { get; set; }
        public decimal descuentoingreso { get; set; }
        public decimal cantdescingreso { get; set; }
        public decimal totalingreso { get; set; }
        public decimal ivaingreso { get; set; }
        public decimal totalpagaringreso { get; set; }

        public string sumatotalingreso { get; set; }


        public DateTime fechapagoegreso { get; set; }
        public string conceptoegreso { get; set; }
        public string usuarioegreso { get; set; }
        public decimal cantidadegreso { get; set; }
        public decimal descuentoegreso { get; set; }
        public decimal cantdescegreso { get; set; }
        public decimal totalegreso { get; set; }
        public decimal ivaegreso { get; set; }
        public decimal totalpagaregreso { get; set; }

        public string sumatotalegreso { get; set; }


    }


}
