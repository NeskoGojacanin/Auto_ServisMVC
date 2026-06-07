using Microsoft.EntityFrameworkCore;

namespace Auto_ServisMVC.Models
{
    public class Auto_Servis_context : DbContext
    {
        public DbSet<Auto_ServisMVC.Models.Klijent> Klijent { get; set; } = default!;
        public Auto_Servis_context(DbContextOptions<Auto_Servis_context> options)
            : base(options)
        {
        }

        public DbSet<Dobavljac> Dobavljac { get; set; }
        public DbSet<Dio> Dio { get; set; }
        public DbSet<Usluga> Usluga { get; set; }
        //public DbSet<Klijent> Klijent { get; set; }
        public DbSet<Vozilo> Vozilo { get; set; }
    }
}