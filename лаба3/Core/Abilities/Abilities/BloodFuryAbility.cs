using System.Runtime.Serialization;
using лаба3.Core.Models;

namespace лаба3.Core.Abilities.Abilities
{
    /// <summary>
    /// Пассивка: если здоровье ниже половины, атаки наносят дополнительный урон.
    /// </summary>
    [DataContract]
    public class BloodFuryAbility : PassiveAbilityBase
    {
        [DataMember]
        public int DamageBonus { get; private set; }

        public BloodFuryAbility(int damageBonus = 15)
            : base("Ярость крови", $"Пока здоровье ниже половины, атаки наносят +{damageBonus} урона")
        {
            DamageBonus = damageBonus;
        }

        public override void Apply(IUnit unit)
        {
            // Эффект учитывается в боевой логике (GameEngine.Attack)
        }
    }
}

