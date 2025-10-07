namespace GestionUsuariosAPI.DTOs
{
    public class CrearUsuarioDTO
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public bool Estado { get; set; }
    }

    public class CrearRolDTO
    {
        public required string NombreRol { get; set; }
    }
}
