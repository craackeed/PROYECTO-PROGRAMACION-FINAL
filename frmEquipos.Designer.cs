namespace PROYECTO_PROGRAMACION_DSCV__1
{
    partial class frmEquipos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboCliente = new ComboBox();
            cboTipoEquipo = new ComboBox();
            txtMarcaEquipo = new TextBox();
            txtModeloEquipo = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dgvEquipos = new DataGridView();
            label6 = new Label();
            panel1 = new Panel();
            btnLimpiarEquipo = new Button();
            btnEliminarEquipo = new Button();
            btnModificarEquipo = new Button();
            btnGuardarEquipo = new Button();
            btnBuscarEquipo = new Button();
            txtBuscarEquipo = new TextBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cboCliente
            // 
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(72, 95);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(221, 23);
            cboCliente.TabIndex = 0;
            // 
            // cboTipoEquipo
            // 
            cboTipoEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoEquipo.FormattingEnabled = true;
            cboTipoEquipo.Location = new Point(72, 153);
            cboTipoEquipo.Name = "cboTipoEquipo";
            cboTipoEquipo.Size = new Size(221, 23);
            cboTipoEquipo.TabIndex = 1;
            // 
            // txtMarcaEquipo
            // 
            txtMarcaEquipo.Location = new Point(72, 254);
            txtMarcaEquipo.Name = "txtMarcaEquipo";
            txtMarcaEquipo.Size = new Size(422, 23);
            txtMarcaEquipo.TabIndex = 2;
            // 
            // txtModeloEquipo
            // 
            txtModeloEquipo.Location = new Point(72, 321);
            txtModeloEquipo.Name = "txtModeloEquipo";
            txtModeloEquipo.Size = new Size(422, 23);
            txtModeloEquipo.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 68);
            label1.Name = "label1";
            label1.Size = new Size(140, 15);
            label1.TabIndex = 10;
            label1.Text = "Cliente dueno del equipo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 135);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 11;
            label2.Text = "Tipo de equipo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(72, 226);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 12;
            label3.Text = "Marca";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(72, 293);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 13;
            label4.Text = "Modelo";
            // 
            // dgvEquipos
            // 
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Location = new Point(81, 496);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.Size = new Size(792, 150);
            dgvEquipos.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(51, 8);
            label6.Name = "label6";
            label6.Size = new Size(91, 30);
            label6.TabIndex = 16;
            label6.Text = "Equipos";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(label6);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(966, 52);
            panel1.TabIndex = 17;
            // 
            // btnLimpiarEquipo
            // 
            btnLimpiarEquipo.Location = new Point(722, 293);
            btnLimpiarEquipo.Name = "btnLimpiarEquipo";
            btnLimpiarEquipo.Size = new Size(123, 49);
            btnLimpiarEquipo.TabIndex = 21;
            btnLimpiarEquipo.Text = "Limpiar campos";
            btnLimpiarEquipo.UseVisualStyleBackColor = true;
            // 
            // btnEliminarEquipo
            // 
            btnEliminarEquipo.Location = new Point(722, 233);
            btnEliminarEquipo.Name = "btnEliminarEquipo";
            btnEliminarEquipo.Size = new Size(123, 54);
            btnEliminarEquipo.TabIndex = 20;
            btnEliminarEquipo.Text = "Eliminar";
            btnEliminarEquipo.UseVisualStyleBackColor = true;
            // 
            // btnModificarEquipo
            // 
            btnModificarEquipo.Location = new Point(722, 174);
            btnModificarEquipo.Name = "btnModificarEquipo";
            btnModificarEquipo.Size = new Size(123, 53);
            btnModificarEquipo.TabIndex = 19;
            btnModificarEquipo.Text = "Modificar";
            btnModificarEquipo.UseVisualStyleBackColor = true;
            // 
            // btnGuardarEquipo
            // 
            btnGuardarEquipo.Location = new Point(722, 117);
            btnGuardarEquipo.Name = "btnGuardarEquipo";
            btnGuardarEquipo.Size = new Size(123, 51);
            btnGuardarEquipo.TabIndex = 18;
            btnGuardarEquipo.Text = "Guardar";
            btnGuardarEquipo.UseVisualStyleBackColor = true;
            // 
            // btnBuscarEquipo
            // 
            btnBuscarEquipo.Location = new Point(389, 451);
            btnBuscarEquipo.Name = "btnBuscarEquipo";
            btnBuscarEquipo.Size = new Size(72, 35);
            btnBuscarEquipo.TabIndex = 23;
            btnBuscarEquipo.Text = "Buscar ";
            btnBuscarEquipo.UseVisualStyleBackColor = true;
            // 
            // txtBuscarEquipo
            // 
            txtBuscarEquipo.Location = new Point(81, 458);
            txtBuscarEquipo.Name = "txtBuscarEquipo";
            txtBuscarEquipo.Size = new Size(282, 23);
            txtBuscarEquipo.TabIndex = 22;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(81, 429);
            label5.Name = "label5";
            label5.Size = new Size(82, 15);
            label5.TabIndex = 24;
            label5.Text = "Buscar equipo";
            // 
            // frmEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(949, 696);
            Controls.Add(label5);
            Controls.Add(btnBuscarEquipo);
            Controls.Add(txtBuscarEquipo);
            Controls.Add(btnLimpiarEquipo);
            Controls.Add(btnEliminarEquipo);
            Controls.Add(btnModificarEquipo);
            Controls.Add(btnGuardarEquipo);
            Controls.Add(panel1);
            Controls.Add(dgvEquipos);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtModeloEquipo);
            Controls.Add(txtMarcaEquipo);
            Controls.Add(cboTipoEquipo);
            Controls.Add(cboCliente);
            Name = "frmEquipos";
            Text = "frmEquipos";
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboCliente;
        private ComboBox cboTipoEquipo;
        private TextBox txtMarcaEquipo;
        private TextBox txtModeloEquipo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dgvEquipos;
        private Label label6;
        private Panel panel1;
        private Button btnLimpiarEquipo;
        private Button btnEliminarEquipo;
        private Button btnModificarEquipo;
        private Button btnGuardarEquipo;
        private Button btnBuscarEquipo;
        private TextBox txtBuscarEquipo;
        private Label label5;
    }
}