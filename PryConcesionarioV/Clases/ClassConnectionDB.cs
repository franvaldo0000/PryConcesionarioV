using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data; // Necesario para el DataSet 
using System.Data.OleDb; // Necesario para bases de datos Access 

namespace ClassUniversalDB
{
    public class ClassConnectionDB
    {
        public OleDbConnection CNN;
        public DataSet DS;
        private string ERROR = "";

        // Constructor: inicializa los objetos en null 
        public ClassConnectionDB()
        {
            CNN = new OleDbConnection();
            DS = new DataSet();
        }
        // Método "Universal": Recibe la cadena de conexión por parámetro 
        public bool Conectar(string Cadena)
        {
            bool resultado = false;
            CNN.ConnectionString = Cadena;
            try
            {
                CNN.Open(); // Abre la sesión física [8]
                DS = new DataSet(); // Crea el contenedor de tablas en memoria 
                resultado = true;
            }
            catch (Exception ex)
            {
                ERROR = ex.Message; // Captura errores de ruta o permisos 
            }
            return resultado;

        }
        public string ObtenerError() { return ERROR; }
    }



}

