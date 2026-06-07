using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    public class UgradjeniDio
    {
        public int id_nalog { get; set; }

        public int id_dio { get; set; }

        public int kolicina { get; set; }

        [ForeignKey("id_nalog")]
        public virtual ServisniNalog? ServisniNalog { get; set; }

        [ForeignKey("id_dio")]
        public virtual Dio? Dio { get; set; }
    }
}