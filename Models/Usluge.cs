using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    [Table("Usluga")]
    public class Usluga
    {
        [Key]
        public int id_usluga { get; set; }

        [Required]
        [StringLength(100)]
        public string naziv { get; set; }

        [StringLength(500)]
        public string opis { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal cijena { get; set; }

        public int? trajanje { get; set; }
    }
}