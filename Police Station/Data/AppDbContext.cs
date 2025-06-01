using Microsoft.EntityFrameworkCore;
using Microsoft.Office.Interop.Word;
using Police_Station.Migrations;
using Police_Station.Migrations.LocalDatabaseMigrations;
using Police_Station.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Police_Station.Data
{
    public class AppDbContext :DbContext
    {
        public DbSet<Users> Users {  get; set; }
        public DbSet<Cases> Cases {  get; set; }
        public DbSet<CasesFiles> CasesFiles {  get; set; }
        public DbSet<Log> Logs { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            //optionsBuilder.UseSqlServer("Data Source=SQL6033.site4now.net;Initial Catalog=db_ab0a1a_policecases;User Id=db_ab0a1a_policecases_admin;Password=MMMKb7tvfkr4");
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PoliceCases;TrustServerCertificate=True;");
            //  optionsBuilder.UseSqlServer("Server=POLICE\\SQLEXPRESS,1433;Database=PoliceCases;User ID=sa;Password=123ABcd45;TrustServerCertificate=True;");
        }
    }
}

