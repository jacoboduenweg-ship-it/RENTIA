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
    public partial class DiasFestivos : Common
    {
        public DiasFestivos()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void DiasFestivos_Load(object sender, EventArgs e)
        {
            lDataAccess.SQL = "SELECT iddiafestivo, fecha, descripcion, status FROM diasfestivos";

            gcfechas.DataSource = lDataAccess.Llena_Tabla();
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            string status = "";
            if(chkstatus.Checked == true)
            {
                status = "S";
            }
            if(chkstatus.Checked == false)
            {
                status = "N";
            }
            lDataAccess.SQL = "SELECT iddiafestivo FROM diasfestivos ORDER BY iddiafestivo";
            lDataAccess.Buscar_Ultimo();
            int id = Convert.ToInt32(lDataAccess.Renglon["iddiafestivo"]);
            id = id + 1;

            lDataAccess.SQL = String.Format("INSERT INTO diasfestivos (idempresa, iddiafestivo, fecha, descripcion, status, ultimamodificacion)" +
                                            "VALUES (2, {4}, '{0}', '{1}', '{2}', '{3}')",
                                            DateFormat(fecha.Value),
                                            txtdescripcion.Text,
                                            status,
                                            DateFormat(DateTime.Now),
                                            id);
            lDataAccess.Ejecutar();

            lDataAccess.SQL = "SELECT iddiafestivo fecha, descripcion, status FROM diasfestivos";
            gcfechas.DataSource = lDataAccess.Llena_Tabla();

        }

        private void Actualizar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < gcfechas.Rows.Count - 1; i++)
            {
               
                lDataAccess.SQL = String.Format("UPDATE diasfestivos SET fecha = '{0}', descripcion = '{1}', status = '{2}' WHERE iddiafestivo = {3}",
                                                 DateFormat(Convert.ToDateTime(gcfechas[1, i].Value)),
                                                 gcfechas[2, i].Value,
                                                 gcfechas[3, i].Value,
                                                 gcfechas[0, i].Value
                                                 );

             
                lDataAccess.Ejecutar();
            }
            lDataAccess.SQL = "SELECT iddiafestivo fecha, descripcion, status FROM diasfestivos";
            gcfechas.DataSource = lDataAccess.Llena_Tabla();
        }
    }
}
