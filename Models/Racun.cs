using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    public class Racun
    {
        [Key]
        public int id_racun { get; set; }

        public DateTime datum_izdavanja { get; set; }

        public decimal ukupan_iznos { get; set; }

        public string? nacin_placanja { get; set; }

        public bool placen { get; set; }

        public int id_nalog { get; set; }

        [ForeignKey("id_nalog")]
        public virtual ServisniNalog? ServisniNalog { get; set; }
    }
}