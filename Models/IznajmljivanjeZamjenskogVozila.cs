using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto_ServisMVC.Models
{
    public class IznajmljivanjeZamjenskogVozila
    {
        [Key]
        public int id_iznajmljivanje { get; set; }

        public DateTime datum_preuzimanja { get; set; }

        public DateTime? datum_vracanja { get; set; }

        public int id_zamjensko_vozilo { get; set; }

        public int id_klijent { get; set; }

        public int id_nalog { get; set; }

        [ForeignKey("id_zamjensko_vozilo")]
        public virtual ZamjenskoVozilo? ZamjenskoVozilo { get; set; }

        [ForeignKey("id_klijent")]
        public virtual Klijent? Klijent { get; set; }

        [ForeignKey("id_nalog")]
        public virtual ServisniNalog? ServisniNalog { get; set; }
    }
}