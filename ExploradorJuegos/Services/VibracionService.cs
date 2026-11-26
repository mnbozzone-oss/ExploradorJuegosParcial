namespace ExploradorJuegos.Services;

public class VibracionService
{
    public void Confirmar()
    {
        if (Vibration.Default.IsSupported)
        {
            Vibration.Default.Vibrate(
                TimeSpan.FromMilliseconds(200));
        }
    }
}