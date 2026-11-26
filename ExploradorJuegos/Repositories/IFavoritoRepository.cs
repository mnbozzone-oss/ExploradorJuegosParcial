using ExploradorJuegos.Models;

namespace ExploradorJuegos.Repositories;

public interface IFavoritoRepository
{
    Task<List<JuegoFavorito>> ObtenerTodosAsync();
    Task GuardarAsync(JuegoFavorito favorito);
    Task EliminarAsync(int id);
}
