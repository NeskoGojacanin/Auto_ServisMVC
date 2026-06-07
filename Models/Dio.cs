using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    [Table("Dio")]
    public class Dio
    {
        [Key]
        public int id_dio { get; set; }

        [Required]
        [StringLength(100)]
        public string naziv { get; set; }

        [StringLength(100)]
        public string proizvodjac { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal cijena { get; set; }

        [Required]
        public int kolicina_na_stanju { get; set; }

        [Required]
        public int id_dobavljac { get; set; }

        [ForeignKey("id_dobavljac")]
        public Dobavljac Dobavljac { get; set; }
    }
}