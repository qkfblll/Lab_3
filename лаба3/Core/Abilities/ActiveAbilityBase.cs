using System;
using System.Runtime.Serialization;
using лаба3.Core.Models;

namespace лаба3.Core.Abilities
{
    /// <summary>
    /// Базовый класс для активных способностей
    /// </summary>
    [Serializable]
    [DataContract]
    public abstract class ActiveAbilityBase : IActiveAbility
    {
        [DataMember]
        public string Name { get; protected set; }

        [DataMember]
        public string Description { get; protected set; }

        [DataMember]
        public int Cooldown { get; protected set; }

        [DataMember]
        public int CurrentCooldown { get; set; }

        public bool IsActive => true;

        protected ActiveAbilityBase(string name, string description, int cooldown = 0)
        {
            Name = name;
            Description = description;
            Cooldown = cooldown;
            CurrentCooldown = 0;
        }

        public virtual bool Activate(IUnit caster, Position target)
        {
            bool result = Execute(caster, target);
            return result;
        }

        /// <summary>
        /// Выполняет логику способности
        /// </summary>
        protected abstract bool Execute(IUnit caster, Position target);

        /// <summary>
        /// Уменьшает кулдаун на 1
        /// </summary>
        public void ReduceCooldown()
        {
            if (CurrentCooldown > 0)
                CurrentCooldown--;
        }
    }
}




