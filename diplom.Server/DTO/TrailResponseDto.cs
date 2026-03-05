using diplomServer.Models;

namespace diplom.Server.DTO
{
    public class TrailResponseDto
    {
        public string Name { get; set; }
        public List<PointDto> PointTrail { get; set; }
    }
}
