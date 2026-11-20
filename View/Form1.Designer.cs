namespace View
{
    partial class Form1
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
            this.dataGridViewCuerpoCeleste = new System.Windows.Forms.DataGridView();
            this.dataGridViewSatelites = new System.Windows.Forms.DataGridView();
            this.buttonAlta = new System.Windows.Forms.Button();
            this.buttonBaja = new System.Windows.Forms.Button();
            this.buttonModificar = new System.Windows.Forms.Button();
            this.buttonAgregar = new System.Windows.Forms.Button();
            this.buttonQuitar = new System.Windows.Forms.Button();
            this.labelNombre = new System.Windows.Forms.Label();
            this.Tipo = new System.Windows.Forms.Label();
            this.comboBoxTipo = new System.Windows.Forms.ComboBox();
            this.textBoxNombre = new System.Windows.Forms.TextBox();
            this.comboBoxCuerpo = new System.Windows.Forms.ComboBox();
            this.comboBoxSatelite = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCuerpoCeleste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSatelites)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewCuerpoCeleste
            // 
            this.dataGridViewCuerpoCeleste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCuerpoCeleste.Location = new System.Drawing.Point(12, 127);
            this.dataGridViewCuerpoCeleste.Name = "dataGridViewCuerpoCeleste";
            this.dataGridViewCuerpoCeleste.Size = new System.Drawing.Size(240, 150);
            this.dataGridViewCuerpoCeleste.TabIndex = 0;
            this.dataGridViewCuerpoCeleste.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCuerpoCeleste_CellClick);
            // 
            // dataGridViewSatelites
            // 
            this.dataGridViewSatelites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSatelites.Location = new System.Drawing.Point(258, 127);
            this.dataGridViewSatelites.Name = "dataGridViewSatelites";
            this.dataGridViewSatelites.Size = new System.Drawing.Size(240, 150);
            this.dataGridViewSatelites.TabIndex = 1;
            // 
            // buttonAlta
            // 
            this.buttonAlta.Location = new System.Drawing.Point(27, 398);
            this.buttonAlta.Name = "buttonAlta";
            this.buttonAlta.Size = new System.Drawing.Size(75, 23);
            this.buttonAlta.TabIndex = 2;
            this.buttonAlta.Text = "Alta";
            this.buttonAlta.UseVisualStyleBackColor = true;
            this.buttonAlta.Click += new System.EventHandler(this.buttonAlta_Click);
            // 
            // buttonBaja
            // 
            this.buttonBaja.Location = new System.Drawing.Point(108, 398);
            this.buttonBaja.Name = "buttonBaja";
            this.buttonBaja.Size = new System.Drawing.Size(75, 23);
            this.buttonBaja.TabIndex = 3;
            this.buttonBaja.Text = "Baja";
            this.buttonBaja.UseVisualStyleBackColor = true;
            this.buttonBaja.Click += new System.EventHandler(this.buttonBaja_Click);
            // 
            // buttonModificar
            // 
            this.buttonModificar.Location = new System.Drawing.Point(189, 398);
            this.buttonModificar.Name = "buttonModificar";
            this.buttonModificar.Size = new System.Drawing.Size(75, 23);
            this.buttonModificar.TabIndex = 4;
            this.buttonModificar.Text = "Modificar";
            this.buttonModificar.UseVisualStyleBackColor = true;
            this.buttonModificar.Click += new System.EventHandler(this.buttonModificar_Click);
            // 
            // buttonAgregar
            // 
            this.buttonAgregar.Location = new System.Drawing.Point(303, 389);
            this.buttonAgregar.Name = "buttonAgregar";
            this.buttonAgregar.Size = new System.Drawing.Size(75, 30);
            this.buttonAgregar.TabIndex = 5;
            this.buttonAgregar.Text = "Agregar";
            this.buttonAgregar.UseVisualStyleBackColor = true;
            this.buttonAgregar.Click += new System.EventHandler(this.buttonAgregar_Click);
            // 
            // buttonQuitar
            // 
            this.buttonQuitar.Location = new System.Drawing.Point(384, 389);
            this.buttonQuitar.Name = "buttonQuitar";
            this.buttonQuitar.Size = new System.Drawing.Size(75, 30);
            this.buttonQuitar.TabIndex = 6;
            this.buttonQuitar.Text = "Quitar";
            this.buttonQuitar.UseVisualStyleBackColor = true;
            this.buttonQuitar.Click += new System.EventHandler(this.buttonQuitar_Click);
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Location = new System.Drawing.Point(4, 310);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(44, 13);
            this.labelNombre.TabIndex = 7;
            this.labelNombre.Text = "Nombre";
            // 
            // Tipo
            // 
            this.Tipo.AutoSize = true;
            this.Tipo.Location = new System.Drawing.Point(12, 348);
            this.Tipo.Name = "Tipo";
            this.Tipo.Size = new System.Drawing.Size(28, 13);
            this.Tipo.TabIndex = 8;
            this.Tipo.Text = "Tipo";
            // 
            // comboBoxTipo
            // 
            this.comboBoxTipo.FormattingEnabled = true;
            this.comboBoxTipo.Location = new System.Drawing.Point(54, 348);
            this.comboBoxTipo.Name = "comboBoxTipo";
            this.comboBoxTipo.Size = new System.Drawing.Size(121, 21);
            this.comboBoxTipo.TabIndex = 9;
            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Location = new System.Drawing.Point(54, 310);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(100, 20);
            this.textBoxNombre.TabIndex = 10;
            // 
            // comboBoxCuerpo
            // 
            this.comboBoxCuerpo.FormattingEnabled = true;
            this.comboBoxCuerpo.Location = new System.Drawing.Point(315, 301);
            this.comboBoxCuerpo.Name = "comboBoxCuerpo";
            this.comboBoxCuerpo.Size = new System.Drawing.Size(121, 21);
            this.comboBoxCuerpo.TabIndex = 11;
            // 
            // comboBoxSatelite
            // 
            this.comboBoxSatelite.FormattingEnabled = true;
            this.comboBoxSatelite.Location = new System.Drawing.Point(315, 328);
            this.comboBoxSatelite.Name = "comboBoxSatelite";
            this.comboBoxSatelite.Size = new System.Drawing.Size(121, 21);
            this.comboBoxSatelite.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.comboBoxSatelite);
            this.Controls.Add(this.comboBoxCuerpo);
            this.Controls.Add(this.textBoxNombre);
            this.Controls.Add(this.comboBoxTipo);
            this.Controls.Add(this.Tipo);
            this.Controls.Add(this.labelNombre);
            this.Controls.Add(this.buttonQuitar);
            this.Controls.Add(this.buttonAgregar);
            this.Controls.Add(this.buttonModificar);
            this.Controls.Add(this.buttonBaja);
            this.Controls.Add(this.buttonAlta);
            this.Controls.Add(this.dataGridViewSatelites);
            this.Controls.Add(this.dataGridViewCuerpoCeleste);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCuerpoCeleste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSatelites)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewCuerpoCeleste;
        private System.Windows.Forms.DataGridView dataGridViewSatelites;
        private System.Windows.Forms.Button buttonAlta;
        private System.Windows.Forms.Button buttonBaja;
        private System.Windows.Forms.Button buttonModificar;
        private System.Windows.Forms.Button buttonAgregar;
        private System.Windows.Forms.Button buttonQuitar;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.Label Tipo;
        private System.Windows.Forms.ComboBox comboBoxTipo;
        private System.Windows.Forms.TextBox textBoxNombre;
        private System.Windows.Forms.ComboBox comboBoxCuerpo;
        private System.Windows.Forms.ComboBox comboBoxSatelite;
    }
}

