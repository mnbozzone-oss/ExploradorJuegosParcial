using ExploradorJuegos.Models;
using SQLite;

namespace ExploradorJuegos.Repositories;

public class FavoritoRepository : IFavoritoRepository
{
    private readonly SQLiteAsyncConnection _conexion;

    public FavoritoRepository(SQLiteAsyncConnection conexion)
    {
        _conexion = conexion;
    }

    private async Task InicializarAsync()
    {
        await _conexion.CreateTableAsync<JuegoFavorito>();
    }

    public async Task<List<JuegoFavorito>> ObtenerTodosAsync()
    {
        await InicializarAsync();

        return await _conexion.Table<JuegoFavorito>()
            .OrderBy(favorito => favorito.Nombre)
            .ToListAsync();
    }

    public async Task GuardarAsync(JuegoFavorito favorito)
    {
        await InicializarAsync();

        var existente = await _conexion.FindAsync<JuegoFavorito>(favorito.Id);

        if (existente == null)
        {
            await _conexion.InsertAsync(favorito);
        }
        else
        {
            await _conexion.UpdateAsync(favorito);
        }
    }

    public async Task EliminarAsync(int id)
    {
        await InicializarAsync();

        await _conexion.DeleteAsync<JuegoFavorito>(id);
    }
}