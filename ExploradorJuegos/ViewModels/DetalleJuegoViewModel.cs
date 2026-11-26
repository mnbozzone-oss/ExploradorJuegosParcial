using System.Windows.Input;
using ExploradorJuegos.Models;
using ExploradorJuegos.Services;

namespace ExploradorJuegos.ViewModels;

public class DetalleJuegoViewModel : BaseViewModel, IQueryAttributable
{
    private readonly FavoritoService _favoritoService;
    private readonly CamaraService _camaraService;
    private readonly VibracionService _vibracionService;
    private Juego? _juego;
    private string _mensaje = "";
    private string? _fotoRuta;
    private bool _guardando;
    private bool _tomandoFoto;

    public Juego? Juego
    {
        get => _juego;
        set => SetProperty(ref _juego, value);
    }

    public string Mensaje
    {
        get => _mensaje;
        set => SetProperty(ref _mensaje, value);
    }

    public string? FotoRuta
    {
        get => _fotoRuta;
        set => SetProperty(ref _fotoRuta, value);
    }

    public ICommand GuardarFavoritoCommand { get; }
    public ICommand TomarFotoCommand { get; }

    public DetalleJuegoViewModel(
        FavoritoService favoritoService,
        CamaraService camaraService)
    {
        _favoritoService = favoritoService;
        _camaraService = camaraService;

        GuardarFavoritoCommand = new Command(
            async () => await GuardarFavoritoAsync());

        TomarFotoCommand = new Command(
            async () => await TomarFotoAsync());
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("juego", out var valor)
            && valor is Juego juego)
        {
            Juego = juego;
            Mensaje = "";
            FotoRuta = null;
        }
    }
    public DetalleJuegoViewModel(
    FavoritoService favoritoService,
    CamaraService camaraService,
    VibracionService vibracionService)
    {
        _favoritoService = favoritoService;
        _camaraService = camaraService;
        _vibracionService = vibracionService;

        GuardarFavoritoCommand = new Command(
            async () => await GuardarFavoritoAsync());

        TomarFotoCommand = new Command(
            async () => await TomarFotoAsync());
    }

   private async Task GuardarFavoritoAsync()
    {
        if (Juego == null || _guardando)
        {
            return;
        }

        try
        {
            _guardando = true;

            var favorito = new JuegoFavorito
            {
                Id = Juego.Id,
                Nombre = Juego.Nombre,
                Descripcion = Juego.Descripcion,
                Genero = Juego.Genero,
                Plataforma = Juego.Plataforma,
                Url = Juego.Url
            };

            await _favoritoService.GuardarAsync(favorito);

            Mensaje = "Juego guardado en favoritos.";
            try
            {
                _vibracionService.Confirmar();
            }
            catch (Exception)
            {
                Mensaje = "Juego guardado en favoritos. No se pudo activar la vibración.";
            }


        }
        catch (ArgumentException ex)
        {
            Mensaje = ex.Message;
        }
        catch (Exception)
        {
            Mensaje = "No se pudo guardar el favorito.";
        }
        finally
        {
            _guardando = false;
        }
    }

    private async Task TomarFotoAsync()
    {
        if (_tomandoFoto)
        {
            return;
        }

        try
        {
            _tomandoFoto = true;

            var ruta = await _camaraService.TomarFotoAsync();

            if (ruta != null)
            {
                FotoRuta = ruta;
                Mensaje = "Foto capturada.";
            }
            else
            {
                Mensaje = "Captura cancelada.";
            }
        }
        catch (PermissionException)
        {
            Mensaje = "Permití el acceso a la cámara desde la configuración de la aplicación.";
        }
        catch (FeatureNotSupportedException)
        {
            Mensaje = "La cámara no está disponible en este dispositivo.";
        }
        catch (Exception)
        {
            Mensaje = "No se pudo tomar la foto.";
        }
        finally
        {
            _tomandoFoto = false;
        }
    }
}