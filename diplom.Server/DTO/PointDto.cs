using System.ComponentModel.DataAnnotations;

namespace diplom.Server.DTO
{
    public class PointDto
    {
        public int Id{ get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int OrderId { get; set; }
    }
}
