using FantasyArena.Web.Models;

namespace FantasyArena.Web.Services;

public interface IArenaSessionService
{
    ArenaViewModel GetArenaViewModel(string sessionKey);
    ArenaViewModel StartBattle(string sessionKey, StartBattleRequest request);
    ArenaViewModel ExecuteAttack(string sessionKey);
    ArenaViewModel EquipWeapon(string sessionKey, int heroSlot, string weaponName);
    ArenaViewModel Reset(string sessionKey);
}
