namespace Light.Easy.Web.Otelo.Controllers
{
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Mvc;

    [Route("{controller}")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new OrderDTO() { 
                customer = new CustomerDTO() { 
                    firstname = "stefan"
                }
            });
        }
    }
}
