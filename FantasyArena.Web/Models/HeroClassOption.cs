namespace FantasyArena.Web.Models;

public class HeroClassOption
{
    public string Key { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string DefaultName { get; init; } = string.Empty;
    public int MaxHealth { get; init; }
    public int BaseAttack { get; init; }
    public int Armor { get; init; }
    public string SpecialTrait { get; init; } = string.Empty;
}
