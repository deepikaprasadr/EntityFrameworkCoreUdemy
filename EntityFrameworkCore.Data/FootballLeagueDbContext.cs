using Microsoft.EntityFrameworkCore;
using EntityFrameworkCore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace EntityFrameworkCore.Data
{
    public class FootballLeagueDbContext : DbContext
    {
        //private string DbPath;

        //public FootballLeagueDbContext()
        //{
        //    var folder = Environment.SpecialFolder.LocalApplicationData;
        //    var path = Environment.GetFolderPath(folder);
        //    DbPath = Path.Combine(path, "FootballLeague_EfCore.db");
        //}
        public FootballLeagueDbContext()
        {
            var folder= Environment.SpecialFolder.LocalApplicationData;
            var path= Environment.GetFolderPath(folder);
            DbPath = Path.Combine(path, "FootballLeague_EfCore.db");
        }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Coach> Coaches { get; set; }
        public string DbPath { get; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //  base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer
                ($"Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog=FootballLeague_EfCore; " +
                "Encrypt=False");//.LogTo(Console.WriteLine,LogLevel.Information)
               // .EnableSensitiveDataLogging()
               // .EnableDetailedErrors();
            //EnableDetailedErrors() do not do in production
            // .EnableSensitiveDataLogging(); do not do this in production, it will log sensitive data like passwords, connection strings, etc.
            //using Microsoft.Extensions.Logging was used to log;
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //when seeding we need to provide the primary key value for the entity, otherwise we will get an error
            modelBuilder.Entity<Team>().HasData(
                    new Team
                    {
                        TeamId = 1,
                        Name = "Tivoli Gardens FC",
                        CreatedDate = DateTimeOffset.UtcNow.DateTime
                    },
                   new Team
                   {
                       TeamId = 2,
                       Name = "WaterHouse F.C.",
                       CreatedDate = DateTimeOffset.UtcNow.DateTime
                   },
                    new Team
                    {
                        TeamId = 3,
                        Name = "Humble Lions F.C.",
                        CreatedDate = DateTimeOffset.UtcNow.DateTime
                    }
                );
        }
    }
}
