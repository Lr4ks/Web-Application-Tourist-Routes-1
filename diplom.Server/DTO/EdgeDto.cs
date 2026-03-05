namespace diplom.Server.DTO
{
    public class EdgeDto
    {

        public int FromPointId { get; set; }

        public int ToPointId { get; set; }

        public int Distance { get; set; } 
        public double DistanceCriteria { get; set; }
        public int Time { get; set; } 
        public double TimeCriteria { get; set; }
    }
}
