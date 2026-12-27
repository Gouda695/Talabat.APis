using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace Talabat.APis.Controllers
{
    public class FallbackController : Controller
    {
        public IActionResult Index()
        {
            return PhysicalFile(
                Path.Combine(HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().WebRootPath, "index.html"),
                "text/html"
            );
        }
    }
}
