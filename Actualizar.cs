using ADEstandar;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Windows.Forms;
using ValesOro.Properties;

namespace ValesOro
{
    public partial class Actualizar : Common
    {
        public Actualizar()
        {
            InitializeComponent();
        }

        private void SimpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
                string link = "https://www.loyer.com.mx/actualizacionPremio/SistemaVales.rar";
                string ruta = "c:\\Sistema Vales Actualizado\\SistemaVales.rar";

            System.Net.ServicePointManager.ServerCertificateValidationCallback +=
    (se, cert, chain, sslerror) =>
    {
        return true;
    };

            WebClient myWebClient = new WebClient();
                myWebClient.DownloadFile(link, ruta);
                MessageBox.Show("Programa descargado.");
            }
            catch
            {
                MessageBox.Show("Error.");
            }
        }

        private void Actualizar_Load(object sender, EventArgs e)
        {
            string instrucciones = "Instrucciones de como actualizar el sistema vales. \n \n" +
                                   "1-Dar click al boton 'Descargar Actualizacion' \n" +
                                   "2-Cerrar el sistema vales. \n" +
                                   "3-Ir a la carpeta 'Sistema Vales Actualizado' dentro de la carpeta 'C'. \n" +
                                   "4-Descomprimir la carpeta que esta dentro del archivo 'SistemaVales.rar'. \n" +
                                   "5-La carpeta descomprimida con nombre 'Debug' se debe cortar y pegar \n dentro de la carpeta 'PREMIO2020' que se encuentra en el escritorio. \n" +
                                   "6-Si pregunta '¿Si desea reemplazar los archivos?' presiones siempre 'Si'. \n \n" +
                                   "Nota: La actualizacion pesa aprox. 150 mb, tener paciencia, \n porque tardara en descargar dependiendo del internet.";
            lblinstrucciones.Text = instrucciones;
        }
    }

}
