using System;

namespace FantasyArena;

public abstract class Hero : IHero
{
    private int _health;
    private readonly int _maxHealth;
    private readonly int _baseAttack;
    private readonly int _armor;

    public string Name { get; }
    public abstract string HeroClass { get; }
    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public int BaseAttack => _baseAttack;
    public int Armor => _armor;
    public bool IsAlive => _health > 0;
    public Inventory Inventory { get; }

    protected virtual bool IsMagicUser => false;

    protected Hero(string name, int maxHealth, int baseAttack, int armor, int inventoryCapacity = 4)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ім'я героя не може бути порожнім.", nameof(name));

        Name = name;
        _maxHealth = Math.Max(1, maxHealth);
        _health = _maxHealth;
        _baseAttack = Math.Max(1, baseAttack);
        _armor = Math.Max(0, armor);
        Inventory = new Inventory(inventoryCapacity);
    }

    public bool EquipWeapon(Weapon weapon)
    {
        return Inventory.EquipByName(weapon.Name) != null;
    }

    public virtual int CalculateAttackPower(IHero target)
    {
        int weaponBonus = Inventory.GetTotalDamageBonus(IsMagicUser);
        return _baseAttack + weaponBonus;
    }

    public virtual void Attack(IHero target)
    {
        if (!IsAlive || !target.IsAlive) return;
        int damage = CalculateAttackPower(target);
        target.TakeDamage(damage);
    }

    public virtual void TakeDamage(int damage)
    {
        int reducedDamage = Math.Max(1, damage - (_armor / 3));
        _health = Math.Max(0, _health - reducedDamage);
    }

    public string GetStatusLine()
    {
        string weaponName = Inventory.EquippedWeapon?.Name ?? "без зброї";
        return $"{HeroClass} {Name} [HP: {Health}/{MaxHealth}, Броня: {Armor}, Зброя: {weaponName}]";
    }
}
