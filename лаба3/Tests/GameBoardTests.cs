using System;
using лаба3.Core.Board;
using лаба3.Core.Models;
using лаба3.Tests;

namespace лаба3.Tests
{
    /// <summary>
    /// Тесты для класса GameBoard
    /// </summary>
    public class GameBoardTests
    {
        public static void RunAllTests()
        {
            TestBoardCreation();
            TestObstacles();
            TestUnitPlacement();
            TestMovement();
            Console.WriteLine("Все тесты GameBoard пройдены успешно!");
        }

        static void TestBoardCreation()
        {
            var board = new GameBoard(10, 10);
            TestHelper.AssertEquals(10, board.Width);
            TestHelper.AssertEquals(10, board.Height);

            var pos = new Position(5, 5);
            TestHelper.AssertTrue(board.IsValidPosition(pos));
            TestHelper.AssertEquals(CellType.Empty, board.GetCellType(pos));
        }

        static void TestObstacles()
        {
            var board = new GameBoard(10, 10);
            var pos = new Position(3, 3);
            board.AddObstacle(pos);
            TestHelper.AssertEquals(CellType.Obstacle, board.GetCellType(pos));
            TestHelper.AssertFalse(board.CanMoveTo(pos));
        }

        static void TestUnitPlacement()
        {
            var board = new GameBoard(10, 10);
            var unit = new Unit("Тест", new Position(0, 0), 100, 10, 5, 3, 2);
            var pos = new Position(2, 2);

            TestHelper.AssertTrue(board.PlaceUnit(unit, pos));
            TestHelper.AssertEquals(unit, board.GetUnitAt(pos));
            TestHelper.AssertFalse(board.CanMoveTo(pos), "Клетка с существом должна быть недоступна");
        }

        static void TestMovement()
        {
            var board = new GameBoard(10, 10);
            var unit = new Unit("Тест", new Position(0, 0), 100, 10, 5, 3, 2);
            board.PlaceUnit(unit, new Position(1, 1));

            var newPos = new Position(2, 2);
            board.RemoveUnit(unit);
            TestHelper.AssertTrue(board.PlaceUnit(unit, newPos));
            TestHelper.AssertEquals(newPos, unit.Position);
        }
    }
}

