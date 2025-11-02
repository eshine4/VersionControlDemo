using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace VersionControlDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NameController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var myName = new { Name = "Madison Evanshine" };
            return Ok(myName);
        }
    }
}
