using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Test_Unit
{
    public class BoardSystem
    {
        private Unit[][] _Board;

        public BoardSystem(int length, int width)
        {
            _Board = new Unit[length][];
            for (int i = 0; i < length; i++)
            {
                _Board[i] = new Unit[width];
            }
        }

        public Unit GetUnitAt(Position position)
        {
            if (position.X >= _Board.Length || position.Y >= _Board[0].Length) return null;
            return _Board[position.X][position.Y];
        }

        public List<Unit> GetUnitsInArea(List<Position> positions)
        {
            List<Unit> result = new List<Unit>();
            for (int i = 0; i < positions.Count; i++)
            {
                if (positions[i].X < _Board.Length && positions[i].Y < _Board[0].Length
                    && _Board[positions[i].X][positions[i].Y] != null)
                {
                    result.Add(_Board[positions[i].X][positions[i].Y]);
                }
            }
            return result;
        }

        public Position GetUnitPosition(Unit unit)
        {
            for (int i = 0; i < _Board.Length; i++)
            {
                for (int j = 0; j < _Board[i].Length; j++)
                {
                    if (unit == _Board[i][j])
                    { return new Position(i, j); }
                }
            }
            return new Position(0, 0);
        }

        public List<Unit> GetAllUnits()
        {
            List<Unit> result = new List<Unit>();
            for (int i = 0; i < _Board.Length; i++)
            {
                for (int j = 0; j < _Board[i].Length; j++)
                {
                    if (_Board[i][j] != null)
                    {
                        result.Add(_Board[i][j]);
                    }
                }
            }
            return result;
        }

        public bool IsOccupied(Position position)
        {
            if (position.X >= _Board.Length || position.Y >= _Board[0].Length) return false;
            if (_Board[position.X][position.Y] != null)
            {
                return true;
            }
            return false;
        }

        public void SetUnitOn(Unit unit, Position position)
        {
            if (position.X >= _Board.Length || position.Y >= _Board[0].Length) return;
            if (_Board[position.X][position.Y] == null)
            {
                _Board[position.X][position.Y] = unit;
            }
        }

        public void RemoveUnitOn(Position position)
        {
            if (position.X >= _Board.Length || position.Y >= _Board[0].Length) return;
            _Board[position.X][position.Y] = null;
        }

        public void MoveUnit(Unit unit, Position from, Position to)
        {
            RemoveUnitOn(from);
            SetUnitOn(unit, to);
        }

        public int GetBoardLength()
        {
            return _Board.Length;
        }
        public int GetBoardWidth()
        {
            return _Board[0].Length;
        }
    }

    public struct Position
    {
        public int X;
        public int Y;
        public Position(int x, int y)
        {
            X = x; Y = y;
        }
    }
}
