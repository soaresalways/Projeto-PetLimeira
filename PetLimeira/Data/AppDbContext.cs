using Microsoft.EntityFrameworkCore;
using PetLimeira.Models;

namespace PetLimeira.Data
{
    internal class BancoContext : DbContext
    {
        public DbSet<Tutor> ControleTutor { get; set; }

        public DbSet<Usuario> ControleUsuario { get; set; }

        public DbSet<Pet> ControlePet { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string conexao = "Server=localhost;Database=petlimeira;User=root;Password=;";

            base.OnConfiguring(options);

            options.UseMySql(
                conexao,
                ServerVersion.AutoDetect(conexao)
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>()
                .ToTable("usuarios");

            // grava o enum Sexo como texto ("M" ou "F") em vez de número
            modelBuilder.Entity<Pet>()
                .Property(p => p.Sexo)
                .HasConversion<string>();
        }
    }
}