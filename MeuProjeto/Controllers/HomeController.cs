using Microsoft.AspNetCore.Mvc;

namespace MeuProjeto.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Boletim()
        {
            ViewBag.Disciplinas = new List<string>
            {
                "Matemática",
                "Português",
                "História",
                "Geografia",
                "Ciências"
            };

            ViewBag.Notas = new List<double>
            {
                8.5,
                7.0,
                5.5,
                4.0,
                9.0
            };

            return View();
        }
    }
}