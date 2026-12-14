using FantasyArena;

namespace FantasyArena.Web.Models;

public class HeroCardViewModel
{
    public int SlotIndex { get; init; }
    public string Name { get; init; } = string.Empty;
    public string HeroClass { get; init; } = string.Empty;
    public string ClassKey { get; init; } = string.Empty;
    public int Health { get; init; }
    public int MaxHealth { get; init; }
    public int Armor { get; init; }
    public int BaseAttack { get; init; }
    public bool IsAlive { get; init; }
    public bool IsMage { get; init; }
    public int Mana { get; init; }
    public int MaxMana { get; init; }
    public bool IsBerserkActive { get; init; }
    public int RageBonus { get; init; }
    public int AttackBonus { get; init; }
    public WeaponInfoViewModel? EquippedWeapon { get; init; }
    public List<WeaponInfoViewModel> AvailableWeapons { get; init; } = new();

    public int HealthPercent => MaxHealth > 0
        ? (int)Math.Clamp(Math.Round((double)Health / MaxHealth * 100), 0, 100)
        : 0;

    public int ManaPercent => IsMage && MaxMana > 0
        ? (int)Math.Clamp(Math.Round((double)Mana / MaxMana * 100), 0, 100)
        : 0;

    public string HealthBarSeverity => HealthPercent switch
    {
        > 55 => "hp-high",
        > 25 => "hp-mid",
        _ => "hp-low"
    };

    public static HeroCardViewModel FromDomain(IHero hero, int slotIndex)
    {
        bool isMage = hero is Mage;
        Mage? mage = hero as Mage;
        Warrior? warrior = hero as Warrior;
        Hero? baseHero = hero as Hero;

        Weapon? equipped = hero.Inventory.EquippedWeapon;

        return new HeroCardViewModel
        {
            SlotIndex = slotIndex,
            Name = hero.Name,
            HeroClass = hero.HeroClass,
            ClassKey = isMage ? "Mage" : "Warrior",
            Health = hero.Health,
            MaxHealth = hero.MaxHealth,
            Armor = hero.Armor,
            BaseAttack = baseHero?.BaseAttack ?? 0,
            IsAlive = hero.IsAlive,
            IsMage = isMage,
            Mana = mage?.Mana ?? 0,
            MaxMana = mage?.MaxMana ?? 0,
            IsBerserkActive = warrior != null && warrior.IsAlive && warrior.Health < warrior.MaxHealth / 2,
            RageBonus = warrior?.RageBonus ?? 0,
            AttackBonus = hero.Inventory.GetTotalDamageBonus(isMage),
            EquippedWeapon = equipped != null
                ? WeaponInfoViewModel.FromDomain(equipped, isMage, isEquipped: true)
                : null,
            AvailableWeapons = hero.Inventory.Weapons
                .Select(w => WeaponInfoViewModel.FromDomain(
                    w,
                    isMage,
                    isEquipped: equipped != null && w.Name.Equals(equipped.Name, StringComparison.OrdinalIgnoreCase)))
                .ToList()
        };
    }
}
