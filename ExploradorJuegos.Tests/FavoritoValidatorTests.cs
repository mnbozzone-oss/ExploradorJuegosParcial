using ExploradorJuegos.Models;
using ExploradorJuegos.Validators;
using Xunit;

namespace ExploradorJuegos.Tests;

public class FavoritoValidatorTests
{
    [Fact]
    public void Validar_SinNombre_LanzaExcepcion()
    {
        var favorito = new JuegoFavorito
        {
            Id = 1,
            Nombre = ""
        };

        Assert.Throws<ArgumentException>(
            () => FavoritoValidator.Validar(favorito));
    }

    [Fact]
    public void Validar_IdInvalido_LanzaExcepcion()
    {
        var favorito = new JuegoFavorito
        {
            Id = 0,
            Nombre = "Un juego"
        };

        Assert.Throws<ArgumentException>(
            () => FavoritoValidator.Validar(favorito));
    }
}