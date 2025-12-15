using System;
using System.Collections.Generic;
using System.Linq;
using лаба3.Core.Abilities;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Board;
using лаба3.Core.GameState;
using лаба3.Core.Models;

namespace лаба3.Services.GameEngine
{
    /// <summary>
    /// Игровой движок, управляющий логикой игры
    /// </summary>
    public class GameEngine
    {
        private GameState _gameState;
        private Random _random;

        public GameState State => _gameState;
        public int CurrentTurn => _gameState.CurrentTurn;
        public int CurrentPlayerIndex => _gameState.CurrentPlayerIndex;

        public GameEngine(int boardWidth = 10, int boardHeight = 10)
        {
            _gameState = new GameState
            {
                Board = new GameBoard(boardWidth, boardHeight)
            };
            _random = new Random();
        }

        public GameEngine(GameState savedState)
        {
            _gameState = savedState ?? throw new ArgumentNullException(nameof(savedState));
            _random = new Random();
        }

        /// <summary>
        /// Добавляет существо на поле
        /// </summary>
        public bool AddUnit(Unit unit, Position position)
        {
            if (unit == null || position == null)
                return false;

            if (_gameState.Board.PlaceUnit(unit, position))
            {
                _gameState.Units.Add(unit);
                Log($"Существо {unit.Name} размещено на позиции {position}");
                return true;
            }
            return false;
        }

        /// <summary>
        /// Перемещает существо
        /// </summary>
        public bool MoveUnit(Unit unit, Position newPosition)
        {
            if (unit == null || !unit.IsAlive)
                return false;

            if (!_gameState.Board.IsValidPosition(newPosition))
                return false;

            // Если позиция не изменилась, ничего не делаем
            if (unit.Position.Equals(newPosition))
                return true;

            int distance = unit.Position.ManhattanDistance(newPosition);
            if (distance > unit.MovementRange)
                return false;

            if (!_gameState.Board.CanMoveTo(newPosition))
                return false;

            _gameState.Board.RemoveUnit(unit);
            _gameState.Board.PlaceUnit(unit, newPosition);
            Log($"{unit.Name} переместился на {newPosition}");
            return true;
        }

        /// <summary>
        /// Атакует цель
        /// </summary>
        public bool Attack(Unit attacker, Unit target)
        {
            if (attacker == null || target == null)
                return false;

            if (!attacker.IsAlive || !target.IsAlive)
                return false;

            int distance = attacker.Position.ManhattanDistance(target.Position);
            if (distance > attacker.AttackRange)
            {
                Log($"{attacker.Name} не может атаковать {target.Name} - слишком далеко");
                return false;
            }

            int damage = attacker.Attack + CalculateAttackBonus(attacker);
            target.TakeDamage(damage);
            Log($"{attacker.Name} атакует {target.Name} и наносит {damage} урона. Здоровье {target.Name}: {target.Health}/{target.MaxHealth}");

            if (!target.IsAlive)
            {
                _gameState.Board.RemoveUnit(target);
                Log($"{target.Name} погиб!");
            }

            return true;
        }

        private int CalculateAttackBonus(Unit attacker)
        {
            int bonus = 0;
            // Ярость крови: если здоровье меньше половины, добавляем урон
            foreach (var passive in attacker.PassiveAbilities)
            {
                if (passive is BloodFuryAbility fury)
                {
                    if (attacker.Health < attacker.MaxHealth / 2)
                    {
                        bonus += fury.DamageBonus;
                    }
                }
            }
            return bonus;
        }

        /// <summary>
        /// Использует активную способность
        /// </summary>
        public bool UseAbility(Unit caster, IActiveAbility ability, Position target)
        {
            if (caster == null || ability == null || !caster.IsAlive)
                return false;

            if (!caster.ActiveAbilities.Contains(ability))
            {
                Log($"{caster.Name} не обладает способностью {ability.Name}");
                return false;
            }

            var activeAbility = ability as ActiveAbilityBase;
            if (activeAbility == null)
            {
                Log($"Неверный тип способности {ability.Name}");
                return false;
            }

            bool success = ability.Activate(caster, target);

            if (success)
            {
                // Специальная обработка для разных способностей
                if (ability is FireballAbility fireball)
                {
                    ApplyFireball(caster, target, fireball);
                }
                // HealAbility уже применяется в Execute, логирование ниже

                Log($"{caster.Name} использовал {ability.Name}");
            }

            return success;
        }

        /// <summary>
        /// Применяет эффект огненного шара
        /// </summary>
        private void ApplyFireball(Unit caster, Position center, FireballAbility fireball)
        {
            var affectedUnits = _gameState.Units
                .Where(u => u.IsAlive && u != caster)
                .Where(u => u.Position.ManhattanDistance(center) <= fireball.Radius)
                .ToList();

            foreach (var unit in affectedUnits)
            {
                unit.TakeDamage(fireball.Damage);
                Log($"{unit.Name} получил {fireball.Damage} урона от огненного шара");
                if (!unit.IsAlive)
                {
                    _gameState.Board.RemoveUnit(unit);
                    Log($"{unit.Name} погиб!");
                }
            }
        }

        /// <summary>
        /// Применяет пассивные способности всех существ
        /// </summary>
        public void ApplyPassiveAbilities()
        {
            foreach (var unit in _gameState.GetAliveUnits().Cast<Unit>())
            {
                foreach (var passive in unit.PassiveAbilities)
                {
                    int healthBefore = unit.Health;
                    passive.Apply(unit);
                    int healthAfter = unit.Health;
                    if (healthAfter > healthBefore)
                    {
                        Log($"{unit.Name} восстановил {healthAfter - healthBefore} здоровья благодаря {passive.Name}");
                    }
                    else if (passive is Core.Abilities.Abilities.RegenerationAbility && healthBefore == unit.MaxHealth)
                    {
                        // Регенерация сработала, но здоровье уже было на максимуме
                        Log($"{unit.Name}: {passive.Name} активна (здоровье на максимуме)");
                    }
                }
            }
        }

        /// <summary>
        /// Завершает ход
        /// </summary>
        public void EndTurn()
        {
            ApplyPassiveAbilities();
            _gameState.CurrentPlayerIndex = (_gameState.CurrentPlayerIndex + 1) % 2;
            if (_gameState.CurrentPlayerIndex == 0)
            {
                _gameState.CurrentTurn++;
            }
            Log($"Ход {_gameState.CurrentTurn} завершен");
        }

        /// <summary>
        /// Добавляет запись в лог
        /// </summary>
        private void Log(string message)
        {
            string logEntry = $"[Ход {_gameState.CurrentTurn}] {message}";
            _gameState.GameLog.Add(logEntry);
            Console.WriteLine(logEntry);
        }

        /// <summary>
        /// Получает лог игры
        /// </summary>
        public List<string> GetGameLog()
        {
            return new List<string>(_gameState.GameLog);
        }

        /// <summary>
        /// Проверяет условия победы
        /// </summary>
        public bool CheckWinCondition()
        {
            var aliveUnits = _gameState.GetAliveUnits().ToList();
            var player1Units = aliveUnits.Where(u => u.Id % 2 == 1).ToList();
            var player2Units = aliveUnits.Where(u => u.Id % 2 == 0).ToList();

            if (player1Units.Count == 0)
            {
                Log("Игрок 2 победил!");
                return true;
            }
            if (player2Units.Count == 0)
            {
                Log("Игрок 1 победил!");
                return true;
            }
            return false;
        }
    }
}

