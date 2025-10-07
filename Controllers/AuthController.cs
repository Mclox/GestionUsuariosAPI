using Microsoft.AspNetCore.Mvc;
using GestionUsuariosAPI.Models;
using GestionUsuariosAPI.Helpers;

namespace GestionUsuariosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly GestionUsuariosContext _dbContext;
        private readonly JwtHelper _jwtHelper;

        public AuthController(GestionUsuariosContext context, IConfiguration configuration)
        {
            _dbContext = context;
            _jwtHelper = new JwtHelper(configuration);
        }

        // 🔹 POST: api/auth/login
        [HttpPost]
        [Route("Login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var usuario = _dbContext.Usuarios.FirstOrDefault(u => u.Correo == request.Correo);

            if (usuario == null)
                return Unauthorized(new { msj = "Correo no encontrado" });

            // (Para el ejemplo no hay contraseña, pero se puede agregar campo 'Password' si se desea)
            var token = _jwtHelper.GenerarToken(usuario);

            return Ok(new
            {
                msj = "Login exitoso",
                token,
                usuario = new { usuario.IdUsuario, usuario.Nombre, usuario.Correo }
            });
        }
    }

    public class LoginRequest
    {
        public required string Correo { get; set; }
    }
}
