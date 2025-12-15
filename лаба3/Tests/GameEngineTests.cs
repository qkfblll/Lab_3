using System;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Models;
using GameEngineService = лаба3.Services.GameEngine.GameEngine;
using лаба3.Tests;

namespace лаба3.Tests
{
    /// <summary>
    /// Тесты для класса GameEngine
    /// </summary>
    public class GameEngineTests
    {
        public static void RunAllTests()
        {
            TestGameInitialization();
            TestUnitMovement();
            TestAttack();
            TestAbilities();
            Console.WriteLine("Все тесты GameEngine пройдены успешно!");
        }

        static void TestGameInitialization()
        {
            var engine = new GameEngineService(10, 10);
            TestHelper.AssertNotNull(engine.State);
            TestHelper.AssertNotNull(engine.State.Board);
            TestHelper.AssertEquals(1, engine.CurrentTurn);
        }

        static void TestUnitMovement()
        {
            var engine = new GameEngineService(10, 10);
            var unit = new Unit("Тест", new Position(1, 1), 100, 10, 5, 3, 2);
            engine.AddUnit(unit, new Position(1, 1));

            TestHelper.AssertTrue(engine.MoveUnit(unit, new Position(2, 2)));
            TestHelper.AssertEquals(new Position(2, 2), unit.Position);

            // Попытка переместиться слишком далеко
            TestHelper.AssertFalse(engine.MoveUnit(unit, new Position(10, 10)));
        }

        static void TestAttack()
        {
            var engine = new GameEngineService(10, 10);
            var attacker = new Unit("Атакующий", new Position(1, 1), 100, 15, 5, 3, 2);
            var defender = new Unit("Защитник", new Position(2, 1), 100, 10, 5, 3, 2);

            engine.AddUnit(attacker, attacker.Position);
            engine.AddUnit(defender, defender.Position);

            int initialHealth = defender.Health;
            engine.Attack(attacker, defender);
            TestHelper.AssertTrue(defender.Health < initialHealth, "Здоровье защитника должно уменьшиться");
        }

        static void TestAbilities()
        {
            var engine = new GameEngineService(10, 10);
            var unit = new Unit("Маг", new Position(1, 1), 100, 10, 5, 3, 2);
            var heal = new HealAbility(25, 0);
            unit.AddActiveAbility(heal);

            engine.AddUnit(unit, unit.Position);
            unit.TakeDamage(50);

            int healthBefore = unit.Health;
            engine.UseAbility(unit, heal, unit.Position);
            TestHelper.AssertTrue(unit.Health > healthBefore, "Здоровье должно увеличиться");
        }
    }
}

