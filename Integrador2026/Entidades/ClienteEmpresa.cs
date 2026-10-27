namespace Integrador2026.Entidades
{
    public class ClienteEmpresa : Cliente
    {
        public ClienteEmpresa(string pNombre, string pCUIT, string pContacto,
                              string pEmail, string pTelefono, string pDireccion)
            : base(pNombre, pCUIT, pEmail, pTelefono, pDireccion)
        {
            this.Contacto = pContacto;
        }

        public string Contacto { get; set; }
    }
}