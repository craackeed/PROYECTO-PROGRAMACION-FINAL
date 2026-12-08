using Microsoft.Data.SqlClient;
using System.Globalization;
using PROYECTO_PROGRAMACION_DSCV__1.Datos;

namespace PROYECTO_PROGRAMACION_DSCV__1
{
    public partial class frmOrdenes : Form
    {
        private readonly OrdenServicioRepositorio repositorio = new();

        public frmOrdenes()
        {
            InitializeComponent();
            PrepararControles();
            button1.Click += (_, _) => BuscarOrdenes();
            dataGridView1.CellClick += dataGridView1_CellClick;
            comboBox1.SelectedIndexChanged += (_, _) => ActualizarResumen();
            comboBox3.SelectedIndexChanged += (_, _) => ActualizarResumen();
            textBox2.TextChanged += (_, _) => ActualizarResumen();
            Load += (_, _) => CargarDatosIniciales();
            label9.Click += (_, _) => AbrirFormulario(new frmClientes());
            label8.Click += (_, _) => AbrirFormulario(new frmTecnicos());
            label7.Click += (_, _) => AbrirFormulario(new frmEquipos());
            label5.Click += (_, _) => CargarOrdenes();
            label6.Click += (_, _) => Close();
        }

        private void PrepararControles()
        {
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.Items.AddRange(new object[] { "Recibido", "En reparación", "Entregado" });
            comboBox3.SelectedIndex = -1;
            textBox3.ReadOnly = true;
            textBox1.MaxLength = 300;
            textBox2.MaxLength = 13;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;

            label1.Text = "Resumen de la orden";
            label2.Text = "Mano de obra: ₡0.00";
            label3.Text = "Total: ₡0.00";
            label11.Text = "Días en el taller: 0";
            textBox3.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        private void CargarDatosIniciales()
        {
            try
            {
                comboBox1.DataSource = repositorio.ListarEquipos();
                comboBox1.DisplayMember = "Descripcion";
                comboBox1.ValueMember = "IdEquipo";
                comboBox1.SelectedIndex = -1;

                comboBox2.DataSource = repositorio.ListarTecnicos();
                comboBox2.DisplayMember = "Descripcion";
                comboBox2.ValueMember = "IdTecnico";
                comboBox2.SelectedIndex = -1;

                CargarOrdenes();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar las listas de equipos y técnicos.", ex);
            }
        }

        private void CargarOrdenes(int? idEquipo = null, string? estado = null)
        {
            try
            {
                dataGridView1.DataSource = repositorio.Listar(idEquipo, estado);
                OcultarColumna("IdOrden");
                OcultarColumna("IdEquipo");
                OcultarColumna("IdTecnico");
                CambiarEncabezado("Cliente", "Cliente");
                CambiarEncabezado("Equipo", "Equipo");
                CambiarEncabezado("Tecnico", "Técnico");
                CambiarEncabezado("FechaIngreso", "Fecha de ingreso");
                CambiarEncabezado("FechaEntrega", "Fecha de entrega");
                CambiarEncabezado("ProblemaReportado", "Problema reportado");
                CambiarEncabezado("Estado", "Estado");
                CambiarEncabezado("CostoManoObra", "Mano de obra");
                CambiarEncabezado("DiasEnTaller", "Días en taller");
                if (dataGridView1.Columns["CostoManoObra"] is DataGridViewColumn costo)
                    costo.DefaultCellStyle.Format = "N2";
                if (dataGridView1.Columns["FechaIngreso"] is DataGridViewColumn ingreso)
                    ingreso.DefaultCellStyle.Format = "dd/MM/yyyy";
                if (dataGridView1.Columns["FechaEntrega"] is DataGridViewColumn entrega)
                    entrega.DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.ClearSelection();
            }
            catch (SqlException ex)
            {
                MostrarError("No se pudieron consultar las órdenes. Comprueba la conexión y la base de datos.", ex);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron consultar las órdenes.", ex);
            }
        }

        private void BuscarOrdenes()
        {
            int? idEquipo = comboBox1.SelectedIndex >= 0 && comboBox1.SelectedValue != null
                ? Convert.ToInt32(comboBox1.SelectedValue)
                : null;
            string? estado = comboBox3.SelectedItem?.ToString();
            CargarOrdenes(idEquipo, estado);
        }

        private void dataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];
            comboBox1.SelectedValue = Convert.ToInt32(fila.Cells["IdEquipo"].Value);
            comboBox2.SelectedValue = Convert.ToInt32(fila.Cells["IdTecnico"].Value);
            comboBox3.SelectedItem = Convert.ToString(fila.Cells["Estado"].Value);
            textBox1.Text = Convert.ToString(fila.Cells["ProblemaReportado"].Value) ?? string.Empty;
            textBox2.Text = Convert.ToDecimal(fila.Cells["CostoManoObra"].Value)
                .ToString("0.00", CultureInfo.InvariantCulture);
            DateTime fechaIngreso = Convert.ToDateTime(fila.Cells["FechaIngreso"].Value);
            textBox3.Text = fechaIngreso.ToString("dd/MM/yyyy HH:mm");
            int dias = Convert.ToInt32(fila.Cells["DiasEnTaller"].Value);
            label11.Text = $"Días en el taller: {dias}";
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            decimal costo = 0;
            decimal.TryParse(textBox2.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out costo);
            label2.Text = $"Mano de obra: ₡{costo:N2}";
            label3.Text = $"Total: ₡{costo:N2}";
        }

        private void OcultarColumna(string nombre)
        {
            if (dataGridView1.Columns[nombre] is DataGridViewColumn columna)
                columna.Visible = false;
        }

        private void CambiarEncabezado(string nombre, string texto)
        {
            if (dataGridView1.Columns[nombre] is DataGridViewColumn columna)
                columna.HeaderText = texto;
        }

        private static void AbrirFormulario(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog();
            }
        }

        private static void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show($"{mensaje}\n\nDetalle: {ex.Message}", "SurDigital",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void label13_Click(object sender, EventArgs e) { }
    }
}
