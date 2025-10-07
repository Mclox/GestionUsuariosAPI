using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GestionUsuariosAPI.Models;

public partial class GestionUsuariosContext : DbContext
{
    public GestionUsuariosContext()
    {
    }

    public GestionUsuariosContext(DbContextOptions<GestionUsuariosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    if (!optionsBuilder.IsConfigured)
    //    {
    //        // Usa la cadena de conexión desde la configuración (appsettings.json)
    //        optionsBuilder.UseSqlServer("Name=GestionUsuariosConnection");
    //    }
    //}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Roles__2A49584CA96C3F38");

            entity.Property(e => e.NombreRol).HasMaxLength(50);

            entity.HasMany(d => d.IdUsuarios).WithMany(p => p.IdRols)
                .UsingEntity<Dictionary<string, object>>(
                    "RolesUsuario",
                    r => r.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RolesUsuarios_Usuarios"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("IdRol")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RolesUsuarios_Roles"),
                    j =>
                    {
                        j.HasKey("IdRol", "IdUsuario");
                        j.ToTable("RolesUsuarios");
                    });
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuarios__5B65BF97046B499A");

            entity.Property(e => e.Correo).HasMaxLength(100);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
