using System;
using System.IO;
using System.Linq;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Board;
using лаба3.Core.GameState;
using лаба3.Core.Models;
using лаба3.Services.Serialization;
using лаба3.Tests;

namespace лаба3.Tests
{
    /// <summary>
    /// Тесты для сериализации
    /// </summary>
    public class SerializationTests
    {
        public static void RunAllTests()
        {
            TestGameStateSerialization();
            TestUnitSerialization();
            Console.WriteLine("Все тесты Serialization пройдены успешно!");
        }

        static void TestGameStateSerialization()
        {
            var serializer = new GameStateSerializer();
            var gameState = new GameState();
            gameState.Board = new GameBoard(10, 10);
            gameState.Board.AddObstacle(new Position(3, 3));

            var unit = new Unit("Тестовый воин", new Position(5, 5), 100, 15, 5, 3, 2);
            unit.AddActiveAbility(new FireballAbility());
            unit.AddPassiveAbility(new RegenerationAbility());
            gameState.Units.Add(unit);
            gameState.Board.PlaceUnit(unit, unit.Position);

            string testFile = "test_save.json";
            try
            {
                serializer.SaveToFile(gameState, testFile);
                TestHelper.AssertTrue(File.Exists(testFile), "Файл сохранения должен быть создан");

                var loadedState = serializer.LoadFromFile(testFile);
                TestHelper.AssertNotNull(loadedState);
                TestHelper.AssertEquals(gameState.Board.Width, loadedState.Board.Width);
                TestHelper.AssertEquals(gameState.Units.Count, loadedState.Units.Count);
                TestHelper.AssertEquals(gameState.Units[0].Name, loadedState.Units[0].Name);
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }

        static void TestUnitSerialization()
        {
            var serializer = new GameStateSerializer();
            var unit = new Unit("Тест", new Position(1, 1), 100, 15, 5, 3, 2);
            unit.TakeDamage(30);
            unit.AddActiveAbility(new FireballAbility());
            unit.AddPassiveAbility(new RegenerationAbility());

            var gameState = new GameState();
            gameState.Units.Add(unit);

            string testFile = "test_unit_save.json";
            try
            {
                serializer.SaveToFile(gameState, testFile);
                var loadedState = serializer.LoadFromFile(testFile);

                var loadedUnit = loadedState.Units[0];
                TestHelper.AssertEquals(unit.Name, loadedUnit.Name);
                TestHelper.AssertEquals(unit.Health, loadedUnit.Health);
                TestHelper.AssertEquals(unit.MaxHealth, loadedUnit.MaxHealth);
                TestHelper.AssertEquals(unit.ActiveAbilities.Count(), loadedUnit.ActiveAbilities.Count());
                TestHelper.AssertEquals(unit.PassiveAbilities.Count(), loadedUnit.PassiveAbilities.Count());
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }
    }
}

