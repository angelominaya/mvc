using Microsoft.AspNetCore.Mvc;
using mvc.Models;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;

namespace mvc.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            var products = GetProductsFromCsv();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var products = GetProductsFromCsv();
            var product = products.Find(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        private List<Product> GetProductsFromCsv()
        {
            var products = new List<Product>();
            var path = Path.Combine(_webHostEnvironment.WebRootPath, "data", "productos.csv");

            if (!System.IO.File.Exists(path))
                return products;

            var lines = System.IO.File.ReadAllLines(path);
            foreach (var line in lines.Skip(1))
            {
                var fields = line.Split(',');
                products.Add(new Product
                {
                    Id = int.Parse(fields[0]),
                    Name = fields[1],
                    Price = decimal.Parse(fields[2])
                });
            }
            return products;
        }
    }
}
