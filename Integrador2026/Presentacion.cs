using System.Data;
using System.Globalization;
using Integrador2026.Datos;
using Integrador2026.Entidades;

namespace Integrador2026
{
    public partial class Presentacion : Form
    {
        private int idProductoSeleccionado = 0;
        private int idVendedorSeleccionado = 0; // ID del vendedor elegido en la grilla (0 = ninguno)

        public Presentacion()
        {
            InitializeComponent();
            CargarRecursos();
            ConfigurarControlesProducto();
            Load += Presentacion_Load;
            dgvProductos.CellClick += dgvProductos_CellClick;
            btnProdAgregar.Click += btnProdAgregar_Click;
            btnProdModificar.Click += btnProdModificar_Click;
            btnProdEliminar.Click += btnProdEliminar_Click;

            ConfigurarControlesVendedor();
        }

        // Largos máximos, solo números en el DNI y conexión de los botones de Vendedores
        private void ConfigurarControlesVendedor()
        {
            txtVenNombre.MaxLength = 100;
            txtVenApellido.MaxLength = 100;
            txtVenDni.MaxLength = 8;
            txtVenDni.KeyPress += SoloNumeros_KeyPress;

            dgvVendedores.CellClick += dgvVendedores_CellClick;
            btnVenBuscar.Click += btnVenBuscar_Click;
            btnVenVerTodos.Click += btnVenVerTodos_Click;
            btnVenAgregar.Click += btnVenAgregar_Click;
            btnVenModificar.Click += btnVenModificar_Click;
            btnVenEliminar.Click += btnVenEliminar_Click;
            btnVenLimpiar.Click += btnVenLimpiar_Click;
        }

