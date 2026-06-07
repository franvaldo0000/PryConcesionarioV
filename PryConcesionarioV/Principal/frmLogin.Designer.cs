namespace PryConcesionarioV
{
    partial class frmLogin
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.gpbIniciarSesion = new System.Windows.Forms.GroupBox();
            this.lblIngreseContraseña = new System.Windows.Forms.Label();
            this.lblIngreseUsuario = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.chbVerContrasenia = new System.Windows.Forms.CheckBox();
            this.txtContrasenia = new System.Windows.Forms.TextBox();
            this.lblContrasenia = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gpbIniciarSesion.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(296, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(171, 155);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // gpbIniciarSesion
            // 
            this.gpbIniciarSesion.Controls.Add(this.lblIngreseContraseña);
            this.gpbIniciarSesion.Controls.Add(this.lblIngreseUsuario);
            this.gpbIniciarSesion.Controls.Add(this.btnCancelar);
            this.gpbIniciarSesion.Controls.Add(this.btnIngresar);
            this.gpbIniciarSesion.Controls.Add(this.chbVerContrasenia);
            this.gpbIniciarSesion.Controls.Add(this.txtContrasenia);
            this.gpbIniciarSesion.Controls.Add(this.lblContrasenia);
            this.gpbIniciarSesion.Controls.Add(this.txtUsuario);
            this.gpbIniciarSesion.Controls.Add(this.lblUsuario);
            this.gpbIniciarSesion.Location = new System.Drawing.Point(171, 169);
            this.gpbIniciarSesion.Name = "gpbIniciarSesion";
            this.gpbIniciarSesion.Size = new System.Drawing.Size(459, 273);
            this.gpbIniciarSesion.TabIndex = 15;
            this.gpbIniciarSesion.TabStop = false;
            this.gpbIniciarSesion.Text = "Iniciar Sesión";
            // 
            // lblIngreseContraseña
            // 
            this.lblIngreseContraseña.AutoSize = true;
            this.lblIngreseContraseña.Location = new System.Drawing.Point(144, 157);
            this.lblIngreseContraseña.Name = "lblIngreseContraseña";
            this.lblIngreseContraseña.Size = new System.Drawing.Size(136, 13);
            this.lblIngreseContraseña.TabIndex = 8;
            this.lblIngreseContraseña.Text = "Ingrese Nombre de Usuario";
            // 
            // lblIngreseUsuario
            // 
            this.lblIngreseUsuario.AutoSize = true;
            this.lblIngreseUsuario.Location = new System.Drawing.Point(160, 90);
            this.lblIngreseUsuario.Name = "lblIngreseUsuario";
            this.lblIngreseUsuario.Size = new System.Drawing.Size(136, 13);
            this.lblIngreseUsuario.TabIndex = 7;
            this.lblIngreseUsuario.Text = "Ingrese Nombre de Usuario";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(239, 199);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(91, 34);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnIngresar
            // 
            this.btnIngresar.Location = new System.Drawing.Point(110, 199);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(91, 34);
            this.btnIngresar.TabIndex = 5;
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.UseVisualStyleBackColor = true;
            // 
            // chbVerContrasenia
            // 
            this.chbVerContrasenia.AutoSize = true;
            this.chbVerContrasenia.Location = new System.Drawing.Point(334, 122);
            this.chbVerContrasenia.Name = "chbVerContrasenia";
            this.chbVerContrasenia.Size = new System.Drawing.Size(99, 17);
            this.chbVerContrasenia.TabIndex = 4;
            this.chbVerContrasenia.Text = "Ver Contraseña";
            this.chbVerContrasenia.UseVisualStyleBackColor = true;
            // 
            // txtContrasenia
            // 
            this.txtContrasenia.Location = new System.Drawing.Point(147, 119);
            this.txtContrasenia.Name = "txtContrasenia";
            this.txtContrasenia.Size = new System.Drawing.Size(149, 20);
            this.txtContrasenia.TabIndex = 3;
            // 
            // lblContrasenia
            // 
            this.lblContrasenia.AutoSize = true;
            this.lblContrasenia.Location = new System.Drawing.Point(48, 108);
            this.lblContrasenia.Name = "lblContrasenia";
            this.lblContrasenia.Size = new System.Drawing.Size(61, 13);
            this.lblContrasenia.TabIndex = 2;
            this.lblContrasenia.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(147, 45);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(149, 20);
            this.txtUsuario.TabIndex = 1;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(66, 48);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(43, 13);
            this.lblUsuario.TabIndex = 0;
            this.lblUsuario.Text = "Usuario";
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.gpbIniciarSesion);
            this.Name = "frmLogin";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gpbIniciarSesion.ResumeLayout(false);
            this.gpbIniciarSesion.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox gpbIniciarSesion;
        private System.Windows.Forms.Label lblIngreseContraseña;
        private System.Windows.Forms.Label lblIngreseUsuario;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.CheckBox chbVerContrasenia;
        private System.Windows.Forms.TextBox txtContrasenia;
        private System.Windows.Forms.Label lblContrasenia;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblUsuario;
    }
}

