using Microsoft.AspNetCore.Mvc;

namespace MongoDbMvc.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
