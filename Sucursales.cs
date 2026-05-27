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
    public partial class Sucursales : Common
    {
        public Sucursales()
        {
            InitializeComponent();
        }

        private void Sucursales_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT numsucursal, razonsocial, serie, domicilio + ' ' + colonia as direccion, telefono, status FROM sucursales";
            dgvsucursales.DataSource = lDataAccess.Llena_Tabla();

        }

        private void Btnagregar_Click(object sender, EventArgs e)
        {
            string pagopermitido = "", status = "";
            if(rdbactivo.Checked == true)
            {
                status = "S";
            }
            else
            {
                status = "N";
            }
            if(rdbsi.Checked == true)
            {
                pagopermitido = "S";
            }
            else
            {
                pagopermitido = "N";
            }
            lDataAccess.SQL = String.Format("INSERT INTO sucursales(idempresa, razonsocial, numsucursal, serie, telefono, domicilio, colonia, ciudad, estado, codpostal, pagoind, status)" +
                "VALUES(2, '{0}', {1}, '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', {8}, '{9}', '{10}' )", txtrazonsocial.Text, Convert.ToInt32(txtnumsucursal.Text), txtserie.Text, txttelefono.Text, txtdomicilio.Text, txtcolonia.Text, txtciudad.Text, txtestado.Text, txtcp.Text, pagopermitido, status);

            lDataAccess.Ejecutar();
        }
    }
}
