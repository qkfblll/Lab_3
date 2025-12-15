using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using лаба3.Core.Models;

namespace лаба3.Core.Board
{
    /// <summary>
    /// Игровое поле с преградами
    /// </summary>
    [Serializable]
    [DataContract]
    public class GameBoard
    {
        [DataMember]
        public int Width { get; private set; }

        [DataMember]
        public int Height { get; private set; }

        // Используем ступенчатый массив, т.к. DataContractJsonSerializer не поддерживает многомерные массивы
        [DataMember]
        public List<List<CellType>> Cells { get; private set; }

        [IgnoreDataMember]
        private Dictionary<Position, IUnit> _units;

        // Для сериализации размещения существ, т.к. словари с ключом Position не поддерживаются напрямую
        [DataMember]
        public List<UnitPlacement> UnitPlacements { get; private set; }

        public GameBoard(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Размеры поля должны быть положительными");

            Width = width;
            Height = height;
            Cells = CreateEmptyCells(width, height);
            _units = new Dictionary<Position, IUnit>();
            UnitPlacements = new List<UnitPlacement>();
        }

        public GameBoard() : this(10, 10) { }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            // Восстанавливаем словарь из сериализованных размещений
            _units = new Dictionary<Position, IUnit>();
            if (UnitPlacements != null)
            {
                foreach (var placement in UnitPlacements)
                {
                    if (placement?.Position != null && placement.Unit != null)
                    {
                        _units[placement.Position] = placement.Unit;
                        placement.Unit.Position = placement.Position;
                    }
                }
            }
            else
            {
                UnitPlacements = new List<UnitPlacement>();
            }
        }

        /// <summary>
        /// После десериализации привязывает размещения к экземплярам Unit из общего списка,
        /// чтобы словарь и список использовали одни и те же ссылки на объекты.
        /// </summary>
        public void RebindUnits(IEnumerable<Unit> units)
        {
            if (units == null)
                return;

            var unitById = units.ToDictionary(u => u.Id, u => u);
            _units = new Dictionary<Position, IUnit>();

            if (UnitPlacements == null)
                UnitPlacements = new List<UnitPlacement>();

            foreach (var placement in UnitPlacements)
            {
                if (placement?.Position == null)
                    continue;

                Unit resolvedUnit = null;
                if (placement.Unit != null && unitById.TryGetValue(placement.Unit.Id, out var fromList))
                {
                    resolvedUnit = fromList;
                }
                else if (placement.Unit != null)
                {
                    resolvedUnit = placement.Unit;
                }

                if (resolvedUnit != null)
                {
                    resolvedUnit.Position = placement.Position;
                    placement.Unit = resolvedUnit;
                    _units[placement.Position] = resolvedUnit;
                }
            }
        }

        private static List<List<CellType>> CreateEmptyCells(int width, int height)
        {
            var cells = new List<List<CellType>>(width);
            for (int x = 0; x < width; x++)
            {
                var column = new List<CellType>(height);
                for (int y = 0; y < height; y++)
                {
                    column.Add(CellType.Empty);
                }
                cells.Add(column);
            }
            return cells;
        }

        /// <summary>
        /// Проверяет, находится ли позиция в пределах поля
        /// </summary>
        public bool IsValidPosition(Position pos)
        {
            if (pos == null) return false;
            return pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;
        }

        /// <summary>
        /// Получает тип клетки
        /// </summary>
        public CellType GetCellType(Position pos)
        {
            if (!IsValidPosition(pos))
                throw new ArgumentOutOfRangeException(nameof(pos), "Позиция вне границ поля");

            return Cells[pos.X][pos.Y];
        }

        /// <summary>
        /// Устанавливает тип клетки
        /// </summary>
        public void SetCellType(Position pos, CellType cellType)
        {
            if (!IsValidPosition(pos))
                throw new ArgumentOutOfRangeException(nameof(pos), "Позиция вне границ поля");

            Cells[pos.X][pos.Y] = cellType;
        }

        /// <summary>
        /// Проверяет, можно ли переместиться на позицию
        /// </summary>
        public bool CanMoveTo(Position pos)
        {
            if (!IsValidPosition(pos))
                return false;

            if (GetCellType(pos) == CellType.Obstacle)
                return false;

            return !_units.ContainsKey(pos);
        }

        /// <summary>
        /// Размещает существо на поле
        /// </summary>
        public bool PlaceUnit(IUnit unit, Position position)
        {
            if (unit == null || position == null)
                return false;

            if (!CanMoveTo(position))
                return false;

            // Удаляем существо со старой позиции, если оно там было
            if (_units.ContainsValue(unit))
            {
                var oldPos = _units.FirstOrDefault(x => x.Value == unit).Key;
                _units.Remove(oldPos);
                RemovePlacement(unit);
            }

            _units[position] = unit;
            unit.Position = position;
            UpsertPlacement(unit, position);
            return true;
        }

        /// <summary>
        /// Удаляет существо с поля
        /// </summary>
        public void RemoveUnit(IUnit unit)
        {
            if (unit == null) return;

            var pos = _units.FirstOrDefault(x => x.Value == unit).Key;
            if (pos != null)
            {
                _units.Remove(pos);
            }
            RemovePlacement(unit);
        }

        /// <summary>
        /// Получает существо на позиции
        /// </summary>
        public IUnit GetUnitAt(Position pos)
        {
            if (pos == null || !IsValidPosition(pos))
                return null;

            _units.TryGetValue(pos, out IUnit unit);
            return unit;
        }

        /// <summary>
        /// Получает все позиции с преградами
        /// </summary>
        public List<Position> GetObstacles()
        {
            var obstacles = new List<Position>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (Cells[x][y] == CellType.Obstacle)
                    {
                        obstacles.Add(new Position(x, y));
                    }
                }
            }
            return obstacles;
        }

        /// <summary>
        /// Получает все существа на поле
        /// </summary>
        public IEnumerable<IUnit> GetAllUnits()
        {
            return _units.Values;
        }

        /// <summary>
        /// Добавляет преграду на позицию
        /// </summary>
        public void AddObstacle(Position pos)
        {
            if (IsValidPosition(pos) && GetCellType(pos) == CellType.Empty && !_units.ContainsKey(pos))
            {
                SetCellType(pos, CellType.Obstacle);
            }
        }

        /// <summary>
        /// Находит путь между двумя позициями (упрощенная версия)
        /// </summary>
        public bool HasPath(Position from, Position to, int maxDistance)
        {
            if (!IsValidPosition(from) || !IsValidPosition(to))
                return false;

            return from.ManhattanDistance(to) <= maxDistance;
        }

        private void UpsertPlacement(IUnit unit, Position position)
        {
            if (UnitPlacements == null)
                UnitPlacements = new List<UnitPlacement>();

            var existing = UnitPlacements.FirstOrDefault(p => ReferenceEquals(p.Unit, unit));
            if (existing != null)
            {
                existing.Position = position;
            }
            else
            {
                UnitPlacements.Add(new UnitPlacement
                {
                    Position = position,
                    Unit = unit as Unit
                });
            }
        }

        private void RemovePlacement(IUnit unit)
        {
            if (UnitPlacements == null) return;
            UnitPlacements.RemoveAll(p => ReferenceEquals(p.Unit, unit));
        }
    }

    /// <summary>
    /// DTO для сериализации размещений юнитов
    /// </summary>
    [DataContract]
    public class UnitPlacement
    {
        [DataMember]
        public Position Position { get; set; }

        [DataMember]
        public Unit Unit { get; set; }
    }
}



