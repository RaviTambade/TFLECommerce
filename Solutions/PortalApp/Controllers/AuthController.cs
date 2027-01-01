using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalApp.Models;

namespace PortalApp.Controllers;

public class AuthController : Controller
{
    //Action Methods

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if(model.Username=="ravi" && model.Password == "seed")
        {
            return RedirectToAction("Index","Dashboard");
        }
        
        ViewBag.Message = "Invalid username or password";

        return View();
    }
    public IActionResult Register()
    {
        return View();
    }

    public IActionResult Logout()
    {
        return this.RedirectToAction("Login");
    }

}
