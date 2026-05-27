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
    public partial class ValesDelDiaSucursales : Common
    {
        public ValesDelDiaSucursales()
        {
            InitializeComponent();
        }

        private void Btnbuscar_Click(object sender, EventArgs e)
        {
            lDataAccess.SQL = String.Format("SELECT p.numpagare Pagare,  " +
    "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, p.status Status, " +
    "ISNULL(RTRIM(c.nombre1), '') + ' ' + " +
    "ISNULL(RTRIM(c.nombre2), '') + ' ' + " +
    "ISNULL(RTRIM(c.appaterno), '') + ' ' + " +
    "ISNULL(RTRIM(c.apmaterno), '') Cliente, p.prestamo PrestamoTotal, pd.prestamo " +
    "PrestamoVale, p.fecha Fecha, " +
    "ISNULL(RTRIM(d.nombre1), '') + ' ' + " +
    "ISNULL(RTRIM(d.nombre2), '') + ' ' + " +
    "ISNULL(RTRIM(d.appaterno), '') + ' ' + " +
    "ISNULL(RTRIM(d.apmaterno), '') distribuidor, " +
    "p.idsucursal " +
    "FROM pagares p, clientes c, pagaresdetalle pd, clientes d, vales v " +
    "WHERE p.idpagare = pd.idpagare " +
    "AND pd.idvale = v.idvale " +
    "AND v.idcliente = d.idcliente " +
    "AND p.idcliente = c.idcliente " +
    "AND p.fecha BETWEEN '{0}' AND '{1}' " +
    "AND p.tipopagare IS NULL " +
    "UNION " +
    "SELECT p.numpagare Pagare,  " +
    "ISNULL(p.tipopagare, '') + CAST(v.folio AS varchar) folio, p.status Status, " +
    "ISNULL(RTRIM(c.nombre1), '') + ' ' + " +
    "ISNULL(RTRIM(c.nombre2), '') + ' ' + " +
    "ISNULL(RTRIM(c.appaterno), '') + ' ' + " +
    "ISNULL(RTRIM(c.apmaterno), '') Cliente, p.prestamo PrestamoTotal, pd.prestamo PrestamoVale, p.fecha Fecha, " +
    "ISNULL(RTRIM(d.nombre1), '') + ' ' + " +
    "ISNULL(RTRIM(d.nombre2), '') + ' ' + " +
    "ISNULL(RTRIM(d.appaterno), '') + ' ' + " +
    "ISNULL(RTRIM(d.apmaterno), '') distribuidor, " +
    "p.idsucursal " +
    "FROM pagares p, clientes c, pagaresdetalle pd, clientes d, valesvirtuales v " +
    "WHERE p.idpagare = pd.idpagare " +
    "AND pd.idvale = v.idvale " +
    "AND v.iddist = d.idcliente " +
    "AND p.idcliente = c.idcliente " +
    "AND p.fecha BETWEEN '{0}' AND '{1}' " +
    "ORDER BY numpagare",
                  DateFormat(fechaini.Value),
                  DateFormat(fechafin.Value)
                  
                  );

            dgvsucpopular.DataSource = lDataAccess.Llena_Tabla();

            for (int i = 0; i < dgvsucpopular.Rows.Count - 1; i++)
            {
                if (dgvsucpopular[2, i].Value.ToString() == "D")
                {
                    dgvsucpopular[2, i].Value = "DEBE";
                }
                if (dgvsucpopular[2, i].Value.ToString() == "C")
                {
                    dgvsucpopular[2, i].Value = "CANCELADO";
                }
               
            }

            decimal totalprestamo = 0, totalvale = 0;

            for (int i = 0; i < dgvsucpopular.Rows.Count - 1; i++)
            {
                if (dgvsucpopular[2, i].Value.ToString() == "DEBE")
                {
                    totalprestamo += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                    totalvale += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                }
                lblconteopagares.Text = Convert.ToString(dgvsucpopular.Rows.Count - 1);
            }

            lbltotalprestamo.Text = totalprestamo.ToString("C");
            lbltotalvales.Text = totalvale.ToString("C");

            lbltotalgeneral.Text = (totalvale).ToString("C");
            //lbltotalgeneral.Text = total de vales de sucursales

            dgvsucpopular.Sort(dgvsucpopular.Columns[8], ListSortDirection.Ascending);
        }

        private void Btnreporte_Click(object sender, EventArgs e)
        {





            FormValesDiaSucursales formvalesdias = new FormValesDiaSucursales();
            int domingo = 0, popular = 0, jardines = 0, nazas = 0, santuario = 0, carlos = 0, fidel = 0;
            int domingo2 = 0, popular2 = 0, jardines2 = 0, nazas2 = 0, santuario2 = 0, carlos2 = 0, fidel2 = 0;
            decimal domingo3 = 0, popular3 = 0, jardines3 = 0,  santuario3 = 0, carlos3 = 0, fidel3 = 0;
            decimal domingo4 = 0, popular4 = 0, jardines4 = 0,  santuario4 = 0, carlos4 = 0, fidel4 = 0;

            for (int i = 0; i < dgvsucpopular.Rows.Count - 1; i++)
            {

                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 2)
                {

                    domingo++;

                }
                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 1)
                {

                    popular++;

                }
                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 4)
                {

                    carlos++;

                }
               






                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 2)
                {

                    domingo2++;
                    domingo3 += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                    domingo4 += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                
            }
                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 1)
                {
                   
                        popular2++;
                        popular3 += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                        popular4 += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                    
                }
                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 3)
                {
             
                        jardines2++;
                        jardines3 += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                       jardines4 += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                    
                }
            
                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 5)
                {
                   
                        santuario2++;
                        santuario3 += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                        santuario4 += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                    
                }
                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 4)
                {
                   
                        carlos2++;
                        carlos3 += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                        carlos4 += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                    
                }
                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 7)
                {
                   
                        fidel2++;
                        fidel3 += Convert.ToDecimal(dgvsucpopular[5, i].Value);
                        fidel4 += Convert.ToDecimal(dgvsucpopular[4, i].Value);
                    
                }
            }


            
            DatosValesdiariosSucGenerales datosgenerales = new DatosValesdiariosSucGenerales();
            datosgenerales.fechaini = (DateTime)fechaini.Value;
            datosgenerales.fechafin = (DateTime)fechafin.Value;
            datosgenerales.pagarescarlos = (int)carlos;
            datosgenerales.pagaresdomingo = (int)domingo;
            datosgenerales.pagaresfidel = (int)fidel;
            datosgenerales.pagaresjardines = (int)jardines;
            datosgenerales.pagaresnazas = (int)nazas;
            datosgenerales.pagarespopular = (int)popular;
            datosgenerales.totalconteopagares = (int)(carlos2 + domingo2 + fidel2 + jardines2 + nazas2 + popular2);
            datosgenerales.totaltotal = (string)lbltotalvales.Text;
            formvalesdias.datosgen.Add(datosgenerales);




            for (int i = 0; i < dgvsucpopular.Rows.Count - 1; i++)
            {
                

                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 2)
                {

                    valesdiariossucursaldomingo datosValesdiarios = new valesdiariossucursaldomingo();
                    

                    datosValesdiarios.fechainidomingoarrieta = (DateTime)fechaini.Value;
                    datosValesdiarios.fechafindomingoarrieta = (DateTime)fechafin.Value;
                    datosValesdiarios.pagaredomingoarrieta = (int)dgvsucpopular.Rows[i].Cells[0].Value;

                    datosValesdiarios.statusdomingoarrieta = (string)dgvsucpopular.Rows[i].Cells[2].Value;
                    datosValesdiarios.clientedomingoarrieta = (string)dgvsucpopular.Rows[i].Cells[3].Value;

                    datosValesdiarios.montoprestamodomingoarrieta = (decimal)dgvsucpopular.Rows[i].Cells[4].Value;

                    datosValesdiarios.montovaledomingoarrieta = (decimal)dgvsucpopular.Rows[i].Cells[5].Value;
                    datosValesdiarios.conteopagaredomingoarrieta = (int)Convert.ToInt32(lblconteopagares.Text);
                    datosValesdiarios.totalprestamodomingoarrieta = (string)domingo4.ToString("C"); ;
                    datosValesdiarios.totalvaledomingoarrieta = (string)domingo3.ToString("C");
                    datosValesdiarios.distribuidor = (string)dgvsucpopular.Rows[i].Cells[7].Value;
                    datosValesdiarios.valedomingoarrieta = (string)dgvsucpopular.Rows[i].Cells[1].Value.ToString();
                    datosValesdiarios.conteopagaredomingoarrieta = domingo;
                    formvalesdias.datosValesdiarios.Add(datosValesdiarios);
                }

                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 1)
                {
                    valesdiriossucursalpopuar datosValesdiarios = new valesdiriossucursalpopuar();

                    datosValesdiarios.totalgeneralpopular = lbltotalgeneral.Text;

                    datosValesdiarios.fechainipopular = (DateTime)fechaini.Value;
                    datosValesdiarios.fechafinpopular = (DateTime)fechafin.Value;
                    datosValesdiarios.pagarepopular = (int)dgvsucpopular.Rows[i].Cells[0].Value;

                    datosValesdiarios.statuspopular = (string)dgvsucpopular.Rows[i].Cells[2].Value;
                    datosValesdiarios.clientepopular = (string)dgvsucpopular.Rows[i].Cells[3].Value;

                    datosValesdiarios.montoprestamopopular = (decimal)dgvsucpopular.Rows[i].Cells[4].Value;

                    datosValesdiarios.montovalepopular = (decimal)dgvsucpopular.Rows[i].Cells[5].Value;
                    datosValesdiarios.conteopagarepopular = (int)Convert.ToInt32(lblconteopagares.Text);
                    datosValesdiarios.totalprestamopopular = (string)popular4.ToString("C");
                    datosValesdiarios.totalvalepopular = (string)popular3.ToString("C");
                    datosValesdiarios.distribuidor = (string)dgvsucpopular.Rows[i].Cells[7].Value;
                    datosValesdiarios.valepopular = (string)dgvsucpopular.Rows[i].Cells[1].Value.ToString();
                    datosValesdiarios.conteopagarepopular = popular;
                    formvalesdias.datossuc3.Add(datosValesdiarios);
                }
                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 3)
                {
                    valesdiariossucursaljardines datosValesdiarios = new valesdiariossucursaljardines();
                   
                    datosValesdiarios.fechainijardines = (DateTime)fechaini.Value;
                    datosValesdiarios.fechafinjardines = (DateTime)fechafin.Value;
                    datosValesdiarios.pagarejardines = (int)dgvsucpopular.Rows[i].Cells[0].Value;

                    datosValesdiarios.statusjardines = (string)dgvsucpopular.Rows[i].Cells[2].Value;
                    datosValesdiarios.clientejardines = (string)dgvsucpopular.Rows[i].Cells[3].Value;

                    datosValesdiarios.montoprestamojardines = (decimal)dgvsucpopular.Rows[i].Cells[4].Value;

                    datosValesdiarios.montovalejardines = (decimal)dgvsucpopular.Rows[i].Cells[5].Value;
                    datosValesdiarios.conteopagarejardines = (int)Convert.ToInt32(lblconteopagares.Text);
                    datosValesdiarios.totalprestamojardines = (string)jardines4.ToString("C");
                    datosValesdiarios.totalvalejardines = (string)jardines3.ToString("C");
                    datosValesdiarios.distribuidor = (string)dgvsucpopular.Rows[i].Cells[7].Value;
                    datosValesdiarios.valejardines = (string)dgvsucpopular.Rows[i].Cells[1].Value.ToString();
                    datosValesdiarios.conteopagarejardines = jardines;
                    formvalesdias.datossuc2.Add(datosValesdiarios);
                }

                

                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 5)
                {
                    valesdiariossucursalsantuario datosValesdiarios = new valesdiariossucursalsantuario();
                    
                    datosValesdiarios.fechainisantuario = (DateTime)fechaini.Value;
                    datosValesdiarios.fechafinsantuario = (DateTime)fechafin.Value;
                    datosValesdiarios.pagaresantuario = (int)dgvsucpopular.Rows[i].Cells[0].Value;

                    datosValesdiarios.statussantuario = (string)dgvsucpopular.Rows[i].Cells[2].Value;
                    datosValesdiarios.clientesantuario = (string)dgvsucpopular.Rows[i].Cells[3].Value;

                    datosValesdiarios.montoprestamosantuario = (decimal)dgvsucpopular.Rows[i].Cells[4].Value;

                    datosValesdiarios.montovalesantuario = (decimal)dgvsucpopular.Rows[i].Cells[5].Value;
                    datosValesdiarios.conteopagaresantuario = (int)Convert.ToInt32(lblconteopagares.Text);
                    datosValesdiarios.totalprestamosantuario = (string)santuario4.ToString("C");
                    datosValesdiarios.totalvalesantuario = (string)santuario.ToString("C");
                    datosValesdiarios.distribuidor = (string)dgvsucpopular.Rows[i].Cells[7].Value;
                    datosValesdiarios.valesantuario = (string)dgvsucpopular.Rows[i].Cells[1].Value.ToString();
                    datosValesdiarios.conteopagaresantuario = santuario;
                    formvalesdias.datossuc6.Add(datosValesdiarios);
                }

                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 4)
                {
                    valesdiariossucursalcarlos datosValesdiarios = new valesdiariossucursalcarlos();
                    
                    datosValesdiarios.fechainicarlosleon = (DateTime)fechaini.Value;
                    datosValesdiarios.fechafincarlosleon = (DateTime)fechafin.Value;
                    datosValesdiarios.pagarecarlosleon = (int)dgvsucpopular.Rows[i].Cells[0].Value;

                    datosValesdiarios.statuscarlosleon = (string)dgvsucpopular.Rows[i].Cells[2].Value;
                    datosValesdiarios.clientecarlosleon = (string)dgvsucpopular.Rows[i].Cells[3].Value;

                    datosValesdiarios.montoprestamocarlosleon = (decimal)dgvsucpopular.Rows[i].Cells[4].Value;

                    datosValesdiarios.montovalecarlosleon = (decimal)dgvsucpopular.Rows[i].Cells[5].Value;
                    datosValesdiarios.conteopagarecarlosleon = (int)Convert.ToInt32(lblconteopagares.Text);
                    datosValesdiarios.totalprestamocarlosleon = (string)carlos4.ToString("C"); ;
                    datosValesdiarios.totalvalecarlosleon = (string)carlos3.ToString("C");
                    datosValesdiarios.distribuidor = (string)dgvsucpopular.Rows[i].Cells[7].Value;
                    datosValesdiarios.valecarlosleon = (string)dgvsucpopular.Rows[i].Cells[1].Value.ToString();
                    datosValesdiarios.conteopagarecarlosleon = carlos;
                    formvalesdias.datossuc5.Add(datosValesdiarios);
                    }

                if (Convert.ToInt32(dgvsucpopular[8, i].Value) == 7)
                {
                    valesdiariossucursalfidel datosValesdiarios = new valesdiariossucursalfidel();
                   
                    datosValesdiarios.fechainifidelvelazquez = (DateTime)fechaini.Value;
                    datosValesdiarios.fechafinfidelvelazquez = (DateTime)fechafin.Value;
                    datosValesdiarios.pagarefidelvelazquez = (int)dgvsucpopular.Rows[i].Cells[0].Value;

                    datosValesdiarios.statusfidelvelazquez = (string)dgvsucpopular.Rows[i].Cells[2].Value;
                    datosValesdiarios.clientefidelvelazquez = (string)dgvsucpopular.Rows[i].Cells[3].Value;

                    datosValesdiarios.montoprestamofidelvelazquez = (decimal)dgvsucpopular.Rows[i].Cells[4].Value;

                    datosValesdiarios.montovalefidelvelazquez = (decimal)dgvsucpopular.Rows[i].Cells[5].Value;
                    datosValesdiarios.conteopagarefidelvelazquez = (int)Convert.ToInt32(lblconteopagares.Text);
                    datosValesdiarios.totalprestamofidelvelazquez = (string)fidel4.ToString("C");
                    datosValesdiarios.totalvalefidelvelazquez = (string)fidel3.ToString("C");
                    datosValesdiarios.distribuidor = (string)dgvsucpopular.Rows[i].Cells[7].Value;
                    datosValesdiarios.valefidelvelazquez = (string)dgvsucpopular.Rows[i].Cells[1].Value.ToString();
                    datosValesdiarios.conteopagarefidelvelazquez = fidel;
                    formvalesdias.datossuc4.Add(datosValesdiarios);
                }


            }
             
            formvalesdias.ShowDialog();
        }
    }
}
