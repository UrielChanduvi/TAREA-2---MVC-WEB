using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TareaPeliculas.Models;

namespace TareaPeliculas.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View(categorias);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    private static List<Categoria> categorias = new List<Categoria>
    {
        new Categoria { Id = 1, Nombre = "Acción" },
        new Categoria { Id = 2, Nombre = "Comedia" },
        new Categoria { Id = 3, Nombre = "Drama" }
    };

    private static List<Pelicula> peliculas = new List<Pelicula>
    {
        new Pelicula { Id = 1, Titulo = "Mad Max", CategoriaId = 1, Descripcion = "Acción post-apocalíptica" },
        new Pelicula { Id = 2, Titulo = "John Wick", CategoriaId = 1, Descripcion = "Acción y venganza" },
        new Pelicula { Id = 3, Titulo = "Superbad", CategoriaId = 2, Descripcion = "Comedia adolescente" },
        new Pelicula { Id = 4, Titulo = "The Hangover", CategoriaId = 2, Descripcion = "Comedia de enredos" },
        new Pelicula { Id = 5, Titulo = "The Shawshank Redemption", CategoriaId = 3, Descripcion = "Drama carcelario" }
    };
    public IActionResult PeliculasPorCategoria(int id)
    {
        var categoria = categorias.FirstOrDefault(c => c.Id == id);
        var pelis = peliculas.Where(p => p.CategoriaId == id).ToList();
        ViewBag.Categoria = categoria?.Nombre;
        return View(pelis);
    }
// ...existing code...

[HttpGet]
public IActionResult SugerirPelicula()
{
    return View();
}

[HttpPost]
public IActionResult SugerirPelicula(SugerenciaPelicula sugerencia)
{
    if (!ModelState.IsValid)
    {
        return View(sugerencia);
    }
    // Aquí podrías guardar la sugerencia si tuvieras una base de datos
    return RedirectToAction("Agradecimiento");
}

public IActionResult Agradecimiento()
{
    return View();
}
}
