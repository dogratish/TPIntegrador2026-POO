namespace Integrador2026
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            string rutaIcono = Path.Combine(AppContext.BaseDirectory, "Ico", "Pc.ico");
            if (File.Exists(rutaIcono))
            {
                Icon = new Icon(rutaIcono);
            }
            string rutaLogo = Path.Combine(AppContext.BaseDirectory, "Imagenes", "Producto_SinFoto.png");
            if (File.Exists(rutaLogo))
            {
                pbxLogo.Image = Image.FromFile(rutaLogo);
            }
        }

        // Fase 1: solo diseño. No se valida usuario/contraseña, solo se abre frmPrincipal.
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Presentacion frmPrincipal = new Presentacion();
            frmPrincipal.FormClosed += (s, args) => Close();
            Hide();
            frmPrincipal.Show();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
