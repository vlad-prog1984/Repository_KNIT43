namespace FantasyArena.Web.Models;

public class StartBattleRequest
{
    public string ArenaName { get; set; } = "Цитадель Тіней — Web Арена";
    public string Hero1Class { get; set; } = "Warrior";
    public string? Hero1Name { get; set; }
    public string? Hero1Weapon { get; set; }
    public string Hero2Class { get; set; } = "Mage";
    public string? Hero2Name { get; set; }
    public string? Hero2Weapon { get; set; }
}
