using Microsoft.AspNetCore.Mvc;

namespace GestaoCarros.Controllers
{
    public class FipeController : Controller
    {
        [HttpGet]
        public IActionResult Consulta()
        {
            return View(); // Vai procurar Views/Fipe/Consulta.cshtml
        }
    }
}
