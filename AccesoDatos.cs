using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using Seguridad;

namespace ADEstandar
{
    #region - Clase AccesoDatos -
    public class AccesoDatos
    {
        #region - Variables -
        //MySqlConnection locConexion = new MySqlConnection();
        SqlConnection locConexion = new SqlConnection();
        //DatosConexionMySQL ldcoDatos;
        DatosConexionSQLServer ldcoDatos;

        string lstrDatos = string.Empty;
        string lstrError = "";
        string lstrSQL = "";
        DataRow ldrRenglon = null;
        #endregion

        #region - Constructor -
        public AccesoDatos(string ipDatos)
        {
            lstrDatos = ipDatos;
        }
        #endregion

        #region - Método Crear_Conexion() -
        public bool Crear_Conexion()
        {
            AsignaDatosConexion(lstrDatos);
            return Crear_Conexion(ldcoDatos);
        }

        bool Crear_Conexion(DatosConexionSQLServer ipDatosConexion)
        {
            if (locConexion.State == ConnectionState.Open) return true;
            if (ipDatosConexion == null) return false;

            Error = "";
            try
            {
                locConexion = new SqlConnection();
                locConexion.ConnectionString = String.Format(
                    "Data Source={0};" +
                    "Initial Catalog={1};" +
                    "User id={2};" +
                    "Password={3}",
                    ipDatosConexion.Servidor,
                    ipDatosConexion.Base,
                    ipDatosConexion.Usuario,
                    ipDatosConexion.Password
                    );
                locConexion.Open();
                return true;
            }
            catch (Exception excError)
            {
                Error = excError.Message;
                return false;
            }
        }
        #endregion

        #region - Método Cierra_Conexion() -
        public void Cierra_Conexion()
        {
            if (locConexion.State == ConnectionState.Open)
                locConexion.Close();
        }
        #endregion

        #region - Método Llena_Tabla() -
        public DataTable Llena_Tabla()
        {
            return Llena_Tabla(SQL);
        }

        protected DataTable Llena_Tabla(string ipSentencia)
        {
            DataTable dtTabla = new DataTable();

            if (locConexion.State == ConnectionState.Closed)
                Crear_Conexion();

            Error = "";
            try
            {
                SqlCommand ocCom = new SqlCommand(ipSentencia, locConexion);
                ocCom.CommandType = CommandType.Text;
                ocCom.CommandTimeout = 300;

                SqlDataAdapter odDA = new SqlDataAdapter(ocCom);
                odDA.Fill(dtTabla);
            }
            catch (Exception excError)
            {
                Error = excError.Message;
            }
            return dtTabla;
        }
        #endregion

        #region - Método Ejecutar() -
        public void Ejecutar()
        {
            Ejecutar(SQL);
        }

        protected void Ejecutar(string ipSentencia)
        {
            if (locConexion.State == ConnectionState.Closed)
                Crear_Conexion();

            Error = "";
            try
            {
                SqlCommand ocCom = new SqlCommand(ipSentencia, locConexion);
                ocCom.CommandType = CommandType.Text;
                ocCom.CommandTimeout = 300;

                ocCom.ExecuteNonQuery();
            }
            catch (Exception excError)
            {
                Error = excError.Message;
            }
        }

        public string EjecutarScalar()
        {
            return EjecutarScalar(SQL);
        }

        protected string EjecutarScalar(string ipSentencia)
        {
            if (locConexion.State == ConnectionState.Closed)
                Crear_Conexion();

            Error = "";
            try
            {
                SqlCommand ocCom = new SqlCommand(ipSentencia, locConexion);
                ocCom.CommandType = CommandType.Text;
                ocCom.CommandTimeout = 300;

                return ocCom.ExecuteScalar().ToString();
            }
            catch (Exception excError)
            {
                Error = excError.Message;
                return string.Empty;
            }
        }

        SqlTransaction sqlTransaction;
        public void BeginTransaction()
        {
            sqlTransaction = locConexion.BeginTransaction();
        }

        public void EndTransaction()
        {
            sqlTransaction.Commit();
        }

        protected void EjecutarSP(string ipSPNombre, string[] ipParametros, object[] ipValores)
        {
            if (locConexion.State == ConnectionState.Closed)
                Crear_Conexion();

            Error = "";
            try
            {
                SqlCommand ocCom = new SqlCommand(ipSPNombre, locConexion);
                ocCom.CommandType = CommandType.StoredProcedure;

                for (int lCont = 0; lCont < ipParametros.Length; lCont++)
                {
                    ocCom.Parameters.AddWithValue(ipParametros[lCont], ipValores[lCont]);
                }
                ocCom.ExecuteNonQuery();
            }
            catch (Exception excError)
            {
                Error = excError.Message;
            }
        }

