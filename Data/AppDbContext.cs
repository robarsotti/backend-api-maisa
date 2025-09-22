using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjetoMaisA.Models;

namespace ProjetoMaisA.Data
{
    public class AppDbContext : DbContext // Herda de DbContext do Entity Framework
    {
        // Constructor that receives DbContextOptions and passes it to the base class
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuarios> Usuarios { get; set; } // Represents the Usuarios table in the database
    }
}