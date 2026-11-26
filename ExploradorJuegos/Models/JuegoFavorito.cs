using SQLite;

namespace ExploradorJuegos.Models;

public class JuegoFavorito
{
    [PrimaryKey]
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Genero { get; set; } = string.Empty;

    public string Plataforma { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
}