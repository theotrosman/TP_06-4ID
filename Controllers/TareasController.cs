using Microsoft.AspNetCore.Mvc;
using TP06.Models;

namespace TP06.Controllers;

public class TareasController : Controller
{
    private int? GetUserId() => HttpContext.Session.GetInt32("UserId");

    [HttpGet]
    public IActionResult MisTareas()
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        
        var username = HttpContext.Session.GetString("Username") ?? "Usuario";
        var tareas = BD.LevantarTareas(userId.Value);
        
        var tareasConUsuarios = new List<TareaConUsuarios>();
        foreach (var tarea in tareas)
        {
            var usuariosCompartidos = BD.ObtenerUsuariosCompartidos(tarea.TareasId);
            tareasConUsuarios.Add(new TareaConUsuarios 
            { 
                Tarea = tarea, 
                UsuariosCompartidos = usuariosCompartidos 
            });
        }
        
        ViewBag.CurrentUsername = username;
        return View("MisTareas", tareasConUsuarios);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (GetUserId() is null) return RedirectToAction("Login", "Auth");
        return View();
    }

    [HttpPost]
    public IActionResult Create(string Nombre, string Descripcion)
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            TempData["Resultado"] = "El nombre es obligatorio";
            return View();
        }
        int tareaId = BD.CrearTarea(Nombre, Descripcion ?? string.Empty);
        BD.VincularTareaConUsuario(tareaId, userId.Value, esCreador: true);
        return RedirectToAction("MisTareas");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        var tarea = BD.TraerTareaPorId(id);
        if (tarea == null) return NotFound();
        if (!BD.EsCreadorDeTarea(id, userId.Value)) return Forbid();
        return View(tarea);
    }

    [HttpPost]
    public IActionResult Edit(int TareasId, string Nombre, string Descripcion)
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        if (!BD.EsCreadorDeTarea(TareasId, userId.Value)) return Forbid();
        BD.EditarTarea(TareasId, Nombre, Descripcion ?? string.Empty);
        return RedirectToAction("MisTareas");
    }

    [HttpPost]
    public IActionResult Complete(int id)
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        BD.MarcarTareaEstado(id, 1);
        return RedirectToAction("MisTareas");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        if (!BD.EsCreadorDeTarea(id, userId.Value)) return Forbid();
        BD.EliminarTarea(id);
        return RedirectToAction("MisTareas");
    }

    [HttpGet]
    public IActionResult Compartidas()
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        var tareas = BD.LevantarTareasCompartidas(userId.Value);
        return View(tareas);
    }

    [HttpGet]
    public IActionResult Compartir(int id)
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        if (!BD.EsCreadorDeTarea(id, userId.Value)) return Forbid();
        ViewBag.Usuarios = BD.ListarUsuariosExcepto(userId.Value, id);
        ViewBag.UsuariosCompartidos = BD.ObtenerUsuariosCompartidos(id);
        ViewBag.TareaId = id;
        return View();
    }

    [HttpPost]
    public IActionResult Compartir(int tareaId, int[]? userIds)
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        if (!BD.EsCreadorDeTarea(tareaId, userId.Value)) return Forbid();
        BD.ReemplazarCompartidos(tareaId, userIds ?? Array.Empty<int>());
        return RedirectToAction("MisTareas");
    }

    [HttpPost]
    public IActionResult RevocarAcceso(int tareaId, int userId)
    {
        var currentUserId = GetUserId();
        if (currentUserId is null) return RedirectToAction("Login", "Auth");
        if (!BD.EsCreadorDeTarea(tareaId, currentUserId.Value)) return Forbid();
        BD.RevocarAcceso(tareaId, userId);
        return RedirectToAction("Compartir", new { id = tareaId });
    }

    [HttpPost]
    public IActionResult RecuperarTarea(int id)
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        BD.RecuperarTarea(id, userId.Value);
        return RedirectToAction("Papelera");
    }

    [HttpGet]
    public IActionResult Papelera()
    {
        var userId = GetUserId();
        if (userId is null) return RedirectToAction("Login", "Auth");
        var tareasEliminadas = BD.LevantarTareasEliminadas(userId.Value);
        return View(tareasEliminadas);
    }
}