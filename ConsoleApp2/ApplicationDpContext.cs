using Microsoft.EntityFrameworkCore;


namespace ConsoleApp2
{
    internal class ApplicationDpContext:DbContext
    {
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=Asp15_EF;TrustServerCertificate=True;Trusted_Connection=True");
        }
    }
}
