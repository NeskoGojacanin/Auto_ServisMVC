using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    [Table("UgradjeniDio")]
    public class UgradjeniDio
    {
        public int id_nalog { get; set; }

        public int id_dio { get; set; }

        public int kolicina { get; set; }

        [ForeignKey("id_nalog")]
        public ServisniNalog ServisniNalog { get; set; }

        [ForeignKey("id_dio")]
        public Dio Dio { get; set; }
    }
}