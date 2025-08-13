using Microsoft.EntityFrameworkCore;
using PetshopBackend.Models;

namespace PetshopBackend.Data
{
    public class PetshopContext : DbContext
    {
        public PetshopContext(DbContextOptions<PetshopContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Papel> Papeis { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Agendamento> Agendamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacionamentos
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Papel)
                .WithMany(p => p.Usuarios)
                .HasForeignKey(u => u.PapelId);

            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Cliente)
                .WithMany()
                .HasForeignKey(p => p.ClienteId);

            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Pet)
                .WithMany()
                .HasForeignKey(a => a.PetId);

            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.CriadoPor)
                .WithMany()
                .HasForeignKey(a => a.CriadoPorId);

            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.Tosador)
                .WithMany()
                .HasForeignKey(a => a.TosadorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Agendamento>()
                .HasOne(a => a.GerenteTosador)
                .WithMany()
                .HasForeignKey(a => a.GerenteTosadorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
