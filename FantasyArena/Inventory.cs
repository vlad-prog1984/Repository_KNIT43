using System;
using System.Collections.Generic;
using System.Linq;

namespace FantasyArena;

public class Inventory
{
    private readonly List<Weapon> _weapons = new();
    private readonly int _capacity;

    public int Capacity => _capacity;
    public IReadOnlyList<Weapon> Weapons => _weapons.AsReadOnly();
    public Weapon? EquippedWeapon { get; private set; }

    public Inventory(int capacity = 4)
    {
        _capacity = Math.Max(1, capacity);
    }

    public bool AddWeapon(Weapon weapon)
    {
        if (_weapons.Count >= _capacity) return false;
        _weapons.Add(weapon);
        return true;
    }

    public Weapon? EquipByName(string weaponName)
    {
        var found = _weapons.FirstOrDefault(w => w.Name.Equals(weaponName, StringComparison.OrdinalIgnoreCase));
        if (found != null)
        {
            EquippedWeapon = found;
        }
        return EquippedWeapon;
    }

    public int GetTotalDamageBonus(bool isMagicUser)
    {
        if (EquippedWeapon == null) return 0;
        return EquippedWeapon.CalculateBonusDamage(18, isMagicUser);
    }
}
