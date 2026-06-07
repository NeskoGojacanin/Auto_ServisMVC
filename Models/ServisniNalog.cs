using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    public class ServisniNalog
    {
        [Key]
        public int id_nalog { get; set; }

        public DateTime datum_otvaranja { get; set; }

        public DateTime? datum_zatvaranja { get; set; }

        public string opis_kvara { get; set; }

        public decimal? cijena { get; set; }

        public string? prioritet { get; set; }

        public bool status { get; set; }

        public int id_vozilo { get; set; }

        public int id_zaposleni { get; set; }

        public int? id_termin { get; set; }

        [ForeignKey("id_vozilo")]
        public virtual Vozilo? Vozilo { get; set; }

        [ForeignKey("id_zaposleni")]
        public virtual Zaposleni? Zaposleni { get; set; }

        [ForeignKey("id_termin")]
        public virtual Termin? Termin { get; set; }

        public virtual Racun? Racun { get; set; }

        public virtual ICollection<NalogUsluga>? NalogUsluge { get; set; }

        public virtual ICollection<UgradjeniDio>? UgradjeniDjelovi { get; set; }

        public virtual ICollection<OcjenaKomentar>? OcjeneKomentari { get; set; }

        public virtual ICollection<IznajmljivanjeZamjenskogVozila>? Iznajmljivanja { get; set; }
    }
}