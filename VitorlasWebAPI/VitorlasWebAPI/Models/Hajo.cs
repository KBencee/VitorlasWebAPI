using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace VitorlasWebAPI.Models
{
    public class Hajo
    {
        [Key]
        public int Regiszter { get; set; }
        public string Nev { get; set; }
        public string Tipus { get; set; }
        public int Utas { get; set; }
        public int Dij { get; set; }

        public ICollection<Tura> Turak { get; set; }
    }
}
