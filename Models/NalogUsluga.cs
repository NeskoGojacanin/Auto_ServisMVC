using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    [Table("NalogUsluga")]
    public class NalogUsluga
    {
        [Key]
        [Column(Order = 0)]
        public int id_nalog { get; set; }

        [Key]
        [Column(Order = 1)]
        public int id_usluga { get; set; }

        [Required]
        public int kolicina { get; set; }

        [ForeignKey("id_nalog")]
        public ServisniNalog ServisniNalog { get; set; }

        [ForeignKey("id_usluga")]
        public Usluga Usluga { get; set; }
    }
}