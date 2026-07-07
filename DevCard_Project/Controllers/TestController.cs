using DevCard_Project.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DevCard_Project.Controllers;

public class TestController : Controller
{
    //public IActionResult Index(string name)
    //{
    //    if (string.IsNullOrWhiteSpace(name))
    //    {
    //        return PartialView("_Footer");
    //    }
    //    else
    //    {
    //        return View();
    //    }
    //}

    //public ViewResult Index()
    //{
    //    return View("ContactUs");
    //}

    //public PartialViewResult Index()
    //{
    //    return PartialView("_Footer");
    //}

    //public ContentResult Index()
    //{
    //    return Content("<h1>This is a test from Content</h1>", "text/html");
    //}

    //public EmptyResult Index()
    //{
    //    return new EmptyResult();
    //}

    //public FileResult Index()
    //{
    //    var file = System.IO.File.ReadAllBytes("wwwroot/Test.txt");
    //    const string fileName = "TetFile.txt";
    //    return File(file, MediaTypeNames.Text.Plain, fileName);
    //}

    //public JsonResult Index()
    //{
    //    return Json(new { id = 1, name = "Ali Ranjbar", age = 35 });
    //}

    //public JsonResult Index()
    //{
    //    var file = System.IO.File.ReadAllText("wwwroot/product.json");
    //    var json = JsonSerializer.Deserialize<List<Product>>(file, 
    //        options: new JsonSerializerOptions { PropertyNameCaseInsensitive=true});

    //    return Json(json);
    //}

    //public JsonResult Index()
    //{
    //    var file = System.IO.File.ReadAllText("wwwroot/product.json");
    //    var json = JsonSerializer.Deserialize<List<Product>>(file);

    //    return Json(json);
    //}

    //public ContentResult Index()
    //{
    //    return Content("alert('Hello World')");
    //}

    //public RedirectToActionResult Index()
    //{
    //    //عملیات دیلیت کردن
    //    return RedirectToAction("ContactUs","Home");
    //}

    //public RedirectResult Index()
    //{
    //    return Redirect("https://programmershouse.ir/");
    //}

    //public StatusCodeResult Index()
    //{
    //    return new OkResult();
    //}

    public IActionResult Index()
    {
        if (!User.Identity.IsAuthenticated)
        {
            return new StatusCodeResult(401);
        }

        return RedirectToAction("ContactUs" , "Home");
    }
}
