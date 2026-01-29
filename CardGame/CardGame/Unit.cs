using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Unit
{
    public class Unit
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public int Belong { get; private set; }
        public int BaseAttack { get; private set; }
        public int BaseHealth { get; private set; }
        public int CurrentAttack { get; private set; }
        public int CurrentHealth { get; private set; }
        public List<Modifiers> CurrentModifiers { get; private set; }

        public Unit(string name, int attack, int health, string description = "")
        {
            Name = name;
            BaseAttack = attack;
            BaseHealth = health;
            CurrentAttack = attack;
            CurrentHealth = health;
            Description = description;
            CurrentModifiers = new List<Modifiers>();
        }

        public int GetCurAtk() => CurrentAttack;
        public int GetCurHealth() => CurrentHealth;
        public List<Modifiers> GetModifiers() => CurrentModifiers;
        public void SetCurAtk(int value)
        {
            CurrentAttack = value;
        }
        public void SetCurHealth(int value)
        {
            CurrentHealth = value;
        }

        public bool CanAttack()
        {
            foreach (var modifier in CurrentModifiers)
            {
                if (modifier.AffectAttack) return false;
            }
            return true;
        }

        public void TakeDamage(int damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth < 0) { CurrentHealth = 0; }
        }

        public void AddModifier(Modifiers modifier)
        {
            CurrentModifiers.Add(modifier);
            modifier.Apply(this);
        }
        public void RemoveModifier(Modifiers modifier)
        {
            modifier.Remove(this);
            CurrentModifiers.Remove(modifier);
        }
    }

    public class UnitSystem
    {
        private List<Unit> units;

        public UnitSystem()
        {
            units = new List<Unit>();
        }

        public void AddUnit(Unit unit)
        {
            units.Add(unit);
        }

        public void RemoveUnit(Unit unit)
        {
            units.Remove(unit);
        }

        public List<Unit> GetUnits()
        {
            return units;
        }
    }
}
