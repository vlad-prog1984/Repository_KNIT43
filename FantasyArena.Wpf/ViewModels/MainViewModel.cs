using System.Collections.ObjectModel;
using System.Windows.Input;
using FantasyArena;

namespace FantasyArena.Wpf.ViewModels;

public class MainViewModel : ViewModelBase
{
    private BattleArena _arena = null!;
    private HeroViewModel _leftFighter = null!;
    private HeroViewModel _rightFighter = null!;
    private int _currentRound;
    private bool _isDuelActive;
    private string _statusBanner = string.Empty;

    public string ArenaTitle => _arena.ArenaName;
    public HeroViewModel LeftFighter { get => _leftFighter; private set => SetProperty(ref _leftFighter, value); }
    public HeroViewModel RightFighter { get => _rightFighter; private set => SetProperty(ref _rightFighter, value); }

    public int CurrentRound
    {
        get => _currentRound;
        private set { if (SetProperty(ref _currentRound, value)) OnPropertyChanged(nameof(RoundDisplay)); }
    }

    public string RoundDisplay => $"Раунд: {CurrentRound}";
    public bool IsDuelActive { get => _isDuelActive; private set => SetProperty(ref _isDuelActive, value); }
    public string StatusBanner { get => _statusBanner; private set => SetProperty(ref _statusBanner, value); }
    public ObservableCollection<string> BattleLogs { get; } = new();

    public ICommand NextRoundCommand { get; }
    public ICommand AutoBattleCommand { get; }
    public ICommand ResetArenaCommand { get; }

    public MainViewModel()
    {
        NextRoundCommand = new RelayCommand(_ => ExecuteNextRound(), _ => IsDuelActive);
        AutoBattleCommand = new RelayCommand(_ => ExecuteAutoBattle(), _ => IsDuelActive);
        ResetArenaCommand = new RelayCommand(_ => InitializeDuel());
        InitializeDuel();
    }

    private void InitializeDuel()
    {
        _arena = new BattleArena("Цитадель Тіней — Арена MVVM");
        OnPropertyChanged(nameof(ArenaTitle));

        var greatsword = new Weapon("Дворучний меч Кровопуска", 14, 0, 15, DamageType.Physical);
        var backupDagger = new Weapon("Клинок Тіней", 9, 3, 20, DamageType.Physical);
        var archmageStaff = new Weapon("Посох Вічного Полум'я", 4, 18, 10, DamageType.Magical);
        var frostWand = new Weapon("Жезл Крижаної Бурі", 2, 14, 18, DamageType.Magical);

        IHero warrior = new Warrior("Торвальд", maxHealth: 165, baseAttack: 21, armor: 14, rageBonus: 12);
        warrior.Inventory.AddWeapon(greatsword);
        warrior.Inventory.AddWeapon(backupDagger);
        warrior.EquipWeapon(greatsword);

        IHero mage = new Mage("Еліас", maxHealth: 120, baseAttack: 17, armor: 5, maxMana: 100);
        mage.Inventory.AddWeapon(archmageStaff);
        mage.Inventory.AddWeapon(frostWand);
        mage.EquipWeapon(archmageStaff);

        LeftFighter = new HeroViewModel(warrior);
        RightFighter = new HeroViewModel(mage);

        CurrentRound = 1;
        IsDuelActive = true;
        StatusBanner = "Оберіть зброю бійцям та розпочніть покроковий бій";

        BattleLogs.Clear();
        BattleLogs.Add($"=== АРЕНА: {_arena.ArenaName} ===");
        BattleLogs.Add($"Учасник 1: {warrior.GetStatusLine()}");
        BattleLogs.Add($"Учасник 2: {mage.GetStatusLine()}");
        BattleLogs.Add("----------------------------------------");
    }

    private void ExecuteNextRound()
    {
        if (IsDuelActive == false) return;

        BattleLogs.Add(_arena.ExecuteTurn(LeftFighter.Model, RightFighter.Model, CurrentRound));
        RightFighter.Refresh();
        if (RightFighter.IsAlive == false) { CompleteDuel(LeftFighter, RightFighter); return; }

        BattleLogs.Add(_arena.ExecuteTurn(RightFighter.Model, LeftFighter.Model, CurrentRound));
        LeftFighter.Refresh();
        if (LeftFighter.IsAlive == false) { CompleteDuel(RightFighter, LeftFighter); return; }

        CurrentRound++;
    }

    private void ExecuteAutoBattle()
    {
        while (IsDuelActive && CurrentRound <= 50) ExecuteNextRound();
    }

    private void CompleteDuel(HeroViewModel winner, HeroViewModel loser)
    {
        IsDuelActive = false;
        StatusBanner = $"ПЕРЕМОЖЕЦЬ: {winner.HeroClass} {winner.Name} (залишилось {winner.Health} HP)";
        BattleLogs.Add("========================================");
        BattleLogs.Add($"Бій завершено на раунді {CurrentRound}. Переміг {winner.Name}, переможений — {loser.Name}.");
        CommandManager.InvalidateRequerySuggested();
    }
}
