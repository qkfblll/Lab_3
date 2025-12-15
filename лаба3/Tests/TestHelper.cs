using System;

namespace лаба3.Tests
{
    public static class Assert
    {
        public static void AreEqual<T>(T expected, T actual, string message = null)
        {
            if (!Equals(expected, actual))
            {
                string errorMessage = message ?? $"Ожидалось: {expected}, получено: {actual}";
                throw new AssertFailedException(errorMessage);
            }
        }

        public static void AreEqual(double expected, double actual, double delta, string message = null)
        {
            if (Math.Abs(expected - actual) > delta)
            {
                string errorMessage = message ?? $"Ожидалось: {expected}, получено: {actual} (допуск: {delta})";
                throw new AssertFailedException(errorMessage);
            }
        }

        public static void AreNotEqual<T>(T notExpected, T actual, string message = null)
        {
            if (Equals(notExpected, actual))
            {
                string errorMessage = message ?? $"Значения не должны быть равны. Получено: {actual}";
                throw new AssertFailedException(errorMessage);
            }
        }

        public static void IsTrue(bool condition, string message = null)
        {
            if (!condition)
            {
                string errorMessage = message ?? "Условие должно быть истинным";
                throw new AssertFailedException(errorMessage);
            }
        }

        public static void IsFalse(bool condition, string message = null)
        {
            if (condition)
            {
                string errorMessage = message ?? "Условие должно быть ложным";
                throw new AssertFailedException(errorMessage);
            }
        }

        public static void IsNotNull(object value, string message = null)
        {
            if (value == null)
            {
                string errorMessage = message ?? "Объект не должен быть null";
                throw new AssertFailedException(errorMessage);
            }
        }

        public static void IsNull(object value, string message = null)
        {
            if (value != null)
            {
                string errorMessage = message ?? "Объект должен быть null";
                throw new AssertFailedException(errorMessage);
            }
        }

        public static void Fail(string message = "Тест провален")
        {
            throw new AssertFailedException(message);
        }
    }

    public class AssertFailedException : Exception
    {
        public AssertFailedException(string message) : base(message) { }
    }
}
