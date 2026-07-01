using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HotelMini.Controllers
{
    // Changed base class from ApiController to ControllerBase to fix CS0246
    public class HomeController : ControllerBase
    {
        [HttpGet]
        [Route("")]
        public IActionResult Index()
        {
            return Ok(new
            {
                status = 200,
                message = "HotelMini API is running"
            });
        }
    }
}