using System.Collections.ObjectModel;
using System.Linq;
using FantasyArena;

namespace FantasyArena.Wpf.ViewModels;

public class HeroViewModel : ViewModelBase
{
    private readonly IHero _hero;
    private Weapon? _selectedWeapon;

    public IHero Model => _hero;
    public string Name => _hero.Name;
    public string HeroClass => _hero.HeroClass;
    public int Health => _hero.Health;
    public int MaxHealth => _hero.MaxHealth;
    public int Armor => _hero.Armor;
    public bool IsAlive => _hero.IsAlive;
    public bool IsMage => _hero is Mage;
    public int Mana => _hero is Mage mage ? mage.Mana : 0;
    public int MaxMana => _hero is Mage mage ? mage.MaxMana : 1;

    public string HealthText => $"{Health} / {MaxHealth} HP";
    public string ManaText => IsMage ? $"{Mana} / {MaxMana} MP" : "Не використовує ману";
    public string EquippedWeaponName => _hero.Inventory.EquippedWeapon?.Name ?? "Без зброї";
    public string AttackBonusText => $"+{_hero.Inventory.GetTotalDamageBonus(IsMage)} до шкоди від зброї";

    public ObservableCollection<Weapon> AvailableWeapons { get; }

    public Weapon? SelectedWeapon
    {
        get => _selectedWeapon;
        set
        {
            if (SetProperty(ref _selectedWeapon, value) && value != null)
            {
                _hero.EquipWeapon(value);
                Refresh();
            }
        }
    }

    public HeroViewModel(IHero hero)
    {
        _hero = hero;
        AvailableWeapons = new ObservableCollection<Weapon>(_hero.Inventory.Weapons);
        _selectedWeapon = _hero.Inventory.EquippedWeapon ?? AvailableWeapons.FirstOrDefault();
    }

    public void Refresh()
    {
        OnPropertyChanged(nameof(Health));
        OnPropertyChanged(nameof(MaxHealth));
        OnPropertyChanged(nameof(IsAlive));
        OnPropertyChanged(nameof(Mana));
        OnPropertyChanged(nameof(MaxMana));
        OnPropertyChanged(nameof(HealthText));
        OnPropertyChanged(nameof(ManaText));
        OnPropertyChanged(nameof(EquippedWeaponName));
        OnPropertyChanged(nameof(AttackBonusText));
    }
}
