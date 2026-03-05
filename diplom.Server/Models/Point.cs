using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace diplomServer.Models
{
    public class Point
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PointId { get; set; }

        [Column(TypeName = "decimal(9,6)")] 
        public decimal Longitude { get; set; }

        [Column(TypeName = "decimal(9,6)")]
        public decimal Latitude { get; set; }
        public int OrderId { get; set; }
        public List<Edge> EdgesFrom { get; set; } = new List<Edge>();
        public List<Edge> EdgesTo { get; set; } = new List<Edge>();
        public List<Trail_point> TrailPoints { get; set; } = new List<Trail_point>();
        
    }
}
