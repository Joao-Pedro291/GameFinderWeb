using System.Text.Json;
using GameFinderWeb.Models;

namespace GameFinderWeb.Services;

public class GameService
{
    private readonly HttpClient _httpClient;
    private const string ApiKey = "77dc8c0b606a42f0a5cf873cbee739a1";

    public GameService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<Game>> SearchGamesAsync (string query)
    {
        var url = $"https://api.rawg.io/api/games?key={ApiKey}&search={query}";
        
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

    private class RawgResponse
    {
        public List<Game> results { get; set; }
    }

    public async Task<Game?> GetGameByIdAsync (int id)
    {
        var url = $"https://api.rawg.io/api/games/{id}?key={ApiKey}";

        var response = await _httpClient.GetAsync(url);


        if (!response.IsSuccessStatusCode)
            return null;


        var json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<Game>(json);
    }
}
