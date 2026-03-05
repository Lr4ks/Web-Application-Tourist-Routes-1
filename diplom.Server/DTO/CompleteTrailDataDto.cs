using System.ComponentModel.DataAnnotations;

namespace diplom.Server.DTO
{
    public class CompleteTrailDataDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public double[][] DistanceMatrix { get; set; }
        [Required]
        public double[][] TimeMatrix { get; set; }
        [Required]
        public List<PointDto> Points { get; set; }
        [Required]
        public List<EdgeDto> Edges { get; set; }
    }
}
