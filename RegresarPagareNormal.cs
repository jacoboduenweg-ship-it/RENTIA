using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ValesOro
{
    public partial class RegresarPagareNormal : Common
    {
        public RegresarPagareNormal()
        {
            InitializeComponent();
        }

        private void SimpleButton2_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT idpagare FROM vales WHERE folio = {0}", Convert.ToInt32(txtvale.Text));
            lDataAccess.Buscar_Primero();
            int idpagare = 0;
            idpagare = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);

            lDataAccess.SQL = String.Format("DELETE FROM pagaresperiodos WHERE idpagare = {0} AND numpago >= {1}", idpagare, Convert.ToInt32(txtnumpago.Text));

            lDataAccess.Ejecutar();

            lDataAccess.SQL = String.Format("SELECT pago FROM pagaresperiodos WHERE idpagare = {0}", idpagare);
            lDataAccess.Buscar_Ultimo();
            decimal pago = 0;
            pago = Convert.ToDecimal(lDataAccess.Renglon["pago"]);
            pago = pago * 2;
            lDataAccess.SQL = String.Format("UPDATE pagaresperiodos SET pago = {0} WHERE idpagare = {1} AND numpago >= {2}", pago, idpagare, Convert.ToInt32(txtdesdepago.Text));
            lDataAccess.Ejecutar();

            lDataAccess.SQL = String.Format("UPDATE pagaresperiodos SET numquincenas = {0} WHERE idpagare = {1}", Convert.ToInt32(txtquincenas.Text), idpagare);
            lDataAccess.Ejecutar();
        }

        private void RegresarPagareNormal_Load(object sender, EventArgs e)
        {

        }
    }
}
