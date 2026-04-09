using Microsoft.AspNetCore.Mvc;

namespace LuxAuto.Controllers
{
    public class TransactionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
