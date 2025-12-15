using System;
using System.Linq;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace лаба3.Tests
{
    [TestClass]
    public class UnitTests
    {
        [TestMethod]
        public void Test_Unit_ValidCreation()
        {
            // Arrange & Act
            var unit = new Unit("Тестовый воин", new Position(5, 5), 100, 15, 5, 3, 2);

            // Assert
            Assert.AreEqual("Тестовый воин", unit.Name);
            Assert.AreEqual(100, unit.MaxHealth);
            Assert.AreEqual(100, unit.Health);
            Assert.AreEqual(15, unit.Attack);
            Assert.AreEqual(5, unit.Defense);
            Assert.AreEqual(3, unit.MovementRange);
            Assert.AreEqual(2, unit.AttackRange);
            Assert.IsTrue(unit.IsAlive);
        }

        [TestMethod]
        public void Test_Unit_DefaultValues()
        {
            // Arrange & Act
            var unit = new Unit();

            // Assert
            Assert.AreEqual("Unknown", unit.Name);
            Assert.AreEqual(100, unit.MaxHealth);
            Assert.AreEqual(100, unit.Health);
            Assert.AreEqual(10, unit.Attack);
            Assert.AreEqual(5, unit.Defense);
            Assert.IsTrue(unit.IsAlive);
        }

        [TestMethod]
        public void Test_Unit_TakeDamage_WithDefense()
        {
            // Arrange
            var unit = new Unit("Тестовый воин", new Position(0, 0), 100, 10, 5, 3, 2);

            // Act
            unit.TakeDamage(20);

            // Assert - Урон 20 - защита 5 = 15 урона
            Assert.AreEqual(85, unit.Health);
            Assert.IsTrue(unit.IsAlive);
        }

        [TestMethod]
        public void Test_Unit_TakeDamage_Death()
        {
            // Arrange
            var unit = new Unit("Тестовый воин", new Position(0, 0), 100, 10, 5, 3, 2);

            // Act
            // Урон 100 - защита 5 = 95 урона, но нужно нанести больше, чтобы убить
            // Наносим урон, который точно убьет: 100 + 5 = 105 (после защиты = 100)
            unit.TakeDamage(105);

            // Assert
            Assert.AreEqual(0, unit.Health);
            Assert.IsFalse(unit.IsAlive);
        }

        [TestMethod]
        public void Test_Unit_Heal_Valid()
        {
            // Arrange
            var unit = new Unit("Тестовый воин", new Position(0, 0), 100, 10, 5, 3, 2);
            // Урон 50 - защита 5 = 45 урона, здоровье станет 100 - 45 = 55
            unit.TakeDamage(50);

            // Act
            unit.Heal(30);

            // Assert
            // Здоровье после урона: 55, после лечения: 55 + 30 = 85
            Assert.AreEqual(85, unit.Health);
        }

        [TestMethod]
        public void Test_Unit_Heal_MaxHealthLimit()
        {
            // Arrange
            var unit = new Unit("Тестовый воин", new Position(0, 0), 100, 10, 5, 3, 2);
            unit.TakeDamage(50);

            // Act
            unit.Heal(50);

            // Assert - Здоровье не должно превышать максимум
            Assert.AreEqual(100, unit.Health, "Здоровье не должно превышать максимум");
        }

        [TestMethod]
        public void Test_Unit_AddActiveAbility()
        {
            // Arrange
            var unit = new Unit("Маг", new Position(0, 0), 80, 10, 3, 2, 4);
            var fireball = new FireballAbility();

            // Act
            unit.AddActiveAbility(fireball);

            // Assert
            Assert.AreEqual(1, unit.ActiveAbilities.Count());
            Assert.IsTrue(unit.ActiveAbilities.Contains(fireball));
        }

        [TestMethod]
        public void Test_Unit_AddPassiveAbility()
        {
            // Arrange
            var unit = new Unit("Маг", new Position(0, 0), 80, 10, 3, 2, 4);
            var regen = new RegenerationAbility();

            // Act
            unit.AddPassiveAbility(regen);

            // Assert
            Assert.AreEqual(1, unit.PassiveAbilities.Count());
            Assert.IsTrue(unit.PassiveAbilities.Contains(regen));
        }
    }
}
