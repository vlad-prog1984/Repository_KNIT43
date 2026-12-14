using FantasyArena;
using FantasyArena.Web.Models;
using Microsoft.Extensions.Caching.Memory;

namespace FantasyArena.Web.Services;

public class ArenaSessionService : IArenaSessionService
{
    private const int MaxRounds = 50;
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromMinutes(30);

    private readonly IMemoryCache _cache;

    private static readonly List<HeroClassOption> HeroClassCatalog =
    [
        new HeroClassOption
        {
            Key = "Warrior",
            DisplayName = "Воїн",
            DefaultName = "Торвальд",
            MaxHealth = 165,
            BaseAttack = 21,
            Armor = 14,
            SpecialTrait = "Берсерк (+12 до атаки при HP < 50%), важка броня, підвищений шанс криту"
        },
        new HeroClassOption
        {
            Key = "Mage",
            DisplayName = "Маг",
            DefaultName = "Еліас",
            MaxHealth = 120,
            BaseAttack = 17,
            Armor = 5,
            SpecialTrait = "100 MP: посилене закляття за 20 MP (+12 шкоди, часткове ігнорування броні)"
        }
    ];

    public ArenaSessionService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public ArenaViewModel GetArenaViewModel(string sessionKey)
    {
        if (!_cache.TryGetValue(BuildCacheKey(sessionKey), out ArenaSessionState? state) || state is null)
        {
            return BuildSetupViewModel();
        }

        lock (state.SyncRoot)
        {
            return MapToViewModel(state);
        }
    }

    public ArenaViewModel StartBattle(string sessionKey, StartBattleRequest request)
    {
        string arenaName = string.IsNullOrWhiteSpace(request.ArenaName)
            ? "Цитадель Тіней — Web Арена"
            : request.ArenaName.Trim();

        string hero1Class = NormalizeClassKey(request.Hero1Class, "Warrior");
        string hero2Class = NormalizeClassKey(request.Hero2Class, "Mage");

        string hero1Name = ResolveHeroName(request.Hero1Name, hero1Class, defaultSlot: 1);
        string hero2Name = ResolveHeroName(request.Hero2Name, hero2Class, defaultSlot: 2);

        IHero hero1 = CreateHero(hero1Class, hero1Name, request.Hero1Weapon);
        IHero hero2 = CreateHero(hero2Class, hero2Name, request.Hero2Weapon);

        var arena = new BattleArena(arenaName);
        var logs = new List<string>
        {
            $"=== АРЕНА: {arena.ArenaName} ===",
            $"Учасник 1: {hero1.GetStatusLine()}",
            $"Учасник 2: {hero2.GetStatusLine()}",
            "----------------------------------------"
        };

        var state = new ArenaSessionState
        {
            Arena = arena,
            Hero1 = hero1,
            Hero2 = hero2,
            Hero1ClassKey = hero1Class,
            Hero2ClassKey = hero2Class,
            CombatLog = logs,
            CurrentRound = 1,
            ActiveTurnSlot = 1,
            Status = BattleStatus.InProgress,
            StatusBanner = $"Раунд 1 — хід героя {hero1.HeroClass} {hero1.Name}"
        };

        _cache.Set(
            BuildCacheKey(sessionKey),
            state,
            new MemoryCacheEntryOptions
            {
                SlidingExpiration = SessionLifetime
            });

        return MapToViewModel(state);
    }

    public ArenaViewModel ExecuteAttack(string sessionKey)
    {
        if (!_cache.TryGetValue(BuildCacheKey(sessionKey), out ArenaSessionState? state) || state is null)
        {
            return BuildSetupViewModel();
        }

        lock (state.SyncRoot)
        {
            if (state.Status != BattleStatus.InProgress || !state.Hero1.IsAlive || !state.Hero2.IsAlive)
            {
                return MapToViewModel(state);
            }

            IHero attacker = state.ActiveTurnSlot == 1 ? state.Hero1 : state.Hero2;
            IHero defender = state.ActiveTurnSlot == 1 ? state.Hero2 : state.Hero1;

            string logEntry = state.Arena.ExecuteTurn(attacker, defender, state.CurrentRound);
            state.CombatLog.Add(logEntry);

            if (!defender.IsAlive)
            {
                FinishBattle(state, winner: attacker, loser: defender);
            }
            else if (state.ActiveTurnSlot == 1)
            {
                state.ActiveTurnSlot = 2;
                state.StatusBanner = $"Раунд {state.CurrentRound} — хід героя {state.Hero2.HeroClass} {state.Hero2.Name}";
            }
            else
            {
                if (state.CurrentRound >= MaxRounds)
                {
                    IHero winner = state.Hero1.Health >= state.Hero2.Health ? state.Hero1 : state.Hero2;
                    IHero loser = ReferenceEquals(winner, state.Hero1) ? state.Hero2 : state.Hero1;
                    FinishBattle(state, winner, loser);
                }
                else
                {
                    state.CurrentRound++;
                    state.ActiveTurnSlot = 1;
                    state.StatusBanner = $"Раунд {state.CurrentRound} — хід героя {state.Hero1.HeroClass} {state.Hero1.Name}";
                }
            }

            return MapToViewModel(state);
        }
    }

