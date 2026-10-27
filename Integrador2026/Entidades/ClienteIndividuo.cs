namespace Integrador2026.Entidades
{
    public class ClienteIndividuo : Cliente
    {
        public ClienteIndividuo(string pNombre, string pApellido, string pCUIT,
                                string pEmail, string pTelefono, string pDireccion)
            : base(pNombre, pCUIT, pEmail, pTelefono, pDireccion)
        {
            this.Apellido = pApellido;
        }

        public string Apellido { get; set; }
    }
}