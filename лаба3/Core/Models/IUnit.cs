using System.Collections.Generic;
using лаба3.Core.Abilities;

namespace лаба3.Core.Models
{
    public interface IUnit
    {
        int Id { get; }

        string Name { get; }

        Position Position { get; set; }

        int Health { get; set; }

        int MaxHealth { get; }

        int Attack { get; }

        int Defense { get; }

        int MovementRange { get; }

        int AttackRange { get; }

        IList<IActiveAbility> ActiveAbilities { get; }

        IList<IPassiveAbility> PassiveAbilities { get; }

        Side Side { get; }

        bool IsAlive { get; }

        void TakeDamage(int damage);

        void Heal(int amount);
    }
}
