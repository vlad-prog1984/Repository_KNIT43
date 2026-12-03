using System;

namespace FantasyArena;

public class Warrior : Hero
{
    private readonly int _rageBonus;

    public override string HeroClass => "Воїн";
    public int RageBonus => _rageBonus;

    public Warrior(string name, int maxHealth = 160, int baseAttack = 22, int armor = 12, int rageBonus = 10)
        : base(name, maxHealth, baseAttack, armor)
    {
        _rageBonus = Math.Max(0, rageBonus);
    }

    public override int CalculateAttackPower(IHero target)
    {
        int damage = base.CalculateAttackPower(target);

        // Берсерк: бонус до атаки, коли здоров'я нижче 50%
        if (Health < MaxHealth / 2)
        {
            damage += _rageBonus;
        }

        int critChance = 15 + (Inventory.EquippedWeapon?.CritChanceBonus ?? 0);
        if (Random.Shared.Next(100) < critChance)
        {
            damage = (int)Math.Round(damage * 1.4);
        }

        return damage;
    }

    public override void TakeDamage(int damage)
    {
        // Важка броня воїна поглинає половину показника захисту
        int mitigated = Math.Max(1, damage - (Armor / 2));
        int newHealth = Math.Max(0, Health - mitigated);
        int actualLoss = Health - newHealth;
        if (actualLoss > 0)
        {
            base.TakeDamage(actualLoss + (Armor / 3));
        }
    }
}
