using Microsoft.EntityFrameworkCore;
using Police_Station.Models;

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
            //optionsBuilder.UseSqlServer("Server=DESKTOP-7GRAGVK;Database=PoliceCases;Integrated Security=True;TrustServerCertificate=True;Connection Timeout=300;");
            //optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PoliceCasesTestEyad;Integrated Security=True;TrustServerCertificate=True;Connection Timeout=300;");
            //optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=PoliceCases;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;");
            //optionsBuilder.UseSqlServer("Server=BADARY\\SQLEXPRESS;Database=PoliceDP;User Id=sa;Password=MKb7tvfkr4;");
            //optionsBuilder.UseSqlServer("Server=POLICE\\SQLEXPRESS,1433;Database=PoliceCases;User ID=sa;Password=123ABcd45;TrustServerCertificate=True;");
            //optionsBuilder.UseSqlServer("Server=192.168.1.10\\SQLEXPRESS,1433;Database=PoliceCases;User ID=sa;Password=12601Ed;TrustServerCertificate=True;");
            /*PoliceDp*/
            optionsBuilder.UseSqlServer("Server=196.202.3.81,1433\\SQLEXPRESS;Database=PoliceCases;User Id=sa;Password=MKb7tvfkr4;");
            //optionsBuilder.UseSqlServer("Server=dairut\\SQLEXPRESS;Database=PoliceCases;User Id=sa;Password=MKb7tvfkr4;");
        }
    }
}

