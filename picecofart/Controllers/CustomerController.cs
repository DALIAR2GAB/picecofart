using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using picecofart.DTO;
using picecofart.RAEPO.customer;

namespace picecofart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IRepocustomer _repocustomer;
        public CustomerController(IRepocustomer repocustomer)
        {
            _repocustomer = repocustomer;
        }

        [HttpPost("AddCustomer only")]
        public IActionResult Addcustomer(customerdto dto)
        {
            try
            {
                _repocustomer.AddCustomer(dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }


        [HttpPost("AddCustomer with all")]
        public IActionResult Addcustomerwithall(customerdto2 dto)
        {
            try
            {
                _repocustomer.Addcustonerwithall(dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("get by id")]
        public IActionResult getbyid(int id)
        {
            try
            {
                var res = _repocustomer.getbyid(id);

                return Ok(res);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
