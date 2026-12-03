using System.Collections.Generic;

namespace FantasyArena;

public class BattleArena
{
    public string ArenaName { get; }

    public BattleArena(string arenaName = "Велика Арена Валгаллії")
    {
        ArenaName = arenaName;
    }

    public string ExecuteTurn(IHero attacker, IHero defender, int round)
    {
        int hpBefore = defender.Health;
        attacker.Attack(defender);
        int dealt = hpBefore - defender.Health;

        string extra = attacker is Mage mage ? $" (Мана: {mage.Mana}/{mage.MaxMana})" : string.Empty;
        return $"[Раунд {round:00}] {attacker.HeroClass} {attacker.Name}{extra} атакує {defender.Name} -> завдано {dealt} шкоди (HP {defender.Name}: {defender.Health}/{defender.MaxHealth})";
    }

    public DuelResult StartDuel(IHero hero1, IHero hero2)
    {
        var logs = new List<string>
        {
            $"=== АРЕНА: {ArenaName} ===",
            $"Учасник 1: {hero1.GetStatusLine()}",
            $"Учасник 2: {hero2.GetStatusLine()}",
            "----------------------------------------"
        };

        int round = 1;
        while (hero1.IsAlive && hero2.IsAlive && round <= 50)
        {
            logs.Add(ExecuteTurn(hero1, hero2, round));
            if (!hero2.IsAlive) break;

            logs.Add(ExecuteTurn(hero2, hero1, round));
            round++;
        }

        IHero winner = hero1.IsAlive ? hero1 : hero2;
        IHero loser = hero1.IsAlive ? hero2 : hero1;

        return new DuelResult(winner.Name, loser.Name, round, winner.Health, logs);
    }
}
