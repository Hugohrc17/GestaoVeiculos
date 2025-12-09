using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestãoCarros.Controllers
{
    [Route("/Relatorio")]
    public class RelatorioController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View("~/Views/Relatorio/Index.cshtml");
        }

        [HttpGet("/Relatorio/Count")]
        [Authorize]
        public IActionResult ContarRelatorios()
        {
            return Ok(new { count = 0 });
        }
    }
}
