namespace FantasyArena;

public interface IHero
{
    string Name { get; }
    string HeroClass { get; }
    int Health { get; }
    int MaxHealth { get; }
    int Armor { get; }
    bool IsAlive { get; }
    Inventory Inventory { get; }

    bool EquipWeapon(Weapon weapon);
    int CalculateAttackPower(IHero target);
    void Attack(IHero target);
    void TakeDamage(int damage);
    string GetStatusLine();
}
