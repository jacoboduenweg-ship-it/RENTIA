using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValesOro
{
    public class Datosbonosgenerales
    {
        public DateTime fecha1 { get; set; }
        public DateTime fecha2 { get; set; }
    }
    public class Datosbonos
    {
        public DateTime fecha1 { get; set; }
        public DateTime fecha2 { get; set; }
        public int folio { get; set; }
        public decimal montobono { get; set; }
        public string usuarioalta { get; set; }
        public DateTime fechaalta { get; set; }
        public int contador { get; set; }
    }
    public class Datosbonosasignados
    {
        public DateTime fecha1 { get; set; }
        public DateTime fecha2 { get; set; }
        public int folioasigando { get; set; }
        public decimal montobono { get; set; }
        public string usuarioasigno { get; set; }
        public DateTime fechaasignacion { get; set; }
        public string cliente { get; set; }
        public int contador { get; set; }

    }
    public class Datosbonoscanjedos
    {
        public DateTime fecha1 { get; set; }
        public DateTime fecha2 { get; set; }
        public int folio { get; set; }
        public decimal montobono { get; set; }
        public string usuariocanje { get; set; }
        public DateTime fechacanje { get; set; }
        public string cliente { get; set; }
        public int numpagare { get; set; }
        public string sucursal { get; set; }
        public int contador { get; set; }
    }
}
