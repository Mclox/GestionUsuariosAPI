//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using GestionUsuariosAPI.Models;
//using AutoMapper;
//using GestionUsuariosAPI.DTOs;
//using Microsoft.AspNetCore.Authorization;

//namespace GestionUsuariosAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UsuariosController : ControllerBase
//    {
//        private readonly GestionUsuariosContext _dbContext;
//        private readonly IMapper _mapper;

//        public UsuariosController(GestionUsuariosContext context, IMapper mapper)
//        {
//            _dbContext = context;
//            _mapper = mapper;
//        }

//        /// <summary>
//        /// Crea un nuevo usuario en la base de datos.
//        /// </summary>
//        /// <param name="nuevoUsuario">Objeto Usuario con los datos del nuevo usuario.</param>
//        /// <returns>Devuelve un mensaje de confirmación y los datos del usuario creado.</returns>
//        [AllowAnonymous]
//        [HttpPost("Guardar")]
//        public IActionResult CrearUsuario([FromBody] Usuario nuevoUsuario)
//        {
//            try
//            {
//                _dbContext.Usuarios.Add(nuevoUsuario);
//                _dbContext.SaveChanges();
//                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(nuevoUsuario));
//                return StatusCode(StatusCodes.Status201Created, new { msj = "Usuario registrado correctamente", response = nuevoUsuario });                

//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status400BadRequest, new { msj = ex.Message });
//            }
//        }

//        /// <summary>
//        /// Permite iniciar sesión verificando el correo y la contraseña.
//        /// </summary>
//        /// <param name="loginUser">Objeto Usuario con las credenciales de acceso.</param>
//        /// <returns>Devuelve los datos del usuario si las credenciales son válidas.</returns>
//        [HttpPost("Login")]
//        public IActionResult Login([FromBody] Usuario loginUser)
//        {
//            var usuario = _dbContext.Usuarios.FirstOrDefault(
//                u => u.Correo == loginUser.Correo && u.Contrasena == loginUser.Contrasena
//            );

//            if (usuario == null)
//                return Unauthorized(new { msj = "Credenciales incorrectas" });

//            return Ok(new { msj = "Login exitoso", response = usuario });
//        }

//        /// <summary>
//        /// Obtiene la lista de todos los usuarios registrados.
//        /// </summary>
//        /// <returns>Devuelve una lista de usuarios junto con sus roles.</returns>
//        [HttpGet("Lista")]
//        public IActionResult GetUsuarios()
//        {
//            try
//            {
//                var usuarios = _dbContext.Usuarios
//                    .Include(u => u.IdRols)
//                    .AsNoTracking()
//                    .ToList();

//                foreach (var usuario in usuarios)
//                {
//                    usuario.IdRols ??= new List<Role>();
//                }

//                var usuariosDTO = _mapper.Map<List<UsuarioDTO>>(usuarios);

//                return Ok(new { msj = "ok", response = usuariosDTO });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = "Error interno del servidor", detalle = ex.Message });
//            }
//        }

//        /// <summary>
//        /// Obtiene un usuario específico por su ID.
//        /// </summary>
//        /// <param name="idUsuario">ID del usuario a obtener.</param>
//        /// <returns>Devuelve los datos del usuario solicitado.</returns>
//        [Authorize]
//        [HttpGet("Obtener/{idUsuario:int}")]
//        public IActionResult GetUsuario(int idUsuario)
//        {
//            var usuario = _dbContext.Usuarios.Include(u => u.IdRols).FirstOrDefault(u => u.IdUsuario == idUsuario);

//            if (usuario == null)
//                return NotFound(new { msj = "Usuario no encontrado" });

//            var usuarioDTO = _mapper.Map<UsuarioDTO>(usuario);
//            return Ok(new { msj = "ok", response = usuarioDTO });
//        }

//        /// <summary>
//        /// Edita los datos de un usuario existente.
//        /// </summary>
//        /// <param name="idUsuario">ID del usuario a editar.</param>
//        /// <param name="usuarioEditado">Objeto Usuario con los nuevos valores.</param>
//        /// <returns>Devuelve un mensaje de confirmación si la edición fue exitosa.</returns>
//        [Authorize]
//        [HttpPut("Editar/{idUsuario:int}")]
//        public IActionResult EditarUsuario(int idUsuario, [FromBody] Usuario usuarioEditado)
//        {
//            var usuario = _dbContext.Usuarios.Find(idUsuario);
//            if (usuario == null)
//                return NotFound(new { msj = "Usuario no encontrado" });

