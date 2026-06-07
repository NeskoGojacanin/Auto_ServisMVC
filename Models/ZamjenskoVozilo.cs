using System.ComponentModel.DataAnnotations;

namespace Auto_ServisMVC.Models
{
    public class ZamjenskoVozilo
    {
        [Key]
        public int id_zamjensko_vozilo { get; set; }

        public string marka { get; set; }

        public string model { get; set; }

        public string registracija { get; set; }

        public bool status { get; set; }

        public virtual ICollection<IznajmljivanjeZamjenskogVozila>? Iznajmljivanja { get; set; }
    }
}