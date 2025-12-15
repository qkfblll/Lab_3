using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using лаба3.Core.Board;
using лаба3.Core.Models;

namespace лаба3.Core.GameState
{
    [Serializable]
    [DataContract]
    public class GameState
    {
        [DataMember]
        public GameBoard Board { get; set; }

        [DataMember]
        public List<Unit> Units { get; set; }

        [DataMember]
        public int CurrentTurn { get; set; }

        [DataMember]
        public int CurrentPlayerIndex { get; set; }

        [DataMember]
        public List<string> GameLog { get; set; }

        public GameState()
        {
            Board = new GameBoard();
            Units = new List<Unit>();
            CurrentTurn = 1;
            CurrentPlayerIndex = 0;
            GameLog = new List<string>();
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext context)
        {
            // После десериализации синхронизируем размещения юнитов с их экземплярами
            Board?.RebindUnits(Units);
        }

        public IEnumerable<Unit> GetAliveUnits()
        {
            return Units.Where(u => u.IsAlive);
        }

        public Unit GetUnitById(int id)
        {
            return Units.FirstOrDefault(u => u.Id == id);
        }
    }
}



