using System.Collections.ObjectModel;
using System.Windows.Input;
using ExploradorJuegos.Models;
using ExploradorJuegos.Services;

namespace ExploradorJuegos.ViewModels;

public class FavoritosViewModel : BaseViewModel
{
    private readonly FavoritoService _favoritoService;
    private string _mensaje = "";
    private bool _ocupado;

    public ObservableCollection<JuegoFavorito> Favoritos { get; } = new();

    public string Mensaje
    {
        get => _mensaje;
        set => SetProperty(ref _mensaje, value);
    }

    public ICommand CargarCommand { get; }
    public ICommand EliminarCommand { get; }

    public FavoritosViewModel(FavoritoService favoritoService)
    {
        _favoritoService = favoritoService;

        CargarCommand = new Command(
            async () => await CargarAsync());

        EliminarCommand = new Command<JuegoFavorito>(
            async favorito => await EliminarAsync(favorito));
    }

    private async Task CargarAsync()
    {
        if (_ocupado)
        {
            return;
        }

        try
        {
            _ocupado = true;

            var favoritos = await _favoritoService.ObtenerTodosAsync();

            Favoritos.Clear();

            foreach (var favorito in favoritos)
            {
                Favoritos.Add(favorito);
            }

            Mensaje = $"Favoritos guardados: {Favoritos.Count}";
        }
        catch (Exception)
        {
            Mensaje = "No se pudieron cargar los favoritos.";
        }
        finally
        {
            _ocupado = false;
        }
    }

    private async Task EliminarAsync(JuegoFavorito favorito)
    {
        if (favorito == null || _ocupado)
        {
            return;
        }

        try
        {
            _ocupado = true;

            await _favoritoService.EliminarAsync(favorito.Id);

            Favoritos.Remove(favorito);
            Mensaje = $"Favoritos guardados: {Favoritos.Count}";
        }
        catch (Exception)
        {
            Mensaje = "No se pudo eliminar el favorito.";
        }
        finally
        {
            _ocupado = false;
        }
    }
}

