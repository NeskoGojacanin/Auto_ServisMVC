using System.ComponentModel.DataAnnotations;

namespace Auto_ServisMVC.Models
{
    public class Dobavljac
    {
        [Key]
        public int id_dobavljac { get; set; }

        public string naziv { get; set; }

        public string telefon { get; set; }

        public string email { get; set; }
    }
}