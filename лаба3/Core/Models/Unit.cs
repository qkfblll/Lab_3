using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using лаба3.Core.Abilities;

namespace лаба3.Core.Models
{
    /// <summary>
    /// Базовый класс для игровых существ
    /// </summary>
    [Serializable]
    [DataContract]
    public class Unit : IUnit
    {
        private static int _nextId = 1;

        [DataMember]
        public int Id { get; private set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public Position Position { get; set; }

        [DataMember]
        public int Health { get; set; }

        [DataMember]
        public int MaxHealth { get; private set; }

        [DataMember]
        public int Attack { get; private set; }

        [DataMember]
        public int Defense { get; private set; }

        [DataMember]
        public int MovementRange { get; private set; }

        [DataMember]
        public int AttackRange { get; private set; }

        [DataMember]
        public List<ActiveAbilityBase> ActiveAbilitiesData { get; set; }

        [DataMember]
        public List<PassiveAbilityBase> PassiveAbilitiesData { get; set; }

        [NonSerialized]
        private IList<IActiveAbility> _activeAbilities;

        [NonSerialized]
        private IList<IPassiveAbility> _passiveAbilities;

        public IList<IActiveAbility> ActiveAbilities
        {
            get
            {
                if (_activeAbilities == null && ActiveAbilitiesData != null)
                {
                    _activeAbilities = ActiveAbilitiesData.Cast<IActiveAbility>().ToList();
                }
                if (_activeAbilities == null)
                {
                    _activeAbilities = new List<IActiveAbility>();
                }
                return _activeAbilities;
            }
        }

        public IList<IPassiveAbility> PassiveAbilities
        {
            get
            {
                if (_passiveAbilities == null && PassiveAbilitiesData != null)
                {
                    _passiveAbilities = PassiveAbilitiesData.Cast<IPassiveAbility>().ToList();
                }
                if (_passiveAbilities == null)
                {
                    _passiveAbilities = new List<IPassiveAbility>();
                }
                return _passiveAbilities;
            }
        }

        public bool IsAlive => Health > 0;

        public Unit(string name, Position position, int maxHealth, int attack, int defense, 
                   int movementRange, int attackRange)
        {
            Id = _nextId++;
            Name = name;
            Position = position;
            MaxHealth = maxHealth;
            Health = maxHealth;
            Attack = attack;
            Defense = defense;
            MovementRange = movementRange;
            AttackRange = attackRange;
            ActiveAbilitiesData = new List<ActiveAbilityBase>();
            PassiveAbilitiesData = new List<PassiveAbilityBase>();
        }

        public Unit() : this("Unknown", new Position(0, 0), 100, 10, 5, 3, 2)
        {
        }

        public void TakeDamage(int damage)
        {
            int actualDamage = Math.Max(1, damage - Defense);
            Health = Math.Max(0, Health - actualDamage);
        }

        public void Heal(int amount)
        {
            Health = Math.Min(MaxHealth, Health + amount);
        }

        /// <summary>
        /// Добавляет активную способность
        /// </summary>
        public void AddActiveAbility(ActiveAbilityBase ability)
        {
            if (ability != null)
            {
                ActiveAbilities.Add(ability);
                if (ActiveAbilitiesData == null)
                    ActiveAbilitiesData = new List<ActiveAbilityBase>();
                ActiveAbilitiesData.Add(ability);
            }
        }

        /// <summary>
        /// Добавляет пассивную способность
        /// </summary>
        public void AddPassiveAbility(PassiveAbilityBase ability)
        {
            if (ability != null)
            {
                PassiveAbilities.Add(ability);
                if (PassiveAbilitiesData == null)
                    PassiveAbilitiesData = new List<PassiveAbilityBase>();
                PassiveAbilitiesData.Add(ability);
            }
        }
    }
}

