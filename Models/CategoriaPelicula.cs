namespace netdemo.Models;
using System.ComponentModel.DataAnnotations;
public class CategoriaPelicula
{
    public string CategoriaSelecc { get; set; }
    public List<string> Categorias { get; set; }
    public List<Pelicula> Peliculas { get; set; }
}
