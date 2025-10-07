using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionUsuariosAPI.Models;

namespace GestionUsuariosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly GestionUsuariosContext _dbContext;

        public RolesController(GestionUsuariosContext context)
        {
            _dbContext = context;
        }

        // 🔹 GET: api/roles/lista
        [HttpGet]
        [Route("Lista")]
        public IActionResult GetRoles()
        {
            try
            {
                var roles = _dbContext.Roles
                    .Include(r => r.IdUsuarios) // Opcional: para ver los usuarios de cada rol
                    .ToList();
                return Ok(new { msj = "ok", response = roles });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = ex.Message });
            }
        }

        // 🔹 GET: api/roles/obtener/1
        [HttpGet]
        [Route("Obtener/{idRol:int}")]
        public IActionResult GetRol(int idRol)
        {
            var rol = _dbContext.Roles
                .Include(r => r.IdUsuarios)
                .FirstOrDefault(r => r.IdRol == idRol);

            if (rol == null)
                return NotFound(new { msj = "Rol no encontrado" });

            return Ok(new { msj = "ok", response = rol });
        }

        // 🔹 POST: api/roles/guardar
        [HttpPost]
        [Route("Guardar")]
        public IActionResult CrearRol([FromBody] Role nuevoRol)
        {
            try
            {
                _dbContext.Roles.Add(nuevoRol);
                _dbContext.SaveChanges();
                return StatusCode(StatusCodes.Status201Created, new { msj = "Rol creado correctamente", response = nuevoRol });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { msj = ex.Message });
            }
        }

        // 🔹 PUT: api/roles/editar/1
        [HttpPut]
        [Route("Editar/{idRol:int}")]
        public IActionResult EditarRol(int idRol, [FromBody] Role rolEditado)
        {
            var rol = _dbContext.Roles.Find(idRol);
            if (rol == null)
                return NotFound(new { msj = "Rol no encontrado" });

            try
            {
                rol.NombreRol = rolEditado.NombreRol ?? rol.NombreRol;
                _dbContext.Roles.Update(rol);
                _dbContext.SaveChanges();
                return Ok(new { msj = "Rol actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = ex.Message });
            }
        }

        // 🔹 DELETE: api/roles/eliminar/1
        [HttpDelete]
        [Route("Eliminar/{idRol:int}")]
        public IActionResult EliminarRol(int idRol)
        {
            var rol = _dbContext.Roles.Find(idRol);
            if (rol == null)
                return NotFound(new { msj = "Rol no encontrado" });

            try
            {
                _dbContext.Roles.Remove(rol);
                _dbContext.SaveChanges();
                return Ok(new { msj = "Rol eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = ex.Message });
            }
        }
    }
}
