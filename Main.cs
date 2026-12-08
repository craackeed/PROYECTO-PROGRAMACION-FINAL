namespace PROYECTO_PROGRAMACION_DSCV__1
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
            button1.Click += (_, _) => AbrirFormulario(new frmClientes());
            button2.Click += (_, _) => AbrirFormulario(new frmEquipos());
            button3.Click += (_, _) => AbrirFormulario(new frmTecnicos());
            button4.Click += (_, _) => AbrirFormulario(new frmOrdenes());
        }

        private void AbrirFormulario(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
    }
}
