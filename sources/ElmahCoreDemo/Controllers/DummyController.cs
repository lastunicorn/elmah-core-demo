using Microsoft.AspNetCore.Mvc;

namespace DustInTheWind.ElmahCoreDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DummyController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Content("... and then there will be cake.");
        }
    }
}
