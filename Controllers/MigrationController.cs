using Microsoft.AspNetCore.Mvc;
using GestionUsuariosAPI.Models;
using GestionUsuariosAPI.Helpers;

namespace GestionUsuariosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MigrationController : ControllerBase
    {
        private readonly GestionUsuariosContext _dbContext;

        public MigrationController(GestionUsuariosContext context)
        {
            _dbContext = context;
        }

        /// <summary>
        /// ⚠️ EJECUTAR SOLO UNA VEZ - Hashea todas las contraseñas existentes
        /// </summary>
        [HttpPost("HashearContrasenasExistentes")]
        public IActionResult HashearContrasenasExistentes()
        {
            try
            {
                var usuarios = _dbContext.Usuarios.ToList();
                int actualizados = 0;

                foreach (var usuario in usuarios)
                {
                    // Solo hashear si la contraseña no está ya hasheada
                    // (BCrypt hashes siempre empiezan con $2a$, $2b$ o $2y$)
                    if (!usuario.Contrasena.StartsWith("$2"))
                    {
                        string contrasenaOriginal = usuario.Contrasena;
                        usuario.Contrasena = PasswordHelper.HashPassword(contrasenaOriginal);
                        actualizados++;
                    }
                }

                _dbContext.SaveChanges();

                return Ok(new
                {
                    msj = $"Se actualizaron {actualizados} contraseñas correctamente",
                    total = usuarios.Count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { msj = "Error al actualizar contraseñas", error = ex.Message });
            }
        }
    }
}