namespace GestionUsuariosAPI.DTOs
{
    public class CrearUsuarioDTO
    {
        public required string Nombre { get; set; }
        public required string Correo { get; set; }
        public bool Estado { get; set; }
    }

    public class CrearRolDTO
    {
        public required string NombreRol { get; set; }
    }
}