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
            throw new NotImplementedException("The cake is a lie!");

            return Content("The cake is a lie!");
        }
    }
}
