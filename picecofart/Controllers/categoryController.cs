using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using picecofart.DTO;
using picecofart.RAEPO.category;

namespace picecofart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class categoryController : ControllerBase
    {
        private readonly IRepocategory _repo;
        public categoryController(IRepocategory repocategory)
        {
            _repo = repocategory;
        }

        [HttpPost("Add category")]
        public IActionResult AddCategory(categorydto2 dto)
        {
            try
            {
                _repo.Addcategory(dto);
                return Ok(dto);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("Get all")]
        public IActionResult Getall()
        {
            var res = _repo.getall();
            return Ok(res);
        }
        [HttpPut("Update category/{id:int}")]
        public IActionResult Update(categorydto2 dto,int id)
        {
            try
            {
                var res = _repo.updatecategory(dto, id);
                if (!res)
                {
                    return NotFound();
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete category/{id:int}")]
        public IActionResult deltebyid(int id)
        {
            try
            {
                var res=_repo.deltebyid(id);
                if (!res)
                {
                    return NotFound();
                }
                return Ok(res);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
