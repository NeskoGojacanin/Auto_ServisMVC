using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    public class OcjenaKomentar
    {
        [Key]
        public int id_ocjena { get; set; }

        public int ocjena { get; set; }

        public string? komentar { get; set; }

        public DateTime datum { get; set; }

        public int id_klijent { get; set; }

        public int id_nalog { get; set; }

        [ForeignKey("id_klijent")]
        public virtual Klijent? Klijent { get; set; }

        [ForeignKey("id_nalog")]
        public virtual ServisniNalog? ServisniNalog { get; set; }
    }
}