using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    [Table("Vozilo")]
    public class Vozilo
    {
        [Key]
        public int id_vozilo { get; set; }

        [Required]
        [StringLength(20)]
        public string marka { get; set; }

        [Required]
        [StringLength(50)]
        public string model { get; set; }

        public int? godiste { get; set; }

        [Required]
        [StringLength(15)]
        public string tablice { get; set; }

        [StringLength(50)]
        public string broj_sasije { get; set; }

        public int? kilometraza { get; set; }

        [Required]
        public int id_klijent { get; set; }

        [ForeignKey("id_klijent")]
        public Klijent Klijent { get; set; }
    }
}