        protected void EjecutarParametros(string ipSentencia, string[] ipParametros, object[] ipValores)
        {
            SqlParameter opParam;

            if (locConexion.State == ConnectionState.Closed)
                Crear_Conexion();

            Error = "";
            try
            {
                SqlCommand ocCom = new SqlCommand(ipSentencia, locConexion);
                ocCom.CommandType = CommandType.Text;
                for (int lCont = 0; lCont < ipValores.Length; lCont++)
                {
                    opParam = new SqlParameter(ipParametros[lCont], ipValores[lCont]);
                    ocCom.Parameters.Add(opParam);
                }
                ocCom.ExecuteNonQuery();
            }
            catch (Exception excError)
            {
                Error = excError.Message;
            }
        }
        #endregion

        #region - Método Buscar_Primero() -
        public void Buscar_Primero()
        {
            Buscar_Primero(SQL);
        }

        protected void Buscar_Primero(string ipSentencia)
        {
            DataTable dtTabla = new DataTable();

            if (locConexion.State == ConnectionState.Closed)
                Crear_Conexion();

            Renglon = null;
            Error = "";
            try
            {
                SqlCommand ocCom = new SqlCommand(ipSentencia, locConexion);
                ocCom.CommandType = CommandType.Text;
                ocCom.CommandTimeout = 300;

                SqlDataAdapter odDA = new SqlDataAdapter(ocCom);
                odDA.Fill(dtTabla);
            }
            catch (Exception excError)
            {
                Error = excError.Message;
            }
            if (dtTabla.Rows.Count > 0)
            {
                Renglon = dtTabla.Rows[0];
            }
        }
        #endregion

        #region - Método Buscar_Ultimo() -
        public void Buscar_Ultimo()
        {
            Buscar_Ultimo(SQL);
        }

        protected void Buscar_Ultimo(string ipSentencia)
        {
            DataTable dtTabla = new DataTable();

            if (locConexion.State == ConnectionState.Closed)
                Crear_Conexion();

            Renglon = null;
            Error = "";
            try
            {
                SqlCommand ocCom = new SqlCommand(ipSentencia, locConexion);
                ocCom.CommandType = CommandType.Text;
                ocCom.CommandTimeout = 300;

                SqlDataAdapter odDA = new SqlDataAdapter(ocCom);
                odDA.Fill(dtTabla);
            }
            catch (Exception excError)
            {
                Error = excError.Message;
            }
            if (dtTabla.Rows.Count > 0)
            {
                Renglon = dtTabla.Rows[dtTabla.Rows.Count - 1];
            }
        }
        #endregion

        #region - AsignaDatosConexion -
        /// <summary>
        /// Método que asigna los datos para la conexión a la BD
        /// </summary>
        void AsignaDatosConexion(string ipDatos)
        {
            ldcoDatos = new DatosConexionSQLServer();
     
            ldcoDatos.Usuario = ipDatos.Split('|')[2];
            ldcoDatos.Password = ipDatos.Split('|')[3];
            //ldcoDatos.Puerto = int.Parse(ipDatos.Split('|')[4]);
            ldcoDatos.Servidor = ipDatos.Split('|')[1];
            ldcoDatos.Base = ipDatos.Split('|')[0];
        }
        #endregion

        #region - Propiedades -
        public object DatosConexion
        {
            set
            {
                if ((value is DatosConexionSQLServer) || (value != null))
                    ldcoDatos = (DatosConexionSQLServer)value;
            }
        }

        public bool Abierta
        {
            get
            {
                if (locConexion.State == ConnectionState.Open) return true;
                else return false;
            }
        }

        /// <summary>
        /// Propiedad que almacena el error generado por la sentencia SQL al ejecutarse en la base de datos.
        /// </summary>
        public string Error
        {
            get { return lstrError; }
            set { lstrError = value; }
        }

        /// <summary>
        /// Propiedad que permite almacenar una sentencia SQL para ser utilizada en varios métodos de la clase.
        /// </summary>
        public string SQL
        {
            get { return lstrSQL; }
            set { lstrSQL = value; }
        }

        /// <summary>
        /// Propiedad que almacena el registro encontrado por los métodos de Buscar_Primero() y Buscar_Ultimo().
        /// </summary>
        public DataRow Renglon
        {
            get { return ldrRenglon; }
            set { ldrRenglon = value; }
        }
        #endregion
    }
    #endregion

    #region - Clase DatosConexionMySQL -
    /// <summary>
    /// Clase con la estructura para los datos de conexión de MySQL.
    /// </summary>
    public class DatosConexionMySQL
    {
        #region - Variables -
        private string lstrUsuario;
        private string lstrPassword;
        private string lstrServidor;
        private string lstrBase;
        private int lintPuerto;
        #endregion

