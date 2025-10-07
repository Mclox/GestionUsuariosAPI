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

        // 🔹 POST: api/Auth/Register
        [HttpPost("Register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            // Validar si el correo ya existe
            var existe = _dbContext.Usuarios.FirstOrDefault(u => u.Correo == request.Correo);
            if (existe != null)
                return BadRequest(new { msj = "El correo ya está registrado" });

            // Hashear contraseña
            string hashedPassword = PasswordHelper.HashPassword(request.Contrasena);

            var nuevoUsuario = new Usuario
            {
                Nombre = request.Nombre,
                Correo = request.Correo,
                Contrasena = hashedPassword,
                Estado = true
            };

            _dbContext.Usuarios.Add(nuevoUsuario);
            _dbContext.SaveChanges();

            return Ok(new { msj = "Usuario registrado correctamente" });
        }

        // 🔹 POST: api/Auth/Login
        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var usuario = _dbContext.Usuarios.FirstOrDefault(u => u.Correo == request.Correo);

            if (usuario == null)
                return Unauthorized(new { msj = "Credenciales incorrectas" });

            // Verificar contraseña con BCrypt
            if (!PasswordHelper.VerifyPassword(request.Contrasena, usuario.Contrasena))
                return Unauthorized(new { msj = "Credenciales incorrectas" });

            var token = _jwtHelper.GenerarToken(usuario);

            return Ok(new
            {
                msj = "Login exitoso",
                token,
                usuario = new { usuario.IdUsuario, usuario.Nombre, usuario.Correo }
            });
        }
    }

    // 📦 Modelos internos del AuthController
    public class RegisterRequest
    {
        public required string Nombre { get; set; }
        public required string Correo { get; set; }
        public required string Contrasena { get; set; }
    }

    public class LoginRequest
    {
        public required string Correo { get; set; }
        public required string Contrasena { get; set; }
    }
}
