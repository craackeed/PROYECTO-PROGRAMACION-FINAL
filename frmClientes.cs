using System.Data;
using Microsoft.Data.SqlClient;
using PROYECTO_PROGRAMACION_DSCV__1.Datos;
using PROYECTO_PROGRAMACION_DSCV__1.Entidades;

namespace PROYECTO_PROGRAMACION_DSCV__1
{
    public partial class frmClientes : Form
    {
        private readonly ClienteRepositorio clienteRepositorio = new();
        private readonly DataGridView dgvClientes = new();
        private int idClienteSeleccionado;

        public frmClientes()
        {
            InitializeComponent();
            PrepararTabla();
            btnguardar.Click += btnguardar_Click;
            btnmodificar.Click += btnmodificar_Click;
            btneliminar.Click += btneliminar_Click;
            btnbuscar.Click += btnbuscar_Click;
            button4.Text = "Limpiar";
            button4.Click += (_, _) => LimpiarFormulario();
            dgvClientes.CellClick += dgvClientes_CellClick;
            Load += (_, _) => CargarClientes();
        }

        private void PrepararTabla()
        {
            button1.Visible = false;
            button1.Enabled = false;
            dgvClientes.Location = button1.Location;
            dgvClientes.Size = button1.Size;
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.MultiSelect = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.RowHeadersVisible = false;
            Controls.Add(dgvClientes);
            dgvClientes.BringToFront();
        }

        private void CargarClientes(string busqueda = "")
        {
            try
            {
                dgvClientes.DataSource = clienteRepositorio.Listar(busqueda);
                if (dgvClientes.Columns["IdCliente"] is DataGridViewColumn columnaId)
                    columnaId.Visible = false;
                dgvClientes.ClearSelection();
                idClienteSeleccionado = 0;
            }
            catch (SqlException ex)
            {
                MostrarError("No se pudieron consultar los clientes. Revisa que SQL Server y la base de datos estén disponibles.", ex);
            }
            catch (Exception ex)
            {
                MostrarError("Ocurrió un problema al consultar los clientes.", ex);
            }
        }

        private void btnguardar_Click(object? sender, EventArgs e)
        {
            if (!ValidarFormulario(out Cliente? cliente)) return;

            try
            {
                clienteRepositorio.Guardar(cliente!);
                MessageBox.Show("Cliente guardado correctamente.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarClientes(txtbuscar.Text);
            }
            catch (SqlException ex)
            {
                MostrarError(ex.Number == 2627 || ex.Number == 2601
                    ? "Ya existe un cliente con esa cédula."
                    : "No se pudo guardar el cliente.", ex);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo guardar el cliente.", ex);
            }
        }

        private void btnmodificar_Click(object? sender, EventArgs e)
        {
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Selecciona primero un cliente de la tabla.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidarFormulario(out Cliente? cliente)) return;
            cliente!.IdCliente = idClienteSeleccionado;

            try
            {
                clienteRepositorio.Modificar(cliente);
                MessageBox.Show("Cliente actualizado correctamente.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarClientes(txtbuscar.Text);
            }
            catch (SqlException ex)
            {
                MostrarError(ex.Number == 2627 || ex.Number == 2601
                    ? "Ya existe otro cliente con esa cédula."
                    : "No se pudo modificar el cliente.", ex);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo modificar el cliente.", ex);
            }
        }

        private void btneliminar_Click(object? sender, EventArgs e)
        {
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Selecciona primero un cliente de la tabla.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar este cliente?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                clienteRepositorio.Eliminar(idClienteSeleccionado);
                MessageBox.Show("Cliente eliminado correctamente.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarClientes(txtbuscar.Text);
            }
            catch (SqlException ex)
            {
                MostrarError("No se pudo eliminar. Comprueba si el cliente tiene equipos registrados.", ex);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo eliminar el cliente.", ex);
            }
        }

        private void btnbuscar_Click(object? sender, EventArgs e)
        {
            CargarClientes(txtbuscar.Text);
        }

        private void dgvClientes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
            idClienteSeleccionado = Convert.ToInt32(fila.Cells["IdCliente"].Value);
            txtIdCliente.Text = Convert.ToString(fila.Cells["Cedula"].Value) ?? string.Empty;
            txtnombrecliente.Text = Convert.ToString(fila.Cells["Nombre"].Value) ?? string.Empty;
            txtApellidos.Text = Convert.ToString(fila.Cells["Apellidos"].Value) ?? string.Empty;
            txtnumerotel.Text = Convert.ToString(fila.Cells["Telefono"].Value) ?? string.Empty;
            txtcorreo.Text = Convert.ToString(fila.Cells["Correo"].Value) ?? string.Empty;
        }

        private bool ValidarFormulario(out Cliente? cliente)
        {
            string mensaje = ValidacionCliente.ValidarDatos(
                txtIdCliente.Text.Trim(), txtnombrecliente.Text.Trim(), txtApellidos.Text.Trim(),
                txtnumerotel.Text.Trim(), txtcorreo.Text.Trim());
            if (mensaje.Length > 0)
            {
                MessageBox.Show(mensaje, "Revisa los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cliente = null;
                return false;
            }

            cliente = new Cliente
            {
                IdCliente = idClienteSeleccionado,
                Cedula = txtIdCliente.Text.Trim(),
                Nombre = txtnombrecliente.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Telefono = txtnumerotel.Text.Trim(),
                Correo = string.IsNullOrWhiteSpace(txtcorreo.Text) ? null : txtcorreo.Text.Trim()
            };
            return true;
        }

        private void LimpiarFormulario()
        {
            idClienteSeleccionado = 0;
            txtIdCliente.Clear();
            txtnombrecliente.Clear();
            txtApellidos.Clear();
            txtnumerotel.Clear();
            txtcorreo.Clear();
            errprovider.Clear();
            lblerrortel.Text = string.Empty;
            dgvClientes.ClearSelection();
            txtIdCliente.Focus();
        }

        private static void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show($"{mensaje}\n\nDetalle: {ex.Message}", "SurDigital", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void txtnumerotel_Validating(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            string mensaje = ValidacionCliente.ValidarTelefono(txtnumerotel.Text);
            errprovider.SetError(txtnumerotel, mensaje);
            lblerrortel.Text = mensaje;
        }

        private void label7_Click(object? sender, EventArgs e) { }
        private void txtnumerotel_TextChanged(object? sender, EventArgs e) { }
    }
}


