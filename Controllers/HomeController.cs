using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using netdemo.Models;

public class HomeController : Controller
{
private static Dictionary<string, List<Pelicula>> baseDatos = new()
{
    { "Acción", new List<Pelicula>
        {
            new Pelicula { Titulo = "Jurassic World Rebirth", Director = "Gareth Edwards", Categoria = "Acción" },
            new Pelicula { Titulo = "Night Carnage ", Director = "Thomas J. Churchill", Categoria = "Acción" },
            new Pelicula { Titulo = "Creation of the Gods II: Demon Force", Director = "Wuershan", Categoria = "Acción" },
            new Pelicula { Titulo = "The Pickup", Director = "Tim Story", Categoria = "Acción" }
        }
    },
    { "Comedia", new List<Pelicula>
        {
            new Pelicula { Titulo = "Dumb and Dumber", Director = "Peter Farrelly", Categoria = "Comedia" },
            new Pelicula { Titulo = "Anchorman: The Legend of Ron Burgundy", Director = "Adam McKay", Categoria = "Comedia" },
            new Pelicula { Titulo = "Bridesmaids", Director = "Paul Feig", Categoria = "Comedia" },
            new Pelicula { Titulo = "Happy Gilmore", Director = "Dennis Dugan", Categoria = "Comedia" }
        }
    },
    { "Animacion", new List<Pelicula>
        {
            new Pelicula { Titulo = "Demon Slayer: Kimetsu no Yaiba Infinity Castle", Director = "Haruo Sotozaki", Categoria = "Animacion" },
            new Pelicula { Titulo = "Ne Zha 2", Director = "Yang Yu", Categoria = "Animacion" },
            new Pelicula { Titulo = "The Bad Guys 2r", Director = "Francis Ford Coppola", Categoria = "Animacion" },
            new Pelicula { Titulo = "Inside Out 2", Director = "Kelsey Mann", Categoria = "Animacion" }
        }
    }
};

    public IActionResult Index(string categoria = "")
    {
        var model = new CategoriaPelicula
        {
            Categorias = baseDatos.Keys.ToList(),
            CategoriaSelecc = categoria,
            Peliculas = categoria != null && baseDatos.ContainsKey(categoria)
                ? baseDatos[categoria]
                : new List<Pelicula>()
        };
        return View(model);
    }

    public IActionResult Agregar()
    {
        return View(new Pelicula());
    }

    [HttpPost]
    public IActionResult Agregar(Pelicula peli)
    {
        if (string.IsNullOrWhiteSpace(peli.Titulo) || string.IsNullOrWhiteSpace(peli.Director) || string.IsNullOrWhiteSpace(peli.Categoria))
        {
            ViewBag.Mensaje = "Por favor, complete todos los campos.";
            return View(peli);
        }

        return RedirectToAction("Gracias");
    }

    public IActionResult Gracias()
    {
        return View();
    }
}