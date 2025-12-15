using System.Runtime.Serialization;
using лаба3.Core.Models;

namespace лаба3.Core.Abilities.Abilities
{
    /// <summary>
    /// Активная способность: Огненный шар - наносит урон по области
    /// </summary>
    [DataContract]
    public class FireballAbility : ActiveAbilityBase
    {
        [DataMember]
        public int Damage { get; private set; }

        [DataMember]
        public int Radius { get; private set; }

        public FireballAbility(int damage = 30, int radius = 2, int cooldown = 2) 
            : base("Огненный шар", $"Наносит {damage} урона в радиусе {radius} клеток", cooldown)
        {
            Damage = damage;
            Radius = radius;
        }

        protected override bool Execute(IUnit caster, Position target)
        {
            // Логика применения урона будет в GameEngine
            return true;
        }
    }
}

