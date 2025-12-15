using System;
using System.Collections.Generic;
using System.Linq;
using лаба3.Core.Abilities;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Board;
using лаба3.Core.Models;
using GameEngineService = лаба3.Services.GameEngine.GameEngine;
using лаба3.Services.Serialization;

namespace лаба3
{
    internal class Program
    {
        private static GameEngineService _gameEngine;
        private static GameStateSerializer _serializer = new GameStateSerializer();
        private const string SaveFileName = "game_save.json";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Минималистичная настольная военная игра ===");
            Console.WriteLine();

            // Попытка загрузить сохраненную игру
            if (System.IO.File.Exists(SaveFileName))
            {
                Console.WriteLine($"Найдено сохранение: {SaveFileName}");
                Console.Write("Загрузить сохраненную игру? (y/n): ");
                var response = Console.ReadLine();
                if (response?.ToLower() == "y")
                {
                    try
                    {
                        var savedState = _serializer.LoadFromFile(SaveFileName);
                        _gameEngine = new GameEngineService(savedState);
                        Console.WriteLine("Игра загружена успешно!");
                        Console.WriteLine($"Текущий ход: {_gameEngine.CurrentTurn}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при загрузке: {ex.Message}");
                        InitializeNewGame();
                    }
                }
                else
                {
                    InitializeNewGame();
                }
            }
            else
            {
                InitializeNewGame();
            }

            RunGame();
        }

        static void InitializeNewGame()
        {
            _gameEngine = new GameEngineService(10, 10);

            // Создаем игровое поле с преградами
            var board = _gameEngine.State.Board;
            board.AddObstacle(new Position(3, 3));
            board.AddObstacle(new Position(3, 4));
            board.AddObstacle(new Position(4, 3));
            board.AddObstacle(new Position(6, 6));
            board.AddObstacle(new Position(6, 7));
            board.AddObstacle(new Position(7, 6));

            // Создаем существ для игрока 1
            var warrior1 = new Unit("Воин 1", new Position(1, 1), 100, 15, 5, 3, 2, Side.Player1);
            warrior1.AddActiveAbility(new FireballAbility(30, 2, 2));
            warrior1.AddPassiveAbility(new BloodFuryAbility(15));
            _gameEngine.AddUnit(warrior1, warrior1.Position);

            var mage1 = new Unit("Маг 1", new Position(2, 1), 80, 10, 3, 2, 4, Side.Player1);
            mage1.AddActiveAbility(new FireballAbility(40, 3, 3));
            mage1.AddActiveAbility(new HealAbility(30, 2));
            mage1.AddPassiveAbility(new RegenerationAbility(5));
            _gameEngine.AddUnit(mage1, mage1.Position);

            // Создаем существ для игрока 2
            var warrior2 = new Unit("Воин 2", new Position(8, 8), 100, 15, 5, 3, 2, Side.Player2);
            warrior2.AddActiveAbility(new FireballAbility(30, 2, 2));
            warrior2.AddPassiveAbility(new BloodFuryAbility(15));
            _gameEngine.AddUnit(warrior2, warrior2.Position);

            var mage2 = new Unit("Маг 2", new Position(9, 8), 80, 10, 3, 2, 4, Side.Player2);
            mage2.AddActiveAbility(new FireballAbility(40, 3, 3));
            mage2.AddActiveAbility(new HealAbility(30, 2));
            mage2.AddPassiveAbility(new RegenerationAbility(5));
            _gameEngine.AddUnit(mage2, mage2.Position);

            Console.WriteLine("Новая игра инициализирована!");
        }

