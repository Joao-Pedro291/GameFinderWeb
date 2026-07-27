using Microsoft.AspNetCore.Mvc;
using GameFinderWeb.Services;

namespace GameFinderWeb.Controllers;

public class HomeController : Controller
{
    private readonly GameService _service;

    public HomeController(GameService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Search(string query)
    {
        var games = await _service.SearchGamesAsync(query);
        return View(games);
    }

    public async Task<IActionResult> Details(int id)
    {
        var game = await _service.GetGameByIdAsync(id);

        if (game == null) 
        {
            return NotFound();
        }

        return View(game);
    }
}

