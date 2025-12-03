using Microsoft.AspNetCore.Mvc;

public class ProductController : Controller
{
    public IActionResult Details(int id)
    {
        // Later: fetch product from DB using id
        return View();
    }
}
