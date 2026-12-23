using Microsoft.AspNetCore.Mvc;
using TemplateStructure.Models;

namespace TemplateStructure.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
        {
            new() { Id = 1, Name = "Laptop", Price = 25000 },
            new() { Id = 2, Name = "Mouse",  Price = 300 }
        };

            return View(products);
        }
    }
    
}
