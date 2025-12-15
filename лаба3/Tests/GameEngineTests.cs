using System;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Models;
using GameEngineService = лаба3.Services.GameEngine.GameEngine;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace лаба3.Tests
{
    [TestClass]
    public class GameEngineTests
    {
        [TestMethod]
        public void Test_GameEngine_ValidCreation()
        {
            // Arrange & Act
            var engine = new GameEngineService(10, 10);

            // Assert
            Assert.IsNotNull(engine.State);
            Assert.IsNotNull(engine.State.Board);
            Assert.AreEqual(1, engine.CurrentTurn);
            Assert.AreEqual(0, engine.CurrentPlayerIndex);
        }

        [TestMethod]
        public void Test_GameEngine_AddUnit_Valid()
        {
            // Arrange
            var engine = new GameEngineService(10, 10);
            var unit = new Unit("Тест", new Position(1, 1), 100, 10, 5, 3, 2, Side.Player1);

            // Act
            bool result = engine.AddUnit(unit, new Position(1, 1));

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(unit, engine.State.Board.GetUnitAt(new Position(1, 1)));
        }

        [TestMethod]
        public void Test_GameEngine_MoveUnit_Valid()
        {
            // Arrange
            var engine = new GameEngineService(10, 10);
            var unit = new Unit("Тест", new Position(1, 1), 100, 10, 5, 3, 2, Side.Player1);
            engine.AddUnit(unit, new Position(1, 1));

            // Act
            bool result = engine.MoveUnit(unit, new Position(2, 2));

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(new Position(2, 2), unit.Position);
        }

        [TestMethod]
        public void Test_GameEngine_MoveUnit_TooFar()
        {
            // Arrange
            var engine = new GameEngineService(10, 10);
            var unit = new Unit("Тест", new Position(1, 1), 100, 10, 5, 3, 2, Side.Player1);
            engine.AddUnit(unit, new Position(1, 1));

            // Act
            bool result = engine.MoveUnit(unit, new Position(10, 10));

            // Assert - Попытка переместиться слишком далеко
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_GameEngine_MoveUnit_SamePosition()
        {
            // Arrange
            var engine = new GameEngineService(10, 10);
            var unit = new Unit("Тест", new Position(1, 1), 100, 10, 5, 3, 2, Side.Player1);
            engine.AddUnit(unit, new Position(1, 1));

            // Act
            bool result = engine.MoveUnit(unit, new Position(1, 1));

            // Assert - Перемещение на ту же позицию должно быть разрешено
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_GameEngine_Attack_Valid()
        {
            // Arrange
            var engine = new GameEngineService(10, 10);
            var attacker = new Unit("Атакующий", new Position(1, 1), 100, 15, 5, 3, 2, Side.Player1);
            var defender = new Unit("Защитник", new Position(2, 1), 100, 10, 5, 3, 2, Side.Player2);

            engine.AddUnit(attacker, attacker.Position);
            engine.AddUnit(defender, defender.Position);

            int initialHealth = defender.Health;

            // Act
            bool result = engine.Attack(attacker, defender);

            // Assert
            Assert.IsTrue(result);
            Assert.IsTrue(defender.Health < initialHealth, "Здоровье защитника должно уменьшиться");
        }

        [TestMethod]
        public void Test_GameEngine_Attack_TooFar()
        {
            // Arrange
            var engine = new GameEngineService(10, 10);
            var attacker = new Unit("Атакующий", new Position(1, 1), 100, 15, 5, 3, 2, Side.Player1);
            var defender = new Unit("Защитник", new Position(10, 10), 100, 10, 5, 3, 2, Side.Player2);

            engine.AddUnit(attacker, attacker.Position);
            engine.AddUnit(defender, defender.Position);

            // Act
            bool result = engine.Attack(attacker, defender);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_GameEngine_UseAbility_Heal()
        {
            // Arrange
            var engine = new GameEngineService(10, 10);
            var unit = new Unit("Маг", new Position(1, 1), 100, 10, 5, 3, 2, Side.Player1);
            var heal = new HealAbility(25, 0);
            unit.AddActiveAbility(heal);

            engine.AddUnit(unit, unit.Position);
            unit.TakeDamage(50);
            int healthBefore = unit.Health;

            // Act
            bool result = engine.UseAbility(unit, heal, unit.Position);

            // Assert
            Assert.IsTrue(result);
            Assert.IsTrue(unit.Health > healthBefore, "Здоровье должно увеличиться");
        }

        [TestMethod]
        public void Test_GameEngine_UseAbility_Fireball()
        {
            // Arrange
            var engine = new GameEngineService(10, 10);
            var caster = new Unit("Маг", new Position(5, 5), 100, 10, 5, 3, 2, Side.Player1);
            var target = new Unit("Цель", new Position(6, 5), 100, 10, 5, 3, 2, Side.Player2);
            var fireball = new FireballAbility(30, 2, 0);
            caster.AddActiveAbility(fireball);

            engine.AddUnit(caster, caster.Position);
            engine.AddUnit(target, target.Position);

            int initialHealth = target.Health;

            // Act
            bool result = engine.UseAbility(caster, fireball, new Position(6, 5));

            // Assert
            Assert.IsTrue(result);
            Assert.IsTrue(target.Health < initialHealth, "Цель должна получить урон от огненного шара");
        }
    }
}
