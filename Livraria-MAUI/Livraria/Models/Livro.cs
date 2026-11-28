using SQLite;

namespace Livraria.Models;

public class Livro
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(150)]
    public string Titulo { get; set; } = "";

    [MaxLength(100)]
    public string Autor { get; set; } = "";

    [MaxLength(120)]
    public string EmailAutor { get; set; } = "";

    [MaxLength(13)]
    public string Isbn { get; set; } = "";

    [Ignore]
    public Color Lombada
    {
        get
        {
            var h = 0;
            foreach (var c in Titulo) h = (h * 31 + c) % 360;
            return Color.FromHsla(h / 360.0, 0.38, 0.36);
        }
    }
}
