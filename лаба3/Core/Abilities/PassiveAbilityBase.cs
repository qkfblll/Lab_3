using System;
using System.Runtime.Serialization;
using лаба3.Core.Models;

namespace лаба3.Core.Abilities
{
    /// <summary>
    /// Базовый класс для пассивных способностей
    /// </summary>
    [Serializable]
    [DataContract]
    public abstract class PassiveAbilityBase : IPassiveAbility
    {
        [DataMember]
        public string Name { get; protected set; }

        [DataMember]
        public string Description { get; protected set; }

        public bool IsActive => false;

        protected PassiveAbilityBase(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public abstract void Apply(IUnit unit);
    }
}

