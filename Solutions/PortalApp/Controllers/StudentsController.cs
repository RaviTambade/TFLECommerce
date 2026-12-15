using System.Data.Common;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalApp.Models;

namespace PortalApp.Controllers;

public class StudentsController : Controller
{
    //Action Methods

    public IActionResult Index()
    {
         ProjectTeam team=new ProjectTeam();
         this.ViewData["allstudents"]=team.GetAllStudents();
         //this.TempData["allstudents"]=team.GetAllStudents();
         
        return View();
       // return Json(team.GetAllStudents());
    }
}