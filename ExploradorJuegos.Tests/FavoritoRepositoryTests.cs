using ExploradorJuegos.Models;
using ExploradorJuegos.Repositories;
using SQLite;
using Xunit;

namespace ExploradorJuegos.Tests;

public class FavoritoRepositoryTests
{
    [Fact]
    public async Task GuardarAsync_FavoritoValido_SePuedeConsultar()
    {
        var conexion = new SQLiteAsyncConnection(":memory:");

        try
        {
            var repositorio = new FavoritoRepository(conexion);

            var favorito = new JuegoFavorito
            {
                Id = 1,
                Nombre = "Un juego",
                Genero = "Acción"
            };

            await repositorio.GuardarAsync(favorito);

            var favoritos = await repositorio.ObtenerTodosAsync();

            Assert.Single(favoritos);
            Assert.Equal(1, favoritos[0].Id);
            Assert.Equal("Un juego", favoritos[0].Nombre);
        }
        finally
        {
            await conexion.CloseAsync();
        }
    }

    [Fact]
    public async Task EliminarAsync_FavoritoGuardado_ListaQuedaVacia()
    {
        var conexion = new SQLiteAsyncConnection(":memory:");

        try
        {
            var repositorio = new FavoritoRepository(conexion);

            var favorito = new JuegoFavorito
            {
                Id = 1,
                Nombre = "Un juego"
            };

            await repositorio.GuardarAsync(favorito);

            await repositorio.EliminarAsync(favorito.Id);

            var favoritos = await repositorio.ObtenerTodosAsync();

            Assert.Empty(favoritos);
        }
        finally
        {
            await conexion.CloseAsync();
        }
    }

    [Fact]
    public async Task GuardarAsync_MismoId_ActualizaSinDuplicar()
    {
        var conexion = new SQLiteAsyncConnection(":memory:");

        try
        {
            var repositorio = new FavoritoRepository(conexion);

            var favorito = new JuegoFavorito
            {
                Id = 1,
                Nombre = "Nombre original"
            };

            await repositorio.GuardarAsync(favorito);

            favorito.Nombre = "Nombre actualizado";

            await repositorio.GuardarAsync(favorito);

            var favoritos = await repositorio.ObtenerTodosAsync();

            Assert.Single(favoritos);
            Assert.Equal("Nombre actualizado", favoritos[0].Nombre);
        }
        finally
        {
            await conexion.CloseAsync();
        }
    }
}