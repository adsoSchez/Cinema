using Cinema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Cinema.Controllers
{
    public class HomeController(ILogger<HomeController> logger, CinemaDbContext Dbcontext) : Controller
    {
        private readonly ILogger<HomeController> _logger = logger;
        private readonly CinemaDbContext _Dbcontext = Dbcontext;

        public IActionResult Index()
        {
            var peliculas = _Dbcontext.Peliculas.ToList();
            return View(peliculas);
        }

        [Authorize(Roles = "Administrador,Trabajador")]
        public IActionResult Privacy()
        {
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
