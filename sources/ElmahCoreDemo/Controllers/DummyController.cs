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
            return Content("The cake is a lie!");
        }
    }
}
