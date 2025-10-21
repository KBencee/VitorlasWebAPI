using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace VitorlasWebAPI.Models
{
    public class Tura
    {
        public int Id { get; set; }
        public int HajoRegiszter { get; set; }
        public int Nap { get; set; }
        public int Szemely { get; set; }

        [ForeignKey(nameof(HajoRegiszter))]
        [JsonIgnore]
        public Hajo? Hajo { get; set; } 
    }
}
