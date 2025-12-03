using System.Collections.Generic;

namespace Team_2_project.Models
{
    public class HomeViewModel
    {
        public List<ProductModel> FeaturedProducts { get; set; } = new();
        public List<ProductModel> LatestProducts { get; set; } = new();
        public List<ProductModel> NewArrivals { get; set; } = new();
        public List<ProductModel> BestSelling { get; set; } = new();
    }
}
