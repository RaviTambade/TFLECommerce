using System.Data.Common;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalApp.Models;

namespace PortalApp.Controllers;

public class ProductsController : Controller
{
    //Action Methods

    public IActionResult Index()
    {
        Catalog  theCatalog=new Catalog();
        Product p=theCatalog[0];
        Console.WriteLine(p.Title + " "+ p.Stock);
        theCatalog[1].Title="Jasmine";

        Console.WriteLine("Product title={0}",theCatalog[1].Title);
        //return View();
        return Json(theCatalog.products);
    }
}