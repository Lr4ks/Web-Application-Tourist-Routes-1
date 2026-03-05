using diplomServer.Models;
using global::diplom.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace diplom.Server.Controllers
{

    namespace diplom.Server.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class EdgeController : ControllerBase
        {
            private readonly EdgeService _edgeService;

            public EdgeController(EdgeService edgeService)
            {
                _edgeService = edgeService;
            }

            [HttpGet]
            public async Task<ActionResult<List<Edge>>> GetAllEdges()
            {
                var edges = await _edgeService.GetAllEdgesAsync();
                return Ok(edges);
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<Edge>> GetEdgeById(int id)
            {
                var edge = await _edgeService.GetEdgeByIdAsync(id);
                if (edge == null)
                {
                    return NotFound();
                }
                return Ok(edge);
            }

            [HttpPost]
            public async Task<ActionResult> AddEdge([FromBody] Edge edge)
            {
                await _edgeService.AddEdgeAsync(edge);
                return CreatedAtAction(nameof(GetEdgeById), new { id = edge.EdgeId }, edge);
            }

            [HttpPut("{id}")]
            public async Task<ActionResult> UpdateEdge(int id, [FromBody] Edge edge)
            {
                if (id != edge.EdgeId)
                {
                    return BadRequest();
                }

                var result = await _edgeService.UpdateEdgeAsync(edge);
                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<ActionResult> DeleteEdge(int id)
            {
                var result = await _edgeService.DeleteEdgeAsync(id);
                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
        }
    }
}
