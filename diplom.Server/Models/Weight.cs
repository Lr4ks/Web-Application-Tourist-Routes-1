using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using diplomServer.Models;

namespace diplom.Server.Models
{
    public class Weight
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WeightId { get; set; }

        public double Distance { get; set; }
        public double DistanceImportance { get; set; }

        public double Time { get; set; }
        public double TimeImportance { get; set; }

        [ForeignKey(nameof(Edge))]
        public int EdgeId { get; set; }
        public Edge Edge { get; set; }
    
    }
}


