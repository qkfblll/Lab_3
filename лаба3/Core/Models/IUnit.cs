using System.Collections.Generic;
using лаба3.Core.Abilities;

namespace лаба3.Core.Models
{
    /// <summary>
    /// Интерфейс для игровых существ
    /// </summary>
    public interface IUnit
    {
        /// <summary>
        /// Уникальный идентификатор существа
        /// </summary>
        int Id { get; }

        /// <summary>
        /// Название существа
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Текущая позиция на поле
        /// </summary>
        Position Position { get; set; }

        /// <summary>
        /// Текущее здоровье
        /// </summary>
        int Health { get; set; }

        /// <summary>
        /// Максимальное здоровье
        /// </summary>
        int MaxHealth { get; }

        /// <summary>
        /// Атака
        /// </summary>
        int Attack { get; }

        /// <summary>
        /// Защита
        /// </summary>
        int Defense { get; }

        /// <summary>
        /// Дальность движения за ход
        /// </summary>
        int MovementRange { get; }

        /// <summary>
        /// Дальность атаки
        /// </summary>
        int AttackRange { get; }

        /// <summary>
        /// Список активных способностей
        /// </summary>
        IList<IActiveAbility> ActiveAbilities { get; }

        /// <summary>
        /// Список пассивных способностей
        /// </summary>
        IList<IPassiveAbility> PassiveAbilities { get; }

        /// <summary>
        /// Проверяет, живо ли существо
        /// </summary>
        bool IsAlive { get; }

        /// <summary>
        /// Наносит урон существу
        /// </summary>
        void TakeDamage(int damage);

        /// <summary>
        /// Восстанавливает здоровье
        /// </summary>
        void Heal(int amount);
    }
}




