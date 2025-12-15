using System;
using лаба3.Core.Models;

namespace лаба3.Core.Abilities
{
    /// <summary>
    /// Интерфейс для способностей существ
    /// </summary>
    public interface IAbility
    {
        /// <summary>
        /// Название способности
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Описание способности
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Является ли способность активной (требует активации) или пассивной
        /// </summary>
        bool IsActive { get; }
    }

    /// <summary>
    /// Интерфейс для активных способностей
    /// </summary>
    public interface IActiveAbility : IAbility
    {
        /// <summary>
        /// Активирует способность
        /// </summary>
        /// <param name="caster">Существо, использующее способность</param>
        /// <param name="target">Целевая позиция</param>
        /// <returns>Успешно ли активирована способность</returns>
        bool Activate(IUnit caster, Position target);
    }

    /// <summary>
    /// Интерфейс для пассивных способностей
    /// </summary>
    public interface IPassiveAbility : IAbility
    {
        /// <summary>
        /// Применяет пассивный эффект
        /// </summary>
        /// <param name="unit">Существо, обладающее способностью</param>
        void Apply(IUnit unit);
    }
}




