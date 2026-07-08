using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lamasat_MVC.Controllers {
    // This blocks anyone who doesn't have the "Admin" role claim
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller {
        // URL Route: /Admin/Dashboard
        public IActionResult Dashboard() {
            return View();
        }
    }
}