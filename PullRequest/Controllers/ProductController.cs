using Microsoft.AspNetCore.Mvc;

namespace PullRequest.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
