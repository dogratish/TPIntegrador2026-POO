namespace Integrador2026.Entidades
{
    public class Vendedor
    {
        public Vendedor(string pNombre, string pApellido, string pDNI, string pCUIT)
        {
            this.Nombre = pNombre;
            this.Apellido = pApellido;
            this.DNI = pDNI;
            this.CUIT = pCUIT;
        }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public string CUIT { get; set; }
    }
}