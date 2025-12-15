using System;
using System.IO;
using System.Linq;
using лаба3.Core.Abilities.Abilities;
using лаба3.Core.Board;
using лаба3.Core.GameState;
using лаба3.Core.Models;
using лаба3.Services.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace лаба3.Tests
{
    [TestClass]
    public class SerializationTests
    {
        [TestMethod]
        public void Test_GameStateSerializer_SaveToFile()
        {
            // Arrange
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
                // Act
                serializer.SaveToFile(gameState, testFile);

                // Assert
                Assert.IsTrue(File.Exists(testFile), "Файл сохранения должен быть создан");
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }

        [TestMethod]
        public void Test_GameStateSerializer_LoadFromFile()
        {
            // Arrange
            var serializer = new GameStateSerializer();
            var gameState = new GameState();
            gameState.Board = new GameBoard(10, 10);
            gameState.Board.AddObstacle(new Position(3, 3));

            var unit = new Unit("Тестовый воин", new Position(5, 5), 100, 15, 5, 3, 2);
            gameState.Units.Add(unit);
            gameState.Board.PlaceUnit(unit, unit.Position);

            string testFile = "test_save.json";

            try
            {
                serializer.SaveToFile(gameState, testFile);

                // Act
                var loadedState = serializer.LoadFromFile(testFile);

                // Assert
                Assert.IsNotNull(loadedState);
                Assert.AreEqual(gameState.Board.Width, loadedState.Board.Width);
                Assert.AreEqual(gameState.Board.Height, loadedState.Board.Height);
                Assert.AreEqual(gameState.Units.Count, loadedState.Units.Count);
                Assert.AreEqual(gameState.Units[0].Name, loadedState.Units[0].Name);
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }

        [TestMethod]
        public void Test_GameStateSerializer_UnitSerialization()
        {
            // Arrange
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

                // Act
                var loadedState = serializer.LoadFromFile(testFile);
                var loadedUnit = loadedState.Units[0];

                // Assert
                Assert.AreEqual(unit.Name, loadedUnit.Name);
                Assert.AreEqual(unit.Health, loadedUnit.Health);
                Assert.AreEqual(unit.MaxHealth, loadedUnit.MaxHealth);
                Assert.AreEqual(unit.Attack, loadedUnit.Attack);
                Assert.AreEqual(unit.Defense, loadedUnit.Defense);
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }

        [TestMethod]
        public void Test_GameStateSerializer_AbilitiesSerialization()
        {
            // Arrange
            var serializer = new GameStateSerializer();
            var unit = new Unit("Тест", new Position(1, 1), 100, 15, 5, 3, 2);
            unit.AddActiveAbility(new FireballAbility());
            unit.AddPassiveAbility(new RegenerationAbility());

            var gameState = new GameState();
            gameState.Units.Add(unit);

            string testFile = "test_abilities_save.json";

            try
            {
                serializer.SaveToFile(gameState, testFile);

                // Act
                var loadedState = serializer.LoadFromFile(testFile);
                var loadedUnit = loadedState.Units[0];

                // Assert
                Assert.AreEqual(unit.ActiveAbilities.Count(), loadedUnit.ActiveAbilities.Count());
                Assert.AreEqual(unit.PassiveAbilities.Count(), loadedUnit.PassiveAbilities.Count());
            }
            finally
            {
                if (File.Exists(testFile))
                    File.Delete(testFile);
            }
        }
    }
}
