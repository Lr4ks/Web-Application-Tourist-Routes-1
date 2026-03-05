using diplomServer.Models;
using System.ComponentModel.DataAnnotations;

namespace diplom.Server.DTO
{
    public class TrailDto
    {
        public Trail Trail { get; set; }
        public List<Point> Points { get; set; }
        public List<Edge> Edges { get; set; }


    }
}
