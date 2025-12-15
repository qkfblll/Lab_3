using System.Runtime.Serialization;
using лаба3.Core.Models;

namespace лаба3.Core.Abilities.Abilities
{
    /// <summary>
    /// Пассивная способность: Регенерация - восстанавливает здоровье каждый ход
    /// </summary>
    [DataContract]
    public class RegenerationAbility : PassiveAbilityBase
    {
        [DataMember]
        public int HealPerTurn { get; private set; }

        public RegenerationAbility(int healPerTurn = 5)
            : base("Регенерация", $"Восстанавливает {healPerTurn} здоровья каждый ход")
        {
            HealPerTurn = healPerTurn;
        }

        public override void Apply(IUnit unit)
        {
            if (unit != null && unit.IsAlive)
            {
                unit.Heal(HealPerTurn);
            }
        }
    }
}

