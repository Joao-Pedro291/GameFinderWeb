namespace GameFinderWeb.Models;

public class Game
{
    public int id { get; set; }
    public string name { get; set; }
    public double rating { get; set; }
    public string released { get; set; }
    public string background_image { get; set; }
    public string description_raw { get; set; }
    public List<Genre> genres { get; set; }
    public List<GamePlatform> platforms { get; set; }
}
