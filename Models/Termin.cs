using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    public class Termin
    {
        [Key]
        public int id_termin { get; set; }

        public DateTime datum { get; set; }

        public TimeSpan vrijeme { get; set; }

        [Column("status_t")]
        public bool status_termina { get; set; }

        public int id_vozilo { get; set; }

        [ForeignKey("id_vozilo")]
        public virtual Vozilo? Vozilo { get; set; }

        public virtual ICollection<ServisniNalog>? ServisniNalozi { get; set; }
    }
}

