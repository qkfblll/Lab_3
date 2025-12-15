using System;

namespace лаба3.Tests
{
    /// <summary>
    /// Вспомогательный класс для тестирования
    /// </summary>
    public static class TestHelper
    {
        public static void AssertTrue(bool condition, string message = "Условие должно быть истинным")
        {
            if (!condition)
                throw new AssertionException(message);
        }

        public static void AssertFalse(bool condition, string message = "Условие должно быть ложным")
        {
            if (condition)
                throw new AssertionException(message);
        }

        public static void AssertEquals<T>(T expected, T actual, string message = null)
        {
            if (!Equals(expected, actual))
            {
                string errorMessage = message ?? $"Ожидалось: {expected}, получено: {actual}";
                throw new AssertionException(errorMessage);
            }
        }

        public static void AssertEquals(double expected, double actual, double tolerance, string message = null)
        {
            if (Math.Abs(expected - actual) > tolerance)
            {
                string errorMessage = message ?? $"Ожидалось: {expected}, получено: {actual} (допуск: {tolerance})";
                throw new AssertionException(errorMessage);
            }
        }

        public static void AssertNotNull(object obj, string message = "Объект не должен быть null")
        {
            if (obj == null)
                throw new AssertionException(message);
        }

        public static void AssertNull(object obj, string message = "Объект должен быть null")
        {
            if (obj != null)
                throw new AssertionException(message);
        }
    }

    public class AssertionException : Exception
    {
        public AssertionException(string message) : base(message) { }
    }
}

