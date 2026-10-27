namespace Integrador2026
{
    public partial class Presentacion : Form
    {
        public Presentacion()
        {
            InitializeComponent();
            CargarRecursos();
        }

        // Carga íconos e imágenes desde las carpetas Ico e Imagenes (se copian junto al .exe)
        private void CargarRecursos()
        {
            string[] iconos = { "Vendedores", "Clientes", "Empresas", "Productos" };
            foreach (string nombre in iconos)
            {
                Image img = CargarImagen("Ico", nombre + ".png");
                if (img != null)
                {
                    imageList1.Images.Add(nombre, img);
                }
            }

            // Se reasigna la clave para que las solapas muestren su ícono
            tcbProducto.ImageKey = "Productos";
            tbcVendedor.ImageKey = "Vendedores";
            tbcClienteIndividuo.ImageKey = "Clientes";
            tbcClienteEmpresa.ImageKey = "Empresas";

            pbxFotoproducto.Image = CargarImagen("Imagenes", "Producto_SinFoto.png");
            pbxVendedor.Image = CargarImagen("Imagenes", "Vendedor_SinFoto.png");

            string rutaIcono = Path.Combine(AppContext.BaseDirectory, "Ico", "Pc.ico");
            if (File.Exists(rutaIcono))
            {
                Icon = new Icon(rutaIcono);
            }
        }

        private static Image CargarImagen(string carpeta, string archivo)
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, carpeta, archivo);
            if (!File.Exists(ruta))
            {
                return null;
            }
            using (Bitmap original = new Bitmap(ruta))
            {
                return new Bitmap(original); // copia, para no dejar el archivo bloqueado
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void pbxFotoproducto_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtProdProveedor_TextChanged(object sender, EventArgs e)
        {

        }

        private void mtxVenCuit_Enter(object sender, EventArgs e)
        {
            BeginInvoke(new Action(() => mtxVenCuit.Select(0, 0)));
        }
    }
}
