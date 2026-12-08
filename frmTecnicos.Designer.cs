namespace PROYECTO_PROGRAMACION_DSCV__1
{
    partial class frmTecnicos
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
            label1 = new Label();
            txtCedulaTecnico = new TextBox();
            txtNombreTecnico = new TextBox();
            txtApellidosTecnico = new TextBox();
            txtTelefonoTecnico = new TextBox();
            txtEspecialidad = new TextBox();
            txtBuscarTecnico = new TextBox();
            btnGuardarTecnico = new Button();
            btnModificarTecnico = new Button();
            btnEliminarTecnico = new Button();
            btnBuscarTecnico = new Button();
            btnLimpiarTecnico = new Button();
            dgvTecnicos = new DataGridView();
            panel1 = new Panel();
            label = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTecnicos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(54, 20);
            label1.Name = "label1";
            label1.Size = new Size(206, 30);
            label1.TabIndex = 0;
            label1.Text = "Gestion de Tecnicos";
            label1.Click += label1_Click;
            // 
            // txtCedulaTecnico
            // 
            txtCedulaTecnico.Location = new Point(73, 109);
            txtCedulaTecnico.Name = "txtCedulaTecnico";
            txtCedulaTecnico.Size = new Size(568, 23);
            txtCedulaTecnico.TabIndex = 1;
            // 
            // txtNombreTecnico
            // 
            txtNombreTecnico.Location = new Point(73, 181);
            txtNombreTecnico.Name = "txtNombreTecnico";
            txtNombreTecnico.Size = new Size(568, 23);
            txtNombreTecnico.TabIndex = 2;
            // 
            // txtApellidosTecnico
            // 
            txtApellidosTecnico.Location = new Point(73, 241);
            txtApellidosTecnico.Name = "txtApellidosTecnico";
            txtApellidosTecnico.Size = new Size(568, 23);
            txtApellidosTecnico.TabIndex = 3;
            // 
            // txtTelefonoTecnico
            // 
            txtTelefonoTecnico.Location = new Point(73, 307);
            txtTelefonoTecnico.Name = "txtTelefonoTecnico";
            txtTelefonoTecnico.Size = new Size(568, 23);
            txtTelefonoTecnico.TabIndex = 4;
            // 
            // txtEspecialidad
            // 
            txtEspecialidad.Location = new Point(73, 375);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.Size = new Size(568, 23);
            txtEspecialidad.TabIndex = 5;
            // 
            // txtBuscarTecnico
            // 
            txtBuscarTecnico.Location = new Point(73, 455);
            txtBuscarTecnico.Name = "txtBuscarTecnico";
            txtBuscarTecnico.Size = new Size(282, 23);
            txtBuscarTecnico.TabIndex = 6;
            // 
            // btnGuardarTecnico
            // 
            btnGuardarTecnico.Location = new Point(859, 94);
            btnGuardarTecnico.Name = "btnGuardarTecnico";
            btnGuardarTecnico.Size = new Size(123, 51);
            btnGuardarTecnico.TabIndex = 7;
            btnGuardarTecnico.Text = "Guardar";
            btnGuardarTecnico.UseVisualStyleBackColor = true;
            // 
            // btnModificarTecnico
            // 
            btnModificarTecnico.Location = new Point(859, 151);
            btnModificarTecnico.Name = "btnModificarTecnico";
            btnModificarTecnico.Size = new Size(123, 53);
            btnModificarTecnico.TabIndex = 8;
            btnModificarTecnico.Text = "Modificar";
            btnModificarTecnico.UseVisualStyleBackColor = true;
            // 
            // btnEliminarTecnico
            // 
            btnEliminarTecnico.Location = new Point(859, 210);
            btnEliminarTecnico.Name = "btnEliminarTecnico";
            btnEliminarTecnico.Size = new Size(123, 54);
            btnEliminarTecnico.TabIndex = 9;
            btnEliminarTecnico.Text = "Eliminar";
            btnEliminarTecnico.UseVisualStyleBackColor = true;
            // 
            // btnBuscarTecnico
            // 
            btnBuscarTecnico.Location = new Point(381, 448);
            btnBuscarTecnico.Name = "btnBuscarTecnico";
            btnBuscarTecnico.Size = new Size(72, 35);
            btnBuscarTecnico.TabIndex = 10;
            btnBuscarTecnico.Text = "Buscar ";
            btnBuscarTecnico.UseVisualStyleBackColor = true;
            // 
            // btnLimpiarTecnico
            // 
            btnLimpiarTecnico.Location = new Point(859, 270);
            btnLimpiarTecnico.Name = "btnLimpiarTecnico";
            btnLimpiarTecnico.Size = new Size(123, 49);
            btnLimpiarTecnico.TabIndex = 11;
            btnLimpiarTecnico.Text = "Limpiar campos";
            btnLimpiarTecnico.UseVisualStyleBackColor = true;
            // 
            // dgvTecnicos
            // 
            dgvTecnicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTecnicos.Location = new Point(73, 493);
            dgvTecnicos.Name = "dgvTecnicos";
            dgvTecnicos.Size = new Size(872, 241);
            dgvTecnicos.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Navy;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1034, 71);
            panel1.TabIndex = 13;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(83, 89);
            label.Name = "label";
            label.Size = new Size(44, 15);
            label.TabIndex = 14;
            label.Text = "Cedula";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(85, 159);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 15;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(91, 221);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 16;
            label4.Text = "Apellidos";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(92, 282);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 17;
            label5.Text = "Telefono";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(89, 357);
            label6.Name = "label6";
            label6.Size = new Size(72, 15);
            label6.TabIndex = 18;
            label6.Text = "Especialidad";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(73, 437);
            label7.Name = "label7";
            label7.Size = new Size(112, 15);
            label7.TabIndex = 19;
            label7.Text = "Nombre del tecnico";
            // 
            // frmTecnicos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1032, 764);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label);
            Controls.Add(panel1);
            Controls.Add(dgvTecnicos);
            Controls.Add(btnLimpiarTecnico);
            Controls.Add(btnBuscarTecnico);
            Controls.Add(btnEliminarTecnico);
            Controls.Add(btnModificarTecnico);
            Controls.Add(btnGuardarTecnico);
            Controls.Add(txtBuscarTecnico);
            Controls.Add(txtEspecialidad);
            Controls.Add(txtTelefonoTecnico);
            Controls.Add(txtApellidosTecnico);
            Controls.Add(txtNombreTecnico);
            Controls.Add(txtCedulaTecnico);
            Name = "frmTecnicos";
            Text = "frmTecnicos";
            ((System.ComponentModel.ISupportInitialize)dgvTecnicos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCedulaTecnico;
        private TextBox txtNombreTecnico;
        private TextBox txtApellidosTecnico;
        private TextBox txtTelefonoTecnico;
        private TextBox txtEspecialidad;
        private TextBox txtBuscarTecnico;
        private Button btnGuardarTecnico;
        private Button btnModificarTecnico;
        private Button btnEliminarTecnico;
        private Button btnBuscarTecnico;
        private Button btnLimpiarTecnico;
        private DataGridView dgvTecnicos;
        private Panel panel1;
        private Label label;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}