using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Unit
{
    public class EffectSystem
    {
        public void Excute(Effect effect)
        {
            effect.Resolve(this);
        }

        public void ApplyModifier(Unit unit, Modifiers modifiers)
        {
            unit.AddModifier(modifiers);
        }
        public void RemoveModifier(Unit unit, Modifiers modifiers)
        {
            unit.RemoveModifier(modifiers);
        }

        public void OnTurnEnd(List<Unit> units)
        {
            foreach (Unit unit in units)
            {
                for (int i = unit.GetModifiers().Count - 1; i >= 0; i--)
                {
                    var modifier = unit.GetModifiers()[i];
                    modifier.Tick();
                    if (modifier.IsExpired())
                    {
                        RemoveModifier(unit, modifier);
                    }
                }
            }
        }
    }
}
