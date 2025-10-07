using System;
using System.Collections.Generic;

namespace GestionUsuariosAPI.Models;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; }
    public string Correo { get; set; }
    public string Contrasena { get; set; }  // sin ñ
    public bool Estado { get; set; }

    public virtual ICollection<Role> IdRols { get; set; } = new List<Role>();
}

