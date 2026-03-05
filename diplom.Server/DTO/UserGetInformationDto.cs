using Microsoft.Identity.Client;

namespace diplom.Server.DTO
{
    public class UserGetInformationDto
    {
        public UserInformationDto userInformationDto {  get; set; }
        public List<TrailResponseDto> SavedRoutes { get; set; }
    }
}
