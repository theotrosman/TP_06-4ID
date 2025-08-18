using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP06.Models;

namespace TP06.Controllers;

public class PerfilController : Controller
{
    [HttpGet]
    public IActionResult Perfil()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (id is null) return RedirectToAction("Login","Auth");

        Users? user = BD.TraerUsuarioPorId(id.Value);
        if (user == null)
            user = new Users { UsersId = id.Value, Username = HttpContext.Session.GetString("Username") ?? string.Empty };

        return View("~/Views/Home/Perfil.cshtml", user);
    }
}