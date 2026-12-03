using Microsoft.AspNetCore.Mvc;

namespace YourProject.Controllers
{
    public class TimeController : Controller
    {
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GetTime()
        {
            var time = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
            return Json(time);
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}