using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    [Table("Klijent")]
    public class Klijent
    {
        [Key]
        public int id_klijent { get; set; }

        [Required]
        [StringLength(20)]
        public string ime { get; set; }

        [Required]
        [StringLength(30)]
        public string prezime { get; set; }

        [StringLength(15)]
        public string telefon { get; set; }

        [StringLength(150)]
        public string adresa { get; set; }

        [Required]
        public int id_korisnik { get; set; }
    }
}