//            try
//            {
//                usuario.Nombre = usuarioEditado.Nombre ?? usuario.Nombre;
//                usuario.Correo = usuarioEditado.Correo ?? usuario.Correo;
//                usuario.Estado = usuarioEditado.Estado;
//                usuario.Contrasena = usuarioEditado.Contrasena ?? usuario.Contrasena;

//                _dbContext.Usuarios.Update(usuario);
//                _dbContext.SaveChanges();
//                return Ok(new { msj = "Usuario actualizado correctamente" });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = ex.Message });
//            }
//        }

//        /// <summary>
//        /// Elimina un usuario de la base de datos.
//        /// </summary>
//        /// <param name="idUsuario">ID del usuario a eliminar.</param>
//        /// <returns>Devuelve un mensaje de confirmación si la eliminación fue exitosa.</returns>
//        [Authorize]
//        [HttpDelete("Eliminar/{idUsuario:int}")]
//        public IActionResult EliminarUsuario(int idUsuario)
//        {
//            var usuario = _dbContext.Usuarios.Find(idUsuario);
//            if (usuario == null)
//                return NotFound(new { msj = "Usuario no encontrado" });

//            try
//            {
//                _dbContext.Usuarios.Remove(usuario);
//                _dbContext.SaveChanges();
//                return Ok(new { msj = "Usuario eliminado correctamente" });
//            }
//            catch (Exception ex)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = ex.Message });
//            }
//        }
//    }
//}


using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionUsuariosAPI.Models;
using AutoMapper;
using GestionUsuariosAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using GestionUsuariosAPI.Helpers;

