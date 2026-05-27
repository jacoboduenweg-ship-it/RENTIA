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
    public partial class Common : Form
    {
        #region - Variables and Objects -
        const string SecurityKey = "Pr3m10M4y0R";
        protected const string PhotographPrefix = "IMG";
        protected const string PhotographCredentialFront = "CF";
        protected const string PhotographCredentialBack = "CT";
        protected const string PhotographFirm = "CFIR";
        protected const string PhotographFileExtension = ".bmp";
        protected AccesoDatos lDataAccess;
        #endregion

        #region - Methods -
        public Common()
        {
            lDataAccess = new AccesoDatos(Seguridad.EncriptacionUno.DeCodifica2(Settings.Default.DataConn, SecurityKey));
            if (!lDataAccess.Crear_Conexion())
                MessageBox.Show("No existe conexión hacia la base de datos.\nError descriptivo: " + lDataAccess.Error,
                    "ERROR EN LA CONEXIÓN", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected string CryptAsPW(string toEncrypt)
        {
            string crypted = string.Empty;
            const string TEXT = "A1!%3aC5&*Bnfue%wmmkI(0aCv#2Jmld!baHierrtL;P{anYrhUuuS&mNbyswwjdjOJjjaoioC,rU*889A76";
                                 
            for (int i = 0; i < toEncrypt.Length; i++)
                crypted += Convert.ToChar((int)Convert.ToChar(toEncrypt.Substring(i, 1)) + (int)Convert.ToChar(TEXT.Substring(i, 1)) - (int)Convert.ToChar(TEXT.Substring(i + 1, 1)));

            return crypted;
        }

        protected void CleanProperties()
        {
            UserName = null;
            UserPass = null;
            UserRole = null;
            IdEmpresa = null;
            IdSucursal = null;
        }
  
        protected void UploadImageToServer(PictureEdit pictureEdit, string filename)
        {

            
           
            try
            {
                if (pictureEdit.Image == null)
                    return;

                filename += ".bmp";
                string ftpFilename = String.Format("ftp://{0}/{1}", Server, filename);
                string localFilename = ImagesPath + filename;

                File.Delete(localFilename);

                if (!File.Exists(localFilename))
                {
                    
                    pictureEdit.Image.Save(localFilename, ImageFormat.Bmp);
                }

                //File.Replace(localFilename, localFilename, backUpOfFileToReplace);

                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpFilename);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new NetworkCredential(Settings.Default.UserFTP, "@Mz374wjs");
                Stream ftpStream = request.GetRequestStream();
                FileStream file = File.OpenRead(localFilename);
                int length = 1024;
                byte[] buffer = new byte[length];
                int bytesRead = 0;
                do
                {
                    bytesRead = file.Read(buffer, 0, length);
                    ftpStream.Write(buffer, 0, bytesRead);
                }
                while (bytesRead != 0);
                file.Close();
                ftpStream.Close();
                MessageBox.Show("Imagen creada y subida de manera correcta: " + localFilename);

        }
            catch (Exception exc)
            {
                MessageBox.Show("Error al crear la imagen y publicarla: " + exc.Message);
            }
}

        public void MuestraFoto(PictureEdit picBox, string rutaFoto)
        {
            if (rutaFoto.Equals(string.Empty))
                return;

            string rutaFotoFTP = string.Empty;

            try
            {
                if (!File.Exists(rutaFoto))
                {
                    if (rutaFoto.Contains(ImagesPath))
                        rutaFotoFTP = rutaFoto.Remove(0, ImagesPath.Length);

                    string ftpFilename = string.Format("ftp://{0}/{1}", "169.197.183.51", rutaFotoFTP);

                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(new Uri(ftpFilename));
                    request.Method = WebRequestMethods.Ftp.DownloadFile;
                    request.Credentials = new NetworkCredential(Settings.Default.UserFTP, "@Mz374wjs");
                    request.UseBinary = true;
                    request.UsePassive = true;

                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                    using (Stream reader = response.GetResponseStream())
                    using (FileStream fileStream = new FileStream(rutaFoto, FileMode.Create))
                    {
                        byte[] buffer = new byte[2048];
                        int bytesRead;
                        while ((bytesRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fileStream.Write(buffer, 0, bytesRead);
                        }
                    }
                }

                // ✅ Verificar que el archivo existe y tiene contenido antes de cargarlo
                if (!File.Exists(rutaFoto) || new FileInfo(rutaFoto).Length == 0)
                {
                    MessageBox.Show("El archivo de imagen está vacío o no se descargó correctamente.");
                    return;
                }

                // ✅ Liberar imagen anterior
                if (picBox.Image != null)
                {
                    Image imagenAnterior = picBox.Image;
                    picBox.Image = null;
                    imagenAnterior.Dispose();
                }

                // ✅ Cargar con FromFile directamente (no necesita stream abierto)
                //    Y hacer una copia en memoria para no bloquear el archivo
                using (Image imagenTemporal = Image.FromFile(rutaFoto))
                {
                    picBox.Image = new Bitmap(imagenTemporal); // Copia independiente en memoria
                } // imagenTemporal se libera, pero picBox.Image (la copia) sigue válida

            }
            catch (OutOfMemoryException)
            {
                // GDI+ lanza OutOfMemoryException cuando el archivo está corrupto
                MessageBox.Show("La imagen está corrupta o el formato no es compatible.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        protected string DateTimeFormat(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        protected string DateFormat(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd");
        }

        protected void Imprimir(XtraReport report)
        {
            Reporteador r = new Reporteador(report);
            r.Show();
        }
        protected void Imprimir(Type pClass, DataSet ds)
        {
            XtraReport report = Activator.CreateInstance(pClass) as XtraReport;
            report.DataSource = ds;
            Reporteador r = new Reporteador(report);
            r.Show();
        }

        public string EnLetrasMoneda(string num)
        {
            string res, dec = "";
            Int64 entero;
            int decimales;
            double nro;

            try
            {
                nro = Convert.ToDouble(num);
            }
            catch
            {
                return "";
            }

            entero = Convert.ToInt64(Math.Truncate(nro));
            decimales = Convert.ToInt32(Math.Round((nro - entero) * 100, 2));
            dec = decimales.ToString("00") + "/100";

            res = String.Format("{0} PESOS {1} M.N.",toText(Convert.ToDouble(entero)), dec);
            return res;
        }

        public string EnLetras(string num)
        {
            string res, dec = "";
            Int64 entero;
            int decimales;
            double nro;

            try
            {
                nro = Convert.ToDouble(num);
            }
            catch
            {
                return "";
            }

            entero = Convert.ToInt64(Math.Truncate(nro));
            decimales = Convert.ToInt32(Math.Round((nro - entero) * 100, 2));
            dec = decimales.ToString("00") + "/100";

            res = String.Format("{0} {1}", toText(Convert.ToDouble(entero)), dec);
            return res;
        }

        private string toText(double value)
        {
            string Num2Text = "";
            value = Math.Truncate(value);
            if (value == 0) Num2Text = "CERO";
            else if (value == 1) Num2Text = "UNO";
            else if (value == 2) Num2Text = "DOS";
            else if (value == 3) Num2Text = "TRES";
            else if (value == 4) Num2Text = "CUATRO";
            else if (value == 5) Num2Text = "CINCO";
            else if (value == 6) Num2Text = "SEIS";
            else if (value == 7) Num2Text = "SIETE";
            else if (value == 8) Num2Text = "OCHO";
            else if (value == 9) Num2Text = "NUEVE";
            else if (value == 10) Num2Text = "DIEZ";
            else if (value == 11) Num2Text = "ONCE";
            else if (value == 12) Num2Text = "DOCE";
            else if (value == 13) Num2Text = "TRECE";
            else if (value == 14) Num2Text = "CATORCE";
            else if (value == 15) Num2Text = "QUINCE";
            else if (value < 20) Num2Text = "DIECI" + toText(value - 10);
            else if (value == 20) Num2Text = "VEINTE";
            else if (value < 30) Num2Text = "VEINTI" + toText(value - 20);
            else if (value == 30) Num2Text = "TREINTA";
            else if (value == 40) Num2Text = "CUARENTA";
            else if (value == 50) Num2Text = "CINCUENTA";
            else if (value == 60) Num2Text = "SESENTA";
            else if (value == 70) Num2Text = "SETENTA";
            else if (value == 80) Num2Text = "OCHENTA";
            else if (value == 90) Num2Text = "NOVENTA";
            else if (value < 100) Num2Text = toText(Math.Truncate(value / 10) * 10) + " Y " + toText(value % 10);
            else if (value == 100) Num2Text = "CIEN";
            else if (value < 200) Num2Text = "CIENTO " + toText(value - 100);
            else if ((value == 200) || (value == 300) || (value == 400) || (value == 600) || (value == 800)) Num2Text = toText(Math.Truncate(value / 100)) + "CIENTOS";
            else if (value == 500) Num2Text = "QUINIENTOS";
            else if (value == 700) Num2Text = "SETECIENTOS";
            else if (value == 900) Num2Text = "NOVECIENTOS";
            else if (value < 1000) Num2Text = toText(Math.Truncate(value / 100) * 100) + " " + toText(value % 100);
            else if (value == 1000) Num2Text = "MIL";
            else if (value < 2000) Num2Text = "MIL " + toText(value % 1000);
            else if (value < 1000000)
            {
                Num2Text = toText(Math.Truncate(value / 1000)) + " MIL";
                if ((value % 1000) > 0) Num2Text = Num2Text + " " + toText(value % 1000);
            }

            else if (value == 1000000) Num2Text = "UN MILLON";
            else if (value < 2000000) Num2Text = "UN MILLON " + toText(value % 1000000);
            else if (value < 1000000000000)
            {
                Num2Text = toText(Math.Truncate(value / 1000000)) + " MILLONES ";
                if ((value - Math.Truncate(value / 1000000) * 1000000) > 0) Num2Text = Num2Text + " " + toText(value - Math.Truncate(value / 1000000) * 1000000);
            }

            else if (value == 1000000000000) Num2Text = "UN BILLON";
            else if (value < 2000000000000) Num2Text = "UN BILLON " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);

            else
            {
                Num2Text = toText(Math.Truncate(value / 1000000000000)) + " BILLONES";
                if ((value - Math.Truncate(value / 1000000000000) * 1000000000000) > 0) Num2Text = Num2Text + " " + toText(value - Math.Truncate(value / 1000000000000) * 1000000000000);
            }
            return Num2Text;

        }

        public IEnumerable<DateTime> EachDay(DateTime from, DateTime thru)
        {
            for (var day = from.Date; day.Date <= thru.Date; day = day.AddDays(1))
                yield return day;
        }

        protected bool EsDomingoOFestivo(DateTime diaDePago)
        {
            //Si es DOMINGO
            if (diaDePago.DayOfWeek == DayOfWeek.Sunday)
                return true;
            //Si es DÍA FESTIVO
            lDataAccess.SQL = String.Format(
                "SELECT COUNT(1) es_festivo " +
                "FROM diasfestivos " +
                "WHERE fecha = '{0}'",
                DateFormat(diaDePago));
            lDataAccess.Buscar_Primero();
            if (lDataAccess.Renglon != null && Convert.ToInt16(lDataAccess.Renglon["ES_FESTIVO"]) >= 1)
                return true;

            return false;
        }
        #endregion

        #region - Global Properties -
        protected string User
        {
            get { return Settings.Default.User; }
            set { Settings.Default.User = value; }
        }
        protected string UserName
        {
            get { return Settings.Default.UserName; }
            set { Settings.Default.UserName = value; }
        }

        protected string UserRole
        {
            get { return Settings.Default.UserRole; }
            set { Settings.Default.UserRole = value; }
        }

        protected string UserPass
        {
            get { return Settings.Default.UserPass; }
            set { Settings.Default.UserPass = value; }
        }

        protected string IdEmpresa
        {
            get { return Settings.Default.IdEmpresa; }
            set
            {
                Settings.Default.IdEmpresa = value;
                Settings.Default.Save();
            }
        }

        protected string IdSucursal
        {
            get { return Settings.Default.IdSucursal; }
            set
            {
                Settings.Default.IdSucursal = value;
                Settings.Default.Save();
            }
        }

        protected string ImagesPath
        {
            get { return Settings.Default.ImagesPath; }
        }

        protected string Server
        {
            get { return Seguridad.EncriptacionUno.DeCodifica2(Settings.Default.Server, SecurityKey); }
        }
        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Common
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "Common";
            this.Load += new System.EventHandler(this.Common_Load);
            this.ResumeLayout(false);

        }

        private void Common_Load(object sender, EventArgs e)
        {

        }
    }
}
