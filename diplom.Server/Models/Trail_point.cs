using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace diplomServer.Models
{

    public class Trail_point
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Trail_pointId { get; set; }

        [ForeignKey(nameof(Trail))]
        public int TrailId { get; set; }

        [ForeignKey(nameof(Point))]
        public int PointId { get; set; }

        public Trail Trail { get; set; }
        public Point Point { get; set; }
    }
}