namespace GestionUsuariosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly GestionUsuariosContext _dbContext;
        private readonly IMapper _mapper;

        public UsuariosController(GestionUsuariosContext context, IMapper mapper)
        {
            _dbContext = context;
            _mapper = mapper;
        }

        /// <summary>
        /// Crea un nuevo usuario en la base de datos.
        /// </summary>
        /// <param name="nuevoUsuario">Objeto Usuario con los datos del nuevo usuario.</param>
        /// <returns>Devuelve un mensaje de confirmación y los datos del usuario creado.</returns>
        [AllowAnonymous]
        [HttpPost("Guardar")]
        public IActionResult CrearUsuario([FromBody] Usuario nuevoUsuario)
        {
            try
            {
                // 🔒 HASHEAR LA CONTRASEÑA ANTES DE GUARDAR
                nuevoUsuario.Contrasena = PasswordHelper.HashPassword(nuevoUsuario.Contrasena);

                _dbContext.Usuarios.Add(nuevoUsuario);
                _dbContext.SaveChanges();

                // No devolver la contraseña hasheada en la respuesta
                var usuarioRespuesta = new
                {
                    nuevoUsuario.IdUsuario,
                    nuevoUsuario.Nombre,
                    nuevoUsuario.Correo,
                    nuevoUsuario.Estado
                };

                return StatusCode(StatusCodes.Status201Created, new { msj = "Usuario registrado correctamente", response = usuarioRespuesta });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, new { msj = ex.Message });
            }
        }

        /// <summary>
        /// Permite iniciar sesión verificando el correo y la contraseña.
        /// </summary>
        /// <param name="loginUser">Objeto Usuario con las credenciales de acceso.</param>
        /// <returns>Devuelve los datos del usuario si las credenciales son válidas.</returns>
        [HttpPost("Login")]
        public IActionResult Login([FromBody] Usuario loginUser)
        {
            // Buscar usuario por correo
            var usuario = _dbContext.Usuarios.FirstOrDefault(u => u.Correo == loginUser.Correo);

            if (usuario == null)
                return Unauthorized(new { msj = "Credenciales incorrectas" });

            // 🔒 VERIFICAR CONTRASEÑA HASHEADA
            if (!PasswordHelper.VerifyPassword(loginUser.Contrasena, usuario.Contrasena))
                return Unauthorized(new { msj = "Credenciales incorrectas" });

            // No devolver la contraseña en la respuesta
            var usuarioRespuesta = new
            {
                usuario.IdUsuario,
                usuario.Nombre,
                usuario.Correo,
                usuario.Estado
            };

            return Ok(new { msj = "Login exitoso", response = usuarioRespuesta });
        }

        /// <summary>
        /// Obtiene la lista de todos los usuarios registrados.
        /// </summary>
        /// <returns>Devuelve una lista de usuarios junto con sus roles.</returns>
        [HttpGet("Lista")]
        public IActionResult GetUsuarios()
        {
            try
            {
                var usuarios = _dbContext.Usuarios
                    .Include(u => u.IdRols)
                    .AsNoTracking()
                    .ToList();

                foreach (var usuario in usuarios)
                {
                    usuario.IdRols ??= new List<Role>();
                }

                var usuariosDTO = _mapper.Map<List<UsuarioDTO>>(usuarios);

                return Ok(new { msj = "ok", response = usuariosDTO });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = "Error interno del servidor", detalle = ex.Message });
            }
        }

        /// <summary>
        /// Obtiene un usuario específico por su ID.
        /// </summary>
        /// <param name="idUsuario">ID del usuario a obtener.</param>
        /// <returns>Devuelve los datos del usuario solicitado.</returns>
        [Authorize]
        [HttpGet("Obtener/{idUsuario:int}")]
        public IActionResult GetUsuario(int idUsuario)
        {
            var usuario = _dbContext.Usuarios.Include(u => u.IdRols).FirstOrDefault(u => u.IdUsuario == idUsuario);

            if (usuario == null)
                return NotFound(new { msj = "Usuario no encontrado" });

            var usuarioDTO = _mapper.Map<UsuarioDTO>(usuario);
            return Ok(new { msj = "ok", response = usuarioDTO });
        }

        /// <summary>
        /// Edita los datos de un usuario existente.
        /// </summary>
        /// <param name="idUsuario">ID del usuario a editar.</param>
        /// <param name="usuarioEditado">Objeto Usuario con los nuevos valores.</param>
        /// <returns>Devuelve un mensaje de confirmación si la edición fue exitosa.</returns>
        [Authorize]
        [HttpPut("Editar/{idUsuario:int}")]
        public IActionResult EditarUsuario(int idUsuario, [FromBody] Usuario usuarioEditado)
        {
            var usuario = _dbContext.Usuarios.Find(idUsuario);
            if (usuario == null)
                return NotFound(new { msj = "Usuario no encontrado" });

            try
            {
                usuario.Nombre = usuarioEditado.Nombre ?? usuario.Nombre;
                usuario.Correo = usuarioEditado.Correo ?? usuario.Correo;
                usuario.Estado = usuarioEditado.Estado;

                // 🔒 SI SE ENVÍA UNA NUEVA CONTRASEÑA, HASHEARLA
                if (!string.IsNullOrEmpty(usuarioEditado.Contrasena))
                {
                    usuario.Contrasena = PasswordHelper.HashPassword(usuarioEditado.Contrasena);
                }

                _dbContext.Usuarios.Update(usuario);
                _dbContext.SaveChanges();
                return Ok(new { msj = "Usuario actualizado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = ex.Message });
            }
        }

        /// <summary>
        /// Elimina un usuario de la base de datos.
        /// </summary>
        /// <param name="idUsuario">ID del usuario a eliminar.</param>
        /// <returns>Devuelve un mensaje de confirmación si la eliminación fue exitosa.</returns>
        [Authorize]
        [HttpDelete("Eliminar/{idUsuario:int}")]
        public IActionResult EliminarUsuario(int idUsuario)
        {
            var usuario = _dbContext.Usuarios.Find(idUsuario);
            if (usuario == null)
                return NotFound(new { msj = "Usuario no encontrado" });

            try
            {
                _dbContext.Usuarios.Remove(usuario);
                _dbContext.SaveChanges();
                return Ok(new { msj = "Usuario eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { msj = ex.Message });
            }
        }
    }
}