        #region - Metodos -
        public DatosConexionMySQL() { }

        /// <summary>
        /// Método que se ejecuta al crear una nueva instancia de la clase.
        /// </summary>
        /// <param name="ipUsuario">Usuario para acceder la base de datos.</param>
        /// <param name="ipPassword">Password para acceder a la base de datos.</param>
        /// <param name="ipServidor">Nombre del servidor donde esta la base de datos.</param>
        /// <param name="ipBase">Nombre de la base de datos que se va a acceder.</param>
        /// <param name="ipPuerto">Numero de puerto por el cual esta servida la base de datos.</param>
        public DatosConexionMySQL(string ipUsuario, string ipPassword, string ipServidor, string ipBase, int ipPuerto)
        {
            Usuario = ipUsuario;
            Password = ipPassword;
            Servidor = ipServidor;
            Base = ipBase;
            Puerto = ipPuerto;
        }
        #endregion

        #region - Propiedades -
        /// <summary>
        /// Propiedad para almacenar el usuario para acceder la base de datos.
        /// </summary>
        public string Usuario
        {
            get { return lstrUsuario; }
            set { lstrUsuario = value; }
        }

        /// <summary>
        /// Propiedad para almacenar el password para acceder a la base de datos.
        /// </summary>
        public string Password
        {
            get { return lstrPassword; }
            set { lstrPassword = value; }
        }

        /// <summary>
        /// Propiedad para almacenar el nombre del servidor donde esta la base de datos.
        /// </summary>
        public string Servidor
        {
            get { return lstrServidor; }
            set { lstrServidor = value; }
        }

        /// <summary>
        /// Propiedad para almacenar el nombre de la base de datos que se va a acceder.
        /// </summary>
        public string Base
        {
            get { return lstrBase; }
            set { lstrBase = value; }
        }

        /// <summary>
        /// Propiedad para almacenar el numero de puerto por el cual esta servida la base de datos.
        /// </summary>
        public int Puerto
        {
            get { return lintPuerto; }
            set { lintPuerto = value; }
        }
        #endregion
    }
    #endregion

    #region - Clase DatosConexionSQLServer -
    /// <summary>
    /// Clase con la estructura para los datos de conexión de MySQL.
    /// </summary>
    public class DatosConexionSQLServer
    {
        #region - Variables -
        private string lstrUsuario;
        private string lstrPassword;
        private string lstrServidor;
        private string lstrBase;
        private int lintPuerto;
        #endregion

        #region - Metodos -
        public DatosConexionSQLServer() { }

        /// <summary>
        /// Método que se ejecuta al crear una nueva instancia de la clase.
        /// </summary>
        /// <param name="ipUsuario">Usuario para acceder la base de datos.</param>
        /// <param name="ipPassword">Password para acceder a la base de datos.</param>
        /// <param name="ipServidor">Nombre del servidor donde esta la base de datos.</param>
        /// <param name="ipBase">Nombre de la base de datos que se va a acceder.</param>
        /// <param name="ipPuerto">Numero de puerto por el cual esta servida la base de datos.</param>
        public DatosConexionSQLServer(string ipUsuario, string ipPassword, string ipServidor, string ipBase, int ipPuerto)
        {
            Usuario = ipUsuario;
            Password = ipPassword;
            Servidor = ipServidor;
            Base = ipBase;
            Puerto = ipPuerto;
        }

        public DatosConexionSQLServer(string ipUsuario, string ipPassword, string ipServidor, string ipBase)
        {
            Usuario = ipUsuario;
            Password = ipPassword;
            Servidor = ipServidor;
            Base = ipBase;
        }
        #endregion

        #region - Propiedades -
        /// <summary>
        /// Propiedad para almacenar el usuario para acceder la base de datos.
        /// </summary>
        public string Usuario
        {
            get { return lstrUsuario; }
            set { lstrUsuario = value; }
        }

        /// <summary>
        /// Propiedad para almacenar el password para acceder a la base de datos.
        /// </summary>
        public string Password
        {
            get { return lstrPassword; }
            set { lstrPassword = value; }
        }

        /// <summary>
        /// Propiedad para almacenar el nombre del servidor donde esta la base de datos.
        /// </summary>
        public string Servidor
        {
            get { return lstrServidor; }
            set { lstrServidor = value; }
        }

        /// <summary>
        /// Propiedad para almacenar el nombre de la base de datos que se va a acceder.
        /// </summary>
        public string Base
        {
            get { return lstrBase; }
            set { lstrBase = value; }
        }

        /// <summary>
        /// Propiedad para almacenar el numero de puerto por el cual esta servida la base de datos.
        /// </summary>
        public int Puerto
        {
            get { return lintPuerto; }
            set { lintPuerto = value; }
        }
        #endregion
    }
    #endregion
}


