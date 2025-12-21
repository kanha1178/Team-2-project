using Microsoft.AspNetCore.Mvc;

namespace Team2_project.Controllers.SystemController
{
   [Route("System")]
public class HomeSystem : Controller
{
    [Route("")]
    [Route("Index")]
    public IActionResult Index()
    {
        return View();
    }
    [Route("User")]
    public IActionResult User()
    {
        return View();
    } 
    [Route("Customer")]
    public IActionResult Customer()
    {
        return View();
    }
    [Route("Supplier")]
    public IActionResult Supplier()
    {
        return View();
    }
    [Route("Employee")]
    public IActionResult Employee()
    {
        return View();
    } 
    [Route("Category")]
    public IActionResult Category()
    {
        return View();
    }
    [Route("Product")]
    public IActionResult Product()
    {
        return View();
    }
    // [Route("Order")]
    // public IActionResult Order(){
    //     return View(0)
    // }
}
}
