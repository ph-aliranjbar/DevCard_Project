using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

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

    public FileResult Index()
    {
        var file = System.IO.File.ReadAllBytes("wwwroot/Test.txt");
        const string fileName = "TetFile.txt";
        return File(file, MediaTypeNames.Text.Plain, fileName);
    }

}
