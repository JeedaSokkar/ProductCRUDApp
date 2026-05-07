using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProductCRUDApp.Models;

namespace ProductCRUDApp.Data
{
    internal class ApplicationDBContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer(
                "server=.;database=ProductDB;trusted_connection=true;TrustServerCertificate=True"
            );
        }
    }
}