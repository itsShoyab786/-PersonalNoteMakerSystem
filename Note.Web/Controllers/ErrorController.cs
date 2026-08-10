using Microsoft.AspNetCore.Mvc;

namespace Note.Web.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Error()
        {
            return View("Index");
        }

    }
}
