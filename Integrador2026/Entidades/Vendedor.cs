namespace Integrador2026.Entidades
{
    public class Vendedor
    {
        public Vendedor(string pNombre, string pApellido, string pDNI)
        {
            this.Nombre = pNombre;
            this.Apellido = pApellido;
            this.DNI = pDNI;
        }

        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
    }
}
