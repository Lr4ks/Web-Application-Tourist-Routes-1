using Microsoft.AspNetCore.Mvc;
using diplom.Server.Repositories;
using diplom.Server.DTO;
using diplom.Server.Services;

namespace diplom.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrailController : ControllerBase
{
    private readonly TrailService _trailService;

    public TrailController(TrailService trailService)
    {
        _trailService = trailService;
    }

    [HttpPost("save")]
    public async Task<IActionResult> SaveCompleteTrailDataAsync([FromBody] CompleteTrailDataDto trailData)
    {
        if (trailData == null)
        {
            return BadRequest(new { Error = "Данные маршрута не могут быть пустыми." });
        }

        try
        {
            var result = await _trailService.SaveCompleteTrailDataAsync(trailData);

            if (result is OkObjectResult okResult)
            {
                return Ok(okResult.Value);
            }

            return result;
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "Внутренняя ошибка сервера", Details = ex.Message });
        }
    }

    [HttpGet("get")]
    public async Task<IActionResult> GetUserProfileDataAsync(int userId)
    {
        try
        {
            var result = await _trailService.GetUserProfileDataAsync(userId);

                return Ok(result);
            
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "Внутренняя ошибка сервера", Details = ex.Message });
        }
    }
}