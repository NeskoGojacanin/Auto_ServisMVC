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

        public DbSet<Zaposleni> Zaposleni { get; set; }
        public DbSet<Termin> Termin { get; set; }
        public DbSet<ZamjenskoVozilo> ZamjenskoVozilo { get; set; }
        public DbSet<ServisniNalog> ServisniNalog { get; set; }
        public DbSet<Racun> Racun { get; set; }
        public DbSet<OcjenaKomentar> OcjenaKomentar { get; set; }
        public DbSet<NalogUsluga> NalogUsluga { get; set; }
        public DbSet<UgradjeniDio> UgradjeniDio { get; set; }
        public DbSet<IznajmljivanjeZamjenskogVozila> IznajmljivanjeZamjenskogVozila { get; set; }

        //DODATO
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NalogUsluga>()
                .HasKey(x => new { x.id_nalog, x.id_usluga });

            modelBuilder.Entity<UgradjeniDio>()
                .HasKey(x => new { x.id_nalog, x.id_dio });

            base.OnModelCreating(modelBuilder);
        }
        //-----------------------------------------------------------



    }
}