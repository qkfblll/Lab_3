using System;
using лаба3.Core.Models;
using лаба3.Tests;

namespace лаба3.Tests
{
    /// <summary>
    /// Тесты для класса Position
    /// </summary>
    public class PositionTests
    {
        public static void RunAllTests()
        {
            TestDistanceTo();
            TestManhattanDistance();
            TestEquals();
            Console.WriteLine("Все тесты Position пройдены успешно!");
        }

        static void TestDistanceTo()
        {
            var pos1 = new Position(0, 0);
            var pos2 = new Position(3, 4);
            double distance = pos1.DistanceTo(pos2);
            TestHelper.AssertEquals(5.0, distance, 0.001, "Расстояние должно быть 5.0");
        }

        static void TestManhattanDistance()
        {
            var pos1 = new Position(1, 1);
            var pos2 = new Position(4, 5);
            int distance = pos1.ManhattanDistance(pos2);
            TestHelper.AssertEquals(7, distance, "Манхэттенское расстояние должно быть 7");
        }

        static void TestEquals()
        {
            var pos1 = new Position(5, 10);
            var pos2 = new Position(5, 10);
            var pos3 = new Position(5, 11);

            TestHelper.AssertTrue(pos1.Equals(pos2), "Позиции должны быть равны");
            TestHelper.AssertFalse(pos1.Equals(pos3), "Позиции не должны быть равны");
        }
    }
}

