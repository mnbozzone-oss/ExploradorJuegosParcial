namespace ExploradorJuegos.Services;

public class CamaraService
{
    public async Task<string?> TomarFotoAsync()
    {
        if (!MediaPicker.Default.IsCaptureSupported)
        {
            throw new FeatureNotSupportedException(
                "La cámara no está disponible.");
        }

        var permiso = await Permissions.CheckStatusAsync<Permissions.Camera>();

        if (permiso != PermissionStatus.Granted)
        {
            permiso = await Permissions.RequestAsync<Permissions.Camera>();
        }

        if (permiso != PermissionStatus.Granted)
        {
            throw new PermissionException(
                "Necesitás permitir el acceso a la cámara.");
        }

        var foto = await MediaPicker.Default.CapturePhotoAsync();

        if (foto == null)
        {
            return null;
        }

        var ruta = Path.Combine(
            FileSystem.CacheDirectory,
            Guid.NewGuid().ToString() + ".jpg");

        using var origen = await foto.OpenReadAsync();
        using var destino = File.Create(ruta);

        await origen.CopyToAsync(destino);

        return ruta;
    }
}