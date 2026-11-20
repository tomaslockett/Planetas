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
            this.dataGridViewCuerpo = new System.Windows.Forms.DataGridView();
            this.dataGridViewCuerpoSatelite = new System.Windows.Forms.DataGridView();
            this.labelNombre = new System.Windows.Forms.Label();
            this.buttonAlta = new System.Windows.Forms.Button();
            this.buttonBaja = new System.Windows.Forms.Button();
            this.buttonModificar = new System.Windows.Forms.Button();
            this.comboBoxTipo = new System.Windows.Forms.ComboBox();
            this.labelTipo = new System.Windows.Forms.Label();
            this.textBoxNombre = new System.Windows.Forms.TextBox();
            this.buttonAgregar = new System.Windows.Forms.Button();
            this.buttonQuitar = new System.Windows.Forms.Button();
            this.labelCuerpo = new System.Windows.Forms.Label();
            this.comboBoxCuerpo = new System.Windows.Forms.ComboBox();
            this.labelSatelite = new System.Windows.Forms.Label();
            this.comboBoxSatelite = new System.Windows.Forms.ComboBox();
            this.dataGridViewTipos = new System.Windows.Forms.DataGridView();
            this.buttonAltaTipo = new System.Windows.Forms.Button();
            this.textBoxTipoNombre = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonBajaTipo = new System.Windows.Forms.Button();
            this.buttonModificarTipo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCuerpo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCuerpoSatelite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTipos)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewCuerpo
            // 
            this.dataGridViewCuerpo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCuerpo.Location = new System.Drawing.Point(12, 128);
            this.dataGridViewCuerpo.Name = "dataGridViewCuerpo";
            this.dataGridViewCuerpo.Size = new System.Drawing.Size(320, 188);
            this.dataGridViewCuerpo.TabIndex = 0;
            this.dataGridViewCuerpo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCuerpo_CellClick);
            // 
            // dataGridViewCuerpoSatelite
            // 
            this.dataGridViewCuerpoSatelite.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCuerpoSatelite.Location = new System.Drawing.Point(352, 128);
            this.dataGridViewCuerpoSatelite.Name = "dataGridViewCuerpoSatelite";
            this.dataGridViewCuerpoSatelite.Size = new System.Drawing.Size(325, 188);
            this.dataGridViewCuerpoSatelite.TabIndex = 1;
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Location = new System.Drawing.Point(12, 344);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(44, 13);
            this.labelNombre.TabIndex = 2;
            this.labelNombre.Text = "Nombre";
            // 
            // buttonAlta
            // 
            this.buttonAlta.Location = new System.Drawing.Point(15, 405);
            this.buttonAlta.Name = "buttonAlta";
            this.buttonAlta.Size = new System.Drawing.Size(75, 23);
            this.buttonAlta.TabIndex = 3;
            this.buttonAlta.Text = "Alta";
            this.buttonAlta.UseVisualStyleBackColor = true;
            this.buttonAlta.Click += new System.EventHandler(this.buttonAlta_Click);
            // 
            // buttonBaja
            // 
            this.buttonBaja.Location = new System.Drawing.Point(97, 404);
            this.buttonBaja.Name = "buttonBaja";
            this.buttonBaja.Size = new System.Drawing.Size(75, 23);
            this.buttonBaja.TabIndex = 4;
            this.buttonBaja.Text = "Baja";
            this.buttonBaja.UseVisualStyleBackColor = true;
            this.buttonBaja.Click += new System.EventHandler(this.buttonBaja_Click);
            // 
            // buttonModificar
            // 
            this.buttonModificar.Location = new System.Drawing.Point(179, 405);
            this.buttonModificar.Name = "buttonModificar";
            this.buttonModificar.Size = new System.Drawing.Size(75, 23);
            this.buttonModificar.TabIndex = 5;
            this.buttonModificar.Text = "Modificar";
            this.buttonModificar.UseVisualStyleBackColor = true;
            this.buttonModificar.Click += new System.EventHandler(this.buttonModificar_Click);
            // 
            // comboBoxTipo
            // 
            this.comboBoxTipo.FormattingEnabled = true;
            this.comboBoxTipo.Location = new System.Drawing.Point(53, 377);
            this.comboBoxTipo.Name = "comboBoxTipo";
            this.comboBoxTipo.Size = new System.Drawing.Size(121, 21);
            this.comboBoxTipo.TabIndex = 6;
            // 
            // labelTipo
            // 
            this.labelTipo.AutoSize = true;
            this.labelTipo.Location = new System.Drawing.Point(12, 380);
            this.labelTipo.Name = "labelTipo";
            this.labelTipo.Size = new System.Drawing.Size(28, 13);
            this.labelTipo.TabIndex = 7;
            this.labelTipo.Text = "Tipo";
            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Location = new System.Drawing.Point(54, 336);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(100, 20);
            this.textBoxNombre.TabIndex = 8;
            // 
            // buttonAgregar
            // 
            this.buttonAgregar.Location = new System.Drawing.Point(270, 404);
            this.buttonAgregar.Name = "buttonAgregar";
            this.buttonAgregar.Size = new System.Drawing.Size(75, 23);
            this.buttonAgregar.TabIndex = 9;
            this.buttonAgregar.Text = "Agregar";
            this.buttonAgregar.UseVisualStyleBackColor = true;
            this.buttonAgregar.Click += new System.EventHandler(this.buttonAgregar_Click);
            // 
            // buttonQuitar
            // 
            this.buttonQuitar.Location = new System.Drawing.Point(352, 403);
            this.buttonQuitar.Name = "buttonQuitar";
            this.buttonQuitar.Size = new System.Drawing.Size(75, 23);
            this.buttonQuitar.TabIndex = 10;
            this.buttonQuitar.Text = "Quitar";
            this.buttonQuitar.UseVisualStyleBackColor = true;
            this.buttonQuitar.Click += new System.EventHandler(this.buttonQuitar_Click);
            // 
            // labelCuerpo
            // 
            this.labelCuerpo.AutoSize = true;
            this.labelCuerpo.Location = new System.Drawing.Point(265, 338);
            this.labelCuerpo.Name = "labelCuerpo";
            this.labelCuerpo.Size = new System.Drawing.Size(41, 13);
            this.labelCuerpo.TabIndex = 12;
            this.labelCuerpo.Text = "Cuerpo";
            // 
            // comboBoxCuerpo
            // 
            this.comboBoxCuerpo.FormattingEnabled = true;
            this.comboBoxCuerpo.Location = new System.Drawing.Point(306, 336);
            this.comboBoxCuerpo.Name = "comboBoxCuerpo";
            this.comboBoxCuerpo.Size = new System.Drawing.Size(121, 21);
            this.comboBoxCuerpo.TabIndex = 11;
            // 
            // labelSatelite
            // 
            this.labelSatelite.AutoSize = true;
            this.labelSatelite.Location = new System.Drawing.Point(265, 375);
            this.labelSatelite.Name = "labelSatelite";
            this.labelSatelite.Size = new System.Drawing.Size(42, 13);
            this.labelSatelite.TabIndex = 14;
            this.labelSatelite.Text = "Satelite";
            // 
            // comboBoxSatelite
            // 
            this.comboBoxSatelite.FormattingEnabled = true;
            this.comboBoxSatelite.Location = new System.Drawing.Point(313, 372);
            this.comboBoxSatelite.Name = "comboBoxSatelite";
            this.comboBoxSatelite.Size = new System.Drawing.Size(121, 21);
            this.comboBoxSatelite.TabIndex = 13;
            // 
            // dataGridViewTipos
            // 
            this.dataGridViewTipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTipos.Location = new System.Drawing.Point(977, 128);
            this.dataGridViewTipos.Name = "dataGridViewTipos";
            this.dataGridViewTipos.Size = new System.Drawing.Size(239, 188);
            this.dataGridViewTipos.TabIndex = 15;
            // 
            // buttonAltaTipo
            // 
            this.buttonAltaTipo.Location = new System.Drawing.Point(978, 348);
            this.buttonAltaTipo.Name = "buttonAltaTipo";
            this.buttonAltaTipo.Size = new System.Drawing.Size(75, 23);
            this.buttonAltaTipo.TabIndex = 16;
            this.buttonAltaTipo.Text = "Alta";
            this.buttonAltaTipo.UseVisualStyleBackColor = true;
            this.buttonAltaTipo.Click += new System.EventHandler(this.buttonAltaTipo_Click);
            // 
            // textBoxTipoNombre
            // 
            this.textBoxTipoNombre.Location = new System.Drawing.Point(1017, 322);
            this.textBoxTipoNombre.Name = "textBoxTipoNombre";
            this.textBoxTipoNombre.Size = new System.Drawing.Size(100, 20);
            this.textBoxTipoNombre.TabIndex = 18;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(975, 330);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Nombre";
            // 
            // buttonBajaTipo
            // 
            this.buttonBajaTipo.Location = new System.Drawing.Point(1059, 348);
            this.buttonBajaTipo.Name = "buttonBajaTipo";
            this.buttonBajaTipo.Size = new System.Drawing.Size(75, 23);
            this.buttonBajaTipo.TabIndex = 19;
            this.buttonBajaTipo.Text = "Baja";
            this.buttonBajaTipo.UseVisualStyleBackColor = true;
            this.buttonBajaTipo.Click += new System.EventHandler(this.buttonBajaTipo_Click);
            // 
            // buttonModificarTipo
            // 
            this.buttonModificarTipo.Location = new System.Drawing.Point(1140, 348);
            this.buttonModificarTipo.Name = "buttonModificarTipo";
            this.buttonModificarTipo.Size = new System.Drawing.Size(75, 23);
            this.buttonModificarTipo.TabIndex = 20;
            this.buttonModificarTipo.Text = "Modificar";
            this.buttonModificarTipo.UseVisualStyleBackColor = true;
            this.buttonModificarTipo.Click += new System.EventHandler(this.buttonModificarTipo_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1281, 450);
            this.Controls.Add(this.buttonModificarTipo);
            this.Controls.Add(this.buttonBajaTipo);
            this.Controls.Add(this.textBoxTipoNombre);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonAltaTipo);
            this.Controls.Add(this.dataGridViewTipos);
            this.Controls.Add(this.labelSatelite);
            this.Controls.Add(this.comboBoxSatelite);
            this.Controls.Add(this.labelCuerpo);
            this.Controls.Add(this.comboBoxCuerpo);
            this.Controls.Add(this.buttonQuitar);
            this.Controls.Add(this.buttonAgregar);
            this.Controls.Add(this.textBoxNombre);
            this.Controls.Add(this.labelTipo);
            this.Controls.Add(this.comboBoxTipo);
            this.Controls.Add(this.buttonModificar);
            this.Controls.Add(this.buttonBaja);
            this.Controls.Add(this.buttonAlta);
            this.Controls.Add(this.labelNombre);
            this.Controls.Add(this.dataGridViewCuerpoSatelite);
            this.Controls.Add(this.dataGridViewCuerpo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCuerpo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCuerpoSatelite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTipos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewCuerpo;
        private System.Windows.Forms.DataGridView dataGridViewCuerpoSatelite;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.Button buttonAlta;
        private System.Windows.Forms.Button buttonBaja;
        private System.Windows.Forms.Button buttonModificar;
        private System.Windows.Forms.ComboBox comboBoxTipo;
        private System.Windows.Forms.Label labelTipo;
        private System.Windows.Forms.TextBox textBoxNombre;
        private System.Windows.Forms.Button buttonAgregar;
        private System.Windows.Forms.Button buttonQuitar;
        private System.Windows.Forms.Label labelCuerpo;
        private System.Windows.Forms.ComboBox comboBoxCuerpo;
        private System.Windows.Forms.Label labelSatelite;
        private System.Windows.Forms.ComboBox comboBoxSatelite;
        private System.Windows.Forms.DataGridView dataGridViewTipos;
        private System.Windows.Forms.Button buttonAltaTipo;
        private System.Windows.Forms.TextBox textBoxTipoNombre;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonBajaTipo;
        private System.Windows.Forms.Button buttonModificarTipo;
    }
}

