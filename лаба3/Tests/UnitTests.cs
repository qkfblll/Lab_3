using System;
using System.Linq;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Models;
using лаба3.Tests;

namespace лаба3.Tests
{
    /// <summary>
    /// Тесты для класса Unit
    /// </summary>
    public class UnitTests
    {
        public static void RunAllTests()
        {
            TestUnitCreation();
            TestTakeDamage();
            TestHeal();
            TestAbilities();
            Console.WriteLine("Все тесты Unit пройдены успешно!");
        }

        static void TestUnitCreation()
        {
            var unit = new Unit("Тестовый воин", new Position(5, 5), 100, 15, 5, 3, 2);
            TestHelper.AssertEquals("Тестовый воин", unit.Name);
            TestHelper.AssertEquals(100, unit.MaxHealth);
            TestHelper.AssertEquals(100, unit.Health);
            TestHelper.AssertEquals(15, unit.Attack);
            TestHelper.AssertTrue(unit.IsAlive);
        }

        static void TestTakeDamage()
        {
            var unit = new Unit("Тестовый воин", new Position(0, 0), 100, 10, 5, 3, 2);
            unit.TakeDamage(20);
            // Урон 20 - защита 5 = 15 урона
            TestHelper.AssertEquals(85, unit.Health);
            TestHelper.AssertTrue(unit.IsAlive);

            unit.TakeDamage(100);
            TestHelper.AssertEquals(0, unit.Health);
            TestHelper.AssertFalse(unit.IsAlive);
        }

        static void TestHeal()
        {
            var unit = new Unit("Тестовый воин", new Position(0, 0), 100, 10, 5, 3, 2);
            unit.TakeDamage(50);
            unit.Heal(30);
            TestHelper.AssertEquals(80, unit.Health);

            unit.Heal(50);
            TestHelper.AssertEquals(100, unit.Health, "Здоровье не должно превышать максимум");
        }

        static void TestAbilities()
        {
            var unit = new Unit("Маг", new Position(0, 0), 80, 10, 3, 2, 4);
            var fireball = new FireballAbility();
            var regen = new RegenerationAbility();

            unit.AddActiveAbility(fireball);
            unit.AddPassiveAbility(regen);

            TestHelper.AssertEquals(1, unit.ActiveAbilities.Count());
            TestHelper.AssertEquals(1, unit.PassiveAbilities.Count());
        }
    }
}

