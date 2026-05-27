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
    public partial class Principal : Common
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            SetOfficeData();
        }


        public void SetOfficeData()
        {
            try
            {
                lDataAccess.SQL = String.Format(
                    "SELECT RTRIM(razonsocial) razonsocial FROM sucursales WHERE idsucursal = {0}", IdSucursal
                    );
                lDataAccess.Buscar_Primero();
                var descSucursal = lDataAccess.Renglon["RAZONSOCIAL"].ToString();

                this.Text = String.Format("VALES ORO | EL PREMIO MAYOR          BIENVENIDO: {0}          SUCURSAL: {1}", UserName.TrimEnd(), descSucursal, IdSucursal);
            }
            catch
            {
                MessageBox.Show("No se ha capturado información de la empresa y de las sucursales");
            }
          
            if (UserRole == "A")
            {
                navBarGroup1.Visible = true;
            }
        }

        private void navCloseSession_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Login frmLogin = new Login();
            frmLogin.Show();
            CleanProperties();

            this.Close();
        }

        private void Principal_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void navCloseApp_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Application.Exit();
        }

        private void navCanjearVale_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            CanjearVale frmPagares = new CanjearVale();
            frmPagares.MdiParent = this;
            frmPagares.Show();
        }

        private void navDistribuidoras_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            listadodist frmDistribuidoras = new listadodist();
            if (UserRole == "A")
            {
                frmDistribuidoras.MdiParent = this;
                frmDistribuidoras.Show();
            }
            else
            {
                navDistribuidoras.Enabled = true;
            }
            
        }

        private void navColonias_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Colonias frmColonias = new Colonias();
            
                frmColonias.MdiParent = this;
                frmColonias.Show();
            
          
           
            
        }

        private void navAsignacion_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if(UserRole == "A")
            {
                AsignarVales frmAsignarVales = new AsignarVales();
                frmAsignarVales.MdiParent = this;
                frmAsignarVales.Show();
            }
            else
            {
                navAsignacion.Enabled = true;
            }
            
        }

        private void navClientes_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            ListadoClientes frmClientes = new ListadoClientes();
            
                frmClientes.MdiParent = this;
                frmClientes.Show();
          
          
            
          
        }

        private void navSucursales_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if (UserRole == "A")
            {
                Sucursales sucursales = new Sucursales();

            sucursales.MdiParent = this;
            sucursales.Show();
            }
            else {
                navSucursales.Enabled = true;
            }
            
        }

        private void navChangeOffice_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            SeleccionarSucursal frmSeleccionarSucursal = new SeleccionarSucursal(1);
            frmSeleccionarSucursal.MdiParent = this;
            frmSeleccionarSucursal.Show();
        }

        private void navEstadoCuentaDistribuidoras_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            

          
            
        }

        private void navCorteCaja_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            CorteDeCaja frmCorteCaja = new CorteDeCaja();
            frmCorteCaja.MdiParent = this;
            frmCorteCaja.Show();
        }

        private void navCajas_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Cajas frmCajas = new Cajas();
            if (UserRole == "A")
            {
                frmCajas.MdiParent = this;
                frmCajas.Show();
            }
            else
            {
                navCajas.Enabled = true;
            }

           
           
        }

        private void navPagosPagares_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            
            RecibosPagos frmRecibosPagos = new RecibosPagos();
            frmRecibosPagos.MdiParent = this;
            frmRecibosPagos.Show();
        }

        private void navHistorialPagares_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Pagares frmPagares = new Pagares();
            frmPagares.MdiParent = this;
            frmPagares.Show();
        }

        private void navUsuarios_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Usuarios frmUsuarios = new Usuarios();
            if (UserRole == "A")
            {
                frmUsuarios.MdiParent = this;
                frmUsuarios.Show();
            }
            else
            {
                navUsuarios.Enabled = true;
            }
            
           
        }

        private void navMontosVales_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            MontoVale frmMV = new MontoVale();
            if(UserRole == "A")
            {
                frmMV.MdiParent = this;
                frmMV.Show();
            }
            else
            {
                navMontosVales.Enabled = true;
            }

           
          
            
        }

        private void navBarControl1_Click(object sender, EventArgs e)
        {

        }

        private void navrelacionrecibos_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            RelacionRecibosExpedidos frmRR = new RelacionRecibosExpedidos();
           
                frmRR.MdiParent = this;
                frmRR.Show();
            
                
        }

        private void navpagaredeldia_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            ValesDelDia frmValesDia = new ValesDelDia();
           
                frmValesDia.MdiParent = this;
                frmValesDia.Show();
            
             
            
        }

        private void navcuentascontables_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if(UserRole == "A")
            {
                CuentasContabilidad frmCuentas = new CuentasContabilidad();
                frmCuentas.MdiParent = this;
                frmCuentas.Show();
            }
            else
            {
                navcuentascontables.Enabled = true;
            }
            

        }

        private void navDiasFestivos_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if(UserRole == "A")
            {
                DiasFestivos frmDiaS = new DiasFestivos();
                frmDiaS.MdiParent = this;
                frmDiaS.Show();
            }
            else
            {
                navDiasFestivos.Enabled = true;
            }
        }

        private void navBobeda_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {

            Bobeda frmBobeda = new Bobeda();
            if (UserRole == "A")
            {
                frmBobeda.MdiParent = this;
                frmBobeda.Show();
            }
            else
            {
                frmBobeda.Enabled = true;
            }
        }

        private void NavBarItem1_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            
        }

        private void NavBarItem2_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
          

           

        }

        private void NavBarItem3_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if(UserRole == "A")
            {
                RelacionRecibosDist relacionRecibosDist = new RelacionRecibosDist();
                relacionRecibosDist.MdiParent = this;
                relacionRecibosDist.Show();
            }

            
        }

        private void NavBarItem4_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            CORTEDISTRIBUIDORES fromcortedistribuidores = new CORTEDISTRIBUIDORES();

            if (UserRole == "A")
            {
                fromcortedistribuidores.MdiParent = this;
                fromcortedistribuidores.Show();
            }
            else
            {
                fromcortedistribuidores.Enabled = true;
            }
        }

        private void NavBarItem5_LinkPressed(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {

        }

        private void NavBarItem5_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if(UserRole == "A")
            {
                ResumenDist resumenDist = new ResumenDist();
                resumenDist.MdiParent = this;
                resumenDist.Show();
            }
          
        }

        private void NavBarItem6_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
        
        }

        private void NavBarItem7_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
    
        }

        private void NavBarItem9_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if (UserRole == "A")
            {
                PagaresEntregados pagaresEntregados = new PagaresEntregados();
                pagaresEntregados.MdiParent = this;
                pagaresEntregados.Show();
            }
        }

        private void NavBarItem8_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if (UserRole == "A")
            {
                Excel excel = new Excel();
                excel.MdiParent = this;
                excel.Show();
            }
        }

        private void NavBarItem6_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            ValesAsignados valesAsignados = new ValesAsignados();
            valesAsignados.MdiParent = this;
            valesAsignados.Show();
        }

        private void NavBarItem7_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if (UserRole == "A")
            {
                Comisiones comisiones = new Comisiones();
                comisiones.MdiParent = this;
                comisiones.Show();
            }
        }

        private void NavBarItem10_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            
        }

        private void NavBarItem11_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
          
        }

        private void NavBarItem12_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if (UserRole == "A")
            {
                PagosAbonos pagosAbonos = new PagosAbonos();
                pagosAbonos.MdiParent = this;
                pagosAbonos.Show();
            }
        }

        private void NavBarItem13_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
          
        }

        private void NavBarItem14_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if (UserRole == "A")
            {
                ValesDelDiaSucursales valesDelDiaSucursales = new ValesDelDiaSucursales();
                valesDelDiaSucursales.MdiParent = this;
                valesDelDiaSucursales.Show();
            }
        }

        private void NavBarItem10_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if (UserRole == "A")
            {
                IngresosEgresos ingresosEgresos = new IngresosEgresos();
                ingresosEgresos.MdiParent = this;
                ingresosEgresos.Show();
            }
        }

        private void NavBarItem15_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if (UserRole == "A")
            {
                InteresCapitalporSucursal interesCapitalporSucursal = new InteresCapitalporSucursal();
                interesCapitalporSucursal.MdiParent = this;
                interesCapitalporSucursal.Show();
            }
        }

        private void NavBarItem2_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            if(UserRole == "A")
            {
                ampliarplazo ampliarplazo = new ampliarplazo();
                ampliarplazo.MdiParent = this;
                ampliarplazo.Show();
            }
        }

        private void NavBarItem16_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {

        }

        private void NavBarItem17_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Actualizar actualizar = new Actualizar();
            actualizar.MdiParent = this;
            actualizar.Show();
        }

        private void NavBarItem18_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
        
        }

        private void NavAlertas_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            Alertas alertas = new Alertas();
            alertas.MdiParent = this;
            alertas.Show();
        }

        private void NavBarItem18_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            InteresCapitalRest interesCapitalRest = new InteresCapitalRest();
            interesCapitalRest.MdiParent = this;
            interesCapitalRest.Show();
        }

        private void NavBarItem19_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            InteresCapitalxDist interesCapitalxDist = new InteresCapitalxDist();
            interesCapitalxDist.MdiParent = this;
            interesCapitalxDist.Show();
        }

        private void NavBarItem20_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
        
        }

        private void NavBarItem20_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            InteresCapRest2 interesCapRest2 = new InteresCapRest2();
            interesCapRest2.MdiParent = this;
            interesCapRest2.Show();
        }

        private void NavBarItem21_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
    RegresarPagareNormal regresarPagareNormal = new RegresarPagareNormal();
            regresarPagareNormal.MdiParent = this;
            regresarPagareNormal.Show();
        }

        private void NavBarItem21_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
          
                Subirbonos subirbonos = new Subirbonos();
                subirbonos.MdiParent = this;
                subirbonos.Show();
            
        }

        private void NavBarItem22_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            BonosSurtidos bonosSurtidos = new BonosSurtidos();
            bonosSurtidos.MdiParent = this;
            bonosSurtidos.Show();
        }

        private void NavBarItem23_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            RegresarPagareNormal regresarPagareNormal = new RegresarPagareNormal();
            regresarPagareNormal.MdiParent = this;
            regresarPagareNormal.Show();
        }

        private void NavBarItem23_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            niveles prueba = new niveles();
            prueba.MdiParent = this;
            prueba.Show();
        }

        private void NavBarItem24_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            nivelesdistribuidoras nivelesdistribuidoras = new nivelesdistribuidoras();
            nivelesdistribuidoras.MdiParent = this;
            nivelesdistribuidoras.Show();
        }

        private void navBarItem25_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            AgregarUsuarioApp agregarUsuarioApp = new AgregarUsuarioApp();
            agregarUsuarioApp.MdiParent = this;
            agregarUsuarioApp.Show();
        }

        private void navBarItem26_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            AlertasApp alertasApp = new AlertasApp();
            alertasApp.MdiParent = this;
            alertasApp.Show();
        }

        private void navBarItem27_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            LiberarListadosApp liberarListadosApp = new LiberarListadosApp();
            liberarListadosApp.MdiParent = this;
            liberarListadosApp.Show();
        }

        private void navBarItem28_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            AsignarValeApp asignarValeApp = new AsignarValeApp();
            asignarValeApp.MdiParent = this;
            asignarValeApp.Show();
        }

        private void navBarItem28_LinkClicked_1(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            ValesVirtualesGenerados valesVirtualesGenerados = new ValesVirtualesGenerados();
            valesVirtualesGenerados.MdiParent = this;
            valesVirtualesGenerados.Show();
        }

        private void navBarItem29_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            cambiarstatus cambiarstatus = new cambiarstatus();
            cambiarstatus.MdiParent = this;
            cambiarstatus.Show();
        }

        private void navBarItem30_LinkClicked(object sender, DevExpress.XtraNavBar.NavBarLinkEventArgs e)
        {
            ReporteRecibosXSucursal reporteRecibosXSucursal = new ReporteRecibosXSucursal();
            reporteRecibosXSucursal.MdiParent = this;
            reporteRecibosXSucursal.Show();
        }
    }
}
