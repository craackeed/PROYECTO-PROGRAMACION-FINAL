using Microsoft.Data.SqlClient;
using PROYECTO_PROGRAMACION_DSCV__1.Datos;
using PROYECTO_PROGRAMACION_DSCV__1.Entidades;

namespace PROYECTO_PROGRAMACION_DSCV__1
{
    public partial class frmTecnicos : Form
    {
        private readonly TecnicoRepositorio repositorio = new();
        private int idSeleccionado;

        public frmTecnicos()
        {
            InitializeComponent();
            btnGuardarTecnico.Click += btnGuardarTecnico_Click;
            btnModificarTecnico.Click += btnModificarTecnico_Click;
            btnEliminarTecnico.Click += btnEliminarTecnico_Click;
            btnBuscarTecnico.Click += (_, _) => CargarTecnicos(txtBuscarTecnico.Text);
            btnLimpiarTecnico.Click += (_, _) => LimpiarFormulario();
            dgvTecnicos.CellClick += dgvTecnicos_CellClick;
            Load += (_, _) => CargarTecnicos();
        }

        private void CargarTecnicos(string busqueda = "")
        {
            try
            {
                dgvTecnicos.DataSource = repositorio.Listar(busqueda);
                dgvTecnicos.ReadOnly = true;
                dgvTecnicos.AllowUserToAddRows = false;
                dgvTecnicos.AllowUserToDeleteRows = false;
                dgvTecnicos.MultiSelect = false;
                dgvTecnicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvTecnicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvTecnicos.RowHeadersVisible = false;
                dgvTecnicos.ClearSelection();
                idSeleccionado = 0;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los técnicos. Comprueba la conexión y la tabla dbo.Tecnico.", ex);
            }
        }

        private void btnGuardarTecnico_Click(object? sender, EventArgs e)
        {
            if (!ValidarFormulario(out Tecnico? tecnico)) return;
            try
            {
                repositorio.Guardar(tecnico!);
                MessageBox.Show("Técnico guardado correctamente.", "Técnicos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarTecnicos(txtBuscarTecnico.Text);
            }
            catch (SqlException ex)
            {
                MostrarError(ex.Number is 2601 or 2627
                    ? "Ya existe un técnico con esa cédula."
                    : "No se pudo guardar el técnico.", ex);
            }
            catch (Exception ex) { MostrarError("No se pudo guardar el técnico.", ex); }
        }

        private void btnModificarTecnico_Click(object? sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un técnico de la tabla primero.", "Técnicos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidarFormulario(out Tecnico? tecnico)) return;
            tecnico!.IdTecnico = idSeleccionado;
            try
            {
                repositorio.Modificar(tecnico);
                MessageBox.Show("Técnico actualizado correctamente.", "Técnicos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarTecnicos(txtBuscarTecnico.Text);
            }
            catch (SqlException ex)
            {
                MostrarError(ex.Number is 2601 or 2627
                    ? "Ya existe otro técnico con esa cédula."
                    : "No se pudo modificar el técnico.", ex);
            }
            catch (Exception ex) { MostrarError("No se pudo modificar el técnico.", ex); }
        }

        private void btnEliminarTecnico_Click(object? sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un técnico de la tabla primero.", "Técnicos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Deseas eliminar el técnico seleccionado?", "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                repositorio.Eliminar(idSeleccionado);
                MessageBox.Show("Técnico eliminado correctamente.", "Técnicos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarTecnicos(txtBuscarTecnico.Text);
            }
            catch (SqlException ex)
            {
                MostrarError(ex.Number == 547
                    ? "No se puede eliminar este técnico porque tiene órdenes de servicio relacionadas."
                    : "No se pudo eliminar el técnico.", ex);
            }
            catch (Exception ex) { MostrarError("No se pudo eliminar el técnico.", ex); }
        }

        private bool ValidarFormulario(out Tecnico? tecnico)
        {
            string cedula = txtCedulaTecnico.Text.Trim();
            string telefono = txtTelefonoTecnico.Text.Trim();
            if (cedula.Length != 9 || !cedula.All(c => c >= '0' && c <= '9'))
                return Fallo("La cédula debe tener exactamente 9 dígitos.", out tecnico);
            if (string.IsNullOrWhiteSpace(txtNombreTecnico.Text))
                return Fallo("Escribe el nombre del técnico.", out tecnico);
            if (string.IsNullOrWhiteSpace(txtApellidosTecnico.Text))
                return Fallo("Escribe los apellidos del técnico.", out tecnico);
            if (txtNombreTecnico.Text.Trim().Length > 50 || txtApellidosTecnico.Text.Trim().Length > 80)
                return Fallo("El nombre admite hasta 50 caracteres y los apellidos hasta 80.", out tecnico);
            if (telefono.Length != 8 || !telefono.All(c => c >= '0' && c <= '9'))
                return Fallo("El teléfono debe tener exactamente 8 dígitos.", out tecnico);
            if (string.IsNullOrWhiteSpace(txtEspecialidad.Text))
                return Fallo("Escribe la especialidad del técnico.", out tecnico);
            if (txtEspecialidad.Text.Trim().Length > 60)
                return Fallo("La especialidad no puede tener más de 60 caracteres.", out tecnico);

            tecnico = new Tecnico
            {
                IdTecnico = idSeleccionado,
                Cedula = cedula,
                Nombre = txtNombreTecnico.Text.Trim(),
                Apellidos = txtApellidosTecnico.Text.Trim(),
                Telefono = telefono,
                Especialidad = txtEspecialidad.Text.Trim()
            };
            return true;
        }

        private static bool Fallo(string mensaje, out Tecnico? tecnico)
        {
            MessageBox.Show(mensaje, "Revisa los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tecnico = null;
            return false;
        }

        private void dgvTecnicos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvTecnicos.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["IdTecnico"].Value);
            txtCedulaTecnico.Text = Convert.ToString(fila.Cells["Cedula"].Value) ?? string.Empty;
            txtNombreTecnico.Text = Convert.ToString(fila.Cells["Nombre"].Value) ?? string.Empty;
            txtApellidosTecnico.Text = Convert.ToString(fila.Cells["Apellidos"].Value) ?? string.Empty;
            txtTelefonoTecnico.Text = Convert.ToString(fila.Cells["Telefono"].Value) ?? string.Empty;
            txtEspecialidad.Text = Convert.ToString(fila.Cells["Especialidad"].Value) ?? string.Empty;
        }

        private void LimpiarFormulario()
        {
            idSeleccionado = 0;
            txtCedulaTecnico.Clear();
            txtNombreTecnico.Clear();
            txtApellidosTecnico.Clear();
            txtTelefonoTecnico.Clear();
            txtEspecialidad.Clear();
            dgvTecnicos.ClearSelection();
            txtCedulaTecnico.Focus();
        }

        private static void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show($"{mensaje}\n\nDetalle: {ex.Message}", "SurDigital", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void label1_Click(object sender, EventArgs e) { }
    }
}


