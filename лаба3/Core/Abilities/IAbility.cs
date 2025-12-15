using System;
using лаба3.Core.Models;

namespace лаба3.Core.Abilities
{
    public interface IAbility
    {
        string Name { get; }

        string Description { get; }

        bool IsActive { get; }
    }

    public interface IActiveAbility : IAbility
    {
        bool Activate(IUnit caster, Position target);
    }

    public interface IPassiveAbility : IAbility
    {
        void Apply(IUnit unit);
    }
}




