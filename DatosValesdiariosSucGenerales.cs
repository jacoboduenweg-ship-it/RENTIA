using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class DatosValesdiariosSucGenerales
    {
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public int pagaresdomingo { get; set; }
        public int pagarespopular { get; set; }
        public int pagaresjardines { get; set; }
        public int pagaresnazas { get; set; }
        public int pagaresfidel { get; set; }
        public int pagarescarlos { get; set; }
        public int totalconteopagares { get; set; }
        public string totaltotal { get; set; }
    }
}
