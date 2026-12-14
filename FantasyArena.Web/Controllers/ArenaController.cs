using FantasyArena.Web.Models;
using FantasyArena.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FantasyArena.Web.Controllers;

public class ArenaController : Controller
{
    private const string SessionIdKey = "FantasyArena.SessionKey";
    private readonly IArenaSessionService _arenaSessionService;

    public ArenaController(IArenaSessionService arenaSessionService)
    {
        _arenaSessionService = arenaSessionService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        ArenaViewModel model = _arenaSessionService.GetArenaViewModel(GetOrCreateSessionKey());
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult StartBattle(StartBattleRequest request)
    {
        _arenaSessionService.StartBattle(GetOrCreateSessionKey(), request);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Attack()
    {
        _arenaSessionService.ExecuteAttack(GetOrCreateSessionKey());
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EquipWeapon(int heroSlot, string weaponName)
    {
        _arenaSessionService.EquipWeapon(GetOrCreateSessionKey(), heroSlot, weaponName);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reset()
    {
        _arenaSessionService.Reset(GetOrCreateSessionKey());
        return RedirectToAction(nameof(Index));
    }

    private string GetOrCreateSessionKey()
    {
        string? existingKey = HttpContext.Session.GetString(SessionIdKey);
        if (!string.IsNullOrEmpty(existingKey))
        {
            return existingKey;
        }

        string newKey = Guid.NewGuid().ToString("N");
        HttpContext.Session.SetString(SessionIdKey, newKey);
        return newKey;
    }
}
