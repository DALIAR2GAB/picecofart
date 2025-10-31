using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using picecofart.DTO;
using picecofart.RAEPO.picecofart;

namespace picecofart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class piciceofartController : ControllerBase
    {
        private readonly IRepopicecofart _repo;
        public piciceofartController(IRepopicecofart repopicecofart)
        {
            _repo = repopicecofart;
        }

        [HttpPost("Add picie of art")]   
        public IActionResult addpicecofart(artpicecdto dto)
        {
            try
            {
                _repo.Addpicecofart(dto);
                return Ok();
            }catch (Exception ex)
            {
                
                return BadRequest(ex.Message);
            }
        }
    }
}
