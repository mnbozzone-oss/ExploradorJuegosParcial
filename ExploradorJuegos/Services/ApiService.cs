using System.Net.Http.Json;
using System.Text.Json;
using ExploradorJuegos.Models;

namespace ExploradorJuegos.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Juego>> ObtenerJuegosAsync()
    {
        using var respuesta = await _httpClient.GetAsync(
            "https://www.freetogame.com/api/games");

        if (!respuesta.IsSuccessStatusCode)
        {
            int codigo = (int)respuesta.StatusCode;

            string mensaje = codigo switch
            {
                400 => "No se pudo procesar la solicitud. Intentá nuevamente. (HTTP 400)",
                404 => "No se encontró la información solicitada. (HTTP 404)",
                >= 500 => $"El servidor tiene un problema. Intentá más tarde. (HTTP {codigo})",
                _ => $"No se pudieron cargar los juegos. Intentá nuevamente. (HTTP {codigo})"
            };

            throw new HttpRequestException(
                mensaje, null, respuesta.StatusCode);
        }

        var juegos = await respuesta.Content
            .ReadFromJsonAsync<List<Juego>>();

        return juegos
            ?? throw new JsonException(
                "La API no devolvió una lista de juegos.");
    }
}