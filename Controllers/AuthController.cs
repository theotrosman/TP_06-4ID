using Microsoft.AspNetCore.Mvc;

namespace TP06.Controllers;

public class AuthController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        // Si el usuario ya está autenticado, redirigir al home
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId.HasValue)
        {
            return RedirectToAction("Home", "Home");
        }
        
        // Reutilizamos la vista de login existente
        return View("~/Views/Home/Index.cshtml");
    }

    [HttpPost]
    public IActionResult Login(string Username, string Password)
    {
        var usuario = BD.LevantarUsuario(Password, Username);
        if (usuario == null)
        {
            TempData["Resultado"] = "Usuario o Contraseña Incorrectos";
            return RedirectToAction("Login");
        }
        
        // Configurar la sesión - ASP.NET Core maneja las cookies automáticamente
        HttpContext.Session.SetInt32("UserId", usuario.UsersId);
        HttpContext.Session.SetString("Username", usuario.Username);
        
        return RedirectToAction("Home", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View("~/Views/Home/Registro.cshtml");
    }

    [HttpPost]
    public IActionResult Register(string Username, string Password)
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            TempData["Resultado"] = "Usuario y contraseña son obligatorios";
            return RedirectToAction("Register");
        }

        if (BD.ExisteUsername(Username))
        {
            TempData["Resultado"] = "El Usuario ya existe";
            return RedirectToAction("Register");
        }

        BD.AgregarUsuario(Username, Password);
        TempData["Resultado"] = "Usuario creado. Iniciá sesión.";
        return RedirectToAction("Login");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        // Limpiar la sesión - esto elimina automáticamente las cookies de sesión
        HttpContext.Session.Clear();
        
        return RedirectToAction("Index", "Home");
    }
} 