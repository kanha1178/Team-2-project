using Microsoft.AspNetCore.Mvc;
using Team_2_project.Models;
using System.Collections.Generic;
using System.Linq;

namespace Team_2_project.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<ProductModel>
            {
                new ProductModel { Id = 1, Name = "iPhone 15 Pro", Price = 999, ImageUrl = "/img/products/iphone.jpg" },
                new ProductModel { Id = 2, Name = "Samsung S24", Price = 899, ImageUrl = "/img/products/samsung.jpg" },
                new ProductModel { Id = 3, Name = "MacBook Pro", Price = 1999, ImageUrl = "/img/products/macbook.jpg" },
                new ProductModel { Id = 4, Name = "Apple Watch 9", Price = 399, ImageUrl = "/img/products/watch.jpg" },
                new ProductModel { Id = 5, Name = "AirPods Pro", Price = 249, ImageUrl = "/img/products/airpods.jpg" },
                new ProductModel { Id = 6, Name = "Asus ZenBook", Price = 1299, ImageUrl = "/img/products/asus.jpg" },
                new ProductModel { Id = 7, Name = "iPad Pro", Price = 1099, ImageUrl = "/img/products/ipad.jpg" },
                new ProductModel { Id = 8, Name = "Galaxy Buds", Price = 199, ImageUrl = "/img/products/buds.jpg" }
            };

            var vm = new HomeViewModel
            {
                FeaturedProducts = products.Take(6).ToList(),
                LatestProducts = products.Skip(2).Take(6).ToList(),
                NewArrivals = products.Skip(4).Take(4).ToList(),
                BestSelling = products.Take(4).ToList()
            };

            return View(vm);
        }

    }
}