    public ArenaViewModel EquipWeapon(string sessionKey, int heroSlot, string weaponName)
    {
        if (!_cache.TryGetValue(BuildCacheKey(sessionKey), out ArenaSessionState? state) || state is null)
        {
            return BuildSetupViewModel();
        }

        lock (state.SyncRoot)
        {
            if (state.Status != BattleStatus.InProgress || string.IsNullOrWhiteSpace(weaponName))
            {
                return MapToViewModel(state);
            }

            IHero targetHero = heroSlot == 2 ? state.Hero2 : state.Hero1;
            Weapon? candidate = targetHero.Inventory.Weapons
                .FirstOrDefault(w => w.Name.Equals(weaponName, StringComparison.OrdinalIgnoreCase));

            if (candidate != null && targetHero.EquipWeapon(candidate))
            {
                state.CombatLog.Add(
                    $"[Спорядження] {targetHero.HeroClass} {targetHero.Name} екіпірував: {candidate.GetStatsDescription()}");
            }

            return MapToViewModel(state);
        }
    }

    public ArenaViewModel Reset(string sessionKey)
    {
        _cache.Remove(BuildCacheKey(sessionKey));
        return BuildSetupViewModel();
    }

    private static void FinishBattle(ArenaSessionState state, IHero winner, IHero loser)
    {
        var result = new DuelResult(
            winner.Name,
            loser.Name,
            state.CurrentRound,
            winner.Health,
            new List<string>(state.CombatLog));

        state.Status = BattleStatus.Finished;
        state.WinnerName = winner.Name;
        state.DuelSummary = result.GetSummary();
        state.StatusBanner = $"ПЕРЕМОЖЕЦЬ: {winner.HeroClass} {winner.Name} (залишилось {winner.Health}/{winner.MaxHealth} HP)";

        state.CombatLog.Add("========================================");
        state.CombatLog.Add($"ПЕРЕМОЖЕЦЬ ДУЕЛІ: {result.WinnerName} | Переможений: {result.LoserName}");
        state.CombatLog.Add($"Тривалість бою: {result.RoundsCount} раунд(ів) | Залишок HP: {result.RemainingHealth}");
        state.CombatLog.Add("========================================");
    }

    private static ArenaViewModel BuildSetupViewModel()
    {
        List<Weapon> catalog = CreateWeaponCatalog();

        return new ArenaViewModel
        {
            ArenaName = "Цитадель Тіней — Web Арена",
            SelectedHero1Class = "Warrior",
            SelectedHero1Name = "Торвальд",
            SelectedHero1Weapon = catalog[0].Name,
            SelectedHero2Class = "Mage",
            SelectedHero2Name = "Еліас",
            SelectedHero2Weapon = catalog[2].Name,
            BattleStatus = BattleStatus.Setup,
            StatusBanner = "Оберіть класи героїв, імена та стартову зброю для покрокової дуелі",
            AvailableHeroClasses = HeroClassCatalog,
            AvailableWeapons = catalog
                .Select(w => WeaponInfoViewModel.FromDomain(w, isMagicUser: w.Type == DamageType.Magical, isEquipped: false))
                .ToList()
        };
    }

