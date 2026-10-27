namespace Integrador2026.Entidades
{
    public class Producto
    {
        public Producto(string pNombre, string pDescripcion, decimal pPrecioCosto,
                        double pMargen, double pIVA, string pProveedor,
                        string pCategoria, string pSubCategoria)
        {
            this.Nombre = pNombre;
            this.Descripcion = pDescripcion;
            this.PrecioCosto = pPrecioCosto;
            this.Margen = pMargen;
            this.IVA = pIVA;
            this.Proveedor = pProveedor;
            this.Categoria = pCategoria;
            this.SubCategoria = pSubCategoria;
        }

        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioCosto { get; set; }
        public double Margen { get; set; }
        public double IVA { get; set; }

        // Solo lectura: se calculan, no se asignan
        public decimal PrecioBruto
        {
            get { return this.PrecioCosto + this.PrecioCosto * Convert.ToDecimal(this.Margen); }
        }

        public decimal PrecioVenta
        {
            get { return this.PrecioBruto + this.PrecioBruto * Convert.ToDecimal(this.IVA); }
        }

        public string Proveedor { get; set; }
        public string Categoria { get; set; }
        public string SubCategoria { get; set; }
    }
}