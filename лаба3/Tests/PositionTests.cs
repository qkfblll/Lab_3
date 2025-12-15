using System;
using лаба3.Core.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace лаба3.Tests
{
    [TestClass]
    public class PositionTests
    {
        [TestMethod]
        public void Test_Position_ValidCreation()
        {
            // Arrange & Act
            var position = new Position(5, 10);

            // Assert
            Assert.AreEqual(5, position.X);
            Assert.AreEqual(10, position.Y);
        }

        [TestMethod]
        public void Test_Position_DistanceTo_Valid()
        {
            // Arrange
            var pos1 = new Position(0, 0);
            var pos2 = new Position(3, 4);

            // Act
            double distance = pos1.DistanceTo(pos2);

            // Assert
            Assert.AreEqual(5.0, distance, 0.001, "Расстояние должно быть 5.0");
        }

        [TestMethod]
        public void Test_Position_ManhattanDistance_Valid()
        {
            // Arrange
            var pos1 = new Position(1, 1);
            var pos2 = new Position(4, 5);

            // Act
            int distance = pos1.ManhattanDistance(pos2);

            // Assert
            Assert.AreEqual(7, distance, "Манхэттенское расстояние должно быть 7");
        }

        [TestMethod]
        public void Test_Position_Equals_SamePosition()
        {
            // Arrange
            var pos1 = new Position(5, 10);
            var pos2 = new Position(5, 10);

            // Act & Assert
            Assert.IsTrue(pos1.Equals(pos2), "Позиции должны быть равны");
            Assert.IsTrue(pos1.Equals((object)pos2), "Позиции должны быть равны (object)");
        }

        [TestMethod]
        public void Test_Position_Equals_DifferentPosition()
        {
            // Arrange
            var pos1 = new Position(5, 10);
            var pos2 = new Position(5, 11);

            // Act & Assert
            Assert.IsFalse(pos1.Equals(pos2), "Позиции не должны быть равны");
        }
    }
}
