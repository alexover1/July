using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace July.Web.Pages;

public class IndexModel : PageModel
{
    public IActionResult OnGetClock()
    {
        var now = DateTime.Now;
        return Content($"{now:HH:mm:ss}", "text/html");
    }
}
