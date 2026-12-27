using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.APis.Errors;

namespace Talabat.APis.Controllers
{
    [Route("errors/{Code}")]
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = true)] 
    public class ErrorController : ControllerBase
    {
        public ActionResult Error(int Code)
        {
            return StatusCode(Code, new ApiResponse(Code));
        }
    }
}
