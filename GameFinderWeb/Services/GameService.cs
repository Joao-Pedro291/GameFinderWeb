using System.Text.Json;
using GameFinderWeb.Models;

namespace GameFinderWeb.Services;

public class GameService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GameService(IConfiguration configuration)
    {
        _httpClient = new HttpClient();

        _apiKey = configuration["RawgApiKey"]
            ?? throw new Exception("RAWG API Key não configurada.");
    }


    public async Task<List<Game>> SearchGamesAsync(string query)
    {
        var url = $"https://api.rawg.io/api/games?key={_apiKey}&search={query}";

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return new List<Game>();

        var json = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<RawgResponse>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return result?.results ?? new List<Game>();
    }


    public async Task<Game?> GetGameByIdAsync(int id)
    {
        var url = $"https://api.rawg.io/api/games/{id}?key={_apiKey}";

        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<Game>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }


    private class RawgResponse
    {
        public List<Game> results { get; set; }
    }
}