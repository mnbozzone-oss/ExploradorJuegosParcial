using ExploradorJuegos.Models;
using ExploradorJuegos.Repositories;
using ExploradorJuegos.Validators;

namespace ExploradorJuegos.Services;

public class FavoritoService
{
    private readonly IFavoritoRepository _repositorio;

    public FavoritoService(IFavoritoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task GuardarAsync(JuegoFavorito favorito)
    {
        FavoritoValidator.Validar(favorito);

        await _repositorio.GuardarAsync(favorito);
    }

    public async Task<List<JuegoFavorito>> ObtenerTodosAsync()
    {
        return await _repositorio.ObtenerTodosAsync();
    }

    public async Task EliminarAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("El ID del juego no es válido.");
        }

        await _repositorio.EliminarAsync(id);
    }
}
