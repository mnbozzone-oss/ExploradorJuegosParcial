using ExploradorJuegos.Models;
using ExploradorJuegos.Repositories;
using ExploradorJuegos.Services;
using Moq;
using Xunit;

namespace ExploradorJuegos.Tests;

public class FavoritoServiceTests
{
    [Fact]
    public async Task GuardarAsync_FavoritoValido_LlamaAlRepositorio()
    {
        var repositorio = new Mock<IFavoritoRepository>();

        var favorito = new JuegoFavorito
        {
            Id = 1,
            Nombre = "Un juego"
        };

        repositorio.Setup(r => r.GuardarAsync(favorito))
            .Returns(Task.CompletedTask);

        var servicio = new FavoritoService(repositorio.Object);

        await servicio.GuardarAsync(favorito);

        repositorio.Verify(
            r => r.GuardarAsync(favorito), Times.Once());
    }

    [Fact]
    public async Task GuardarAsync_SinNombre_NoLlamaAlRepositorio()
    {
        var repositorio = new Mock<IFavoritoRepository>();

        var favorito = new JuegoFavorito
        {
            Id = 1,
            Nombre = ""
        };

        var servicio = new FavoritoService(repositorio.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => servicio.GuardarAsync(favorito));

        repositorio.Verify(
            r => r.GuardarAsync(It.IsAny<JuegoFavorito>()),
            Times.Never());
    }
}