        static void RunGame()
        {
            bool gameEnded = false;
            
            while (true)
            {
                // Проверяем условия победы перед каждым ходом
                if (!gameEnded && _gameEngine.CheckWinCondition())
                {
                    gameEnded = true;
                    Console.WriteLine();
                    Console.WriteLine("=== ИГРА ЗАВЕРШЕНА ===");
                    Console.WriteLine("Нажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
                
                string choice;
                
                if (gameEnded)
                {
                    Console.WriteLine();
                    Console.WriteLine("=== Игра завершена ===");
                    Console.WriteLine("1. Показать состояние поля");
                    Console.WriteLine("2. Показать информацию о существах");
                    Console.WriteLine("8. Показать лог");
                    Console.WriteLine("0. Выход");
                    Console.Write("Выберите действие: ");

                    choice = Console.ReadLine();
                    
                    switch (choice)
                    {
                        case "1":
                            ShowBoard();
                            break;
                        case "2":
                            ShowUnits();
                            break;
                        case "8":
                            ShowLog();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неверный выбор");
                            break;
                    }
                    continue;
                }
                
                Console.WriteLine();
                Console.WriteLine($"=== Меню (Ход {_gameEngine.CurrentTurn}, Сторона: {_gameEngine.CurrentSide}) ===");
                Console.WriteLine("1. Показать состояние поля");
                Console.WriteLine("2. Показать информацию о существах");
                Console.WriteLine("3. Переместить существо");
                Console.WriteLine("4. Атаковать");
                Console.WriteLine("5. Использовать способность");
                Console.WriteLine("6. Завершить ход");
                Console.WriteLine("7. Сохранить игру");
                Console.WriteLine("8. Показать лог");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ShowBoard();
                            break;
                        case "2":
                            ShowUnits();
                            break;
                        case "3":
                            MoveUnit();
                            break;
                        case "4":
                            Attack();
                            break;
                        case "5":
                            UseAbility();
                            break;
                        case "6":
                            _gameEngine.EndTurn();
                            break;
                        case "7":
                            SaveGame();
                            break;
                        case "8":
                            ShowLog();
                            break;
                        case "0":
                            SaveGame();
                            Console.WriteLine("До свидания!");
                            return;
                        default:
                            Console.WriteLine("Неверный выбор!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        static void ShowBoard()
        {
            var board = _gameEngine.State.Board;
            Console.WriteLine();
            Console.WriteLine($"Поле {board.Width}x{board.Height}:");
            Console.Write("    ");
            for (int x = 0; x < board.Width; x++)
            {
                Console.Write($"{x:00} ");
            }
            Console.WriteLine();

            for (int y = 0; y < board.Height; y++)
            {
                Console.Write($"{y:00} ");
                for (int x = 0; x < board.Width; x++)
                {
                    var pos = new Position(x, y);
                    var unit = board.GetUnitAt(pos);
                    if (unit != null)
                    {
                        // Показываем ID юнита, чтобы было ясно, кто где
                        Console.Write($"{unit.Id:00} ");
                    }
                    else if (board.GetCellType(pos) == CellType.Obstacle)
                    {
                        Console.Write("## ");
                    }
                    else
                    {
                        Console.Write(".. ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("Легенда: ID юнита (двузначный), ## - преграда, .. - пусто");
        }

        static void ShowUnits()
        {
            Console.WriteLine();
            var units = _gameEngine.State.GetAliveUnits().ToList();
            if (!units.Any())
            {
                Console.WriteLine("Нет живых существ");
                return;
            }

            // Группируем по сторонам
            var player1Units = units.Where(u => u.Side == Side.Player1).ToList();
            var player2Units = units.Where(u => u.Side == Side.Player2).ToList();

            Console.WriteLine($"=== Игрок 1 ({player1Units.Count} юнитов) ===");
            foreach (var unit in player1Units)
            {
                Console.WriteLine($"ID: {unit.Id}, {unit.Name} (Сторона: {unit.Side})");
                Console.WriteLine($"  Позиция: {unit.Position}");
                Console.WriteLine($"  Здоровье: {unit.Health}/{unit.MaxHealth}");
                Console.WriteLine($"  Атака: {unit.Attack}, Защита: {unit.Defense}");
                Console.WriteLine($"  Движение: {unit.MovementRange}, Дальность атаки: {unit.AttackRange}");

                if (unit.ActiveAbilities.Any())
                {
                    Console.WriteLine("  Активные способности:");
                    foreach (var ability in unit.ActiveAbilities.Cast<Core.Abilities.ActiveAbilityBase>())
                    {
                        Console.WriteLine($"    - {ability.Name}: {ability.Description}");
                    }
                }

                if (unit.PassiveAbilities.Any())
                {
                    Console.WriteLine("  Пассивные способности:");
                    foreach (var ability in unit.PassiveAbilities)
                    {
                        Console.WriteLine($"    - {ability.Name}: {ability.Description}");
                    }
                    Console.WriteLine("    (Применяются при завершении хода)");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"=== Игрок 2 ({player2Units.Count} юнитов) ===");
            foreach (var unit in player2Units)
            {
                Console.WriteLine($"ID: {unit.Id}, {unit.Name} (Сторона: {unit.Side})");
                Console.WriteLine($"  Позиция: {unit.Position}");
                Console.WriteLine($"  Здоровье: {unit.Health}/{unit.MaxHealth}");
                Console.WriteLine($"  Атака: {unit.Attack}, Защита: {unit.Defense}");
                Console.WriteLine($"  Движение: {unit.MovementRange}, Дальность атаки: {unit.AttackRange}");

                if (unit.ActiveAbilities.Any())
                {
                    Console.WriteLine("  Активные способности:");
                    foreach (var ability in unit.ActiveAbilities.Cast<Core.Abilities.ActiveAbilityBase>())
                    {
                        Console.WriteLine($"    - {ability.Name}: {ability.Description}");
                    }
                }

                if (unit.PassiveAbilities.Any())
                {
                    Console.WriteLine("  Пассивные способности:");
                    foreach (var ability in unit.PassiveAbilities)
                    {
                        Console.WriteLine($"    - {ability.Name}: {ability.Description}");
                    }
                    Console.WriteLine("    (Применяются при завершении хода)");
                }
                Console.WriteLine();
            }
        }

        static void MoveUnit()
        {
            Console.Write("ID существа: ");
            if (!int.TryParse(Console.ReadLine(), out int unitId))
            {
                Console.WriteLine("Неверный ID");
                return;
            }

            var unit = _gameEngine.State.GetUnitById(unitId);
            if (unit == null || !unit.IsAlive)
            {
                Console.WriteLine("Существо не найдено или мертво");
                return;
            }

            Console.Write($"Новая позиция X (текущая {unit.Position.X}): ");
            if (!int.TryParse(Console.ReadLine(), out int x))
            {
                Console.WriteLine("Неверная координата X");
                return;
            }

            Console.Write($"Новая позиция Y (текущая {unit.Position.Y}): ");
            if (!int.TryParse(Console.ReadLine(), out int y))
            {
                Console.WriteLine("Неверная координата Y");
                return;
            }

            if (_gameEngine.MoveUnit(unit, new Position(x, y)))
            {
                Console.WriteLine("Перемещение успешно!");
            }
            else
            {
                Console.WriteLine("Не удалось переместить существо");
            }
        }

        static void Attack()
        {
            Console.Write("ID атакующего: ");
            if (!int.TryParse(Console.ReadLine(), out int attackerId))
            {
                Console.WriteLine("Неверный ID");
                return;
            }

            var attacker = _gameEngine.State.GetUnitById(attackerId);
            if (attacker == null || !attacker.IsAlive)
            {
                Console.WriteLine("Атакующий не найден или мертв");
                return;
            }

            Console.Write("ID цели: ");
            if (!int.TryParse(Console.ReadLine(), out int targetId))
            {
                Console.WriteLine("Неверный ID");
                return;
            }

            var target = _gameEngine.State.GetUnitById(targetId);
            if (target == null || !target.IsAlive)
            {
                Console.WriteLine("Цель не найдена или мертва");
                return;
            }

            _gameEngine.Attack(attacker, target);
        }

        static void UseAbility()
        {
            Console.Write("ID существа: ");
            if (!int.TryParse(Console.ReadLine(), out int unitId))
            {
                Console.WriteLine("Неверный ID");
                return;
            }

            var unit = _gameEngine.State.GetUnitById(unitId);
            if (unit == null || !unit.IsAlive)
            {
                Console.WriteLine("Существо не найдено или мертво");
                return;
            }

            List<IActiveAbility> abilities = unit.ActiveAbilities.ToList();
            if (!abilities.Any())
            {
                Console.WriteLine("У существа нет активных способностей");
                return;
            }

            Console.WriteLine("Доступные способности:");
            int abilitiesCount = abilities.Count;
            for (int i = 0; i < abilitiesCount; i++)
            {
                var ability = abilities[i] as Core.Abilities.ActiveAbilityBase;
                Console.WriteLine($"{i + 1}. {ability?.Name}");
            }

            Console.Write("Выберите способность: ");
            if (!int.TryParse(Console.ReadLine(), out int abilityIndex) || abilityIndex < 1 || abilityIndex > abilitiesCount)
            {
                Console.WriteLine("Неверный выбор");
                return;
            }

            var selectedAbility = abilities[abilityIndex - 1] as Core.Abilities.ActiveAbilityBase;
            
            Position target;
            // Для лечения используем позицию самого существа
            if (selectedAbility is Core.Abilities.Abilities.HealAbility)
            {
                target = unit.Position;
            }
            else
            {
                Console.Write("Целевая позиция X: ");
                if (!int.TryParse(Console.ReadLine(), out int x))
                {
                    Console.WriteLine("Неверная координата X");
                    return;
                }

                Console.Write("Целевая позиция Y: ");
                if (!int.TryParse(Console.ReadLine(), out int y))
                {
                    Console.WriteLine("Неверная координата Y");
                    return;
                }
                target = new Position(x, y);
            }

            _gameEngine.UseAbility(unit, selectedAbility, target);
        }

        static void SaveGame()
        {
            try
            {
                _serializer.SaveToFile(_gameEngine.State, SaveFileName);
                Console.WriteLine($"Игра сохранена в {SaveFileName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении: {ex.Message}");
            }
        }

        static void ShowLog()
        {
            Console.WriteLine();
            Console.WriteLine("=== Лог игры ===");
            var log = _gameEngine.GetGameLog();
            foreach (var entry in log)
            {
                Console.WriteLine(entry);
            }
        }
    }
}
