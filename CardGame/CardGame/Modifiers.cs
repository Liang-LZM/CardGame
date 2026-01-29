using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Unit
{
    public class Modifiers
    {
        public string Name { get; private set; }
        public bool AffectAttack { get; private set; }
        public bool AffectMovement { get; private set; }
        public int AttackBonus { get; private set; }
        public int DamageReduce { get; private set; }
        public int Duration { get; private set; }

        public Modifiers(string name, bool affectAttack = false, bool affectMovement = false, int attackBonus = 0, int damageReduce = 0, int duration = 1)
        {
            Name = name;
            AffectAttack = affectAttack;
            AffectMovement = affectMovement;
            AttackBonus = attackBonus;
            DamageReduce = damageReduce;
            Duration = duration;
        }

        public int GetDuration() => Duration;
        public void SetDuration(int duration) => Duration = duration;


        public void Apply(Unit unit)
        {
            if (AttackBonus != 0)
            {
                unit.SetCurAtk(unit.GetCurAtk() + AttackBonus);
            }
        }

        public void Remove(Unit unit)
        {
            if (AttackBonus != 0)
            {
                unit.SetCurAtk(unit.GetCurAtk() - AttackBonus);
            }
        }
        public void Tick()
        {
            Duration--;
        }

        // 检查 modifier 是否过期
        public bool IsExpired()
        {
            return Duration <= 0;
        }
    }
}
