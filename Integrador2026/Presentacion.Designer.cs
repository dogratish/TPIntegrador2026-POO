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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.tbcPrincipal = new System.Windows.Forms.TabControl();
            this.tcbProducto = new System.Windows.Forms.TabPage();
            this.tbcVendedor = new System.Windows.Forms.TabPage();
            this.tbcClienteIndividuo = new System.Windows.Forms.TabPage();
            this.tbcClienteEmpresa = new System.Windows.Forms.TabPage();
            this.pbxFotoproducto = new System.Windows.Forms.PictureBox();
            this.pbxVendedor = new System.Windows.Forms.PictureBox();
            this.lblProdNombre = new System.Windows.Forms.Label();
            this.txtProdNombre = new System.Windows.Forms.TextBox();
            this.lblProdDescripcion = new System.Windows.Forms.Label();
            this.txtProdDescripcion = new System.Windows.Forms.TextBox();
            this.lblProdPrecioCosto = new System.Windows.Forms.Label();
            this.txtProdPrecioCosto = new System.Windows.Forms.TextBox();
            this.lblProdMargen = new System.Windows.Forms.Label();
            this.txtProdMargen = new System.Windows.Forms.TextBox();
            this.lblProdIva = new System.Windows.Forms.Label();
            this.txtProdIva = new System.Windows.Forms.TextBox();
            this.lblProdPrecioBruto = new System.Windows.Forms.Label();
            this.txtProdPrecioBruto = new System.Windows.Forms.TextBox();
            this.lblProdPrecioVenta = new System.Windows.Forms.Label();
            this.txtProdPrecioVenta = new System.Windows.Forms.TextBox();
            this.lblProdProveedor = new System.Windows.Forms.Label();
            this.txtProdProveedor = new System.Windows.Forms.TextBox();
            this.lblProdCategoria = new System.Windows.Forms.Label();
            this.cmbProdCategoria = new System.Windows.Forms.ComboBox();
            this.lblProdSubcategoria = new System.Windows.Forms.Label();
            this.cmbProdSubcategoria = new System.Windows.Forms.ComboBox();
            this.lblVenNombre = new System.Windows.Forms.Label();
            this.txtVenNombre = new System.Windows.Forms.TextBox();
            this.lblVenApellido = new System.Windows.Forms.Label();
            this.txtVenApellido = new System.Windows.Forms.TextBox();
            this.lblVenDni = new System.Windows.Forms.Label();
            this.txtVenDni = new System.Windows.Forms.TextBox();
            this.lblVenCuit = new System.Windows.Forms.Label();
            this.mtxVenCuit = new System.Windows.Forms.MaskedTextBox();
            this.menuStrip1.SuspendLayout();
            this.tbcPrincipal.SuspendLayout();
            this.tcbProducto.SuspendLayout();
            this.tbcVendedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFotoproducto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxVendedor)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.toolStripMenuItem1 });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.toolStripMenuItem2 });
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Text = "Archivo";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.toolStripMenuItem2.Text = "Salir";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(32, 32);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // tbcPrincipal
            // 
            this.tbcPrincipal.Controls.Add(this.tcbProducto);
            this.tbcPrincipal.Controls.Add(this.tbcVendedor);
            this.tbcPrincipal.Controls.Add(this.tbcClienteIndividuo);
            this.tbcPrincipal.Controls.Add(this.tbcClienteEmpresa);
            this.tbcPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.tbcPrincipal.ImageList = this.imageList1;
            this.tbcPrincipal.ItemSize = new System.Drawing.Size(140, 38);
            this.tbcPrincipal.Location = new System.Drawing.Point(0, 24);
            this.tbcPrincipal.Name = "tbcPrincipal";
            this.tbcPrincipal.SelectedIndex = 0;
            this.tbcPrincipal.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tbcPrincipal.TabIndex = 1;
            // 
            // tcbProducto
            // 
            this.tcbProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tcbProducto.ImageKey = "Productos";
            this.tcbProducto.Name = "tcbProducto";
            this.tcbProducto.Text = "Productos";
            this.tcbProducto.UseVisualStyleBackColor = true;
            this.tcbProducto.Controls.Add(this.pbxFotoproducto);
            // 
            // tbcVendedor
            // 
            this.tbcVendedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbcVendedor.ImageKey = "Vendedores";
            this.tbcVendedor.Name = "tbcVendedor";
            this.tbcVendedor.Text = "Vendedores";
            this.tbcVendedor.UseVisualStyleBackColor = true;
            this.tbcVendedor.Controls.Add(this.pbxVendedor);
            // 
            // tbcClienteIndividuo
            // 
            this.tbcClienteIndividuo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbcClienteIndividuo.ImageKey = "Clientes";
            this.tbcClienteIndividuo.Name = "tbcClienteIndividuo";
            this.tbcClienteIndividuo.Text = "Clientes";
            this.tbcClienteIndividuo.UseVisualStyleBackColor = true;
            // 
            // tbcClienteEmpresa
            // 
            this.tbcClienteEmpresa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tbcClienteEmpresa.ImageKey = "Empresas";
            this.tbcClienteEmpresa.Name = "tbcClienteEmpresa";
            this.tbcClienteEmpresa.Text = "Empresas";
            this.tbcClienteEmpresa.UseVisualStyleBackColor = true;
            // 
            // pbxFotoproducto
            // 
            this.pbxFotoproducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbxFotoproducto.Location = new System.Drawing.Point(480, 22);
            this.pbxFotoproducto.Name = "pbxFotoproducto";
            this.pbxFotoproducto.Size = new System.Drawing.Size(260, 260);
            this.pbxFotoproducto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbxFotoproducto.TabStop = false;
            // 
            // pbxVendedor
            // 
            this.pbxVendedor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbxVendedor.Location = new System.Drawing.Point(480, 22);
            this.pbxVendedor.Name = "pbxVendedor";
            this.pbxVendedor.Size = new System.Drawing.Size(260, 260);
            this.pbxVendedor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbxVendedor.TabStop = false;
            // lblProdNombre
            this.lblProdNombre.AutoSize = true;
            this.lblProdNombre.Location = new System.Drawing.Point(20, 25);
            this.lblProdNombre.Name = "lblProdNombre";
            this.lblProdNombre.Text = "Nombre:";
            // txtProdNombre
            this.txtProdNombre.Location = new System.Drawing.Point(170, 22);
            this.txtProdNombre.Name = "txtProdNombre";
            this.txtProdNombre.Size = new System.Drawing.Size(260, 23);
            this.tcbProducto.Controls.Add(this.lblProdNombre);
            this.tcbProducto.Controls.Add(this.txtProdNombre);
            // lblProdDescripcion
            this.lblProdDescripcion.AutoSize = true;
            this.lblProdDescripcion.Location = new System.Drawing.Point(20, 65);
            this.lblProdDescripcion.Name = "lblProdDescripcion";
            this.lblProdDescripcion.Text = "Descripción:";
            // txtProdDescripcion
            this.txtProdDescripcion.Location = new System.Drawing.Point(170, 62);
            this.txtProdDescripcion.Name = "txtProdDescripcion";
            this.txtProdDescripcion.Size = new System.Drawing.Size(260, 23);
            this.tcbProducto.Controls.Add(this.lblProdDescripcion);
            this.tcbProducto.Controls.Add(this.txtProdDescripcion);
            // lblProdPrecioCosto
            this.lblProdPrecioCosto.AutoSize = true;
            this.lblProdPrecioCosto.Location = new System.Drawing.Point(20, 105);
            this.lblProdPrecioCosto.Name = "lblProdPrecioCosto";
            this.lblProdPrecioCosto.Text = "Precio costo:";
            // txtProdPrecioCosto
            this.txtProdPrecioCosto.Location = new System.Drawing.Point(170, 102);
            this.txtProdPrecioCosto.Name = "txtProdPrecioCosto";
            this.txtProdPrecioCosto.Size = new System.Drawing.Size(260, 23);
            this.tcbProducto.Controls.Add(this.lblProdPrecioCosto);
            this.tcbProducto.Controls.Add(this.txtProdPrecioCosto);
            // lblProdMargen
            this.lblProdMargen.AutoSize = true;
            this.lblProdMargen.Location = new System.Drawing.Point(20, 145);
            this.lblProdMargen.Name = "lblProdMargen";
            this.lblProdMargen.Text = "Margen:";
            // txtProdMargen
            this.txtProdMargen.Location = new System.Drawing.Point(170, 142);
            this.txtProdMargen.Name = "txtProdMargen";
            this.txtProdMargen.Size = new System.Drawing.Size(260, 23);
            this.tcbProducto.Controls.Add(this.lblProdMargen);
            this.tcbProducto.Controls.Add(this.txtProdMargen);
            // lblProdIva
            this.lblProdIva.AutoSize = true;
            this.lblProdIva.Location = new System.Drawing.Point(20, 185);
            this.lblProdIva.Name = "lblProdIva";
            this.lblProdIva.Text = "IVA:";
            // txtProdIva
            this.txtProdIva.Location = new System.Drawing.Point(170, 182);
            this.txtProdIva.Name = "txtProdIva";
            this.txtProdIva.Size = new System.Drawing.Size(260, 23);
            this.tcbProducto.Controls.Add(this.lblProdIva);
            this.tcbProducto.Controls.Add(this.txtProdIva);
            // lblProdPrecioBruto
            this.lblProdPrecioBruto.AutoSize = true;
            this.lblProdPrecioBruto.Location = new System.Drawing.Point(20, 225);
            this.lblProdPrecioBruto.Name = "lblProdPrecioBruto";
            this.lblProdPrecioBruto.Text = "Precio bruto:";
            // txtProdPrecioBruto
            this.txtProdPrecioBruto.Location = new System.Drawing.Point(170, 222);
            this.txtProdPrecioBruto.Name = "txtProdPrecioBruto";
            this.txtProdPrecioBruto.Size = new System.Drawing.Size(260, 23);
            this.tcbProducto.Controls.Add(this.lblProdPrecioBruto);
            this.tcbProducto.Controls.Add(this.txtProdPrecioBruto);
            // lblProdPrecioVenta
            this.lblProdPrecioVenta.AutoSize = true;
            this.lblProdPrecioVenta.Location = new System.Drawing.Point(20, 265);
            this.lblProdPrecioVenta.Name = "lblProdPrecioVenta";
            this.lblProdPrecioVenta.Text = "Precio venta:";
            // txtProdPrecioVenta
            this.txtProdPrecioVenta.Location = new System.Drawing.Point(170, 262);
            this.txtProdPrecioVenta.Name = "txtProdPrecioVenta";
            this.txtProdPrecioVenta.Size = new System.Drawing.Size(260, 23);
            this.tcbProducto.Controls.Add(this.lblProdPrecioVenta);
            this.tcbProducto.Controls.Add(this.txtProdPrecioVenta);
            // lblProdProveedor
            this.lblProdProveedor.AutoSize = true;
            this.lblProdProveedor.Location = new System.Drawing.Point(20, 305);
            this.lblProdProveedor.Name = "lblProdProveedor";
            this.lblProdProveedor.Text = "Proveedor:";
            // txtProdProveedor
            this.txtProdProveedor.Location = new System.Drawing.Point(170, 302);
            this.txtProdProveedor.Name = "txtProdProveedor";
            this.txtProdProveedor.Size = new System.Drawing.Size(260, 23);
            this.tcbProducto.Controls.Add(this.lblProdProveedor);
            this.tcbProducto.Controls.Add(this.txtProdProveedor);
            // lblProdCategoria
            this.lblProdCategoria.AutoSize = true;
            this.lblProdCategoria.Location = new System.Drawing.Point(20, 345);
            this.lblProdCategoria.Name = "lblProdCategoria";
            this.lblProdCategoria.Text = "Categoría:";
            // cmbProdCategoria
            this.cmbProdCategoria.Location = new System.Drawing.Point(170, 342);
            this.cmbProdCategoria.Name = "cmbProdCategoria";
            this.cmbProdCategoria.Size = new System.Drawing.Size(260, 23);
            this.cmbProdCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProdCategoria.Items.AddRange(new object[] { "CATEGORIA A", "CATEGORIA B", "CATEGORIA C" });
            this.tcbProducto.Controls.Add(this.lblProdCategoria);
            this.tcbProducto.Controls.Add(this.cmbProdCategoria);
            // lblProdSubcategoria
            this.lblProdSubcategoria.AutoSize = true;
            this.lblProdSubcategoria.Location = new System.Drawing.Point(20, 385);
            this.lblProdSubcategoria.Name = "lblProdSubcategoria";
            this.lblProdSubcategoria.Text = "Subcategoría:";
            // cmbProdSubcategoria
            this.cmbProdSubcategoria.Location = new System.Drawing.Point(170, 382);
            this.cmbProdSubcategoria.Name = "cmbProdSubcategoria";
            this.cmbProdSubcategoria.Size = new System.Drawing.Size(260, 23);
            this.cmbProdSubcategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProdSubcategoria.Items.AddRange(new object[] { "SUBCATEGORIA A.A", "SUBCATEGORIA A.B", "SUBCATEGORIA A.C", "SUBCATEGORIA B.B", "SUBCATEGORIA B.C", "SUBCATEGORIA C.C" });
            this.tcbProducto.Controls.Add(this.lblProdSubcategoria);
            this.tcbProducto.Controls.Add(this.cmbProdSubcategoria);
            // lblVenNombre
            this.lblVenNombre.AutoSize = true;
            this.lblVenNombre.Location = new System.Drawing.Point(20, 25);
            this.lblVenNombre.Name = "lblVenNombre";
            this.lblVenNombre.Text = "Nombre:";
            // txtVenNombre
            this.txtVenNombre.Location = new System.Drawing.Point(170, 22);
            this.txtVenNombre.Name = "txtVenNombre";
            this.txtVenNombre.Size = new System.Drawing.Size(260, 23);
            this.tbcVendedor.Controls.Add(this.lblVenNombre);
            this.tbcVendedor.Controls.Add(this.txtVenNombre);
            // lblVenApellido
            this.lblVenApellido.AutoSize = true;
            this.lblVenApellido.Location = new System.Drawing.Point(20, 65);
            this.lblVenApellido.Name = "lblVenApellido";
            this.lblVenApellido.Text = "Apellido:";
            // txtVenApellido
            this.txtVenApellido.Location = new System.Drawing.Point(170, 62);
            this.txtVenApellido.Name = "txtVenApellido";
            this.txtVenApellido.Size = new System.Drawing.Size(260, 23);
            this.tbcVendedor.Controls.Add(this.lblVenApellido);
            this.tbcVendedor.Controls.Add(this.txtVenApellido);
            // lblVenDni
            this.lblVenDni.AutoSize = true;
            this.lblVenDni.Location = new System.Drawing.Point(20, 105);
            this.lblVenDni.Name = "lblVenDni";
            this.lblVenDni.Text = "DNI:";
            // txtVenDni
            this.txtVenDni.Location = new System.Drawing.Point(170, 102);
            this.txtVenDni.Name = "txtVenDni";
            this.txtVenDni.Size = new System.Drawing.Size(260, 23);
            this.tbcVendedor.Controls.Add(this.lblVenDni);
            this.tbcVendedor.Controls.Add(this.txtVenDni);
            // lblVenCuit
            this.lblVenCuit.AutoSize = true;
            this.lblVenCuit.Location = new System.Drawing.Point(20, 145);
            this.lblVenCuit.Name = "lblVenCuit";
            this.lblVenCuit.Text = "CUIT:";
            // mtxVenCuit
            this.mtxVenCuit.Location = new System.Drawing.Point(170, 142);
            this.mtxVenCuit.Name = "mtxVenCuit";
            this.mtxVenCuit.Size = new System.Drawing.Size(260, 23);
            this.mtxVenCuit.Mask = "99-99999999-9";
            this.tbcVendedor.Controls.Add(this.lblVenCuit);
            this.tbcVendedor.Controls.Add(this.mtxVenCuit);
            // 
            // Presentacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 520);
            this.Controls.Add(this.tbcPrincipal);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "INSUMOS DE COMPUTACIÓN";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tbcPrincipal.ResumeLayout(false);
            this.tcbProducto.ResumeLayout(false);
            this.tcbProducto.PerformLayout();
            this.tbcVendedor.ResumeLayout(false);
            this.tbcVendedor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxFotoproducto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxVendedor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.TabControl tbcPrincipal;
        private System.Windows.Forms.TabPage tcbProducto;
        private System.Windows.Forms.TabPage tbcVendedor;
        private System.Windows.Forms.TabPage tbcClienteIndividuo;
        private System.Windows.Forms.TabPage tbcClienteEmpresa;
        private System.Windows.Forms.PictureBox pbxFotoproducto;
        private System.Windows.Forms.PictureBox pbxVendedor;
        private System.Windows.Forms.Label lblProdNombre;
        private System.Windows.Forms.TextBox txtProdNombre;
        private System.Windows.Forms.Label lblProdDescripcion;
        private System.Windows.Forms.TextBox txtProdDescripcion;
        private System.Windows.Forms.Label lblProdPrecioCosto;
        private System.Windows.Forms.TextBox txtProdPrecioCosto;
        private System.Windows.Forms.Label lblProdMargen;
        private System.Windows.Forms.TextBox txtProdMargen;
        private System.Windows.Forms.Label lblProdIva;
        private System.Windows.Forms.TextBox txtProdIva;
        private System.Windows.Forms.Label lblProdPrecioBruto;
        private System.Windows.Forms.TextBox txtProdPrecioBruto;
        private System.Windows.Forms.Label lblProdPrecioVenta;
        private System.Windows.Forms.TextBox txtProdPrecioVenta;
        private System.Windows.Forms.Label lblProdProveedor;
        private System.Windows.Forms.TextBox txtProdProveedor;
        private System.Windows.Forms.Label lblProdCategoria;
        private System.Windows.Forms.ComboBox cmbProdCategoria;
        private System.Windows.Forms.Label lblProdSubcategoria;
        private System.Windows.Forms.ComboBox cmbProdSubcategoria;
        private System.Windows.Forms.Label lblVenNombre;
        private System.Windows.Forms.TextBox txtVenNombre;
        private System.Windows.Forms.Label lblVenApellido;
        private System.Windows.Forms.TextBox txtVenApellido;
        private System.Windows.Forms.Label lblVenDni;
        private System.Windows.Forms.TextBox txtVenDni;
        private System.Windows.Forms.Label lblVenCuit;
        private System.Windows.Forms.MaskedTextBox mtxVenCuit;
    }
}
