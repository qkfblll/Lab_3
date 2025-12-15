using System;
using System.Runtime.Serialization;

namespace лаба3.Core.Models
{
    [Serializable]
    [DataContract]
    public class Position : IEquatable<Position>
    {
        [DataMember]
        public int X { get; set; }

        [DataMember]
        public int Y { get; set; }

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Position() : this(0, 0) { }

        public double DistanceTo(Position other)
        {
            if (other == null) return double.MaxValue;
            int dx = X - other.X;
            int dy = Y - other.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public int ManhattanDistance(Position other)
        {
            if (other == null) return int.MaxValue;
            return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        }

        public bool Equals(Position other)
        {
            if (other == null) return false;
            return X == other.X && Y == other.Y;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Position);
        }

        public override int GetHashCode()
        {
            return X * 1000 + Y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}




