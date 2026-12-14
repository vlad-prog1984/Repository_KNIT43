namespace FantasyArena.Web.Models;

public class ArenaViewModel
{
    public string ArenaName { get; init; } = "Цитадель Тіней — Web Арена";

    public HeroCardViewModel? Hero1 { get; init; }
    public HeroCardViewModel? Hero2 { get; init; }

    public string SelectedHero1Class { get; init; } = "Warrior";
    public string SelectedHero1Name { get; init; } = "Торвальд";
    public string? SelectedHero1Weapon { get; init; }

    public string SelectedHero2Class { get; init; } = "Mage";
    public string SelectedHero2Name { get; init; } = "Еліас";
    public string? SelectedHero2Weapon { get; init; }

    public List<string> CombatLog { get; init; } = new();
    public int CurrentRound { get; init; }
    public int ActiveTurnSlot { get; init; } = 1;
    public string ActiveAttackerName { get; init; } = string.Empty;
    public BattleStatus BattleStatus { get; init; } = BattleStatus.Setup;
    public string StatusBanner { get; init; } = "Оберіть героїв та зброю для початку покрокової дуелі";
    public string? WinnerName { get; init; }
    public string? DuelSummary { get; init; }

    public List<HeroClassOption> AvailableHeroClasses { get; init; } = new();
    public List<WeaponInfoViewModel> AvailableWeapons { get; init; } = new();

    public bool CanAttack =>
        BattleStatus == BattleStatus.InProgress
        && Hero1 is { IsAlive: true }
        && Hero2 is { IsAlive: true };
}
