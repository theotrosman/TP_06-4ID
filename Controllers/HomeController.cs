using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP06.Models;

namespace TP06.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        ViewBag.Username = HttpContext.Session.GetString("Username");
        return View();
    }
    public IActionResult Home()
    {
        return View("Home");
    }
    public IActionResult Registro()
    {
        return View("Registro");
    }
    public IActionResult IniciarSesion(string Username, string Password)
    {
        Users UsuarioIniciado = BD.LevantarUsuario(Password, Username);
        if(UsuarioIniciado == null)
        {
            TempData["Resultado"] = "Usuario o Contraseña Incorrectos";
            return RedirectToAction("Index");
        }

        HttpContext.Session.SetInt32("UserId", UsuarioIniciado.UsersId);           // asumimos que Users tiene Id
        HttpContext.Session.SetString("Username", Username);  // o Username

        return RedirectToAction("Home");
    }
    public IActionResult RegistrarUsuario(string Username, string Password)
    {
        Users Prueba = BD.LevantarUsuario(Password, Username);
        if(Prueba == null)
        {
            BD.AgregarUsuario(Username, Password);
            TempData["Resultado"] = "Usuario creado. Iniciá sesión.";
            return RedirectToAction("Index");
        }
            TempData["Resultado"] = "El Usuario ya existe";
            return View("Registro");
    }

      public IActionResult CerrarSesion()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
    
}
