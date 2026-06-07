using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.OleDb;

namespace pryEDvaldomeroF.Clases
{

    public class clsBaseDatos
    {
        // Cadenas de conexión (según tu segunda captura)
        private string CadenaConexion1 = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=..\\..\\Base de Datos\\Libreria.mdb";
        private string CadenaConexion2 = "Provider=Microsoft.Ace.OLEDB.12.0;Data Source=Libreria.mdb";

        // Supongo que tenés estas variables declaradas a nivel clase por como venía el código
        OleDbConnection conexion = new OleDbConnection();
        OleDbCommand comando = new OleDbCommand();
        OleDbDataAdapter adaptador = new OleDbDataAdapter();

        public void Listar(DataGridView Grilla)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion1;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = "Libro";

                DataSet DS = new DataSet();
                adaptador = new OleDbDataAdapter(comando);
                adaptador.Fill(DS, "Libro");

                Grilla.DataSource = null;
                Grilla.DataSource = DS.Tables["Libro"];

                conexion.Close();
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
            }
        }

        // Método Listar dinámico (Primera captura)
        public void Listar(string tabla, DataGridView Grilla)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion1;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;

                DataSet DS = new DataSet();
                adaptador = new OleDbDataAdapter(comando);
                adaptador.Fill(DS, tabla);

                Grilla.DataSource = null;
                Grilla.DataSource = DS.Tables[tabla];

                conexion.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                conexion.Close(); // Clave cerrarla acá también por si falla a mitad de camino
            }
        }
        // Este es el método de la SEGUNDA imagen, que busca siempre la tabla "Libro"
        

        public void Listar(DataGridView Grilla, String varInstrccionSQL)
        {
            try
            {
                conexion.ConnectionString = CadenaConexion1;
                conexion.Open();

                comando.Connection = conexion;
                comando.CommandType = CommandType.Text;
                comando.CommandText = varInstrccionSQL;

                adaptador = new OleDbDataAdapter(comando);
                DataSet DS = new DataSet();
                adaptador.Fill(DS, "Resultado");

                Grilla.DataSource = null;
                Grilla.DataSource = DS.Tables[0];

                conexion.Close();
            }
            catch (Exception x)
            {
                MessageBox.Show(x.Message);
                conexion.Close();
            }
        }
    }
}

