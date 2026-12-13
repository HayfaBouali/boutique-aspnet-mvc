using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplicationtp2.Models;
using WebApplicationtp2.Models.Repositories;

namespace WebApplicationtp2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductRepository productRepository;
        private readonly ICategorieRepository categRepository;

        public HomeController(ILogger<HomeController> logger,
                              IProductRepository productRepository,
                              ICategorieRepository categRepository)
        {
            _logger = logger;
            this.productRepository = productRepository;
            this.categRepository = categRepository;
        }

        public IActionResult Index()
        {
            // Catégories : menu latéral + tuiles de l'accueil
            ViewData["Categories"] = categRepository.GetAll();

            // Les 4 derniers produits ajoutés
            ViewBag.Nouveautes = productRepository.GetAllProducts()
                .OrderByDescending(p => p.ProductId)
                .Take(4)
                .ToList();

            return View();
        }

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