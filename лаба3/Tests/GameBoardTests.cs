using System;
using лаба3.Core.Board;
using лаба3.Core.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace лаба3.Tests
{
    [TestClass]
    public class GameBoardTests
    {
        [TestMethod]
        public void Test_GameBoard_ValidCreation()
        {
            // Arrange & Act
            var board = new GameBoard(10, 10);

            // Assert
            Assert.AreEqual(10, board.Width);
            Assert.AreEqual(10, board.Height);
        }

        [TestMethod]
        public void Test_GameBoard_DefaultCreation()
        {
            // Arrange & Act
            var board = new GameBoard();

            // Assert
            Assert.AreEqual(10, board.Width);
            Assert.AreEqual(10, board.Height);
        }

        [TestMethod]
        public void Test_GameBoard_IsValidPosition_Valid()
        {
            // Arrange
            var board = new GameBoard(10, 10);
            var pos = new Position(5, 5);

            // Act & Assert
            Assert.IsTrue(board.IsValidPosition(pos));
        }

        [TestMethod]
        public void Test_GameBoard_IsValidPosition_Invalid()
        {
            // Arrange
            var board = new GameBoard(10, 10);
            var pos1 = new Position(-1, 5);
            var pos2 = new Position(5, -1);
            var pos3 = new Position(10, 5);
            var pos4 = new Position(5, 10);

            // Act & Assert
            Assert.IsFalse(board.IsValidPosition(pos1));
            Assert.IsFalse(board.IsValidPosition(pos2));
            Assert.IsFalse(board.IsValidPosition(pos3));
            Assert.IsFalse(board.IsValidPosition(pos4));
        }

        [TestMethod]
        public void Test_GameBoard_AddObstacle()
        {
            // Arrange
            var board = new GameBoard(10, 10);
            var pos = new Position(3, 3);

            // Act
            board.AddObstacle(pos);

            // Assert
            Assert.AreEqual(CellType.Obstacle, board.GetCellType(pos));
            Assert.IsFalse(board.CanMoveTo(pos));
        }

        [TestMethod]
        public void Test_GameBoard_CanMoveTo_EmptyCell()
        {
            // Arrange
            var board = new GameBoard(10, 10);
            var pos = new Position(5, 5);

            // Act & Assert
            Assert.IsTrue(board.CanMoveTo(pos));
        }

        [TestMethod]
        public void Test_GameBoard_CanMoveTo_Obstacle()
        {
            // Arrange
            var board = new GameBoard(10, 10);
            var pos = new Position(3, 3);
            board.AddObstacle(pos);

            // Act & Assert
            Assert.IsFalse(board.CanMoveTo(pos));
        }

        [TestMethod]
        public void Test_GameBoard_PlaceUnit_Valid()
        {
            // Arrange
            var board = new GameBoard(10, 10);
            var unit = new Unit("Тест", new Position(0, 0), 100, 10, 5, 3, 2);
            var pos = new Position(2, 2);

            // Act
            bool result = board.PlaceUnit(unit, pos);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(unit, board.GetUnitAt(pos));
            Assert.IsFalse(board.CanMoveTo(pos), "Клетка с существом должна быть недоступна");
        }

        [TestMethod]
        public void Test_GameBoard_PlaceUnit_InvalidPosition()
        {
            // Arrange
            var board = new GameBoard(10, 10);
            var unit = new Unit("Тест", new Position(0, 0), 100, 10, 5, 3, 2);
            var pos = new Position(15, 15);

            // Act
            bool result = board.PlaceUnit(unit, pos);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_GameBoard_GetUnitAt()
        {
            // Arrange
            var board = new GameBoard(10, 10);
            var unit = new Unit("Тест", new Position(0, 0), 100, 10, 5, 3, 2);
            var pos = new Position(2, 2);
            board.PlaceUnit(unit, pos);

            // Act
            var foundUnit = board.GetUnitAt(pos);

            // Assert
            Assert.IsNotNull(foundUnit);
            Assert.AreEqual(unit, foundUnit);
        }
    }
}
