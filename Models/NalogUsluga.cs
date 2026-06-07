using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    public class NalogUsluga
    {
        public int id_nalog { get; set; }

        public int id_usluga { get; set; }

        public int kolicina { get; set; }

        [ForeignKey("id_nalog")]
        public virtual ServisniNalog? ServisniNalog { get; set; }

        [ForeignKey("id_usluga")]
        public virtual Usluga? Usluga { get; set; }
    }
}