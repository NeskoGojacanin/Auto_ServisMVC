using System.ComponentModel.DataAnnotations;

namespace Auto_ServisMVC.Models
{
    public class Zaposleni
    {
        [Key]
        public int id_zaposleni { get; set; }

        public string ime { get; set; }

        public string prezime { get; set; }

        public string? telefon { get; set; }

        public string? email { get; set; }

        public DateTime? datum_zaposlenja { get; set; }

        public decimal? plata { get; set; }

        public string tip_zaposlenog { get; set; }

        public virtual ICollection<ServisniNalog>? ServisniNalozi { get; set; }
    }
}