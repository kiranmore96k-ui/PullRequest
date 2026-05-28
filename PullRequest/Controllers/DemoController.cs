using Microsoft.AspNetCore.Mvc;

namespace PullRequest.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
