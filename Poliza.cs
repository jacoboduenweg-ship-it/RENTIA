using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace ValesOro
{
    public partial class Poliza : Common
    {
        public Poliza()
        {
            InitializeComponent();
        }

        private void btngenerarpoliza_Click(object sender, EventArgs e)
        {

            lDataAccess.SQL = String.Format("SELECT numpoliza, reiniciapoliza FROM cuentas WHERE idsucursal = {0}", IdSucursal);
            lDataAccess.Buscar_Primero();
            var numpolizaini = lDataAccess.Renglon["reiniciapoliza"];


            DateTime fechaact = DateTime.Now;
            int numpoliza = Convert.ToInt32(numpolizaini) + fechaini.Value.Day - 1;

            if (fechaact.DayOfWeek.ToString() == "Sunday")
            {
                fechaact.AddDays(1);
            }





            TimeSpan ts = fechafin.Value - fechaini.Value;

            DateTime fecha2 = fechaini.Value;
            DateTime fecha1 = fechafin.Value;
            DateTime fechaant;
            // Difference in days.
            int differenceInDays = ts.Days;






            lDataAccess.SQL = String.Format("SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE movimiento = 'E' AND tipo = 'C'", IdSucursal);
            lDataAccess.Buscar_Primero();
            string cuenta1 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");

            lDataAccess.SQL = String.Format("SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE movimiento = 'V' AND tipo = 'A' AND idsucursal = {0}", IdSucursal);
            lDataAccess.Buscar_Primero();
            var cuenta2 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");

            lDataAccess.SQL = String.Format("SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE movimiento = 'P' AND tipo = 'A'", IdSucursal);
            lDataAccess.Buscar_Primero();
            var cuenta3 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");


            lDataAccess.SQL = String.Format("SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE movimiento = 'W' AND tipo = 'A'", IdSucursal);
            lDataAccess.Buscar_Primero();
            var cuenta5 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");


            /*lDataAccess.SQL = String.Format("SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE idsucursal = {0} AND movimiento = 'I' AND tipo = 'A'", IdSucursal);
            lDataAccess.Buscar_Primero();
            var cuenta7 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");*/

            lDataAccess.SQL = String.Format("SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE idsucursal = {0} AND movimiento = 'V' AND tipo = 'C'", IdSucursal);
            lDataAccess.Buscar_Primero();
            var cuenta8 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");




            int numpagareini = 0;
            int numpagarefin = 0;
            decimal interesrecibo = 0;
            decimal capitalrecibo = 0;
            decimal total1 = 0;
            decimal totaliva = 0;
            int numreciboini = 0;
            int numrecibofin = 0;

            lDataAccess.SQL = String.Format("SELECT numsucursal FROM sucursales WHERE idsucursal = {0}", IdSucursal);
            lDataAccess.Buscar_Primero();
            int numsucural = Convert.ToInt32(lDataAccess.Renglon["numsucursal"]);

            SaveFileDialog save = new SaveFileDialog();
            save.FileName = "SUC-" + numsucural + " - DEL " + fechaini.Value.ToString("dd-MM-yyyy") + " AL " + fechafin.Value.ToString("dd-MM-yyyy");
            // filtros
            int poliza = numpoliza;
            save.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";

            if (save.ShowDialog() == DialogResult.OK)
            {



                StreamWriter w = new StreamWriter(save.FileName);
                //try
                //{
                decimal totaltotal = 0;
                for (int k = 0; k <= differenceInDays; k++)
                {



                    decimal sumainteres = 0, sumacapital = 0, sumainteres2 = 0, sumacapital2 = 0, sumainteres3 = 0, sumacapital3 = 0, sumainteres4 = 0, sumacapital4 = 0, sumainteres5 = 0, sumacapital5 = 0, sumainteres6 = 0, sumacapital6 = 0, sumainteres7 = 0, sumacapital7 = 0, sumainteres8 = 0, sumacapital8 = 0;


                    decimal total = 0;

                    string cuentainteres1 = "", cuentacapital1 = "", cuentainteres2 = "", cuentacapital2 = "", cuentainteres3 = "", cuentacapital3 = "", cuentainteres4 = "", cuentacapital4 = "", cuentainteres5 = "", cuentacapital5 = "", cuentainteres6 = "", cuentacapital6 = "", cuentainteres7 = "", cuentacapital7 = "", cuentainteres8 = "", cuentacapital8 = "";

                    decimal prestamos = 0;

                    fecha2 = fechaini.Value.AddDays(k);
                    fechaant = fecha2.AddDays(1);
             

                    lDataAccess.SQL = String.Format(
                               "SELECT SUM(prestamos.prestamo) prestamo FROM (" +
                  "select pd.idpagare,  ISNULL(pd.prestamo, 0) prestamo " +
                  "from pagares as p, pagaresdetalle as pd, vales as v where p.idempresa = pd.idempresa " +
                  "and p.idpagare = pd.idpagare and p.idsucursal = pd.idsucursal and pd.idvale = v.idvale " +
                  "and p.idsucursal = {3} and p.idcaja = {4} and p.fecha >= '{0}' " +
                  "and p.fecha < '{1}' and p.status IN('D', 'P') and p.idsucursal = {5} AND p.tipopagare is null " +
                  "UNION " +
                  "select pd.idpagare, ISNULL(pd.prestamo, 0) prestamo " +
                  "from pagares as p, pagaresdetalle as pd, valesvirtuales as v where p.idempresa = pd.idempresa " +
                  "and p.idpagare = pd.idpagare and p.idsucursal = pd.idsucursal and pd.idvale = v.idvale " +
                  "and p.idsucursal = {3} and p.idcaja = {4} and p.fecha >= '{0}' " +
                  "and p.fecha < '{1}' and p.status IN('D', 'P') and p.idsucursal = {5} AND p.tipopagare = 'E') prestamos"
          ,
            DateFormat(fecha2),
            DateFormat(fechaant),
            IdEmpresa,
            IdSucursal,
            1,
            IdSucursal
            );
                    lDataAccess.Buscar_Primero();

                    if (lDataAccess.Renglon == null || lDataAccess.Renglon["prestamo"] is DBNull)
                    {
                        prestamos = 0;
                    }
                    else
                    {
                        prestamos = Convert.ToInt32(lDataAccess.Renglon["prestamo"]);
                    }


                    //BONOS

                    //lDataAccess.SQL = String.Format("SELECT SUM(montobono) monto FROM bonos " +
                    //    "WHERE fechacanje = '{0}' and fechacanje < '{1}' AND idsucursal = {2} AND idpagare IS NOT NULL", DateFormat(fecha2), DateFormat(fechaant), IdSucursal);

                    //lDataAccess.Buscar_Primero();

                    //if (lDataAccess.Renglon == null || lDataAccess.Renglon["monto"] is DBNull)
                    //{
                    //    prestamos += 0;
                    //}
                    //else
                    //{
                    //    prestamos += Convert.ToInt32(lDataAccess.Renglon["monto"]);
                    //}


                    lDataAccess.SQL = String.Format("SELECT ISNULL(numpagare, 0) numpagare FROM pagares " +
                                                    "WHERE fecha >= '{0}' and fecha < '{1}' " +
                                                    "AND status <> 'C' " +
                                                    "AND status <> 'X' " +
                                                    "ORDER BY numpagare",
                                                     DateFormat(fechaini.Value),
                                                     DateFormat(fechafin.Value.AddDays(1))
                                                    );
                    lDataAccess.Buscar_Primero();
                    if (lDataAccess.Renglon != null)
                    {
                        numpagareini = Convert.ToInt32(lDataAccess.Renglon["numpagare"]);

                    }
                    lDataAccess.Buscar_Ultimo();
                    if (lDataAccess.Renglon != null)
                    {
                        numpagarefin = Convert.ToInt32(lDataAccess.Renglon["numpagare"]);

                    }

                    lDataAccess.SQL = String.Format("SELECT ISNULL(SUM(pp.cantidad - pp.cantidaddesc), 0) monto FROM pagospagare pp WHERE pp.concepto = 'INTERES' and pp.fecha >= '{0}' and pp.fecha < '{1}' ",
                                                    DateFormat(fecha2),
                                                    DateFormat(fechaant)

                        );
                    lDataAccess.Buscar_Primero();



                    if (lDataAccess.Renglon != null)
                    {
                        interesrecibo = Convert.ToDecimal(lDataAccess.Renglon["monto"]);
                        interesrecibo = interesrecibo / Convert.ToDecimal(1.16);
                        totaliva = interesrecibo * Convert.ToDecimal(0.16);

                    }




                    lDataAccess.SQL = string.Format("SELECT numrecibo " +
                                                    "FROM recibos " +
                                                    "WHERE fecha = '{0}' and fecha < '{1}' " +
                                                    "AND status = 'P' AND idsucursal = {2}" +
                                                    "ORDER BY numrecibo",
                                                    DateFormat(fecha2),
                                                    DateFormat(fechaant),
                                                    IdSucursal);
                    lDataAccess.Buscar_Primero();
                    if (lDataAccess.Renglon != null)
                    {
                        numreciboini = Convert.ToInt32(lDataAccess.Renglon["numrecibo"]);
                    }
                    lDataAccess.Buscar_Ultimo();
                    if (lDataAccess.Renglon != null)
                    {
                        numrecibofin = Convert.ToInt32(lDataAccess.Renglon["numrecibo"]);
                    }



                    lDataAccess.SQL = String.Format("SELECT ISNULL(SUM(rd.monto), 0) monto " +
                                                   "FROM recibos r, " +
                                                   "recibosdetalle rd " +
                                                   "WHERE r.idrecibo = rd.idrecibo " +
                                                   "AND rd.concepto = 'CAPITAL' " +
                                                   "AND r.fecha >= '{0}' and r.fecha < '{1}' " +
                                                   "AND status = 'P' " +
                                                   "AND r.idsucursal = {2}",
                                                   DateFormat(fecha2),
                                                   DateFormat(fechaant),
                                                   IdSucursal
                       );
                    lDataAccess.Buscar_Primero();



                    if (lDataAccess.Renglon != null)
                    {
                        capitalrecibo = Convert.ToDecimal(lDataAccess.Renglon["monto"]);
                    }



                    lDataAccess.SQL = String.Format("SELECT ISNULL(SUM(rd.monto), 0) monto " +
                                                "FROM recibos r, " +
                                                "recibosdetalle rd " +
                                                "WHERE r.idrecibo = rd.idrecibo " +
                                                "AND rd.concepto = 'INTERES' " +
                                                "AND r.fecha >= '{0}' and r.fecha < '{1}' " +
                                                "AND status = 'P' " +
                                                "AND r.idsucursal = {2}",
                                                DateFormat(fecha2),
                                                DateFormat(fechaant),
                                                IdSucursal
                    );
                    lDataAccess.Buscar_Primero();



                    if (lDataAccess.Renglon != null)
                    {
                        interesrecibo = Convert.ToDecimal(lDataAccess.Renglon["monto"]);
                    }


                    total1 = prestamos + prestamos;

                    if (fechaant.Month < fecha2.Month)
                    {
                        poliza = Convert.ToInt32(numpolizaini);
                    }
                    if (prestamos != 0 || capitalrecibo != 0 || total1 != 0 || interesrecibo != 0)
                    {

                        w.WriteLine("P" + "  " + fecha2.ToString("yyyyMMdd") + "  " + "003" + "  " + poliza.ToString("00000000") + " " + "1" + " " + "0" + "          " + "PRESTAMOS Y PAGOS DEL DIA" + "                                                                            " + "11" + " " + "0" + " " + "0");

                        if (prestamos > 0)
                        {
                            w.WriteLine("M" + "  " + cuenta8 + "                       " + "PRESTAMOS" + "  " + "0" + " " + prestamos.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + numpagareini + " - " + numpagarefin);
                        }
                      

                      

                            if (prestamos > 0)
                            {
                                w.WriteLine("M" + "  " + cuenta2 + "                       " + "PRESTAMOS" + "  " + "1" + " " + prestamos.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + numpagareini + " - " + numpagarefin);
                            }




                            //w.WriteLine("M" + "  " + cuenta1 + "                       " + "PAG Y ABON" + " " + "0" + " " + total.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + numreciboini + " - " + numrecibofin);

                            //if (Convert.ToInt32(IdSucursal) == 1)
                            //{
                            //    if (totaliva > 0)
                            //    {
                            //        w.WriteLine("M" + "  " + cuenta5 + "                       " + "PAG Y ABON" + " " + "1" + " " + totaliva.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + numreciboini + " - " + numrecibofin);
                            //    }
                            //}


                            bool vacio = true;




                            lDataAccess.SQL = String.Format("SELECT pp.numrecibo, p.idsucursal, ISNULL(pp.cantidad - pp.cantidaddesc, 0) cantidad, RTRIM(pp.concepto) concepto FROM pagospagare pp, pagares p WHERE pp.idpagare = p.idpagare AND concepto <> 'COMISION' AND pp.fecha >= '{0}' AND pp.fecha < '{1}' ", DateFormat(fecha2), DateFormat(fechaant));
                            dgvpagaressucursales.DataSource = lDataAccess.Llena_Tabla();
                            int ultimorecibo = 0, primerrecibo = 0;

                            lDataAccess.SQL = String.Format("SELECT pp.numrecibo FROM pagospagare pp, recibos r WHERE r.numrecibo = pp.numrecibo AND r.idsucursal = {2} AND pp.fecha >= '{0}' AND pp.fecha < '{1}' ORDER BY pp.numrecibo", DateFormat(fecha2), DateFormat(fechaant), IdSucursal);

                            lDataAccess.Buscar_Primero();

                            if (lDataAccess.Renglon == null)
                            {
                                vacio = false;
                            }
                            else
                            {
                                primerrecibo = Convert.ToInt32(lDataAccess.Renglon["numrecibo"]);

                                lDataAccess.Buscar_Ultimo();

                                ultimorecibo = Convert.ToInt32(lDataAccess.Renglon["numrecibo"]);

                            }

                            if (vacio)
                            {



                                for (int i = 0; i < dgvpagaressucursales.Rows.Count - 1; i++)
                                {
                                    if (Convert.ToInt32(dgvpagaressucursales[1, i].Value) == 1)
                                    {


                                        if (dgvpagaressucursales[3, i].Value.ToString() == "INTERES")
                                        {
                                            sumainteres += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                            lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N' AND idsucursal = 1";

                                            lDataAccess.Buscar_Primero();

                                            cuentainteres1 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");



                                        }
                                        if (dgvpagaressucursales[3, i].Value.ToString() == "CAPITAL")
                                        {
                                            sumacapital += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                            lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V' AND idsucursal = 1";


                                            lDataAccess.Buscar_Primero();

                                            cuentacapital1 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");

                                        }


                                    }

                                    if (Convert.ToInt32(dgvpagaressucursales[1, i].Value) == 2)
                                    {


                                        if (dgvpagaressucursales[3, i].Value.ToString() == "INTERES")
                                        {
                                            sumainteres2 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                            lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N' AND idsucursal = 2";

                                            lDataAccess.Buscar_Primero();

                                            cuentainteres2 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");
                                        }
                                        if (dgvpagaressucursales[3, i].Value.ToString() == "CAPITAL")
                                        {
                                            sumacapital2 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                            lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V' AND idsucursal = 2";

                                            lDataAccess.Buscar_Primero();

                                            cuentacapital2 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");
                                        }

                                    }

                                    if (Convert.ToInt32(dgvpagaressucursales[1, i].Value) == 3)
                                    {


                                        if (dgvpagaressucursales[3, i].Value.ToString() == "INTERES")
                                        {
                                            sumainteres3 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                            lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N' AND idsucursal = 3";

                                            lDataAccess.Buscar_Primero();

                                            cuentainteres3 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");
                                        }
                                        if (dgvpagaressucursales[3, i].Value.ToString() == "CAPITAL")
                                        {
                                            sumacapital3 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                            lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V' AND idsucursal = 3";

                                            lDataAccess.Buscar_Primero();

                                            cuentacapital3 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");
                                        }

                                    }

                                    if (Convert.ToInt32(dgvpagaressucursales[1, i].Value) == 4)
                                    {


                                        if (dgvpagaressucursales[3, i].Value.ToString() == "INTERES")
                                        {
                                            sumainteres4 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                            lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N' AND idsucursal in ( 4)";

                                            lDataAccess.Buscar_Primero();

                                            cuentainteres4 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");
                                        }
                                        if (dgvpagaressucursales[3, i].Value.ToString() == "CAPITAL")
                                        {
                                            sumacapital4 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                            lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V' AND idsucursal in ( 4)";

                                            lDataAccess.Buscar_Primero();

                                            cuentacapital4 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", "");
                                        }

                                    }

                                    //if (Convert.ToInt32(dgvpagaressucursales[1, i].Value) == 5)
                                    //{


                                    //    if (dgvpagaressucursales[3, i].Value.ToString() == "INTERES")
                                    //    {
                                    //        sumainteres5 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                    //        lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N' AND idsucursal = 5";

                                    //        lDataAccess.Buscar_Primero();

                                    //        cuentainteres5 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", ""); ;
                                    //    }
                                    //    if (dgvpagaressucursales[3, i].Value.ToString() == "CAPITAL")
                                    //    {
                                    //        sumacapital5 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                    //        lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V' AND idsucursal = 5";

                                    //        lDataAccess.Buscar_Primero();

                                    //        cuentacapital5 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", ""); ;
                                    //    }

                                    //}

                                    //if (Convert.ToInt32(dgvpagaressucursales[1, i].Value) == 6)
                                    //{


                                    //    if (dgvpagaressucursales[3, i].Value.ToString() == "INTERES")
                                    //    {
                                    //        sumainteres6 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                    //        lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N' AND idsucursal = 6";

                                    //        lDataAccess.Buscar_Primero();

                                    //        cuentainteres6 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", ""); ;
                                    //    }
                                    //    if (dgvpagaressucursales[3, i].Value.ToString() == "CAPITAL")
                                    //    {
                                    //        sumacapital6 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                    //        lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V' AND idsucursal = 6";

                                    //        lDataAccess.Buscar_Primero();

                                    //        cuentacapital6 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", ""); ;
                                    //    }

                                    //}

                                    //if (Convert.ToInt32(dgvpagaressucursales[1, i].Value) == 7)
                                    //{


                                    //    if (dgvpagaressucursales[3, i].Value.ToString() == "INTERES")
                                    //    {
                                    //        sumainteres7 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                    //        lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N' AND idsucursal = 7";

                                    //        lDataAccess.Buscar_Primero();

                                    //        cuentainteres7 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", ""); ;
                                    //    }
                                    //    if (dgvpagaressucursales[3, i].Value.ToString() == "CAPITAL")
                                    //    {
                                    //        sumacapital7 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                    //        lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V' AND idsucursal = 7";

                                    //        lDataAccess.Buscar_Primero();

                                    //        cuentacapital7 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", ""); ;
                                    //    }

                                    //}

                                    //if (Convert.ToInt32(dgvpagaressucursales[1, i].Value) == 8)
                                    //{


                                    //    if (dgvpagaressucursales[3, i].Value.ToString() == "INTERES")
                                    //    {
                                    //        sumainteres8 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                    //        lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N' AND idsucursal = 8";

                                    //        lDataAccess.Buscar_Primero();

                                    //        cuentainteres8 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", ""); ;

                                    //    }
                                    //    if (dgvpagaressucursales[3, i].Value.ToString() == "CAPITAL")
                                    //    {
                                    //        sumacapital8 += Convert.ToDecimal(dgvpagaressucursales[2, i].Value);

                                    //        lDataAccess.SQL = "SELECT RTRIM(numcuenta) numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V' AND idsucursal = 8";

                                    //        lDataAccess.Buscar_Primero();

                                    //        cuentacapital8 = lDataAccess.Renglon["numcuenta"].ToString().Replace("-", ""); ;
                                    //    }

                                    //}





                                }










                               
                                    if (sumainteres > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentainteres1 + "                       " + "PAG Y ABON" + " " + "1" + " " + (sumainteres / Convert.ToDecimal(1.16)).ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                    }
                                    if (sumacapital > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentacapital1 + "                       " + "PAG Y ABON" + " " + "1" + " " + sumacapital.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + "PRESTAMOS Y PAGOS DEL DIA");

                                    }

                                    if (sumainteres2 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentainteres2 + "                       " + "PAG Y ABON" + " " + "1" + " " + (sumainteres2 / Convert.ToDecimal(1.16)).ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                    }
                                    if (sumacapital2 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentacapital2 + "                       " + "PAG Y ABON" + " " + "1" + " " + sumacapital2.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + "PRESTAMOS Y PAGOS DEL DIA");

                                    }

                                    if (sumainteres3 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentainteres3 + "                       " + "PAG Y ABON" + " " + "1" + " " + (sumainteres3 / Convert.ToDecimal(1.16)).ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                    }
                                    if (sumacapital3 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentacapital3 + "                       " + "PAG Y ABON" + " " + "1" + " " + sumacapital3.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + "PRESTAMOS Y PAGOS DEL DIA");

                                    }

                                    if (sumainteres4 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentainteres4 + "                       " + "PAG Y ABON" + " " + "1" + " " + (sumainteres4 / Convert.ToDecimal(1.16)).ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                    }
                                    if (sumacapital4 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentacapital4 + "                       " + "PAG Y ABON" + " " + "1" + " " + sumacapital4.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + "PRESTAMOS Y PAGOS DEL DIA");

                                    }

                                    if (sumainteres5 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentainteres5 + "                       " + "PAG Y ABON" + " " + "1" + " " + (sumainteres5 / Convert.ToDecimal(1.16)).ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                    }
                                    if (sumacapital5 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentacapital5 + "                       " + "PAG Y ABON" + " " + "1" + " " + sumacapital5.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + "PRESTAMOS Y PAGOS DEL DIA");

                                    }

                                    if (sumainteres6 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentainteres6 + "                       " + "PAG Y ABON" + " " + "1" + " " + (sumainteres6 / Convert.ToDecimal(1.16)).ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                    }
                                    if (sumacapital6 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentacapital6 + "                       " + "PAG Y ABON" + " " + "1" + " " + sumacapital6.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + "PRESTAMOS Y PAGOS DEL DIA");

                                    }

                                    if (sumainteres7 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentainteres7 + "                       " + "PAG Y ABON" + " " + "1" + " " + (sumainteres7 / Convert.ToDecimal(1.16)).ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                    }
                                    if (sumacapital7 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentacapital7 + "                       " + "PAG Y ABON" + " " + "1" + " " + sumacapital7.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + "PRESTAMOS Y PAGOS DEL DIA");

                                    }

                                    if (sumainteres8 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentainteres8 + "                       " + "PAG Y ABON" + " " + "1" + " " + (sumainteres8 / Convert.ToDecimal(1.16)).ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                    }
                                    if (sumacapital8 > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuentacapital8 + "                       " + "PAG Y ABON" + " " + "1" + " " + sumacapital8.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + "PRESTAMOS Y PAGOS DEL DIA");

                                    }
                                
                               
                                    if (totaliva > 0)
                                    {
                                        w.WriteLine("M" + "  " + cuenta5 + "                       " + "PAG Y ABON" + " " + "1" + " " + totaliva.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + numreciboini + " - " + numrecibofin);
                                    }
                                
                                total = sumainteres + sumainteres2 + sumainteres3 + sumainteres4 + sumainteres5 + sumainteres6 + sumainteres7 + sumainteres8 + sumacapital + sumacapital2 + sumacapital3 + sumacapital4 + sumacapital5 + sumacapital6 + sumacapital7 + sumacapital8;

                                totaltotal += total;

                                LBCAPITAL.Text = totaltotal.ToString();

                                if (Convert.ToInt32(IdSucursal) == 1)
                                {
                                    w.WriteLine("M" + "  " + cuenta1 + "                       " + "PAG Y ABON" + " " + "0" + " " + total.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);
                                }
                                else
                                {
                                    w.WriteLine("M" + "  " + cuenta2 + "                       " + "PAG Y ABON" + " " + "0" + " " + total.ToString("00000000000000000.00") + " " + "0" + "          " + "0.0" + "                  " + primerrecibo + " - " + ultimorecibo);

                                }




                            }


                        

                        poliza += 1;

                    }




                }



                w.Close();
                MessageBox.Show("Archivo .txt generado exitosamente." /*+ "   " + totaltotal.ToString()*/);
                //}
                //    catch
                //{
                //    MessageBox.Show("Error al generar el archivo.");
                //}







            }
        }
            private void Poliza_Load(object sender, EventArgs e)
            {
                //lDataAccess.SQL = "SELECT numcuenta FROM cuentasdetalle WHERE tipo = 'A' AND movimiento = 'N'";
                //dgvinteresrecibido.DataSource = lDataAccess.Llena_Tabla();

                //lDataAccess.SQL = "SELECT numcuenta FROM cuentasdetalle WHERE tipo = 'C' AND movimiento = 'V'";
                //dgvcapitalrecibido.DataSource = lDataAccess.Llena_Tabla();

                lDataAccess.SQL = "SELECT idsucursal FROM sucursales WHERE idsucursal <> 2";
                dgvsucursales.DataSource = lDataAccess.Llena_Tabla();

            }
    }
    
}
