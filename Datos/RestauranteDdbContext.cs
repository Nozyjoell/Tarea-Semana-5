using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Restaurante.Datos.Entidades;

namespace Restaurante.Datos
{
    public class RestauranteDdbContext:DbContext
    {

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categoriass> Categorias { get; set; }
        public DbSet<Usuarioss> Usuarios { get; set; }

        public DbSet<Roless> Roles { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=JOEL\\MSSQLSERVER03;uid=sa;pwd=Usuario2070*;database=restaurante;" +
                "Trusted_Connection=true;TrustServerCertificate=true");

        }
    }
}
