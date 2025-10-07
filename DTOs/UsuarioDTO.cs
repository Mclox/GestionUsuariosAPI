namespace GestionUsuariosAPI.DTOs
{
    public class UsuarioDTO
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public bool Estado { get; set; }

        // Lista de roles que tiene este usuario
        public List<RolDTO> Roles { get; set; } = new List<RolDTO>();
    }
}
