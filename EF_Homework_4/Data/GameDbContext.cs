using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EF_Homework_4.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Homework_4.Data
{
    public class GameDbContext : DbContext
    {
        private readonly string _connectionString;

        public GameDbContext(DbContextOptions<GameDbContext> options)
            : base(options)
        {
        }

        public GameDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DbSet<Game> Games { get; set; }
        public DbSet<Studio> Studios { get; set; }
        public DbSet<Country> Countries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }
    }
}