    private static ArenaViewModel MapToViewModel(ArenaSessionState state)
    {
        HeroCardViewModel hero1Card = HeroCardViewModel.FromDomain(state.Hero1, slotIndex: 1);
        HeroCardViewModel hero2Card = HeroCardViewModel.FromDomain(state.Hero2, slotIndex: 2);
        List<Weapon> catalog = CreateWeaponCatalog();

        string activeAttackerName = state.Status == BattleStatus.InProgress
            ? (state.ActiveTurnSlot == 1 ? state.Hero1.Name : state.Hero2.Name)
            : string.Empty;

        return new ArenaViewModel
        {
            ArenaName = state.Arena.ArenaName,
            Hero1 = hero1Card,
            Hero2 = hero2Card,
            SelectedHero1Class = state.Hero1ClassKey,
            SelectedHero1Name = state.Hero1.Name,
            SelectedHero1Weapon = hero1Card.EquippedWeapon?.Name,
            SelectedHero2Class = state.Hero2ClassKey,
            SelectedHero2Name = state.Hero2.Name,
            SelectedHero2Weapon = hero2Card.EquippedWeapon?.Name,
            CombatLog = new List<string>(state.CombatLog),
            CurrentRound = state.CurrentRound,
            ActiveTurnSlot = state.ActiveTurnSlot,
            ActiveAttackerName = activeAttackerName,
            BattleStatus = state.Status,
            StatusBanner = state.StatusBanner,
            WinnerName = state.WinnerName,
            DuelSummary = state.DuelSummary,
            AvailableHeroClasses = HeroClassCatalog,
            AvailableWeapons = catalog
                .Select(w => WeaponInfoViewModel.FromDomain(w, isMagicUser: w.Type == DamageType.Magical, isEquipped: false))
                .ToList()
        };
    }

    private static IHero CreateHero(string classKey, string name, string? preferredWeaponName)
    {
        IHero hero = classKey.Equals("Mage", StringComparison.OrdinalIgnoreCase)
            ? new Mage(name, maxHealth: 120, baseAttack: 17, armor: 5, maxMana: 100)
            : new Warrior(name, maxHealth: 165, baseAttack: 21, armor: 14, rageBonus: 12);

        List<Weapon> weapons = CreateWeaponCatalog();
        foreach (Weapon weapon in weapons)
        {
            hero.Inventory.AddWeapon(weapon);
        }

        Weapon? selectedWeapon = !string.IsNullOrWhiteSpace(preferredWeaponName)
            ? weapons.FirstOrDefault(w => w.Name.Equals(preferredWeaponName, StringComparison.OrdinalIgnoreCase))
            : null;

        selectedWeapon ??= hero is Mage
            ? weapons.First(w => w.Type == DamageType.Magical)
            : weapons.First(w => w.Type == DamageType.Physical);

        hero.EquipWeapon(selectedWeapon);
        return hero;
    }

    private static List<Weapon> CreateWeaponCatalog()
    {
        return
        [
            new Weapon("Дворучний меч Кровопуска", damageBonus: 14, magicBonus: 0, critChanceBonus: 15, DamageType.Physical),
            new Weapon("Клинок Тіней", damageBonus: 9, magicBonus: 3, critChanceBonus: 20, DamageType.Physical),
            new Weapon("Посох Вічного Полум'я", damageBonus: 4, magicBonus: 18, critChanceBonus: 10, DamageType.Magical),
            new Weapon("Жезл Крижаної Бурі", damageBonus: 2, magicBonus: 14, critChanceBonus: 18, DamageType.Magical)
        ];
    }

    private static string NormalizeClassKey(string? classKey, string fallback)
    {
        if (string.IsNullOrWhiteSpace(classKey))
        {
            return fallback;
        }

        if (classKey.Equals("Mage", StringComparison.OrdinalIgnoreCase) ||
            classKey.Equals("Маг", StringComparison.OrdinalIgnoreCase))
        {
            return "Mage";
        }

        if (classKey.Equals("Warrior", StringComparison.OrdinalIgnoreCase) ||
            classKey.Equals("Воїн", StringComparison.OrdinalIgnoreCase))
        {
            return "Warrior";
        }

        return fallback;
    }

    private static string ResolveHeroName(string? inputName, string classKey, int defaultSlot)
    {
        if (!string.IsNullOrWhiteSpace(inputName))
        {
            string trimmed = inputName.Trim();
            return trimmed.Length > 32 ? trimmed[..32] : trimmed;
        }

        return (classKey, defaultSlot) switch
        {
            ("Warrior", 1) => "Торвальд",
            ("Warrior", 2) => "Рагнар",
            ("Mage", 1) => "Ауреліон",
            _ => "Еліас"
        };
    }

    private static string BuildCacheKey(string sessionKey) => $"arena_session:{sessionKey}";

    private sealed class ArenaSessionState
    {
        public object SyncRoot { get; } = new();
        public required BattleArena Arena { get; init; }
        public required IHero Hero1 { get; init; }
        public required IHero Hero2 { get; init; }
        public required string Hero1ClassKey { get; init; }
        public required string Hero2ClassKey { get; init; }
        public required List<string> CombatLog { get; init; }
        public int CurrentRound { get; set; }
        public int ActiveTurnSlot { get; set; }
        public BattleStatus Status { get; set; }
        public string StatusBanner { get; set; } = string.Empty;
        public string? WinnerName { get; set; }
        public string? DuelSummary { get; set; }
    }
}