        private void ConfigurarControlesProducto()
        {
            txtProdNombre.MaxLength = 60;
            txtProdDescripcion.MaxLength = 150;
            txtProdProveedor.MaxLength = 100;

            txtProdPrecioCosto.TextChanged += CalcularPrecios;
            txtProdMargen.TextChanged += CalcularPrecios;
            txtProdIva.TextChanged += CalcularPrecios;
        }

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
                return new Bitmap(original);
            }
        }

        private void Presentacion_Load(object sender, EventArgs e)
        {
            CargarGrillaProductos();
            CargarGrillaVendedores();
        }

        private void CargarGrillaProductos()
        {
            try
            {
                Dal objDal = new Dal();
                DataSet objDs = objDal.BuscarProductos();
                dgvProductos.DataSource = objDs.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            MostrarProducto(dgvProductos.Rows[e.RowIndex]);
        }

        private void MostrarProducto(DataGridViewRow fila)
        {
            try
            {
                idProductoSeleccionado = Convert.ToInt32(fila.Cells["ID_PRODUCTO"].Value);

                Producto prod = new Producto(
                    Convert.ToString(fila.Cells["NOMBRE"].Value),
                    Convert.ToString(fila.Cells["DESCRIPCION"].Value),
                    Convert.ToDecimal(fila.Cells["PRECIOCOSTO"].Value),
                    Convert.ToDouble(fila.Cells["MARGEN"].Value),
                    Convert.ToDouble(fila.Cells["IVA"].Value),
                    Convert.ToString(fila.Cells["PROVEEDOR"].Value),
                    Convert.ToString(fila.Cells["CATEGORIA"].Value),
                    Convert.ToString(fila.Cells["SUBCATEGORIA"].Value));

                txtProdNombre.Text = prod.Nombre;
                txtProdDescripcion.Text = prod.Descripcion;
                txtProdPrecioCosto.Text = prod.PrecioCosto.ToString("F2");
                txtProdMargen.Text = prod.Margen.ToString("F2");
                txtProdIva.Text = prod.IVA.ToString("F0");
                txtProdPrecioBruto.Text = prod.PrecioBruto.ToString("F2");
                txtProdPrecioVenta.Text = prod.PrecioVenta.ToString("F2");
                txtProdProveedor.Text = prod.Proveedor;
                cmbProdCategoria.Text = prod.Categoria;
                cmbProdSubcategoria.Text = prod.SubCategoria;

                MostrarImagenProducto(prod.Nombre);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo mostrar el producto. " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarImagenProducto(string nombre)
        {
            string archivo = null;
            string n = nombre.ToUpper();

            if (n.Contains("MONITOR")) archivo = "monitor.png";
            else if (n.Contains("IMPRESORA")) archivo = "Print_256x256.png";
            else if (n.Contains("ESC") && n.Contains("NER")) archivo = "Print_256x256.png"; 
            else if (n.Contains("MARA")) archivo = "camara.png";
            else if (n.Contains("DISCO")) archivo = "disco.png";
            else if (n.Contains("MEMORIA")) archivo = "memoria.png";
            else if (n.Contains("PLACA")) archivo = "placa_video.png";

            Image img = null;
            if (archivo != null)
            {
                img = CargarImagen("Imagenes", archivo);
            }
            if (img == null)
            {
                img = CargarImagen("Imagenes", "Producto_SinFoto.png");
            }
            pbxFotoproducto.Image = img;
        }

        private void btnProdBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtProdBuscar.Text.Trim();
            if (texto == string.Empty)
            {
                MessageBox.Show("Escriba un texto para buscar (nombre o descripción).", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProdBuscar.Focus();
                return;
            }

            try
            {
                Dal objDal = new Dal();
                DataSet objDs = objDal.BuscarProductosPorTexto(texto);

                if (objDs.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron productos con ese dato.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                dgvProductos.DataSource = objDs.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProdVerTodos_Click(object sender, EventArgs e)
        {
            txtProdBuscar.Clear();
            CargarGrillaProductos();
        }

        private void btnProdLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarControlesProducto();
        }

        private void LimpiarControlesProducto()
        {
            txtProdNombre.Clear();
            txtProdDescripcion.Clear();
            txtProdPrecioCosto.Clear();
            txtProdMargen.Clear();
            txtProdIva.Clear();
            txtProdPrecioBruto.Clear();
            txtProdPrecioVenta.Clear();
            txtProdProveedor.Clear();
            cmbProdCategoria.SelectedIndex = -1;
            cmbProdSubcategoria.SelectedIndex = -1;
            idProductoSeleccionado = 0;
            pbxFotoproducto.Image = CargarImagen("Imagenes", "Producto_SinFoto.png");
            dgvProductos.ClearSelection();
            txtProdNombre.Focus();
        }

        private void btnProdAgregar_Click(object sender, EventArgs e)
        {
            Producto prod;
            if (!LeerProductoDelFormulario(out prod))
            {
                return;
            }

            try
            {
                Dal objDal = new Dal();

                if (objDal.ExisteProducto(prod.Nombre, prod.Descripcion))
                {
                    MessageBox.Show("Ya existe un producto con ese nombre y esa descripción.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtProdNombre.Focus();
                    return;
                }

                objDal.AgregarProducto(prod);

                MessageBox.Show("El producto se agregó correctamente.", "Producto agregado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarControlesProducto();
                txtProdBuscar.Clear();
                CargarGrillaProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool LeerProductoDelFormulario(out Producto prod)
        {
            prod = null;
            string ejemplo = (1500.5m).ToString("F2");

            string nombre = txtProdNombre.Text.Trim();
            string descripcion = txtProdDescripcion.Text.Trim();
            string proveedor = txtProdProveedor.Text.Trim();

            if (nombre == string.Empty)
            {
                Aviso("Ingrese el nombre del producto.", txtProdNombre);
                return false;
            }
            if (descripcion == string.Empty)
            {
                Aviso("Ingrese la descripción del producto.", txtProdDescripcion);
                return false;
            }
            if (proveedor == string.Empty)
            {
                Aviso("Ingrese el proveedor.", txtProdProveedor);
                return false;
            }
            if (cmbProdCategoria.SelectedIndex < 0)
            {
                Aviso("Seleccione una categoría.", cmbProdCategoria);
                return false;
            }
            if (cmbProdSubcategoria.SelectedIndex < 0)
            {
                Aviso("Seleccione una subcategoría.", cmbProdSubcategoria);
                return false;
            }

            decimal costo;
            if (!LeerDecimal(txtProdPrecioCosto.Text, out costo) || costo <= 0)
            {
                Aviso("El precio de costo debe ser un número mayor a cero (ej.: " + ejemplo + ").", txtProdPrecioCosto);
                return false;
            }

            decimal margen;
            if (!LeerDecimal(txtProdMargen.Text, out margen))
            {
                Aviso("El margen debe ser un monto en pesos, sin signo (ej.: " + ejemplo + ").", txtProdMargen);
                return false;
            }

            int iva;
            if (!LeerEntero(txtProdIva.Text, out iva))
            {
                Aviso("El IVA debe ser un monto en pesos entero, sin decimales (ej.: 4410).", txtProdIva);
                return false;
            }

            prod = new Producto(nombre, descripcion, costo, (double)margen, iva, proveedor,
                cmbProdCategoria.Text, cmbProdSubcategoria.Text);
            return true;
        }

        private void Aviso(string mensaje, Control control)
        {
            MessageBox.Show(mensaje, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        private static bool LeerDecimal(string texto, out decimal valor)
        {
            return decimal.TryParse(texto.Trim(), NumberStyles.AllowDecimalPoint,
                CultureInfo.CurrentCulture, out valor);
        }

        private static bool LeerEntero(string texto, out int valor)
        {
            return int.TryParse(texto.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out valor);
        }

        private void CalcularPrecios(object sender, EventArgs e)
        {
            decimal costo, margen;
            int iva;

            if (LeerDecimal(txtProdPrecioCosto.Text, out costo) &&
                LeerDecimal(txtProdMargen.Text, out margen) &&
                LeerEntero(txtProdIva.Text, out iva))
            {
                Producto calculo = new Producto("", "", costo, (double)margen, iva, "", "", "");
                txtProdPrecioBruto.Text = calculo.PrecioBruto.ToString("F2");
                txtProdPrecioVenta.Text = calculo.PrecioVenta.ToString("F2");
            }
            else
            {
                txtProdPrecioBruto.Clear();
                txtProdPrecioVenta.Clear();
            }
        }

        // =====================  VENDEDORES  =====================

        private void CargarGrillaVendedores()
        {
            try
            {
                Dal objDal = new Dal();
                DataSet objDs = objDal.BuscarVendedores();
                dgvVendedores.DataSource = objDs.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Al hacer clic en una fila de la grilla, se muestran sus datos en los controles
        private void dgvVendedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return; // clic en el encabezado
            }
            MostrarVendedor(dgvVendedores.Rows[e.RowIndex]);
        }

        private void MostrarVendedor(DataGridViewRow fila)
        {
            try
            {
                idVendedorSeleccionado = Convert.ToInt32(fila.Cells["ID_VENDEDOR"].Value);

                // se arma un objeto Vendedor con los datos de la fila
                Vendedor vend = new Vendedor(
                    Convert.ToString(fila.Cells["NOMBRE"].Value),
                    Convert.ToString(fila.Cells["APELLIDO"].Value),
                    Convert.ToString(fila.Cells["DNI"].Value),
                    Convert.ToString(fila.Cells["CUIT"].Value));

                txtVenNombre.Text = vend.Nombre;
                txtVenApellido.Text = vend.Apellido;
                txtVenDni.Text = vend.DNI;
                mtxVenCuit.Text = vend.CUIT;

                MostrarImagenVendedor(vend.CUIT);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo mostrar el vendedor. " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // La foto del vendedor se llama como su CUIT (ej.: 20-43258441-5.jpg), si no está usa la genérica
        private void MostrarImagenVendedor(string cuit)
        {
            Image img = CargarImagen("Imagenes", cuit + ".jpg");
            if (img == null)
            {
                img = CargarImagen("Imagenes", "Vendedor_SinFoto.png");
            }
            pbxVendedor.Image = img;
        }

        private void btnVenBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtVenBuscar.Text.Trim();
            if (texto == string.Empty)
            {
                Aviso("Escriba un texto para buscar (nombre, apellido, DNI o CUIT).", txtVenBuscar);
                return;
            }

            try
            {
                Dal objDal = new Dal();
                DataSet objDs = objDal.BuscarVendedoresPorTexto(texto);

                if (objDs.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("No se encontraron vendedores con ese dato.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return; // la grilla queda como estaba
                }
                dgvVendedores.DataSource = objDs.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVenVerTodos_Click(object sender, EventArgs e)
        {
            txtVenBuscar.Clear();
            CargarGrillaVendedores();
        }

        private void btnVenLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarControlesVendedor();
        }

        private void LimpiarControlesVendedor()
        {
            txtVenNombre.Clear();
            txtVenApellido.Clear();
            txtVenDni.Clear();
            mtxVenCuit.Clear();
            idVendedorSeleccionado = 0;
            pbxVendedor.Image = CargarImagen("Imagenes", "Vendedor_SinFoto.png");
            dgvVendedores.ClearSelection();
            txtVenNombre.Focus();
        }
        private void btnVenAgregar_Click(object sender, EventArgs e)
        {
            Vendedor vend;
            if (!LeerVendedorDelFormulario(out vend))
            {
                return; // ya se mostró el mensaje con el problema
            }

            try
            {
                Dal objDal = new Dal();

                if (objDal.ExisteVendedor(vend.DNI, vend.CUIT, 0))
                {
                    MessageBox.Show("Ya existe un vendedor con ese DNI o ese CUIT.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtVenDni.Focus();
                    return;
                }

                objDal.AgregarVendedor(vend);

                MessageBox.Show("El vendedor se agregó correctamente.", "Vendedor agregado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarControlesVendedor();
                txtVenBuscar.Clear();
                CargarGrillaVendedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnVenModificar_Click(object sender, EventArgs e)
        {
            if (idVendedorSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un vendedor de la grilla para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Vendedor vend;
            if (!LeerVendedorDelFormulario(out vend))
            {
                return;
            }

            try
            {
                Dal objDal = new Dal();

                // se excluye al propio vendedor para que no choque consigo mismo
                if (objDal.ExisteVendedor(vend.DNI, vend.CUIT, idVendedorSeleccionado))
                {
                    MessageBox.Show("Ya existe otro vendedor con ese DNI o ese CUIT.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtVenDni.Focus();
                    return;
                }

                objDal.ModificarVendedor(vend, idVendedorSeleccionado);

                MessageBox.Show("El vendedor se modificó correctamente.", "Vendedor modificado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarControlesVendedor();
                txtVenBuscar.Clear();
                CargarGrillaVendedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnVenEliminar_Click(object sender, EventArgs e)
        {
            if (idVendedorSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un vendedor de la grilla para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Está seguro de que desea eliminar este vendedor?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    Dal objDal = new Dal();
                    objDal.EliminarVendedor(idVendedorSeleccionado);

                    MessageBox.Show("El vendedor fue eliminado.", "Vendedor eliminado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarControlesVendedor();
                    txtVenBuscar.Clear();
                    CargarGrillaVendedores();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Valida lo que se escribió y arma el objeto Vendedor.
        // Devuelve false (y avisa qué está mal) si algún dato no es válido.
        private bool LeerVendedorDelFormulario(out Vendedor vend)
        {
            vend = null;

            string nombre = txtVenNombre.Text.Trim();
            string apellido = txtVenApellido.Text.Trim();
            string dni = txtVenDni.Text.Trim();
            string cuit = mtxVenCuit.Text.Trim();

            if (nombre == string.Empty)
            {
                Aviso("Ingrese el nombre del vendedor.", txtVenNombre);
                return false;
            }
            if (apellido == string.Empty)
            {
                Aviso("Ingrese el apellido del vendedor.", txtVenApellido);
                return false;
            }
            if (dni.Length < 7 || dni.Length > 8)
            {
                Aviso("El DNI debe tener 7 u 8 dígitos.", txtVenDni);
                return false;
            }
            // el CUIT tiene que estar completo: 2 dígitos, guion, 8 dígitos, guion, 1 dígito
            if (!System.Text.RegularExpressions.Regex.IsMatch(cuit, @"^\d{2}-\d{8}-\d$"))
            {
                Aviso("Complete el CUIT (formato 00-00000000-0).", mtxVenCuit);
                return false;
            }
            // el DNI (con ceros a la izquierda si tiene 7 dígitos) va en el medio del CUIT
            if (cuit.Substring(3, 8) != dni.PadLeft(8, '0'))
            {
                Aviso("El CUIT debe contener el DNI en el medio (ej.: DNI 43258441 → 20-43258441-5).", mtxVenCuit);
                return false;
            }

            vend = new Vendedor(nombre, apellido, dni, cuit);
            return true;
        }

        // Deja escribir solo números (y teclas de control como borrar)
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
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

        private void btnProdModificar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto de la grilla para modificar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Producto prod;
            if (!LeerProductoDelFormulario(out prod))
            {
                return;
            }

            try
            {
                Dal objDal = new Dal();
                objDal.ModificarProducto(prod, idProductoSeleccionado);

                MessageBox.Show("El producto se modificó correctamente.", "Producto modificado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarControlesProducto();
                txtProdBuscar.Clear();
                CargarGrillaProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProdEliminar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto de la grilla para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Está seguro de que desea eliminar este producto?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    Dal objDal = new Dal();
                    objDal.EliminarProducto(idProductoSeleccionado);

                    MessageBox.Show("El producto fue eliminado.", "Producto eliminado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarControlesProducto();
                    txtProdBuscar.Clear();
                    CargarGrillaProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}