using Microsoft.EntityFrameworkCore;

namespace Minsa.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var entity = modelBuilder.Entity<Usuario>();

            entity.ToTable("usuarios", "public");// 👈 SOLUCIÓN CLAVE // 👈 AQUÍ ESTÁ LA CLAVE // 👈 tabla correcta

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Usuarios).HasColumnName("usuario");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Telefono).HasColumnName("telefono");
            entity.Property(e => e.Secreto_2fa).HasColumnName("secreto_2fa");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.Fecha_Creacion).HasColumnName("fecha_creacion");
        }
    }
}