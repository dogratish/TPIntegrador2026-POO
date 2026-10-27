namespace Integrador2026
{
    partial class Presentacion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Presentacion));
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            tbcClienteEmpresa = new TabPage();
            lblEmpresasEnDesarrollo = new Label();
            tbcClienteIndividuo = new TabPage();
            lblClientesEnDesarrollo = new Label();
            tbcVendedor = new TabPage();
            groupBox3 = new GroupBox();
            lblVenNombre = new Label();
            txtVenNombre = new TextBox();
            txtVenApellido = new TextBox();
            txtVenDni = new TextBox();
            lblVenApellido = new Label();
            lblVenDni = new Label();
            lblVenCuit = new Label();
            mtxVenCuit = new MaskedTextBox();
            pbxVendedor = new PictureBox();
            tcbProducto = new TabPage();
            groupBox2 = new GroupBox();
            lblProdPrecioCosto = new Label();
            txtProdPrecioCosto = new TextBox();
            txtProdMargen = new TextBox();
            txtProdIva = new TextBox();
            txtProdPrecioBruto = new TextBox();
            txtProdPrecioVenta = new TextBox();
            lblProdMargen = new Label();
            lblProdIva = new Label();
            lblProdPrecioBruto = new Label();
            lblProdPrecioVenta = new Label();
            groupBox1 = new GroupBox();
            lblProdNombre = new Label();
            txtProdNombre = new TextBox();
            lblProdDescripcion = new Label();
            txtProdDescripcion = new TextBox();
            lblProdProveedor = new Label();
            txtProdProveedor = new TextBox();
            lblProdCategoria = new Label();
            cmbProdCategoria = new ComboBox();
            lblProdSubcategoria = new Label();
            cmbProdSubcategoria = new ComboBox();
            pbxFotoproducto = new PictureBox();
            tbcPrincipal = new TabControl();
            menuStrip1.SuspendLayout();
            tbcClienteEmpresa.SuspendLayout();
            tbcClienteIndividuo.SuspendLayout();
            tbcVendedor.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxVendedor).BeginInit();
            tcbProducto.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxFotoproducto).BeginInit();
            tbcPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.MidnightBlue;
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(960, 24);
            menuStrip1.TabIndex = 0;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.BackColor = Color.MidnightBlue;
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem2 });
            toolStripMenuItem1.ForeColor = Color.White;
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(60, 20);
            toolStripMenuItem1.Text = "Archivo";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.ShortcutKeys = Keys.Alt | Keys.F4;
            toolStripMenuItem2.Size = new Size(138, 22);
            toolStripMenuItem2.Text = "Salir";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(32, 32);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // tbcClienteEmpresa
            // 
            tbcClienteEmpresa.BackColor = Color.WhiteSmoke;
            tbcClienteEmpresa.Controls.Add(lblEmpresasEnDesarrollo);
            tbcClienteEmpresa.Font = new Font("Microsoft Sans Serif", 10F);
            tbcClienteEmpresa.ImageKey = "Empresas";
            tbcClienteEmpresa.Location = new Point(4, 42);
            tbcClienteEmpresa.Name = "tbcClienteEmpresa";
            tbcClienteEmpresa.Size = new Size(952, 342);
            tbcClienteEmpresa.TabIndex = 3;
            tbcClienteEmpresa.Text = "Empresas";
            // 
            // lblEmpresasEnDesarrollo
            // 
            lblEmpresasEnDesarrollo.AutoSize = true;
            lblEmpresasEnDesarrollo.Font = new Font("Segoe UI", 20F);
            lblEmpresasEnDesarrollo.ForeColor = Color.Gray;
            lblEmpresasEnDesarrollo.Location = new Point(309, 153);
            lblEmpresasEnDesarrollo.Name = "lblEmpresasEnDesarrollo";
            lblEmpresasEnDesarrollo.Size = new Size(334, 37);
            lblEmpresasEnDesarrollo.TabIndex = 1;
            lblEmpresasEnDesarrollo.Text = "SECCIÓN EN DESARROLLO";
            // 
            // tbcClienteIndividuo
            // 
            tbcClienteIndividuo.BackColor = Color.WhiteSmoke;
            tbcClienteIndividuo.Controls.Add(lblClientesEnDesarrollo);
            tbcClienteIndividuo.Font = new Font("Microsoft Sans Serif", 10F);
            tbcClienteIndividuo.ImageKey = "Clientes";
            tbcClienteIndividuo.Location = new Point(4, 42);
            tbcClienteIndividuo.Name = "tbcClienteIndividuo";
            tbcClienteIndividuo.Size = new Size(952, 342);
            tbcClienteIndividuo.TabIndex = 2;
            tbcClienteIndividuo.Text = "Clientes";
            // 
            // lblClientesEnDesarrollo
            // 
            lblClientesEnDesarrollo.AutoSize = true;
            lblClientesEnDesarrollo.Font = new Font("Segoe UI", 20F);
            lblClientesEnDesarrollo.ForeColor = Color.Gray;
            lblClientesEnDesarrollo.Location = new Point(309, 153);
            lblClientesEnDesarrollo.Name = "lblClientesEnDesarrollo";
            lblClientesEnDesarrollo.Size = new Size(334, 37);
            lblClientesEnDesarrollo.TabIndex = 0;
            lblClientesEnDesarrollo.Text = "SECCIÓN EN DESARROLLO";
            lblClientesEnDesarrollo.TextAlign = ContentAlignment.MiddleCenter;
            lblClientesEnDesarrollo.Click += label1_Click;
            // 
            // tbcVendedor
            // 
            tbcVendedor.BackColor = Color.WhiteSmoke;
            tbcVendedor.Controls.Add(groupBox3);
            tbcVendedor.Controls.Add(pbxVendedor);
            tbcVendedor.Font = new Font("Microsoft Sans Serif", 10F);
            tbcVendedor.ImageKey = "Vendedores";
            tbcVendedor.Location = new Point(4, 42);
            tbcVendedor.Name = "tbcVendedor";
            tbcVendedor.Size = new Size(952, 342);
            tbcVendedor.TabIndex = 1;
            tbcVendedor.Text = "Vendedores";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblVenNombre);
            groupBox3.Controls.Add(txtVenNombre);
            groupBox3.Controls.Add(txtVenApellido);
            groupBox3.Controls.Add(txtVenDni);
            groupBox3.Controls.Add(lblVenApellido);
            groupBox3.Controls.Add(lblVenDni);
            groupBox3.Controls.Add(lblVenCuit);
            groupBox3.Controls.Add(mtxVenCuit);
            groupBox3.ForeColor = Color.MidnightBlue;
            groupBox3.Location = new Point(339, 21);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(532, 255);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            groupBox3.Text = "Datos del vendedor";
            // 
            // lblVenNombre
            // 
            lblVenNombre.AutoSize = true;
            lblVenNombre.Location = new Point(77, 58);
            lblVenNombre.Name = "lblVenNombre";
            lblVenNombre.Size = new Size(62, 17);
            lblVenNombre.TabIndex = 9;
            lblVenNombre.Text = "Nombre:";
            // 
            // txtVenNombre
            // 
            txtVenNombre.Location = new Point(209, 55);
            txtVenNombre.Name = "txtVenNombre";
            txtVenNombre.Size = new Size(260, 23);
            txtVenNombre.TabIndex = 10;
            // 
            // txtVenApellido
            // 
            txtVenApellido.Location = new Point(209, 100);
            txtVenApellido.Name = "txtVenApellido";
            txtVenApellido.Size = new Size(260, 23);
            txtVenApellido.TabIndex = 12;
            // 
            // txtVenDni
            // 
            txtVenDni.Location = new Point(209, 146);
            txtVenDni.Name = "txtVenDni";
            txtVenDni.Size = new Size(130, 23);
            txtVenDni.TabIndex = 14;
            // 
            // lblVenApellido
            // 
            lblVenApellido.AutoSize = true;
            lblVenApellido.Location = new Point(77, 104);
            lblVenApellido.Name = "lblVenApellido";
            lblVenApellido.Size = new Size(62, 17);
            lblVenApellido.TabIndex = 11;
            lblVenApellido.Text = "Apellido:";
            // 
            // lblVenDni
            // 
            lblVenDni.AutoSize = true;
            lblVenDni.Location = new Point(77, 149);
            lblVenDni.Name = "lblVenDni";
            lblVenDni.Size = new Size(35, 17);
            lblVenDni.TabIndex = 13;
            lblVenDni.Text = "DNI:";
            // 
            // lblVenCuit
            // 
            lblVenCuit.AutoSize = true;
            lblVenCuit.Location = new Point(77, 194);
            lblVenCuit.Name = "lblVenCuit";
            lblVenCuit.Size = new Size(43, 17);
            lblVenCuit.TabIndex = 15;
            lblVenCuit.Text = "CUIT:";
            // 
            // mtxVenCuit
            // 
            mtxVenCuit.Location = new Point(209, 191);
            mtxVenCuit.Mask = "99-99999999-9";
            mtxVenCuit.Name = "mtxVenCuit";
            mtxVenCuit.Size = new Size(130, 23);
            mtxVenCuit.TabIndex = 16;
            mtxVenCuit.Enter += mtxVenCuit_Enter;
            // 
            // pbxVendedor
            // 
            pbxVendedor.BorderStyle = BorderStyle.FixedSingle;
            pbxVendedor.Image = (Image)resources.GetObject("pbxVendedor.Image");
            pbxVendedor.Location = new Point(24, 21);
            pbxVendedor.Name = "pbxVendedor";
            pbxVendedor.Size = new Size(205, 242);
            pbxVendedor.SizeMode = PictureBoxSizeMode.Zoom;
            pbxVendedor.TabIndex = 0;
            pbxVendedor.TabStop = false;
            // 
            // tcbProducto
            // 
            tcbProducto.BackColor = Color.WhiteSmoke;
            tcbProducto.Controls.Add(groupBox2);
            tcbProducto.Controls.Add(groupBox1);
            tcbProducto.Controls.Add(pbxFotoproducto);
            tcbProducto.Font = new Font("Microsoft Sans Serif", 10F);
            tcbProducto.ImageKey = "Productos";
            tcbProducto.Location = new Point(4, 42);
            tcbProducto.Name = "tcbProducto";
            tcbProducto.Size = new Size(952, 342);
            tcbProducto.TabIndex = 0;
            tcbProducto.Text = "Productos";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblProdPrecioCosto);
            groupBox2.Controls.Add(txtProdPrecioCosto);
            groupBox2.Controls.Add(txtProdMargen);
            groupBox2.Controls.Add(txtProdIva);
            groupBox2.Controls.Add(txtProdPrecioBruto);
            groupBox2.Controls.Add(txtProdPrecioVenta);
            groupBox2.Controls.Add(lblProdMargen);
            groupBox2.Controls.Add(lblProdIva);
            groupBox2.Controls.Add(lblProdPrecioBruto);
            groupBox2.Controls.Add(lblProdPrecioVenta);
            groupBox2.ForeColor = Color.MidnightBlue;
            groupBox2.Location = new Point(354, 36);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(266, 234);
            groupBox2.TabIndex = 22;
            groupBox2.TabStop = false;
            groupBox2.Text = "Precios";
            // 
            // lblProdPrecioCosto
            // 
            lblProdPrecioCosto.AutoSize = true;
            lblProdPrecioCosto.Location = new Point(21, 25);
            lblProdPrecioCosto.Name = "lblProdPrecioCosto";
            lblProdPrecioCosto.Size = new Size(90, 17);
            lblProdPrecioCosto.TabIndex = 15;
            lblProdPrecioCosto.Text = "Precio costo:";
            // 
            // txtProdPrecioCosto
            // 
            txtProdPrecioCosto.Location = new Point(125, 21);
            txtProdPrecioCosto.Name = "txtProdPrecioCosto";
            txtProdPrecioCosto.Size = new Size(115, 23);
            txtProdPrecioCosto.TabIndex = 16;
            // 
            // txtProdMargen
            // 
            txtProdMargen.Location = new Point(125, 61);
            txtProdMargen.Name = "txtProdMargen";
            txtProdMargen.Size = new Size(115, 23);
            txtProdMargen.TabIndex = 18;
            // 
            // txtProdIva
            // 
            txtProdIva.Location = new Point(125, 101);
            txtProdIva.Name = "txtProdIva";
            txtProdIva.Size = new Size(115, 23);
            txtProdIva.TabIndex = 20;
            // 
            // txtProdPrecioBruto
            // 
            txtProdPrecioBruto.BackColor = Color.Gainsboro;
            txtProdPrecioBruto.Location = new Point(125, 141);
            txtProdPrecioBruto.Name = "txtProdPrecioBruto";
            txtProdPrecioBruto.ReadOnly = true;
            txtProdPrecioBruto.Size = new Size(115, 23);
            txtProdPrecioBruto.TabIndex = 22;
            // 
            // txtProdPrecioVenta
            // 
            txtProdPrecioVenta.BackColor = Color.Gainsboro;
            txtProdPrecioVenta.Location = new Point(125, 181);
            txtProdPrecioVenta.Name = "txtProdPrecioVenta";
            txtProdPrecioVenta.ReadOnly = true;
            txtProdPrecioVenta.Size = new Size(115, 23);
            txtProdPrecioVenta.TabIndex = 24;
            // 
            // lblProdMargen
            // 
            lblProdMargen.AutoSize = true;
            lblProdMargen.Location = new Point(21, 65);
            lblProdMargen.Name = "lblProdMargen";
            lblProdMargen.Size = new Size(60, 17);
            lblProdMargen.TabIndex = 17;
            lblProdMargen.Text = "Margen:";
            // 
            // lblProdIva
            // 
            lblProdIva.AutoSize = true;
            lblProdIva.Location = new Point(21, 105);
            lblProdIva.Name = "lblProdIva";
            lblProdIva.Size = new Size(33, 17);
            lblProdIva.TabIndex = 19;
            lblProdIva.Text = "IVA:";
            // 
            // lblProdPrecioBruto
            // 
            lblProdPrecioBruto.AutoSize = true;
            lblProdPrecioBruto.Location = new Point(21, 145);
            lblProdPrecioBruto.Name = "lblProdPrecioBruto";
            lblProdPrecioBruto.Size = new Size(89, 17);
            lblProdPrecioBruto.TabIndex = 21;
            lblProdPrecioBruto.Text = "Precio bruto:";
            // 
            // lblProdPrecioVenta
            // 
            lblProdPrecioVenta.AutoSize = true;
            lblProdPrecioVenta.Location = new Point(21, 185);
            lblProdPrecioVenta.Name = "lblProdPrecioVenta";
            lblProdPrecioVenta.Size = new Size(91, 17);
            lblProdPrecioVenta.TabIndex = 23;
            lblProdPrecioVenta.Text = "Precio venta:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblProdNombre);
            groupBox1.Controls.Add(txtProdNombre);
            groupBox1.Controls.Add(lblProdDescripcion);
            groupBox1.Controls.Add(txtProdDescripcion);
            groupBox1.Controls.Add(lblProdProveedor);
            groupBox1.Controls.Add(txtProdProveedor);
            groupBox1.Controls.Add(lblProdCategoria);
            groupBox1.Controls.Add(cmbProdCategoria);
            groupBox1.Controls.Add(lblProdSubcategoria);
            groupBox1.Controls.Add(cmbProdSubcategoria);
            groupBox1.ForeColor = Color.MidnightBlue;
            groupBox1.Location = new Point(8, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(266, 234);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del producto";
            // 
            // lblProdNombre
            // 
            lblProdNombre.AutoSize = true;
            lblProdNombre.Location = new Point(18, 27);
            lblProdNombre.Name = "lblProdNombre";
            lblProdNombre.Size = new Size(62, 17);
            lblProdNombre.TabIndex = 21;
            lblProdNombre.Text = "Nombre:";
            // 
            // txtProdNombre
            // 
            txtProdNombre.Location = new Point(122, 25);
            txtProdNombre.Name = "txtProdNombre";
            txtProdNombre.Size = new Size(117, 23);
            txtProdNombre.TabIndex = 22;
            // 
            // lblProdDescripcion
            // 
            lblProdDescripcion.AutoSize = true;
            lblProdDescripcion.Location = new Point(18, 67);
            lblProdDescripcion.Name = "lblProdDescripcion";
            lblProdDescripcion.Size = new Size(86, 17);
            lblProdDescripcion.TabIndex = 23;
            lblProdDescripcion.Text = "Descripción:";
            // 
            // txtProdDescripcion
            // 
            txtProdDescripcion.Location = new Point(122, 65);
            txtProdDescripcion.Name = "txtProdDescripcion";
            txtProdDescripcion.Size = new Size(117, 23);
            txtProdDescripcion.TabIndex = 24;
            // 
            // lblProdProveedor
            // 
            lblProdProveedor.AutoSize = true;
            lblProdProveedor.Location = new Point(18, 107);
            lblProdProveedor.Name = "lblProdProveedor";
            lblProdProveedor.Size = new Size(78, 17);
            lblProdProveedor.TabIndex = 25;
            lblProdProveedor.Text = "Proveedor:";
            // 
            // txtProdProveedor
            // 
            txtProdProveedor.Location = new Point(122, 105);
            txtProdProveedor.Name = "txtProdProveedor";
            txtProdProveedor.Size = new Size(117, 23);
            txtProdProveedor.TabIndex = 26;
            // 
            // lblProdCategoria
            // 
            lblProdCategoria.AutoSize = true;
            lblProdCategoria.Location = new Point(18, 148);
            lblProdCategoria.Name = "lblProdCategoria";
            lblProdCategoria.Size = new Size(73, 17);
            lblProdCategoria.TabIndex = 27;
            lblProdCategoria.Text = "Categoría:";
            // 
            // cmbProdCategoria
            // 
            cmbProdCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProdCategoria.Items.AddRange(new object[] { "CATEGORIA A", "CATEGORIA B", "CATEGORIA C" });
            cmbProdCategoria.Location = new Point(122, 145);
            cmbProdCategoria.Name = "cmbProdCategoria";
            cmbProdCategoria.Size = new Size(117, 24);
            cmbProdCategoria.TabIndex = 28;
            // 
            // lblProdSubcategoria
            // 
            lblProdSubcategoria.AutoSize = true;
            lblProdSubcategoria.Location = new Point(18, 189);
            lblProdSubcategoria.Name = "lblProdSubcategoria";
            lblProdSubcategoria.Size = new Size(96, 17);
            lblProdSubcategoria.TabIndex = 29;
            lblProdSubcategoria.Text = "Subcategoría:";
            // 
            // cmbProdSubcategoria
            // 
            cmbProdSubcategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProdSubcategoria.Items.AddRange(new object[] { "SUBCATEGORIA A.A", "SUBCATEGORIA A.B", "SUBCATEGORIA A.C", "SUBCATEGORIA B.B", "SUBCATEGORIA B.C", "SUBCATEGORIA C.C" });
            cmbProdSubcategoria.Location = new Point(122, 186);
            cmbProdSubcategoria.Name = "cmbProdSubcategoria";
            cmbProdSubcategoria.Size = new Size(117, 24);
            cmbProdSubcategoria.TabIndex = 30;
            // 
            // pbxFotoproducto
            // 
            pbxFotoproducto.BorderStyle = BorderStyle.FixedSingle;
            pbxFotoproducto.Image = (Image)resources.GetObject("pbxFotoproducto.Image");
            pbxFotoproducto.Location = new Point(700, 24);
            pbxFotoproducto.Name = "pbxFotoproducto";
            pbxFotoproducto.Size = new Size(190, 260);
            pbxFotoproducto.SizeMode = PictureBoxSizeMode.Zoom;
            pbxFotoproducto.TabIndex = 0;
            pbxFotoproducto.TabStop = false;
            pbxFotoproducto.Click += pbxFotoproducto_Click;
            // 
            // tbcPrincipal
            // 
            tbcPrincipal.Controls.Add(tcbProducto);
            tbcPrincipal.Controls.Add(tbcVendedor);
            tbcPrincipal.Controls.Add(tbcClienteIndividuo);
            tbcPrincipal.Controls.Add(tbcClienteEmpresa);
            tbcPrincipal.Dock = DockStyle.Fill;
            tbcPrincipal.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            tbcPrincipal.ImageList = imageList1;
            tbcPrincipal.ItemSize = new Size(140, 38);
            tbcPrincipal.Location = new Point(0, 24);
            tbcPrincipal.Name = "tbcPrincipal";
            tbcPrincipal.SelectedIndex = 0;
            tbcPrincipal.Size = new Size(960, 388);
            tbcPrincipal.SizeMode = TabSizeMode.Fixed;
            tbcPrincipal.TabIndex = 1;
            // 
            // Presentacion
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 412);
            Controls.Add(tbcPrincipal);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 10F);
            MainMenuStrip = menuStrip1;
            Name = "Presentacion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "INSUMOS DE COMPUTACIÓN";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tbcClienteEmpresa.ResumeLayout(false);
            tbcClienteEmpresa.PerformLayout();
            tbcClienteIndividuo.ResumeLayout(false);
            tbcClienteIndividuo.PerformLayout();
            tbcVendedor.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxVendedor).EndInit();
            tcbProducto.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxFotoproducto).EndInit();
            tbcPrincipal.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ImageList imageList1;
        private TabPage tbcClienteEmpresa;
        private Label lblEmpresasEnDesarrollo;
        private TabPage tbcClienteIndividuo;
        private Label lblClientesEnDesarrollo;
        private TabPage tbcVendedor;
        private PictureBox pbxVendedor;
        private TabPage tcbProducto;
        private GroupBox groupBox2;
        private Label lblProdPrecioCosto;
        private TextBox txtProdPrecioCosto;
        private TextBox txtProdMargen;
        private TextBox txtProdIva;
        private TextBox txtProdPrecioBruto;
        private TextBox txtProdPrecioVenta;
        private Label lblProdMargen;
        private Label lblProdIva;
        private Label lblProdPrecioBruto;
        private Label lblProdPrecioVenta;
        private GroupBox groupBox1;
        private Label lblProdNombre;
        private TextBox txtProdNombre;
        private Label lblProdDescripcion;
        private TextBox txtProdDescripcion;
        private Label lblProdProveedor;
        private TextBox txtProdProveedor;
        private Label lblProdCategoria;
        private ComboBox cmbProdCategoria;
        private Label lblProdSubcategoria;
        private ComboBox cmbProdSubcategoria;
        private PictureBox pbxFotoproducto;
        private TabControl tbcPrincipal;
        private GroupBox groupBox3;
        private Label lblVenNombre;
        private TextBox txtVenNombre;
        private TextBox txtVenApellido;
        private TextBox txtVenDni;
        private Label lblVenApellido;
        private Label lblVenDni;
        private Label lblVenCuit;
        private MaskedTextBox mtxVenCuit;
    }
}
