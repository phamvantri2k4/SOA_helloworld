using Microsoft.AspNetCore.Mvc;
using AuthService.Models;
namespace AuthService.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class HelloController : ControllerBase
    {
        [HttpGet]
        public ActionResult<String> Get() {
            return "Hello World";
        }
    }
}
    