using System;
using System.Text;

namespace FantasyArena;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // 1. Створення об'єктів зброї
        var greatsword = new Weapon("Дворучний меч Кровопуска", damageBonus: 14, magicBonus: 0, critChanceBonus: 15, DamageType.Physical);
        var archmageStaff = new Weapon("Посох Вічного Полум'я", damageBonus: 4, magicBonus: 18, critChanceBonus: 10, DamageType.Magical);
        var backupDagger = new Weapon("Клинок Тіней", damageBonus: 9, magicBonus: 3, critChanceBonus: 20, DamageType.Physical);

        // 2. Ініціалізація персонажів
        IHero warrior = new Warrior("Торвальд", maxHealth: 165, baseAttack: 21, armor: 14, rageBonus: 12);
        IHero mage = new Mage("Еліас", maxHealth: 120, baseAttack: 17, armor: 5, maxMana: 100);

        Console.WriteLine("--- Підготовка бійців ---");
        Console.WriteLine("До екіпірування:");
        Console.WriteLine("  " + warrior.GetStatusLine());
        Console.WriteLine("  " + mage.GetStatusLine());

        // 3. Додавання зброї в інвентар та екіпірування
        warrior.Inventory.AddWeapon(greatsword);
        warrior.Inventory.AddWeapon(backupDagger);
        warrior.EquipWeapon(greatsword);

        mage.Inventory.AddWeapon(archmageStaff);
        mage.EquipWeapon(archmageStaff);

        Console.WriteLine("\nПісля екіпірування:");
        Console.WriteLine($"  {warrior.GetStatusLine()} | Бонус атаки: +{warrior.Inventory.GetTotalDamageBonus(false)}");
        Console.WriteLine($"  {mage.GetStatusLine()} | Бонус атаки: +{mage.Inventory.GetTotalDamageBonus(true)}\n");

        // 4. Запуск покрокової дуелі на арені
        var arena = new BattleArena("Цитадель Тіней");
        DuelResult result = arena.StartDuel(warrior, mage);

        foreach (string line in result.BattleLogs)
        {
            Console.WriteLine(line);
        }

        Console.WriteLine();
        Console.Write(result.GetSummary());
    }
}
