using System;

namespace FantasyArena;

public class Mage : Hero
{
    private int _mana;
    private readonly int _maxMana;

    public override string HeroClass => "Маг";
    public int Mana => _mana;
    public int MaxMana => _maxMana;
    protected override bool IsMagicUser => true;

    public Mage(string name, int maxHealth = 115, int baseAttack = 18, int armor = 4, int maxMana = 100)
        : base(name, maxHealth, baseAttack, armor)
    {
        _maxMana = Math.Max(20, maxMana);
        _mana = _maxMana;
    }

    public int RestoreMana(int amount)
    {
        _mana = Math.Min(_maxMana, _mana + Math.Max(0, amount));
        return _mana;
    }

    public override int CalculateAttackPower(IHero target)
    {
        int damage = base.CalculateAttackPower(target);

        // Витрачає 20 мани на посилене закляття, яке частково ігнорує броню цілі
        if (_mana >= 20)
        {
            _mana -= 20;
            int spellAmplification = 12 + (target.Armor / 3);
            damage += spellAmplification;
        }
        else
        {
            RestoreMana(15);
        }

        return damage;
    }
}
