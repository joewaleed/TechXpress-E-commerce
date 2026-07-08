using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Lamasat_reimagined.Controllers {
    public class LanguageController : Controller {

        [HttpPost]
        public IActionResult Index(string culture) {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true }
            );
            string returnurl = Request.Headers.Referer.ToString();
            if (string.IsNullOrEmpty(returnurl)) {
                returnurl = "/";
            }
            return Redirect(returnurl);
        }
    }
}