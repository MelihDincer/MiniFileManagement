using Microsoft.AspNetCore.Mvc;

namespace FileManagement.Frontend.Controllers;

public class ErrorController : Controller
{

   [Route("Error/{code}")]
    public IActionResult Index(int code)
    {
        return View("Error404");
    }

}