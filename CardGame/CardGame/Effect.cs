using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Unit
{
    public abstract class Effect
    {
        public Unit Source;
        public List<Unit> Targets;
        public string EffectType;
        public Dictionary<string, Object> Parameters;

        public abstract void Resolve(EffectSystem effectSystem);
    }

    public class DamageEffect : Effect
    {
        private int Damage;
        public DamageEffect(Unit unit, List<Unit> targets, int damage)
        {
            Source = unit;
            Targets = targets;
            EffectType = "Damage";
            Damage = damage;
        }

        public override void Resolve(EffectSystem effectSystem)
        {
            foreach (var target in Targets)
            {
                if (!target.CanAttack()) { continue; }
                int finalDamage = Damage;
                var modifiers = target.GetModifiers();
                foreach (var m in modifiers)
                {
                    if (m.DamageReduce > 0)
                    {
                        finalDamage -= m.DamageReduce;
                        if (finalDamage < 0)
                        {
                            finalDamage = 0;
                        }
                    }
                }
                target.TakeDamage(finalDamage);
            }
        }
    }

    public class ApplyModifierEffect : Effect
    {
        public Modifiers Modifiers;

        public ApplyModifierEffect(Unit unit, List<Unit> target, Modifiers modifiers)
        {
            Source = unit;
            Modifiers = modifiers;
            EffectType = "ApplyModifier";
            Targets = target;
        }

        public override void Resolve(EffectSystem effectSystem)
        {
            foreach (var target in Targets)
            {
                effectSystem.ApplyModifier(target, Modifiers);
            }
        }
    }
}
