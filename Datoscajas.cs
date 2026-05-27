using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
   public class Datoscajas
    {
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public DateTime fechaingreso { get; set; }
        public decimal cantidadingreso { get; set; }
        public string conceptoingreso { get; set; }
        public decimal saldobovedaingreso { get; set; }
        public string usuarioingreso { get; set; }
        public string saldofinalingreso { get; set; }
       
        
    }
    public class datoscajaegreso
    {
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public DateTime fechaegreso { get; set; }
        public decimal cantidadegreso { get; set; }
        public string conceptoegreso { get; set; }
        public decimal saldobovedaegreso { get; set; }
        public string usuarioegreso { get; set; }
        public string saldofinalegreso { get; set; }
    }
}
