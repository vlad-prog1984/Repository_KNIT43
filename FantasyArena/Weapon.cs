using System;

namespace FantasyArena;

public enum DamageType
{
    Physical,
    Magical
}

public class Weapon
{
    public string Name { get; }
    public int DamageBonus { get; }
    public int MagicBonus { get; }
    public int CritChanceBonus { get; }
    public DamageType Type { get; }

    public Weapon(string name, int damageBonus, int magicBonus, int critChanceBonus, DamageType type)
    {
        Name = name;
        DamageBonus = Math.Max(0, damageBonus);
        MagicBonus = Math.Max(0, magicBonus);
        CritChanceBonus = Math.Clamp(critChanceBonus, 0, 50);
        Type = type;
    }

    public int CalculateBonusDamage(int baseAttack, bool isMagicUser)
    {
        int synergy = isMagicUser && Type == DamageType.Magical
            ? MagicBonus + (baseAttack / 5)
            : (!isMagicUser && Type == DamageType.Physical ? DamageBonus + (baseAttack / 6) : DamageBonus / 2);

        return synergy;
    }

    public string GetStatsDescription()
    {
        return $"{Name} [{Type}] (+{DamageBonus} фіз., +{MagicBonus} маг., +{CritChanceBonus}% крит)";
    }
}
