using Microsoft.AspNetCore.Mvc;
namespace CafeMenu.API.Controllers
{
    public class CustomerController:Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}