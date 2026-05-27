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
    public partial class ampliarplazo : Common
    {
        public ampliarplazo()
        {
            InitializeComponent();
        }

        private void Ampliarplazo_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT idsucursal, razonsocial FROM sucursales";
            cmbsucursales.DataSource = lDataAccess.Llena_Tabla();

            cmbsucursales.DisplayMember = "razonsocial";
            cmbsucursales.ValueMember = "idsucursal";

        }

        private void Btnbuscar_Click(object sender, EventArgs e)
        {
            int numpagare = Convert.ToInt32(txtpagare.Text);
            int sucursal = Convert.ToInt32(cmbsucursales.SelectedValue);

            lDataAccess.SQL = String.Format("SELECT idpagare FROM pagares WHERE numpagare = {0} AND idsucursal = {1}", numpagare, sucursal);

            lDataAccess.Buscar_Primero();

            int idpagare = Convert.ToInt32(lDataAccess.Renglon["idpagare"]);

            lDataAccess.SQL = String.Format("SELECT * FROM pagaresperiodos WHERE idpagare = {0} AND idrecibo IS NULL", idpagare);
            dgvpagares.DataSource = lDataAccess.Llena_Tabla();

            dgvpagares.Columns[3].DefaultCellStyle.BackColor = Color.LightBlue;
            dgvpagares.Columns[4].DefaultCellStyle.BackColor = Color.LightBlue;
            dgvpagares.Columns[7].DefaultCellStyle.BackColor = Color.LightBlue;
            dgvpagares.Columns[8].DefaultCellStyle.BackColor = Color.LightBlue;
            dgvpagares.Columns[14].DefaultCellStyle.BackColor = Color.LightBlue;
            dgvpagares.Columns[15].DefaultCellStyle.BackColor = Color.LightBlue;
            dgvpagares.Columns[18].DefaultCellStyle.BackColor = Color.LightBlue;



            decimal nuevopago = Convert.ToDecimal(dgvpagares[4, 0].Value) / 2;
            int nuevoplazo = (dgvpagares.Rows.Count - 1) * 2;
            int nuevoplazo2 = (nuevoplazo / 2) + Convert.ToInt32(dgvpagares[14, 0].Value);
                
            



            int pagoooo = dgvpagares.Rows.Count;


            int nuevonumpago = 0;


            DateTime fechapago = Convert.ToDateTime(DateFormat(Convert.ToDateTime(dgvpagares[3, pagoooo - 2].Value)));
            for (int i = 1; i <= ((nuevoplazo / 2)); i++)
            {
                nuevonumpago = (Convert.ToInt32(dgvpagares[14, pagoooo - 2].Value)) + i;

                if (fechapago.Day >= 1 && fechapago.Day <= 15)
                {
                    fechapago = new DateTime(fechapago.Year, fechapago.Month,
                        DateTime.DaysInMonth(fechapago.Year, fechapago.Month));
             

                    if (i == 1)
                    {
                        dgvampliacion.Rows.Add(fechapago.ToString("dd/MM/yyyy"), nuevopago, nuevoplazo2, nuevonumpago);
                    }
                    else
                    {
                        dgvampliacion.Rows.Add(fechapago.ToString("dd/MM/yyyy"), nuevopago, nuevoplazo2, nuevonumpago);
                    }

                }
                else
                {
                    fechapago = new DateTime(fechapago.Year, fechapago.Month,
                        DateTime.DaysInMonth(fechapago.Year, fechapago.Month));
                    fechapago = fechapago.AddDays(15);

                    if (i == 1)
                    {
                        dgvampliacion.Rows.Add(fechapago.ToString("dd/MM/yyyy"), nuevopago, nuevoplazo2, nuevonumpago);
                    }
                    else
                    {
                        dgvampliacion.Rows.Add(fechapago.ToString("dd/MM/yyyy"), nuevopago, nuevoplazo2, nuevonumpago);
                    }

                }





            }




        }

        private void Btnampliar_Click(object sender, EventArgs e)
        {

            lDataAccess.SQL = String.Format("UPDATE pagaresperiodos SET numquincenas = {0} WHERE idpagare = {1}",
                Convert.ToInt32(dgvampliacion[2, 0].Value),
                Convert.ToInt32(dgvpagares[1, 0].Value)
                );

            lDataAccess.Ejecutar();

            lDataAccess.SQL = String.Format("UPDATE pagaresperiodos SET pago = {0} WHERE idpagare = {1} AND idrecibo IS NULL",
                Convert.ToDecimal(dgvampliacion[1, 0].Value),
                Convert.ToInt32(dgvpagares[1, 0].Value)
                );

            lDataAccess.Ejecutar();

            for (int i = 0; i < dgvampliacion.Rows.Count - 1; i++)
            {
                lDataAccess.SQL = String.Format("INSERT INTO pagaresperiodos(idempresa, " +
                    "idpagare, idsucursal, fecha, pago, interes, capital, montoprestamo, " +
                    "montoprestamototal, montointeres, montointeresmensual, interesquincenal, " +
                    "interesmensual, numquincenas, numpago, " +
                    "fechapago) " +
                    "VALUES( {0}, {1}, {2}, '{3}', {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, " +
                    "{12}, {13}, {14}, '{15}') ",
                    Convert.ToInt32(dgvpagares[0, 0].Value),
                    Convert.ToInt32(dgvpagares[1, 0].Value),
                    Convert.ToInt32(dgvpagares[2, 0].Value),
                    DateFormat(Convert.ToDateTime(dgvampliacion[0, i].Value)),
                    Convert.ToDecimal(dgvampliacion[1, i].Value),
                    Convert.ToDecimal(dgvpagares[5, 0].Value),
                    Convert.ToDecimal(dgvpagares[6, 0].Value),
                    Convert.ToDecimal(dgvpagares[7, 0].Value),
                    Convert.ToDecimal(dgvpagares[8, 0].Value),
                    Convert.ToDecimal(dgvpagares[9, 0].Value),
                    Convert.ToDecimal(dgvpagares[10, 0].Value),
                    Convert.ToDecimal(dgvpagares[11, 0].Value),
                    Convert.ToDecimal(dgvpagares[12, 0].Value),
                    Convert.ToInt32(dgvampliacion[2, i].Value),
                    Convert.ToInt32(dgvampliacion[3, i].Value),
                    DateFormat(Convert.ToDateTime(dgvampliacion[0, i].Value))
                    );

                lDataAccess.Ejecutar();

                
            }
            dgvampliacion.Rows.Clear();
            MessageBox.Show("Plazo ampliado con exito.");

        }
    }
}
