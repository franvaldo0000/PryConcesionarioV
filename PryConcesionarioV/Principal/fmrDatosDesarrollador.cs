using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace pryEDvaldomeroF
{
    public partial class fmrDatosDesarrollador : Form
    {
        public fmrDatosDesarrollador()
        {
            InitializeComponent();

           

        }


        private void btnsalirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void datosDelDesarrolladorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmrDatosDesarrollador x = new fmrDatosDesarrollador();
            x.ShowDialog();
        }
        private void fmrdatosdesarrollador_Load(object sender, EventArgs e)
        {

        }

        private void lblCorreo_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddEllipse(0, 0, pictureBox1.Width, pictureBox1.Height);
            pictureBox1.Region = new Region(gp);
            
        }
    }
}
