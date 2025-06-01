using Microsoft.EntityFrameworkCore;
using Police_Station.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Police_Station.Data
{
    public class LocalDatabase :DbContext
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Cases> Cases { get; set; }
        public DbSet<CasesFiles> CasesFiles { get; set; }
        public DbSet<Log> Logs { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
           // optionsBuilder.UseSqlServer("Server=db11891.public.databaseasp.net;Database=db11891;User Id=db11891;Password=P=r89G?c@2fM;Encrypt=True;TrustServerCertificate=True;");
            optionsBuilder.UseSqlServer("Data Source=SQL6033.site4now.net;Initial Catalog=db_ab0a1a_policecases;User Id=db_ab0a1a_policecases_admin;Password=MMMKb7tvfkr4");
            // optionsBuilder.UseSqlServer("Server=DESKTOP-COOAS6G;Database=PoliceCases;User ID=sa;Password=12345678;TrustServerCertificate=True;");
            //  optionsBuilder.UseSqlServer("Server=POLICE\\SQLEXPRESS,1433;Database=PoliceCases;User ID=sa;Password=123ABcd45;TrustServerCertificate=True;");
        }
    }
}
