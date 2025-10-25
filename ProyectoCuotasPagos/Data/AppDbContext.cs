using Microsoft.EntityFrameworkCore;
using ProyectoCuotasPagos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ProyectoCuotasPagos.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        protected override void OnConfiguring(DbContextOptionsBuilder
       optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

                optionsBuilder.UseSqlServer(@"Server=DESKTOP-NFDMETJ\MSSQLSERVER26;Database=ProyectoCuotasPagos;
                Trusted_Connection=True;TrustServerCertificate=True");
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Correo)
            .IsUnique();
        }
    }
}