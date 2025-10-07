using AutoMapper;
using GestionUsuariosAPI.DTOs;
using GestionUsuariosAPI.Models;

namespace GestionUsuariosAPI.Mappings
{
    /// <summary>
    /// Configuración de AutoMapper para mapear entidades y DTOs del sistema de gestión de usuarios.
    /// </summary>
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            /// <summary>
            /// Mapea la entidad <see cref="Role"/> hacia <see cref="RolDTO"/>.
            /// </summary>
            CreateMap<Role, RolDTO>();

            /// <summary>
            /// Mapea la entidad <see cref="Usuario"/> hacia <see cref="UsuarioDTO"/>,
            /// incluyendo la relación con los roles asociados.
            /// </summary>
            CreateMap<Usuario, UsuarioDTO>()
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.IdRols ?? new List<Role>()));

            /// <summary>
            /// Mapeos inversos para creación de entidades desde DTOs.
            /// </summary>
            CreateMap<CrearUsuarioDTO, Usuario>();
            CreateMap<CrearRolDTO, Role>();
        }
    }
}
