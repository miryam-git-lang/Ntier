using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NtierApp.Core.Models;
using NtierApp.DAL.Configurations;

namespace NtierApp.DAL.Context
{
    public class NtierDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (!optionsBuilder.IsConfigured)
				optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=UsersDb;Trusted_Connection=True; TrustServerCertificate=True;");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(NtierDbContext).Assembly);
			base.OnModelCreating(modelBuilder);
		}
	}
}
