using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.CodeDom;// Necesario para el DataSet 
using System.Threading.Tasks;
using System.Windows.Forms;// Necesario para la interfaz gráfica
using System.Data.OleDb;// Necesario para bases de datos Access


namespace ClassUniversalDB
{
    public partial class frmConsultas : Form
    {
     
        private ClassConnectionDB ConnectionU ;
        public frmConsultas()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            cmbBsesDeDatos.Enabled = false;
            cmbBsesDeDatos.Items.Clear();
            btnCargar.Enabled = false;
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            {
                // Validamos que la conexión exista y que el combo tenga selección
                if (ConnectionU != null && cmbBsesDeDatos.SelectedValue != null)
                {
                    try
                    {
                        string tablaNombre = cmbBsesDeDatos.Text;

                        // Comando dinámico basado en la elección del usuario
                        OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + tablaNombre + "]", ConnectionU.CNN);
                        OleDbDataAdapter da = new OleDbDataAdapter(cmd);

                        ConnectionU.DS.Clear(); // Limpiamos datos anteriores [11]
                        da.Fill(ConnectionU.DS, tablaNombre); // Rellenamos el DataSet [13, 14]

                        // Enlazamos a la grilla. Se crean columnas automáticamente [15, 16]
                        dgvDatos.DataSource = ConnectionU.DS.Tables[tablaNombre];
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo cargar la grilla: " + ex.Message);
                    }
                }
            }
        }

        private void cmbTablas_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void cmbTablas_EnabledChanged(object sender, EventArgs e)
        {

        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            cmbBsesDeDatos.Enabled = true;
            btnCargar.Enabled = true;
            OpenFileDialog selector = new OpenFileDialog();
            // Filtro para ambos formatos de Access [7]
            selector.Filter = "Bases de Datos Access (*.accdb; *.mdb)|*.accdb;*.mdb";

            if (selector.ShowDialog() == DialogResult.OK) // [7, 8]
            {
                // Usamos el proveedor ACE 12.0 para compatibilidad con .accdb
                string cadena = "Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + selector.FileName;

                ConnectionU = new ClassConnectionDB(); // Instanciamos la clase [6]

                if (ConnectionU.Conectar(cadena))
                {
                    // DESCUBRIMIENTO: Obtenemos el esquema de las tablas de la base elegida
                    DataTable dtEsquema = ConnectionU.CNN.GetSchema("Tables");

                    // Tabla auxiliar para cargar el ComboBox [9]
                    DataTable dtSoloTablas = new DataTable();
                    dtSoloTablas.Columns.Add("Nombre");

                    foreach (DataRow fila in dtEsquema.Rows)
                    {
                        // Filtramos para ver solo tablas de usuario, no del sistema
                        if (fila["TABLE_TYPE"].ToString() == "TABLE")
                        {
                            dtSoloTablas.Rows.Add(fila["TABLE_NAME"].ToString());
                        }
                    }

                    // Vinculamos los nombres de las tablas al ComboBox [9, 10]
                    cmbBsesDeDatos.DisplayMember = "Nombre";
                    cmbBsesDeDatos.DataSource = dtSoloTablas;


                    //MessageBox.Show("Base conectada. Elija una tabla del menú.");
                }
                else
                {
                    MessageBox.Show("Error: " + ConnectionU.ObtenerError());
                }

            }
        }

        private void lblSeleccion_Click(object sender, EventArgs e)
        {

        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
