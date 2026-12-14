using FantasyArena;

namespace FantasyArena.Web.Models;

public class WeaponInfoViewModel
{
    public string Name { get; init; } = string.Empty;
    public DamageType Type { get; init; }
    public string TypeLabel => Type == DamageType.Magical ? "Магічна" : "Фізична";
    public int DamageBonus { get; init; }
    public int MagicBonus { get; init; }
    public int CritChanceBonus { get; init; }
    public int EffectiveBonus { get; init; }
    public string StatsDescription { get; init; } = string.Empty;
    public bool IsEquipped { get; init; }

    public static WeaponInfoViewModel FromDomain(Weapon weapon, bool isMagicUser, bool isEquipped)
    {
        return new WeaponInfoViewModel
        {
            Name = weapon.Name,
            Type = weapon.Type,
            DamageBonus = weapon.DamageBonus,
            MagicBonus = weapon.MagicBonus,
            CritChanceBonus = weapon.CritChanceBonus,
            EffectiveBonus = weapon.CalculateBonusDamage(18, isMagicUser),
            StatsDescription = weapon.GetStatsDescription(),
            IsEquipped = isEquipped
        };
    }
}
