using ExploradorJuegos.Models;

namespace ExploradorJuegos.Validators;

public static class FavoritoValidator
{
    public static void Validar(JuegoFavorito favorito)
    {
        if (favorito.Id <= 0)
        {
            throw new ArgumentException("El ID del juego no es válido.");
        }

        if (string.IsNullOrWhiteSpace(favorito.Nombre))
        {
            throw new ArgumentException("El juego debe tener un nombre.");
        }
    }
}