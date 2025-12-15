using System.Runtime.Serialization;
using лаба3.Core.Models;

namespace лаба3.Core.Abilities.Abilities
{
    /// <summary>
    /// Активная способность: Лечение - восстанавливает здоровье
    /// </summary>
    [DataContract]
    public class HealAbility : ActiveAbilityBase
    {
        [DataMember]
        public int HealAmount { get; private set; }

        public HealAbility(int healAmount = 25, int cooldown = 3)
            : base("Лечение", $"Восстанавливает {healAmount} здоровья", cooldown)
        {
            HealAmount = healAmount;
        }

        protected override bool Execute(IUnit caster, Position target)
        {
            if (caster != null && caster.IsAlive)
            {
                caster.Heal(HealAmount);
                return true;
            }
            return false;
        }
    }
}

